using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// **饰品运行态**（2026-11-26）——当前装着的常驻饰品 + 拉取式读数。
///
/// 为什么不是把效果压进 `UpgradeEffectManager` 的 `_statLayers`：
///   那套模型是**只增不减**的（<see cref="UpgradeEffectManager.RemoveUpgrade"/> 明确拒绝
///   非占槽类拆卸，因为没有可逆的减法）。饰品要能**换下还原**，所以这里只维护
///   「当前装着哪些实例」，数值在**查询时**现算：卸下 = 注销实例，天然还原。
///
/// 条件类（无伤满血、狂战士缺血）也在查询时读 `PlayerState`，
/// 不订阅事件、不缓存 —— 血量一变，下一次查询就是新值。
///
/// ⚠ 生命周期：
///   · 装备 / 卸下由 <see cref="UpgradeEffectManager.ApplyUpgradeAtLevel"/> /
///     <see cref="UpgradeEffectManager.RemoveUpgrade"/> 驱动；
///   · 新对局 / 换关卡由 <see cref="UpgradeEffectManager.ResetAll"/> 调 <see cref="Clear"/>。
/// </summary>
public static class AccessoryEffectRuntime
{
    private struct Equipped
    {
        public UpgradeDefinition definition;
        public AccessoryLevelConfig config;
        public int level;
        public int reviveChargesRemaining;   // 防身护符：剩余复活次数
    }

    private static readonly List<Equipped> _equipped = new List<Equipped>();

    /// <summary>本次手势攻击是否已经触发过炼狱导管的减冷却。</summary>
    private static bool _infernalTriggeredThisGesture;

    /// <summary>当前装着的饰品件数（调试 / 自检用）。</summary>
    public static int Count => _equipped.Count;

    /// <summary>装上一件（同一资产重复装备时只刷新等级）。</summary>
    public static void Equip(UpgradeDefinition definition, int level)
    {
        if (definition == null) return;

        AccessoryLevelConfig config = default;
        if (definition is AccessoryDefinition accessory)
            config = accessory.GetAccessoryConfig(level);
        else
            Debug.LogError($"[AccessoryEffectRuntime] {definition.upgradeId} 的 category 是 Accessory，" +
                           "但资产类型不是 AccessoryDefinition，读不到每级参数");

        for (int i = 0; i < _equipped.Count; i++)
        {
            if (_equipped[i].definition != definition) continue;
            var existing = _equipped[i];
            existing.config = config;
            existing.level = level;
            _equipped[i] = existing;   // 保留剩余复活次数
            return;
        }

        _equipped.Add(new Equipped
        {
            definition = definition,
            config = config,
            level = level,
            reviveChargesRemaining = Mathf.Max(0, config.reviveCharges),
        });
        Debug.Log($"[AccessoryEffectRuntime] 装备 {definition.displayName}（Lv.{level}，effectType={definition.effectType}）");
    }

    /// <summary>拆下一件（按 upgradeId）。</summary>
    public static void Unequip(string upgradeId)
    {
        if (string.IsNullOrEmpty(upgradeId)) return;
        for (int i = _equipped.Count - 1; i >= 0; i--)
        {
            var entry = _equipped[i];
            if (entry.definition == null || entry.definition.upgradeId != upgradeId) continue;
            _equipped.RemoveAt(i);
            Debug.Log($"[AccessoryEffectRuntime] 拆下 {entry.definition.displayName}（Lv.{entry.level}）");
            return;
        }
    }

    /// <summary>清空（新对局 / ResetAll）。</summary>
    public static void Clear()
    {
        _infernalTriggeredThisGesture = false;
        if (_equipped.Count == 0) return;
        _equipped.Clear();
        Debug.Log("[AccessoryEffectRuntime] 已清空饰品运行态");
    }

    /// <summary>某件饰品当前是否装着，以及等级。</summary>
    public static bool TryGetLevel(string upgradeId, out int level)
    {
        level = 0;
        if (string.IsNullOrEmpty(upgradeId)) return false;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var entry = _equipped[i];
            if (entry.definition == null || entry.definition.upgradeId != upgradeId) continue;
            level = entry.level;
            return true;
        }
        return false;
    }

    // ── 拉取式读数（每次查询现算，不在装备时累加）────────────────────

    /// <summary>
    /// **武器攻击力 +X**（小数）：攻击护符（无条件）、无伤（满血）、狂战士（按缺失比例）汇总到这里。
    /// 只被武器伤害读取；被动 / 道具不走这条。
    /// </summary>
    public static float AttackPowerPercent
    {
        get
        {
            float sum = 0f;
            bool fullHealth = IsFullHealth();
            for (int i = 0; i < _equipped.Count; i++)
            {
                var entry = _equipped[i];
                if (entry.definition == null) continue;
                switch (entry.definition.effectType)
                {
                    case AccessoryEffectTypes.AttackPercent:
                        sum += entry.config.attackPowerPercent;
                        break;
                    case AccessoryEffectTypes.FullHealthAttackPercent:
                        if (fullHealth) sum += entry.config.fullHealthAttackPowerPercent;
                        break;
                    case AccessoryEffectTypes.Berserk:
                        sum += GetBerserkSteps(entry.config) * entry.config.berserkAttackPowerPercent;
                        break;
                }
            }
            return sum;
        }
    }

    /// <summary>生命上限 +X（力士，小数）：`(基础 + 天赋 + 定值) × (1 + X)`。</summary>
    public static float MaxHealthPercent
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.MaxHealthPercent)
                    sum += e.config.maxHealthPercent;
            }
            return sum;
        }
    }

    /// <summary>武器攻击力定值：霸王手镯把生命上限按比例换成攻击力（向下取整）。</summary>
    public static float AttackPowerFlat
    {
        get
        {
            float sum = 0f;
            float maxHealth = PlayerState.Instance != null ? PlayerState.Instance.MaxHealth : 0f;
            if (maxHealth <= 0f) return 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition == null || e.definition.effectType != AccessoryEffectTypes.LifeToAttack) continue;
                if (e.config.convertPerMaxHealth <= 0f) continue;
                float times = Mathf.Floor(maxHealth / e.config.convertPerMaxHealth);
                sum += times * e.config.convertAttackGain;
            }
            return sum;
        }
    }

    /// <summary>攻击速度 +X（小数）：狂战士的攻速部分。</summary>
    public static float AttackSpeedPercent
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition == null || e.definition.effectType != AccessoryEffectTypes.Berserk) continue;
                sum += GetBerserkSteps(e.config) * e.config.berserkAttackSpeedPercent;
            }
            return sum;
        }
    }

    /// <summary>主动武装冷却缩减 +X（小数），与「专注」同池相加。</summary>
    public static float CooldownReduction
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.CooldownReduction)
                    sum += e.config.cooldownReduction;
            }
            return sum;
        }
    }

    /// <summary>获得经验 +X（小数），与「智慧」同池相加。</summary>
    public static float ExpPercent
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.ExpPercent)
                    sum += e.config.expPercent;
            }
            return sum;
        }
    }

    /// <summary>幸运 +X（小数）：与幸运属性同池相加，属性 / 装备三选一的品质权重读它。</summary>
    public static float LuckPercent
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.LuckPercent)
                    sum += e.config.luckPercent;
            }
            return sum;
        }
    }

    /// <summary>所有持续伤害的倍率（1 = 无加成，1.2 = +20%）。每跳结算。</summary>
    public static float DotMultiplier
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.DamageOverTime)
                    sum += e.config.dotPercent;
            }
            return 1f + sum;
        }
    }

    /// <summary>敌人每次受到直接伤害后，减伤下降的幅度（小数）。</summary>
    public static float ShredPerHitPercent
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.Shred)
                    sum += e.config.shredPerHitPercent;
            }
            return sum;
        }
    }

    /// <summary>减伤最多被削到 -X（小数）。没有嵌伤饰品时为 0。</summary>
    public static float ShredCapPercent
    {
        get
        {
            float cap = 0f;
            for (int i = 0; i < _equipped.Count; i++)
            {
                var e = _equipped[i];
                if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.Shred)
                    cap = Mathf.Max(cap, e.config.shredCapPercent);
            }
            return cap;
        }
    }

    /// <summary>
    /// 精密手镯：按**一次手势攻击**实际伤害到的敌人数 N 返回伤害倍率。
    /// N=1 → ×(1+2X)；N≥2 → ×(1+X/N)；N=0 或没有该饰品 → 1。
    /// </summary>
    public static float PrecisionMultiplier(int targetCount)
    {
        if (targetCount <= 0) return 1f;
        float x = 0f;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var e = _equipped[i];
            if (e.definition != null && e.definition.effectType == AccessoryEffectTypes.Precision)
                x += e.config.singleTargetBonusPercent;
        }
        if (x <= 0f) return 1f;
        return targetCount == 1 ? 1f + 2f * x : 1f + x / targetCount;
    }

    /// <summary>装备了炼狱导管时返回 true，并给出减少的冷却秒数 / 灼烧比例 / 持续时间。</summary>
    public static bool TryGetInfernalConduit(out float cooldownSeconds, out float burnPercent, out float burnDuration)
    {
        cooldownSeconds = 0f;
        burnPercent = 0f;
        burnDuration = 0f;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var e = _equipped[i];
            if (e.definition == null || e.definition.effectType != AccessoryEffectTypes.InfernalConduit) continue;
            cooldownSeconds = e.config.onHitCooldownSeconds;
            burnPercent = e.config.burnPercentOfHit;
            burnDuration = e.config.burnDurationSeconds;
            return true;
        }
        return false;
    }

    /// <summary>每次手势攻击开始时调用：允许炼狱导管触发一次。</summary>
    public static void BeginAttackGesture()
    {
        _infernalTriggeredThisGesture = false;
    }

    /// <summary>
    /// 玩家命中后调用（由 `HitFeedbackManager` 统一分发）。
    /// 灼烧按**每个被命中的敌人各自受到的伤害**施加；减冷却每次手势最多一次。
    /// </summary>
    public static void HandlePlayerHit(Enemy enemy, float damage, HitFeedbackSource source)
    {
        if (enemy == null || damage <= 0f) return;
        // 「攻击或技能命中」：只认武器攻击与主动技能；被动 / 道具 / DoT / 幻影 / 大招不触发
        if (source != HitFeedbackSource.BasicAttack && source != HitFeedbackSource.ActiveSkill) return;

        if (!TryGetInfernalConduit(out float cooldownSeconds, out float burnPercent, out float burnDuration))
            return;

        if (burnPercent > 0f && burnDuration > 0f && enemy.state != EnemyState.Dead)
        {
            // 灼烧状态按「总伤害 / 跳数」分摊，且要求每跳至少 1；
            // 低伤害命中时百分比会被整除成 0 ⇒ 这里兜底到「跳数」，保证至少有 1 点/跳。
            int ticks = Mathf.Max(1, Mathf.CeilToInt(burnDuration / EnemyStatusBurn.TickInterval));
            int total = Mathf.Max(ticks, Mathf.RoundToInt(damage * burnPercent));
            EnemyStatusBurn.ApplyTo(enemy, total, burnDuration);
        }

        if (cooldownSeconds > 0f && TryConsumeInfernalTrigger())
            ActiveSkillInventory.Instance?.ReduceCooldowns(cooldownSeconds);
    }

    private static bool TryConsumeInfernalTrigger()
    {
        if (_infernalTriggeredThisGesture) return false;
        _infernalTriggeredThisGesture = true;
        return true;
    }

    // ── 防身：复活次数 ───────────────────────────────────────

    /// <summary>消耗一次饰品复活；返回被消耗的饰品与回复比例。</summary>
    public static bool TryConsumeRevive(out UpgradeDefinition usedDefinition, out float healPercent)
    {
        usedDefinition = null;
        healPercent = 0f;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var e = _equipped[i];
            if (e.definition == null || e.definition.effectType != AccessoryEffectTypes.ReviveCharges) continue;
            if (e.reviveChargesRemaining <= 0) continue;
            e.reviveChargesRemaining--;
            _equipped[i] = e;
            usedDefinition = e.definition;
            healPercent = e.config.reviveHealPercent;
            return true;
        }
        return false;
    }

    /// <summary>某件防身护符剩余次数（用于存档 / 用尽后移除）。</summary>
    public static int GetRemainingRevives(string upgradeId)
    {
        if (string.IsNullOrEmpty(upgradeId)) return 0;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var e = _equipped[i];
            if (e.definition != null && e.definition.upgradeId == upgradeId && e.definition.effectType == AccessoryEffectTypes.ReviveCharges)
                return e.reviveChargesRemaining;
        }
        return 0;
    }

    /// <summary>读档恢复剩余次数（在 ApplyUpgrade 重放之后调用）。</summary>
    public static void SetRemainingRevives(string upgradeId, int remaining)
    {
        if (string.IsNullOrEmpty(upgradeId)) return;
        for (int i = 0; i < _equipped.Count; i++)
        {
            var e = _equipped[i];
            if (e.definition == null || e.definition.upgradeId != upgradeId) continue;
            if (e.definition.effectType != AccessoryEffectTypes.ReviveCharges) continue;
            e.reviveChargesRemaining = Mathf.Max(0, remaining);
            _equipped[i] = e;
            return;
        }
    }

    // ── 内部 ────────────────────────────────────────────────

    private static bool IsFullHealth()
    {
        var ps = PlayerState.Instance;
        if (ps == null) return false;
        float max = ps.MaxHealth;
        return max > 0f && ps.currentHealth >= max - 0.01f;
    }

    /// <summary>狂战士：当前缺失生命比例能折成几档（向下取整）。</summary>
    private static float GetBerserkSteps(AccessoryLevelConfig config)
    {
        if (config.berserkPerMissingPercent <= 0f) return 0f;
        var ps = PlayerState.Instance;
        if (ps == null) return 0f;
        float max = ps.MaxHealth;
        if (max <= 0f) return 0f;
        float missing = 1f - Mathf.Clamp01(ps.currentHealth / max);
        float cap = config.berserkMaxMissingPercent > 0f ? config.berserkMaxMissingPercent : 1f;
        float counted = Mathf.Min(missing, cap);
        return Mathf.Floor(counted / config.berserkPerMissingPercent);
    }

    /// <summary>调试 / 自检用：当前饰品列表。</summary>
    public static string Describe()
    {
        if (_equipped.Count == 0) return "(无饰品)";
        var sb = new StringBuilder();
        for (int i = 0; i < _equipped.Count; i++)
        {
            var entry = _equipped[i];
            if (i > 0) sb.Append("；");
            sb.Append(entry.definition != null ? entry.definition.upgradeId : "(null)");
            sb.Append(" Lv.").Append(entry.level);
            sb.Append(" type=").Append(entry.definition != null ? entry.definition.effectType : "?");
        }
        return sb.ToString();
    }
}
