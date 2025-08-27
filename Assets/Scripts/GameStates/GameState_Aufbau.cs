using UnityEngine;

public class GameState_Aufbau : GameStateBase
{
    [SerializeField] private GameObject m_AufbauPanel;
    [SerializeField] private UI_InfoPanelCollection m_InfoPanels;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ [AUFBAU] Entered AUFBAU state");

        if (m_AufbauPanel != null)
        {
            m_AufbauPanel.SetActive(true);

            Transform cam = Camera.main.transform;
            Vector3 forward = cam.forward;
            Vector3 flatForward = new Vector3(forward.x, 0, forward.z).normalized;
            m_AufbauPanel.transform.position = cam.position + flatForward * 1.5f;
            m_AufbauPanel.transform.rotation = Quaternion.LookRotation(flatForward);
        }

        // 可选：第一次进入时也重置
        if (m_InfoPanels != null)
        {
            m_InfoPanels.resetAndShow();
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);
        if (m_AufbauPanel != null)
            m_AufbauPanel.SetActive(false);
    }

    public override void onReenter()
    {
        base.onReenter();
        Debug.Log("🔁 [AUFBAU] 用户再次点击 Aufbau 按钮");

        if (m_AufbauPanel != null)
        {
            m_AufbauPanel.SetActive(false);
            m_AufbauPanel.SetActive(true);

            Transform cam = Camera.main.transform;
            Vector3 forward = cam.forward;
            Vector3 flatForward = new Vector3(forward.x, 0, forward.z).normalized;
            m_AufbauPanel.transform.position = cam.position + flatForward * 1.5f;
            m_AufbauPanel.transform.rotation = Quaternion.LookRotation(flatForward);
        }

        if (m_InfoPanels != null)
        {
            m_InfoPanels.resetAndShow();  // ✅ 从第一页开始
        }
    }
}
