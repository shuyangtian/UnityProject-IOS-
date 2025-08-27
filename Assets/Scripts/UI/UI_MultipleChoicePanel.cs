using UnityEngine;
using UnityEngine.UI;

public class UI_MultipleChoicePanel : MonoBehaviour
{
    [Header("选项 Toggles")]
    public Toggle optionA;
    public Toggle optionB;
    public Toggle optionC;

    [Header("正确答案索引 (0=A, 1=B, 2=C)")]
    public int correctAnswerIndex = 0;

    private Toggle[] allOptions;
    private bool hasAnswered = false;

    private void Awake()
    {
        allOptions = new Toggle[] { optionA, optionB, optionC };

        // ✅ 为每个 toggle 添加准确的点击事件（避免误触）
        for (int i = 0; i < allOptions.Length; i++)
        {
            int index = i; // 本地变量防止闭包错误
            allOptions[i].onValueChanged.AddListener((isOn) =>
            {
                if (isOn) onOptionSelected(index);
            });
        }
    }

    private void onOptionSelected(int selectedIndex)
    {
        if (hasAnswered) return;

        hasAnswered = true;

        for (int i = 0; i < allOptions.Length; i++)
        {
            var toggle = allOptions[i];
            var colors = toggle.colors;

            if (i == correctAnswerIndex)
            {
                colors.normalColor = new Color(0.2f, 0.7f, 0.3f); // ✅ 绿色
            }
            else if (i == selectedIndex)
            {
                colors.normalColor = new Color(1f, 0.2f, 0.2f); // ❌ 红色
            }

            // 强制刷新所有状态颜色（包括 selected/highlighted）
            colors.highlightedColor = colors.normalColor;
            colors.selectedColor = colors.normalColor;
            toggle.colors = colors;
        }

        Debug.Log($"✅ 用户选择：{selectedIndex}，正确是：{correctAnswerIndex}");
    }
}
