// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4930

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class VersionNumber : MonoBehaviour
{
    public TextMeshProUGUI t_version; // 0x20
    // RVA: 0x52DF70 VA: 0x18052DF70
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        Action action1 = SteamManager.A_Initialized;
        Action action2 = new Action(this.Refresh);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SteamManager.A_Initialized = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamManager.A_Initialized = null;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_version;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        string text1 = Application.version;
        string text2 = string.Concat("version ", text1);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text2;
    }
    // RVA: 0x52DDA0 VA: 0x18052DDA0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        Action action1 = SteamManager.A_Initialized;
        Action action2 = new Action(this.Refresh);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SteamManager.A_Initialized = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamManager.A_Initialized = null;
        }
    }
    // RVA: 0x52DEE0 VA: 0x18052DEE0
    public void Refresh()
    {
        TextMeshProUGUI textMeshProUgui1 = this.t_version;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        string text1 = Application.version;
        string text2 = string.Concat("version ", text1);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text2;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public VersionNumber() : base()
    {
        {} return;
    }
}
