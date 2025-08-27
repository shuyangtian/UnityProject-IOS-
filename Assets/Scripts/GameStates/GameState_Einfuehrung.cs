using UnityEngine;

/// <summary>
/// FSM 状态：EINFUEHRUNG —— 实验介绍阶段，展示信息面板内容
/// </summary>
public class GameState_Einfuehrung : GameStateBase
{
    [Header("介绍信息面板集合（自动控制显示顺序）")]
    [SerializeField] private UI_InfoPanelCollection m_InfoPanels;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ [EINFUEHRUNG] 状态进入");

        if (m_InfoPanels != null)
        {
            m_InfoPanels.show();
        }
        else
        {
            Debug.LogWarning("⚠️ [EINFUEHRUNG] m_InfoPanels 未设置！");
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);
        Debug.Log("❎ [EINFUEHRUNG] 状态退出");

        if (m_InfoPanels != null)
        {
            m_InfoPanels.hide();
        }
    }

    /// <summary>
    /// 当用户再次点击 EINFUEHRUNG 按钮时，重置面板内容
    /// </summary>
    public override void onReenter()
    {
        base.onReenter();
        Debug.Log("🔁 [EINFUEHRUNG] 用户再次点击介绍按钮");

        if (m_InfoPanels != null)
        {
            m_InfoPanels.resetAndShow(); // 🔁 重新显示并重置内容（例如跳到第一页）
        }
    }
}
