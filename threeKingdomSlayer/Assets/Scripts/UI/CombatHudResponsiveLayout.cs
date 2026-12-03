using System.Text;
using UnityEngine;

/// <summary>
/// 战斗 HUD 响应式布局（灰盒阶段）。
///
/// 口径来源：<c>plan/combat-hud-responsive-layout-implementation-handoff-20261127.md</c>：
///   • 设计画布 960×1920（1080×2160、match=1 时的 Canvas 逻辑尺寸）；
///   • 顶栏与底部操作簇分别贴安全区上 / 下边，中间战场随设备高度增加；
///   • layoutScale = safeLocalRect.width / 960 是**唯一**统一缩放，不再叠加
///     <c>UIResolutionHelper.UIScale</c> 或 <c>CanvasScaler.scaleFactor</c>（设备像素缩放由 Canvas 自己完成）；
///   • 圆形 / 方形件等比缩放，不做横纵分别拉伸；
///   • 只在屏幕尺寸 / 安全区 / Canvas 尺寸变化时重算，不在 Update 里每帧写 RectTransform。
///
/// 明确不碰（见交接 §4.2）：<c>HudCard</c>、<c>FlipPanel</c>、<c>QTEFrame</c>、<c>qteIndicatorArea</c>、
/// <c>HeroHUDFlipCard</c> 的翻面状态与 QTE 输入锁。本组件只算已有视觉对象的位置与尺寸。
///
/// 位置唯一真源：本组件是下列对象 RectTransform 的唯一写者。武装槽的位置本来由
/// <see cref="FrontItemBar.LayoutSlots"/> 写；开启 <c>FrontItemBar._externalSlotLayout</c> 后它完全让位，
/// 由本组件写，避免两个系统互相覆盖。
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class CombatHudResponsiveLayout : MonoBehaviour
{
    // ── 设计坐标常量（文档 §2.1 / §2.5） ──
    public const float DesignWidth = 960f;
    public const float DesignHeight = 1920f;
    /// <summary>底部包围盒顶（设计坐标，按参考图宽度归一化）。</summary>
    public const float BottomEnvelopeTop = 525f;
    /// <summary>顶部包围盒底（设计坐标；Boss 状态行下边约距顶 239.5）。</summary>
    public const float TopEnvelopeBottom = 240f;

    /// <summary>一条设计坐标表项。<paramref name="FromTop"/> = 中心距安全区顶部（顶栏件）。</summary>
    public readonly struct DesignBox
    {
        public readonly string Id;
        public readonly Vector2 Center;
        public readonly Vector2 Size;
        public readonly bool FromTop;

        public DesignBox(string id, float centerX, float centerY, float width, float height, bool fromTop = false)
        {
            Id = id;
            Center = new Vector2(centerX, centerY);
            Size = new Vector2(width, height);
            FromTop = fromTop;
        }

        public string Describe()
        {
            return $"{Id} 设计中心=({Center.x},{Center.y}{(FromTop ? " 距顶" : "")}) 设计尺寸=({Size.x}x{Size.y})";
        }
    }

    // 2026-12-02：依据 HUD 权威图(1024×1536)按宽度映射至 960 设计单位。
    // 靠底控件的 y=(1536-参考图y)*960/1024；避免先按高度映射又按宽度缩放。
    // 尺寸是视觉/交互盒，实际 Sprite 中的透明留白在场景子 Image 上独立对齐。
    public static readonly DesignBox HeroPortraitBox = new DesignBox("H 玩家头像/大招", 159.4f, 163.1f, 210f, 210f);
    public static readonly DesignBox LevelOrbBox = new DesignBox("L 经验球", 84f, 354f, 100f, 100f);
    public static readonly DesignBox LevelOrbBadgeBox = new DesignBox("LB 经验球角标（预留，无对象）", 136f, 362.25f, 46f, 46f);
    public static readonly DesignBox Weapon1Box = new DesignBox("W1 武装槽 1", 240f, 400f, 169f, 169f);
    public static readonly DesignBox Weapon2Box = new DesignBox("W2 武装槽 2", 330f, 250f, 160f, 160f);
    public static readonly DesignBox ShadowSourceBox = new DesignBox("S 暗源位置（预留，无对象）", 103f, 424.5f, 160f, 81f);
    public static readonly DesignBox RewardCountBox = new DesignBox("R 装备奖励次数（预留，无对象）", 382f, 360.75f, 104f, 43f);
    public static readonly DesignBox DefenseBox = new DesignBox("D 防御键", 480f, 472.5f, 150f, 150f);
    public static readonly DesignBox PassiveRowBox = new DesignBox("A 饰品排容器（A1..A4 包围盒）", 647.35f, 238.13f, 463.1f, 107f);
    public static readonly DesignBox HealthBarBox = new DesignBox("HP 玩家生命条", 608f, 135.75f, 647f, 59f);
    public static readonly DesignBox Status1Box = new DesignBox("HS1 玩家状态 1（预留，无对象）", 105f, 43.5f, 52f, 54f);
    public static readonly DesignBox Status2Box = new DesignBox("HS2 玩家状态 2（预留，无对象）", 165f, 43.5f, 53f, 54f);
    public static readonly DesignBox Status3Box = new DesignBox("HS3 玩家状态 3（预留，无对象）", 224f, 43.5f, 53f, 54f);
    public static readonly DesignBox PauseBox = new DesignBox("P 暂停", 79f, 102f, 91f, 93f, true);
    public static readonly DesignBox BossBarBox = new DesignBox("B Boss 血槽（容器）", 454f, 142f, 616f, 52f, true);
    public static readonly DesignBox BossNameBox = new DesignBox("BN Boss 名称/架势（预留，无对象）", 505f, 73f, 503f, 55f, true);
    public static readonly DesignBox BossPortraitBox = new DesignBox("BP Boss 头像（预留，无对象）", 851f, 131f, 183f, 162f, true);
    public static readonly DesignBox BossStatus1Box = new DesignBox("BS1 Boss 状态 1（预留，无对象）", 249f, 213f, 53f, 53f, true);
    public static readonly DesignBox BossStatus2Box = new DesignBox("BS2 Boss 状态 2（预留，无对象）", 308f, 213f, 53f, 53f, true);
    public static readonly DesignBox BossStatus3Box = new DesignBox("BS3 Boss 状态 3（预留，无对象）", 368f, 213f, 53f, 53f, true);

    /// <summary>A1..A4：按参考图框体中心和宽度归一化，107 为控件盒尺寸。</summary>
    public static readonly DesignBox[] PassiveSlotBoxes =
    {
        new DesignBox("A1 饰品槽 1", 466.9f, 238.13f, 107f, 107f),
        new DesignBox("A2 饰品槽 2", 587.8f, 238.13f, 107f, 107f),
        new DesignBox("A3 饰品槽 3", 704.1f, 238.13f, 107f, 107f),
        new DesignBox("A4 饰品槽 4", 827.8f, 238.13f, 107f, 107f),
    };

    /// <summary>当前没有对应对象的预留区（只参与诊断，不创建占位对象、不新增数据语义）。</summary>
    public static readonly DesignBox[] ReservedBoxes =
    {
        LevelOrbBadgeBox, ShadowSourceBox, RewardCountBox,
        Status1Box, Status2Box, Status3Box,
        BossNameBox, BossPortraitBox, BossStatus1Box, BossStatus2Box, BossStatus3Box,
    };

    [Header("根")]
    [Tooltip("战斗根 Canvas 的 RectTransform（BattleHUD(Canvas)）。安全区换算与坐标基准。")]
    [SerializeField] private RectTransform battleCanvasRect;

    [Header("顶部（距安全区顶部）")]
    [SerializeField] private RectTransform pauseRect;
    [Tooltip("Boss 条父容器（BossBars）。Boss 条实例仍由 BattleHUD / BossHealthUI 创建与刷新。")]
    [SerializeField] private RectTransform bossBarsParent;

    [Header("底部（距安全区左下角）")]
    [SerializeField] private RectTransform heroPortraitRect;
    [SerializeField] private RectTransform levelOrbRect;
    [SerializeField] private RectTransform healthBarRect;
    [SerializeField] private RectTransform defenseRect;
    [SerializeField] private RectTransform passiveRowRect;
    [Tooltip("A1..A4 槽位（PassiveSkills/Slot_0..3），顺序与 PassiveSlotBoxes 一致。")]
    [SerializeField] private RectTransform[] passiveSlotRects = new RectTransform[4];

    [Header("武装槽")]
    [Tooltip("HudCard/FrontItemBar。布局会把它的原点放到安全区左下角，槽位本地坐标即“设计坐标 × layoutScale”。")]
    [SerializeField] private FrontItemBar frontItemBar;
    [Tooltip("W1 / W2 槽位（ItemSlot_0 / ItemSlot_1）。第三槽与 V1 额外槽没有设计坐标，不在这里。")]
    [SerializeField] private RectTransform[] weaponSlotRects = new RectTransform[2];

    // 只用于验证脚本：注入模拟的 Screen.safeArea（屏幕像素）。不序列化、不进 Inspector、不改变默认行为。
    [System.NonSerialized] private Rect? _safeAreaOverride;

    private Rect _safeLocalRect;
    private float _layoutScale = 1f;
    private float _layoutOriginX;
    private float _middleGap;
    private bool _applying;
    private string _safeAreaMode = "未计算";

    private Vector2 _lastScreen = new Vector2(-1f, -1f);
    private Vector2 _lastCanvasSize = new Vector2(-1f, -1f);
    private Rect _lastSafeArea;
    private Rect _lastAppliedSafeLocal;

    /// <summary>Canvas 局部单位 / 设计单位。</summary>
    public float LayoutScale => _layoutScale;
    /// <summary>安全区左下角在 Canvas 局部坐标里的 x。</summary>
    public float LayoutOriginX => _layoutOriginX;
    /// <summary>安全区在 Canvas 局部坐标里的矩形。</summary>
    public Rect SafeLocalRect => _safeLocalRect;
    /// <summary>设计包围盒几何检查值（不是获批的最小战场留白）。</summary>
    public float MiddleGap => _middleGap;
    /// <summary>实际参与计算的屏幕安全区（像素）。</summary>
    public Rect SafeAreaScreenPixels => _safeAreaOverride ?? Screen.safeArea;
    /// <summary>是否处于验证模拟安全区状态。</summary>
    public bool HasSafeAreaOverride => _safeAreaOverride.HasValue;
    /// <summary>根 Canvas 实际渲染的像素尺寸（= rect × scaleFactor）。</summary>
    public Vector2 CanvasPixelSize
    {
        get
        {
            if (battleCanvasRect == null) return Vector2.zero;
            var canvas = battleCanvasRect.GetComponent<Canvas>();
            float sf = canvas != null ? canvas.rootCanvas.scaleFactor : 1f;
            return battleCanvasRect.rect.size * sf;
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // 生命周期
    // ─────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (battleCanvasRect == null)
            battleCanvasRect = transform as RectTransform;
    }

    private void OnEnable()
    {
        ApplyLayout();
    }

    private void Start()
    {
        // OnEnable 时 Canvas 逻辑尺寸可能还没算完；开局再算一次。
        ApplyLayout();
    }

    private void Update()
    {
        if (_applying || battleCanvasRect == null) return;

        Vector2 screen = new Vector2(Screen.width, Screen.height);
        Rect safe = SafeAreaScreenPixels;
        Vector2 canvasSize = battleCanvasRect.rect.size;

        if (screen != _lastScreen || canvasSize != _lastCanvasSize || safe != _lastSafeArea)
            ApplyLayout();
    }

    private void OnRectTransformDimensionsChange()
    {
        if (_applying || !isActiveAndEnabled) return;
        ApplyLayout();
    }

    // ─────────────────────────────────────────────────────────────────────
    // 计算与写入
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>按当前屏幕 / 安全区 / Canvas 尺寸重算并写入所有受控 RectTransform。幂等。</summary>
    public void ApplyLayout()
    {
        if (_applying) return;
        if (battleCanvasRect == null) battleCanvasRect = transform as RectTransform;
        if (battleCanvasRect == null)
        {
            Debug.LogError("[CombatHudResponsiveLayout] battleCanvasRect 未赋值，布局跳过。");
            return;
        }

        if (!TryGetSafeLocalRect(out Rect safe, out string failReason))
        {
            Debug.LogWarning("[CombatHudResponsiveLayout] 安全区换算失败，布局跳过：" + failReason);
            return;
        }

        float scale = safe.width / DesignWidth;
        if (float.IsNaN(scale) || float.IsInfinity(scale) || scale <= 0f)
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] layoutScale 非法（{scale}），布局跳过。safe={safe}");
            return;
        }

        _applying = true;
        try
        {
            _safeLocalRect = safe;
            _layoutScale = scale;
            _layoutOriginX = safe.xMin;

            // 顶部：距安全区顶部锚定
            Place(pauseRect, PauseBox);
            Place(bossBarsParent, BossBarBox);

            // 底部：距安全区左下角锚定
            Place(heroPortraitRect, HeroPortraitBox);
            Place(levelOrbRect, LevelOrbBox);
            Place(healthBarRect, HealthBarBox);
            Place(defenseRect, DefenseBox);
            Place(passiveRowRect, PassiveRowBox);
            for (int i = 0; i < passiveSlotRects.Length && i < PassiveSlotBoxes.Length; i++)
                Place(passiveSlotRects[i], PassiveSlotBoxes[i]);

            ApplyWeaponSlots();

            _middleGap = safe.height - (BottomEnvelopeTop + TopEnvelopeBottom) * scale;

            _lastScreen = new Vector2(Screen.width, Screen.height);
            _lastSafeArea = SafeAreaScreenPixels;
            _lastCanvasSize = battleCanvasRect.rect.size;
        }
        finally
        {
            _applying = false;
        }

        if (_middleGap < 0f)
        {
            // 只报告，不自动改布局 / 隐藏 HUD / 中断战斗（交接 §2.5）。
            Debug.LogWarning($"[CombatHudResponsiveLayout] middleGap 为负：{_middleGap:F1}（screen={Screen.width}x{Screen.height}, " +
                             $"safeArea={SafeAreaScreenPixels}, canvas={battleCanvasRect.rect}, layoutScale={_layoutScale:F6}）");
        }

        LogIfChanged();
    }

    private void ApplyWeaponSlots()
    {
        if (frontItemBar == null)
        {
            Debug.LogWarning("[CombatHudResponsiveLayout] frontItemBar 未赋值：W1 / W2 不参与响应式布局。");
            return;
        }

        // FrontItemBar 退化为“安全区左下角的一个点”：槽位本地坐标 = 设计坐标 × layoutScale。
        var barRect = frontItemBar.transform as RectTransform;
        if (barRect != null)
            Place(barRect, new DesignBox("FrontItemBar 原点", 0f, 0f, 0f, 0f));

        if (weaponSlotRects == null) return;
        for (int i = 0; i < weaponSlotRects.Length; i++)
        {
            var box = i == 0 ? Weapon1Box : Weapon2Box;
            Place(weaponSlotRects[i], box);
        }
    }

    /// <summary>把目标写成“设计坐标下中心 / 尺寸”描述的位置（父空间换算后写入）。</summary>
    private void Place(RectTransform target, DesignBox box)
    {
        if (target == null)
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] 目标未赋值：{box.Id}");
            return;
        }

        var parent = target.parent as RectTransform;
        if (parent == null)
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] 目标没有 RectTransform 父级：{box.Id} ({target.name})");
            return;
        }

        if (!TryGetCanvasLocalCenter(box, out Vector2 canvasCenter)) return;

        float parentScale = GetScaleInCanvasUnits(parent, box.Id);
        if (float.IsNaN(parentScale)) return;

        // 设计坐标 → 根 Canvas 局部 → 世界 → 目标实际父级局部。
        Vector3 world = battleCanvasRect.TransformPoint(new Vector3(canvasCenter.x, canvasCenter.y, 0f));
        Vector3 parentLocal = parent.InverseTransformPoint(world);

        // 锚点 / 轴心固定成左下角 + 居中，避免拉伸锚点让 sizeDelta 含义漂移。
        target.anchorMin = Vector2.zero;
        target.anchorMax = Vector2.zero;
        target.pivot = new Vector2(0.5f, 0.5f);

        Rect parentRect = parent.rect;
        target.anchoredPosition = new Vector2(parentLocal.x - parentRect.xMin, parentLocal.y - parentRect.yMin);
        target.sizeDelta = new Vector2(box.Size.x * _layoutScale / parentScale,
                                        box.Size.y * _layoutScale / parentScale);
    }

    private bool TryGetCanvasLocalCenter(DesignBox box, out Vector2 canvasLocal)
    {
        canvasLocal = new Vector2(
            _layoutOriginX + box.Center.x * _layoutScale,
            box.FromTop
                ? _safeLocalRect.yMax - box.Center.y * _layoutScale
                : _safeLocalRect.yMin + box.Center.y * _layoutScale);

        if (float.IsNaN(canvasLocal.x) || float.IsNaN(canvasLocal.y))
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] 计算出的 Canvas 局部中心非法：{box.Id}");
            return false;
        }
        return true;
    }

    /// <summary>父级相对根 Canvas 的缩放（等比才允许；非等比会报告而不是把圆压成椭圆）。</summary>
    private float GetScaleInCanvasUnits(RectTransform parent, string who)
    {
        Vector3 p = parent.lossyScale;
        Vector3 c = battleCanvasRect.lossyScale;
        if (Mathf.Approximately(c.x, 0f) || Mathf.Approximately(c.y, 0f))
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] 根 Canvas 缩放为 0，跳过 {who}");
            return float.NaN;
        }

        float sx = p.x / c.x;
        float sy = p.y / c.y;
        if (Mathf.Abs(sx - sy) > 0.001f)
        {
            Debug.LogWarning($"[CombatHudResponsiveLayout] 父级非等比缩放 ({sx:F4}, {sy:F4})，跳过 {who}（不能把圆压成椭圆）。parent={parent.name}");
            return float.NaN;
        }
        return sx;
    }

    /// <summary>Screen.safeArea（或验证模拟值）→ 根 Canvas 局部矩形。</summary>
    private bool TryGetSafeLocalRect(out Rect safeLocal, out string failReason)
    {
        safeLocal = default;
        failReason = null;

        Rect screenSafe = SafeAreaScreenPixels;
        if (screenSafe.width <= 0f || screenSafe.height <= 0f)
        {
            failReason = $"safeArea 尺寸非法 ({screenSafe})";
            return false;
        }

        if (Screen.width <= 0 || Screen.height <= 0)
        {
            failReason = $"Screen 尺寸非法 ({Screen.width}x{Screen.height})";
            return false;
        }

        Vector2 canvasPixels = CanvasPixelSize;
        if (canvasPixels.x <= 0f || canvasPixels.y <= 0f)
        {
            failReason = $"Canvas 像素尺寸非法 ({canvasPixels})";
            return false;
        }

        // Editor 里切换 Game View 尺寸后 Screen.width/height 会滞后于真实渲染尺寸（实测：
        // Screen 仍是 1080×1920，而 Canvas 已经是 1080×2160）。此时按“安全区在屏幕上的归一化位置”
        // 映射回 Canvas；两者在真实设备上完全等价（Screen 与 Canvas 像素尺寸一致）。
        bool screenMatchesCanvas =
            Mathf.Abs(Screen.width - canvasPixels.x) <= 1f &&
            Mathf.Abs(Screen.height - canvasPixels.y) <= 1f;

        if (screenMatchesCanvas)
        {
            Camera cam = GetCanvasCamera();
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    battleCanvasRect, new Vector2(screenSafe.xMin, screenSafe.yMin), cam, out Vector2 bl) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    battleCanvasRect, new Vector2(screenSafe.xMax, screenSafe.yMax), cam, out Vector2 tr))
            {
                failReason = $"屏幕点无法投影到 Canvas 局部坐标（renderMode={(battleCanvasRect.GetComponent<Canvas>() != null ? battleCanvasRect.GetComponent<Canvas>().renderMode.ToString() : "无 Canvas")}）";
                return false;
            }

            if (!float.IsNaN(bl.x) && !float.IsNaN(tr.x))
            {
                safeLocal = Rect.MinMaxRect(bl.x, bl.y, tr.x, tr.y);
                if (safeLocal.width > 0f && safeLocal.height > 0f)
                {
                    _safeAreaMode = "屏幕点投影（Screen 与 Canvas 像素一致）";
                    return true;
                }
            }

            failReason = $"换算结果非法 bl={bl} tr={tr}";
            return false;
        }

        Rect canvasRect = battleCanvasRect.rect;
        float nx0 = screenSafe.xMin / Screen.width;
        float nx1 = screenSafe.xMax / Screen.width;
        float ny0 = screenSafe.yMin / Screen.height;
        float ny1 = screenSafe.yMax / Screen.height;
        safeLocal = Rect.MinMaxRect(
            canvasRect.xMin + nx0 * canvasRect.width,
            canvasRect.yMin + ny0 * canvasRect.height,
            canvasRect.xMin + nx1 * canvasRect.width,
            canvasRect.yMin + ny1 * canvasRect.height);

        if (safeLocal.width <= 0f || safeLocal.height <= 0f)
        {
            failReason = $"归一化换算结果非法 {safeLocal}";
            return false;
        }

        _safeAreaMode = $"归一化映射（Editor 尺寸滞后：Screen={Screen.width}x{Screen.height}, Canvas={canvasPixels.x}x{canvasPixels.y}）";
        return true;
    }

    private Camera GetCanvasCamera()
    {
        var canvas = battleCanvasRect.GetComponent<Canvas>();
        if (canvas == null) return null;
        // ScreenSpaceOverlay 用 null；ScreenSpaceCamera 必须用实际 worldCamera，不能硬编码。
        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    // ─────────────────────────────────────────────────────────────────────
    // 诊断 / 验证辅助
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>验证脚本用：注入模拟安全区（屏幕像素）。传 null 恢复真实 Screen.safeArea。</summary>
    public void SetSafeAreaOverrideForTesting(Rect? screenSafeArea)
    {
        _safeAreaOverride = screenSafeArea;
        ApplyLayout();
    }

    /// <summary>设计坐标 → 屏幕像素（用于把射线样例点换算成 EventSystem 可用的坐标）。</summary>
    public Vector2 DesignToScreenPoint(Vector2 designPoint, bool fromTop)
    {
        Rect sp = SafeAreaScreenPixels;
        float s = sp.width / DesignWidth;
        return new Vector2(
            sp.xMin + designPoint.x * s,
            fromTop ? sp.yMax - designPoint.y * s : sp.yMin + designPoint.y * s);
    }

    /// <summary>目标在根 Canvas 局部空间里的轴对齐包围框。</summary>
    public Rect GetCanvasLocalRect(RectTransform target)
    {
        if (target == null || battleCanvasRect == null) return default;
        var corners = new Vector3[4];
        target.GetWorldCorners(corners);
        float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 local = battleCanvasRect.InverseTransformPoint(corners[i]);
            if (local.x < minX) minX = local.x;
            if (local.x > maxX) maxX = local.x;
            if (local.y < minY) minY = local.y;
            if (local.y > maxY) maxY = local.y;
        }
        return Rect.MinMaxRect(minX, minY, maxX, maxY);
    }

    /// <summary>目标在屏幕像素空间里的轴对齐包围框。</summary>
    public Rect GetScreenRect(RectTransform target)
    {
        if (target == null) return default;
        Camera cam = GetCanvasCamera();
        var corners = new Vector3[4];
        target.GetWorldCorners(corners);
        float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector2 p = RectTransformUtility.WorldToScreenPoint(cam, corners[i]);
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.y < minY) minY = p.y;
            if (p.y > maxY) maxY = p.y;
        }
        return Rect.MinMaxRect(minX, minY, maxX, maxY);
    }

    /// <summary>目标矩形换回“设计坐标”（距安全区左 / 下，或距顶）用于和 §3 表对照。</summary>
    public Rect GetDesignRect(RectTransform target, bool fromTop)
    {
        Rect r = GetCanvasLocalRect(target);
        if (_layoutScale <= 0f) return default;
        float x0 = (r.xMin - _safeLocalRect.xMin) / _layoutScale;
        float x1 = (r.xMax - _safeLocalRect.xMin) / _layoutScale;
        float y0, y1;
        if (fromTop)
        {
            y0 = (_safeLocalRect.yMax - r.yMax) / _layoutScale;
            y1 = (_safeLocalRect.yMax - r.yMin) / _layoutScale;
        }
        else
        {
            y0 = (r.yMin - _safeLocalRect.yMin) / _layoutScale;
            y1 = (r.yMax - _safeLocalRect.yMin) / _layoutScale;
        }
        return Rect.MinMaxRect(x0, y0, x1, y1);
    }

    /// <summary>完整诊断串（屏幕 / 安全区 / Canvas / 缩放 / 中间空隙 / 受控对象实测设计框）。</summary>
    public string BuildDiagnostics()
    {
        var sb = new StringBuilder();
        var canvas = battleCanvasRect != null ? battleCanvasRect.GetComponent<Canvas>() : null;
        sb.AppendLine("[CombatHudResponsiveLayout] 诊断");
        sb.AppendLine($"  Screen={Screen.width}x{Screen.height}  canvasPixels={CanvasPixelSize}");
        sb.AppendLine($"  safeAreaScreen={SafeAreaScreenPixels}{(HasSafeAreaOverride ? "  <-- 验证模拟值" : "")}");
        sb.AppendLine($"  safeArea映射={_safeAreaMode}");
        sb.AppendLine($"  canvasRect={(battleCanvasRect != null ? battleCanvasRect.rect.ToString() : "<null>")}");
        sb.AppendLine($"  scaleFactor={(canvas != null ? canvas.rootCanvas.scaleFactor.ToString("F6") : "<无 Canvas>")}");
        sb.AppendLine($"  safeLocalRect={_safeLocalRect}");
        sb.AppendLine($"  layoutScale={_layoutScale:F6}  layoutOriginX={_layoutOriginX:F3}");
        sb.AppendLine($"  middleGap={_middleGap:F2}  (bottomEnvelopeTop={BottomEnvelopeTop}, topEnvelopeBottom={TopEnvelopeBottom})");
        sb.AppendLine("  ── 受控对象（设计坐标实测 vs 设计表） ──");
        AppendMeasured(sb, pauseRect, PauseBox);
        AppendMeasured(sb, bossBarsParent, BossBarBox);
        AppendMeasured(sb, heroPortraitRect, HeroPortraitBox);
        AppendMeasured(sb, levelOrbRect, LevelOrbBox);
        AppendMeasured(sb, healthBarRect, HealthBarBox);
        AppendMeasured(sb, defenseRect, DefenseBox);
        AppendMeasured(sb, passiveRowRect, PassiveRowBox);
        for (int i = 0; i < passiveSlotRects.Length && i < PassiveSlotBoxes.Length; i++)
            AppendMeasured(sb, passiveSlotRects[i], PassiveSlotBoxes[i]);
        if (weaponSlotRects != null)
            for (int i = 0; i < weaponSlotRects.Length; i++)
                AppendMeasured(sb, weaponSlotRects[i], i == 0 ? Weapon1Box : Weapon2Box);
        sb.AppendLine("  ── 预留区（无对象，仅设计值） ──");
        for (int i = 0; i < ReservedBoxes.Length; i++)
            sb.AppendLine("    " + ReservedBoxes[i].Describe());
        return sb.ToString();
    }

    private void AppendMeasured(StringBuilder sb, RectTransform target, DesignBox box)
    {
        if (target == null)
        {
            sb.AppendLine($"    {box.Id}: <未赋引用>");
            return;
        }
        Rect d = GetDesignRect(target, box.FromTop);
        sb.AppendLine($"    {box.Id}: 实测=({d.xMin:F1},{d.yMin:F1})-({d.xMax:F1},{d.yMax:F1}) " +
                      $"尺寸=({d.width:F1}x{d.height:F1}) | 设计=({box.Center.x - box.Size.x * 0.5f},{box.Center.y - box.Size.y * 0.5f})" +
                      $"-({box.Center.x + box.Size.x * 0.5f},{box.Center.y + box.Size.y * 0.5f}) 尺寸=({box.Size.x}x{box.Size.y})");
    }

    private void LogIfChanged()
    {
        if (_lastAppliedSafeLocal == _safeLocalRect &&
            Mathf.Approximately(_layoutScale, _lastAppliedSafeLocal.width / DesignWidth) &&
            _lastLoggedScreen == new Vector2(Screen.width, Screen.height))
        {
            return;
        }

        _lastAppliedSafeLocal = _safeLocalRect;
        _lastLoggedScreen = new Vector2(Screen.width, Screen.height);
        Debug.Log(BuildDiagnostics());
    }

    private Vector2 _lastLoggedScreen = new Vector2(-1f, -1f);
}
