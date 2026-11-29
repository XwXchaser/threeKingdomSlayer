using UnityEngine;

/// <summary>
/// **测试配装登记器**（2026-11-26）：挂在 Battle 场景里，把自己的配置资产交给
/// <see cref="TestLoadoutService"/>，之后每次 `PlayerState.ResetPlayer` 都会自动应用。
///
/// 只用于验收：正式包可以把这个组件禁用 / 移除，不影响玩法代码。
/// </summary>
[DefaultExecutionOrder(-1000)]
public class TestLoadoutApplier : MonoBehaviour
{
    [Tooltip("测试配装资产（菜单：一夫当关/测试配装）。留空 = 不应用。")]
    public TestLoadoutConfig config;

    private void Awake()
    {
        TestLoadoutService.Config = config;
    }

    private void OnDestroy()
    {
        if (TestLoadoutService.Config == config)
            TestLoadoutService.Config = null;
    }
}
