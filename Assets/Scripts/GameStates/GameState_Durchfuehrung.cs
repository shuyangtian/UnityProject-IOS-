using UnityEngine;
using UnityEngine.UI;

public class GameState_Durchfuehrung : GameStateBase
{
    [Header("导航与 UI")]
    [SerializeField] private NavigationController m_Navigation;
    [SerializeField] private GameObject m_DurchfuehrungPanel;
    [SerializeField] private GameObject m_Step1Panel;
    [SerializeField] private GameObject m_Step2Panel;

    [Header("Step1 控制")]
    [SerializeField] private Button m_ARStep1Button;

    [Header("确认位置（BeakerAnchor）")]
    [SerializeField] private GameObject m_BeakerAnchor;

    [Header("粒子控制器")]
    [SerializeField] private ParticleManager m_HotParticleManager;
    [SerializeField] private ParticleManager m_ColdParticleManager;

    [Header("Durchführung 完成按钮")]
    [SerializeField] private Button m_EndeButton;

    // ✅ 是否已启动粒子（防止重复）
    private bool m_bStep1ParticlesStarted = false;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("\u25b6 [DURCHFUEHRUNG] 进入 Durchführung 状态");

        if (m_DurchfuehrungPanel != null)
            m_DurchfuehrungPanel.SetActive(true);
        if (m_Step1Panel != null)
            m_Step1Panel.SetActive(false);
        if (m_Step2Panel != null)
            m_Step2Panel.SetActive(false);

        if (m_ARStep1Button != null)
        {
            m_ARStep1Button.onClick.RemoveAllListeners();
            m_ARStep1Button.onClick.AddListener(onStep1ARPressed);
        }

        if (m_EndeButton != null)
        {
            m_EndeButton.onClick.RemoveAllListeners();
            m_EndeButton.onClick.AddListener(() =>
            {
                Debug.Log("✅ Durchführung 已完成，允许进入 Step1 和 Step2");
                GameManager.Instance.IsDurchfuehrungCompleted = true;

                if (m_DurchfuehrungPanel != null)
                    m_DurchfuehrungPanel.SetActive(false);
            });
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);

        if (m_DurchfuehrungPanel != null)
            m_DurchfuehrungPanel.SetActive(false);
    }

    public void onStep1Start()
    {
        if (m_Step1Panel != null)
        {
            m_Step1Panel.SetActive(true);
            Debug.Log("\u25b6 Step1 激活");
        }
    }

    public void onStep2Start()
    {
        if (m_Step2Panel != null)
        {
            m_Step2Panel.SetActive(true);
            Debug.Log("\u25b6 Step2 激活");
        }
    }

    /// <summary> Step1 的 AR 按钮：仅负责启动水粒子 </summary>
    public void onStep1ARPressed()
    {
        if (m_bStep1ParticlesStarted)
            return;

        Debug.Log("\u25b6 [Step1] AR 按钮：启动水粒子");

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

        m_bStep1ParticlesStarted = true;
    }
}



