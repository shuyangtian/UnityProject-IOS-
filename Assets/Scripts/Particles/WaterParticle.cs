using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 水分子粒子的移动控制脚本（继承自 MovingParticleBase）
/// 支持贝塞尔曲线与方向插值移动，并在碰撞时切换模式
/// </summary>
public class WaterParticle : MovingParticleBase
{
    private Vector3 m_v3LastCollidedPosition = Vector3.zero;

    public Vector3 LastCollidedPosition => m_v3LastCollidedPosition;

    private void Awake()
    {
        if (m_RigidBody == null)
            m_RigidBody = GetComponent<Rigidbody>();
    }

    /// <summary> 初始化粒子的运动轨迹 </summary>
    public void setup(ControlPoint cp1, ControlPoint cp2, ControlPoint cp3, Vector3 rotationalAxis, bool isInit = false)
    {
        if (m_RigidBody == null)
            m_RigidBody = GetComponent<Rigidbody>();

        m_ControlPoint1 = cp1;
        m_ControlPoint2 = cp2;
        m_ControlPoint3 = cp3;

        m_v3RotationalAxis = rotationalAxis.normalized;

        m_CurrentMovementType = MOVEMENT_TYPE.BEZIER;
        m_fDeltaMultiplier = Random.Range(1.0f, 1.4f);
        m_CurrentResetupType = RESETUP_TYPE.NONE;
        m_fInterpolatedValue = 0.0f;

        // ✅ 无论 isInit，永远激活
        IsActive = true;
        gameObject.SetActive(true);

        // ✅ 初始化旋转
        m_RigidBody.rotation = Random.rotation;
    }

    public void bezierUpdate(float delta)
    {
        m_fInterpolatedValue += delta * m_fDeltaMultiplier;
        m_fInterpolatedValue = Mathf.Min(m_fInterpolatedValue, 1.0f); // 避免越界

        Vector3 pos1 = Vector3.Lerp(m_ControlPoint1.transform.position, m_ControlPoint2.transform.position, m_fInterpolatedValue);
        Vector3 pos2 = Vector3.Lerp(m_ControlPoint2.transform.position, m_ControlPoint3.transform.position, m_fInterpolatedValue);
        Vector3 finalPos = Vector3.Lerp(pos1, pos2, m_fInterpolatedValue);

        m_RigidBody.MovePosition(finalPos);
        updateRotation();

        if (m_fInterpolatedValue >= 1.0f)
        {
            m_CurrentResetupType = RESETUP_TYPE.ON_TARGET_POSITION_REACHED;
            m_fInterpolatedValue = 0.0f;
            m_v3DirectionAfterResetup = (m_ControlPoint3.transform.position - m_ControlPoint2.transform.position).normalized;
        }
    }

    public void directionalUpdate(float delta)
    {
        m_fInterpolatedValue += delta * m_fDeltaMultiplier;
        m_fInterpolatedValue = Mathf.Min(m_fInterpolatedValue, 1.0f);

        Vector3 finalPos = Vector3.Lerp(m_v3LastCollidedPosition, m_ControlPoint3.transform.position, m_fInterpolatedValue);
        m_RigidBody.MovePosition(finalPos);
        updateRotation();

        if (m_fInterpolatedValue >= 1.0f)
        {
            m_CurrentResetupType = RESETUP_TYPE.ON_TARGET_POSITION_REACHED;
            m_fInterpolatedValue = 0.0f;
            m_v3DirectionAfterResetup = (m_ControlPoint3.transform.position - m_v3LastCollidedPosition).normalized;
            m_CurrentMovementType = MOVEMENT_TYPE.BEZIER; // 切回贝塞尔
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        m_CurrentResetupType = RESETUP_TYPE.ON_COLLISION;
        m_CurrentMovementType = MOVEMENT_TYPE.DIRECTIONAL;
        m_fInterpolatedValue = 0.0f;
        m_v3DirectionAfterResetup = -m_RigidBody.velocity.normalized;
        m_v3LastCollidedPosition = transform.position;
        m_fDeltaMultiplier = 2.0f;
    }

    /// <summary> 与茶粒子相遇时记录碰撞，不再停止运动 </summary>
    public void onCollidedWithTeaParticle()
    {
        // ❌ 不再停止运动或隐藏
        // ✅ 可以记录混合状态或触发粒子特效（如果需要）
        Debug.Log("💧☕ 水粒子与茶粒子接触");
    }

    private void updateRotation()
    {
        m_RigidBody.MoveRotation(
            m_RigidBody.rotation * Quaternion.Euler(m_v3RotationalAxis * Time.fixedDeltaTime * m_fRotationalVelocityDegreePerSecond)
        );
    }
}

