using UnityEngine;
using UnityEngine.UI;

public class WeiterButtonController : MonoBehaviour
{
    [Header("要隐藏的按钮（当前这一步的）")]
    [SerializeField] private GameObject m_ARButton;     // 当前步的 AR（例如 AR1）
    [SerializeField] private GameObject m_BackButton;   // 当前步的 Back

    [Header("要显示的按钮（下一步的）")]
    [SerializeField] private GameObject m_NextARButton; // 下一步的 AR（例如 AR2）

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(OnWeiterClicked);
    }

    private void OnWeiterClicked()
    {
        // 隐藏当前步按钮
        if (m_ARButton) m_ARButton.SetActive(false);
        if (m_BackButton) m_BackButton.SetActive(false);

        // 显示下一步需要的 AR 按钮（例如 AR2）
        if (m_NextARButton) m_NextARButton.SetActive(true);

        Debug.Log("✅ Weiter：隐藏当前 AR/Back，并显示下一步 AR");
    }
}
