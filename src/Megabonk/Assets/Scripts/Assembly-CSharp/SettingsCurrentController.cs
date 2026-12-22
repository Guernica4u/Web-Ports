// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5134

using Assets.Scripts.UI.Localization;
using Rewired;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class SettingsCurrentController : MonoBehaviour
{
    public TextMeshProUGUI t_controller; // 0x20
    // RVA: 0x372C40 VA: 0x180372C40
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        Action<Controller> action11 = MyInputManager.A_SetCurrentController;
        Action<Controller> action12 = new Action<Controller>(this.OnControllerChange);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<Controller> action13 = delegate1 as Action<Controller>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyInputManager.A_SetCurrentController = action13;
            Action<Controller> action14 = delegate1 as Action<Controller>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyInputManager.A_SetCurrentController = null;
        }
    }
    // RVA: 0x372DA0 VA: 0x180372DA0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        Action<Controller> action11 = MyInputManager.A_SetCurrentController;
        Action<Controller> action12 = new Action<Controller>(this.OnControllerChange);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Controller> action13 = delegate1 as Action<Controller>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyInputManager.A_SetCurrentController = action13;
            Action<Controller> action14 = delegate1 as Action<Controller>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyInputManager.A_SetCurrentController = null;
        }
    }
    // RVA: 0x372D90 VA: 0x180372D90
    public void OnControllerChange(Controller c)
    {
        this.Refresh(); return;
    }
    // RVA: 0x372D90 VA: 0x180372D90
    public void OnEnable()
    {
        this.Refresh(); return;
    }
    // RVA: 0x372EF0 VA: 0x180372EF0
    public void Refresh()
    {
        TextMeshProUGUI textMeshProUgui2;
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (MyInputManager.__field_currentController == null)
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_controller;
            string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "NONE");
            textMeshProUgui2 = textMeshProUgui1;
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui2.text = text1;
                return;
            }
        }
        else
        {
            TextMeshProUGUI obj5;
            if (1 != 0)
            {
                obj5 = this.t_controller;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui3 = this.t_controller;
                obj5 = textMeshProUgui3;
            }
            Controller controller1 = MyInputManager.__field_currentController;
            if (controller1 != null)
            {
                string text2 = controller1.name;
                textMeshProUgui2 = obj5;
                if (obj5 != null)
                {
                    textMeshProUgui2.text = text2;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SettingsCurrentController() : base()
    {
        {} return;
    }
}
