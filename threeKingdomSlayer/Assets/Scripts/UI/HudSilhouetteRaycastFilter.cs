using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 根据已填充中心的轮廓遮罩过滤 HUD 按钮的触摸射线。
/// 遮罩、Sprite 与布局 Rect 都由 Inspector 引用，不依赖运行时查找或纹理可读设置。
/// </summary>
[DisallowMultipleComponent]
public sealed class HudSilhouetteRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    [Tooltip("热区对应的图像区域；通常是按钮根或外框 RectTransform。")]
    [SerializeField] private RectTransform _targetRect;

    [Tooltip("完整透明画布上的白色实心轮廓；内部开口也应填充。")]
    [SerializeField] private Sprite _silhouette;

    [Tooltip("从下到上的轮廓行。每个十六进制数表示 4 个像素，最低位为该组中最左侧像素。")]
    [SerializeField, HideInInspector] private string[] _rows;

    [SerializeField, HideInInspector] private int _width;
    [SerializeField, HideInInspector] private int _height;
    [SerializeField, HideInInspector] private Sprite _bakedFrom;

    /// <summary>在导入或重新烘焙轮廓时调用；烘焙结果随组件序列化。</summary>
    public void SetSilhouetteData(RectTransform targetRect, Sprite silhouette, int width, int height, string[] rows)
    {
        _targetRect = targetRect;
        _silhouette = silhouette;
        _width = width;
        _height = height;
        _rows = rows;
        _bakedFrom = silhouette;
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (_targetRect == null || _silhouette == null || _bakedFrom != _silhouette ||
            _rows == null || _width <= 0 || _height <= 0 || _rows.Length != _height)
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_targetRect, screenPoint, eventCamera, out Vector2 local))
            return false;

        Rect rect = _targetRect.rect;
        if (rect.width <= 0f || rect.height <= 0f || !rect.Contains(local))
            return false;

        float u = (local.x - rect.xMin) / rect.width;
        float v = (local.y - rect.yMin) / rect.height;
        int x = Mathf.Clamp((int)(u * _width), 0, _width - 1);
        int y = Mathf.Clamp((int)(v * _height), 0, _height - 1);
        string row = _rows[y];
        int group = x >> 2;
        if (row == null || group >= row.Length) return false;

        char c = row[group];
        int bits = c >= '0' && c <= '9' ? c - '0' :
            c >= 'a' && c <= 'f' ? c - 'a' + 10 :
            c >= 'A' && c <= 'F' ? c - 'A' + 10 : 0;
        return (bits & (1 << (x & 3))) != 0;
    }
}
