using UnityEngine;
using UnityEngine.UI;

public class Step1_ARWithBackAndParticle : MonoBehaviour
{
    [Header("要隐藏的文本内容（Panel3）")]
    [SerializeField] private GameObject m_TextPanel;

    [Header("Back 按钮")]
    [SerializeField] private GameObject m_BackButton;

    [Header("粒子控制器")]
    [SerializeField] private ParticleManager m_HotParticleManager;
    [SerializeField] private ParticleManager m_ColdParticleManager;

    [Header("烧杯 Anchor（确认位置）")]
    [SerializeField] private GameObject m_BeakerAnchor;

    private bool m_HasStartedParticle = false;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(onARClicked);
    }

    private void onARClicked()
    {
        Debug.Log("▶ AR 按钮点击：隐藏文本，显示 Back，启动粒子");

        // 1. 隐藏 Panel3
        if (m_TextPanel != null)
            m_TextPanel.SetActive(false);

        // 2. 显示 Back 按钮
        if (m_BackButton != null)
            m_BackButton.SetActive(true);

        // 3. 只启动一次粒子
        if (!m_HasStartedParticle)
        {
            // 激活烧杯 Anchor
            if (m_BeakerAnchor != null)
                m_BeakerAnchor.SetActive(true);

            Transform hotModel = m_BeakerAnchor.transform.Find("BeakerHotModel");
            Transform coldModel = m_BeakerAnchor.transform.Find("BeakerColdModel");

            if (hotModel != null) hotModel.gameObject.SetActive(true);
            if (coldModel != null) coldModel.gameObject.SetActive(true);

            if (m_HotParticleManager != null)
            {
                m_HotParticleManager.init();
                m_HotParticleManager.beginWaterMoleculeMovement();
            }

            if (m_ColdParticleManager != null)
            {
                m_ColdParticleManager.init();
                m_ColdParticleManager.beginWaterMoleculeMovement();
            }

            m_HasStartedParticle = true;
        }
    }
}


