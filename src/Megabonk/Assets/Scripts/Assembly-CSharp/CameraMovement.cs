// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5226

using MilkShake;
using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CameraMovement : MonoBehaviour
{
    public Shaker shaker; // 0x20
    public ShakePreset preset; // 0x28
    // RVA: 0x37FDC0 VA: 0x18037FDC0
    public void Start()
    {
        if (this.shaker == null)
        {
            throw new NullReferenceException();
        }
        this.shaker.Shake(this.preset, 0); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CameraMovement() : base()
    {
        {} return;
    }
}
