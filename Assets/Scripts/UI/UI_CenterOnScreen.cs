using UnityEngine;

/// <summary>
/// 保证挂载的 UI 对象在屏幕正中心
/// 用于 Canvas 下的面板、按钮等
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class UI_CenterOnScreen : MonoBehaviour
{
    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        Center();
    }

    /// <summary>
    /// 强制居中
    /// </summary>
    public void Center()
    {
        if (rect == null) return;

        // 设置锚点和 pivot 都在正中
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        // 清零偏移
        rect.anchoredPosition = Vector2.zero;
    }
}
