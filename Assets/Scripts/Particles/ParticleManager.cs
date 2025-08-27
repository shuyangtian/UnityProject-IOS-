using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    [Header("粒子数量")]
    private int m_iNumWaterParticles = 5;
    private int m_iNumTeaParticles = 5;

    [Header("速度参数")]
    [SerializeField] private float m_fParticleSpeed = 1.0f;

    [Header("控制点与粒子")]
    [SerializeField] private List<ControlPoint> m_lstControlPoints = null;
    [SerializeField] private List<WaterParticle> m_lstWaterParticles = null;
    [SerializeField] private List<TeaParticle> m_lstTeaParticles = null;
    [SerializeField] private ControlPoint m_cpTeaParticlesStartPosition = null;

    [Header("UI 指示器")]
    [SerializeField] private GameObject m_goTeaBagStartPositionIndicator = null;

    [Header("调试参数")]
    [SerializeField] private bool m_bBeginTeaParticleMovement = false;

    private int m_iNumControlPoints = 0;
    private bool m_bIsStartMovement = false;
    private bool m_bIsStartTeaParticleMovement = false;
    private float m_fTeaParticleCreateAfterTime = 0.25f;
    private float m_fCurrentTeaParticleCreateWaitTime = 0.0f;
    private int m_iTeaParticlesActivatedOnStart = 0;

    private float m_fCurrentTimeWaitedForControlPointRandomization = 5.0f;
    private const float WAIT_TIME_FOR_CONTROL_POINT_RANDOMIZATION = 5.0f;

    public void init()
    {
        if (m_lstControlPoints == null || m_lstControlPoints.Count < 3)
        {
            Debug.LogError("❌ 控制点数量不足，必须 >= 3！");
            return;
        }

        randomizeControlPointOrder();
        m_iNumControlPoints = m_lstControlPoints.Count;
    }

    private void randomizeControlPointOrder()
    {
        for (int i = 0; i < m_lstControlPoints.Count; i++)
        {
            int randomIndex = Random.Range(0, m_lstControlPoints.Count);
            (m_lstControlPoints[i], m_lstControlPoints[randomIndex]) = (m_lstControlPoints[randomIndex], m_lstControlPoints[i]);
        }
    }

    private ControlPoint getRandomControlPoint(ControlPoint exclude1, ControlPoint exclude2)
    {
        if (m_lstControlPoints.Count < 3) return null;

        int tries = 0;
        int index = Random.Range(0, m_lstControlPoints.Count);
        ControlPoint result = m_lstControlPoints[index];

        while ((result == exclude1 || result == exclude2) && tries < m_lstControlPoints.Count)
        {
            index = (index + 1) % m_lstControlPoints.Count;
            result = m_lstControlPoints[index];
            tries++;
        }
        return result;
    }

    public void beginWaterMoleculeMovement()
    {
        m_iNumWaterParticles = m_lstWaterParticles.Count;
        for (int i = 0; i < m_iNumWaterParticles; i++)
        {
            var p = m_lstWaterParticles[i];
            p.gameObject.SetActive(true);

            ControlPoint cp1 = getRandomControlPoint(null, null);
            ControlPoint cp2 = getRandomControlPoint(cp1, null);
            ControlPoint cp3 = getRandomControlPoint(cp1, cp2);

            p.setup(cp1, cp2, cp3, getRandomDirection(), true);
        }

        m_bIsStartMovement = true;
    }

    public void beginTeaParticleMovement()
    {
        toggleTeaBagStartPositionIndicator(false);

        m_iNumTeaParticles = m_lstTeaParticles.Count;
        m_iTeaParticlesActivatedOnStart = 0;
        m_fCurrentTeaParticleCreateWaitTime = 0.0f;

        for (int i = 0; i < m_iNumTeaParticles; i++)
        {
            var p = m_lstTeaParticles[i];

            ControlPoint cp1 = m_cpTeaParticlesStartPosition;
            ControlPoint cp2 = getRandomControlPoint(null, null);
            ControlPoint cp3 = getRandomControlPoint(cp2, null);

            p.setup(cp1, cp2, cp3, getRandomDirection(), false); // 初始设为 inactive
            p.IsActive = false;
        }

        m_bIsStartTeaParticleMovement = true;
    }

    private Vector3 getRandomDirection()
    {
        return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
    }

    public void toggleTeaBagStartPositionIndicator(bool isActive)
    {
        if (m_goTeaBagStartPositionIndicator != null)
            m_goTeaBagStartPositionIndicator.SetActive(isActive);
    }

    void Update()
    {
        if (m_bBeginTeaParticleMovement)
        {
            beginTeaParticleMovement();
            m_bBeginTeaParticleMovement = false;
        }

        if (!m_bIsStartMovement) return;

        // 水粒子移动更新
        foreach (var p in m_lstWaterParticles)
        {
            if (!p.IsActive) continue;

            if (p.ResetupType != WaterParticle.RESETUP_TYPE.NONE)
            {
                if (p.ResetupType == WaterParticle.RESETUP_TYPE.ON_TARGET_POSITION_REACHED)
                {
                    var cp1 = p.ControlPoint3;
                    var cp2 = getRandomControlPoint(cp1, p.ControlPoint1);
                    var cp3 = getRandomControlPoint(cp1, cp2);
                    p.setup(cp1, cp2, cp3, getRandomDirection());
                }
                else
                {
                    var cp3 = getRandomControlPoint(null, null);
                    p.setup(null, null, cp3, getRandomDirection());
                }
            }
        }

        // 茶粒子逐步激活
        if (m_bIsStartTeaParticleMovement && m_iTeaParticlesActivatedOnStart < m_iNumTeaParticles)
        {
            m_fCurrentTeaParticleCreateWaitTime += Time.deltaTime;
            if (m_fCurrentTeaParticleCreateWaitTime > m_fTeaParticleCreateAfterTime)
            {
                m_fCurrentTeaParticleCreateWaitTime = 0.0f;
                m_lstTeaParticles[m_iTeaParticlesActivatedOnStart].IsActive = true;
                m_iTeaParticlesActivatedOnStart++;
            }
        }

        // 茶粒子 resetup
        foreach (var p in m_lstTeaParticles)
        {
            if (!p.IsActive) continue;

            if (p.ResetupType == WaterParticle.RESETUP_TYPE.ON_TARGET_POSITION_REACHED)
            {
                var cp1 = p.ControlPoint3;
                var cp2 = getRandomControlPoint(cp1, p.ControlPoint1);
                var cp3 = getRandomControlPoint(cp1, cp2);
                p.setup(cp1, cp2, cp3, getRandomDirection());
            }
        }

        // 控制点随机更新（周期性）
        m_fCurrentTimeWaitedForControlPointRandomization += Time.deltaTime;
        if (m_fCurrentTimeWaitedForControlPointRandomization > WAIT_TIME_FOR_CONTROL_POINT_RANDOMIZATION)
        {
            m_fCurrentTimeWaitedForControlPointRandomization = 0.0f;
            randomizeControlPointOrder();
        }
    }

    private void FixedUpdate()
    {
        foreach (var p in m_lstWaterParticles)
        {
            if (!p.IsActive || p.ResetupType != MovingParticleBase.RESETUP_TYPE.NONE) continue;

            float step = Time.fixedDeltaTime * Random.Range(0.02f, 0.1f) * m_fParticleSpeed;

            if (p.UpdateType == WaterParticle.MOVEMENT_TYPE.BEZIER)
                p.bezierUpdate(step);
            else
                p.directionalUpdate(step);
        }

        foreach (var p in m_lstTeaParticles)
        {
            if (!p.IsActive || p.ResetupType != MovingParticleBase.RESETUP_TYPE.NONE) continue;

            float step = Time.fixedDeltaTime * Random.Range(0.02f, 0.1f) * m_fParticleSpeed;
            p.bezierUpdate(step);
        }
    }
}
