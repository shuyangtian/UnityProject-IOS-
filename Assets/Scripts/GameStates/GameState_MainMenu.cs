using UnityEngine;

public class GameState_MainMenu : GameStateBase
{
    [SerializeField] private GameObject m_MainPanel;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("🎬 [MAINMENU] Entered main experiment UI.");

        if (m_MainPanel != null)
            m_MainPanel.SetActive(true);
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);

        if (m_MainPanel != null)
            m_MainPanel.SetActive(false);
    }
}
