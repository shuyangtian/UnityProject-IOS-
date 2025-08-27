using UnityEngine;
using UnityEngine.UI;

public class GameState_Home : GameStateBase
{
    [Header("主界面（仅指向 Home）")]
    [SerializeField] private GameObject m_HomePanel;

    [Header("导航面板")]
    [SerializeField] private GameObject m_NavigationPanel;

    [Header("可关闭的提示面板（如 Introduction Text）")]
    [SerializeField] private GameObject m_OverlayPanelToHide;

    [Header("结束按钮（可选）")]
    [SerializeField] private Button m_EndeButton;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ [HOME] Entered HOME state");

        Transform cam = Camera.main.transform;

        // ✅ 共用参数
        float forwardDistance = 1.4f;
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        Vector3 up = cam.up;

        // ✅ 平面朝向（忽略上下）
        Vector3 flatForward = forward;
        flatForward.y = 0;
        flatForward.Normalize();
        Quaternion faceCameraRotation = Quaternion.LookRotation(flatForward);

        // ✅ 设置 m_HomePanel：屏幕正中央
        if (m_HomePanel != null)
        {
            Vector3 homePos = cam.position + forward * forwardDistance;
            m_HomePanel.SetActive(true);
            m_HomePanel.transform.position = homePos;
            m_HomePanel.transform.rotation = faceCameraRotation;

            Debug.Log("✅ 显示并定位 HomePanel 成功");
        }

        // ✅ 设置 m_NavigationPanel：屏幕左侧
        if (m_NavigationPanel != null)
        {
            Vector3 navPos = cam.position + forward * forwardDistance + right * -0.5f + up * -0.05f;
            m_NavigationPanel.SetActive(true);
            m_NavigationPanel.transform.position = navPos;
            m_NavigationPanel.transform.rotation = faceCameraRotation;

            Debug.Log("✅ 显示并定位 NavigationPanel 成功");
        }

        // ✅ 设置 Ende 按钮行为
        if (m_EndeButton != null)
        {
            m_EndeButton.onClick.RemoveAllListeners();
            m_EndeButton.onClick.AddListener(OnEndeClicked);
        }
    }







    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);

        if (m_HomePanel != null)
            m_HomePanel.SetActive(false);

        if (m_EndeButton != null)
            m_EndeButton.onClick.RemoveAllListeners();
    }

    private void OnEndeClicked()
    {
        Debug.Log("▶ Ende clicked → 隐藏提示 Panel");

        if (m_OverlayPanelToHide != null)
        {
            m_OverlayPanelToHide.SetActive(false);
        }
    }
}

