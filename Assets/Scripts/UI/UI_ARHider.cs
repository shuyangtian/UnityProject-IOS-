using UnityEngine;
using UnityEngine.UI;

public class UI_ARHider : MonoBehaviour
{
    [Header("要隐藏的面板（如 Step1Panel）")]
    [SerializeField] private GameObject m_TargetPanel;

    [Header("要激活的 Back 按钮")]
    [SerializeField] private GameObject m_BackButton;

    private Button m_Button;

    private void Awake()
    {
        m_Button = GetComponent<Button>();

        if (m_Button != null)
        {
            m_Button.onClick.AddListener(OnARClicked);
        }
    }

    private void OnARClicked()
    {
        if (m_TargetPanel != null)
            m_TargetPanel.SetActive(false);

        if (m_BackButton != null)
            m_BackButton.SetActive(true);
    }
}

