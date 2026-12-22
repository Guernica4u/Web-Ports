// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4888

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DisableObject : MonoBehaviour
{
    public float time; // 0x20
    // RVA: 0x517550 VA: 0x180517550
    public void Start()
    {
        this.Invoke("DestroySelf", this.time); return;
    }
    // RVA: 0x351150 VA: 0x180351150
    public void DestroySelf()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DisableObject() : base()
    {
        {} return;
    }
}
