using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 适用于 Step1/Step2 中的 AR 按钮，点击后隐藏文本面板并显示“Text anzeigen”按钮
/// </summary>
public class ARButton_StepX_Controller : MonoBehaviour
{
    [Header("要隐藏的文本面板（如 Panel4、Panel5）")]
    [SerializeField] private GameObject m_PanelToHide;

    [Header("“Text anzeigen”按钮对象")]
    [SerializeField] private GameObject m_TextAnzeigenButton;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(onARClicked);
    }

    private void onARClicked()
    {
        if (m_PanelToHide != null)
        {
            m_PanelToHide.SetActive(false);
            Debug.Log("🟦 当前文本面板已隐藏");
        }

        if (m_TextAnzeigenButton != null)
        {
            m_TextAnzeigenButton.SetActive(true);
            Debug.Log("🔘 “Text anzeigen” 按钮已激活");
        }
    }
}

