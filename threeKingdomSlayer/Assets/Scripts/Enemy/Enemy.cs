using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

/// <summary>
/// 敌人状态枚举
/// </summary>

/// <summary>
/// 敌人实体 - MonoBehaviour
/// 管理敌人的生命值、架势值、状态机、前进移动、透明度渐变
/// </summary>
public partial class Enemy : MonoBehaviour
{
    [Header("基础属性")]
    public string enemyName = "骷髅兵";
    public int enemyId;

    /// <summary>
    /// **精英标记**（2026-11-17 用户定：「我自己打标记配」）。
    ///
    /// 勾上 = 这个敌人死亡时**掉宝箱**（宝箱拾取后给一次装备 / 饰品三选一）。
    /// 由策划在**敌人预制体**上自行勾选 —— 不再由代码按敌人 ID 维护名单
    /// （名单在代码里 = 用户看不见、改不动，还容易把杂兵误算成精英）。
    ///
    /// ⚠ Boss **不用勾**：Boss 恒定掉宝箱（见 <see cref="EliteDropRules"/>）。
    /// </summary>
    [Tooltip("★ 精英标记：死亡时掉宝箱（拾取后给装备 / 饰品三选一）。\n" +
             "策划在敌人预制体上自行勾选；Boss 恒定掉，不用勾。")]
    public bool dropsEquipment;

    /// <summary>
    /// 实例唯一 ID（运行时分配，用于调试日志区分同一 prefab 的不同实例）
    /// </summary>
    [System.NonSerialized] public int instanceId;
    private static int _nextInstanceId = 1;
    private EnemyState _lastLoggedState = EnemyState.Idle;

    /// <summary>
    /// 调试标签：instanceId(enemyId)，如 #3(101)
    /// </summary>
    public string DebugTag => $"#{instanceId}({enemyId})";

    // GC 优化：默认排透明度系数，避免每帧 new float[]
    private static readonly float[] DefaultRowAlphaFactors = { 1.0f, 0.8f, 0.6f, 0.4f, 0.2f };

    [Header("战斗属性")]
    public float maxHealth = 100f;
    public int occupySlots = 1;
    public float attackSpeed = 1f;
    public float attackDamage = 10f;

    /// <summary>
    /// **破防值额外贡献**（2026-11-09 新增）：本次命中除了伤害之外，额外给玩家的**破防条**加多少。
    ///
    /// 为什么需要：玩家防御期间**伤害全额转成破防值**（<c>PlayerGuard.TryAbsorbDamage</c>），
    /// 但破防值**每帧回落 30/秒**，而普通敌人的「伤害/攻击间隔」远小于 30
    /// → 破防条永远回不满 → **没有任何敌人能打破玩家的防** → 防御变成免费护盾（玩家按住就行）。
    ///
    /// 这个字段把「破防能力」从「伤害大小」里解耦出来：
    /// 重击型敌人可以**伤害不高、但极快推满破防条**（不防御时也不会一击秒杀玩家），
    /// 而玩家被打出破防后防御键会灰掉一段时间 → 必须改用别的对策（重攻击打断 / 位移 / 技能）。
    /// </summary>
    public float guardBreakBonus = 0f;
    [Range(0f, 1f)]
    [Tooltip("普通形态下的伤害减免比例。0.5 = 减伤50%；胆怯形态下不生效。")]
    public float normalFormDamageReductionPercent = 0f;
    public float attackRange = 1f;
    public float moveSpeed = 1f;

    [Header("移动表现")]
    [Tooltip("补齐前进时的 Y 轴弹跳峰值高度（世界单位）。0 = 不弹跳（默认）。\n" +
             "弹跳由 DOTween 驱动 bounceYOffset，直接加进 UpdateWorldPosition 的 Y，\n" +
             "会让敌人一边前进一边整体跳一下。骑兵（109）走自己的冲锋位移，不受此参数影响。")]
    public float rushBounceHeight = 0f;

    [Tooltip("walk 动画周期相对「一排推进时间（moveSpeed 秒/排）」的倍率。\n" +
             "1 = 一个 walk 周期正好走完一排（旧行为）；<1 = 腿动得更快、更贴近推进速度；>1 = 更慢。\n" +
             "最终播放速度 = walk clip 长度 / (moveSpeed × 本倍率)。")]
    public float walkCycleScale = 0.75f;

    [Header("视觉偏移")]
    [Tooltip("美术基准偏移（Inspector 手工值）。精灵锚点在画布中心，此值把脚下移到地面基准线；对齐 -1.8 时取值见 EnemyGroundAligner。")]
    public float visualYOffset = 0f;

    /// <summary>
    /// 运行时按真实精灵剪影推算出的偏移（由 EnemyGroundAligner 写入，不序列化）。
    /// 与 visualYOffset 相加，使二者互不覆盖：美术基准可继续手调，自动对齐单独生效。
    /// </summary>
    [System.NonSerialized] public float runtimeVisualYOffset;

    [Header("攻击序列")]
    [Tooltip("攻击序列（按顺序循环执行每步攻击）")]
    public List<AttackStep> attackSequence;

    [Header("远程攻击")]
    [Tooltip("是否为远程单位（攻击时发射飞行物而非贴身造成伤害）")]
    public bool isRanged;
    [Tooltip("飞行物 Prefab（需挂载 EnemyProjectile 组件）")]
    public GameObject projectilePrefab;
    [Tooltip("飞行物命中后给玩家留下的毒（每次跳伤）。**防御只免直接伤害，毒照扣** —— 投壶兵的威胁来源。")]
    public float projectilePoisonDamage;
    [Tooltip("中毒持续时间（秒）。")]
    public float projectilePoisonDuration;
    [Tooltip("毒跳伤间隔（秒）。")]
    public float projectilePoisonTickInterval = 0.5f;
    [Tooltip("投射物能否被玩家的攻击在半空**打落**（打落则既不伤害也不留毒）。\n" +
             "默认关：只有陶壶类（投壶兵）需要它；弓手的箭保持原行为（防被随手打掉）。")]
    public bool projectileCanBeShotDown = false;
    [Tooltip("飞行物抛物线最高点高度")]
    public float projectileArcHeight = 3f;
    [Tooltip("飞行物飞行时长")]
    public float projectileFlyDuration = 1f;
    [Tooltip("飞行物目标 Z 偏移（相对主摄像机 Z，越大越过摄像机越远）")]
    public float projectileZTargetOffset = 5f;
    [Tooltip("飞行物目标 X 中心（世界坐标）")]
    public float projectileLandingXCenter = 0f;
    [Tooltip("飞行物落点相对目标中心的随机半宽")]
    [Min(0f)] public float projectileLandingXSpread = 0f;
    [Tooltip("飞行物目标 X 偏移（相对敌人当前位置 X）；仅在落点随机范围为 0 时使用")]
    public float projectileXOffset = 0f;
    [Tooltip("启用时按敌人所在列使用固定落点 X，不使用随机散布。")]
    public bool useFixedProjectileLandingX;
    [Tooltip("固定落点 X：索引 0~4 对应敌人列 0~4。")]
    public float[] fixedProjectileLandingXByColumn = { -2f, -1f, 0f, 1f, 2f };
    [Tooltip("全局箭矢飞行参数配置，为空则用默认值")]
    public ArrowGlobalConfig arrowConfig;

    [Header("共享血量")]
    [Tooltip("与同行相邻同ID敌人共享血量")]
    public bool shareHealthWithAdjacent = false;

    [Header("架势系统")]
    public float maxPoise = 50f;
    public float stunDuration = 1.5f;
    [Tooltip("招架的**有效窗口**：玩家的招架在**接触帧**（挥入结束、枪到位那一刻）起进入有效状态，持续这段时间。\n" +
             "敌人的出伤若落在 [接触帧, 接触帧+本值] 内 → 被格开（取消攻击，出伤不结算）。\n" +
             "默认 0.4s。值越大 = 这个敌人的攻击越容易格开（1012 这种慢手给 0.5）。\n" +
             "出伤落在窗口之前 = 招架太晚（已经挨打）；落在窗口之后 = 招架太早（白挥）。")]
    [Range(0f, 0.6f)]
    public float parryStrikeWindow = 0.4f;
    [Tooltip("破势（架势归零）时的眩晕时长（秒，默认 1.5）。普通敌人用这个值；BOSS 沿用 stunDuration。\n" +
             "破势由「霸体窗口内被重攻击削韧」触发，眩晕同时解除霸体。")]
    [Range(0f, 10f)]
    public float poiseStunDuration = 1.5f;

    [Header("冻结（冰系）")]
    [Tooltip("冻结时长（秒）。重复冻结只重置为满值，不叠加")]
    public float freezeDuration = 4f;
    [Tooltip("冻结概率上限，防必冻")]
    [Range(0f, 1f)] public float freezeChanceMax = 0.75f;
    [Tooltip("最后一次冰伤害后多久开始衰退（秒）")]
    public float freezeChanceDecayDelay = 0.6f;
    [Tooltip("冻结概率每秒衰退量")]
    public float freezeChanceDecayPerSecond = 0.5f;
    [Tooltip("处于攻击前摇时，冰伤害叠加概率的倍率")]
    public float freezeWindupChanceMultiplier = 2f;
    [Tooltip("冻结中被破冰推动时不产生位移")]
    public bool freezePushImmune = false;
    [Tooltip("冻结抗性：减算到冻结概率，减到 0 即免疫")]
    [Range(0f, 1f)] public float freezeResist = 0f;
    [Tooltip("破冰动画时长（秒）")]
    public float iceBreakAnimDuration = 0.4f;
[Tooltip("破冰后的回位延时（秒），从破冰动画结束起算")]
public float breakIceReturnDelay = 1.2f;
[Tooltip("冻结表现：挂在敌人身上的覆盖层 Prefab（可为空，为空时用程序化冰块）")]
public GameObject freezeOverlayPrefab;
[Tooltip("冰块高度 / 角色可见高度（等比缩放，保持素材本身的长宽比）")]
[Range(0.3f, 2.5f)] public float freezeOverlayScale = 0.825f;
[Tooltip("冰块中心垂直偏移（相对角色可见高度，正=向上）")]
[Range(-0.5f, 0.5f)] public float freezeOverlayYOffset = 0.1f;
[Tooltip("自然解冻后的停顿（秒）：此期间不接补齐/行军订单")]
[Min(0f)] public float freezeRecoveryDelay = 0.5f;
[Tooltip("破冰一次性特效 Prefab（可为空）。时长以 iceBreakAnimDuration 为准")]
public GameObject iceBreakEffectPrefab;
[Tooltip("自然解冻一次性特效 Prefab（可为空）。与破冰碎裂是两套不同表现")]
public GameObject freezeMeltEffectPrefab;

    [Tooltip("冰系表现共享配置（所有敌人共用一份；为空时才回落到本预制体上的以下字段）")]
    public FreezePresentationConfig freezePresentation;

    private GameObject ResolveFreezeOverlayPrefab() =>
        freezePresentation != null && freezePresentation.freezeOverlayPrefab != null ? freezePresentation.freezeOverlayPrefab : freezeOverlayPrefab;
    internal GameObject ResolveIceBreakPrefab() =>
        freezePresentation != null && freezePresentation.iceBreakEffectPrefab != null ? freezePresentation.iceBreakEffectPrefab : iceBreakEffectPrefab;
    internal GameObject ResolveMeltPrefab() =>
        freezePresentation != null && freezePresentation.freezeMeltEffectPrefab != null ? freezePresentation.freezeMeltEffectPrefab : freezeMeltEffectPrefab;
    private float ResolveOverlayScale() => freezePresentation != null ? freezePresentation.overlayScale : freezeOverlayScale;
    private float ResolveOverlayYOffset() => freezePresentation != null ? freezePresentation.overlayYOffset : freezeOverlayYOffset;

    [Header("击飞系统")]
    public float launchDuration = 2f;
    [Tooltip("下落重力加速度（真实重力=9.8，游戏建议15~25）")]
    public float launchGravity = 20f;
    [Tooltip("空中被击中时的向上反弹速度")]
    public float launchReboundVelocity = 8f;
    [Tooltip("空中Y轴随机高度范围（仅初始击飞时随机一次）")]
    public float launchYHeightMin = 1.5f;
    public float launchYHeightMax = 4.5f;
    [Range(1f, 5f)] public float launchedDamageTakenMultiplier = 1.5f;

    /// <summary>击飞落地回调（参数：落地敌人）</summary>
    [System.NonSerialized] public System.Action<Enemy> OnLaunchedLanded;
    [Tooltip("空中被击中时延长浮空的时间（秒）")]
    public float launchedHitExtendDuration = 0.5f;

    [Header("奖励")]
    public int coinReward = 10;
    public float expReward = 10f;
    [Tooltip("死亡掉落的经验宝石精灵（为空时使用 ExpGemManager 默认 prefab）")]
    public Sprite gemSprite;

    [Header("变体机制（藤甲兵：101 剑士系）")]
    [Tooltip("**全场霸体**：轻攻击打不断前摇；重攻击/削韧仍可拆（破势眩晕期间临时解除，眩晕结束自动恢复）。\n" +
             "与 BOSS 阶段霸体互不影响：普通敌人只有勾了本项才进入霸体窗口。")]
    public bool permanentSuperArmor;
    [Tooltip("**火易伤**：受到灼烧每跳伤害的倍率（1 = 不变，藤甲兵 1.5 = 每跳 ×1.5）。\n" +
             "只作用于灼烧（EnemyStatusBurn）跳伤，不影响直接伤害与其它 DoT。")]
    [Range(0f, 5f)] public float burnDamageTakenMultiplier = 1f;
    [Tooltip("**灼烧不退**：灼烧跳数不再自然归零，状态保持到敌人死亡（单跳伤害仍由施加时的总伤害/跳数决定）。")]
    public bool burnNeverExpires;

    [Header("BOSS")]
    public bool isBoss;
    [Tooltip("Boss 血条 Prefab（可选，为 null 时使用 BattleHUD 默认模板）")]
    public GameObject bossHealthBarPrefab;
    [System.NonSerialized] public BossState bossState = BossState.None;
    [System.NonSerialized] public SharedHealthGroup sharedHealthGroup;
    [System.NonSerialized] public bool isSuperArmor;

    [Header("BOSS多阶段")]
    [Tooltip("各阶段配置（ScriptableObject引用），按 phaseIndex 排序")]
    public List<BossPhaseData> bossPhases;
    [System.NonSerialized] public int currentBossPhase = 0;
    [System.NonSerialized] public bool isPhaseTransitioning;
    internal bool _healthLocked;
    [System.NonSerialized] private BossPhaseData _deferredPhaseTransition; // QTE 中血量跌至转阶段阈值时挂起，待 QTE 结束再转阶段

    [Header("描边覆盖（0或Color.clear=使用全局默认）")]
    [SerializeField] private Color outlineColorCOverride = Color.clear;
    [SerializeField] private Color outlineColorSuperArmorOverride = Color.clear;
    [SerializeField] private Color outlineColorQTEOverride = Color.clear;
    [SerializeField] private float outlineWidthCOverride = 0f;
    [SerializeField] private float outlineWidthSuperArmorOverride = 0f;
    [SerializeField] private float outlineWidthQTEOverride = 0f;

    [Header("调试")]
    [SerializeField] private OutlineDebugMode debugForceOutline = OutlineDebugMode.None;

    [Header("弱点系统")]
    public float stabDamageMultiplier = 1f;
    public float slashDamageMultiplier = 1f;
    public float pierceDamageMultiplier = 1f;
    public float sweepDamageMultiplier = 1f;
    public float launchDamageMultiplier = 1f;
    public float poiseDamageMultiplier = 1f;

    // 原始值快照（池复用 / 多波次重置时恢复 prefab 默认值）
    private List<AttackStep> _originalAttackSequence;
    private float _originalStabMult, _originalSlashMult, _originalPierceMult;
    private float _originalSweepMult, _originalLaunchMult, _originalPoiseMult;
    private bool _originalIsSuperArmor;
    private BossQTEData _originalQteData;

    // 波次强化用的原始值缓存（prefab 出厂值，Awake 时捕获一次）
    private float _prefabMaxHealth;
    private float _prefabAttackSpeed;
    private float _prefabAttackDamage;
    public float BaseAttackDamage => _prefabAttackDamage;
    internal Color _prefabColor = Color.white;

    [Header("招架血量眩晕阈值")]
    public ParryStunThreshold[] parryStunThresholds;

    [System.NonSerialized] public EnemyState state = EnemyState.Idle;
    private bool _cowardTransitionPlaying;
    [System.NonSerialized] public EnemyFormState formState = EnemyFormState.Normal;
    public bool IsCoward => formState == EnemyFormState.Coward;
    [System.NonSerialized] public float currentHealth;
    [System.NonSerialized] public float currentPoise;
    /// <summary>QTE成功破防后延迟进入Stun，等QTE动画播完</summary>
    [System.NonSerialized] public bool deferredStun;
    /// <summary> 眩晕恢复进度 (0→1)，基于实际时间，不受状态切换影响 </summary>
    public float stunRecoveryProgress
    {
        get
        {
            if (_poiseRecoveryEndTime <= 0f || _appliedStunDuration <= 0f) return 1f;
            float remaining = _poiseRecoveryEndTime - Time.time;
            if (remaining <= 0f) return 1f;
            return 1f - (remaining / _appliedStunDuration);
        }
    }
    /// <summary>
    /// 当前攻击是否处于 Parry 判定窗口（含虚位提前量）。
    /// 动画顺序：蓄力帧 → 停顿（Parry 窗口）→ 发生帧（PerformAttack）→ 收招。
    /// 窗口起点 = 蓄力完成时刻（停顿开始），判定区间 = [起点 - grace, 起点 + duration]。
    /// </summary>
    public bool IsParryWindowActive
    {
        get
        {
            if (_parryWindowStartTime < 0f) return false;
            float t = Time.time;
            return t >= _parryWindowStartTime - _currentParryWindowGrace
                && t <= _parryWindowStartTime + _currentParryWindowDuration;
        }
    }
    public int columnIndex;
    public int rowIndex; // 0 = 最前排

    // 内部状态
    private float stunTimer;
    private float _appliedStunDuration; // 实际应用的眩晕时长（用于 UI 恢复进度）
    private float _poiseRecoveryEndTime; // 架势恢复完成的时间点（Time.time + duration）

    /// <summary>本次攻击的“前摇”实际时长（已按命中帧修正）：出伤就落在这一时刻。</summary>
    private float _approachDuration;

    /// <summary>
    /// 当前是否处于**出伤窗口**（挥击即将落下的那段时间）。
    /// 招架只能在这个窗口内格开；前摇打不断（前摇留给重攻击拆）。
    /// 用攻击 tween 的已播时间算（而不是墙钟），卡肉/冻结/变速下都准。
    /// </summary>
    public bool IsInStrikeWindow()
    {
        if (state != EnemyState.Attacking || !isAttackAnimating) return false;
        if (_attackTween == null || !_attackTween.IsActive()) return false;
        if (_approachDuration <= 0f) return false;
        // 用 tween 的已播比例换算已播时间（卡肉/冻结时 tween 会暂停，比例不跑 → 判定不会错位）
        float elapsed = _attackTween.Duration() * _attackTween.ElapsedPercentage();
        float timeToStrike = _approachDuration - elapsed;
        float window = Mathf.Max(0f, parryStrikeWindow);
        return timeToStrike <= window && timeToStrike >= -0.05f;
    }

    /// <summary>
    /// 本次攻击距离**出伤**还剩多久（秒）；不在攻击中 / 没有前摇时返回 -1。
    /// 与 <see cref="IsInStrikeWindow"/> 同源（都用 tween 已播比例），
    /// 教学关的时停拍用它判断"窗口是否已开"（冻结必须落在窗口内，否则招架永远判不中 → 死锁）。
    /// </summary>
    public float TimeToStrike()
    {
        if (state != EnemyState.Attacking || !isAttackAnimating) return -1f;
        if (_attackTween == null || !_attackTween.IsActive()) return -1f;
        if (_approachDuration <= 0f) return -1f;
        float elapsed = _attackTween.Duration() * _attackTween.ElapsedPercentage();
        return _approachDuration - elapsed;
    }

    /// <summary>
    /// 敌人是否正在**向前移动**（补齐 / 往前推进）。
    /// 还在移动的敌人不挂提示：玩家此刻点不到它（它马上还会往前走）。
    /// </summary>
    public bool IsMovingForward => isMovingToNextRow || state == EnemyState.Moving;

    /// <summary>
    /// **本次攻击还剩多久结束**（秒）。
    ///
    /// 与 <see cref="TimeToStrike"/> 的区别（很重要）：
    ///   • TimeToStrike = approachDuration − 已过时间，假设「出伤发生在前摇结束」；
    ///   • 但**声明了命中帧**的敌人（如 1012）出伤是在**攻击 tween 结束时**结算的，
    ///     而 tween 的总长 = 动画 clip 长度（可能比 approachDuration 短）——
    ///     所以 TimeToStrike 会一直返回一个偏大的值，**永远等不到 0**。
    /// 教学「等敌人蓄势完 → 冻结 → 教玩家格挡」必须用这个：它直接看 tween 什么时候结束。
    /// </summary>
    public float TimeToAttackEnd()
    {
        if (_attackTween == null || !_attackTween.IsActive()) return -1f;
        float dur = _attackTween.Duration();
        if (dur <= 0f) return -1f;
        return dur * (1f - _attackTween.ElapsedPercentage());
    }
    internal bool _isStunExiting;
    private bool _resumeStunAfterLaunch;
    private Coroutine _stunExitRoutine;
    private const float BOSS_STUN_END_DURATION = 0.9f;
    private float launchTimer;
    private float launchVelocityY;     // 当前Y轴速度
    private Vector3 launchStartLocalPos; // 挑飞起始位置
    private float currentLaunchYHeight;   // 本次挑飞的随机 Y 高度（仅用于初速度计算）
    private float _remainingStunOnLaunch;  // 挑飞时被中断的眩晕剩余时间（落地后恢复）
    private int _launchExtendCount;         // 当前浮空内 ExtendLaunch 次数（落地/重Launch 重置）
    private float attackTimer;      // 攻击冷却计时器（攻击动画结束后开始冷却）
    private float attackAnimTimer;  // 攻击动画计时器（攻击动作执行时间）
    /// <summary>本次攻击动画的开始时刻（看门狗用）。</summary>
    private float _attackAnimStartTime;
    /// <summary>攻击动画看门狗时限：超过这个时长还没结束就认为卡死并自愈。</summary>
    private float _attackAnimGuardSeconds = 3f;
    public bool isAttackAnimating; // 是否正在播放攻击动画（AttackSpawn 或 AttackDraw）
    /// <summary>教学手势拍：敌人不进攻、不移动（只影响行动调度，受击/闪白/动画照常）。</summary>
    [System.NonSerialized] public bool tutorialHold;
    /// <summary>
    /// 「豁免补齐」：该敌人**不参与波次行军**（整排清空后的前移补齐），
    /// 原地不动、不填补前方空排；但它仍然**算占位**（它所在的排不会因为它而判空，
    /// 因此它身后的排也不会前移）——与「击退留下的空位不传给未受击敌人」同一口径。
    ///
    /// 用途：让某些敌人「无视空排补齐」（守卫/锚点类），用来做不前移的阻挡型效果。
    /// 生效位置：<c>ColumnManager</c> 的补齐**规划/派单**层（不派单、不预留目标槽），
    /// 不影响 SpawnEntry 入场、击退回位、横向位移与 Boss 推进（它们各有独立语义）。
    ///
    /// 可在 Inspector 预设（按 prefab），也可由效果在运行时置位。
    /// </summary>
    public bool ignoreFillUpOrders;
    public bool isAttackDrawPhase;  // 是否处于攻击收招阶段（不可被招架打断）
    public bool isCFrame;           // 是否处于C技起始帧（霸体窗口），仅 Parry/Launch 可打断
    /// <summary>
    /// 当前这次攻击是否**被打断**（而不是自然打完）。
    /// 唯一的置位点是 <see cref="CancelAttack"/>；每次 <see cref="StartAttacking"/> 开新一段攻击时清零。
    ///
    /// 用途：教学关「用技能打断霸体」这一拍需要一个**精确**的成功判据 ——
    /// 光看「敌人不再处于攻击态」会误判（C 技自然打完也是不再攻击）。
    /// 教学侧只要轮询这个标记，就知道「这一下是真的被打断了」。
    /// </summary>
    public bool attackInterrupted;
    internal int _currentAttackStep;  // 攻击序列当前位置
    internal float actionCooldownTimer; // BOSS Idle 调度冷却计时器
    /// <summary> 当前攻击步骤的前摇时长（供 EnemySpriteController 读取） </summary>
    [System.NonSerialized] public float currentStepSpawnDuration;
    /// <summary> 当前攻击步骤的 Parry 窗口起点时刻（Time.time），-1=无窗口 </summary>
    [System.NonSerialized] private float _parryWindowStartTime = -1f;
    /// <summary> 当前攻击步骤的 Parry 窗口时长（秒） </summary>
    [System.NonSerialized] private float _currentParryWindowDuration;
    /// <summary> 当前攻击步骤的 Parry 虚位提前量（秒） </summary>
    [System.NonSerialized] private float _currentParryWindowGrace;
    /// <summary> 当前攻击步骤的窗口时长（供 AnimationEvent 读取） </summary>
    [System.NonSerialized] private float _activeParryWindowDuration;
    /// <summary> 当前攻击步骤的虚位（供 AnimationEvent 读取） </summary>
    [System.NonSerialized] private float _activeParryWindowGrace;

    // Rush movement is scheduler-owned. pendingRushMove/targetRow remain public for
    // serialization/API compatibility, but normal-enemy orders are assigned through
    // AssignRushMoveOrder so callbacks can be validated by owner and generation.
    public bool pendingRushMove;
    public int targetRow = -1;
    public System.Action<Enemy, RushMoveOrderOwner, int> OnRushMoveComplete;
    internal RushMoveOrderOwner _rushMoveOrderOwner = RushMoveOrderOwner.None;
    internal int _rushMoveOrderGeneration;
    internal RushMoveMode _rushMoveMode = RushMoveMode.Step;
    internal float moveProgress; // 0~1, 当前排内移动进度
    internal bool isMovingToNextRow;

    internal bool isRushMove;
    private const float continuousRushMoveDuration = 0.2f;
    internal float rushMoveDelayTimer;
    internal bool rushMoveChainTriggered;
    internal Renderer[] renderers;
    // 材质实例数组（用于闪白效果）
    // 通过 renderer.material 创建实例，避免 MaterialPropertyBlock 在对象禁用时不生效的问题。
    // 在 Initialize() 中创建，在 ResetEnemy() 中销毁。
    internal Material[] flashMaterials;
    private bool initialized;

    // 受伤闪白相关
    internal float hitFlashTimer; // 闪白剩余时间
    private Color originalColor = Color.white; // 精灵原始颜色（白色）
    private const float HIT_FLASH_DURATION = 0.15f; // 闪白持续时间
    internal bool _allowHitFlashOnce; // Parry 打断霸体攻击时临时放行一次 HitFlash 动画

    // DOTween: 前进补齐时 Y 轴弹跳偏移（由 DOTween 驱动，在 UpdateWorldPosition 中应用）
    internal float bounceYOffset;

    /// <summary>当前生效的脚底视觉偏移（美术基准 + 运行时自动对齐）。</summary>
    public float EffectiveVisualYOffset => visualYOffset + runtimeVisualYOffset;

    /// <summary>
    /// 立即按当前生效偏移重算世界位置。
    /// 供 EnemyGroundAligner 在运行时写入 runtimeVisualYOffset 后调用，避免等到下一帧。
    /// 未初始化、击飞、死亡时不干预：这些状态下位置由 Enemy 自身时序或外部接管，
    /// 此时 runtimeVisualYOffset 已写入，会在下一次正常更新时生效。
    /// </summary>
    public void ApplyVisualOffsetNow()
    {
        if (!initialized) return;
        if (state == EnemyState.Launched || state == EnemyState.Dead) return;
        UpdateWorldPosition();
    }

    // DOTween: 当前攻击动画序列（用于在 Die() 中取消正在执行的攻击动作）
    internal Sequence _attackTween;
    // 命中帧：声明后出伤时刻由屏幕上的命中帧精灵决定（见 UpdateAttackHitFrames）
    private readonly List<string> _hitFrameSprites = new List<string>();
    private readonly List<bool> _hitFrameResolve = new List<bool>();
    private readonly List<bool> _hitFrameFired = new List<bool>();
    private bool _hitFrameResolvedOnce;
    private bool _hitFrameFiredAny;
    private bool _hitFrameInterrupted;
    internal bool _suspendTweenPaused;
    private EnemyAttackTelegraph _attackTelegraph;
    internal Tween _hitScaleTween;
    internal float _hitStopRemaining;
    public bool IsHitStopped => (_suspendSources & SuspendSource.HitStop) != 0;
    /// <summary>任何来源（卡肉 / 冻结）造成的挂起。挂起期间动画与攻击位移都停住。</summary>
    public bool IsSuspended => _suspendSources != SuspendSource.None;
    /// <summary>挂起来源：可叠加；只有全部解除才真正恢复动画与位移。</summary>
    [System.Flags]
    public enum SuspendSource
    {
        None = 0,
        HitStop = 1,
        Frozen = 2,
        /// <summary>教学冻结：由 TutorialStageDirector 手动挂起 / 解除（不会自动恢复）。</summary>
        Tutorial = 4
    }
    internal SuspendSource _suspendSources;
    private bool _suspendAnimatorWasEnabled;

    // 冻结运行时状态（不序列化）
    /// <summary>顶开位移时长（秒）：这段期间保持冰冻形态，到位后才碎冰</summary>
    public const float BreakPushMoveSeconds = 0.12f;
    internal float _hitScaleMultiplier = 1f;

    // Animator HitFlash 协程引用
    internal Coroutine _hitFlashRoutine;
    /// <summary>连续受击硬直的累计时长（受击反应没停就一直在累加）。</summary>
    internal float _hitStunAccum;
    /// <summary>连续受击硬直预算（秒）：超过就不允许再被受击挡住攻击。</summary>
    internal static float MaxContinuousStunSeconds = 0.6f;
    internal Coroutine _getupRoutine;
    internal bool _getupInterrupted;

    // QTE 控制器缓存
    private QTEController _qteController;

    // 描边效果
    internal SpriteRenderer _spriteRenderer;
    private MaterialPropertyBlock _tintPropBlock; // 波次染色（描边属性已移到 EnemyOutline，不再共用 block）

    /// <summary>
    /// 关卡/阵型信息（只读）。敌人只依赖这份 5 成员的契约，不再直接摸 StageController 门面
    /// （2026-10-20 批次 1）。延迟解析：Enemy 可能早于 StageController Awake。
    /// </summary>
    private IStageFormation _stageFormation;

    internal IStageFormation StageFormation => _stageFormation ??= StageRoles.Formation;

    /// <summary>冰系视觉层（冰壳覆盖层 / 着色 / 碎冰特效）。视觉逻辑已从本类拆出，见 EnemyFreezeVisual。</summary>
    private EnemyFreezeVisual _freezeVisual;

    internal EnemyFreezeVisual FreezeVisual => _freezeVisual ??= new EnemyFreezeVisual();

    /// <summary>
    /// **状态效果宿主**：持有该敌人身上的状态效果实例（冻结是其中之一），
    /// 由 <c>Update</c> 统一驱动每帧结算，由 <c>EnemyStatusRegistry</c> 统一提供查询。
    /// 新增一种状态效果 = 写一个 <see cref="IStatusEffect"/> 并在这里登记。
    /// </summary>
    private StatusContainer _statusHost;

    internal StatusContainer StatusHost
    {
        get
        {
            if (_statusHost == null)
            {
                _statusHost = new StatusContainer();
                _ = FreezeSys; // 冻结系统创建时自己登记到宿主
            }
            EnsureResidentStatusRegistered();
            return _statusHost;
        }
    }

    /// <summary>
    /// **常驻状态**（冻结）在状态宿主被清空后自动补登记。
    ///
    /// 敌人回池时整个状态宿主会被清空（施加型状态如灼烧 / 疾病不能跟着敌人复用），
    /// 但冻结是常驻系统（不是被施加的状态），清掉后就再也查不到了——所以这里补登记。
    /// </summary>
    private void EnsureResidentStatusRegistered()
    {
        if (_statusHost == null) return;
        if (_statusHost.Get(EnemyStatusRegistry.Frozen) != null) return;
        if (_freezeSys == null) return; // 尚未创建：EnemyFreeze 构造时会自己登记
        _statusHost.Add(_freezeSys);
    }

    /// <summary>冰系视觉层需要的上下文：敌人节点 + 渲染器 + 冻结表现配置。</summary>
    /// <summary>当前挂起令牌集合（EnemyFreeze 判断「Frozen 令牌是否残留」用）。</summary>
    internal SuspendSource SuspendSources => _suspendSources;

    /// <summary>对象池回收：清掉残留挂起并恢复动画器（原本写在 ClearFreezeOnTeardown 里）。</summary>
    internal void ResetSuspendForTeardown()
    {
        _suspendSources = SuspendSource.None;
        _suspendTweenPaused = false;
        if (_animator != null) _animator.enabled = true;
    }

    internal EnemyFreezeVisual.Context FreezeVisualContext() => new EnemyFreezeVisual.Context
    {
        transform = transform,
        spriteRenderer = _spriteRenderer,
        overlayPrefab = ResolveFreezeOverlayPrefab(),
        overlayScale = ResolveOverlayScale(),
        overlayYOffset = ResolveOverlayYOffset(),
        tintColor = EnemyFreezeVisual.TintColor
    };

    // 敌人物体原始缩放与旋转值（从预制体读取，用于对象池复用还原）
    // 不能硬编码为 Vector3.one / Quaternion.identity，因为预制体可能有自定义初始姿态。
    internal Vector3 originalScale;
    private Quaternion originalRotation;

    // 血条UI缓存
    private IEnemyHealthBarView cachedHealthBar;
    internal Animator _animator;
    private EnemySpriteController _spriteCtrl;
    internal CavalryEnemy _cavalry;
    internal CavalryVisualController _cavalryVisual;
    private ShieldGuardEnemy _shieldGuard;
    /// <summary>督战型增益单位（1013）组件；有它 = 这个敌人**不攻击**、只号令。</summary>
    internal EnemyCommander _commander;
    private AnimationClip _attackClip; // 缓存的 Attack clip（用于同步 DOTween 与 Animator 时长）

    // 事件
    public System.Action<Enemy> OnDying;
    public System.Action<Enemy> OnDeath;
    public System.Action<Enemy> OnDeathAnimComplete; // 死亡动画播放完毕（Boss锦囊触发时机）

    /// <summary>当前排位对应的视觉不透明度（供独立死亡视觉等外部演出对齐，与 UpdateAlpha 同一套策略）。</summary>
    public float CurrentVisualAlpha => GetAlphaForRow(rowIndex);

    /// <summary>
    /// 自定义死亡视觉接管点（可选）。同 Prefab 上的视觉组件在 OnEnable 注册、OnDisable 注销；
    /// 返回 true 表示由它接管非击飞死亡演出，Enemy 不再启动 DeathBounceAndFall（根弹起＋随机旋转＋掉落）。
    /// 接管方在演出结束时必须调用 <see cref="CompleteCustomDeathVisualSequence"/> 完成收尾与回收。
    /// </summary>
    [System.NonSerialized] public System.Func<Enemy, bool> CustomDeathVisualHandler;
    public System.Action<Enemy> OnDamageTaken;
    /// <summary>
    /// **带伤害来源**的受击事件（2026-11-07：督战单位的号令要区分「谁能打断」）。
    /// 与 <see cref="OnDamageTaken"/> 的区别：本事件**每次伤害落血都会发**（不看是否计入连击），
    /// 且带来源 → 订阅方自己按来源判定（只有本体招式 / 主动技能 / 大招能打断号令）。
    /// </summary>
    public System.Action<Enemy, HitFeedbackSource> OnDamagedWithSource;
    public System.Action<Enemy, float, float> OnHealthChanged; // enemy, current, max
    public System.Action<Enemy, float, float> OnPoiseChanged;  // enemy, current, max
    public System.Action<Enemy> OnBossEngaged;                  // Boss 到达应战排
    public System.Action<Enemy, int> OnBossPhaseChanged;

    // Boss 分阶段推进
    private System.Action _onColumnsModifiedHandler;
    private float _bossEngageTimer; // Boss 到达应战排后的无敌缓冲时间


    /// <summary>
    /// 每帧更新
    /// </summary>
    private void Update()
    {
        if (!initialized || state == EnemyState.Dead) return;

        UpdateHitStop();
        // 远程收尾兜底：攻击 tween 被掐断而箭还没发出 → 补发一次（敌人永不哑火）。
        CheckRangedArrowFallback();
        // 状态效果宿主：统一驱动该敌人身上的状态效果（冻结是其中之一）。
        StatusHost.Tick(Time.deltaTime);
        if (_pierceHighlighted)
            UpdateOutlineState();

        // 架势时间恢复到期（独立于状态，击飞中也会继续计时）
        if (_poiseRecoveryEndTime > 0f && Time.time >= _poiseRecoveryEndTime)
        {
            currentPoise = maxPoise;
            _poiseRecoveryEndTime = 0f;
            OnPoiseChanged?.Invoke(this, currentPoise, maxPoise);
        }

        switch (state)
        {
            case EnemyState.Stunned:
                UpdateStun();
                break;
            case EnemyState.Launched:
                UpdateLaunch();
                break;
            case EnemyState.GettingUp:
                // 起身由 Animator 状态和 _getupRoutine 驱动；期间不调度攻击或补齐。
                break;
            case EnemyState.Moving:
                UpdateMovement();
                break;
            case EnemyState.Attacking:
                UpdateAttack();
                break;
            case EnemyState.QTEAttacking:
                // QTE 攻击演出中，由 QTEController 驱动，此处不做任何事
                break;
            case EnemyState.Frozen:
                UpdateFrozen();
                break;
            case EnemyState.IceBreaking:
                UpdateIceBreaking();
                break;
            case EnemyState.Idle:
            default:
                if (tutorialHold) break;   // 教学：不调度任何新行动
                if (_cavalry != null && _cavalry.Tick())
                    break;
                // BOSS Idle 调度：冷却计时结束后随机选择行动
                if (isBoss && bossState == BossState.InCombat)
                {
                    actionCooldownTimer -= Time.deltaTime;
                    if (actionCooldownTimer <= 0f)
                        SelectBossAction();
                }
                break;
        }

        // 命中帧结算：声明命中帧时，出伤时刻由动画帧（屏幕上真实显示的精灵）驱动，与位移 tween 解耦
        if (state == EnemyState.Attacking)
            UpdateAttackHitFrames();

        // Only an already assigned scheduler order may resume after its delay.
        // 冻结期间整段计时暂停（冻结语义是挂起，不是取消）。
        if (!IsActionPaused && rushMoveDelayTimer > 0f)
        {
            rushMoveDelayTimer -= Time.deltaTime;
            if (rushMoveDelayTimer <= 0f && HasRushMoveOrder)
                TryStartRushMove();
        }

        // ★ **解冻后接上补齐**（2026-11-08 修）：
        //   冻结 / 解冻恢复期，敌人的补齐订单会被挂起（TryStartRushMove → Deferred，订单保留）。
        //   解冻后必须**自己再试一次**，否则这个订单永远没人执行 → 它永久停在后面
        //   → 后面整列跟着卡住 → 玩家射程只有 1 排 → 这一波再也清不掉（软锁）。
        //   （实测：冰雾冻结同列后排 → 前排死亡触发补齐 → 被冻的那个被跳过 → 解冻后永远不归队。）
        if (HasRushMoveOrder && pendingRushMove && !IsActionPaused
            && state != EnemyState.Frozen && !IsInPostFreezeRecovery
            && rushMoveDelayTimer <= 0f && !IsRushMovementActive)
        {
            TryStartRushMove();
        }

        // Boss 应战缓冲计时器：到达应战排后短暂无敌（给出场动画留时间）
        if (!IsActionPaused && _bossEngageTimer > 0f)
        {
            _bossEngageTimer -= Time.deltaTime;
            if (_bossEngageTimer <= 0f)
            {
                bossState = BossState.InCombat;
                DebugLog.Info($"[BOSS_ADVANCE] Boss进入战斗（缓冲结束）: {DebugTag}, col={columnIndex}, row={rowIndex}");
                OnBossEngaged?.Invoke(this);
                // 进入 Idle 调度：等待 actionCooldownTimer 后开始行动
                SetBossActionCooldown();
            }
        }

        // 更新受伤闪白计时器
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.deltaTime;
            if (hitFlashTimer <= 0f)
            {
                DebugLog.Info($"[Enemy] 闪白结束: {DebugTag}");
            }
        }

        // 每帧更新透明度（含闪白效果）
        UpdateAlpha();
    }


    // ── BOSS 多阶段：实现见 EnemyBossPhases（批次 3 刀 B），此处保留同名薄转发 ──

    private BossPhaseData GetCurrentPhaseData() => BossPhases.GetCurrentPhaseData();

    private void SetBossActionCooldown() => BossPhases.SetBossActionCooldown();

    private void SelectBossAction() => BossPhases.SelectBossAction();

    private void EnterPhaseTransition(BossPhaseData nextPhase) => BossPhases.EnterPhaseTransition(nextPhase);

    private void CompletePhaseTransition(BossPhaseData nextPhase) => BossPhases.CompletePhaseTransition(nextPhase);

}

/// <summary>
/// 伤害类型枚举——已移到 Assets/Scripts/Data/CombatEnums.cs（数据层，2026-10-20 批次 1）。
/// </summary>

/// <summary>
/// 招架眩晕阈值：招架造成伤害后，若敌人血量低于 healthPercent，则眩晕 stunDuration 秒
/// </summary>
[System.Serializable]
public struct ParryStunThreshold
{
    [UnityEngine.Range(0f, 1f)] public float healthPercent;
    public float stunDuration;
}
