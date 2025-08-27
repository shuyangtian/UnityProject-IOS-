using UnityEngine;

/// <summary>
/// 控制烧杯前方的 UI 显示：
/// 1. 保持在烧杯前方一定距离
/// 2. 始终面向 ARCamera
/// </summary>
public class BeakerUIController : MonoBehaviour
{
    [Header("参考烧杯（父物体 BeakerAnchor）")]
    [SerializeField] private Transform beakerAnchor;

    [Header("UI 离烧杯的距离 (米)")]
    [SerializeField] private float distanceInFront = 0.2f;

    [Header("UI 的额外偏移 (本地坐标)")]
    [SerializeField] private Vector3 localOffset = Vector3.zero;

    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
        if (beakerAnchor == null)
        {
            Debug.LogWarning("⚠️ BeakerUIController 未绑定 beakerAnchor，请在 Inspector 拖拽烧杯根节点！");
        }
    }

    void LateUpdate()
    {
        if (beakerAnchor == null || arCamera == null) return;

        // 1. 计算 UI 在烧杯前方的位置
        Vector3 forwardPos = beakerAnchor.position + beakerAnchor.forward * distanceInFront;
        transform.position = forwardPos + beakerAnchor.TransformVector(localOffset);

        // 2. 让 UI 始终面向相机
        Vector3 lookDirection = transform.position - arCamera.transform.position;
        transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
    }
}
