using UnityEngine;
using UnityEngine.UI;

public class UI_BackToggler : MonoBehaviour
{
    [Header("需要重新显示的 UI 面板（如 Step1Panel）")]
    [SerializeField] private GameObject m_TargetPanel;

    private Button m_Button;

    private void Awake()
    {
        m_Button = GetComponent<Button>();

        if (m_Button != null)
        {
            m_Button.onClick.AddListener(OnBackClicked);
        }

        // 初始隐藏 Back 按钮
        gameObject.SetActive(false);
    }

    private void OnBackClicked()
    {
        if (m_TargetPanel != null)
            m_TargetPanel.SetActive(true);

        gameObject.SetActive(false); // 自己隐藏
    }

    /// <summary>
    /// 外部调用：显示 Back 按钮
    /// </summary>
    public void Show()
    {
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 外部调用：隐藏 Back 按钮（可选用）
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}

