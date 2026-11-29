using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// **装备三选一抽取器**（2026-11-25）——影之武装与饰品**统一一套候选**。
///
/// 与旧的「主动 / 饰品交替保底」彻底不同：
///   ① 锁定本次奖励所处的**内部圈数阶段**（由 <see cref="IEndlessCircleSource"/> 注入，Combat 不引用 Flow）；
///   ② 按该阶段的**档位权重**抽一个池内档；
///   ③ 从该档的合规变体里按**档内权重**抽一个；
///   ④ 同一次候选按**种类身份**（<see cref="UpgradeDefinition.KindId"/>）去重 —— 不出现同款的不同品质 / 等级。
///
/// 不保底：允许三张全是影之武装、或全是饰品；不按类型交替，也不因为槽位满 / 同款**种类**已装备而过滤。
/// 没有库存：抽到 / 已装备都不减少池内数量，后续仍能再出现同款**种类**的其他变体。
///
/// ⚠ **排除当前已装备的那个“完全一致变体”**（同一 `upgradeId`）：再抽到它没有意义；
///   同种类的其他品质 / 等级变体仍可出现，用于替换原槽（规则见 <see cref="EquipmentLoadout"/>）。
/// ⚠ 这种排除是**状态性缺货**，不是配置错误：某档只剩已装备的那一件时少出牌，不整组作废。
/// ⚠ 抽到「该类满槽且没有同款」也不过滤：由玩家在候选下方点旧装备替换。
/// </summary>
public sealed class EquipmentChoiceDrawer
{
    private readonly EquipmentPoolConfig _config;
    private readonly Func<UpgradeDefinition, bool> _isUnlocked;
    private readonly Func<UpgradeDefinition, bool> _isEquippedExact;
    private readonly Func<float> _random01;

    public EquipmentChoiceDrawer(
        EquipmentPoolConfig config,
        Func<UpgradeDefinition, bool> isUnlocked,
        Func<UpgradeDefinition, bool> isEquippedExact = null,
        Func<float> random01 = null)
    {
        _config = config;
        _isUnlocked = isUnlocked;
        _isEquippedExact = isEquippedExact;
        _random01 = random01 ?? (() => UnityEngine.Random.value);
    }

    /// <summary>
    /// 抽一次装备候选。**出现任何配置错误都返回空列表**（整组作废，不发放部分奖励）。
    /// </summary>
    public List<UpgradeDefinition> Draw(int circle, int count, RewardDrawReport report)
    {
        report ??= new RewardDrawReport();
        report.requested = Mathf.Max(1, count);
        report.circle = circle;
        report.produced = 0;

        var results = new List<UpgradeDefinition>();
        if (_config == null)
        {
            report.Error("装备池未配置（UpgradeChoiceManager.equipmentPoolConfig 为空）");
            return results;
        }
        if (_config.variants == null || _config.variants.Count == 0)
        {
            report.Error(_config.name + ": 装备池没有任何变体");
            return results;
        }

        // ── ① 逐条校验（不静默跳过坏条目：坏一条就整池不可抽）──
        var entries = new List<EquipmentVariantEntry>();
        var seenIds = new HashSet<string>();
        var seenVariants = new HashSet<string>();
        int invalid = 0;
        for (int i = 0; i < _config.variants.Count; i++)
        {
            var entry = _config.variants[i];
            if (entry == null)
            {
                report.Error(_config.name + ": 第 " + (i + 1) + " 行是空行");
                invalid++;
                continue;
            }
            string problem = EquipmentVariantRules.Validate(entry.variant);
            if (problem != null)
            {
                report.Error(problem);
                invalid++;
                continue;
            }
            if (entry.weight < 0)
            {
                report.Error(entry.variant.upgradeId + ": 档内权重不能为负（" + entry.weight + "）");
                invalid++;
                continue;
            }
            if (entry.tier < 1)
            {
                report.Error(entry.variant.upgradeId + ": 池内档位必须 >= 1（" + entry.tier + "）");
                invalid++;
                continue;
            }
            if (!seenIds.Add(entry.variant.upgradeId))
            {
                report.Error(entry.variant.upgradeId + ": upgradeId 在装备池里重复（存档 / 快照按它恢复，必须唯一）");
                invalid++;
                continue;
            }
            string variantKey = entry.variant.KindId + "|" + entry.variant.quality + "|" + entry.variant.visibleLevel;
            if (!seenVariants.Add(variantKey))
            {
                report.Error(entry.variant.upgradeId + ": 同款同品质同等级（" + entry.variant.KindId + " / "
                    + entry.variant.quality + " / Lv." + entry.variant.visibleLevel + "）出现多次，卡片身份无法区分");
                invalid++;
                continue;
            }
            entries.Add(entry);
        }
        if (invalid > 0) return results;

        // ── ② 锁定内部圈数阶段 ──
        if (_config.stages != null)
        {
            for (int i = 0; i < _config.stages.Count; i++)
            {
                var s = _config.stages[i];
                if (s == null) continue;
                if (s.minCircle < 1)
                    report.Error(_config.name + ": 第 " + (i + 1) + " 个阶段的 minCircle 必须 >= 1（" + s.minCircle + "）");
                if (s.maxCircle > 0 && s.maxCircle < s.minCircle)
                    report.Error(_config.name + ": 阶段「" + (string.IsNullOrEmpty(s.label) ? (i + 1).ToString() : s.label)
                        + "」的 maxCircle（" + s.maxCircle + "）小于 minCircle（" + s.minCircle + "）");
            }
        }
        if (report.HasError) return results;

        var stage = _config.FindStage(circle);
        if (stage == null)
        {
            report.Error(_config.name + ": 内部圈数 " + circle + " 没有命中任何阶段（请检查 stages 的 min/max）");
            return results;
        }
        report.stageLabel = string.IsNullOrEmpty(stage.label)
            ? stage.minCircle + "-" + (stage.maxCircle > 0 ? stage.maxCircle.ToString() : "∞")
            : stage.label;

        var tierWeights = new List<EquipmentTierWeight>();
        float totalTierWeight = 0f;
        if (stage.tierWeights != null)
        {
            for (int i = 0; i < stage.tierWeights.Count; i++)
            {
                var tw = stage.tierWeights[i];
                if (tw == null) continue;
                if (tw.weight < 0f)
                {
                    report.Error("阶段「" + report.stageLabel + "」：档位 " + tw.tier + " 的权重为负（" + tw.weight + "）");
                    continue;
                }
                if (tw.weight <= 0f) continue;
                tierWeights.Add(tw);
                totalTierWeight += tw.weight;
            }
        }
        if (report.HasError) return results;
        if (tierWeights.Count == 0 || totalTierWeight <= 0f)
        {
            report.Error("阶段「" + report.stageLabel + "」：没有任何正权重的档位");
            return results;
        }

        // ── ③ 每个正权重档位都必须有可用变体（解锁 + **未装备完全一致** 过滤后）──
        for (int i = 0; i < tierWeights.Count; i++)
        {
            int tier = tierWeights[i].tier;
            int configured = 0;
            int unlocked = 0;
            int usable = 0;
            for (int j = 0; j < entries.Count; j++)
            {
                if (entries[j].tier != tier || entries[j].weight <= 0) continue;
                configured++;
                if (!IsUnlocked(entries[j].variant)) continue;
                unlocked++;
                if (IsEquippedExact(entries[j].variant)) continue;
                usable++;
            }
            if (usable > 0) continue;

            if (unlocked > 0)
            {
                // 全部可用变体都正好是当前已装备的那一件 → 状态性缺货（不是配置错误）。
                report.isShortage = true;
                report.Warn("阶段「" + report.stageLabel + "」：档位 " + tier
                    + " 本次缺货 —— 可用变体都已经是当前已装备的完全一致变体");
            }
            else if (configured > 0)
            {
                report.Error("阶段「" + report.stageLabel + "」：档位 " + tier
                    + " 有权重但没有可用变体（未配置 / 权重为 0 / 未解锁）");
            }
            else
            {
                report.Error("阶段「" + report.stageLabel + "」：档位 " + tier + " 没有配置任何变体");
            }
        }
        if (report.HasError) return results;

        int distinctKinds = CountDistinctKinds(entries);
        if (distinctKinds < report.requested)
            report.Warn("可用种类只有 " + distinctKinds + " 种，少于请求的 " + report.requested
                + " 张 —— 本次按真实数量出牌（不补卡）");

        // ── ④ 抽档 → 档内加权 → 同次按种类去重（排除当前已装备的完全一致变体）──
        var usedKinds = new HashSet<string>();
        for (int pick = 0; pick < report.requested; pick++)
        {
            var available = new List<EquipmentVariantEntry>();
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                if (e.weight <= 0) continue;
                if (!IsUnlocked(e.variant)) continue;
                if (usedKinds.Contains(e.variant.KindId)) continue;
                if (IsEquippedExact(e.variant)) continue;
                available.Add(e);
            }
            if (available.Count == 0)
            {
                // 剩余候选若还有“当前已装备的完全一致变体”，属于状态性缺货，少出牌即可。
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    if (e.weight <= 0 || !IsUnlocked(e.variant) || !IsEquippedExact(e.variant)) continue;
                    report.isShortage = true;
                    report.Warn("装备候选缺货：剩余变体都已是当前已装备的完全一致变体，本次按真实数量少出牌");
                    break;
                }
                break;
            }

            int tier = RollTier(tierWeights, totalTierWeight);
            var bucket = new List<EquipmentVariantEntry>();
            for (int i = 0; i < available.Count; i++)
                if (available[i].tier == tier) bucket.Add(available[i]);

            if (bucket.Count == 0)
            {
                // 该档没有“未出过且未装备完全一致”的候选：区分缺货与同次去重耗尽。
                bool hasAnyInTier = false;
                bool hasNonExactInTier = false;
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    if (e.weight <= 0 || e.tier != tier || !IsUnlocked(e.variant)) continue;
                    hasAnyInTier = true;
                    if (!IsEquippedExact(e.variant)) hasNonExactInTier = true;
                }

                if (hasAnyInTier && !hasNonExactInTier)
                {
                    // 该档只剩当前已装备的完全一致变体 → 缺货，不报配置错误，少出牌。
                    report.isShortage = true;
                    report.Warn("阶段「" + report.stageLabel + "」：抽到档位 " + tier
                        + "，但该档只剩当前已装备的完全一致变体 → 按缺货少出牌");
                    break;
                }

                // 用户 2026-11-25 拍定：同次去重把原本有效的档抽空 = 配置错误 ⇒ 整组作废。
                report.Error("阶段「" + report.stageLabel + "」：抽到档位 " + tier
                    + "，但该档的变体都已在本次出现过（同次去重耗尽）");
                results.Clear();
                report.produced = 0;
                return results;
            }

            var picked = WeightedPick(bucket);
            results.Add(picked.variant);
            usedKinds.Add(picked.variant.KindId);
        }

        report.produced = results.Count;
        if (results.Count == 0 && !report.HasError && !report.isShortage)
            report.Error("没有任何可用装备变体（配置与解锁检查通过，但候选为 0）");
        return results;
    }

    private bool IsUnlocked(UpgradeDefinition def)
    {
        return _isUnlocked == null || _isUnlocked(def);
    }

    private bool IsEquippedExact(UpgradeDefinition def)
    {
        return _isEquippedExact != null && _isEquippedExact(def);
    }

    private int CountDistinctKinds(List<EquipmentVariantEntry> entries)
    {
        var kinds = new HashSet<string>();
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].weight <= 0) continue;
            if (!IsUnlocked(entries[i].variant)) continue;
            if (IsEquippedExact(entries[i].variant)) continue;
            kinds.Add(entries[i].variant.KindId);
        }
        return kinds.Count;
    }

    private int RollTier(List<EquipmentTierWeight> tierWeights, float totalWeight)
    {
        float roll = Mathf.Clamp(_random01(), 0f, 0.999999f) * totalWeight;
        float cumulative = 0f;
        for (int i = 0; i < tierWeights.Count; i++)
        {
            cumulative += tierWeights[i].weight;
            if (roll < cumulative) return tierWeights[i].tier;
        }
        return tierWeights[tierWeights.Count - 1].tier;
    }

    /// <summary>
    /// 档内变体的有效权重（幸运 L2，2026-11-26）：只抬精良 / 传说变体的权重；
    /// 池配置系数为 0 时不生效。
    /// </summary>
    private float EffectiveWeight(EquipmentVariantEntry entry)
    {
        float weight = Mathf.Max(1, entry != null ? entry.weight : 1);
        var def = entry != null ? entry.variant : null;
        if (def == null) return weight;

        float luck = UpgradeEffectManager.Instance != null ? UpgradeEffectManager.Instance.GetLuck() : 0f;
        if (luck <= 0f) return weight;

        if (def.quality == UpgradeQuality.Fine)
            weight *= 1f + luck * _config.luckFineWeightPerPoint;
        else if (def.quality == UpgradeQuality.Legendary)
            weight *= 1f + luck * _config.luckLegendaryWeightPerPoint;
        return Mathf.Max(0f, weight);
    }

    private EquipmentVariantEntry WeightedPick(List<EquipmentVariantEntry> bucket)
    {
        float total = 0f;
        for (int i = 0; i < bucket.Count; i++) total += EffectiveWeight(bucket[i]);
        if (total <= 0f) return bucket[bucket.Count - 1];

        float roll = Mathf.Clamp01(_random01()) * total;
        float cumulative = 0f;
        for (int i = 0; i < bucket.Count; i++)
        {
            cumulative += EffectiveWeight(bucket[i]);
            if (roll < cumulative) return bucket[i];
        }
        return bucket[bucket.Count - 1];
    }
}
