using UnityEngine;
using Vuforia;

/// <summary>
/// FSM 状态：TRACKERSCAN ——
/// 扫描二维码后，将烧杯固定到相机前方，并禁用二维码的 ImageTarget。
/// 确认后，烧杯固定不再移动。
/// </summary>
public class GameState_Trackerscan : GameStateBase
{
    private bool m_HasTracked = false;

    [Header("扫描提示 UI")]
    [SerializeField] private UI_ScanPrompt m_UIScanPrompt;

    [Header("烧杯提示控制器（两个圆盘：冷水 + 热水）")]
    [SerializeField] private BeakerAnchorController m_BeakerAnchorController;

    [Header("用户确认烧杯位置的 UI")]
    [SerializeField] private UI_ConfirmBeakerPosition m_UIConfirmBeaker;

    [Header("烧杯距离相机的距离 (米)")]
    [SerializeField] private float beakerDistance = 1.2f;

    [Header("确认 UI 距离烧杯的距离 (米)")]
    [SerializeField] private float confirmUIOffset = 0.2f;

    [Header("确认后是否固定烧杯位置")]
    [SerializeField] private bool fixBeakerAfterConfirm = true;

    public override void onStateEnter(string lastState)
    {
        base.onStateEnter(lastState);
        Debug.Log("▶ [TRACKERSCAN] 状态进入，等待用户点击扫描按钮");

        m_HasTracked = false;

        if (m_UIScanPrompt != null)
        {
            m_UIScanPrompt.Show(() =>
            {
                Debug.Log("▶ 用户点击扫描按钮");

                m_UIScanPrompt.Hide();

                if (VuforiaBehaviour.Instance != null)
                {
                    VuforiaBehaviour.Instance.enabled = true;
                    Debug.Log("✅ 启用了 VuforiaBehaviour");
                }

                foreach (var target in FindObjectsOfType<ObserverBehaviour>())
                {
                    Debug.Log("📌 注册识别回调: " + target.TargetName);
                    target.OnTargetStatusChanged += OnTargetStatusChanged;
                }
            });
        }
        else
        {
            Debug.LogWarning("❌ m_UIScanPrompt 未绑定！");
        }
    }

    public override void onStateExit(string nextState)
    {
        base.onStateExit(nextState);
        Debug.Log("⏹ 离开 TRACKERSCAN 状态，清理 QR 回调");

        foreach (var target in FindObjectsOfType<ObserverBehaviour>())
        {
            target.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        Debug.Log($"📸 [识别状态变化] {behaviour.TargetName} → {status.Status}");

        if (!m_HasTracked && (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED))
        {
            m_HasTracked = true;
            Debug.Log($"✅ 成功识别图像目标：{behaviour.TargetName}");

            // 🚨 禁用 ImageTarget（不再显示/跟随二维码）
            behaviour.enabled = false;
            behaviour.gameObject.SetActive(false);
            Debug.Log("⏹ ImageTarget 已禁用，不再跟随二维码");

            showBeakerHintAndConfirmUI();
        }
    }

    /// <summary>
    /// 显示两个底座 + 一个确认按钮（并固定在相机前）
    /// </summary>
    private void showBeakerHintAndConfirmUI()
    {
        Debug.Log("🎯 显示两个底座 + 一个确认 UI");

        Camera cam = Camera.main;

        // ✅ 激活并固定烧杯到相机前方
        if (m_BeakerAnchorController != null && cam != null)
        {
            m_BeakerAnchorController.gameObject.SetActive(true);

            // 🚨 脱离 ImageTarget，不再受父物体影响
            m_BeakerAnchorController.transform.SetParent(null);

            // 确保有 FollowCamera 脚本
            if (m_BeakerAnchorController.GetComponent<FollowCamera>() == null)
            {
                FollowCamera follow = m_BeakerAnchorController.gameObject.AddComponent<FollowCamera>();
                follow.distance = beakerDistance;
            }

            m_BeakerAnchorController.ShowBothDisks();
            Debug.Log("✅ 烧杯已固定在相机前方并显示底座");
        }
        else
        {
            Debug.LogWarning("❌ m_BeakerAnchorController 未绑定！");
        }

        // ✅ 显示确认 UI（固定在烧杯前方）
        if (m_UIConfirmBeaker != null && m_BeakerAnchorController != null)
        {
            m_UIConfirmBeaker.init(OnBeakerPositionConfirmed);

            Transform beaker = m_BeakerAnchorController.transform;
            Vector3 pos = beaker.position + beaker.forward * confirmUIOffset;

            m_UIConfirmBeaker.transform.position = pos;
            m_UIConfirmBeaker.transform.rotation = Quaternion.LookRotation(cam.transform.forward, Vector3.up);

            // 绑定为烧杯的子物体，确保跟随
            m_UIConfirmBeaker.transform.SetParent(beaker);

            m_UIConfirmBeaker.gameObject.SetActive(true);

            Debug.Log("✅ UI_ConfirmBeakerPosition 显示在烧杯前方");
        }
        else
        {
            Debug.LogWarning("❌ m_UIConfirmBeaker 未绑定！");
        }
    }

    /// <summary>
    /// 用户确认两个底座后，隐藏 UI 并进入下一状态
    /// </summary>
    private void OnBeakerPositionConfirmed()
    {
        Debug.Log("🟢 用户已确认两个烧杯位置");

        m_UIConfirmBeaker?.Hide();
        m_BeakerAnchorController?.HideAll();

        if (fixBeakerAfterConfirm)
        {
            // 停止烧杯跟随相机
            var follow = m_BeakerAnchorController.GetComponent<FollowCamera>();
            if (follow != null)
            {
                Destroy(follow);
                Debug.Log("⏹ FollowCamera 已移除，烧杯固定不再移动");
            }
        }
        else
        {
            Debug.Log("🔄 保持 FollowCamera，烧杯继续跟随相机");
        }

        // UI 脱离父物体
        if (m_UIConfirmBeaker != null)
        {
            m_UIConfirmBeaker.transform.SetParent(null);
        }

        GameManager.OnGameStateTasksCompleted(GameStateNames.TRACKERSCAN);
    }
}
