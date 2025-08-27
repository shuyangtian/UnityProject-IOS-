using UnityEngine;

/// <summary>
/// 自动将 BeakerAnchor 移动到摄像头前方，并设置统一缩放（用于 AR 显示）
/// </summary>
public class BeakerAnchorAutoAligner : MonoBehaviour
{
    [Header("对齐距离（单位：米）")]
    public float forwardDistance = 1.5f;

    [Header("垂直偏移（单位：米）")]
    public float verticalOffset = 0.05f;

    [Header("缩放系数（建议 0.0005）")]
    public float uniformScale = 0.0005f;

    [Header("是否在启动时对齐")]
    public bool alignOnStart = true;

    void Start()
    {
        if (alignOnStart)
        {
            alignToCamera();
        }
    }

    /// <summary>
    /// 对齐到当前主摄像头前方
    /// </summary>
    public void alignToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("⚠️ 主摄像头未找到，无法对齐 BeakerAnchor");
            return;
        }

        Transform camTrans = cam.transform;

        transform.SetParent(null);  // ⚠️ 脱离 UI 等缩放影响

        // 设置位置
        Vector3 targetPos = camTrans.position + camTrans.forward * forwardDistance + camTrans.up * verticalOffset;
        transform.position = targetPos;

        // 设置朝向（看向摄像头正前方）
        Vector3 flatForward = camTrans.forward;
        flatForward.y = 0;
        flatForward.Normalize();
        transform.rotation = Quaternion.LookRotation(flatForward);

        // 设置统一缩放
        transform.localScale = Vector3.one * uniformScale;

        Debug.Log("✅ BeakerAnchor 已自动对齐并缩放");
    }
}
