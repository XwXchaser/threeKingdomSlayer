using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// 关卡**埋点记录器**：把每场战斗 / 每一波的关键数据写成 JSONL，
/// 供 <c>Tools/analyze_level_telemetry.py</c> 离线分析（清场时长、掉血、等级曲线、波次强度）。
///
/// 产物目录：<c>Library/Locus/telemetry/</c>（机器本地，不入库；Library 本身被 .gitignore 忽略）。
/// 记录时机：
///   • 每波开始：波次序号、敌人构成、玩家血量/等级/已获升级数
///   • 每波结束：该波用时、**该波**掉血、击杀数、是否用过重攻击
///   • 每场战斗结束：总用时、总掉血、死亡次数、最终等级、升级数、结算铜钱、胜负
///
/// 口径说明（2026-10-25 修正）：
///   • 「一波」= 一个 <see cref="StageConfig"/> 里的一条 <see cref="WaveConfig"/>（按 <c>WaveSpawner</c> 的出波事件切）。
///   • <c>hpLost</c> 是**该波内**的掉血（波开始时快照 HP → 波结束时相减），不是整场累计。
///   • 整场累计掉血/死亡次数由 <see cref="ReportHpChanged"/> 累加（需外部接 <c>PlayerState.OnHealthChanged</c>）。
/// </summary>
public static class LevelTelemetry
{
    /// <summary>埋点输出目录（工程内 Library 下，机器本地）。</summary>
    public static string OutputDirectory => Path.Combine(Application.dataPath, "..", "Library", "Locus", "telemetry");

    private static readonly List<string> _pending = new List<string>();
    private static bool _enabled;
    private static float _battleStartTime;
    private static int _battleWaveCount;
    private static int _battleKills;
    private static float _waveStartTime;
    private static float _waveStartHp = -1f;
    private static float _battleStartHp = -1f;
    private static float _lastHp = -1f;
    private static float _battleDamageTaken;
    private static int _battleDeaths;
    private static int _battleWaveIndex;
    private static string _battleLabel = "";
    private static bool _battleActive;

    /// <summary>打开/关闭记录（默认关；由 BattleAutoPlayer 或调试菜单打开）。</summary>
    public static bool Enabled
    {
        get => _enabled;
        set
        {
            _enabled = value;
            if (!value) Flush();
        }
    }

    /// <summary>当前是否在一场战斗的埋点区间内。</summary>
    public static bool BattleActive => _battleActive;

    /// <summary>当前战斗的关卡配置名（调试用）。</summary>
    public static string BattleLabel => _battleLabel;

    /// <summary>战斗开始（一场 = 一个 StageConfig 的全部波次）。</summary>
    public static void BeginBattle(string label)
    {
        _battleLabel = label ?? "";
        _battleStartTime = Time.time;
        _battleWaveCount = 0;
        _battleKills = 0;
        _battleWaveIndex = 0;
        _battleDamageTaken = 0f;
        _battleDeaths = 0;
        _battleActive = true;
        _lastHp = CurrentHp();
        _battleStartHp = _lastHp;
        Log("battle_begin", new Dictionary<string, object>
        {
            { "label", _battleLabel },
            { "time", NowStamp() },
            { "hp", _lastHp },
            { "level", CurrentLevel() },
            { "upgrades", CurrentUpgradeCount() },
        });
    }

    /// <summary>一波开始。</summary>
    public static void BeginWave(int waveIndex, int enemyCount, string composition)
    {
        _battleWaveIndex = waveIndex;
        _waveStartTime = Time.time;
        _waveStartHp = CurrentHp();
        Log("wave_begin", new Dictionary<string, object>
        {
            { "battle", _battleLabel },
            { "wave", waveIndex },
            { "enemies", enemyCount },
            { "composition", composition ?? "" },
            { "hp", CurrentHp() },
            { "level", CurrentLevel() },
            { "upgrades", CurrentUpgradeCount() },
            { "time", NowStamp() },
        });
    }

    /// <summary>
    /// 一波结束。aliveRemaining = 波结束时剩余敌人数；usedHeavy = 本波是否用过蓄力/重招；
    /// kills = 本波击杀数。
    /// </summary>
    public static void EndWave(int aliveRemaining, bool usedHeavy, int kills = 0)
    {
        float dur = Time.time - _waveStartTime;
        float hpNow = CurrentHp();
        float waveHpLost = (_waveStartHp >= 0f && hpNow >= 0f) ? Mathf.Max(0f, _waveStartHp - hpNow) : 0f;
        Log("wave_end", new Dictionary<string, object>
        {
            { "battle", _battleLabel },
            { "wave", _battleWaveIndex },
            { "duration", Round(dur) },
            { "hpLost", Round(waveHpLost) },
            { "alive", aliveRemaining },
            { "kills", kills },
            { "usedHeavy", usedHeavy },
            { "level", CurrentLevel() },
            { "upgrades", CurrentUpgradeCount() },
            { "time", NowStamp() },
        });
        _battleWaveCount++;
        _battleKills += kills;
    }

    /// <summary>战斗结束（胜/败都记）。</summary>
    public static void EndBattle(bool victory, int coinsGained)
    {
        if (!_battleActive) return;
        _battleActive = false;
        Log("battle_end", new Dictionary<string, object>
        {
            { "battle", _battleLabel },
            { "victory", victory },
            { "duration", Round(Time.time - _battleStartTime) },
            { "waves", _battleWaveCount },
            { "kills", _battleKills },
            { "hpLost", Round(_battleDamageTaken) },
            { "deaths", _battleDeaths },
            { "level", CurrentLevel() },
            { "upgrades", CurrentUpgradeCount() },
            { "coins", coinsGained },
            { "time", NowStamp() },
        });
        Flush();
    }

    /// <summary>玩家掉血时调用（累计战斗掉血 + 死亡次数）。</summary>
    public static void ReportHpChanged(float currentHp, float maxHp)
    {
        if (!_battleActive) return;
        if (_lastHp >= 0f && currentHp < _lastHp) _battleDamageTaken += (_lastHp - currentHp);
        if (_lastHp > 0f && currentHp <= 0f) _battleDeaths++;
        _lastHp = currentHp;
    }

    // ── 实验上下文（2026-11-30）──
    /// <summary>当前圈数（无尽模式写入；剧情关保持 0）。</summary>
    public static int ContextCircle { get; private set; }
    /// <summary>当前节点 id（无尽模式写入）。</summary>
    public static string ContextNode { get; private set; } = "";

    /// <summary>写入实验上下文：每条事件都会带上 circle / node。</summary>
    public static void SetContext(int circle, string nodeId)
    {
        ContextCircle = circle;
        ContextNode = nodeId ?? "";
    }

    /// <summary>
    /// 选卡 / 装备事件（Build 轨迹）：kind = attr / equip / replace / skip。
    /// 调用方在 Flow 层（机器人），内核只通过事件把结果传出来。
    /// </summary>
    public static void LogChoice(string kind, string id, string quality, int level, string extra = null)
    {
        Log("choice", new Dictionary<string, object>
        {
            { "kind", kind ?? "" },
            { "id", id ?? "" },
            { "quality", quality ?? "" },
            { "level", level },
            { "extra", extra ?? "" },
            { "hp", CurrentHp() },
            { "maxHp", PlayerState.Instance != null ? PlayerState.Instance.MaxHealth : -1f },
            { "time", NowStamp() },
        });
    }

    // ── 节点 / 本局耗时与状态（2026-11-30 用户要求）──

    /// <summary>当前装备（影之武装 + 饰品）的紧凑描述：upgradeId@等级;…</summary>
    public static string DescribeEquipment()
    {
        var sb = new StringBuilder();
        var items = AccessoryLoadout.EquippedItems();
        if (items != null)
            for (int i = 0; i < items.Count; i++)
            {
                var d = items[i].definition;
                sb.Append(d != null ? d.upgradeId : "?").Append('@').Append(items[i].level).Append(';');
            }
        var inv = ActiveSkillInventory.Instance;
        if (inv != null && inv.Entries != null)
            for (int i = 0; i < inv.Entries.Count; i++)
            {
                var d = inv.Entries[i].definition;
                sb.Append(d != null ? d.upgradeId : "?").Append('@').Append(inv.Entries[i].level).Append(';');
            }
        return sb.ToString();
    }

    private static Dictionary<string, object> StateFields()
    {
        var ps = PlayerState.Instance;
        return new Dictionary<string, object>
        {
            { "hp", ps != null ? ps.currentHealth : -1f },
            { "maxHp", ps != null ? ps.MaxHealth : -1f },
            { "level", ps != null ? ps.currentLevel : -1 },
            { "upgrades", CurrentUpgradeCount() },
            { "equip", DescribeEquipment() },
            { "coins", ps != null ? ps.coinCount : 0 },
            { "time", NowStamp() },
        };
    }

    /// <summary>本局开始（无尽模式开局）。</summary>
    public static void LogRunBegin(int circle, string node)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["node"] = node ?? "";
        Log("run_begin", d);
    }

    /// <summary>本局结束：总时长 / 走过的节点数 / 是否阵亡 + 结束状态。</summary>
    public static void LogRunEnd(int circle, int nodes, float duration, bool byDeath)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["nodes"] = nodes;
        d["duration"] = Round(duration);
        d["byDeath"] = byDeath;
        Log("run_end", d);
        Flush();   // 本局最后一条，立即落盘（不等 20 条阈值 / 下一场战斗）
    }

    /// <summary>进入一圈。</summary>
    public static void LogCircleBegin(int circle, string node)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["node"] = node ?? "";
        Log("circle_begin", d);
    }

    /// <summary>节点战斗开始（含进入时的血量 / 等级 / 装备）。</summary>
    public static void LogNodeBegin(int circle, string node)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["node"] = node ?? "";
        Log("node_begin", d);
    }

    /// <summary>当前这场战斗累计承受的伤害（ReportHpChanged 累加；BeginBattle 清零）。</summary>
    public static float BattleDamageTaken => _battleDamageTaken;

    /// <summary>节点战斗结束：时长 / 本节点掉血 / 升级数 + 结束状态。</summary>
    public static void LogNodeEnd(int circle, string node, float duration, float hpLost, int levelGain)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["node"] = node ?? "";
        d["duration"] = Round(duration);
        d["hpLost"] = Round(hpLost);          // 净值（可能因回血 / 生命上限变负 → 夹到 0）
        d["damageTaken"] = Round(_battleDamageTaken);  // 实际承伤（不受回血影响）
        d["levelGain"] = levelGain;
        Log("node_end", d);
    }

    /// <summary>节点间旅行（出口面板 + 走路），from → to。</summary>
    public static void LogTravel(int circle, string from, string to, float duration)
    {
        var d = StateFields();
        d["circle"] = circle;
        d["from"] = from ?? "";
        d["to"] = to ?? "";
        d["duration"] = Round(duration);
        Log("travel", d);
    }

    private static void Log(string type, Dictionary<string, object> data)
    {
        if (!_enabled) return;
        data["type"] = type;
        if (!data.ContainsKey("circle")) data["circle"] = ContextCircle;
        if (!data.ContainsKey("node")) data["node"] = ContextNode;
        var sb = new StringBuilder();
        sb.Append('{');
        bool first = true;
        foreach (var kv in data)
        {
            if (!first) sb.Append(',');
            first = false;
            sb.Append('"').Append(kv.Key).Append("\":");
            if (kv.Value is string s) sb.Append('"').Append(Escape(s)).Append('"');
            else if (kv.Value is bool b) sb.Append(b ? "true" : "false");
            else sb.Append(Convert.ToString(kv.Value, CultureInfo.InvariantCulture));
        }
        sb.Append('}');
        _pending.Add(sb.ToString());
        if (_pending.Count >= 20) Flush();
    }

    private static void Flush()
    {
        if (_pending.Count == 0) return;
        try
        {
            Directory.CreateDirectory(OutputDirectory);
            string file = Path.Combine(OutputDirectory, $"run-{DateTime.Now:yyyyMMdd-HHmmss}.jsonl");
            File.AppendAllLines(file, _pending);
            Debug.Log($"[Telemetry] 已写入 {_pending.Count} 条 → {file}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[Telemetry] 写入失败：{e.Message}");
        }
        _pending.Clear();
    }

    private static string Escape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ");
    }

    private static float CurrentHp() => PlayerState.Instance != null ? PlayerState.Instance.currentHealth : -1f;
    private static int CurrentLevel() => PlayerState.Instance != null ? PlayerState.Instance.currentLevel : -1;
    private static int CurrentUpgradeCount() => PlayerState.Instance != null && PlayerState.Instance.acquiredUpgrades != null
        ? PlayerState.Instance.acquiredUpgrades.Count : 0;
    private static float NowStamp() => (float)Time.realtimeSinceStartup;
    private static float Round(float v) => Mathf.Round(v * 100f) / 100f;
}
