/// <summary>
/// **属性升级的主分类**（2026-11-26）——只用于属性（`statId` 非空），不参与数值计算。
///
/// 分类是**元数据**：编辑器总表、卡片分组、后续池规则的读取入口。
/// 与 <see cref="UpgradeCategory"/>（奖励形态：数值 / 道具 / 被动 / 主动）是两个维度，
/// 不要互相替代（2026-11-19 已经踩过「用 category 兼表属性」的坑）。
/// </summary>
public enum AttributeCategory
{
    /// <summary>未分类（非属性 / 待定）。</summary>
    Unspecified = 0,

    /// <summary>攻击：伤害 / 攻击力 / 攻速 / 暴击 / 射程。</summary>
    Offense = 1,

    /// <summary>生存：生命 / 减伤 / 破防阈值 / 蓄力减伤。</summary>
    Defense = 2,

    /// <summary>节奏：冷却缩减 / 经验等成长与释放节奏。</summary>
    Tempo = 3,

    /// <summary>辅助：掉落 / 道具 / 后续移速、暗源等。</summary>
    Utility = 4,
}
