using UnityEngine;
using UnityEngine.UI;

public class UI_ActivateBackButton : MonoBehaviour
{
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
        if (m_BackButton != null)
        {
            m_BackButton.SetActive(true);
            Debug.Log("✅ Back 按钮已由 UI_ActivateBackButton 激活");
        }
    }
}
