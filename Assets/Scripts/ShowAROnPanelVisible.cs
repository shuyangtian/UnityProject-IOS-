using UnityEngine;

public class ShowAROnPanelVisible : MonoBehaviour
{
    [SerializeField] private GameObject m_ARButton;
    private bool m_HasShown = false;

    void Update()
    {
        if (!m_HasShown && gameObject.activeInHierarchy)
        {
            if (m_ARButton != null)
            {
                m_ARButton.SetActive(true);
                Debug.Log("✅ Panel_3 激活，AR按钮已显示");
            }
            m_HasShown = true;
        }
    }
}
