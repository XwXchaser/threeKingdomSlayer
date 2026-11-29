using UnityEngine;

// HitFeedbackSource / HitFeedbackStrength 已移到 Assets/Scripts/Data/HitFeedbackEnums.cs
// （数据层，2026-10-20 批次 1）：纯枚举，但原先与持有 Enemy 引用的 HitFeedbackContext 同居，
// 导致配置层只要用到这两个枚举就被拉进打击反馈运行时。

public readonly struct HitFeedbackContext
{
    public readonly Enemy enemy;
    public readonly DamageType damageType;
    public readonly HitFeedbackSource source;
    public readonly HitFeedbackStrength strength;
    public readonly float damage;
    public readonly bool isSharedHealth;
    public readonly bool causesDisplacement;
    public readonly bool hasImpactPosition;
    public readonly Vector3 worldPosition;
    public readonly Vector3 impactDirection;
    public readonly HitReactionDirection hitReactionDirection;
    public readonly bool isDiseaseStabHit;

    public HitFeedbackContext(Enemy enemy, DamageType damageType, HitFeedbackSource source,
        HitFeedbackStrength strength, float damage, bool isSharedHealth, bool causesDisplacement,
        Vector3 worldPosition, Vector3 impactDirection = default, bool hasImpactPosition = false,
        bool isDiseaseStabHit = false, HitReactionDirection hitReactionDirection = HitReactionDirection.None)
    {
        this.enemy = enemy;
        this.damageType = damageType;
        this.source = source;
        this.strength = strength;
        this.damage = damage;
        this.isSharedHealth = isSharedHealth;
        this.causesDisplacement = causesDisplacement;
        this.hasImpactPosition = hasImpactPosition;
        this.worldPosition = worldPosition;
        this.impactDirection = impactDirection;
        this.hitReactionDirection = hitReactionDirection;
        this.isDiseaseStabHit = isDiseaseStabHit;
    }
}

public static class HitFeedbackManager
{
    public const bool EnableDebugLogs = true;

    private const float LightHitStopDuration = 0.045f;
    private const float StandardHitStopDuration = 0.09f;
    private const float HeavyHitStopDuration = 0.14f;

    /// <summary>
    /// 卡肉被应用时广播，参数为时长（秒）。
    /// 只在本次命中实际产生卡肉时触发，因此 DoT 与 HitFeedbackStrength.None 不会广播。
    /// </summary>
    public static event System.Action<float> OnHitStopApplied;

    /// <summary>
    /// **玩家命中敌人**（每次实际伤害结算触发一次）。
    /// 参数 = 本次伤害 / 目标 / 伤害来源。
    /// 暗源（影之武装资源）靠这个事件“只靠进攻获取”→ 防御姿态不会回暗源；
    /// 炼狱导管也用它（2026-11-26：只认武器与主动技能）。
    /// </summary>
    public static event System.Action<float, Enemy, HitFeedbackSource> OnPlayerHitEnemy;

    public static HitFeedbackContext CreateDamageContext(Enemy enemy, DamageType damageType,
        HitFeedbackSource source, HitFeedbackStrength strength, float damage, bool isSharedHealth = false,
        Vector3? impactPosition = null, Vector3 impactDirection = default, bool isDiseaseStabHit = false,
        HitReactionDirection hitReactionDirection = HitReactionDirection.None)
    {
        bool causesDisplacement = damageType == DamageType.Launch || source == HitFeedbackSource.Displacement;
        return new HitFeedbackContext(enemy, damageType, source, strength, damage, isSharedHealth,
            causesDisplacement, impactPosition ?? (enemy != null ? enemy.transform.position : Vector3.zero),
            impactDirection, impactPosition.HasValue, isDiseaseStabHit, hitReactionDirection);
    }

    public static float GetHitStopDuration(HitFeedbackStrength strength)
    {
        return strength switch
        {
            HitFeedbackStrength.Light => LightHitStopDuration,
            HitFeedbackStrength.Standard => StandardHitStopDuration,
            HitFeedbackStrength.Heavy => HeavyHitStopDuration,
            _ => 0f
        };
    }

    public static void Trigger(HitFeedbackContext context)
    {
        if (context.enemy == null || context.strength == HitFeedbackStrength.None)
            return;

        float duration = GetHitStopDuration(context.strength);

        if (EnableDebugLogs && context.strength >= HitFeedbackStrength.Standard)
        {
            Debug.Log($"[HitFeedback] Trigger enemy={context.enemy.DebugTag} source={context.source} type={context.damageType} diseaseStab={context.isDiseaseStabHit} strength={context.strength} duration={duration:F3}s shared={context.isSharedHealth} displacement={context.causesDisplacement} frame={Time.frameCount}");
        }

        // 卡肉广播：供招式状态机冻结阶段时钟，保持与视觉序列同步
        if (duration > 0f)
            OnHitStopApplied?.Invoke(duration);

        context.enemy.ApplyHitStop(duration);
        CameraFeedbackController.Instance?.RequestHit(context);
        if (context.source != HitFeedbackSource.SpikeTrap)
            PixelHitEffectManager.Instance?.RequestHit(context);

        // 暗源：只有“进攻造成的伤害”才回（DoT / 位移不算）
        if (context.source != HitFeedbackSource.Dot && context.source != HitFeedbackSource.Displacement)
        {
            OnPlayerHitEnemy?.Invoke(context.damage, context.enemy, context.source);
            // 饰品：炼狱导管（命中 → 减冷却 + 灼烧；每次手势最多一次减冷却）
            AccessoryEffectRuntime.HandlePlayerHit(context.enemy, context.damage, context.source);
        }
    }

    public static HitFeedbackStrength ResolveStrength(DamageType damageType,
        HitFeedbackSource source, float damage, bool isSharedHealth = false)
    {
        if (damage <= 0f || source == HitFeedbackSource.Dot)
            return HitFeedbackStrength.None;
        if (source == HitFeedbackSource.Phantom)
            return HitFeedbackStrength.Light;
        if (source == HitFeedbackSource.Passive || source == HitFeedbackSource.Item)
            return HitFeedbackStrength.Light;
        if (source == HitFeedbackSource.Ultimate)
            return HitFeedbackStrength.Heavy;
        if (source == HitFeedbackSource.Displacement || damageType == DamageType.Launch)
            return HitFeedbackStrength.Heavy;
        if (isSharedHealth)
            return HitFeedbackStrength.Light;
        return HitFeedbackStrength.Standard;
    }
}
