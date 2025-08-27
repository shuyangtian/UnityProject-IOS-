using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class FSMState : MonoBehaviour
{
    [SerializeField]
    protected string m_FSMStateName;

    public string FSMStateName => m_FSMStateName;

    public virtual void init() { }

    public virtual void onStateEnter(string a_LastState) { }
    public virtual void onStateExit(string a_NextState) { }

    // 可扩展更多公共接口
}

[System.Serializable]
public class FiniteStateMachine<T> where T : FSMState
{
    [SerializeField]
    private List<T> m_lstFSMStates = null;

    [SerializeField]
    private T m_CurrentState = null;

    public T CurrentState => m_CurrentState;

    /// <summary>
    /// 当前状态的字符串名称（如 "HOME"）
    /// </summary>
    public string CurrentStateKey => m_CurrentState?.FSMStateName;

    /// <summary>
    /// 状态切换事件：参数为 (旧状态名, 新状态名)
    /// </summary>
    public event Action<string, string> OnStateChanged;

    /// <summary>
    /// 初始化 FSM，传入初始状态名称
    /// </summary>
    public void initialize(string a_StartState)
    {
        foreach (var state in m_lstFSMStates)
        {
            state.init();
        }

        transition(a_StartState);
    }

    /// <summary>
    /// 根据状态名称查找状态对象
    /// </summary>
    private T findStateWithName(string a_strStateName)
    {
        foreach (var state in m_lstFSMStates)
        {
            if (state.FSMStateName.Equals(a_strStateName, StringComparison.CurrentCultureIgnoreCase))
            {
                return state;
            }
        }
        return null;
    }

    /// <summary>
    /// 切换状态（如果与当前状态不同）
    /// </summary>
    public void transition(string a_strStateName)
    {
        T l_FoundState = findStateWithName(a_strStateName);
        if (l_FoundState == null)
        {
            Debug.LogWarning("❌ Cannot find state with name: '" + a_strStateName + "'");
            return;
        }

        if (m_CurrentState != null && m_CurrentState.FSMStateName.Equals(a_strStateName, StringComparison.CurrentCultureIgnoreCase))
        {
            Debug.Log("⚠️ Already in state: " + a_strStateName);
            return;
        }

        string l_LastStateName = m_CurrentState?.FSMStateName;

        m_CurrentState?.onStateExit(a_strStateName);
        m_CurrentState = l_FoundState;
        m_CurrentState.onStateEnter(l_LastStateName);

        Debug.Log($"✅ FSM 状态切换: {l_LastStateName} → {a_strStateName}");

        // ✅ 触发状态变更事件（若有监听者）
        OnStateChanged?.Invoke(l_LastStateName, a_strStateName);
    }
}
