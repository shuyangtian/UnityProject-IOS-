using UnityEngine;

/// <summary>
/// 在 Unity Editor 或没有 Vuforia 跟踪时，自动把 BeakerAnchor 放到相机前方
/// </summary>
public class AutoAlignBeakerAnchor : MonoBehaviour
{
    [Header("距离摄像头的前向距离 (米)")]
    public float forwardDistance = 1.0f;

    [Header("离地高度 (米)")]
    public float height = 0.5f;

    [Header("是否仅在 Editor 模式下启用")]
    public bool onlyInEditor = true;

    private void LateUpdate()
    {
#if UNITY_EDITOR
        if (onlyInEditor)
        {
            AlignToCamera();
        }
#else
        if (!onlyInEditor)
        {
            AlignToCamera();
        }
#endif
    }

    private void AlignToCamera()
    {
        if (Camera.main == null) return;

        Transform cam = Camera.main.transform;

        // 相机前方位置
        Vector3 pos = cam.position + cam.forward * forwardDistance;

        // 设置高度
        pos.y = height;

        transform.position = pos;

        // 始终面向相机
        Vector3 flatForward = cam.forward;
        flatForward.y = 0;
        flatForward.Normalize();
        transform.rotation = Quaternion.LookRotation(flatForward);

        // Debug.Log("📌 BeakerAnchor 已对齐到相机前方");
    }
}
