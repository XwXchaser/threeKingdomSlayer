using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家状态 - 单例
/// 管理玩家属性（生命值、复活次数、6种攻击属性等）
/// 处理玩家受伤和复活逻辑
/// </summary>
public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance { get; private set; }

    [Header("武将配置")]
    public HeroConfig heroConfig;

    [Header("升级系统")]
    public ExpCurveConfig expCurveConfig;

    [System.NonSerialized] public float currentHealth;
    [System.NonSerialized] public int currentRevives;
    [System.NonSerialized] public int killCount;
    [System.NonSerialized] public int coinCount;
    [System.NonSerialized] public int currentWave;
    [System.NonSerialized] public StageState stageState = StageState.None;

    // ── 暗源（影之武装资源，2026-11-16）──
    // 口径：**只靠进攻获取**（命中 / 击杀 / 破防）；防御姿态**不回**暗源
    // → 防止“按住防御纯放技能”的退化玩法。
    // 与**大招能量并存**（暗源管主动技能，大招能量管大招），两者互不替代。
    private float _shadowSource;
    private float _shadowSourceMax = 30f;

    /// <summary>暗源数量变化（UI 订阅）。</summary>
    public System.Action OnShadowSourceChanged;

    /// <summary>暗源当前值。</summary>
    public float ShadowSource => _shadowSource;

    /// <summary>暗源上限。</summary>
    public float ShadowSourceMax => _shadowSourceMax;

    /// <summary>暗源上限设置（局外天赋 / 饰品可改）。</summary>
    public void SetShadowSourceMax(float max) => _shadowSourceMax = Mathf.Max(1f, max);

    /// <summary>获得暗源（只应由进攻事件调用）。</summary>
    public void AddShadowSource(float amount)
    {
        if (amount <= 0f) return;
        float before = _shadowSource;
        _shadowSource = Mathf.Min(_shadowSourceMax, _shadowSource + amount);
        if (!Mathf.Approximately(before, _shadowSource)) OnShadowSourceChanged?.Invoke();
    }

    /// <summary>暗源是否够付这个消耗。</summary>
    public bool HasShadowSource(float cost) => cost <= 0f || _shadowSource >= cost;

    /// <summary>消耗暗源（不够则不扣、返回 false）。</summary>
    public bool TrySpendShadowSource(float cost)
    {
        if (cost <= 0f) return true;
        if (_shadowSource < cost) return false;
        _shadowSource -= cost;
        OnShadowSourceChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// 玩家身上的**状态效果容器**（与敌人的同类容器是同一个类型，宿主无关）。
    /// 玩家的反伤护盾、破冰预备等都挂在这里——它们是玩家身上的状态，
    /// 不属于敌人、也不属于局内 Build 层。
    /// </summary>
    private StatusContainer _statusHost;

    public StatusContainer StatusHost => _statusHost ??= new StatusContainer();

    // 升级系统运行时
    [System.NonSerialized] public int currentLevel;
    [System.NonSerialized] public float currentExp;
    [System.NonSerialized] public List<UpgradeAcquired> acquiredUpgrades = new List<UpgradeAcquired>();

    // 冷却计时器（按攻击类型索引）
    private Dictionary<AttackType, float> cooldownTimers = new Dictionary<AttackType, float>();

    // Buff 系统
    private Dictionary<string, float> buffTimers = new Dictionary<string, float>();

    // GC 优化：复用容器，避免每帧 new
    private readonly List<AttackType> _cooldownKeysCache = new List<AttackType>();
    /// <summary>追击用：先拓下键再改值（直接 foreach 改字典会抛「集合被修改」）。</summary>
    private readonly List<AttackType> _killCooldownKeys = new List<AttackType>();
    private readonly List<string> _expiredBuffsCache = new List<string>();

    // 减伤Buff
    private float damageReductionPercent;
    private float damageReductionTimer;

    // 蓄力减伤（由 UpgradeEffectManager 提供数值，InputManager.OnChargeBegan/Ended 控制开关）
    private bool _isCharging;
    /// <summary>玩家当前是否处于蓄力状态（供 TimedPassiveModule / AttackSystem 查询）</summary>
    public bool IsCharging => _isCharging;

    // 蓄力就绪（pressDuration >= minChargeTime），反伤盾在此窗口内才可触发
    private bool _isChargeReady;
    public bool IsChargeReady => _isChargeReady;

    // 本次蓄力是否已授予护盾（防止 OnChargeUpdated 重复授予）
    private bool _shieldGrantedThisCharge;
    [Tooltip("蓄力进度阈值（0~1），达到后授予反伤盾，与 ThornArmorEffect.appearThreshold 保持一致")]
    [Range(0f, 1f)]
    public float shieldGrantProgress = 0.3f;

    // 无敌标记（狂怒大招等）
    [System.NonSerialized] public bool isInvincible;

    /// <summary>不屈（天赋）：无敌剩余时间（>0 时免疫伤害）。每局一次。</summary>
    [System.NonSerialized] private float _undyingTimer;
    /// <summary>不屈（天赋）：本局是否已经触发过。</summary>
    [System.NonSerialized] private bool _undyingUsed;

    /// <summary>
    /// 防御姿态（招架后按住进入；防御期间免伤、只累积破防值；破防则短硬直）。
    /// 由本类持有，与 Enemy → EnemyPoise 的做法一致（不新增场景组件）。
    /// </summary>
    public PlayerGuard Guard { get; private set; }

    /// <summary>
    /// 常驻持枪实体：招架 → 防御姿态 的同一条动作链（举枪 / 回落 / 防御保持）。
    /// 与 <see cref="Guard"/> 分工：姿态在这条线，破防值在 Guard。
    /// </summary>
    public PlayerWeaponStance WeaponStance { get; private set; }

    /// <summary>
    /// **冻结持枪姿态**（教学用，2026-11-04）：真的把枪冻在“还举在半空”的姿势。
    /// 连招蓄力教学拍要用它 —— 不冻的话，枪会在玩家蓄力期间自己收回（用户反馈：「长枪提前收回」）。
    /// 只停姿态推进，**不动全局 timeScale**（全局冻结会让「按住」判定失效 → 连招蓄力直接断）。
    /// </summary>
    public bool freezeWeaponStance;

    /// <summary>
    /// **防御意图**（2026-10-29 用户定：防御按键点按切换，点击立即发动）。
    /// 与手势输入完全分开：手势走 `MoveGesture → AttackType`，防御走这条布尔状态。
    /// </summary>
    public bool DefendHeld { get; private set; }

    /// <summary>防御开/关变化（表现层可订阅：按钮高亮、枪的举起/收枪）。</summary>
    public event System.Action<bool> OnDefendChanged;

    /// <summary>防御按键：点按切换（开 → 举枪；关 → 收枪出画）。</summary>
    public void ToggleDefend() => SetDefend(!DefendHeld);

    /// <summary>设置防御开/关。打开时**立即发动**（举枪 → 落防御位）。</summary>
    public void SetDefend(bool on)
    {
        if (DefendHeld == on) return;

        // **硬门**（2026-11-08 用户口径 3）：非战斗状态 / 输入门拦下 / 三选一弹窗
        //   → 防御键这时不该生效（与攻击手势的开关同一套口径，见 CanAcceptDefendIntent）。
        if (on && !CanAcceptDefendIntent())
        {
            DebugLog.Info("[Defend] 当前不能防御（非战斗状态 / 弹窗拦输入 / 三选一弹窗）");
            return;
        }

        // **出招时不能防御**（2026-10-29 用户定：出招与防御互斥，与既有动作设计一致）
        if (on && !CanStartDefend())
        {
            DebugLog.Info("[Defend] 出招中，不能防御");
            return;
        }

        DefendHeld = on;

        var stance = WeaponStance;
        if (stance != null)
        {
            if (on)
            {
                // 点击即发动：复用招架的挥入表现（无判定、无打断）。
                stance.PlayDefend(DefendConfig);
                // ⚠️ **启用防御不是招架** → 不该播招架音（2026-11-05 用户口径）。
                //   走专门的「启用格挡」事件（Player_DefendReady）；
                //   素材还没定（用户想要「轻微的握持声」）→ AudioManager 里 clip 留空 = 暂不播，
                //   素材到位后在 Battle.scene 的 Audio Manager 组件上填进去即可，不用改代码。
                AudioManager.Instance?.PostEvent("Player_DefendReady");
            }
            // 关闭时不做特殊处理：姿态链每帧看到「没有按住」→ 自动收枪出画。
        }

        OnDefendChanged?.Invoke(on);
        DebugLog.Info($"[Defend] 防御 {(on ? "开启" : "关闭")}");
    }

    /// <summary>
    /// 当前是否**占用了防御**（防御意图已开，或枪正在举起 / 已在防御位）→ 此时**不能出招**。
    /// 与“出招时不能防御”互为镜像，构成“出招 ↔ 防御”互斥（2026-10-29 用户定）。
    /// </summary>
    public bool IsDefendingActive =>
        DefendHeld || (WeaponStance != null && (WeaponStance.IsDefending || WeaponStance.IsSwingingIn));

    /// <summary>
    /// **硬门：防御意图能不能被接收**（2026-11-08 用户口径 3）。
    ///
    /// 与**攻击手势的开关同一套口径**（手势通道见 `InputManager`）：
    ///   • 非战斗状态（游戏结束 / 结算面板）→ 与 `AttackSystem.TryExecuteAttack` 的
    ///     `stageState != StageState.InProgress` 同源；
    ///   • 输入门拦下（结算面板 / 路线旅行 / 破防硬直 / 开场字幕）→ 与
    ///     `InputManager.gameplayInputEnabled`（= `!GameplayInputGate.IsBlocked`）同源；
    ///   • 三选一弹窗打开 → 弹窗自己把 `Time.timeScale` 压成 0，手势通道已关，防御要跟上。
    ///
    /// ⚠️ **软门不在这里**：出招动作锁 / 连段未结束 → 那一层走「预输入」
    ///    （`DefenseButton` 记住这次按压，等连段结束自动转进防御）。
    /// </summary>
    public bool CanAcceptDefendIntent()
    {
        if (stageState != StageState.InProgress) return false;
        if (GameplayInputGate.IsBlocked) return false;
        var choices = UpgradeChoiceManager.Instance;
        if (choices != null && choices.IsChoosing) return false;
        return true;
    }

    /// <summary>
    /// 现在能不能举枪防御：硬门（游戏结束 / 弹窗 / 输入门）+ 软门（出招动作锁）。
    ///
    /// ⚠️ 全工程只有两处调用：`SetDefend` 与 `DefenseButton.RefreshAvailability`。
    /// </summary>
    public bool CanStartDefend()
    {
        if (!CanAcceptDefendIntent()) return false;
        var attack = AttackSystem.Instance;
        if (attack != null && attack.IsActionPlaying) return false;
        return true;
    }

    /// <summary>防御用的招式资产（姿态与破防参数都挂在招架资产上）。</summary>
    private AttackSkillConfig DefendConfig =>
        heroConfig != null ? heroConfig.GetSkillConfig(AttackType.Parry) : null;

    // 事件
    public System.Action<float, float> OnHealthChanged; // current, max
    public System.Action<int> OnReviveCountChanged;
    public System.Action<int> OnKillCountChanged;
    public System.Action<int> OnCoinChanged;
    public System.Action<int, int> OnCoinGained; // (amount gained, total coins)
    public System.Action<int> OnWaveChanged;
    public System.Action<StageState> OnStageStateChanged;
    public System.Action OnPlayerDied;
    public System.Action<int> OnComboChanged;
    public System.Action<string> OnComboTrigger;
    public System.Action<float, float> OnExpChanged;     // (currentExp, requiredExp)
    public System.Action<int> OnLevelChanged;             // (currentLevel)
    public System.Action<int> OnLevelUp;                  // (newLevel)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Guard = new PlayerGuard(this);
        WeaponStance = new PlayerWeaponStance(this);
        // 暗源：只靠进攻获取（命中）
        HitFeedbackManager.OnPlayerHitEnemy += OnPlayerHitEnemy;
    }

    private void OnDestroy()
    {
        HitFeedbackManager.OnPlayerHitEnemy -= OnPlayerHitEnemy;
        if (Instance == this)
        {
            Instance = null;
        }

        // 蓄力减伤：取消订阅
        var input = PlayerInputHub.Current;
        if (input != null)
        {
            input.OnChargeBegan -= OnChargeBegan;
            input.OnChargeUpdated -= OnChargeUpdated;
            input.OnChargeEnded -= OnChargeEnded;
        }
    }

    private void Start()
    {
        // 主武器（2026-11-24）：把存档里装备的武器配置套上。换武器只在局外做，下一次进关生效。
        WeaponService.ApplyEquippedHeroConfig(this);

        if (heroConfig == null)
        {
            Debug.LogError("[PlayerState] heroConfig 未赋值！将使用默认值运行，部分功能可能受限");
            // 不 return，允许游戏在无配置时继续运行（使用默认值）
        }

        // 蓄力减伤：订阅 InputManager 的蓄力事件
        var input = PlayerInputHub.Current;
        if (input != null)
        {
            input.OnChargeBegan += OnChargeBegan;
            input.OnChargeUpdated += OnChargeUpdated;
            input.OnChargeEnded += OnChargeEnded;
        }

        ResetPlayer();
    }

    private void Update()
    {
        // 状态效果宿主：统一驱动玩家身上的状态（反伤护盾、破冰预备……）
        StatusHost.Tick(Time.deltaTime);

        // 防御姿态：破防值衰减 + 破防硬直计时
        if (Guard != null) Guard.Tick(Time.deltaTime);

        // 持枪姿态：**防御只认防御键的 hold**（2026-10-29 用户定）。
        // 旧的“按住屏幕任意处也算按住”必须去掉 —— 否则玩家想做别的指令
        // （点一下攻击 / 划一下 / 长按蓄力）时会被拖回防御状态。
        if (WeaponStance != null && !freezeWeaponStance)
        {
            WeaponStance.Tick(Time.deltaTime, DefendHeld);
        }

        // 更新冷却计时器（复用缓存列表，避免每帧 new List 分配）
        _cooldownKeysCache.Clear();
        _cooldownKeysCache.AddRange(cooldownTimers.Keys);
        for (int i = 0; i < _cooldownKeysCache.Count; i++)
        {
            var type = _cooldownKeysCache[i];
            if (cooldownTimers[type] > 0)
                cooldownTimers[type] -= Time.deltaTime;
        }

        if (damageReductionTimer > 0) damageReductionTimer -= Time.deltaTime;

        // 不屈（天赋）无敌计时
        if (_undyingTimer > 0f)
        {
            _undyingTimer -= Time.deltaTime;
            if (_undyingTimer <= 0f) _undyingTimer = 0f;
        }

        // 更新 Buff 计时器（复用缓存列表）
        _expiredBuffsCache.Clear();
        foreach (var kv in buffTimers)
        {
            if (kv.Value > 0f)
            {
                buffTimers[kv.Key] -= Time.deltaTime;
                if (buffTimers[kv.Key] <= 0f)
                    _expiredBuffsCache.Add(kv.Key);
            }
        }
        foreach (var t in _expiredBuffsCache)
            buffTimers.Remove(t);
    }

    /// <summary>
    /// 重置玩家状态（关卡开始时调用）
    /// heroConfig 为 null 时使用默认值，确保不报错
    /// </summary>
    public void ResetPlayer()
    {
        // heroConfig 为 null 时使用安全默认值
        currentHealth = MaxHealth;
        currentRevives = (heroConfig != null ? heroConfig.reviveCount : 0) + TalentCapabilities.ExtraReviveCount;
        killCount = 0;
        coinCount = 0;
        currentWave = 0;
        stageState = StageState.Starting;
        // 暗源：开新局清零（只能靠进攻重新攒）
        _shadowSource = 0f;
        OnShadowSourceChanged?.Invoke();

        currentLevel = 0;
        currentExp = 0f;
        acquiredUpgrades.Clear();
        UpgradeEffectManager.Instance?.ResetAll();
        // ResetAll 会清空饰品运行态（力士等），上限可能变小 → 把当前血量夹回新上限
        currentHealth = Mathf.Min(currentHealth, MaxHealth);

        // 测试配装（出击自带饰品 / 影之武装）：必须在 ResetAll 之后应用，否则会被清掉
        TestLoadoutService.ApplyIfConfigured();

        _isCharging = false;

        cooldownTimers.Clear();
        damageReductionPercent = 0f;
        damageReductionTimer = 0f;
        buffTimers.Clear();
        // 不屈（天赋）：每局一次 → 开新局重置
        _undyingUsed = false;
        _undyingTimer = 0f;
        // 元素一次性 BUFF 与破冰会话属于战斗内状态，开新局必须清空
        PlayerElementalBuffs.Clear();
        // 命中反应注册表（扩展点）：广播攻击结束（内置冰系 + 自定义处理器）。
        DamageReactionRegistry.EndAttack();

        float maxHp = MaxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHp);
        OnReviveCountChanged?.Invoke(currentRevives);
        OnKillCountChanged?.Invoke(0);
        OnCoinChanged?.Invoke(0);
        OnWaveChanged?.Invoke(0);
    }

    #region 伤害系统

    /// <summary>
    /// **生命上限**（资产值 + 天赋「铁血 / 体魄」加成 + 局内属性加成）。
    /// 所有涉及上限的地方都读它，别再直接读 <c>heroConfig.maxHealth</c>。
    /// </summary>
    public float MaxHealth
    {
        get
        {
            float baseMax = heroConfig != null ? heroConfig.maxHealth : 100f;
            float inRunBonus = UpgradeEffectManager.Instance != null ? UpgradeEffectManager.Instance.GetMaxHealthBonus() : 0f;
            float flat = baseMax + TalentCapabilities.ExtraMaxHealth + inRunBonus;
            // 力士护符（2026-11-26）：**先加后乘**，与属性池的定值分开
            return flat * (1f + AccessoryEffectRuntime.MaxHealthPercent);
        }
    }

    /// <summary>
    /// 局内生命上限加成生效时回调（2026-11-19）。
    /// 把**当前血量**一起补上 —— 否则上限涨了但血量不动，玩家看不到任何变化。
    /// </summary>
    public void OnMaxHealthBonusAdded(float amount)
    {
        if (amount <= 0f) return;
        currentHealth = Mathf.Min(currentHealth + amount, MaxHealth);
    }

    /// <summary>
    /// 玩家受到伤害
    /// </summary>
    public void TakeDamage(float damage, Enemy source = null)
    {
        if (stageState == StageState.Defeat || stageState == StageState.Victory) return;
        if (isInvincible || _undyingTimer > 0f) return;

        // 防御姿态：免伤，只累积破防值（破防值满 → 破防硬直）
        // 把攻击者传进去 → 防御能给出「格挡」反馈（攻击者卡肉 + 镜头震动）
        // **挥入（举枪）期间也算防御**：2026-10-29 用户定「挥入期受击免伤」，
        // 且此时直接跳位进防御位（PlayerWeaponStance.InterruptToDefend）。
        // ★ 2026-11-16 修正：**必须同时看 `DefendHeld`（防御意图）**。
        //   原条件只看「枪在手」（IsDefending || IsSwingingIn）⇒ 玩家**按了又松手**之后
        //   （防御意图已关闭），只要枪还在举（挥入要 0.42s），挨打**仍然免伤**
        //   ⇒ 实测「快速点击防御」＝不掉血、看着像白挨。
        //   ⇒ 口径：**按住防御键期间**免伤（挥入期也算）；**松开之后**就不再是防御 ⇒ 正常挨打。
        bool guardIntent = DefendHeld;   // 防御键是否还按着
        if (Guard != null && WeaponStance != null
            && guardIntent
            && (WeaponStance.IsDefending || WeaponStance.IsSwingingIn)
            && Guard.TryAbsorbDamage(damage, source, source != null ? source.guardBreakBonus : 0f))
        {
            if (WeaponStance.IsSwingingIn) WeaponStance.InterruptToDefend(DefendConfig);
            return;
        }
        DebugLog.Info($"[PlayerState] 正常受击 {damage:F0}（防御意图={guardIntent} 持枪={WeaponStance?.Phase.ToString() ?? "无"}）");

        float originalDamage = damage;

        // 反伤盾：蓄力期间受到伤害且来源有效 → 吸收伤害并反弹
        if (_isChargeReady && source != null && UpgradeEffectManager.Instance != null)
        {
            float reflectDamage = UpgradeEffectManager.Instance.AbsorbDamage(originalDamage);
            if (reflectDamage > 0f)
            {
                source.TakeDamage(reflectDamage, damageNumberColor: new Color(0.7f, 0.2f, 1f));
                DebugLog.Info($"[PlayerState] 反伤盾触发: 反弹 {reflectDamage:F0} 伤害 (原始 {originalDamage:F0})");
                // 护盾仍存在 → 完全吸收本次伤害，玩家不扣血
                if (UpgradeEffectManager.Instance.GetHasReflectShield())
                    return;
            }
        }

        float finalDamage = originalDamage;
        // 常驻减伤（局内属性「防御力」）+ 限时减伤 Buff，两者相加后统一结算
        float permanentReduction = UpgradeEffectManager.Instance != null ? UpgradeEffectManager.Instance.GetDamageReduction() : 0f;
        float timedReduction = damageReductionTimer > 0f ? damageReductionPercent : 0f;
        float totalReduction = Mathf.Clamp01(permanentReduction + timedReduction);
        if (totalReduction > 0f)
        {
            finalDamage = originalDamage * (1f - totalReduction);
        }

        // 蓄力减伤（与招架减伤乘法叠加）
        if (_isCharging && UpgradeEffectManager.Instance != null)
        {
            float chargeReduction = UpgradeEffectManager.Instance.GetChargeDamageReduction();
            if (chargeReduction > 0f)
                finalDamage *= (1f - chargeReduction);
        }

        // 不屈（天赋）：这次伤害会跌破 30% 生命 → 免疫本次伤害 + 2 秒无敌（每局 1 次）
        if (TalentCapabilities.UndyingUnlocked && !_undyingUsed && _undyingTimer <= 0f)
        {
            float maxHp = MaxHealth;
            if (maxHp > 0f && currentHealth - finalDamage < maxHp * TalentStatService.UndyingHealthThreshold)
            {
                _undyingUsed = true;
                _undyingTimer = TalentStatService.UndyingInvincibleSeconds;
                Debug.Log($"[PlayerState] 不屈触发：免疫本次伤害 {finalDamage:F0}，获得 {TalentStatService.UndyingInvincibleSeconds:F0} 秒无敌");
                OnHealthChanged?.Invoke(currentHealth, maxHp);
                return;
            }
        }

        currentHealth -= finalDamage;
        if (_isCharging && finalDamage > 0f && UpgradeEffectManager.Instance != null)
            UpgradeEffectManager.Instance.RegisterChargeHitShockwaveHit();
        OnHealthChanged?.Invoke(currentHealth, MaxHealth);
        // 受击震动已暂时关闭（安卓端不合适），后续在其他功能情景中重新启用
        // Handheld.Vibrate();

        // ★ 正常受击（没被防御挡住）时，**持枪实体也要有受击姿态**（2026-11-16）。
        //   玩家挨打时枪往往还在画面上（收枪中 / 举枪中），
        //   而持枪姿态的受击表现原本只挂在**防御分支**（PlayerGuard.TryAbsorbDamage）上
        //   ⇒ 收枪中挨打时枪完全没反应 ⇒「挨打」这件事在枪上没有着落。
        //   ⇒ 这里补上：歪 + 沉 + 退（同一套受击姿态）+ 命中定格。
        if (WeaponStance != null && WeaponStance.Phase != PlayerWeaponStance.StancePhase.Idle)
        {
            WeaponStance.Recoil(DefendConfig);
            WeaponStance.ApplyHitStop(DefendConfig != null ? DefendConfig.parryGuardBlockHitStopSeconds : 0.033f);
        }

        Debug.Log($"[PlayerState] 受到伤害: {originalDamage}(原始) -> {finalDamage}(最终), 剩余生命: {currentHealth}");

        if (currentHealth <= 0f)
        {
            HandleDeath();
        }
    }

    /// <summary>
    /// 直接扣血：**绕过防御与反伤护盾**（毒 / 灼烧这类持续伤害用）。
    ///
    /// ★ 为什么不能用 <see cref="TakeDamage"/>：那条路径会先走防御吸收（防御态免伤），
    ///   而“投壶兵的毒不被防御抵消”正是需求本身（防御只能免掉直接伤害）。
    /// </summary>
    public void TakeDamageUnblockable(float amount)
    {
        if (amount <= 0f) return;
        if (stageState == StageState.Defeat || stageState == StageState.Victory) return;
        currentHealth -= amount;
        OnHealthChanged?.Invoke(currentHealth, MaxHealth);
        DebugLog.Info($"[PlayerState] 中毒扣血 {amount:F1}，剩余 {currentHealth:F0}");
        if (currentHealth <= 0f) HandleDeath();
    }

    /// <summary>玩家是否处于中毒（投壶兵的陶壶命中留下的毒）。</summary>
    public bool HasPoison => StatusHost.Get(PlayerPoisonStatus.Id) != null;

    /// <summary>
    /// 施加中毒（**不可被防御抵消**）：投壶兵命中后留下的毒。
    /// 同 id 后登记者覆盖先登记者 ⇒ 反复命中只刷新强度/时长，不叠层。
    /// </summary>
    public void ApplyPoison(float damagePerTick, float durationSeconds, float tickInterval = 0.5f)
    {
        if (damagePerTick <= 0f || durationSeconds <= 0f) return;
        var existing = StatusHost.Get(PlayerPoisonStatus.Id) as PlayerPoisonStatus;
        if (existing != null)
        {
            existing.Refresh(damagePerTick, durationSeconds);
            return;
        }
        StatusHost.Add(new PlayerPoisonStatus(this, damagePerTick, durationSeconds, tickInterval));
    }

    /// <summary>
    /// 回复生命值（不超过最大值）
    /// </summary>
    public void Heal(float amount)
    {
        if (stageState == StageState.Defeat || stageState == StageState.Victory) return;
        float maxHp = MaxHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHp);
        OnHealthChanged?.Invoke(currentHealth, maxHp);
    }

    /// <summary>
    /// 处理玩家死亡
    /// </summary>
    private void HandleDeath()
    {
        // 防身护符：**先用饰品的复活次数**（用户 2026-11-26 口径），用尽后移除饰品
        if (AccessoryEffectRuntime.TryConsumeRevive(out var reviveCharm, out float reviveHealPercent))
        {
            float heal = reviveHealPercent > 0f ? Mathf.Clamp01(reviveHealPercent) : 0.5f;
            currentHealth = Mathf.Clamp(MaxHealth * heal, 1f, MaxHealth);
            OnHealthChanged?.Invoke(currentHealth, MaxHealth);
            int remaining = AccessoryEffectRuntime.GetRemainingRevives(reviveCharm.upgradeId);
            Debug.Log($"[PlayerState] 饰品复活：{reviveCharm.displayName}，恢复至 {currentHealth:F0}/{MaxHealth:F0}，剩余 {remaining} 次");
            if (remaining <= 0 && AccessoryLoadout.TryRemove(reviveCharm))
                Debug.Log($"[PlayerState] {reviveCharm.displayName} 次数用尽，已移除");
            return;
        }

        if (currentRevives > 0)
        {
            // 复活
            currentRevives--;
            // BUG FIX: heroConfig null 保护，避免 Scene 重载时序问题或配置缺失导致 NPE。
            // 如果 heroConfig 为 null，使用硬编码默认值确保复活逻辑不崩溃。
            if (heroConfig == null)
            {
                Debug.LogError("[PlayerState] HandleDeath: heroConfig 为 null，使用默认值");
                currentHealth = MaxHealth * 0.5f; // 默认 maxHealth=100, reviveHealthPercent=50%
            }
            else
            {
                currentHealth = MaxHealth * heroConfig.reviveHealthPercent;
            }
            OnHealthChanged?.Invoke(currentHealth, MaxHealth);
            OnReviveCountChanged?.Invoke(currentRevives);
            Debug.Log($"[PlayerState] 复活！剩余复活次数: {currentRevives}, 生命值: {currentHealth}");
        }
        else
        {
            // 真正死亡
            stageState = StageState.Defeat;
            OnStageStateChanged?.Invoke(StageState.Defeat);
            OnPlayerDied?.Invoke();
            Debug.Log("[PlayerState] 玩家阵亡，游戏结束");
        }
    }

    #endregion

    #region 攻击冷却

    /// <summary>
    /// 检查攻击是否可用
    /// </summary>
    public bool IsAttackReady(AttackType attackType)
    {
        return !cooldownTimers.ContainsKey(attackType) || cooldownTimers[attackType] <= 0f;
    }

    /// <summary>
    /// 触发攻击冷却
    /// </summary>
    public void StartCooldown(AttackType attackType)
    {
        float cooldown = GetCooldownDuration(attackType);
        cooldownTimers[attackType] = cooldown;
    }

    /// <summary>
    /// 获取攻击冷却进度（0~1, 0=可用）
    /// </summary>
    public float GetCooldownProgress(AttackType attackType)
    {
        float timer = cooldownTimers.ContainsKey(attackType) ? cooldownTimers[attackType] : 0f;
        float duration = GetCooldownDuration(attackType);
        if (duration <= 0f) return 0f;
        return Mathf.Clamp01(timer / duration);
    }

    private float GetCooldownDuration(AttackType type)
    {
        if (heroConfig == null) return 1f;
        if (type == AttackType.Ultimate)
        {
            return heroConfig.ultimateSkillConfig != null ? heroConfig.ultimateSkillConfig.cooldown : 5f;
        }
        var cfg = heroConfig.GetSkillConfig(type);
        return cfg != null ? cfg.cooldown : 1f;
    }

    #endregion

    #region 升级系统

    /// <summary>
    /// 获取指定升级的当前等级（0=未获得）
    /// </summary>
    public int GetUpgradeLevel(string upgradeId)
    {
        for (int i = 0; i < acquiredUpgrades.Count; i++)
        {
            if (acquiredUpgrades[i].definition.upgradeId == upgradeId)
                return acquiredUpgrades[i].currentLevel;
        }
        return 0;
    }

    /// <summary>
    /// 获取升级到下一级所需经验，返回-1表示已满级
    /// </summary>
    public int GetExpRequiredForNextLevel()
    {
        if (expCurveConfig == null || expCurveConfig.expRequiredPerLevel == null) return -1;
        if (currentLevel >= expCurveConfig.expRequiredPerLevel.Count) return -1;
        return expCurveConfig.expRequiredPerLevel[currentLevel];
    }

    /// <summary>
    /// 增加经验值，返回实际触发的升级次数
    /// </summary>
    public int AddExp(float amount)
    {
        if (stageState != StageState.InProgress) return 0;
        if (expCurveConfig == null) return 0;

        currentExp += amount;
        int levelUps = 0;

        while (true)
        {
            int required = GetExpRequiredForNextLevel();
            if (required < 0) break;
            if (currentExp < required) break;

            currentExp -= required;
            currentLevel++;
            levelUps++;
            OnLevelChanged?.Invoke(currentLevel);
            OnLevelUp?.Invoke(currentLevel);
        }

        int nextReq = GetExpRequiredForNextLevel();
        float displayReq = nextReq > 0 ? nextReq : currentExp;
        OnExpChanged?.Invoke(currentExp, displayReq);

        return levelUps;
    }

    #endregion

    #region 统计

    public void ResetCooldownsForNodeTransition()
    {
        cooldownTimers.Clear();
    }


    /// <summary>
    /// 增加击杀数
    /// </summary>
    /// <summary>每次命中的暗源收益。</summary>
    public const float ShadowSourcePerHit = 1f;
    /// <summary>每次击杀的暗源收益。</summary>
    public const float ShadowSourcePerKill = 3f;

    /// <summary>玩家命中敌人 → 暗源 +1（只靠进攻获取）。</summary>
    private void OnPlayerHitEnemy(float damage, Enemy enemy, HitFeedbackSource source)
    {
        if (damage <= 0f) return;
        AddShadowSource(ShadowSourcePerHit);
    }

    public void AddKill()
    {
        killCount++;
        // 暗源：击杀额外收益
        AddShadowSource(ShadowSourcePerKill);

        // 追击（天赋）：击杀后攻击 CD −0.5s —— 把**正在走的**攻击冷却直接缩短
        float reduction = TalentCapabilities.KillAttackCooldownReduction;
        if (reduction > 0f && cooldownTimers.Count > 0)
        {
            // ⚠️ 不能直接 foreach 改字典的值（枚举器会失效 → 抛 InvalidOperationException）
            _killCooldownKeys.Clear();
            _killCooldownKeys.AddRange(cooldownTimers.Keys);
            for (int i = 0; i < _killCooldownKeys.Count; i++)
            {
                var key = _killCooldownKeys[i];
                if (cooldownTimers.TryGetValue(key, out float remain) && remain > 0f)
                    cooldownTimers[key] = Mathf.Max(0f, remain - reduction);
            }
        }

        OnKillCountChanged?.Invoke(killCount);
    }

    /// <summary>
    /// 增加铜钱
    /// </summary>
    public void AddCoins(int amount)
    {
        coinCount += amount;
        OnCoinChanged?.Invoke(coinCount);
        if (amount > 0) OnCoinGained?.Invoke(amount, coinCount);
    }

    /// <summary>
    /// 获取本局获得指定道具的数量（当前仅支持 Coin）
    /// </summary>
    public int GetSessionProp(PropType type)
    {
        if (type == PropType.Coin) return coinCount;
        return 0;
    }

    /// <summary>
    /// 设置当前波次
    /// </summary>
    public void SetCurrentWave(int wave)
    {
        currentWave = wave;
        OnWaveChanged?.Invoke(wave);
    }

    /// <summary>
    /// 设置关卡状态
    /// </summary>
    public void SetStageState(StageState state)
    {
        stageState = state;
        OnStageStateChanged?.Invoke(state);
    }

    #endregion

    #region Buff 系统

    /// <summary>
    /// 检查是否拥有指定 Buff ✅（**按 id 字符串** ✅ —— 与 `BuffManager` ✅ ✅ / `ActiveBuff.buffId` ✅ ✅ 同一套 ✅ ✅）。
    /// → 状态不再受枚举限制 ✅ ✅：新增一种状态 = **加一条 id** ✅ ✅（数值走资产 ✅ ✅）。
    /// </summary>
    public bool HasBuff(string buffId)
    {
        return !string.IsNullOrEmpty(buffId) && buffTimers.ContainsKey(buffId);
    }

    /// <summary>
    /// 应用 Buff（duration=0 表示永久）✅。
    /// </summary>
    public void ApplyBuff(string buffId, float duration = 0f)
    {
        if (string.IsNullOrEmpty(buffId)) return;
        buffTimers[buffId] = duration;
    }

    /// <summary>
    /// 移除 Buff ✅。
    /// </summary>
    public void RemoveBuff(string buffId)
    {
        if (string.IsNullOrEmpty(buffId)) return;
        buffTimers.Remove(buffId);
    }

    [Header("战斗状态定义 ✅（机制型 ✅ —— 数值写资产 ✅ ✅）")]
    [Tooltip("**概率击飞**状态定义 ✅ —— 触发概率 ✅ / 默认时长 ✅ 写在这里 ✅ ✅（原先 0.3 写死在代码里 ✅ ❗）")]
    public CombatBuffDefinition probabilityLaunchBuff;

    /// <summary>概率击飞的触发概率 ✅（没配定义 ✅ → 0 ✅ = 永不触发 ✅）。</summary>
    public float LaunchProbability => probabilityLaunchBuff != null ? probabilityLaunchBuff.launchProbability : 0f;

    #endregion

    #region 减伤Buff

    /// <summary>
    /// 应用减伤Buff（招架成功后调用）
    /// </summary>
    public void ApplyDamageReduction(float percent, float duration)
    {
        damageReductionPercent = percent;
        damageReductionTimer = duration;
    }

    #endregion

    #region 蓄力减伤事件

    private void OnChargeBegan(Vector2 pos)
    {
        _isCharging = true;
        _isChargeReady = false;
        _shieldGrantedThisCharge = false;
        if (UpgradeEffectManager.Instance != null)
        {
            UpgradeEffectManager.Instance.SetCharging(true);
        }
    }

    private void OnChargeUpdated(Vector2 pos, float progress)
    {
        _isChargeReady = progress >= 1f;

        // 蓄力进度达到阈值时授予护盾（仅一次），避免短按消耗 CD
        if (!_shieldGrantedThisCharge && progress >= shieldGrantProgress)
        {
            _shieldGrantedThisCharge = true;
            UpgradeEffectManager.Instance?.TryGrantShield();
        }
    }

    private void OnChargeEnded()
    {
        _isCharging = false;
        _isChargeReady = false;
        if (UpgradeEffectManager.Instance != null)
        {
            UpgradeEffectManager.Instance.SetCharging(false);
            UpgradeEffectManager.Instance.ClearShield();
        }
    }

    #endregion
}

/// <summary>
/// 已获得的升级记录
/// </summary>
[System.Serializable]
public class UpgradeAcquired
{
    public UpgradeDefinition definition;
    public int currentLevel;
}

/// <summary>
/// 攻击类型枚举——已移到 Assets/Scripts/Data/CombatEnums.cs（数据层，2026-10-20 批次 1）。
/// 保留此注释仅为定位：配置代码引用 AttackType 时不应再拉入 PlayerState。
/// </summary>
