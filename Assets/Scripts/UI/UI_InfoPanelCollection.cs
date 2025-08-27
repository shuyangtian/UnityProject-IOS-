using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 控制一组信息面板的显示、隐藏、切换等逻辑（自动定位于摄像头前方）
/// </summary>
public class UI_InfoPanelCollection : MonoBehaviour
{
    [Header("信息面板列表（顺序展示）")]
    [SerializeField] private List<UI_InfoPanelBase> m_InfoPanels;

    [Header("距离摄像头的前向距离（单位：米）")]
    [SerializeField] private float m_ForwardDistance = 1.4f;

    [Header("相对于摄像头的垂直偏移（单位：米，负值为向下）")]
    [SerializeField] private float m_HeightOffset = -0.1f;

    private int m_CurrentIndex = 0;

    /// <summary>
    /// 显示整个集合，并定位到摄像头前方
    /// </summary>
    public void show()
    {
        hideAllPanels(); // ✅ 强制清除之前的遗留面板

        // 相机方向
        Transform cam = Camera.main.transform;
        Vector3 forward = cam.forward;
        Vector3 up = cam.up;

        // 位置 + 朝向
        Vector3 position = cam.position + forward * m_ForwardDistance + up * m_HeightOffset;
        Vector3 flatForward = new Vector3(forward.x, 0f, forward.z).normalized;
        Quaternion rotation = Quaternion.LookRotation(flatForward);

        transform.position = position;
        transform.rotation = rotation;

        gameObject.SetActive(true);

        showCurrentPanel();

        Debug.Log("✅ InfoPanelCollection 显示成功，当前位置: " + transform.position);
    }

    /// <summary>
    /// 隐藏所有面板并关闭集合对象
    /// </summary>
    public void hide()
    {
        hideAllPanels();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 切换显示/隐藏状态
    /// </summary>
    public void toggleVisibility()
    {
        if (gameObject.activeSelf)
            hide();
        else
            show();
    }

    /// <summary>
    /// 显示当前索引对应的面板
    /// </summary>
    public void showCurrentPanel()
    {
        hideAllPanels();

        if (m_InfoPanels == null || m_InfoPanels.Count == 0)
        {
            Debug.LogWarning("[UI_InfoPanelCollection] 面板列表为空！");
            return;
        }

        m_CurrentIndex = Mathf.Clamp(m_CurrentIndex, 0, m_InfoPanels.Count - 1);
        Debug.Log("▶ 显示面板 index: " + m_CurrentIndex);

        if (m_InfoPanels[m_CurrentIndex] != null)
        {
            m_InfoPanels[m_CurrentIndex].show();
        }
    }

    /// <summary>
    /// 显示下一个信息面板
    /// </summary>
    public void showNextPanel()
    {
        if (m_InfoPanels == null || m_InfoPanels.Count == 0) return;

        m_InfoPanels[m_CurrentIndex]?.hide();

        if (m_CurrentIndex < m_InfoPanels.Count - 1)
        {
            m_CurrentIndex++;
            m_InfoPanels[m_CurrentIndex].show();
        }
        else
        {
            Debug.Log("✅ 已经是最后一个面板");
        }
    }

    /// <summary>
    /// 显示上一个信息面板
    /// </summary>
    public void showPrevPanel()
    {
        if (m_InfoPanels == null || m_InfoPanels.Count == 0) return;

        m_InfoPanels[m_CurrentIndex]?.hide();

        if (m_CurrentIndex > 0)
        {
            m_CurrentIndex--;
            m_InfoPanels[m_CurrentIndex].show();
        }
    }

    /// <summary>
    /// 重置索引并重新显示（用于状态重复进入时刷新 UI）
    /// </summary>
    public void resetAndShow()
    {
        Debug.Log("🔁 resetAndShow() 被调用：重置为第一页");

        m_CurrentIndex = 0;

        hideAllPanels(); // ✅ 防止之前 panel 没有正确隐藏

        show(); // 自动重新定位 & 显示第一个面板
    }

    /// <summary>
    /// 隐藏所有子面板
    /// </summary>
    private void hideAllPanels()
    {
        if (m_InfoPanels == null) return;

        foreach (var panel in m_InfoPanels)
        {
            if (panel != null)
                panel.hide();
        }
    }
}

