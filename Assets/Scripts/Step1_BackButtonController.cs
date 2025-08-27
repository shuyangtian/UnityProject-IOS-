using UnityEngine;
using UnityEngine.UI;

public class Step1_BackButtonController : MonoBehaviour
{
    [Header("要恢复显示的文本 Panel（Panel3）")]
    [SerializeField] private GameObject m_TextPanel;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(onBackClicked);  // ✅ 在Awake中绑定点击事件
    }

    private void onBackClicked()
    {
        if (m_TextPanel != null)
        {
            m_TextPanel.SetActive(true);
            Debug.Log("🔁 Back：Panel3 已重新显示");
        }

        // 自己隐藏
        gameObject.SetActive(false);
    }
}

