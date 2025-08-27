using UnityEngine;

/// <summary>
/// 自动将 BeakerAnchor 对齐到 UI_ConfirmBeakerPosition 面板下方，继承缩放
/// </summary>
public class BeakerAnchorAligner : MonoBehaviour
{
    [Header("对齐目标（例如 UI_ConfirmBeakerPosition）")]
    [SerializeField] private Transform m_AlignTarget;

    [Header("相对偏移（单位：米）")]
    [SerializeField] private Vector3 m_LocalOffset = new Vector3(0, 0.15f, 0);

    [Header("是否自动执行")]
    [SerializeField] private bool m_AlignOnStart = true;

    private void Start()
    {
        if (m_AlignOnStart)
        {
            AlignNow();
        }
    }

    /// <summary>
    /// 立即对齐到 UI 面板位置
    /// </summary>
    public void AlignNow()
    {
        if (m_AlignTarget == null)
        {
            Debug.LogWarning("⚠️ BeakerAnchorAligner: 未设置 m_AlignTarget！");
            return;
        }

        transform.SetParent(m_AlignTarget);
        transform.localPosition = m_LocalOffset;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        Debug.Log("📐 BeakerAnchorAligner → 成功对齐 UI 面板位置，缩放继承！");
    }
}
