using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// **测试配装**（2026-11-26）：进入关卡时自动带上的饰品 / 影之武装，方便验收。
///
/// 只用于测试，不影响正式掉落与解锁：
///   · 饰品仍然受**真实被动槽上限**约束（基础 2 + 天赋）；
///   · 影之武装仍然受**真实主动槽上限**约束；
///   · 超出上限的条目会打 Warning，不会偷偷扩槽。
///
/// 选择入口：菜单 `一夫当关/测试配装（出击自带）`。
/// 应用时机：<see cref="PlayerState.ResetPlayer"/> 清空本局成长后（每次开新关 / 重开都会应用）。
/// 场景里需要有一个 `TestLoadoutApplier` 引用这份资产（Battle 场景已挂）。
/// </summary>
[CreateAssetMenu(fileName = "TestLoadout", menuName = "一夫当关/测试配装")]
public class TestLoadoutConfig : ScriptableObject
{
    [Tooltip("勾上 = 进入关卡时自动装备下面选中的内容；取消勾选 = 不应用（正常开局）。")]
    public bool enabled = true;

    [Header("出击自带 · 饰品（占被动槽）")]
    [Tooltip("按列表顺序装备；超过被动槽上限的部分会失败并打 Warning。")]
    public List<AccessoryDefinition> accessories = new List<AccessoryDefinition>();

    [Header("出击自带 · 影之武装（占主动槽）")]
    [Tooltip("按列表顺序装备；超过主动槽上限的部分会失败并打 Warning。")]
    public List<ActiveSkillDefinition> armaments = new List<ActiveSkillDefinition>();
}
