using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    private static GameManager s_Instance;
    public static GameManager Instance => s_Instance;

    [Header("FSM 状态机")]
    [SerializeField] private FiniteStateMachine<GameStateBase> m_GameStateBaseFSM;

    // ✅ 标记是否已完成 Durchführung（用于导航限制 Step1 / Step2）
    public bool IsDurchfuehrungCompleted = false;

    // ✅ 多语言设置
    private bool m_IsLanguageEnglish = true;
    public static event Action OnLanguageChanged;

    /// <summary> 当前 FSM 状态名（供导航栏使用） </summary>
    public string CurrentStateName => m_GameStateBaseFSM?.CurrentStateKey;

    /// <summary> FSM 状态机访问器（供外部注册事件） </summary>
    public FiniteStateMachine<GameStateBase> FSM => m_GameStateBaseFSM;

    private void Awake()
    {
        if (s_Instance == null)
        {
            s_Instance = this;
            DontDestroyOnLoad(gameObject);

            if (m_GameStateBaseFSM == null)
            {
                m_GameStateBaseFSM = GetComponent<FiniteStateMachine<GameStateBase>>();
                if (m_GameStateBaseFSM == null)
                {
                    Debug.LogError("❌ FSM 组件未挂载！");
                    return;
                }
            }

            init();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void init()
    {
        // 初始化状态机（初始状态为 INIT）
        m_GameStateBaseFSM.initialize(GameStateNames.INIT);
    }

    public static bool IsLanguageEnglish
    {
        get => s_Instance?.m_IsLanguageEnglish ?? true;
        set
        {
            if (s_Instance == null) return;

            if (s_Instance.m_IsLanguageEnglish != value)
            {
                s_Instance.m_IsLanguageEnglish = value;
                Debug.Log("🌐 Language switched to: " + (value ? "English" : "Deutsch"));
                OnLanguageChanged?.Invoke();
            }
        }
    }

    /// <summary>
    /// 导航栏或 UI 主动调用状态切换
    /// </summary>
    public void changeGameState(string newState)
    {
        if (m_GameStateBaseFSM == null || string.IsNullOrEmpty(newState))
        {
            Debug.LogWarning("⚠️ 无法切换状态：" + newState);
            return;
        }

        if (m_GameStateBaseFSM.CurrentStateKey == newState)
        {
            Debug.Log("🔁 再次点击当前状态：" + newState);
            m_GameStateBaseFSM.CurrentState?.onReenter();
            return;
        }

        Debug.Log("🔀 切换状态 → " + newState);
        m_GameStateBaseFSM.transition(newState);
    }

    /// <summary>
    /// 当前状态完成后，自动跳转到下一个状态
    /// </summary>
    public static void OnGameStateTasksCompleted(string currentState)
    {
        if (s_Instance == null || s_Instance.m_GameStateBaseFSM == null)
        {
            Debug.LogError("⚠️ GameManager 或 FSM 尚未初始化！");
            return;
        }

        Debug.Log($"🔁 状态完成：{currentState}");

        if (currentState == GameStateNames.INIT)
        {
            Debug.Log("➡️ INIT → TRACKERSCAN");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.TRACKERSCAN);
        }
        else if (currentState == GameStateNames.TRACKERSCAN)
        {
            Debug.Log("➡️ TRACKERSCAN → HOME");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.HOME);
        }
        else if (currentState == GameStateNames.HOME)
        {
            Debug.Log("➡️ HOME → EINFUEHRUNG");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.EINFUEHRUNG);
        }
        else if (currentState == GameStateNames.EINFUEHRUNG)
        {
            Debug.Log("➡️ EINFUEHRUNG → AUFBAU");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.AUFBAU);
        }
        else if (currentState == GameStateNames.AUFBAU)
        {
            Debug.Log("➡️ AUFBAU → DURCHFUEHRUNG");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.DURCHFUEHRUNG);
        }
        else if (currentState == GameStateNames.DURCHFUEHRUNG)
        {
            Debug.Log("➡️ DURCHFUEHRUNG → AUSWERTUNG");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.AUSWERTUNG);
        }
        else if (currentState == GameStateNames.AUSWERTUNG)
        {
            Debug.Log("➡️ AUSWERTUNG → CONTACT");
            s_Instance.m_GameStateBaseFSM.transition(GameStateNames.CONTACT);
        }
        else
        {
            Debug.LogWarning("⚠️ 未定义的状态跳转：" + currentState);
        }
    }


}





