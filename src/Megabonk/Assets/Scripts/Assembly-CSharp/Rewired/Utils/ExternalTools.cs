using System.Collections;
using System.Text;
using TMPro;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5243

using Rewired;
using Rewired.Internal;
using Rewired.Utils.Interfaces;

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

using static __RawAddr;

namespace Rewired.Utils
{

    public partial class ExternalTools : IExternalTools
    {
        public static Func<object> _getPlatformInitializerDelegate; // static @0x0
        [global::System.NonSerialized] public bool _isEditorPaused; // 0x10
        [global::System.NonSerialized] public Action<bool> _EditorPausedStateChangedEvent; // 0x18
        [global::System.NonSerialized] public Action<uint, bool> __field_XboxOneInput_OnGamepadStateChange; // 0x20
        public static Func<object> getPlatformInitializerDelegate
        {
            // RVA: 0x3848A0 VA: 0x1803848A0
            get
            {
                return ExternalTools._getPlatformInitializerDelegate;
            }
            // RVA: 0x384A50 VA: 0x180384A50
            set
            {
                ExternalTools._getPlatformInitializerDelegate = value;
            }
        }
        public bool isEditorPaused
        {
            // RVA: 0x3848E0 VA: 0x1803848E0
            get
            {
                return this._isEditorPaused;
            }
        }
        public bool UnityInput_IsTouchPressureSupported
        {
            // RVA: 0x384890 VA: 0x180384890
            get
            {
                return UnityEngine.Input.touchPressureSupported; /* tail */
            }
        }
        public event Action<bool> EditorPausedStateChangedEvent
        {
            // RVA: 0x384730 VA: 0x180384730
            add
            {
                Delegate delegate1 = Delegate.Combine(this._EditorPausedStateChangedEvent, value);
                if (delegate1 != null)
                {
                    Action<bool> action11 = delegate1 as Action<bool>;
                    if (action11 == null)
                    {
                        throw new InvalidCastException();
                    }
                    this._EditorPausedStateChangedEvent = action11;
                    Action<bool> action12 = delegate1 as Action<bool>;
                    if (action12 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    this._EditorPausedStateChangedEvent = null;
                }
            }
            // RVA: 0x3848F0 VA: 0x1803848F0
            remove
            {
                Delegate delegate1 = Delegate.Remove(this._EditorPausedStateChangedEvent, value);
                if (delegate1 != null)
                {
                    Action<bool> action11 = delegate1 as Action<bool>;
                    if (action11 == null)
                    {
                        throw new InvalidCastException();
                    }
                    this._EditorPausedStateChangedEvent = action11;
                    Action<bool> action12 = delegate1 as Action<bool>;
                    if (action12 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    this._EditorPausedStateChangedEvent = null;
                }
            }
        }
        public event Action<uint, bool> XboxOneInput_OnGamepadStateChange
        {
            // RVA: 0x3847E0 VA: 0x1803847E0
            add
{ global::WebPort.NotPorted.Hit("Rewired.Utils.ExternalTools.add_XboxOneInput_OnGamepadStateChange"); }
            // RVA: 0x3849A0 VA: 0x1803849A0
            remove
{ global::WebPort.NotPorted.Hit("Rewired.Utils.ExternalTools.remove_XboxOneInput_OnGamepadStateChange"); }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ExternalTools() : base()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public void Destroy()
        {
        }
        // RVA: 0x384480 VA: 0x180384480 Slot: 8
        public object GetPlatformInitializer()
{ global::WebPort.NotPorted.Hit("Rewired.Utils.ExternalTools.GetPlatformInitializer()"); return default; }
        // RVA: 0x384460 VA: 0x180384460 Slot: 9
        public string GetFocusedEditorWindowTitle()
        {
            return string.Empty;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public bool IsEditorSceneViewFocused()
        {
            return false;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public bool LinuxInput_IsJoystickPreconfigured(string name)
        {
            return false;
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 12
        public int XboxOneInput_GetUserIdForGamepad(uint id)
        {
            return 0;
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 13
        public ulong XboxOneInput_GetControllerId(uint unityJoystickId)
        {
            return unchecked((ulong)(0L));
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 16
        public bool XboxOneInput_IsGamepadActive(uint unityJoystickId)
        {
            return false;
        }
        // RVA: 0x384460 VA: 0x180384460 Slot: 17
        public string XboxOneInput_GetControllerType(ulong xboxControllerId)
        {
            return string.Empty;
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 18
        public uint XboxOneInput_GetJoystickId(ulong xboxControllerId)
        {
            return unchecked((uint)(0));
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 19
        public void XboxOne_Gamepad_UpdatePlugin()
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 20
        public bool XboxOne_Gamepad_SetGamepadVibration(ulong xboxOneJoystickId, float leftMotor, float rightMotor, float leftTriggerLevel, float rightTriggerLevel)
        {
            return false;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 21
        public void XboxOne_Gamepad_PulseVibrateMotor(ulong xboxOneJoystickId, int motorInt, float startLevel, float endLevel, ulong durationMS)
        {
        }
        // RVA: 0x3843B0 VA: 0x1803843B0 Slot: 22
        public void GetDeviceVIDPIDs(out List<int> vids, out List<int> pids)
        {
            List<int> list11 = new List<int>();
            vids = list11;
            List<int> list12 = new List<int>();
            pids = list12;
        }
        // RVA: 0x384280 VA: 0x180384280 Slot: 23
        public int GetAndroidAPILevel()
        {
            return -1;
        }
        // RVA: 0x3846F0 VA: 0x1803846F0 Slot: 24
        public void WindowsStandalone_ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize)
        {
            uint num1 = rawInputDataSize;
            rawInputDataSize = 0;
            IntPtr num2 = rawInputData;
            rawInputData = ((global::System.IntPtr)(num1));
            UnityEngine.Windows.Input.ForwardRawInput(rawInputHeaderIndices, rawInputDataIndices, indicesCount, num2, num1); return;
        }
        // RVA: 0x3844B0 VA: 0x1803844B0 Slot: 25
        public bool UnityUI_Graphic_GetRaycastTarget(object graphic)
        {
            UnityEngine.UI.Graphic g = graphic as UnityEngine.UI.Graphic;
            if (g == null) return false;
            return g.raycastTarget;
        }
        // RVA: 0x3845D0 VA: 0x1803845D0 Slot: 26
        public void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value)
        {
            UnityEngine.UI.Graphic g = graphic as UnityEngine.UI.Graphic;
            if (g == null) return;
            g.raycastTarget = value;
        }
        // RVA: 0x3844A0 VA: 0x1803844A0 Slot: 28
        public float UnityInput_GetTouchPressure(ref Touch touch)
        {
            return touch.pressure; /* tail */
        }
        // RVA: 0x384490 VA: 0x180384490 Slot: 29
        public float UnityInput_GetTouchMaximumPossiblePressure(ref Touch touch)
        {
            return touch.maximumPossiblePressure; /* tail */
        }
        // RVA: 0x384210 VA: 0x180384210 Slot: 30
        public IControllerTemplate CreateControllerTemplate(Guid typeGuid, object payload)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ControllerTemplateFactory).TypeHandle);
            Guid guid1 = typeGuid;
            IControllerTemplate controllerTemplate1 = ControllerTemplateFactory.Create(guid1, payload);
            return controllerTemplate1;
        }
        // RVA: 0x384320 VA: 0x180384320 Slot: 31
        public Type[] GetControllerTemplateTypes()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ControllerTemplateFactory).TypeHandle);
            return ControllerTemplateFactory._defaultTemplateTypes;
        }
        // RVA: 0x384290 VA: 0x180384290 Slot: 32
        public Type[] GetControllerTemplateInterfaceTypes()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ControllerTemplateFactory).TypeHandle);
            return ControllerTemplateFactory._defaultTemplateInterfaceTypes;
        }
    }
}
