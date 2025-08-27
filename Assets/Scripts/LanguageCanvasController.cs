using UnityEngine;

public class LanguageCanvasController : MonoBehaviour
{
    [Header("与摄像头的距离")]
    [SerializeField] private float distanceFromCamera = 1.5f;

    [Header("是否在 Start() 时自动定位")]
    [SerializeField] private bool autoPlaceAtStart = true;

    void Start()
    {
        if (autoPlaceAtStart)
        {
            MoveToCameraFront();
        }
    }

    /// <summary>
    /// 将 Canvas 移动到摄像头正前方，并朝向摄像头
    /// </summary>
    public void MoveToCameraFront()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("⚠️ Main Camera 未找到，无法定位 UI。请确保 ARCamera 已设置 Tag 为 'MainCamera'。");
            return;
        }

        // 设置位置
        Vector3 frontPosition = cam.transform.position + cam.transform.forward * distanceFromCamera;
        transform.position = frontPosition;

        // 设置旋转（使其面朝摄像头）
        Vector3 lookDirection = transform.position - cam.transform.position;
        transform.rotation = Quaternion.LookRotation(lookDirection);

        // 激活对象（确保可见）
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 可用于从外部手动触发
    /// </summary>
    public void ShowCanvas()
    {
        MoveToCameraFront();
    }
}
