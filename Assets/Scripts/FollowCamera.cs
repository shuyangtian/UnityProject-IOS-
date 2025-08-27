using UnityEngine;

/// <summary>
/// 让物体始终固定在相机前方一定距离，可以加垂直偏移
/// </summary>
public class FollowCamera : MonoBehaviour
{
    public float distance = 2.0f;   // 前方距离
    public float verticalOffset = 0.5f; // 垂直偏移（负数 = 更低）

    private Camera arCam;

    void Start()
    {
        arCam = Camera.main;
    }

    void LateUpdate()
    {
        if (arCam == null) return;

        // 相机前方位置
        Vector3 targetPos = arCam.transform.position + arCam.transform.forward * distance;

        // 加上相机自身“上方向”的偏移
        targetPos += arCam.transform.up * verticalOffset;

        transform.position = targetPos;

        // 保持朝向相机
        transform.rotation = Quaternion.LookRotation(arCam.transform.forward, Vector3.up);
    }
}
