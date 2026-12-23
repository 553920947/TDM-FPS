// ============================================================================
//  ButtonHandler.cs
//  作用：把 UI 上的一个按钮图标，映射成一个"虚拟按键"，供其他脚本查询。
//  来源：替代 Standard Assets (Unity 2018.4) 中的
//        CrossPlatformInput/Scripts/ButtonHandler.cs，
//        保留其全部公开成员（Name + 5 个事件方法）。
//  放置：Assets/Scripts/ButtonHandler.cs （文件名必须与类名一致）
//
//  本次修改（保留原有公开成员与静态查询接口，只做加法，不删不改原有逻辑）
//    1) 新增 using UnityStandardAssets.CrossPlatformInput;
//    2) 5 个事件方法末尾各加一行，把状态同步写入 CrossPlatformInputManager
//       → 修复 Rifle.cs 里 CrossPlatformInputManager.GetButton("Shoot") 恒为 false
//    3) 新增 Awake()，启动时预登记虚拟按键，从源头避免回退到老 Input Manager
//    4) OnDisable 里同步释放 Manager 端按键状态，防止切场景后按键卡住
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;   // 修改：接入状态容器（同工程内，无外部依赖）

[DisallowMultipleComponent]
[AddComponentMenu("Mobile Input/Button Handler")]
public class ButtonHandler : MonoBehaviour
{
    [Tooltip("虚拟按键名。必须与脚本里 ButtonHandler.GetButton(\"xxx\") 的字符串完全一致，区分大小写。例：Shoot")]
    public string Name = "Shoot";

    // ---------------- 静态状态表（所有 ButtonHandler 实例共享） ----------------
    static readonly Dictionary<string, bool>  s_held       = new Dictionary<string, bool>();
    static readonly Dictionary<string, int>   s_pressFrame = new Dictionary<string, int>();
    static readonly Dictionary<string, int>   s_upFrame    = new Dictionary<string, int>();
    static readonly Dictionary<string, float> s_axis       = new Dictionary<string, float>();

    // ========================================================================
    //  修改新增：启动时把 Name 预登记到 CrossPlatformInputManager
    //  这样 Rifle 第一帧调 GetButton("Shoot") 时，虚拟按钮已存在，不会回退到
    //  老 Input Manager，也就不会再有 ArgumentException
    // ========================================================================
    void Awake()
    {
        if (string.IsNullOrEmpty(Name)) return;
        CrossPlatformInputManager.PreRegisterButton(Name);
    }

    // ========================================================================
    //  一、原版 5 个事件方法（在 Inspector 里挂给 EventTrigger，不要改名）
    // ========================================================================

    /// <summary>按下：由 EventTrigger 的 Pointer Down / Pointer Enter 调用。</summary>
    public void SetDownState()
    {
        if (string.IsNullOrEmpty(Name)) return;
        s_held[Name] = true;
        s_pressFrame[Name] = Time.frameCount;
        s_axis[Name] = 1f;

        // 修改：同步写入 CrossPlatformInputManager，Rifle 等脚本的原有调用直接生效
        CrossPlatformInputManager.SetButtonDown(Name);
    }

    /// <summary>抬起：由 EventTrigger 的 Pointer Up / Pointer Exit 调用。</summary>
    public void SetUpState()
    {
        if (string.IsNullOrEmpty(Name)) return;

        bool wasHeld;
        if (s_held.TryGetValue(Name, out wasHeld) && wasHeld)
        {
            s_upFrame[Name] = Time.frameCount;
        }

        s_held[Name] = false;
        s_axis[Name] = 0f;

        // 修改：同步释放 CrossPlatformInputManager 端的按键
        CrossPlatformInputManager.SetButtonUp(Name);
    }

    /// <summary>轴正向（绝对值+1），原版用于油门/加速类按钮。</summary>
    public void SetAxisPositiveState()
    {
        if (string.IsNullOrEmpty(Name)) return;
        s_axis[Name] = 1f;

        // 修改：同步写入 CrossPlatformInputManager 的虚拟轴
        CrossPlatformInputManager.SetAxisPositive(Name);
    }

    /// <summary>轴归零。</summary>
    public void SetAxisNeutralState()
    {
        if (string.IsNullOrEmpty(Name)) return;
        s_axis[Name] = 0f;

        // 修改：同步写入 CrossPlatformInputManager 的虚拟轴
        CrossPlatformInputManager.SetAxisZero(Name);
    }

    /// <summary>轴反向（-1）。</summary>
    public void SetAxisNegativeState()
    {
        if (string.IsNullOrEmpty(Name)) return;
        s_axis[Name] = -1f;

        // 修改：同步写入 CrossPlatformInputManager 的虚拟轴
        CrossPlatformInputManager.SetAxisNegative(Name);
    }

    // ========================================================================
    //  二、查询接口（等价于 CrossPlatformInputManager 的对应方法）
    //      两条路径都保留：ButtonHandler.GetButton 与 CrossPlatformInputManager.GetButton
    //      现在读的是同一份状态，不会再出现"两表各走各的"
    // ========================================================================

    /// <summary>该虚拟按键当前是否被按住（持续射击用这个）。</summary>
    public static bool GetButton(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        bool held;
        return s_held.TryGetValue(name, out held) && held;
    }

    /// <summary>该虚拟按键是否在本帧被按下（只在这一帧为 true）。</summary>
    public static bool GetButtonDown(string name)
    {
        if (!GetButton(name)) return false;
        int frame;
        return s_pressFrame.TryGetValue(name, out frame) && frame == Time.frameCount;
    }

    /// <summary>该虚拟按键是否在本帧被抬起（只在这一帧为 true）。</summary>
    public static bool GetButtonUp(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        if (GetButton(name)) return false;

        int frame;
        return s_upFrame.TryGetValue(name, out frame) && frame == Time.frameCount;
    }

    /// <summary>等价于 CrossPlatformInputManager.GetAxis，返回 -1 / 0 / 1。</summary>
    public static float GetAxis(string name)
    {
        return GetAxisRaw(name);
    }

    /// <summary>取值不做平滑，本版与 GetAxis 相同。</summary>
    public static float GetAxisRaw(string name)
    {
        if (string.IsNullOrEmpty(name)) return 0f;
        float v;
        return s_axis.TryGetValue(name, out v) ? v : 0f;
    }

    /// <summary>清空全部虚拟按键状态（切场景/重开一局时调用，防残留）。</summary>
    public static void ClearAll()
    {
        s_held.Clear();
        s_pressFrame.Clear();
        s_upFrame.Clear();
        s_axis.Clear();
    }

    // ========================================================================
    //  三、生命周期保护
    // ========================================================================

    // 物体被禁用 / 切场景时强制释放，避免"手指还按着、按钮没了"导致角色一直开火
    void OnDisable()
    {
        if (string.IsNullOrEmpty(Name)) return;
        s_held[Name] = false;
        s_axis[Name] = 0f;

        // 修改：同步释放 Manager 端，避免切场景后 Shoot 卡在按下状态
        CrossPlatformInputManager.SetButtonUp(Name);
    }

    // 关闭"域重载"时静态字典会跨 Play 残留，这里做一次兜底清理
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticsOnPlay()
    {
        ClearAll();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (string.IsNullOrEmpty(Name))
        {
            Name = "Shoot";
            Debug.LogWarning("[ButtonHandler] Name 不能为空，已重置为 Shoot。", this);
        }
    }
#endif
}
