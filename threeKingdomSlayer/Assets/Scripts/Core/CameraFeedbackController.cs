using UnityEngine;
using DG.Tweening;

public sealed class CameraFeedbackController : MonoBehaviour
{
    public static CameraFeedbackController Instance { get; private set; }

    [Header("破防镜头")]
    [Tooltip("破防时的镜头震动时长（秒）：比普通格挡略长（破防是更大的冲击），但**幅度更小**。\n" +
             "⚠ 幅度 ≫ 时长容易读成「地动山摇」；宁可短而轻。")]
    [SerializeField] private float guardBreakDuration = 0.14f;
    [Tooltip("破防时的镜头震动强度（世界单位）。")]
    [SerializeField] private float guardBreakIntensity = 0.045f;

    [Header("震动参数")]
    [Tooltip("**整体震动强度倍率**（所有档位通用，默认 0.35）。调 0 = 等于关掉所有震动。\n" +
             "⚠ 2026-11-12 实测（竖屏第一人称）：原来的幅度会读成「地震」——\n" +
             "   ① 旋转项 = 强度×80°（重击档 2.8°）把整个画面甩出 ~2% 屏宽；\n" +
             "   ② 旋转的 vibrato 14 次 / 0.11s ≈ 127Hz 的高频抖动 ⇒ 读成「震」而不是「顶了一下」。\n" +
             "⇒ 现在：幅度砍到 1/3 + 旋转变成 ~20°/单位 + 抖动次数降到 4 ⇒ 一次「闷响」。\n" +
             "   格挡档现在约 2 像素位移 / 0.5° 倾斜；打击感主要由局部的定格 + 慢放承担。")]
    [SerializeField] private float shakeIntensityScale = 0.35f;
    [Tooltip("**旋转项的度数/单位强度**（默认 20）：旋转幅度 = 强度×这个系数。\n" +
             "原实现是 ×80°（重击档 2.8°）⇒ 整个画面在甩。")]
    [SerializeField] private float rotationDegreesPerUnit = 20f;
    [Tooltip("**旋转的抖动次数**（整段震动里来回几回，默认 4）。\n" +
             "⚠ 原来用 10~14 ⇒ 127Hz 的高频抖动，正是「地震感」的来源；次数少 = 一次闷响。")]
    [SerializeField] private int rotationVibrato = 4;

    [Header("镜头反馈")]
    [SerializeField] private float standardDuration = 0.07f;
    [SerializeField] private float standardIntensity = 0.012f;
    [SerializeField] private float heavyDuration = 0.11f;
    [SerializeField] private float heavyIntensity = 0.035f;
    [SerializeField] private float playerDamageDuration = 0.15f;
    [SerializeField] private float playerDamageIntensity = 0.07f;
    [SerializeField] private float requestCooldown = 0.12f;
    [Tooltip("背景（钉在屏幕上的 clip 空间四边形）跟随相机**滚转**的比例（默认 1）。\n" +
             "远景在无穷远 ⇒ 相机**平移**时它本来就不该动（动了就会与远景错位 ⇒ 「背景和场景不同步」）；\n" +
             "但相机**滚转**时它必须跟着转（否则整幅画面只有世界在歪 ⇒ 像地动山摇）。\n" +
             "0 = 完全不跟（回到「天空钉死」的老行为）。")]
    [Range(0f, 2f)] private float backgroundFollowRotation = 1f;
    [Tooltip("关闭背景跟随（回到「天空钉在屏幕上」的老行为）。\n" +
             "⚠ 勾上会恢复「地动山摇」读法（世界在歪、天空不动）。")]
    [SerializeField] private bool disableBackgroundFollow;
    [Tooltip("敌人受击时的相机旋转震动倍率。1 = 原有表现；0 = 只保留位移型轻微反馈，不产生整屏旋转。")]
    [SerializeField, Range(0f, 2f)] private float hitRotationScale = 1f;
    [Tooltip("玩家受击时的相机旋转震动倍率。1 = 原有表现。")]
    [SerializeField, Range(0f, 2f)] private float playerDamageRotationScale = 1f;
    [Tooltip("**只有重击才震镜头**。\n" +
             "2026-10-26：普通敌人受击时整个场景都在震（背景也跟着位移），\n" +
             "但设计要求是「**敌人自己震**」（受击缩放/闪白），镜头只给重击/格挡这类关键帧。")]
    [SerializeField] private bool heavyOnlyCameraShake = true;

    // ── 破防镜头后退（dolly）────────────────────────────────────────
    //   用户口径（2026-11-17）：破防时相机**后退**，按破防后的回复时间归位；
    //   位移与归位都必须走曲线，不能线性。
    //   ★ 为什么不是「另起一条 tween 动 transform」：震动 tween 每帧把 transform
    //     写回 `_baseLocalPosition` ⇒ 破防后只要再来一次格挡/受伤震屏，相机就会被拽回原机位。
    //     ⇒ 这里把相机位姿收敛成**唯一合成点**（LateUpdate）：基准机位 + 后退 + 震动。
    [Header("破防镜头后退（dolly）")]
    [Tooltip("破防时相机后退的距离（世界单位）。0 = 关闭。")]
    [SerializeField] private float guardBreakDollyDistance = 2f;
    [Tooltip("后退（受冲击）时长。曲线固定 OutQuint：起步最猛、迅速失速 ⇒ 读成「被顶开」而不是「被推走」。")]
    [SerializeField] private float guardBreakDollyOutSeconds = 0.16f;
    [Tooltip("**停住时长**（2026-11-17 用户定：先突然后退 → 停一段 → 再开始回位）。\n" +
             "停在最后退位不动，让「被打退」这一下被看见；剩余时间全部留给回位。")]
    [SerializeField] private float guardBreakDollyHoldSeconds = 1f;
    [Tooltip("归位兜底时长（只在调用方没给「总回复时长」时使用）。")]
    [SerializeField] private float guardBreakDollyReturnSeconds = 1.34f;
    [Tooltip("true = 沿相机视线后退（纯 dolly：画面中心不动，只有整体缩小）。\n" +
             "false = 沿世界 -Z 后退（Inspector 里就是 Z-2，但因为相机俯 18°，画面中心会略微下移）。")]
    [SerializeField] private bool guardBreakDollyAlongViewAxis = true;

    // ── 普通格挡的轻微后退（2026-11-17）────────────────────────────
    //   用户口径：平时防御受击也要退一点，且**与当次扣除的防御值正相关**。
    //   幅度参考：敌人深度（z≈9）1 单位 dolly ≈ 缩小 5.1%，前景枪 ≈ 12.8%；
    //   ⇒ 0.3 单位 = 敌人 1.5%、枪 3.8%：读得出“退了一点”，不会像换机位。
    [Header("格挡镜头后退（每次挡下都轻微后退）")]
    [Tooltip("命中重量 0（几乎无伤）时的后退距离（世界单位）。")]
    [SerializeField] private float blockDollyMinDistance = 0.06f;
    [Tooltip("命中重量 ≥ 1（标准兵一次命中 / 骑兵冲锋）时的后退距离（世界单位）。")]
    [SerializeField] private float blockDollyMaxDistance = 0.3f;
    [Tooltip("后退时长（OutQuad）。格挡是高频事件 ⇒ 必须短。")]
    [SerializeField] private float blockDollyOutSeconds = 0.06f;
    [Tooltip("归位时长（InOutSine）。")]
    [SerializeField] private float blockDollyReturnSeconds = 0.2f;

    private Sequence _feedbackSequence;
    private Sequence _fovTween;
    private Tween _dollyTween;
    private bool _breakDollyActive;            // 破防后退进行中：格挡的小后退不许抢通道
    private float _dollyBackDistance;          // 当前后退量（世界单位；0 = 在设计机位）
    private Vector3 _shakeOffset;              // 震动位移（相对当前基准机位）
    private Vector3 _shakeEuler;               // 震动旋转偏移（欧拉角，相对基准朝向）
    private float _lastRequestTime = -10f;
    private HitFeedbackStrength _activeStrength = HitFeedbackStrength.None;
    private Vector3 _baseLocalPosition;
    private Quaternion _baseLocalRotation;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        _baseLocalPosition = transform.localPosition;
        _baseLocalRotation = transform.localRotation;
    }

    /// <summary>
    /// 相机位姿的**唯一写入点**：基准机位 + 破防后退 + 震动。
    /// 放在 LateUpdate（晚于 DOTween 的 Normal 更新）⇒ 两种效果天然叠加，互不覆盖。
    /// </summary>
    private void LateUpdate()
    {
        transform.localPosition = _baseLocalPosition + DollyOffset + _shakeOffset;
        transform.localRotation = _baseLocalRotation * Quaternion.Euler(_shakeEuler);
        UpdateBackgroundFollow();
    }

    /// <summary>破防后退的世界位移（沿视线或世界 -Z，取决于配置）。</summary>
    private Vector3 DollyOffset =>
        (guardBreakDollyAlongViewAxis ? _baseLocalRotation * Vector3.back : Vector3.back) * _dollyBackDistance;

    private void OnDisable()
    {
        // 组件被关掉时别把相机留在偏离位（历史上该组件被误关过，落盘与启用状态都要看场景）
        _dollyTween?.Kill(false);
        _dollyTween = null;
        _dollyBackDistance = 0f;
        _breakDollyActive = false;
        _shakeOffset = Vector3.zero;
        _shakeEuler = Vector3.zero;
        transform.localPosition = _baseLocalPosition;
        transform.localRotation = _baseLocalRotation;
        UpdateBackgroundFollow();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        DOTween.Kill(transform, false);
        if (_feedbackSequence != null && _feedbackSequence.IsActive())
            _feedbackSequence.Kill(false);
        _feedbackSequence = null;
        _dollyTween?.Kill(false);
        _dollyTween = null;
        _dollyBackDistance = 0f;
        _breakDollyActive = false;
        // 背景跟随用的是全局着色器参数 ⇒ 组件销毁时必须清零，否则背景会永远偏着。
        Shader.SetGlobalVector(ScreenShakeId, Vector4.zero);
    }

    public void RequestHit(HitFeedbackContext context)
    {
        if (context.strength < HitFeedbackStrength.Standard)
            return;
        if (context.source == HitFeedbackSource.Dot)
            return;
        // 普通命中不震镜头（敌人自己震）；只有重击才给镜头反馈
        if (heavyOnlyCameraShake && context.strength < HitFeedbackStrength.Heavy)
            return;
        if (GameplayPause.UnscaledTime - _lastRequestTime < requestCooldown
            && context.strength <= _activeStrength)
            return;

        _lastRequestTime = GameplayPause.UnscaledTime;
        bool heavy = context.strength == HitFeedbackStrength.Heavy;
        Vector3 direction = GetImpactDirection(context.worldPosition);
        PlayFeedback(heavy ? heavyDuration : standardDuration,
            heavy ? heavyIntensity : standardIntensity,
            direction,
            hitRotationScale);
        _activeStrength = context.strength;
    }

    /// <summary>
    /// **格挡成功的反馈**（2026-10-26）：玩家用防御姿态挡下敌人攻击时，
    /// 镜头给一下重击级震动 —— 与「普通命中不震镜头」区分开，
    /// 让「挡住了」这个瞬间有明确的画面反馈。
    /// </summary>
    public void RequestGuardBlock(Vector3 worldPosition)
    {
        _lastRequestTime = GameplayPause.UnscaledTime;
        PlayFeedback(heavyDuration, heavyIntensity,
            GetImpactDirection(worldPosition), hitRotationScale);
        _activeStrength = HitFeedbackStrength.Heavy;
    }

    public void RequestPlayerDamage()
    {
        _lastRequestTime = GameplayPause.UnscaledTime;
        PlayFeedback(playerDamageDuration, playerDamageIntensity,
            Vector3.zero, playerDamageRotationScale);
        _activeStrength = HitFeedbackStrength.Heavy;
    }

    /// <summary>
    /// **背景跟随**（2026-11-12）：远景天空是**钉在屏幕上的 clip 空间四边形**
    /// （<c>YSkyBackground.shader</c>，不过投影矩阵）⇒ 相机一震、世界在动、天空钉住
    /// ⇒ 读成「地动山摇」。
    /// ⇒ 把相机相对基准位的**屏幕位移与滚转**写进全局着色器参数，让背景跟着一起动
    /// ⇒ 整帧一起抖 ⇒ 读成「镜头被顶了一下」。
    /// （只在相机偏离基准位时非零 ⇒ 推进/转向时远景仍然「固定或弱视差」）
    ///
    /// ⚠ **现在由 <see cref="LateUpdate"/> 调用**（2026-11-17 相机位姿收敛成唯一合成点之后）。
    ///   ⇒ 前提不变：本组件必须在**场景里落盘且 enabled**（历史上它曾被误关，
    ///   旧版的背景补偿因此变成死代码；改动相机时务必确认场景里的实例状态）。
    /// </summary>
    private void UpdateBackgroundFollow()
    {
        Vector4 shake = Vector4.zero;
        if (!disableBackgroundFollow)
        {
            // ★ 只跟**滚转**，不跟平移：背景是远景（无穷远）⇒ 相机平移时它本就不该动；
            //   若按某个深度去补偿，它就会与真正的远景（山/墙/树）错开 ⇒「背景和场景不同步」。
            //   滚转必须跟：否则整幅画面只有世界在歪 ⇒ 像地动山摇。
            Quaternion dq = transform.localRotation * Quaternion.Inverse(_baseLocalRotation);
            float roll = dq.eulerAngles.z;
            if (roll > 180f) roll -= 360f;
            float rotScale = backgroundFollowRotation > 0f ? backgroundFollowRotation : 1f;
            shake.z = -roll * Mathf.Deg2Rad * rotScale;
        }
        Shader.SetGlobalVector(ScreenShakeId, shake);
    }

    private static readonly int ScreenShakeId = Shader.PropertyToID("_LocusScreenShake");

    /// <summary>
    /// **破防的镜头反馈**（2026-11-12）：比普通格挡更长一点，但**幅度更小** ——
    /// 破防是「被顶开」，要读得出这一下，但幅度大 + 时长长容易读成「地动山摇」。
    /// 方向沿攻击来源（把镜头从攻击者那一侧顶开），与普通格挡同一套方向解算。
    /// </summary>
    public void RequestGuardBreak(Vector3 worldPosition)
    {
        _lastRequestTime = GameplayPause.UnscaledTime;
        // 破防用旧实例上没有的字段 ⇒ 值为 0 ⇒ 运行时兜底
        float dur = guardBreakDuration > 0f ? guardBreakDuration : 0.14f;
        float inten = guardBreakIntensity > 0f ? guardBreakIntensity : 0.045f;
        PlayFeedback(dur, inten,
            GetImpactDirection(worldPosition), hitRotationScale);
        _activeStrength = HitFeedbackStrength.Heavy;
    }

    private Vector3 GetImpactDirection(Vector3 worldPosition)
    {
        Vector3 viewport = Camera.main != null
            ? Camera.main.WorldToViewportPoint(worldPosition)
            : new Vector3(0.5f, 0.5f, 0f);
        float horizontal = Mathf.Clamp((viewport.x - 0.5f) * 2f, -1f, 1f);
        float vertical = Mathf.Clamp((viewport.y - 0.5f) * 2f, -1f, 1f);
        return new Vector3(-horizontal, -vertical, 0f);
    }

    private void PlayFeedback(float duration, float intensity, Vector3 direction, float rotationScale)
    {
        _feedbackSequence?.Kill(false);
        _shakeOffset = Vector3.zero;
        _shakeEuler = Vector3.zero;

        // ⚠ 旧场景实例上没有这三个字段 ⇒ 值是 0 ⇒ 运行时兜底
        float scale = shakeIntensityScale > 0f ? shakeIntensityScale : 0.35f;
        float rotPerUnit = rotationDegreesPerUnit > 0f ? rotationDegreesPerUnit : 20f;
        int vib = rotationVibrato > 0 ? rotationVibrato : 4;

        Vector3 offset = direction.sqrMagnitude > 0.0001f
            ? direction.normalized * (intensity * scale)
            : new Vector3(intensity * 0.35f * scale, -intensity * 0.2f * scale, 0f);
        // 镜头反馈是游戏内容：登记到暂停门，暂停时镜头不再抖
        _feedbackSequence = GameplayPause.Bind(DOTween.Sequence().SetTarget(transform).SetUpdate(UpdateType.Normal, true));
        // ★ 震动不再直接写 transform（会和破防后退抢同一个属性），只动**偏移量**；
        //   由 LateUpdate 统一合成 ⇒ 后退与震动同时存在时两者都成立。
        _feedbackSequence.Append(DOTween.To(() => _shakeOffset, v => _shakeOffset = v, offset, duration * 0.35f).SetEase(Ease.OutQuad));
        _feedbackSequence.Append(DOTween.To(() => _shakeOffset, v => _shakeOffset = v, Vector3.zero, duration * 0.65f).SetEase(Ease.OutCubic));
        if (rotationScale > 0f)
        {
            // 旋转幅度：强度×度数/单位（默认 20 ⇒ 重击档 0.7°），抖动次数默认 4（一次「闷响」）
            //   曲线与旧版 DOShakeRotation 同一套（Harmonic / randomness 90 / fadeOut=false）。
            _feedbackSequence.Join(DOTween.Shake(() => _shakeEuler, v => _shakeEuler = v, duration,
                new Vector3(0f, 0f, intensity * rotPerUnit * rotationScale), vib, 90f, false,
                ShakeRandomnessMode.Harmonic).SetEase(Ease.OutQuad));
        }
        _feedbackSequence.OnComplete(ClearFeedbackOffsets);
        _feedbackSequence.OnKill(ClearFeedbackOffsets);
    }

    /// <summary>震动结束 / 被打断：把震动偏移归零（位置与朝向由 LateUpdate 重新合成）。</summary>
    private void ClearFeedbackOffsets()
    {
        _shakeOffset = Vector3.zero;
        _shakeEuler = Vector3.zero;
        _feedbackSequence = null;
        _activeStrength = HitFeedbackStrength.None;
    }

    /// <summary>
    [Header("重武器命中（抡斧等）镜头反馈")]
    [Tooltip("重武器命中时镜头被**顶开**的幅度（世界单位）。\n" +
             "重武器＝大质量：镜头应该是**低频、一次、大位移**的“被顶一下”，\n" +
             "而不是高频抖动（高频会读成噪声/地震，2026-11-15 用户已否掉“像地震”的方向）。\n" +
             "量级参考：抡斧命中时斧在相机前 ~4.5 单位处，1 单位 ≈ 415 px（1080×2160）⇒ 0.07 单位 ≈ 29 px ≈ 屏高 1.3%。")]
    [SerializeField] private float impactSwayDistance = 0.07f;
    [SerializeField] private float impactSwayDuration = 0.16f;
    [Tooltip("重武器命中的镜头**滚转**幅度（度）。刻意压得很小：滚转一大就变成“地动山摇”。")]
    [SerializeField] private float impactSwayRotationDegrees = 0.25f;

    /// <summary>
    /// **重武器命中的镜头“被顶开”**（2026-11-15 为抡斧新增）。
    ///
    /// 与普通命中震屏（<see cref="PlayFeedback"/>）的区别在**频率与幅度**：
    /// · 普通命中 = 高频小抖（默认 4 次/0.11s、≈5 px）⇒ 读成“打到了一下”
    /// · 本方法 = **一次**低频推移（0.16s、≈29 px）＋ 极小滚转（≤0.25°）⇒ 读成“被重物砸了一下”
    ///
    /// 方向沿冲击来源（把镜头从攻击者那侧顶开），与格挡同一套方向解算。
    /// ⚠ 项目规则：相机组件参数必须**落盘进场景资产**，否则 domain reload 后回退默认值。
    /// </summary>
    public void RequestImpactSway(Vector3 worldPosition)
    {
        _lastRequestTime = GameplayPause.UnscaledTime;
        float dist = impactSwayDistance > 0f ? impactSwayDistance : 0.07f;
        float dur = impactSwayDuration > 0f ? impactSwayDuration : 0.16f;
        float rotDeg = impactSwayRotationDegrees >= 0f ? impactSwayRotationDegrees : 0.25f;

        Vector3 dir = GetImpactDirection(worldPosition);
        Vector3 offset = dir.sqrMagnitude > 0.0001f
            ? dir.normalized * dist
            : new Vector3(0f, -dist * 0.6f, 0f);

        _feedbackSequence?.Kill(false);
        _shakeOffset = Vector3.zero;
        _shakeEuler = Vector3.zero;

        _feedbackSequence = GameplayPause.Bind(DOTween.Sequence().SetTarget(transform).SetUpdate(UpdateType.Normal, true));
        // 单次快推 → 慢回：读成“被顶开一下”，而不是持续抖
        _feedbackSequence.Append(DOTween.To(() => _shakeOffset, v => _shakeOffset = v, offset, dur * 0.22f).SetEase(Ease.OutQuad));
        _feedbackSequence.Append(DOTween.To(() => _shakeOffset, v => _shakeOffset = v, Vector3.zero, dur * 0.78f).SetEase(Ease.OutCubic));
        if (rotDeg > 0f)
        {
            // vibrato = 1 ⇒ 只摇一次（低频）；幅度极小 ⇒ 不读成地震
            _feedbackSequence.Join(DOTween.Shake(() => _shakeEuler, v => _shakeEuler = v, dur,
                new Vector3(0f, 0f, rotDeg), 1, 90f, false, ShakeRandomnessMode.Harmonic).SetEase(Ease.OutQuad));
        }
        _feedbackSequence.OnComplete(ClearFeedbackOffsets);
        _feedbackSequence.OnKill(ClearFeedbackOffsets);
    }

    /// 破防的**镜头推近**（REQ-006 · ⑤层）：FOV 脉冲（推近再回），**不是抖**。
    /// PBZ 的「成功瞬间」靠极短推近制造时间感；幅度必须小（≤2°）否则会动构图。
    /// ⚠ 推近幅度影响构图 ⇒ 参数进配置、默认保守，随时可关（幅度 = 0 即关闭）。
    /// ★ 2026-11-13：**推进后要有一段保持**（hold）⇒ 镜头在整个慢放窗口里持续“压着”，
    ///   慢放才读得出来（一次性推完就回 ⇒ 只剩一下普通抖动）。
    /// </summary>
    public void RequestGuardBreakPush(float fovDegrees, float holdSeconds = 0.55f)
    {
        RequestImpactPush(fovDegrees, holdSeconds);
    }

    /// <summary>
    /// **通用命中推近**（2026-11-15）：重武器命中（抡斧等）用的 FOV 推近。
    /// 与格挡推近同一条实现，只是语义分开（免得把“斧”写成“格挡”）。
    /// </summary>
    public void RequestImpactPush(float fovDegrees, float holdSeconds = 0.22f)
    {
        if (fovDegrees <= 0f) return;
        var cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        _fovTween?.Kill(false);
        float baseFov = cam.fieldOfView;
        float pushedFov = baseFov - fovDegrees;
        _fovTween = GameplayPause.Bind(DOTween.Sequence()
            .Append(DOTween.To(() => cam.fieldOfView, v => cam.fieldOfView = v, pushedFov, 0.08f)
                .SetEase(Ease.OutQuad))
            .Append(DOTween.To(() => cam.fieldOfView, v => cam.fieldOfView = v, pushedFov, Mathf.Max(0f, holdSeconds)))
            .Append(DOTween.To(() => cam.fieldOfView, v => cam.fieldOfView = v, baseFov, 0.3f)
                .SetEase(Ease.OutCubic))
            .SetUpdate(UpdateType.Normal, true));
        _fovTween.OnComplete(() => { cam.fieldOfView = baseFov; _fovTween = null; });
        _fovTween.OnKill(() => { cam.fieldOfView = baseFov; _fovTween = null; });
    }

    // ── 破防后退 API ──────────────────────────────────────────────

    /// <summary>
    /// **破防：相机后退（受冲击）→ 停住 → 按防御锁归位（缓慢）**。
    ///
    /// 三段锁死节奏（用户 2026-11-17 定：「先突然后退，停一段时间，然后开始回位」）：
    ///   ① 后退：<b>OutQuint</b>（0.16s）—— 起步速度 = 平均速度的 5 倍、终点速度为 0。
    ///      物理直觉：相机被一记冲击**瞬间顶开**，然后“撞到行程尽头”停住；
    ///      用 OutQuad/OutCubic 起手不够狠（读成“被慢慢推走”），线性则像“平移镜头”，都不像受击。
    ///   ② 停住：<see cref="guardBreakDollyHoldSeconds"/>（1s）不动 —— 让“被打退”这一下留在画面上，
    ///      否则紧接着就回位，会读成“碰了一下又弹回来”，没有“被顶开”的重量。
    ///   ③ 归位：<b>InOutSine</b>（剩余时间）—— 两端速度都为 0 的 S 形（缓慢起、缓慢落）。
    /// ⇒ 总时长 = <paramref name="recoverySeconds"/>（= 防御锁）：防御键亮起那一刻正好回到设计机位。
    /// </summary>
    public void RequestGuardBreakDolly(float recoverySeconds = -1f)
    {
        if (guardBreakDollyDistance <= 0f) return;
        _dollyTween?.Kill(false);

        float outDur = Mathf.Max(0.02f, guardBreakDollyOutSeconds);
        float total = recoverySeconds > 0f
            ? Mathf.Max(outDur + 0.10f, recoverySeconds)
            : outDur + Mathf.Max(0f, guardBreakDollyHoldSeconds) + Mathf.Max(0.05f, guardBreakDollyReturnSeconds);
        // 停住时长不能把回位时间吃干：至少留 0.1s 回位
        float holdDur = Mathf.Clamp(guardBreakDollyHoldSeconds, 0f, Mathf.Max(0f, total - outDur - 0.1f));
        float returnDur = Mathf.Max(0.1f, total - outDur - holdDur);

        var seq = DOTween.Sequence();
        seq.Append(DOTween.To(() => _dollyBackDistance, v => _dollyBackDistance = v,
            guardBreakDollyDistance, outDur).SetEase(Ease.OutQuint));
        seq.AppendInterval(holdDur);
        seq.Append(DOTween.To(() => _dollyBackDistance, v => _dollyBackDistance = v,
            0f, returnDur).SetEase(Ease.InOutSine));
        _dollyTween = GameplayPause.Bind(seq);
        _breakDollyActive = true;
        seq.OnComplete(() => _breakDollyActive = false);
        seq.OnKill(() => _breakDollyActive = false);
    }

    /// <summary>
    /// **普通格挡：轻微后退**（2026-11-17 用户定：平时防御受击也要退一点）。
    ///
    /// 与破防后退共用同一个通道（<c>_dollyBackDistance</c>），但：
    ///   · **破防期间一律不接**（<see cref="RequestGuardBreakDolly"/> 优先），否则会抢掉 2 单位的大后退；
    ///   · 幅度按**本次命中重量**插值：<paramref name="hitWeight"/> = 本次破防贡献 / 参考值（1 = 一次标准兵命中）。
    ///     挨得越重，退得越多（用户口径：与当次扣除的防御值正相关）。
    ///   · 节奏比破防快得多（退 0.06s / 回 0.2s）：格挡是高频事件，拖长了会读成“镜头在一下一下地泵”。
    /// </summary>
    public void RequestGuardBlockDolly(float hitWeight)
    {
        if (blockDollyMaxDistance <= 0f) return;
        if (_breakDollyActive) return;

        float w = Mathf.Clamp01(hitWeight);
        float dist = Mathf.Lerp(blockDollyMinDistance, blockDollyMaxDistance, w);
        if (dist <= 0.0001f) return;

        _dollyTween?.Kill(false);
        float outDur = Mathf.Max(0.01f, blockDollyOutSeconds);
        float returnDur = Mathf.Max(0.02f, blockDollyReturnSeconds);

        var seq = DOTween.Sequence();
        seq.Append(DOTween.To(() => _dollyBackDistance, v => _dollyBackDistance = v, dist, outDur)
            .SetEase(Ease.OutQuad));
        seq.Append(DOTween.To(() => _dollyBackDistance, v => _dollyBackDistance = v, 0f, returnDur)
            .SetEase(Ease.InOutSine));
        _dollyTween = GameplayPause.Bind(seq);
    }

    /// <summary>
    /// **提前归位**（例如防御锁提前解除 / 外部强制收尾）；默认时序用 <see cref="RequestGuardBreakDolly"/> 已足够。
    /// </summary>
    public void ReleaseGuardBreakDolly(float recoverySeconds = -1f)
    {
        _dollyTween?.Kill(false);
        _breakDollyActive = false;
        float dur = recoverySeconds > 0f
            ? Mathf.Max(0.05f, recoverySeconds - guardBreakDollyOutSeconds)
            : Mathf.Max(0.05f, guardBreakDollyReturnSeconds);
        if (_dollyBackDistance <= 0.0001f)
        {
            _dollyBackDistance = 0f;
            _dollyTween = null;
            return;
        }
        _dollyTween = GameplayPause.Bind(DOTween.To(() => _dollyBackDistance, v => _dollyBackDistance = v, 0f, dur)
            .SetEase(Ease.InOutSine));
    }

    /// <summary>立即归位（场景重置 / 死亡 / 强制清理）。</summary>
    public void ResetGuardBreakDolly()
    {
        _dollyTween?.Kill(false);
        _dollyTween = null;
        _dollyBackDistance = 0f;
        _breakDollyActive = false;
    }

    private void StopFeedback()
    {
        _feedbackSequence?.Kill(false);
        _feedbackSequence = null;
        _activeStrength = HitFeedbackStrength.None;
        _shakeOffset = Vector3.zero;
        _shakeEuler = Vector3.zero;
        transform.localPosition = _baseLocalPosition + DollyOffset;
        transform.localRotation = _baseLocalRotation;
    }
}
