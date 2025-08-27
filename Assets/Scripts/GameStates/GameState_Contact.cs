using UnityEngine;

public class GameState_Contact : GameStateBase
{
    [SerializeField] private GameObject m_ContactPanel;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);

        // 激活并定位面板
        if (m_ContactPanel != null)
        {
            m_ContactPanel.SetActive(true);

            Transform cam = Camera.main.transform;
            float distance = 1.4f;
            Vector3 forward = cam.forward;
            Vector3 targetPos = cam.position + forward * distance;
            m_ContactPanel.transform.position = targetPos;

            Vector3 flatForward = forward;
            flatForward.y = 0;
            flatForward.Normalize();
            m_ContactPanel.transform.rotation = Quaternion.LookRotation(flatForward);
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);

        if (m_ContactPanel != null)
        {
            m_ContactPanel.SetActive(false);
        }
    }
}

