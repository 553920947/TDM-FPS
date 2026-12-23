// ============================================================================
//  CrossPlatformInputManager.cs
//  ---------------------------------------------------------------------------
//  作用
//    补回 Standard Assets 的命名空间 UnityStandardAssets.CrossPlatformInput，
//    并提供 CrossPlatformInputManager 的完整可用实现。
//
//    用于解决编译错误：
//      CS0246 未能找到类型或命名空间名“UnityStandardAssets”
//
//  本次修改（相对上一版只做三处加法，其余逻辑一字未动）
//    1) 新增 s_NotDefinedInLegacyInput 缓存 + 硬件回退 try/catch
//       → 修复 ArgumentException: Input Button Shoot is not setup
//    2) 新增 PreRegisterButton / PreRegisterAxis
//       → 允许 ButtonHandler 在 Awake 阶段就登记虚拟按键，从源头避免回退
//    3) 所有 Get 方法补空名判断 → 避免字典抛 ArgumentNullException
//
//  注意
//    本文件与官方 Standard Assets 的 CrossPlatformInputManager 同名同命名空间。
//    若导入官方 CrossPlatformInput 文件夹，必须二选一，否则 CS0101 重复定义。
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets
{
    namespace CrossPlatformInput
    {
        /// <summary>
        /// 虚拟输入管理器：把 UI 按钮 / 摇杆的状态，转换成脚本可查询的“轴”和“按钮”。
        /// 全部成员均为静态，不需要挂到任何游戏物体上即可使用。
        /// </summary>
        public static class CrossPlatformInputManager
        {
            // ================= 虚拟轴 =================
            public class VirtualAxis
            {
                public string name { get; private set; }
                public bool matchWithInputManager { get; private set; }

                float m_Value;

                public VirtualAxis(string name) : this(name, true) { }

                public VirtualAxis(string name, bool matchToInputSettings)
                {
                    this.name = name;
                    matchWithInputManager = matchToInputSettings;
                }

                public void Remove()
                {
                    UnRegisterVirtualAxis(name);
                }

                public void Update(float value)
                {
                    m_Value = value;
                }

                public float GetValue { get { return m_Value; } }
                public float GetValueRaw { get { return m_Value; } }
            }

            // ================= 虚拟按钮 =================
            public class VirtualButton
            {
                public string name { get; private set; }
                public bool matchWithInputManager { get; private set; }

                int m_LastPressedFrame = -5;
                int m_ReleasedFrame = -5;
                bool m_Pressed;

                public VirtualButton(string name) : this(name, true) { }

                public VirtualButton(string name, bool matchToInputSettings)
                {
                    this.name = name;
                    matchWithInputManager = matchToInputSettings;
                }

                public void Pressed()
                {
                    if (m_Pressed) return;
                    m_Pressed = true;
                    m_LastPressedFrame = Time.frameCount;
                }

                public void Released()
                {
                    m_Pressed = false;
                    m_ReleasedFrame = Time.frameCount;
                }

                public void Remove()
                {
                    UnRegisterVirtualButton(name);
                }

                public bool GetButton { get { return m_Pressed; } }

                // 保持官方原版语义：按下后的“下一帧”GetButtonDown 才为 true
                public bool GetButtonDown { get { return m_LastPressedFrame - Time.frameCount == -1; } }
                public bool GetButtonUp { get { return m_ReleasedFrame == Time.frameCount - 1; } }
            }

            // ================= 注册表 =================
            static readonly Dictionary<string, VirtualAxis> s_VirtualAxes = new Dictionary<string, VirtualAxis>();
            static readonly Dictionary<string, VirtualButton> s_VirtualButtons = new Dictionary<string, VirtualButton>();
            static readonly List<string> s_AlwaysUseVirtual = new List<string>();

            // 修改：记录“老 Input Manager 里也确实没有”的名字，只警告一次，之后不再抛异常
            static readonly HashSet<string> s_NotDefinedInLegacyInput = new HashSet<string>();

            public static bool AxisExists(string name)
            {
                return s_VirtualAxes.ContainsKey(name);
            }

            public static bool ButtonExists(string name)
            {
                return s_VirtualButtons.ContainsKey(name);
            }

            public static void RegisterVirtualAxis(VirtualAxis axis)
            {
                if (s_VirtualAxes.ContainsKey(axis.name))
                {
                    Debug.LogError("CrossPlatformInputManager：已存在同名虚拟轴 [" + axis.name + "]");
                    return;
                }

                s_VirtualAxes.Add(axis.name, axis);
                if (!axis.matchWithInputManager) s_AlwaysUseVirtual.Add(axis.name);
            }

            public static void UnRegisterVirtualAxis(string name)
            {
                if (s_VirtualAxes.ContainsKey(name)) s_VirtualAxes.Remove(name);
                if (s_AlwaysUseVirtual.Contains(name)) s_AlwaysUseVirtual.Remove(name);
            }

            public static void RegisterVirtualButton(VirtualButton button)
            {
                if (s_VirtualButtons.ContainsKey(button.name))
                {
                    Debug.LogError("CrossPlatformInputManager：已存在同名虚拟按钮 [" + button.name + "]");
                    return;
                }

                s_VirtualButtons.Add(button.name, button);
            }

            public static void UnRegisterVirtualButton(string name)
            {
                if (s_VirtualButtons.ContainsKey(name)) s_VirtualButtons.Remove(name);
            }

            public static VirtualAxis VirtualAxisReference(string name)
            {
                return s_VirtualAxes.ContainsKey(name) ? s_VirtualAxes[name] : null;
            }

            // ================= 修改新增：预登记 =================
            // 推荐在 ButtonHandler.Awake 里调用，让虚拟按键在读之前就存在，
            // 从源头避免回退到老 Input Manager（matchWithInputManager = false → 纯虚拟）
            public static void PreRegisterButton(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (s_VirtualButtons.ContainsKey(name)) return;
                RegisterVirtualButton(new VirtualButton(name, false));
            }

            public static void PreRegisterAxis(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (s_VirtualAxes.ContainsKey(name)) return;
                RegisterVirtualAxis(new VirtualAxis(name, false));
            }

            // ================= 写入（ButtonHandler 调用的就是下面这 5 个）=================
            public static void SetAxisPositive(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
                s_VirtualAxes[name].Update(1f);
            }

            public static void SetAxisNegative(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
                s_VirtualAxes[name].Update(-1f);
            }

            public static void SetAxisZero(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
                s_VirtualAxes[name].Update(0f);
            }

            public static void SetButtonDown(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (!s_VirtualButtons.ContainsKey(name)) CreateVirtualButton(name, false);
                s_VirtualButtons[name].Pressed();
            }

            public static void SetButtonUp(string name)
            {
                if (string.IsNullOrEmpty(name)) return;
                if (!s_VirtualButtons.ContainsKey(name)) CreateVirtualButton(name, false);
                s_VirtualButtons[name].Released();
            }

            static VirtualAxis CreateVirtualAxis(string name, bool matchToInputSettings)
            {
                VirtualAxis axis = new VirtualAxis(name, matchToInputSettings);
                RegisterVirtualAxis(axis);
                return axis;
            }

            static VirtualButton CreateVirtualButton(string name, bool matchToInputSettings)
            {
                VirtualButton button = new VirtualButton(name, matchToInputSettings);
                RegisterVirtualButton(button);
                return button;
            }

            // ================= 读取 =================
            public static float GetAxis(string name)
            {
                return GetAxisInternal(name, false);
            }

            public static float GetAxisRaw(string name)
            {
                return GetAxisInternal(name, true);
            }

            static float GetAxisInternal(string name, bool raw)
            {
                if (string.IsNullOrEmpty(name)) return 0f;   // 修改：防空名

                // 虚拟轴优先：手机端摇杆、按钮都走这条分支
                VirtualAxis axis;
                if (s_VirtualAxes.TryGetValue(name, out axis))
                {
                    return raw ? axis.GetValueRaw : axis.GetValue;
                }

                // 修改：已确认老输入系统里没有这个名字 → 直接 0，不再抛异常
                if (s_NotDefinedInLegacyInput.Contains(name)) return 0f;

#if ENABLE_LEGACY_INPUT_MANAGER
                try
                {
                    return raw ? Input.GetAxisRaw(name) : Input.GetAxis(name);
                }
                catch (System.ArgumentException)
                {
                    s_NotDefinedInLegacyInput.Add(name);
                    Debug.Log("[CrossPlatformInputManager] 输入轴 \"" + name +
                              "\" 未在 Input Manager 中定义，已改为纯虚拟轴（返回 0）。这不是错误，无需处理。");
                    return 0f;
                }
#else
                return 0f;
#endif
            }

            public static bool GetButton(string name)
            {
                if (string.IsNullOrEmpty(name)) return false;   // 修改：防空名

                VirtualButton button;
                if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButton;

                // 修改：已确认老输入系统里没有这个名字 → 直接 false，不再抛异常
                if (s_NotDefinedInLegacyInput.Contains(name)) return false;

#if ENABLE_LEGACY_INPUT_MANAGER
                try
                {
                    return Input.GetButton(name);
                }
                catch (System.ArgumentException)
                {
                    s_NotDefinedInLegacyInput.Add(name);
                    Debug.Log("[CrossPlatformInputManager] 按钮 \"" + name +
                              "\" 未在 Input Manager 中定义，已改为纯虚拟按钮（由 ButtonHandler 驱动）。这不是错误，无需处理。");
                    return false;
                }
#else
                return false;
#endif
            }

            public static bool GetButtonDown(string name)
            {
                if (string.IsNullOrEmpty(name)) return false;   // 修改：防空名

                VirtualButton button;
                if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButtonDown;

                if (s_NotDefinedInLegacyInput.Contains(name)) return false;

#if ENABLE_LEGACY_INPUT_MANAGER
                try
                {
                    return Input.GetButtonDown(name);
                }
                catch (System.ArgumentException)
                {
                    s_NotDefinedInLegacyInput.Add(name);
                    Debug.Log("[CrossPlatformInputManager] 按钮 \"" + name +
                              "\" 未在 Input Manager 中定义，已改为纯虚拟按钮。这不是错误，无需处理。");
                    return false;
                }
#else
                return false;
#endif
            }

            public static bool GetButtonUp(string name)
            {
                if (string.IsNullOrEmpty(name)) return false;   // 修改：防空名

                VirtualButton button;
                if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButtonUp;

                if (s_NotDefinedInLegacyInput.Contains(name)) return false;

#if ENABLE_LEGACY_INPUT_MANAGER
                try
                {
                    return Input.GetButtonUp(name);
                }
                catch (System.ArgumentException)
                {
                    s_NotDefinedInLegacyInput.Add(name);
                    Debug.Log("[CrossPlatformInputManager] 按钮 \"" + name +
                              "\" 未在 Input Manager 中定义，已改为纯虚拟按钮。这不是错误，无需处理。");
                    return false;
                }
#else
                return false;
#endif
            }

            public static Vector3 mousePosition
            {
                get
                {
#if ENABLE_LEGACY_INPUT_MANAGER
                    return Input.mousePosition;
#else
                    return Vector3.zero;
#endif
                }
            }

            // ================= 扩展：清空全部状态（切场景 / 重开一局时调用）=================
            public static void ResetAll()
            {
                s_VirtualAxes.Clear();
                s_VirtualButtons.Clear();
                s_AlwaysUseVirtual.Clear();
                s_NotDefinedInLegacyInput.Clear();   // 修改：同步清空缓存
            }
        }
    }
}
