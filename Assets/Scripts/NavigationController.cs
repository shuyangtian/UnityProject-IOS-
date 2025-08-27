using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class NavigationController : MonoBehaviour
{
    [System.Serializable]
    public class NavButtonConfig
    {
        public string stateName;
        public Button button;

        [HideInInspector]
        public Color originalNormalColor; // 原始颜色（用于恢复）
    }

    [Header("导航按钮配置")]
    [SerializeField]
    private List<NavButtonConfig> m_NavButtons = new List<NavButtonConfig>();

    private void Start()
    {
        foreach (var config in m_NavButtons)
        {
            if (config.button == null) continue;

            // 记录原始 normalColor
            config.originalNormalColor = config.button.colors.normalColor;

            string targetState = config.stateName;
            config.button.onClick.AddListener(() =>
            {
                // 🚫 禁止在未完成 Durchführung 时点击 Step1 / Step2
                if ((targetState == "Step1" || targetState == "Step2") && !GameManager.Instance.IsDurchfuehrungCompleted)
                {
                    Debug.Log("⛔ 请先完成 Durchführung 才能进入 Step1 或 Step2");
                    return;
                }

                // ✅ 切换状态
                GameManager.Instance.changeGameState(targetState);
            });
        }

        // 监听 FSM 状态变化事件
        if (GameManager.Instance != null &&
            GameManager.Instance.FSM != null)
        {
            GameManager.Instance.FSM.OnStateChanged += OnFSMStateChanged;
        }

        // 初始刷新
        updateNavigationUI(GameManager.Instance?.CurrentStateName);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.FSM != null)
        {
            GameManager.Instance.FSM.OnStateChanged -= OnFSMStateChanged;
        }
    }

    private void OnFSMStateChanged(string fromState, string toState)
    {
        updateNavigationUI(toState);
    }

    private void updateNavigationUI(string currentState)
    {
        foreach (var config in m_NavButtons)
        {
            if (config.button == null) continue;

            var colors = config.button.colors;

            if (config.stateName.Equals(currentState, System.StringComparison.OrdinalIgnoreCase))
            {
                // ✅ 当前状态按钮设置高亮色（淡蓝色）
                colors.normalColor = new Color(0.2f, 0.5f, 1f);
            }
            else
            {
                // ✅ 恢复默认颜色
                colors.normalColor = config.originalNormalColor;
            }

            config.button.colors = colors;

            // ❌ 不在这里强制设置 interactable，交由外部控制
            // config.button.interactable = true;
        }
    }

    /// <summary>
    /// ✅ 控制指定按钮是否可点击（从 GameState 调用）
    /// </summary>
    public void setButtonInteractable(string stateName, bool interactable)
    {
        foreach (var config in m_NavButtons)
        {
            if (config.stateName.Equals(stateName, System.StringComparison.OrdinalIgnoreCase))
            {
                config.button.interactable = interactable;
                return;
            }
        }

        Debug.LogWarning($"NavigationController: 未找到名为 {stateName} 的按钮");
    }
}
