// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4900

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ResetTrail : MonoBehaviour
{
    public TrailRenderer trailRenderer; // 0x20
    // RVA: 0x522600 VA: 0x180522600
    public void OnDisable()
    {
        TrailRenderer trailRenderer1 = this.trailRenderer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (trailRenderer1 == null)
        {
            return;
        }
        if (this.trailRenderer == null)
        {
            throw new NullReferenceException();
        }
        this.trailRenderer.Clear();
    }
    // RVA: 0x522680 VA: 0x180522680
    public void OnValidate()
    {
        TrailRenderer trailRenderer1 = this.trailRenderer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (trailRenderer1 == null)
        {
            TrailRenderer trailRenderer2 = (((Component)this)).GetComponent<TrailRenderer>();
            this.trailRenderer = trailRenderer2;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ResetTrail() : base()
    {
        {} return;
    }
}
