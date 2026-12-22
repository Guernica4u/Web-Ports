// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4864

using System;
using UnityEngine;

public partial class TerrainData : UpdateableData
{
    public float uniformScale; // 0x28
    public bool useFalloff; // 0x2c
    public float heightMultiplier; // 0x30
    public AnimationCurve heightCurve; // 0x38
    public float minHeight
    {
        // RVA: 0x5106B0 VA: 0x1805106B0
        get
        {
            if (this.heightCurve == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.uniformScale;
            float real2 = this.heightMultiplier;
            float real3 = this.heightCurve.Evaluate(0f);
            return real3 * (real2 * real1);
        }
    }
    public float maxHeight
    {
        // RVA: 0x510650 VA: 0x180510650
        get
        {
            if (this.heightCurve == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.uniformScale;
            float real2 = this.heightMultiplier;
            float real3 = this.heightCurve.Evaluate(1.0f);
            return real3 * (real2 * real1);
        }
    }
    // RVA: 0x50B3C0 VA: 0x18050B3C0
    public TerrainData() : base()
    {
        this.uniformScale = 2.5f;
    }
}
