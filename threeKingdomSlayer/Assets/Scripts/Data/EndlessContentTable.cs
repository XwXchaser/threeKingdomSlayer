using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// **无尽关内容表**（2026-11-29，基底 → 圈 → 节点 → 配置池）——
///
/// 查找顺序：圈号 → 基底（自动轮换）→ 该基底的这一圈 → 节点 → 配置池。
///   · 配置池 **0 张** = 沿用该节点的上一圈（第 1 圈为空则用剧情关节点的卡）；
///   · **1 张** = 这一圈固定出它；
///   · **多张** = 这一圈在它们之间随机抽一张；
///   · 圈号超出列表长度 = 沿用最后一圈。
///
/// 抽取用 `seed + 圈数 + 节点 id` 稳定哈希 ⇒ 同一圈同一节点固定，换圈才重抽、同种子可复现。
/// 基底切换（换地图）暂未接入；当前只用第一个基底。
/// </summary>
[CreateAssetMenu(fileName = "EndlessContentTable", menuName = "一夫当关/无尽关内容表")]
public class EndlessContentTable : ScriptableObject
{
    /// <summary>一个节点在某圈的候选关卡池。</summary>
    [Serializable]
    public class NodePool
    {
        [Tooltip("节点 id，与路线资产里的 nodeId 一致（N1 / E0 / J1 / EV / N2 / N3）。")]
        public string nodeId = "N1";

        [Tooltip("该圈的候选关卡：0 张 = 沿用上一圈；1 张 = 固定；多张 = 随机抽一张。")]
        public List<StageConfig> configs = new List<StageConfig>();
    }

    /// <summary>某个基底的某一圈：该圈每个节点的配置池。</summary>
    [Serializable]
    public class CirclePlan
    {
        [Tooltip("这一圈涉及的节点（没列的节点 = 沿用上一圈）。")]
        public List<NodePool> nodes = new List<NodePool>();
    }

    /// <summary>一个场景基底（地图 / 路线 / 节点骨架）。</summary>
    [Serializable]
    public class BaseEntry
    {
        [Tooltip("基底 id（目前只做内容分组，不切换场景）。")]
        public string baseId = "changbanpo";

        [Tooltip("显示名 / 备注。")]
        public string displayName = "长坂坡（第一关）";

        [Tooltip("索引 0 = 第 1 圈，索引 1 = 第 2 圈……")]
        public List<CirclePlan> circles = new List<CirclePlan>();
    }

    [Tooltip("所有场景基底。当前场景切换未接入，只用第一个。")]
    public List<BaseEntry> bases = new List<BaseEntry>();

    [Tooltip("圈 → 基底 id 的自动轮换表。索引 0 = 第 1 圈；为空 = 永远用第一个基底；超出 = 用最后一项。")]
    public List<string> baseRotation = new List<string>();

    public BaseEntry FindBase(string baseId)
    {
        if (string.IsNullOrEmpty(baseId) || bases == null) return null;
        for (int i = 0; i < bases.Count; i++)
        {
            var b = bases[i];
            if (b != null && b.baseId == baseId) return b;
        }
        return null;
    }

    /// <summary>内容表里有没有这个节点的任何一圈配置（不管圈号）。</summary>
    public bool HasNode(string nodeId)
    {
        if (string.IsNullOrEmpty(nodeId) || bases == null) return false;
        for (int b = 0; b < bases.Count; b++)
        {
            var baseEntry = bases[b];
            if (baseEntry == null || baseEntry.circles == null) continue;
            for (int i = 0; i < baseEntry.circles.Count; i++)
            {
                var plan = baseEntry.circles[i];
                if (plan == null || plan.nodes == null) continue;
                for (int n = 0; n < plan.nodes.Count; n++)
                {
                    var pool = plan.nodes[n];
                    if (pool != null && pool.nodeId == nodeId) return true;
                }
            }
        }
        return false;
    }

    /// <summary>这一圈用哪个基底：baseRotation 指定；为空 = 第一个基底。</summary>
    public BaseEntry ResolveBase(int circle)
    {
        if (bases == null || bases.Count == 0) return null;
        if (baseRotation != null && baseRotation.Count > 0)
        {
            int i = Mathf.Clamp(circle - 1, 0, baseRotation.Count - 1);
            var b = FindBase(baseRotation[i]);
            if (b != null) return b;
        }
        return bases[0];
    }

    /// <summary>
    /// 这一圈实际使用哪一圈的配置（0 基）。返回 -1 = 没有任何可用配置。
    /// 节点在该圈为空 → 向前沿用上一圈；圈号超出列表 → 沿用最后一圈。
    /// </summary>
    public int ResolveCircleIndex(string nodeId, int circle, out BaseEntry baseEntry)
    {
        baseEntry = ResolveBase(circle);
        if (baseEntry == null || baseEntry.circles == null || baseEntry.circles.Count == 0) return -1;

        int start = Mathf.Clamp(circle - 1, 0, baseEntry.circles.Count - 1);
        for (int i = start; i >= 0; i--)
        {
            var plan = baseEntry.circles[i];
            if (plan == null || plan.nodes == null) continue;
            for (int n = 0; n < plan.nodes.Count; n++)
            {
                var pool = plan.nodes[n];
                if (pool == null || pool.nodeId != nodeId || pool.configs == null) continue;
                for (int c = 0; c < pool.configs.Count; c++)
                    if (pool.configs[c] != null) return i;
            }
        }
        return -1;
    }

    /// <summary>该节点在这一圈可用的全部关卡配置（来自命中的那一圈，保持配置顺序）。</summary>
    public List<StageConfig> CollectCandidates(string nodeId, int circle)
    {
        var list = new List<StageConfig>();
        BaseEntry baseEntry;
        int index = ResolveCircleIndex(nodeId, circle, out baseEntry);
        if (index < 0 || baseEntry == null) return list;

        var plan = baseEntry.circles[index];
        for (int n = 0; n < plan.nodes.Count; n++)
        {
            var pool = plan.nodes[n];
            if (pool == null || pool.nodeId != nodeId || pool.configs == null) continue;
            for (int c = 0; c < pool.configs.Count; c++)
                if (pool.configs[c] != null) list.Add(pool.configs[c]);
        }
        return list;
    }

    /// <summary>
    /// 稳定哈希：同一 (节点, 圈, 种子) 永远同值。
    /// ⚠ 不能用 string.GetHashCode()（进程内随机化），否则重进游戏抽到的卡会变。
    /// </summary>
    public static int StableHash(string nodeId, int circle, int seed)
    {
        unchecked
        {
            uint h = 2166136261u;                       // FNV-1a offset
            h = (h ^ (uint)seed) * 16777619u;
            h = (h ^ (uint)circle) * 16777619u;
            if (!string.IsNullOrEmpty(nodeId))
            {
                for (int i = 0; i < nodeId.Length; i++)
                    h = (h ^ nodeId[i]) * 16777619u;
            }
            // 末段雪崩：否则 FNV 的低位会呈周期性（比如 2 张卡时奇偶圈严格交替）
            h ^= h >> 16;
            h *= 0x7feb352du;
            h ^= h >> 15;
            h *= 0x846ca68bu;
            h ^= h >> 16;
            return (int)(h & 0x7FFFFFFF);
        }
    }

    /// <summary>按圈抽一张卡。候选为空返回 false（调用方决定回退或报配置问题）。</summary>
    public bool TryPick(string nodeId, int circle, int seed, out StageConfig picked, out int usedSlotIndex)
    {
        picked = null;
        BaseEntry baseEntry;
        usedSlotIndex = ResolveCircleIndex(nodeId, circle, out baseEntry);
        if (usedSlotIndex < 0) return false;

        var candidates = CollectCandidates(nodeId, circle);
        if (candidates.Count == 0) return false;

        int index = StableHash(nodeId, circle, seed) % candidates.Count;
        picked = candidates[index];
        return picked != null;
    }

    public bool TryPick(string nodeId, int circle, int seed, out StageConfig picked)
        => TryPick(nodeId, circle, seed, out picked, out _);
}
