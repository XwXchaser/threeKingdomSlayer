using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// **无尽关内容表**的编辑器（2026-11-29，基底 → 圈 → 节点 → 配置池）。
///
/// 你要做的只有三件事：
///   ① 选基底（现在只有一个）；
///   ② 在对应圈里给节点加「配置」（StageConfig），同一节点多张 = 该圈随机抽一张；
///   ③ 下一圈不想配就留空 = 自动沿用上一圈。
///
/// 「从上一圈复制」会复制出一份独立资产 `Endless_{节点}_C{圈}.asset` 并接到本圈，
/// 改那份资产不会影响上一圈。
/// </summary>
[CustomEditor(typeof(EndlessContentTable))]
public class EndlessContentTableEditor : Editor
{
    private const string BattleFolder = "Assets/RouteData/Endless/Battles";
    private const string StoryNodeFolder = "Assets/RouteData/ChangbanpoScroll/Nodes";

    public override void OnInspectorGUI()
    {
        var table = (EndlessContentTable)target;

        EditorGUILayout.HelpBox(
            "结构：基底 → 圈 → 节点 → 配置池。\n" +
            "空 = 沿用上一圈；多张 = 该圈随机抽一张；「从上一圈复制」会生成独立资产。",
            MessageType.Info);

        Undo.RecordObject(table, "编辑无尽关内容表");

        DrawBaseRotation(table);

        for (int b = 0; b < table.bases.Count; b++)
        {
            var baseEntry = table.bases[b];
            if (baseEntry == null) continue;
            DrawBase(table, baseEntry, b);
        }

        if (GUILayout.Button("＋ 添加基底"))
            table.bases.Add(new EndlessContentTable.BaseEntry());

        if (GUI.changed)
        {
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
        }
    }

    private void DrawBaseRotation(EndlessContentTable table)
    {
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("圈 → 基底（自动轮换）", EditorStyles.boldLabel);

        if (table.baseRotation == null) table.baseRotation = new List<string>();

        for (int i = 0; i < table.baseRotation.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("第 " + (i + 1) + " 圈", GUILayout.Width(70));
            table.baseRotation[i] = EditorGUILayout.TextField(table.baseRotation[i]);
            if (GUILayout.Button("移除", GUILayout.Width(44)))
            {
                table.baseRotation.RemoveAt(i);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("＋ 添加下一圈基底"))
        {
            table.baseRotation.Add(table.bases.Count > 0 ? table.bases[0].baseId : "changbanpo");
        }
        EditorGUILayout.Space(6);
    }

    private void DrawBase(EndlessContentTable table, EndlessContentTable.BaseEntry baseEntry, int baseIndex)
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("基底", GUILayout.Width(34));
        baseEntry.baseId = EditorGUILayout.TextField(baseEntry.baseId);
        baseEntry.displayName = EditorGUILayout.TextField(baseEntry.displayName);
        if (GUILayout.Button("删除基底", GUILayout.Width(70)))
        {
            table.bases.RemoveAt(baseIndex);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
            return;
        }
        EditorGUILayout.EndHorizontal();

        if (baseEntry.circles == null) baseEntry.circles = new List<EndlessContentTable.CirclePlan>();

        for (int c = 0; c < baseEntry.circles.Count; c++)
        {
            if (baseEntry.circles[c] == null) baseEntry.circles[c] = new EndlessContentTable.CirclePlan();
            DrawCircle(table, baseEntry, c);
        }

        if (GUILayout.Button("＋ 添加下一圈（第 " + (baseEntry.circles.Count + 1) + " 圈）"))
            baseEntry.circles.Add(new EndlessContentTable.CirclePlan());

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(4);
    }

    private void DrawCircle(EndlessContentTable table, EndlessContentTable.BaseEntry baseEntry, int circleIndex)
    {
        var plan = baseEntry.circles[circleIndex];
        int circle = circleIndex + 1;

        EditorGUILayout.BeginVertical("helpbox");

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("第 " + circle + " 圈", EditorStyles.boldLabel, GUILayout.Width(70));
        if (GUILayout.Button("＋ 添加节点", GUILayout.Width(90)))
            plan.nodes.Add(new EndlessContentTable.NodePool { nodeId = "N1" });
        if (GUILayout.Button("删除本圈", GUILayout.Width(70)))
        {
            baseEntry.circles.RemoveAt(circleIndex);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
            return;
        }
        EditorGUILayout.EndHorizontal();

        if (plan.nodes == null) plan.nodes = new List<EndlessContentTable.NodePool>();

        for (int n = 0; n < plan.nodes.Count; n++)
        {
            var pool = plan.nodes[n];
            if (pool == null) continue;
            DrawNodePool(table, baseEntry, plan, pool, circleIndex, n);
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(3);
    }

    private void DrawNodePool(EndlessContentTable table,
        EndlessContentTable.BaseEntry baseEntry, EndlessContentTable.CirclePlan plan,
        EndlessContentTable.NodePool pool, int circleIndex, int nodeIndex)
    {
        int circle = circleIndex + 1;

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("节点", GUILayout.Width(30));
        pool.nodeId = EditorGUILayout.TextField(pool.nodeId, GUILayout.Width(60));

        if (pool.configs.Count == 0)
        {
            EditorGUILayout.LabelField(DescribeInherited(table, baseEntry, pool.nodeId, circleIndex), EditorStyles.miniLabel);
        }
        else if (pool.configs.Count > 1)
        {
            EditorGUILayout.LabelField("（" + pool.configs.Count + " 张 → 本圈随机）", EditorStyles.miniLabel);
        }

        if (GUILayout.Button("＋ 配置", GUILayout.Width(64))) pool.configs.Add(null);
        if (GUILayout.Button("从上一圈复制", GUILayout.Width(100)))
            DuplicateFromPrevious(table, baseEntry, pool, circleIndex);
        if (GUILayout.Button("删除节点", GUILayout.Width(70)))
        {
            plan.nodes.RemoveAt(nodeIndex);
            EditorGUILayout.EndHorizontal();
            return;
        }
        EditorGUILayout.EndHorizontal();

        for (int c = 0; c < pool.configs.Count; c++)
        {
            EditorGUILayout.BeginHorizontal();
            pool.configs[c] = (StageConfig)EditorGUILayout.ObjectField("  配置 " + (c + 1), pool.configs[c], typeof(StageConfig), false);
            if (GUILayout.Button("定位", GUILayout.Width(44)))
                EditorGUIUtility.PingObject(pool.configs[c]);
            if (GUILayout.Button("移除", GUILayout.Width(44)))
            {
                pool.configs.RemoveAt(c);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private string DescribeInherited(EndlessContentTable table, EndlessContentTable.BaseEntry baseEntry, string nodeId, int circleIndex)
    {
        for (int i = circleIndex - 1; i >= 0; i--)
        {
            var plan = baseEntry.circles[i];
            if (plan == null || plan.nodes == null) continue;
            for (int n = 0; n < plan.nodes.Count; n++)
            {
                var p = plan.nodes[n];
                if (p == null || p.nodeId != nodeId || p.configs == null) continue;
                for (int c = 0; c < p.configs.Count; c++)
                    if (p.configs[c] != null) return "空 → 沿用第 " + (i + 1) + " 圈：" + p.configs[c].name;
            }
        }
        return "空 → 用剧情关节点的第一张卡";
    }

    /// <summary>把上一圈（或剧情关）的配置复制成独立资产，接到本圈。</summary>
    private void DuplicateFromPrevious(EndlessContentTable table, EndlessContentTable.BaseEntry baseEntry,
        EndlessContentTable.NodePool pool, int circleIndex)
    {
        int circle = circleIndex + 1;
        StageConfig source = null;

        for (int i = circleIndex - 1; i >= 0 && source == null; i--)
        {
            var plan = baseEntry.circles[i];
            if (plan == null || plan.nodes == null) continue;
            for (int n = 0; n < plan.nodes.Count; n++)
            {
                var p = plan.nodes[n];
                if (p == null || p.nodeId != pool.nodeId || p.configs == null) continue;
                for (int c = 0; c < p.configs.Count; c++)
                    if (p.configs[c] != null) { source = p.configs[c]; break; }
                if (source != null) break;
            }
        }

        if (source == null)
        {
            var nodeAsset = AssetDatabase.LoadAssetAtPath<FakeRouteNodeConfig>(StoryNodeFolder + "/Node_" + pool.nodeId + ".asset");
            if (nodeAsset != null && nodeAsset.battleEntries != null)
            {
                for (int i = 0; i < nodeAsset.battleEntries.Count; i++)
                {
                    var e = nodeAsset.battleEntries[i];
                    if (e != null && e.battleConfig != null) { source = e.battleConfig; break; }
                }
            }
        }

        if (source == null)
        {
            EditorUtility.DisplayDialog("没有可复制的来源", "上一圈与剧情关都没有节点 " + pool.nodeId + " 的关卡配置。", "好");
            return;
        }

        string desired = BattleFolder + "/Endless_" + pool.nodeId + "_C" + circle + ".asset";
        string path = AssetDatabase.GenerateUniqueAssetPath(desired);
        if (!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), path))
        {
            EditorUtility.DisplayDialog("复制失败", "无法复制关卡资产：\n" + path, "好");
            return;
        }

        var copy = AssetDatabase.LoadAssetAtPath<StageConfig>(path);
        if (copy != null)
        {
            copy.stageName = "无尽·" + pool.nodeId + "·第" + circle + "圈";
            copy.stageId = 2200 + circle;
            EditorUtility.SetDirty(copy);
        }

        pool.configs.Add(copy);
        EditorUtility.SetDirty(target);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = copy;
        Debug.Log($"[EndlessContentTable] 已创建 {path}（第 {circle} 圈，来源 {source.name}）");
    }
}
