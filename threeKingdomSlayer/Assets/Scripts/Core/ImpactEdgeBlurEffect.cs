using UnityEngine;

/// <summary>
/// 屏幕层的**冲击模糊**（2026-11-17 用户定：屏幕反馈用模糊，不用贴图边框）。
///
/// 语义：不是「糊整屏」，而是**边缘糊、中心清晰** —— 中心的敌人出招、列排、伤害数字全都保持可读，
/// 只有视野边缘被“顶”得发虚，读成「我被撞了一下」。
///
/// 为什么不用贴图（用户 2026-11-17）：屏幕边框图是**固定形状的贴图**，强度只能靠透明度，
/// 一叠就变成“红边一闪”，与「冲击」的物理感无关；模糊是**画面本身**在变，强度可以连续调、可叠。
///
/// 为什么不用全屏模糊（历史教训）：2026-11-13/14 破防的「径向拖影 + 高斯 + 去饱和」被用户否掉并删除，
/// 原因之一是整屏都糊 ⇒ 画面读成掉帧/画质下降。这里只动边缘，中心像素**完全不参与**。
///
/// 成本：强度为 0 时组件整体 <c>enabled = false</c> ⇒ 不产生任何 OnRenderImage 调用（零开销）。
/// 触发时才跑「半分辨率 × 2 趟高斯 + 1 趟全分辨率合成」，且峰值只持续约 0.1s。
/// </summary>
public sealed class ImpactEdgeBlurEffect : MonoBehaviour
{
    public static ImpactEdgeBlurEffect Instance { get; private set; }

    [Header("着色器（必须引用资产，否则打包后 Shader.Find 找不到 Hidden 着色器）")]
    [SerializeField] private Shader shader;

    [Header("时间包络（真实秒；游戏暂停时冻结）")]
    [Tooltip("起：命中瞬间几乎立刻到峰值（0.03s ≈ 2 帧）。")]
    [SerializeField] private float attackSeconds = 0.03f;
    [Tooltip("保持：峰值停留。")]
    [SerializeField] private float holdSeconds = 0.02f;
    [Tooltip("收：缓慢消散（这一段决定“余韵”，不能比 0.08 更短，否则读成闪一下）。")]
    [SerializeField] private float releaseSeconds = 0.13f;

    [Header("外观")]
    [Tooltip("中心清晰区半径（归一化到屏幕边的距离，0 = 只有正中一点清晰，1 = 整屏都不糊）。")]
    [Range(0f, 1f)] [SerializeField] private float clearRadius = 0.55f;
    [Tooltip("到此距离完全糊满（1 = 屏幕边缘）。")]
    [Range(0f, 1.2f)] [SerializeField] private float edgeRadius = 1f;
    [Tooltip("采样半径（半分辨率像素）。越大越糊。配合 blurIterations 才线性可读：实际模糊半径 ≈ blurSize × √iterations。")]
    [Range(0f, 10f)] [SerializeField] private float blurSize = 4f;
    [Tooltip("**模糊迭代次数**（1~3）。每次 H+V 都是在上一次的结果上再模糊一次 ⇒\n" +
             "实际 sigma ≈ blurSize × √iterations（2 次 ≈ 1.41 倍，不是 2 倍；要真的翻倍用 blurSize 配合）。\n" +
             "迭代比单纯拉大半径更平滑：第二次的输入已经是糊过的图，不会出现“几个幽灵复印”的取样稀疏感。")]
    [Range(1, 3)] [SerializeField] private int blurIterations = 2;
    [Tooltip("边缘压暗量（0 = 只糊不暗）。轻微压暗会让“视野收缩”更明显。")]
    [Range(0f, 1f)] [SerializeField] private float edgeDarken = 0.12f;

    [Header("格挡强度（按**本次命中重量**插值：0 = 几乎无伤，1 = 一次标准兵命中）")]
    [Tooltip("命中重量 0 时的模糊强度（弓手的小伤害也有一点反馈，不能完全看不见）。")]
    [Range(0f, 2f)] [SerializeField] private float guardBlockMinStrength = 0.6f;
    [Tooltip("命中重量 ≥ 1（标准兵一次命中 / 骑兵冲锋）时的模糊强度。\n" +
             "⚠ 上限被 Play 里的 Clamp01 截在 1.0：填 >1 只是让“顶满”来得更早（重量 ≥ 0.4 就满），\n" +
             "  更强的观感要靠 blurSize / blurIterations。")]
    [Range(0f, 2f)] [SerializeField] private float guardBlockMaxStrength = 1.6f;

    [Header("限频（防止围攻时连续糊屏）")]
    [Tooltip("两次触发的最小间隔；间隔内只有**更强**的请求才会覆盖。")]
    [SerializeField] private float minInterval = 0.12f;

    private Material _material;
    private float _peakStrength;     // 本次包络的峰值
    private float _elapsed;          // 包络计时（真实秒）
    private float _lastPlayTime = -10f;

    private static readonly int BlurTexId = Shader.PropertyToID("_BlurTex");
    private static readonly int BlurTexelId = Shader.PropertyToID("_BlurTexel");
    private static readonly int BlurSizeId = Shader.PropertyToID("_BlurSize");
    private static readonly int StrengthId = Shader.PropertyToID("_Strength");
    private static readonly int ClearRadiusId = Shader.PropertyToID("_ClearRadius");
    private static readonly int EdgeRadiusId = Shader.PropertyToID("_EdgeRadius");
    private static readonly int EdgeDarkenId = Shader.PropertyToID("_EdgeDarken");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        var sh = shader != null ? shader : Shader.Find("Hidden/Locus/ImpactEdgeBlur");
        if (sh == null)
        {
            Debug.LogError("[ImpactEdgeBlur] 着色器缺失：请在组件上引用 Assets/Shaders/ImpactEdgeBlur.shader");
        }
        else
        {
            _material = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
        }

        // 空闲时彻底关掉：不产生任何 OnRenderImage 调用（移动端每帧一次全屏 pass 都不便宜）
        enabled = false;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (_material != null) Destroy(_material);
        _material = null;
    }

    private void OnDisable()
    {
        _peakStrength = 0f;
        _elapsed = 0f;
    }

    /// <summary>触发一次（<paramref name="strength"/> = 0~1 峰值）。</summary>
    public void Play(float strength)
    {
        if (_material == null) return;
        strength = Mathf.Clamp01(strength);
        if (strength <= 0.001f) return;

        float now = GameplayPause.UnscaledTime;
        // 限频：间隔内只有更强的请求才允许打断（围攻时多个敌人同帧命中 → 合并成一次更重的）
        if (now - _lastPlayTime < minInterval && strength <= _peakStrength) return;

        _lastPlayTime = now;
        // 连续命中时不要清零式重启：保留一部分当前强度，读成“又挨了一下”而不是“闪了两下”
        _peakStrength = Mathf.Max(strength, _peakStrength * 0.5f);
        _elapsed = 0f;
        enabled = true;
    }

    /// <summary>
    /// 防御受击（格挡）：强度随**本次命中重量**递增（<paramref name="hitWeight"/> = 本次破防贡献 / 参考值，
    /// 1.0 = 一次标准兵命中）。
    /// ★ 2026-11-17 用户定：与**当次扣除的防御值**正相关，而不是当前破防条比例。
    /// </summary>
    public void PlayGuardBlock(float hitWeight)
    {
        Play(Mathf.Lerp(guardBlockMinStrength, guardBlockMaxStrength, Mathf.Clamp01(hitWeight)));
    }

    /// <summary>当前包络值（0 = 不需要后处理）。</summary>
    private float CurrentAmount
    {
        get
        {
            if (_peakStrength <= 0.001f) return 0f;
            float attack = Mathf.Max(0.0001f, attackSeconds);
            float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / attack));

            float releaseStart = attackSeconds + holdSeconds;
            float release = Mathf.Max(0.0001f, releaseSeconds);
            float fall = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_elapsed - releaseStart) / release));

            return _peakStrength * rise * fall;
        }
    }

    private void Update()
    {
        // 暂停时冻结（GameplayPause.UnscaledDelta 在暂停期间为 0）
        float dt = GameplayPause.UnscaledDelta;
        if (dt <= 0f) return;

        _elapsed += dt;
        if (_elapsed >= attackSeconds + holdSeconds + releaseSeconds)
        {
            _peakStrength = 0f;
            _elapsed = 0f;
            enabled = false;   // 结束即关掉组件 ⇒ 回到零开销
        }
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        float amount = CurrentAmount;
        if (_material == null || amount <= 0.002f)
        {
            Graphics.Blit(src, dst);
            return;
        }

        int w = Mathf.Max(1, src.width / 2);
        int h = Mathf.Max(1, src.height / 2);
        var rtA = RenderTexture.GetTemporary(w, h, 0, src.format);
        var rtB = RenderTexture.GetTemporary(w, h, 0, src.format);
        rtA.filterMode = FilterMode.Bilinear;
        rtB.filterMode = FilterMode.Bilinear;

        _material.SetFloat(BlurSizeId, blurSize);
        _material.SetVector(BlurTexelId, new Vector4(1f / w, 1f / h, 0f, 0f));
        _material.SetFloat(StrengthId, amount);
        _material.SetFloat(ClearRadiusId, clearRadius);
        _material.SetFloat(EdgeRadiusId, edgeRadius);
        _material.SetFloat(EdgeDarkenId, edgeDarken);

        Graphics.Blit(src, rtA, _material, 0);   // 水平
        Graphics.Blit(rtA, rtB, _material, 1);   // 垂直
        // 多次迭代：在上一次模糊结果上继续糊 ⇒ 半径变大且不会出现取样稀疏的“幽灵复印”
        int iterations = Mathf.Clamp(blurIterations, 1, 3);
        for (int i = 1; i < iterations; i++)
        {
            Graphics.Blit(rtB, rtA, _material, 0);
            Graphics.Blit(rtA, rtB, _material, 1);
        }
        _material.SetTexture(BlurTexId, rtB);
        Graphics.Blit(src, dst, _material, 2);   // 合成（原图 + 模糊图）

        RenderTexture.ReleaseTemporary(rtA);
        RenderTexture.ReleaseTemporary(rtB);
    }
}
