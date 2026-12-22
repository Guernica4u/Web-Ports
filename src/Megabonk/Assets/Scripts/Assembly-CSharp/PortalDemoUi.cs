// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5009

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PortalDemoUi : MonoBehaviour
{
    // RVA: 0x557260 VA: 0x180557260
    public void Open()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        MyTime.Pause();
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true); return;
    }
    // RVA: 0x557220 VA: 0x180557220
    public void OnDisable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        MyTime.Unpause(); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PortalDemoUi() : base()
    {
        {} return;
    }
}
