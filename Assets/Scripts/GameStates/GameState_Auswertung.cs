using UnityEngine;

public class GameState_Auswertung : GameStateBase
{
    [SerializeField] private GameObject m_AuswertungPanel;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ 进入 Auswertung 状态");

        if (m_AuswertungPanel != null)
            m_AuswertungPanel.SetActive(true);
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);

        if (m_AuswertungPanel != null)
            m_AuswertungPanel.SetActive(false);
    }
}

