using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Boss 常驻血条 — 由 BattleHUD 动态创建和管理。
/// 每帧轮询 Enemy.currentHealth/currentPoise，避免事件订阅时序问题。
/// </summary>
public class BossHealthUI : MonoBehaviour
{
    [Header("UI 元件")]
    public Image healthFill;
    public Image poiseFill;
    public Image diseaseFill;
    public Image burnFill;
    public TMP_Text diseaseLayersText;
    public TMP_Text bossNameText;
    public CanvasGroup canvasGroup;

    private Enemy _boss;
    private float _maxHealth;
    private float _maxPoise;
    private int _frameCounter;
    public Enemy BoundBoss => _boss;

    private static Sprite _whiteSprite;

    /// <summary>
    /// 绑定 Boss 并开始显示
    /// </summary>
    public void Bind(Enemy boss)
    {
        _boss = boss;
        _maxHealth = boss.maxHealth;
        _maxPoise = boss.maxPoise;

        // 确保 Fill Image 有源贴图（Filled 类型无 Sprite 时可能不渲染）
        // 优先使用 Inspector 中已拖入的 Sprite，仅在没有时创建默认白色贴图
        EnsureFillSprite(healthFill, new Color(0.85f, 0.15f, 0.15f));
        EnsureFillSprite(poiseFill, new Color(0.9f, 0.7f, 0.15f));

        if (bossNameText != null)
            bossNameText.text = boss.enemyName;

        boss.OnDeath += OnBossDeath;

        gameObject.SetActive(true);
        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        Debug.Log($"[BossHealthUI] Bind: {boss.enemyName}, hp={boss.currentHealth}/{_maxHealth}, " +
                  $"poise={boss.currentPoise}/{_maxPoise}");
    }

    private static void EnsureFillSprite(Image img, Color defaultColor)
    {
        if (img == null) return;
        if (img.sprite == null)
        {
            if (_whiteSprite == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color[16];
                for (int i = 0; i < 16; i++) pixels[i] = Color.white;
                tex.SetPixels(pixels);
                tex.Apply();
                _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
                _whiteSprite.hideFlags = HideFlags.DontSave;
            }
            img.sprite = _whiteSprite;
            img.color = defaultColor;
        }
    }

    /// <summary>
    /// 按 Boss 类型设置血条颜色（变体支持）
    /// </summary>
    public void SetStyle(Color healthColor, Color poiseColor)
    {
        if (healthFill != null) healthFill.color = healthColor;
        if (poiseFill != null) poiseFill.color = poiseColor;
    }

    private void Update()
    {
        if (_boss == null || _boss.state == EnemyState.Dead) return;

        if (healthFill != null)
        {
            float target = _maxHealth > 0f ? _boss.currentHealth / _maxHealth : 0f;
            if (!Mathf.Approximately(healthFill.fillAmount, target))
            {
                healthFill.fillAmount = target;
                healthFill.SetVerticesDirty();
            }
        }

        if (poiseFill != null)
        {
            // 架势恢复中优先用时间进度（不受击飞等状态切换影响），否则用 currentPoise
            float recoveryProgress = _boss.stunRecoveryProgress;
            float target = recoveryProgress < 1f
                ? recoveryProgress
                : (_maxPoise > 0f ? _boss.currentPoise / _maxPoise : 0f);
            if (!Mathf.Approximately(poiseFill.fillAmount, target))
            {
                poiseFill.fillAmount = target;
                poiseFill.SetVerticesDirty();
            }
        }

        UpdateDotStatus();

        // 每秒输出一次诊断日志
        _frameCounter++;
        if (_frameCounter % 60 == 0)
        {
            Debug.Log($"[BossHealthUI] Poll: {_boss.enemyName}, hp={_boss.currentHealth:F0}/{_maxHealth:F0} fill={healthFill?.fillAmount:F3}, " +
                      $"poise={_boss.currentPoise:F0}/{_maxPoise:F0} fill={poiseFill?.fillAmount:F3}, " +
                      $"bossState={_boss.bossState}, EnemyState={_boss.state}");
        }
    }

    private void UpdateDotStatus()
    {
        // 状态查询走 EnemyStatusRegistry（统一查询层）；显示的槽位仍是疾病条 / 灼烧条。
        var disease = EnemyStatusRegistry.GetStatus(_boss, EnemyStatusRegistry.Disease);
        var burn = EnemyStatusRegistry.GetStatus(_boss, EnemyStatusRegistry.Burn);

        LayoutDotBars(disease.active, burn.active);

        if (diseaseFill != null)
        {
            diseaseFill.gameObject.SetActive(disease.active);
            if (disease.active)
                diseaseFill.fillAmount = disease.progress;
        }

        if (burnFill != null)
        {
            burnFill.gameObject.SetActive(burn.active);
            if (burn.active)
                burnFill.fillAmount = burn.progress;
        }

        if (diseaseLayersText != null)
        {
            diseaseLayersText.gameObject.SetActive(disease.active);
            if (disease.active)
                diseaseLayersText.text = disease.stacks.ToString();
        }
    }

    private const float StatusRowGap = 4f;

    private void LayoutDotBars(bool hasDisease, bool hasBurn)
    {
        if (poiseFill == null) return;

        var poiseRect = poiseFill.rectTransform;
        Vector2 size = poiseRect.rect.size;
        if (size.y <= 0f) return;

        Vector2 firstRowPosition = new Vector2(
            poiseRect.anchoredPosition.x,
            poiseRect.anchoredPosition.y - size.y - StatusRowGap);
        LayoutDotBar(diseaseFill, firstRowPosition, size);
        LayoutDotBar(burnFill, hasDisease
            ? new Vector2(firstRowPosition.x, firstRowPosition.y - size.y - StatusRowGap)
            : firstRowPosition, size);

        if (diseaseLayersText != null && hasDisease)
        {
            var textRect = diseaseLayersText.rectTransform;
            textRect.anchorMin = new Vector2(0.5f, 1f);
            textRect.anchorMax = new Vector2(0.5f, 1f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = new Vector2(-size.x * 0.5f - 16f, firstRowPosition.y);
        }
    }

    private static void LayoutDotBar(Image bar, Vector2 anchoredPosition, Vector2 size)
    {
        if (bar == null) return;

        var rect = bar.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
    }

    private void OnBossDeath(Enemy enemy)
    {
        if (_boss != null)
        {
            _boss.OnDeath -= OnBossDeath;
            _boss = null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.DOFade(0f, 0.5f).SetUpdate(UpdateType.Normal, true).OnComplete(() => Destroy(gameObject));
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (_boss != null)
        {
            _boss.OnDeath -= OnBossDeath;
            _boss = null;
        }
    }
}
