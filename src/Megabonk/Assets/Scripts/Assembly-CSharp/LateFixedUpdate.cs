// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4842

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class LateFixedUpdate : MonoBehaviour
{
    public static Action A_LateUpdate; // static @0x0
    // RVA: 0x508360 VA: 0x180508360
    public void FixedUpdate()
    {
        unsafe
        {
            Action action1 = LateFixedUpdate.A_LateUpdate;
            if (action1 == null)
            {
                return;
            }
            action1.Invoke();
            return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LateFixedUpdate() : base()
    {
        {} return;
    }
}
