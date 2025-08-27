using UnityEngine;
using UnityEngine.UI;

public class HighlightButtonSingle : MonoBehaviour
{
    private Button m_Button;
    private Color m_OriginalColor;
    private bool isHighlighted = false;

    void Start()
    {
        m_Button = GetComponent<Button>();
        m_OriginalColor = m_Button.colors.normalColor;

        m_Button.onClick.AddListener(OnButtonClicked);
    }

    void OnButtonClicked()
    {
        HighlightButton();
    }

    void HighlightButton()
    {
        ColorBlock cb = m_Button.colors;
        cb.normalColor = new Color(0.2f, 0.5f, 1f); // 高亮色
        m_Button.colors = cb;
        isHighlighted = true;
    }

    public void ResetHighlight()
    {
        ColorBlock cb = m_Button.colors;
        cb.normalColor = m_OriginalColor;
        m_Button.colors = cb;
        isHighlighted = false;
    }
}
