using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
    /// UpgradeEffectManager 的**升级应用与派发**：ApplyUpgrade（按 category 路由）、行为型执行器注册表、
    /// 数值型效果应用、玩家状态同步。
    ///
    /// 按机制从 <c>UpgradeEffectManager.cs</c> 拆出（2026-10-22，partial 分文件）。
    /// partial class 与 UpgradeEffectManager.cs **同类型**，行为完全一致。
    /// 扩展点：新的局内升级机制走「注册表」，不要往 ApplyUpgrade 的分派里加分支。
    /// </summary>

public partial class UpgradeEffectManager : MonoBehaviour, IStatModifierApplier
{
    /// <summary>注册行为型效果执行器</summary>
    public void RegisterExecutor(string effectType, IEffectExecutor executor)
    {
        _executors[effectType] = executor;
    }

    /// <summary>注销行为型效果执行器</summary>
    public void UnregisterExecutor(string effectType)
    {
        _executors.Remove(effectType);
    }

    /// <summary>
    /// 应用升级奖励 — 由 UpgradeChoiceManager 在玩家选择后调用
    /// </summary>
    public void ApplyUpgrade(UpgradeDefinition def)
    {
        if (def == null) return;

        if (def.category == UpgradeCategory.ActiveSkill)
        {
            if (!(def is ActiveSkillDefinition activeSkill))
            {
                Debug.LogWarning($"[UpgradeEffectManager] {def.name} 标记为 ActiveSkill，但资产类型不是 ActiveSkillDefinition");
                return;
            }
            if (ActiveSkillInventory.Instance == null || !ActiveSkillInventory.Instance.UsesActiveSkills)
                return;
            if (!ActiveSkillInventory.Instance.AcquireOrUpgrade(activeSkill, out int activeSkillLevel))
                return;

            SyncToPlayerState(def, activeSkillLevel);
            OnUpgradeApplied?.Invoke(def, activeSkillLevel);
            Debug.Log($"[UpgradeEffectManager] 获得主动技能 {def.displayName} Lv.{activeSkillLevel}");
            return;
        }

        // V1 道具型：路由到 ItemInventory
        if (def.category == UpgradeCategory.Item && !string.IsNullOrEmpty(def.gestureId))
        {
            if (ItemInventory.Instance == null)
            {
                Debug.LogWarning("[UpgradeEffectManager] ItemInventory 未找到，道具无法添加");
                return;
            }
            if (!ItemInventory.Instance.CanAdd(def))
            {
                // 道具栏满 → 弹出弃置弹窗
                var entries = new List<ItemEntry>(ItemInventory.Instance.Entries);
                var discardPrompt = CombatPresenters.ItemDiscard;
                if (discardPrompt == null)
                {
                    Debug.LogWarning("[UpgradeEffectManager] 弃置弹窗未登记（呈现层未加载），放弃新道具");
                    return;
                }
                discardPrompt.Show(entries, def, result =>
                {
                    if (!result.DiscardNew && ItemInventory.Instance.DiscardEntryById(result.EntryId))
                    {
                        ItemInventory.Instance.AddItem(def);
                        SyncToPlayerState(def, 0);
                        OnUpgradeApplied?.Invoke(def, 0);
                    }
                });
                return;
            }
            if (!ItemInventory.Instance.AddItem(def)) return;

            SyncToPlayerState(def, 0); // level=0 标记为道具型（PlayerState 中不追踪等级）
            OnUpgradeApplied?.Invoke(def, 0);
            return;
        }

        // 常驻饰品（2026-11-26）：按变体可见等级装备，不做 +1 / 不继承旧等级。
        // 走 ApplyUpgradeAtLevel 而不是往下落到触发模块 —— Accessory 不周期触发。
        if (def.category == UpgradeCategory.Accessory)
        {
            ApplyUpgradeAtLevel(def, Mathf.Max(1, def.visibleLevel));
            return;
        }

        // 被动攻击型：根据 category 路由到对应的触发模块
        if (def.category == UpgradeCategory.AttackPassive || def.category == UpgradeCategory.TimedPassive)
        {
            int currentLevel = _appliedUpgrades.TryGetValue(def.upgradeId, out int lv) ? lv : 0;
            int newLevel = currentLevel + 1;
            int passiveCap = GetEffectiveMaxLevel(def);
            if (newLevel > passiveCap)
            {
                Debug.LogWarning($"[UpgradeEffectManager] {def.upgradeId} 已达最大等级 {passiveCap}，跳过");
                return;
            }
            _appliedUpgrades[def.upgradeId] = newLevel;
            SyncToPlayerState(def, newLevel);
            // ★ 只有**机制型被动**占被动槽（2026-11-16）：数值类（属性）不占槽
            if (currentLevel == 0) _passiveSlotUsers++;

            RegisterPassiveAtLevel(def, newLevel);

            OnUpgradeApplied?.Invoke(def, newLevel);
            Debug.Log($"[UpgradeEffectManager] 应用被动 {def.displayName} Lv.{newLevel} category={def.category} effectType={def.effectType}");
            return;
        }

        // **属性按 kindId 累计**（2026-11-26）：一种属性只有一条记录，普通/精良/传说变体共用。
        bool isAttribute = UpgradeRewardClassifier.IsAttribute(def);
        string levelKey = isAttribute ? def.KindId : def.upgradeId;

        int currentNumericLevel = _appliedUpgrades.TryGetValue(levelKey, out int ln) ? ln : 0;
        int newNumericLevel = currentNumericLevel + 1;

        if (!isAttribute)
        {
            int numericCap = GetEffectiveMaxLevel(def);
            if (newNumericLevel > numericCap)
            {
                Debug.LogWarning($"[UpgradeEffectManager] {def.upgradeId} 已达最大等级 {numericCap}，跳过");
                return;
            }
        }

        _appliedUpgrades[levelKey] = newNumericLevel;
        if (isAttribute) _attributeKindByUpgradeId[def.upgradeId] = def.KindId;
        ApplyNumericEffect(def, newNumericLevel);

        // 同步到 PlayerState（保持两份记录一致）
        SyncToPlayerState(def, newNumericLevel);

        if (_executors.TryGetValue(def.effectType, out var executor))
            executor.Execute(def, newNumericLevel);

        OnUpgradeApplied?.Invoke(def, newNumericLevel);

        Debug.Log($"[UpgradeEffectManager] 应用 {def.displayName} Lv.{newNumericLevel} (effectType={def.effectType})");
    }
    /// <summary>
    /// **按指定等级装备一件占槽饰品**（2026-11-25）——影之武装 / 饰品变体用。
    ///
    /// 与 <see cref="ApplyUpgrade"/> 的区别：**不做 +1、不继承旧等级、不合成**；
    /// 直接用变体资产上的可见等级生效（同款换品质 / 等级也是“换成新的这一件”，不是升级）。
    /// 已装备同款时调用方应先拆旧（见 <see cref="EquipmentLoadout.TryReplace"/>），
    /// 这里只负责把**这一件变体**登记到指定等级。
    /// </summary>
    /// <returns>登记成功返回 true；类别不支持 / 等级超出该变体的数据行数返回 false（并报错）。</returns>
    public bool ApplyUpgradeAtLevel(UpgradeDefinition def, int level)
    {
        if (def == null || level < 1) return false;
        if (!UpgradeCategoryRules.OccupiesPassiveSlot(def.category))
        {
            Debug.LogError($"[UpgradeEffectManager] {def.upgradeId} 不是占被动槽的饰品（category={def.category}），不能按等级装备");
            return false;
        }

        int rows = def.GetAvailableLevelCount();
        if (rows > 0 && level > rows)
        {
            Debug.LogError($"[UpgradeEffectManager] {def.upgradeId} 可见等级 Lv.{level} 超出等级数据行数 {rows}，拒绝装备（配置错误）");
            return false;
        }
        if (rows <= 0 && level > Mathf.Max(1, def.maxLevel))
        {
            Debug.LogError($"[UpgradeEffectManager] {def.upgradeId} 没有逐级数据时可见等级 Lv.{level} 不能超过 maxLevel（{Mathf.Max(1, def.maxLevel)}）");
            return false;
        }

        bool alreadyApplied = _appliedUpgrades.TryGetValue(def.upgradeId, out int previous);
        _appliedUpgrades[def.upgradeId] = level;
        if (!alreadyApplied || previous <= 0) _passiveSlotUsers++;

        float maxHealthBefore = PlayerState.Instance != null ? PlayerState.Instance.MaxHealth : 0f;
        SyncToPlayerState(def, level);
        RegisterPassiveAtLevel(def, level);
        ApplyAccessoryMaxHealthDelta(def, maxHealthBefore);
        OnUpgradeApplied?.Invoke(def, level);
        Debug.Log($"[UpgradeEffectManager] 装备饰品 {def.displayName}（{def.quality} Lv.{level}，kind={def.KindId}）");
        return true;
    }

    /// <summary>
    /// 饰品改变生命上限（力士）后，把**当前血量**按增量同步：
    /// 上限涨 → 补同样多的血；上限跌 → 扣同样多，并夹在 [1, 新上限]。
    /// </summary>
    private static void ApplyAccessoryMaxHealthDelta(UpgradeDefinition def, float maxHealthBefore)
    {
        if (def == null || def.category != UpgradeCategory.Accessory) return;
        var ps = PlayerState.Instance;
        if (ps == null) return;
        float after = ps.MaxHealth;
        float delta = after - maxHealthBefore;
        if (Mathf.Approximately(delta, 0f)) return;
        if (delta > 0f)
        {
            ps.OnMaxHealthBonusAdded(delta);
        }
        else
        {
            ps.currentHealth = Mathf.Clamp(ps.currentHealth + delta, 1f, after);
            ps.OnHealthChanged?.Invoke(ps.currentHealth, after);
        }
    }

    /// <summary>按 category / effectType 把被动注册到指定等级（ApplyUpgrade 与 ApplyUpgradeAtLevel 共用）。</summary>
    private void RegisterPassiveAtLevel(UpgradeDefinition def, int level)
    {
        // 常驻饰品：登记到拉取式运行态，不进触发模块（2026-11-26）。
        if (def.category == UpgradeCategory.Accessory)
        {
            AccessoryEffectRuntime.Equip(def, level);
            return;
        }

        if (def.category == UpgradeCategory.TimedPassive)
        {
            if (TimedPassiveModule.Instance != null)
                TimedPassiveModule.Instance.Register(def, level);
            else
                Debug.LogWarning("[UpgradeEffectManager] TimedPassiveModule 未找到");
        }
        else if (def.effectType == "charge_hit_shockwave")
        {
            _chargeHitShockwaveDefinition = def;
            _chargeHitShockwaveLevel = level;
        }
        else
        {
            if (PassiveTriggerModule.Instance != null)
                PassiveTriggerModule.Instance.Register(def, level);
            else
                Debug.LogWarning("[UpgradeEffectManager] PassiveTriggerModule 未找到");
        }
    }

    private void SyncToPlayerState(UpgradeDefinition def, int level)
    {
        var ps = PlayerState.Instance;
        if (ps == null) return;

        bool isAttribute = UpgradeRewardClassifier.IsAttribute(def);
        for (int i = 0; i < ps.acquiredUpgrades.Count; i++)
        {
            var acquired = ps.acquiredUpgrades[i];
            if (acquired == null || acquired.definition == null) continue;
            bool same = isAttribute
                ? acquired.definition.KindId == def.KindId   // 属性：同种类共用一条记录，记录最新变体
                : acquired.definition == def;
            if (!same) continue;
            acquired.currentLevel = level;
            if (isAttribute) acquired.definition = def;
            return;
        }
        ps.acquiredUpgrades.Add(new UpgradeAcquired { definition = def, currentLevel = level });
    }

    // ── 内部 ──

    private void ApplyNumericEffect(UpgradeDefinition def, int level)
        {
            // 属性没有单卡次数上限：超过等级行数时重复最后一行，不退回旧字段（2026-11-26）。
            var cfg = UpgradeRewardClassifier.IsAttribute(def)
                ? def.GetNumericConfigClamped(level)
                : def.GetNumericConfig(level);
    
            // 扩展点：数值型效果走注册表；未注册的 effectType 不做任何处理
            //（与改造前 switch 无匹配分支的语义一致）。
            if (_numericAppliers.TryGetValue(def.effectType, out var applier))
                applier.Apply(def, level, cfg);
        }
    
        /// <summary>注册内置的默认应用器（数值型 effectType + 描述兼底）。</summary>
        private void RegisterDefaultAppliers()
        {
            var defaultNumeric = new DefaultUpgradeNumericApplier(this);
            for (int i = 0; i < DefaultUpgradeNumericApplier.EffectTypes.Length; i++)
                _numericAppliers[DefaultUpgradeNumericApplier.EffectTypes[i]] = defaultNumeric;
    
            _defaultDescriptionFormatter = new DefaultUpgradeDescriptionFormatter();
        }
    
        // ── IUpgradeStatSink 实现（数值型升级通过它写玩家数值）──
    
        void IUpgradeStatSink.AddDamageMultiplier(float value) => _statLayers.AddAdditive(StatAtk, value);
    
        void IUpgradeStatSink.AddAttackSpeedMultiplier(float value) => _attackSpeedMultiplier += value;
    
        void IUpgradeStatSink.AddMoveSpeedMultiplier(float value) => _moveSpeedMultiplier += value;
    
        void IUpgradeStatSink.AddExpMultiplier(float value) => _expMultiplier += value;

    void IUpgradeStatSink.AddLuck(float value) => _luck += value;
    
        void IUpgradeStatSink.AddItemDropRateBonus(float value) => _itemDropRateBonus += value;
    
        void IUpgradeStatSink.AddItemDamageBonus(float value) => _itemDamageBonus += value;
    
        void IUpgradeStatSink.AddAttackRangeBonus(int value) => _attackRangeBonus += value;
    
        void IUpgradeStatSink.AddAttackDamagePenalty(float value) => _attackDamagePenalty += value;
    
        void IUpgradeStatSink.SetAttackRangeBonus(int value) => _attackRangeBonus = value;
    
        void IUpgradeStatSink.SetAttackDamagePenalty(float value) => _attackDamagePenalty = value;
    
        void IUpgradeStatSink.AddPushWaveDistance(int value) => _pushWaveDistance += value;
    
        void IUpgradeStatSink.AddConvergenceStep(int value) => _convergenceStep += value;
    
        void IUpgradeStatSink.SetConvergenceDamagePercent(float value) => _convergenceDamagePercent = value;
    
        void IUpgradeStatSink.AddChargeDamageReduction(float value) => _chargeDamageReduction += value;
    
        void IUpgradeStatSink.AddActiveSkillCDReduction(float value) => _activeSkillCDReduction += value;

    // ── 角色属性（2026-11-19）──

    void IUpgradeStatSink.AddMaxHealthBonus(float value)
    {
        _maxHealthBonus += value;
        // 生命上限涨了要把**当前血量**一起补上，否则玩家看不到任何变化
        PlayerState.Instance?.OnMaxHealthBonusAdded(value);
    }

    // 攻击力是武器总倍率（基准 100），不再是 atk 的固定值层 —— 2026-11-26 模型 B。
    void IUpgradeStatSink.AddAttackPowerBonus(float value) => _attackPowerFlat += value;

    void IUpgradeStatSink.AddDamageReduction(float value) => _damageReductionBonus += value;

    void IUpgradeStatSink.AddGuardBreakThresholdBonus(float value) => _guardBreakThresholdBonus += value;

    void IUpgradeStatSink.AddCritRate(float value) => _critRate += value;

    void IUpgradeStatSink.AddCritDamage(float value) => _critDamage += value;
    
        void IUpgradeStatSink.ApplyReflectShieldLevel(UpgradeDefinition def, int level)
        {
            if (def.reflectShieldLevels == null || level > def.reflectShieldLevels.Count) return;
            var rsCfg = def.reflectShieldLevels[level - 1];
            // 护盾是玩家侧状态：写入玩家状态容器里的护盾状态。
            var shield = ResolveReflectShieldStatus();
            if (shield == null) return;
            float bonusPercent = rsCfg.enableBonus ? rsCfg.bonusReflectPercent / 100f : 0f;
            shield.Configure(rsCfg.shieldAmount, rsCfg.intervalSeconds, bonusPercent);
        }

        /// <summary>取玩家侧的反伤护盾状态（没有则建一个并登记到玩家状态容器）。</summary>
        private ReflectShieldStatus ResolveReflectShieldStatus()
        {
            var player = PlayerState.Instance;
            if (player == null) return null;
            var status = player.StatusHost.Get(ReflectShieldStatus.Id) as ReflectShieldStatus;
            if (status == null)
            {
                status = new ReflectShieldStatus();
                status.OnConsumed += () => OnReflectShieldConsumed?.Invoke();
                player.StatusHost.Add(status);
            }
            return status;
        }
}