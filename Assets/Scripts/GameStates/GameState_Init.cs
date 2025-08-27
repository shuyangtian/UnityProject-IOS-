using UnityEngine;

/// <summary>
/// FSM 状态：INIT —— 显示语言选择界面，等待用户确认语言
/// </summary>
public class GameState_Init : GameStateBase
{
    [SerializeField]
    private UI_ChooseLanguage m_UIChooseLanguage;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ [INIT] Entered INIT state. Showing language selection UI.");

        if (m_UIChooseLanguage != null)
        {
            m_UIChooseLanguage.Show(onLanguageConfirmed);
        }
        else
        {
            Debug.LogError("❌ UI_ChooseLanguage 未绑定！");
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);
        Debug.Log("⏹ [INIT] Exiting INIT state.");
        // UI 隐藏可在此处再次调用，但目前由 UI 控制器内部完成
    }

    /// <summary>
    /// 当用户确认语言后触发的回调，切换到 TRACKERSCAN 状态
    /// </summary>
    private void onLanguageConfirmed()
    {
        Debug.Log("✅ Language confirmed. Transitioning to TRACKERSCAN state.");

        // 切换状态
        Debug.Log("✅ Language confirmed. Requesting FSM transition via GameManager.");
        GameManager.OnGameStateTasksCompleted(GameStateNames.INIT);

        // 可选：调试确认是否加载到了 GameState_Trackerscan
        var trackerScan = FindObjectOfType<GameState_Trackerscan>();
        if (trackerScan == null)
        {
            Debug.LogWarning("⚠️ 未找到 GameState_Trackerscan 脚本，请确保该状态已添加到场景中！");
        }
    }
}

