using UnityEngine;
using UnityEngine.UI;

public class Step2_ARWithBackAndTeaParticle : MonoBehaviour
{
    [Header("要隐藏的文本内容（如 Panel4）")]
    [SerializeField] private GameObject m_TextPanel;

    [Header("Back 按钮")]
    [SerializeField] private GameObject m_BackButton;

    [Header("茶粒子控制器")]
    [SerializeField] private ParticleManager m_HotParticleManager;
    [SerializeField] private ParticleManager m_ColdParticleManager;

    [Header("两个茶包模型（热水 / 冷水）")]
    [SerializeField] private GameObject m_TeaBagModel_Hot;
    [SerializeField] private GameObject m_TeaBagModel_Cold;

    private bool m_HasStartedTeaParticle = false;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(onARClicked);
    }

    private void onARClicked()
    {
        Debug.Log("▶ Step2 AR 按钮点击：隐藏文本，显示 Back，启动茶粒子与茶包");

        // 隐藏面板
        if (m_TextPanel != null)
            m_TextPanel.SetActive(false);

        // 显示 Back 按钮
        if (m_BackButton != null)
            m_BackButton.SetActive(true);

        // 显示茶包
        if (m_TeaBagModel_Hot != null)
            m_TeaBagModel_Hot.SetActive(true);
        if (m_TeaBagModel_Cold != null)
            m_TeaBagModel_Cold.SetActive(true);

        if (!m_HasStartedTeaParticle)
        {
            if (m_HotParticleManager != null)
            {
                m_HotParticleManager.init();
                m_HotParticleManager.beginTeaParticleMovement();
            }

            if (m_ColdParticleManager != null)
            {
                m_ColdParticleManager.init();
                m_ColdParticleManager.beginTeaParticleMovement();
            }

            m_HasStartedTeaParticle = true;
        }
    }
}
