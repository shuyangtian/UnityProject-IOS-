using UnityEngine;
using UnityEngine.UI;

public class UI_ConfirmBeakerPosition : MonoBehaviour
{
    [Header("确认按钮")]
    [SerializeField] private Button m_BtnConfirm;

    [Header("烧杯锚点")]
    [SerializeField] private Transform m_BeakerAnchor;

    private System.Action m_CallbackOnConfirmed;

    public void init(System.Action callbackOnConfirmed)
    {
        m_CallbackOnConfirmed = callbackOnConfirmed;

        if (m_BtnConfirm != null)
        {
            m_BtnConfirm.onClick.RemoveAllListeners();
            m_BtnConfirm.onClick.AddListener(onConfirmClicked);
        }
    }

    public void ShowInFrontOfCamera(Transform cam, float distance = 1.5f)
    {
        // 计算摄像头正前方位置
        Vector3 basePos = cam.position + cam.forward * distance;

        // 保证面板朝向用户（忽略上下抖动）
        Vector3 flatForward = cam.forward;
        flatForward.y = 0;
        flatForward.Normalize();

        // 设置 UI 面板位置
        transform.position = basePos;
        transform.rotation = Quaternion.LookRotation(flatForward);

        // 设置底座 Anchor 在 UI 下方（往下偏移）
        if (m_BeakerAnchor != null)
        {
            float verticalOffset = 0.1f; // 向下偏移 10 厘米
            Vector3 anchorPos = basePos - cam.up * verticalOffset;

            m_BeakerAnchor.position = anchorPos;
            m_BeakerAnchor.rotation = Quaternion.LookRotation(flatForward);
            m_BeakerAnchor.localScale = Vector3.one;
            m_BeakerAnchor.gameObject.SetActive(true);

            Debug.Log($"📍 BeakerAnchor 设置为摄像头前下方位置：{anchorPos}");
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void onConfirmClicked()
    {
        Hide();
        m_CallbackOnConfirmed?.Invoke();
    }
}






