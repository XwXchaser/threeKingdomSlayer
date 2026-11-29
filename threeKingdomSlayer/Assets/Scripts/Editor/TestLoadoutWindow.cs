using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// **测试配装窗口**（2026-11-26）：勾选出击自带的饰品 / 影之武装，方便验收。
///
/// 用法：
///   1. 菜单 `一夫当关/测试配装（出击自带）` 打开；
///   2. 勾选要带的条目（受真实槽位上限约束）；
///   3. 直接 Play → 开始关卡，`PlayerState.ResetPlayer` 会应用；
///      也可以 Play 中按「立即应用到当前局」。
///
/// 配置写进 `Assets/ScriptableObjects/Equipment/TestLoadout.asset`，
/// 由 Battle 场景里的 `TestLoadoutApplier` 在 Awake 登记（Inspector 引用）。
/// </summary>
public class TestLoadoutWindow : EditorWindow
{
    private const string ConfigPath = "Assets/ScriptableObjects/Equipment/TestLoadout.asset";

    private TestLoadoutConfig _config;
    private readonly List<AccessoryDefinition> _allAccessories = new List<AccessoryDefinition>();
    private readonly List<ActiveSkillDefinition> _allArmaments = new List<ActiveSkillDefinition>();
    private Vector2 _scroll;

    [MenuItem("一夫当关/测试配装（出击自带）")]
    public static void Open()
    {
        var window = GetWindow<TestLoadoutWindow>("测试配装");
        window.minSize = new Vector2(460f, 560f);
        window.Show();
    }

    private void OnEnable()
    {
        EnsureConfig();
    }

    private void OnFocus()
    {
        EnsureConfig();
        RefreshLists();
    }

    private void EnsureConfig()
    {
        _config = AssetDatabase.LoadAssetAtPath<TestLoadoutConfig>(ConfigPath);
        if (_config != null) return;

        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Equipment"))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Equipment");
        _config = ScriptableObject.CreateInstance<TestLoadoutConfig>();
        AssetDatabase.CreateAsset(_config, ConfigPath);
        AssetDatabase.SaveAssets();
        Debug.Log("[TestLoadout] 已创建测试配装资产: " + ConfigPath);
    }

    private void RefreshLists()
    {
        _allAccessories.Clear();
        foreach (var guid in AssetDatabase.FindAssets("t:AccessoryDefinition"))
        {
            var def = AssetDatabase.LoadAssetAtPath<AccessoryDefinition>(AssetDatabase.GUIDToAssetPath(guid));
            if (def != null) _allAccessories.Add(def);
        }
        _allAccessories.Sort((a, b) => string.Compare(a.displayName, b.displayName, System.StringComparison.Ordinal));

        _allArmaments.Clear();
        foreach (var guid in AssetDatabase.FindAssets("t:ActiveSkillDefinition"))
        {
            var def = AssetDatabase.LoadAssetAtPath<ActiveSkillDefinition>(AssetDatabase.GUIDToAssetPath(guid));
            if (def != null) _allArmaments.Add(def);
        }
        _allArmaments.Sort((a, b) => string.Compare(a.displayName, b.displayName, System.StringComparison.Ordinal));
    }

    private void OnGUI()
    {
        if (_config == null) EnsureConfig();
        if (_config == null) return;

        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        EditorGUILayout.HelpBox(
            "勾选后，每次进入关卡（PlayerState.ResetPlayer）自动装备。\n" +
            "• 饰品受真实被动槽上限约束（基础 2 + 天赋）；\n" +
            "• 影之武装受真实主动槽上限约束；\n" +
            "• 超出上限的条目会打 Warning，不会扩槽。\n" +
            "Battle 场景需要挂着 TestLoadoutApplier 并引用本资产。",
            MessageType.Info);

        EditorGUI.BeginChangeCheck();
        bool enabled = EditorGUILayout.ToggleLeft("进入关卡时自动应用测试配装", _config.enabled);
        if (EditorGUI.EndChangeCheck())
        {
            _config.enabled = enabled;
            Dirty();
        }

        EditorGUILayout.Space(6f);
        DrawSection("出击自带 · 饰品", _allAccessories, _config.accessories);
        EditorGUILayout.Space(6f);
        DrawSection("出击自带 · 影之武装", _allArmaments, _config.armaments);

        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField("当前槽位", EditorStyles.boldLabel);
        if (Application.isPlaying)
        {
            int accUsed = AccessoryLoadout.UsedSlots;
            int accCap = AccessoryLoadout.Capacity;
            int armUsed = ActiveSkillInventory.Instance != null ? ActiveSkillInventory.Instance.Entries.Count : 0;
            int armCap = ActiveSkillInventory.Instance != null ? ActiveSkillInventory.Instance.Capacity : 0;
            EditorGUILayout.LabelField($"饰品 {accUsed}/{accCap}    影之武装 {armUsed}/{armCap}");
        }
        else
        {
            EditorGUILayout.LabelField("进入 Play Mode 后显示实时槽位");
        }

        EditorGUILayout.Space(10f);
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("立即应用到当前局", GUILayout.Height(30f)))
            {
                TestLoadoutService.Config = _config;
                TestLoadoutService.Apply(_config);
            }
        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("清空选择"))
        {
            _config.accessories.Clear();
            _config.armaments.Clear();
            Dirty();
        }
        if (GUILayout.Button("刷新列表"))
        {
            RefreshLists();
        }
        if (GUILayout.Button("打开配置资产"))
        {
            Selection.activeObject = _config;
            EditorGUIUtility.PingObject(_config);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField("配置资产", EditorStyles.miniBoldLabel);
        EditorGUILayout.SelectableLabel(ConfigPath, EditorStyles.textField, GUILayout.Height(18f));

        EditorGUILayout.EndScrollView();
    }

    private void DrawSection<T>(string title, List<T> all, List<T> selected) where T : UpgradeDefinition
    {
        if (selected == null) return;
        EditorGUILayout.LabelField($"{title}（已选 {selected.Count}）", EditorStyles.boldLabel);
        if (all.Count == 0)
        {
            EditorGUILayout.LabelField("（没有找到资产）");
            return;
        }

        for (int i = 0; i < all.Count; i++)
        {
            var def = all[i];
            if (def == null) continue;
            bool isSelected = selected.Contains(def);
            string label = $"{def.displayName}   [{def.upgradeId}]  {def.quality} Lv.{def.visibleLevel}";
            bool nowSelected = EditorGUILayout.ToggleLeft(label, isSelected);
            if (nowSelected == isSelected) continue;

            if (nowSelected) selected.Add(def);
            else selected.Remove(def);
            Dirty();
        }
    }

    private void Dirty()
    {
        if (_config == null) return;
        EditorUtility.SetDirty(_config);
        AssetDatabase.SaveAssets();
    }
}
