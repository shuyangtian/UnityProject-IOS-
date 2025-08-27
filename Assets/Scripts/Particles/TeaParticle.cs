using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 茶粒子（沿贝塞尔路径运动，与水粒子接触后混合）
/// </summary>
public class TeaParticle : MovingParticleBase
{
    private bool m_bIsMixedWithWaterParticle = false;

    private void Awake()
    {
        if (m_RigidBody == null)
            m_RigidBody = GetComponent<Rigidbody>();
    }

    public void setup(ControlPoint cp1, ControlPoint cp2, ControlPoint cp3, Vector3 rotationalAxis, bool isInit = false)
    {
        if (m_RigidBody == null)
            m_RigidBody = GetComponent<Rigidbody>();

        m_ControlPoint1 = cp1;
        m_ControlPoint2 = cp2;
        m_ControlPoint3 = cp3;

        m_v3RotationalAxis = rotationalAxis.normalized;
        m_CurrentResetupType = RESETUP_TYPE.NONE;
        m_fInterpolatedValue = 0.0f;
        m_fDeltaMultiplier = Random.Range(1.0f, 1.4f);
        m_bIsMixedWithWaterParticle = false;

        m_CurrentMovementType = MOVEMENT_TYPE.BEZIER;

        // ✅ 永远激活
        IsActive = true;
        gameObject.SetActive(true);
    }

    public void bezierUpdate(float delta)
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        m_fInterpolatedValue += delta * m_fDeltaMultiplier;
        m_fInterpolatedValue = Mathf.Min(m_fInterpolatedValue, 1.0f);

        Vector3 p1 = Vector3.Lerp(m_ControlPoint1.transform.position, m_ControlPoint2.transform.position, m_fInterpolatedValue);
        Vector3 p2 = Vector3.Lerp(m_ControlPoint2.transform.position, m_ControlPoint3.transform.position, m_fInterpolatedValue);
        Vector3 finalPos = Vector3.Lerp(p1, p2, m_fInterpolatedValue);

        m_RigidBody.MovePosition(finalPos);
        m_RigidBody.MoveRotation(m_RigidBody.rotation * Quaternion.Euler(m_v3RotationalAxis * Time.fixedDeltaTime * m_fRotationalVelocityDegreePerSecond));

        if (m_fInterpolatedValue >= 1.0f)
        {
            m_CurrentResetupType = RESETUP_TYPE.ON_TARGET_POSITION_REACHED;
            m_fInterpolatedValue = 0.0f;
            m_v3DirectionAfterResetup = (m_ControlPoint3.transform.position - m_ControlPoint2.transform.position).normalized;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (m_bIsMixedWithWaterParticle) return;

        WaterParticle water = other.GetComponent<WaterParticle>();
        if (water != null)
        {
            water.onCollidedWithTeaParticle();
            m_bIsMixedWithWaterParticle = true;

            // ❌ 不变色、不消失
        }
    }
}


