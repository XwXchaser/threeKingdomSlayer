using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 敌人管理器 - 单例
/// 管理所有存活的敌人，处理敌人死亡事件，协调列管理
/// </summary>
public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("列管理")]
    public ColumnManager columnManager;

    [Header("道具掉落")]
    [Tooltip("击杀掉落道具池配置")]
    public DropItemPoolConfig dropItemPoolConfig;

    [Header("共享血量")]
    [Tooltip("共享血量敌人之间的连接特效 Prefab")]
    public GameObject sharedHealthChainPrefab;
    [Tooltip("铁链缩放")]
    public Vector3 chainScale = Vector3.one;
    [Tooltip("铁链Y轴偏移")]
    public float chainYOffset = 0f;

    [Header("Boss 包子回血")]
    [Tooltip("Boss死亡时回复生命值")]
    public float bossHealAmount = 20f;
    [Tooltip("包子图标（留空则使用 HealthPotionManager 的图标）")]
    public Sprite bossBunSprite;
    [Tooltip("宝石飞行速度（屏幕空间像素/秒）")]
    public float bossBunSpeed = 1200f;

    // 所有存活敌人的列表（用于遍历）
    private List<Enemy> allAliveEnemies = new List<Enemy>();

    // 活跃的共享血量组
    private List<SharedHealthGroup> activeGroups = new List<SharedHealthGroup>();

    // 事件
    public System.Action<Enemy> OnAnyEnemyDied;
    public System.Action OnAllEnemiesDied;
    public System.Action<Enemy> OnBossEngaged;
    /// <summary>新敌人注册时触发（用于外部系统订阅敌人事件）</summary>
    public System.Action<Enemy> OnEnemyRegistered;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        if (columnManager == null)
        {
            columnManager = FindObjectOfType<ColumnManager>();
        }
    }

    #region 敌人注册

    /// <summary>
    /// 注册新生成的敌人
    /// </summary>
    public void RegisterEnemy(Enemy enemy)
    {
        if (enemy == null) return;

        allAliveEnemies.Add(enemy);
        enemy.OnDeath += OnEnemyDied;

        // Boss: 订阅分阶段推进事件 + 初始化分阶段推进
        if (enemy.isBoss)
        {
            enemy.OnBossEngaged += HandleBossEngaged;
            enemy.StartBossPhaseAdvance();
        }

        // 添加到列管理
        columnManager?.AddEnemyToColumn(enemy.columnIndex, enemy);

        // 通知外部系统有新敌人
        OnEnemyRegistered?.Invoke(enemy);
    }

    /// <summary>
    /// 批量注册敌人
    /// </summary>
    public void RegisterEnemies(List<Enemy> enemies)
    {
        foreach (var enemy in enemies)
        {
            RegisterEnemy(enemy);
        }
    }

    #endregion

    #region 敌人事件处理

    /// <summary>
    /// 敌人死亡回调
    /// 注意：闪白效果现在由 Enemy.Die() 中的协程处理（使用材质实例 + 延迟触发死亡事件），
    /// 因此此处直接回收敌人到对象池即可。
    /// </summary>
    private void OnEnemyDied(Enemy enemy)
    {
        if (enemy == null) return;

        enemy.OnDeath -= OnEnemyDied;
        enemy.OnBossEngaged -= HandleBossEngaged;

        // Boss: 推迟存活列表移除，等锦囊三选一完成后再触发波次结束检测
        // 非Boss: 立即移除并检测
        if (!enemy.isBoss)
        {
            allAliveEnemies.Remove(enemy);
        }

        // 从列中移除
        // Boss: 跳过补齐链，等三选一完成后再触发补齐移动（由StageController处理）
        if (enemy.isBoss)
            columnManager?.RemoveEnemyFromColumn(enemy.columnIndex, enemy, skipChain: true);
        else
            columnManager?.RemoveEnemyFromColumn(enemy.columnIndex, enemy);

        // 触发事件（必须在 ReturnEnemy 之前）
        OnAnyEnemyDied?.Invoke(enemy);

        // **精英 / Boss 掉落宝箱**（2026-11-17 用户定口径）：
        //   · 精英 = 敌人预制体上勾了「掉宝箱」标记（用户自己打标记，代码不维护名单）
        //   · 精英和 Boss 都是 **100%** 掉
        //   · 宝箱飞到玩家被拾取后，才入队一次「装备三选一」（波末统一弹）
        if (EliteDropRules.ShouldDropEquipment(enemy))
        {
            EquipmentChestManager.Instance?.SpawnChest(enemy.transform.position);
            DebugLog.Info($"[Enemy] 精英/Boss 掉落宝箱：{enemy.DebugTag}");
        }

        // 击杀充能：按 HeroConfig 的普通敌人/Boss数值结算。
        UltimateSystem.Instance?.AddEnergyForKill(enemy.isBoss);

        // 经验值流转：击杀 → 生成经验宝石飞向经验条
        // 经验 = 敌人基础经验 × 升级加成 × **本波经验倍率**（教学关用来控制「哪一杀会升级」）
        // 升级护符（2026-11-26）：与「智慧」同池相加（两者都是 1 + Σ 加成）
        float expMult = (UpgradeEffectManager.Instance != null ? UpgradeEffectManager.Instance.GetExpMultiplier() : 1f)
                        + AccessoryEffectRuntime.ExpPercent;
        float waveExpMult = 1f;
        var waveCfg = WaveSpawner.Instance != null ? WaveSpawner.Instance.CurrentWaveConfig : null;
        if (waveCfg != null) waveExpMult = waveCfg.expMultiplier;
        float expGain = enemy.expReward * expMult * waveExpMult;

        if (ExpGemManager.Instance != null)
        {
            if (expGain > 0f) ExpGemManager.Instance.SpawnGem(enemy.transform.position, expGain, enemy.gemSprite);
        }
        else if (expGain > 0f)
        {
            PlayerState.Instance?.AddExp(expGain); // 回退：直接加经验
        }

        // 道具掉落判定
        TryDropItem(enemy);

        // 注意：不再在此处调用 EnemyPool.Instance?.ReturnEnemy(enemy)
        // 对象回收由 Enemy.DeathBounceAndFall() 协程在死亡动画播完后处理

        // 检查是否所有敌人都死亡（Boss 尚未移除，此检查对 Boss 波次无效）
        if (allAliveEnemies.Count == 0)
        {
            OnAllEnemiesDied?.Invoke();
        }

        // Boss死亡 → 等待死亡动画播完 → 掉落锦囊（触发物品三选一）
        if (enemy.isBoss && UpgradeChoiceManager.Instance != null)
        {
            enemy.OnDeathAnimComplete += HandleBossDeathAnimComplete;
        }
    }

    /// <summary>
    /// **非死亡移除**：把敌人从战场摘掉（移出存活列表 + 移出列），**不触发** <see cref="OnAnyEnemyDied"/>
    /// → 不计击杀 / 经验 / 铜钱 / 道具掉落。
    ///
    /// 用途：教学关的 109 冲锋后"回退淡出离场"（玩家不是把它打死的）。
    /// 调用方必须先停掉该敌人的协程/演出（否则回池后残留状态）。
    /// 存活列表清空时照常触发 <see cref="OnAllEnemiesDied"/>（波次完成的判据）。
    /// </summary>
    public void DespawnEnemy(Enemy enemy)
    {
        if (enemy == null) return;
        if (!allAliveEnemies.Remove(enemy)) return;

        columnManager?.RemoveEnemyFromColumn(enemy.columnIndex, enemy, skipChain: true);

        EnemyPool.Instance?.ReturnEnemy(enemy);

        if (allAliveEnemies.Count == 0)
        {
            OnAllEnemiesDied?.Invoke();
        }
    }

    /// <summary>击杀掉落道具判定</summary>
    private void TryDropItem(Enemy enemy)
    {
        if (dropItemPoolConfig == null || dropItemPoolConfig.pool.Count == 0) return;

        // V1 才存在普通敌人**道具**掉落；V2 主动技能只从升级/Boss三选一获得。
        // ⚠️ 但**秘籍**（技巧类，局外永久解锁）在 V2 下**照掉** —— 它不走 ItemInventory。
        bool v2Rules = ActiveSkillInventory.Instance != null && ActiveSkillInventory.Instance.UsesActiveSkills;

        float dropChance = dropItemPoolConfig.baseDropChance;
        var uem = UpgradeEffectManager.Instance;
        if (uem != null) dropChance *= (1f + uem.GetItemDropRateBonus());

        if (Random.value >= dropChance) return;

        // 加权随机抽取
        float totalWeight = 0f;
        for (int i = 0; i < dropItemPoolConfig.pool.Count; i++)
            totalWeight += dropItemPoolConfig.pool[i].weight;
        float roll = Random.value * totalWeight;
        float cumulative = 0f;
        UpgradeDefinition picked = null;
        for (int i = 0; i < dropItemPoolConfig.pool.Count; i++)
        {
            cumulative += dropItemPoolConfig.pool[i].weight;
            if (roll <= cumulative) { picked = dropItemPoolConfig.pool[i].item; break; }
        }
        if (picked == null) return;

        // 秘籍：生成可见掉落物 → 拾取即永久解锁（V1/V2 都掉）
        if (picked is ManualDefinition manual)
        {
            ManualDropSystem.SpawnDrop(manual, enemy != null ? enemy.transform.position : Vector3.zero);
            return;
        }

        // 普通道具：V2 规则下不落（局内道具栏在 V2 不存在）
        if (v2Rules) return;
        if (ItemInventory.Instance == null) return;

        // 尝试添加，满则弹出弃置弹窗
        if (ItemInventory.Instance.CanAdd(picked))
        {
            ItemInventory.Instance.AddItem(picked);
        }
        else
        {
            var entries = new List<ItemEntry>(ItemInventory.Instance.Entries);
            var discardPrompt = CombatPresenters.ItemDiscard;
            if (discardPrompt == null)
            {
                Debug.LogWarning("[EnemyManager] 弃置弹窗未登记（呈现层未加载），放弃新道具");
                return;
            }
            discardPrompt.Show(entries, picked, result =>
            {
                if (!result.DiscardNew && ItemInventory.Instance.DiscardEntryById(result.EntryId))
                    ItemInventory.Instance.AddItem(picked);
            });
        }
    }

    /// <summary>
    /// 敌人前进了一排（由Enemy调用）
    /// </summary>
    public void OnEnemyMovedForward(Enemy enemy)
    {
        if (enemy == null) return;
        columnManager?.UpdateEnemyRow(enemy.columnIndex, enemy);
    }

    /// <summary>
    /// 敌人攻击玩家（由Enemy调用）
    /// </summary>
    public void OnEnemyAttackPlayer(Enemy enemy)
    {
        if (enemy == null) return;
        // ★ **出站攻击倍率**（督战单位 1013 的号令）：加攻 / 减攻只作用在「敌人打玩家」这一层。
        //   enemy.attackDamage 里已经乘过波次倍率 → 本倍率乘在它**之后**。
        float damage = enemy.attackDamage * EnemyStatusAtkMod.GetOutgoingMultiplier(enemy);
        Debug.Log($"[EnemyManager] OnEnemyAttackPlayer: enemy={enemy.DebugTag} damage={damage} playerState={PlayerState.Instance != null}");
        PlayerState.Instance?.TakeDamage(damage, enemy);
    }

    #endregion

    /// <summary>
    /// Boss 到达应战排：通知 BattleHUD 创建血条
    /// </summary>
    private void HandleBossEngaged(Enemy boss)
    {
        OnBossEngaged?.Invoke(boss);
    }

    /// <summary>
    /// Boss死亡动画播放完毕 → 掉落锦囊（触发物品三选一）
    /// </summary>
    private void HandleBossDeathAnimComplete(Enemy boss)
    {
        boss.OnDeathAnimComplete -= HandleBossDeathAnimComplete;

        // Boss死亡掉落包子回血
        SpawnBossBun(boss);

        // 推迟的存活列表移除：此时锦囊即将弹出，再触发波次结束检测
        allAliveEnemies.Remove(boss);

        // 清理残留特效，避免三选一弹窗时仍有攻击波/跳字
        WaveSpawner.Instance?.CleanupLingeringEffects();

        if (UpgradeChoiceManager.Instance != null)
            UpgradeChoiceManager.Instance.TriggerItemChoice();

        // 锦囊入队后检查波次是否全清（若全清且无后续波次，在 TriggerItemChoice 中已判通关拦截）
        if (allAliveEnemies.Count == 0)
        {
            OnAllEnemiesDied?.Invoke();
        }
    }

    #region 查询接口

    /// <summary>
    /// 获取所有存活敌人
    /// </summary>
    public List<Enemy> GetAllAliveEnemies()
    {
        return allAliveEnemies;
    }

    /// <summary>
    /// 获取指定列的所有敌人
    /// </summary>
    public List<Enemy> GetEnemiesInColumn(int columnIndex)
    {
        return columnManager?.GetColumn(columnIndex)?.enemies;
    }

    /// <summary>
    /// 获取指定列的最前排敌人
    /// </summary>
    public Enemy GetFrontEnemyInColumn(int columnIndex)
    {
        return columnManager?.GetColumn(columnIndex)?.GetFrontEnemy();
    }

    /// <summary>
    /// 获取存活敌人总数
    /// </summary>
    public int AliveEnemyCount => allAliveEnemies.Count;

    /// <summary>
    /// 是否所有敌人都已死亡
    /// </summary>
    public bool IsAllEnemiesDead => allAliveEnemies.Count == 0;

    #endregion

    #region 共享血量组

    public void RegisterGroup(SharedHealthGroup group)
    {
        if (group != null && !activeGroups.Contains(group))
            activeGroups.Add(group);
    }

    public void RemoveGroup(SharedHealthGroup group)
    {
        if (group != null)
            activeGroups.Remove(group);
    }

    private void LateUpdate()
    {
        // 更新铁链位置
        for (int i = activeGroups.Count - 1; i >= 0; i--)
        {
            var g = activeGroups[i];
            if (g == null || g.members.Count < 2)
            {
                activeGroups.RemoveAt(i);
                continue;
            }
            g.UpdateAllChainPositions();
        }
    }

    #endregion

    #region 清理

    /// <summary>
    /// 清除所有敌人（关卡切换时调用）
    /// </summary>
    public void ClearAllEnemies()
    {
        // 清理所有共享血量组
        var groupsToClear = new List<SharedHealthGroup>(activeGroups);
        foreach (var g in groupsToClear)
        {
            if (g != null)
            {
                // 清除成员的组引用，避免 Disband/KillAll 内部重复清理
                foreach (var m in g.members)
                {
                    if (m != null) m.sharedHealthGroup = null;
                }
                g.members.Clear();
                // 销毁铁链
                foreach (var chain in g.chainObjects)
                {
                    if (chain != null) Destroy(chain);
                }
                g.chainObjects.Clear();
            }
        }
        activeGroups.Clear();

        // 复制列表以避免迭代时修改
        var enemiesToClear = new List<Enemy>(allAliveEnemies);
        foreach (var enemy in enemiesToClear)
        {
            if (enemy != null)
            {
                enemy.OnDeath -= OnEnemyDied;
                EnemyPool.Instance?.ReturnEnemy(enemy);
            }
        }

        var deadEnemies = SceneRegistry<Enemy>.Snapshot();
        foreach (var enemy in deadEnemies)
        {
            if (enemy != null && enemy.state == EnemyState.Dead)
                enemy.CancelDeathAnimationAndReturnToPool();
        }

        allAliveEnemies.Clear();
        columnManager?.ClearAllColumns();

        // 清场/节点切换时回收独立的纯视觉对象（如 109 战马逃跑），它们不归对象池管理。
        MountEscapeVisual.DespawnAll();
    }

    #endregion

    private void SpawnBossBun(Enemy boss)
    {
        var gemMgr = ExpGemManager.Instance;
        if (gemMgr == null || gemMgr.gemPrefab == null || gemMgr.gemParent == null) return;

        Sprite bunSprite = bossBunSprite;
        if (bunSprite == null)
            bunSprite = HealthPotionManager.Instance?.potionDefinition?.icon;
        if (bunSprite == null) return;

        var go = Instantiate(gemMgr.gemPrefab, gemMgr.gemParent);
        go.transform.SetAsLastSibling();

        var gem = go.GetComponent<ExpGem>();
        if (gem == null) gem = go.AddComponent<ExpGem>();

        gem.SetVisual(bunSprite, Color.white);

        var rt = go.GetComponent<RectTransform>();
        if (rt != null && Camera.main != null)
            rt.position = Camera.main.WorldToScreenPoint(boss.transform.position);

        var img = go.GetComponent<Image>();
        if (img != null) img.raycastTarget = false;

        Vector3 targetPos;
        if (PlayerState.Instance != null && Camera.main != null)
            targetPos = Camera.main.WorldToScreenPoint(PlayerState.Instance.transform.position);
        else
            targetPos = new Vector3(Screen.width * 0.5f, Screen.height * 0.6f, 0f);

        gem.expAmount = 0f;
        gem.speed = bossBunSpeed;
        gem.targetPosition = targetPos;
        gem.onArrived = (g) =>
        {
            PlayerState.Instance?.Heal(bossHealAmount);
            if (g != null) Destroy(g.gameObject);
        };
    }

    // ── 区域位置识别：屏幕点 ↔ 敌人 ────────────────────────────────
    /// <summary>
    /// 该屏幕点是否落在某个**活着的敌人**身上（用于区分「点在动作按钮上」与「点在敌人上」）。
    ///
    /// 背景（2026-10-29 用户定）：防御键这类**动作按钮**会压在敌人所在的画面区域上，
    /// 玩家点敌人时**不该**被当成点按钮 → 需要知道“这个点下面有没有敌人”。
    ///
    /// 命中范围 = 敌人**身体核心**（胸口处的一个小圆），不是整个精灵：
    ///   • 敌人精灵很大（1011 实测屏幕高 ≈1200 px），用整个精灵判定会把半个屏幕都算成“敌人身上”
    ///     → 防御键将永远点不动；
    ///   • 用核心圆（实测半径 ≈ 敌人屏高的 22%）→ 防御键所在的**脚下/身前**区域仍然可用。
    ///
    /// 结论：点**敌人胸口** = 攻击；点**按钮** = 防御（点敌人边缘且正好压在按钮上时，以按钮为准）。
    /// </summary>
    /// <param name="screenPos">屏幕坐标（像素，左下原点）。</param>
    /// <param name="cam">投影用的相机（一般传 Camera.main）。</param>
    /// <param name="enemy">命中时输出那个敌人。</param>
    public static bool TryGetEnemyAtScreenPoint(Vector2 screenPos, Camera cam, out Enemy enemy)
    {
        enemy = null;
        if (cam == null || Instance == null) return false;

        var alive = Instance.GetAllAliveEnemies();
        if (alive == null) return false;

        for (int i = 0; i < alive.Count; i++)
        {
            var e = alive[i];
            if (e == null || e.state == EnemyState.Dead) continue;

            var renderer = e.GetComponentInChildren<SpriteRenderer>();
            if (renderer == null) continue;

            // **不能直接用世界包围盒投影后的 AABB**：透视下那个框会大得离谱
            //（实测 1011 投影出 X=-163..951 / Y=594..1692 → 几乎全屏都算“敌人身上”）。
            var bounds = renderer.bounds;
            Vector2 center = cam.WorldToScreenPoint(bounds.center);
            Vector2 top = cam.WorldToScreenPoint(bounds.center + Vector3.up * (bounds.size.y * 0.5f));
            float halfHeight = Mathf.Abs(top.y - center.y);
            float radius = Mathf.Max(40f, halfHeight * 0.22f);   // 核心圆：约屏高 11%

            float dx = screenPos.x - center.x;
            float dy = screenPos.y - center.y;
            if (dx * dx + dy * dy > radius * radius) continue;

            enemy = e;
            return true;
        }
        return false;
    }
}
