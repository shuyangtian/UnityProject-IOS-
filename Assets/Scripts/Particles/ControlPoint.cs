using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 控制点类，用于定义粒子的路径节点，支持场景可视化与逻辑分类
/// </summary>
public class ControlPoint : MonoBehaviour
{
    public enum ControlPointType
    {
        General,      // 普通控制点
        TeaStart,     // 茶粒子起点
        WaterTarget   // 水粒子终点（或目标）
    }

    [Header("控制点类型")]
    public ControlPointType type = ControlPointType.General;

    [Header("调试标签（Scene视图可见）")]
    public string debugLabel = "CP";

    [Header("调试显示大小")]
    [Range(0.005f, 0.05f)]
    public float gizmoSize = 0.015f;

    /// <summary>
    /// 场景视图中显示圆球和文字标签
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = getColorByType();
        Gizmos.DrawSphere(transform.position, gizmoSize);

#if UNITY_EDITOR
        Handles.Label(transform.position + Vector3.up * gizmoSize * 1.5f, debugLabel);
#endif
    }

    /// <summary>
    /// 根据类型返回不同颜色
    /// </summary>
    private Color getColorByType()
    {
        switch (type)
        {
            case ControlPointType.TeaStart: return Color.red;
            case ControlPointType.WaterTarget: return Color.cyan;
            case ControlPointType.General:
            default: return Color.yellow;
        }
    }
}

