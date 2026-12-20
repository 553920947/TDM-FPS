// ============================================================================
//  CrossPlatformInputManager.cs  （单文件兼容实现）
//  命名空间与公开 API 与 Standard Assets 2018.4 中的
//  CrossPlatformInput/Scripts/CrossPlatformInputManager.cs 一致，
//  供 ButtonHandler / AxisTouchButton / MobileSingleStickControl 等老脚本直接调用。
//  放置：与 ButtonHandler.cs 同一目录
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets.CrossPlatformInput
{
    public class ButtonHandler : MonoBehaviour
    {
        // ==================== 虚拟轴 ====================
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

        // ==================== 虚拟按钮 ====================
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

            // 原版语义：按下后的"下一帧"GetButtonDown 才为 true，这里保持一致
            public bool GetButtonDown { get { return m_LastPressedFrame - Time.frameCount == -1; } }
            public bool GetButtonUp { get { return m_ReleasedFrame == Time.frameCount - 1; } }
        }

        // ==================== 注册表 ====================
        static readonly Dictionary<string, VirtualAxis> s_VirtualAxes = new Dictionary<string, VirtualAxis>();
        static readonly Dictionary<string, VirtualButton> s_VirtualButtons = new Dictionary<string, VirtualButton>();
        static readonly List<string> s_AlwaysUseVirtual = new List<string>();

        public static bool AxisExists(string name) { return s_VirtualAxes.ContainsKey(name); }
        public static bool ButtonExists(string name) { return s_VirtualButtons.ContainsKey(name); }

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

        // ==================== 写入（ButtonHandler 调的就是这 5 个）====================
        public static void SetAxisPositive(string name)
        {
            if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
            s_VirtualAxes[name].Update(1f);
        }

        public static void SetAxisNegative(string name)
        {
            if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
            s_VirtualAxes[name].Update(-1f);
        }

        public static void SetAxisZero(string name)
        {
            if (!s_VirtualAxes.ContainsKey(name)) CreateVirtualAxis(name, false);
            s_VirtualAxes[name].Update(0f);
        }

        public static void SetButtonDown(string name)
        {
            if (!s_VirtualButtons.ContainsKey(name)) CreateVirtualButton(name, true);
            s_VirtualButtons[name].Pressed();
        }

        public static void SetButtonUp(string name)
        {
            if (!s_VirtualButtons.ContainsKey(name)) CreateVirtualButton(name, true);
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

        // ==================== 读取 ====================
        public static float GetAxis(string name) { return GetAxisInternal(name, false); }
        public static float GetAxisRaw(string name) { return GetAxisInternal(name, true); }

        static float GetAxisInternal(string name, bool raw)
        {
            // 虚拟轴优先（手机端摇杆、按钮都走这里）
            VirtualAxis axis;
            if (s_VirtualAxes.TryGetValue(name, out axis))
            {
                return raw ? axis.GetValueRaw : axis.GetValue;
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            return raw ? Input.GetAxisRaw(name) : Input.GetAxis(name);
#else
            return 0f;
#endif
        }

        public static bool GetButton(string name)
        {
            VirtualButton button;
            if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButton;

#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetButton(name);
#else
            return false;
#endif
        }

        public static bool GetButtonDown(string name)
        {
            VirtualButton button;
            if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButtonDown;

#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetButtonDown(name);
#else
            return false;
#endif
        }

        public static bool GetButtonUp(string name)
        {
            VirtualButton button;
            if (s_VirtualButtons.TryGetValue(name, out button)) return button.GetButtonUp;

#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetButtonUp(name);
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
    }
}
