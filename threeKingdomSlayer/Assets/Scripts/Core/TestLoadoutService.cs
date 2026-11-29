using UnityEngine;

/// <summary>
/// **测试配装运行态**（2026-11-26）：把 <see cref="TestLoadoutConfig"/> 里选中的饰品 / 影之武装
/// 在开新局时装备上。
///
/// 为什么是静态服务：
///   · `PlayerState.ResetPlayer` 只依赖一个静态入口，不需要在 Player 上拖引用；
///   · 配置资产由场景里的 <see cref="TestLoadoutApplier"/> 在 Awake 时登记（Inspector 引用，不靠 Resources / 字符串查找）。
///
/// 只用于测试：不绕过槽位上限，不写永久解锁，不影响正式掉落。
/// </summary>
public static class TestLoadoutService
{
    /// <summary>当前场景登记的测试配装（没有 = 不应用）。</summary>
    public static TestLoadoutConfig Config;

    /// <summary>开新局调用：有配置且启用时应用。</summary>
    public static void ApplyIfConfigured()
    {
        if (Config != null && Config.enabled) Apply(Config);
    }

    /// <summary>立即应用一份配置（也供 EditorWindow 在 Play Mode 里手动调用）。</summary>
    public static void Apply(TestLoadoutConfig config)
    {
        if (config == null) return;

        int armOk = 0, armFail = 0, accOk = 0, accFail = 0;

        var inventory = ActiveSkillInventory.Instance;
        if (inventory != null && config.armaments != null)
        {
            for (int i = 0; i < config.armaments.Count; i++)
            {
                var def = config.armaments[i];
                if (def == null) continue;
                if (inventory.IsKindEquipped(def.KindId)) continue;
                if (inventory.TryEquipVariant(def, Mathf.Max(1, def.visibleLevel), out _))
                {
                    armOk++;
                }
                else
                {
                    armFail++;
                    Debug.LogWarning($"[TestLoadout] 影之武装 {def.upgradeId} 装备失败（主动槽已满或同款已在身上）");
                }
            }
        }

        if (config.accessories != null)
        {
            for (int i = 0; i < config.accessories.Count; i++)
            {
                var def = config.accessories[i];
                if (def == null) continue;
                if (AccessoryLoadout.IsKindEquipped(def.KindId)) continue;
                if (AccessoryLoadout.TryEquip(def))
                {
                    accOk++;
                }
                else
                {
                    accFail++;
                    Debug.LogWarning($"[TestLoadout] 饰品 {def.upgradeId} 装备失败（被动槽已满）");
                }
            }
        }

        Debug.Log($"[TestLoadout] 测试配装应用完成：饰品 {accOk} 成功 / {accFail} 失败，影之武装 {armOk} 成功 / {armFail} 失败" +
                  $"（槽位：饰品 {AccessoryLoadout.UsedSlots}/{AccessoryLoadout.Capacity}，" +
                  $"主动 {(inventory != null ? inventory.Entries.Count : 0)}/{(inventory != null ? inventory.Capacity : 0)}）");
    }
}
