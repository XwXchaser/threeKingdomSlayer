/// <summary>
/// **升级分类的槽位语义**（2026-11-26）——单一真源。
///
/// 之前「占不占被动槽」的判定散在 8 处（换装、装备池校验、抽池过滤、效果应用、拆卸…），
/// 每加一种占槽类别都要逐处补 `||`，漏一处就出现「装上了但不算槽 / 拆不掉」。
/// 现在统一问这里。
///
/// | category | 占槽 | 说明 |
/// |---|---|---|
/// | `ActiveSkill` | 主动槽 | 影之武装 |
/// | `AttackPassive` / `TimedPassive` | 被动槽 | 旧饰品（周期 / 计数触发） |
/// | `Accessory` | 被动槽 | 常驻饰品（2026-11-26 新增） |
/// | `Numeric` / `Item` / `Manual` | 不占 | 属性 / V1 道具 / 秘籍 |
/// </summary>
public static class UpgradeCategoryRules
{
    /// <summary>是否占**被动槽**（可换下、计入被动槽上限）。</summary>
    public static bool OccupiesPassiveSlot(UpgradeCategory category)
    {
        return category == UpgradeCategory.AttackPassive
            || category == UpgradeCategory.TimedPassive
            || category == UpgradeCategory.Accessory;
    }

    /// <summary>是否属于**可换装装备**（主动槽或被动槽）。</summary>
    public static bool IsSlotEquipment(UpgradeCategory category)
    {
        return category == UpgradeCategory.ActiveSkill || OccupiesPassiveSlot(category);
    }
}
