using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// **饰品定义**（2026-11-26）：占被动槽、**常驻生效**、不周期触发的装备。
///
/// 与旧饰品的区别（`AttackPassive` / `TimedPassive`）：
///   · 旧饰品是「每 N 次攻击 / 每 N 秒触发一次」的机制；
///   · 本类是「装上就一直生效」的常驻件（纯数值、条件数值、事件驱动都走这里）。
///
/// 为什么单独一个资产类型：
///   · 等级数据是**一份命名参数的列表**（`accessoryLevels`），不是 `floatValue/intValue` 的哑字段；
///   · `category = Accessory` 让「占被动槽但不周期触发」成为一等公民，不会被
///     <c>PassiveTriggerModule</c> 当成未知 effectType 丢掉；
///   · 品质 / 可见等级仍只做显示；池内档位与权重在 `EquipmentPoolConfig` 的变体行上。
///
/// 运行态由 <c>AccessoryEffectRuntime</c> 持有：装备 = 登记一个实例，卸下 = 注销，
/// 数值用「拉取」而不是压进只增不减的 `StatLayerModel`。
/// </summary>
[CreateAssetMenu(fileName = "AccessoryDefinition", menuName = "一夫当关/饰品定义")]
public class AccessoryDefinition : UpgradeDefinition
{
    [Header("饰品每级参数（index 0 = Lv1，填到第几行就能装备到几级）")]
    public List<AccessoryLevelConfig> accessoryLevels = new List<AccessoryLevelConfig>();

    /// <summary>等级数据行数（装备变体的可见等级不能超过它）。</summary>
    public override int GetAvailableLevelCount()
    {
        return accessoryLevels != null ? accessoryLevels.Count : 0;
    }

    /// <summary>取指定等级的配置；越界时夹到有效范围（没有行时返回默认值）。</summary>
    public AccessoryLevelConfig GetAccessoryConfig(int level)
    {
        if (accessoryLevels == null || accessoryLevels.Count == 0) return default;
        int index = Mathf.Clamp(level, 1, accessoryLevels.Count) - 1;
        return accessoryLevels[index];
    }
}

/// <summary>
/// 饰品的 effectType 常量（单一真源）。
/// 运行时分派、卡文填充、数值表展示都从这里取，避免各写一份字符串。
/// </summary>
public static class AccessoryEffectTypes
{
    /// <summary>攻击力 +X%（无条件，只作用于玩家武器伤害）。</summary>
    public const string AttackPercent = "accessory_attack_percent";

    /// <summary>满血时攻击力 +X%（无伤护符）。</summary>
    public const string FullHealthAttackPercent = "accessory_full_health_attack_percent";

    /// <summary>按缺失生命分档的攻击力 / 攻速（狂战士护符）。</summary>
    public const string Berserk = "accessory_berserk";

    /// <summary>生命上限 +X%（力士护符）。</summary>
    public const string MaxHealthPercent = "accessory_max_health_percent";

    /// <summary>生命上限按比例转化为武器攻击力定值（霸王手镯）。</summary>
    public const string LifeToAttack = "accessory_life_to_attack";

    /// <summary>主动武装冷却缩减 +X%（冷却护符）。</summary>
    public const string CooldownReduction = "accessory_cooldown_reduction";

    /// <summary>获得经验 +X%（升级护符）。</summary>
    public const string ExpPercent = "accessory_exp_percent";

    /// <summary>所有持续伤害 +X%（持续伤害护符）。</summary>
    public const string DamageOverTime = "accessory_dot_percent";

    /// <summary>敌人减伤逐次下降（嵌伤护符）。</summary>
    public const string Shred = "accessory_shred";

    /// <summary>命中减主动冷却 + 附带灼烧（炼狱导管）。</summary>
    public const string InfernalConduit = "accessory_infernal_conduit";

    /// <summary>按一次手势攻击的受伤敌人数调整伤害（精密手镯）。</summary>
    public const string Precision = "accessory_precision";

    /// <summary>额外复活次数（防身护符）。</summary>
    public const string ReviveCharges = "accessory_revive_charges";

    /// <summary>幸运 +X%（幸运护符）：抬高属性 / 装备三选一的精良与传说品质权重。</summary>
    public const string LuckPercent = "accessory_luck_percent";
}

/// <summary>
/// 饰品每级参数。**一项饰品只填自己用到的字段**，其余保持 0。
/// 百分比一律用小数（0.1 = 10%）。
/// </summary>
[Serializable]
public struct AccessoryLevelConfig
{
    [Header("武器攻击力（攻击护符 / 无伤 / 狂战士）")]
    [Tooltip("攻击力 +X（小数）。攻击力是武器总倍率，基准 100；只作用于玩家武器伤害。")]
    public float attackPowerPercent;

    [Tooltip("满血时才生效的攻击力 +X（无伤护符）。")]
    public float fullHealthAttackPowerPercent;

    [Header("狂战士")]
    [Tooltip("每损失多少比例的生命（0.1 = 每 10%）结算一档。")]
    public float berserkPerMissingPercent;

    [Tooltip("每档攻击力 +X（小数）。")]
    public float berserkAttackPowerPercent;

    [Tooltip("每档攻击速度 +X（小数）。")]
    public float berserkAttackSpeedPercent;

    [Tooltip("最多计算到多少缺失比例（1 = 100%）。")]
    public float berserkMaxMissingPercent;

    [Header("生命上限（力士）")]
    [Tooltip("生命上限 +X（小数）：(基础 + 天赋 + 定值) × (1 + X)。")]
    public float maxHealthPercent;

    [Header("冷却 / 经验")]
    [Tooltip("主动武装冷却缩减 +X（小数），与「专注」同池相加。")]
    public float cooldownReduction;

    [Tooltip("获得经验 +X（小数），与「智慧」同池相加。")]
    public float expPercent;

    [Tooltip("幸运 +X（小数）：抬高属性/装备三选一的精良与传说品质权重，与幸运属性同池相加。")]
    public float luckPercent;

    [Header("持续伤害")]
    [Tooltip("所有玩家来源的持续伤害 +X（小数），每跳结算。")]
    public float dotPercent;

    [Header("嵌伤")]
    [Tooltip("敌人每次受到直接伤害后，其减伤 -X（小数）。")]
    public float shredPerHitPercent;

    [Tooltip("最多把减伤降到 -X（小数，负值 = 受伤增加）。")]
    public float shredCapPercent;

    [Header("霸王：生命上限转化为攻击力")]
    [Tooltip("每多少点生命上限换一次攻击力（向下取整）。")]
    public float convertPerMaxHealth;

    [Tooltip("每次换到的攻击力点数。")]
    public float convertAttackGain;

    [Header("防身：复活")]
    [Tooltip("额外复活次数（先消耗饰品的次数）。")]
    public int reviveCharges;

    [Tooltip("每次复活恢复最大生命的百分比（小数）。")]
    public float reviveHealPercent;

    [Header("精密")]
    [Tooltip("单目标时的攻击力加成 X（小数）：N=1 → ×(1+2X)，N≥2 → ×(1+X/N)。")]
    public float singleTargetBonusPercent;

    [Header("炼狱导管")]
    [Tooltip("每次手势攻击命中后，所有主动武装剩余冷却 -X 秒（每次手势最多一次）。")]
    public float onHitCooldownSeconds;

    [Tooltip("灼烧总量 = 本次实际伤害 × X（小数）。")]
    public float burnPercentOfHit;

    [Tooltip("灼烧持续时间（秒）。")]
    public float burnDurationSeconds;
}
