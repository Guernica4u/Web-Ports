// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4803

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AttackEndFx : MonoBehaviour
{
    public ParticleSystem ps; // 0x20
    // RVA: 0x4DA910 VA: 0x1804DA910
    public void OnEnable()
    {
        if (this.ps == null)
        {
            throw new NullReferenceException();
        }
        this.ps.Play(); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AttackEndFx() : base()
    {
        {} return;
    }
}
