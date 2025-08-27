using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 粒子运动的基类（可用于水粒子、茶粒子等）
/// 提供控制点、插值系数、旋转速度、重设逻辑等通用属性
/// </summary>
public class MovingParticleBase : MonoBehaviour
{
    public enum RESETUP_TYPE
    {
        NONE = 0,
        ON_COLLISION = 1,
        ON_TARGET_POSITION_REACHED = 2
    }

    public enum MOVEMENT_TYPE
    {
        BEZIER = 0,
        DIRECTIONAL = 1
    }

    /// <summary> 当前重设类型（决定是否重新设置轨迹） </summary>
    protected RESETUP_TYPE m_CurrentResetupType = RESETUP_TYPE.NONE;
    public RESETUP_TYPE ResetupType => m_CurrentResetupType;

    /// <summary> 当前移动方式（Bezier 或 直线） </summary>
    protected MOVEMENT_TYPE m_CurrentMovementType = MOVEMENT_TYPE.BEZIER;
    public MOVEMENT_TYPE UpdateType => m_CurrentMovementType;

    /// <summary> 插值参数（0 ~ 1） </summary>
    protected float m_fInterpolatedValue = 0.0f;

    [Header("旋转控制")]
    [SerializeField] protected Vector3 m_v3RotationalAxis = Vector3.zero;
    [SerializeField] protected float m_fRotationalVelocityDegreePerSecond = 20.0f;

    [Header("物理组件")]
    [SerializeField] protected Rigidbody m_RigidBody = null;

    [Header("控制点（路径）")]
    [SerializeField] protected ControlPoint m_ControlPoint1 = null;
    [SerializeField] protected ControlPoint m_ControlPoint2 = null;
    [SerializeField] protected ControlPoint m_ControlPoint3 = null;

    public ControlPoint ControlPoint1 => m_ControlPoint1;
    public ControlPoint ControlPoint2 => m_ControlPoint2;
    public ControlPoint ControlPoint3 => m_ControlPoint3;

    /// <summary> resetup 后方向记录（暂未启用） </summary>
    [SerializeField] protected Vector3 m_v3DirectionAfterResetup = Vector3.zero;
    public Vector3 DirectionAfterResetup => m_v3DirectionAfterResetup;

    /// <summary> 当前激活状态（控制是否被处理） </summary>
    [SerializeField] protected bool m_bIsActive = false;
    public bool IsActive
    {
        get => m_bIsActive;
        set => m_bIsActive = value;
    }

    /// <summary> 插值速度随机系数（每次 setup 时更新） </summary>
    protected float m_fDeltaMultiplier = 1.0f;

    /// <summary> 是否已初始化（用于调试） </summary>
    public bool IsInitialized => m_RigidBody != null && m_ControlPoint1 != null && m_ControlPoint3 != null;
}

