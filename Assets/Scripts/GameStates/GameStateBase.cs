using UnityEngine;

/// <summary>
/// 所有具体游戏状态的基础类，继承 FSMState
/// 可在此集中定义状态间通用的行为接口
/// </summary>
public abstract class GameStateBase : FSMState
{
    /// <summary>
    /// 子类可在进入状态时重写此方法，执行初始化逻辑
    /// </summary>
    public override void onStateEnter(string a_LastState)
    {
        base.onStateEnter(a_LastState);
        Debug.Log($"[GameStateBase] Entered State: {FSMStateName}, From: {a_LastState}");
    }

    /// <summary>
    /// 子类可在退出状态时重写此方法，清理资源
    /// </summary>
    public override void onStateExit(string a_NextState)
    {
        base.onStateExit(a_NextState);
        Debug.Log($"[GameStateBase] Exiting State: {FSMStateName}, To: {a_NextState}");
    }

    /// <summary>
    /// 主菜单点击最小化/最大化（可由具体状态重写）
    /// </summary>
    public virtual void callbackOnMainMenuMinMaxBtnClicked()
    {
        Debug.Log($"[GameStateBase] Main Menu MinMax Clicked in state: {FSMStateName}");
    }

    /// <summary>
    /// 当用户再次点击当前状态按钮时触发（用于刷新 UI 或重启交互）
    /// </summary>
    public virtual void onReenter()
    {
        Debug.Log($"[GameStateBase] Re-entered State: {FSMStateName}");
    }

    /// <summary>
    /// 可添加更多公共状态行为（如暂停、提示UI等）
    /// </summary>
}
