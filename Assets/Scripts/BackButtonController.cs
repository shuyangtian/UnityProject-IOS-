using UnityEngine;
using UnityEngine.UI;

public class Step2NextController : MonoBehaviour
{
    [Header("AR 按钮")]
    [SerializeField] private GameObject m_ARButton1;   // Step1 的 AR 按钮
    [SerializeField] private GameObject m_ARButton2;   // Step2 的 AR 按钮

    [Header("可选：Back 按钮")]
    [SerializeField] private GameObject m_BackButton;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(OnNextClicked);
    }

    private void OnNextClicked()
    {
        // 激活 AR1，隐藏 AR2
        if (m_ARButton1) m_ARButton1.SetActive(true);
        if (m_ARButton2) m_ARButton2.SetActive(false);

        // 可选：隐藏 Back
        if (m_BackButton) m_BackButton.SetActive(false);

        Debug.Log("✅ 从 Step2 返回 Step1：AR1 显示，AR2 隐藏，Back 隐藏");
    }
}
