using UnityEngine;
using UnityEngine.UI;

public class Step2_BackButtonController : MonoBehaviour
{
    [Header("要恢复显示的文本 Panel（如 Panel4）")]
    [SerializeField] private GameObject m_TextPanel;

    [Header("两个茶包模型（热水 / 冷水）")]
    [SerializeField] private GameObject m_TeaBagModel_Hot;
    [SerializeField] private GameObject m_TeaBagModel_Cold;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(onBackClicked);
    }

    private void onBackClicked()
    {
        if (m_TextPanel != null)
        {
            m_TextPanel.SetActive(true);
            Debug.Log("🔁 Back：Step2 面板重新显示");
        }

        // ✅ 隐藏茶包
        if (m_TeaBagModel_Hot != null)
            m_TeaBagModel_Hot.SetActive(false);
        if (m_TeaBagModel_Cold != null)
            m_TeaBagModel_Cold.SetActive(false);

        // ✅ 隐藏 Back 按钮自身
        gameObject.SetActive(false);
    }
}

