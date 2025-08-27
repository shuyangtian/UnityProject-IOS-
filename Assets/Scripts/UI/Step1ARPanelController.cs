using UnityEngine;
using UnityEngine.UI;

public class Step1ARPanelController : MonoBehaviour
{
    [Header("当前显示的 Step1 子 Panel")]
    [SerializeField] private GameObject m_CurrentSubPanel;

    [Header("Back 按钮（全局唯一）")]
    [SerializeField] private GameObject m_BackButton;

    private Button m_Button;

    private void Awake()
    {
        m_Button = GetComponent<Button>();
        if (m_Button != null)
            m_Button.onClick.AddListener(onARButtonClicked);
    }

    private void onARButtonClicked()
    {
        Debug.Log("▶ Step1 AR 按钮被点击");

        // 隐藏当前 panel
        if (m_CurrentSubPanel != null)
        {
            m_CurrentSubPanel.SetActive(false);
            Debug.Log("✅ 当前 panel 已隐藏: " + m_CurrentSubPanel.name);
        }
        else
        {
            Debug.LogWarning("⚠️ 未指定当前 panel");
        }

        // 激活 Back 按钮
        if (m_BackButton != null)
        {
            m_BackButton.SetActive(true);
            Debug.Log("✅ Back 按钮已显示");
        }
        else
        {
            Debug.LogWarning("⚠️ 未指定 Back 按钮");
        }
    }
}
