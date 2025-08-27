using UnityEngine;
using UnityEngine.UI;

public class NavButtonController : MonoBehaviour
{
    public Button[] navButtons;

    private Color selectedColor = new Color(0.6f, 0.6f, 0.6f);  // 灰色
    private Color normalColor = new Color(1f, 1f, 1f);          // 白色或原色

    void Start()
    {
        // 初始化按钮颜色
        foreach (var btn in navButtons)
        {
            btn.onClick.AddListener(() => OnNavButtonClicked(btn));
        }
    }

    void OnNavButtonClicked(Button clickedButton)
    {
        foreach (var btn in navButtons)
        {
            var colors = btn.colors;
            colors.normalColor = (btn == clickedButton) ? selectedColor : normalColor;
            btn.colors = colors;
        }
    }
}
