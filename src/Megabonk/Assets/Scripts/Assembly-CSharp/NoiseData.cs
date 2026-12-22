// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4863

using UnityEngine;

public partial class NoiseData : UpdateableData
{
    public float noiseScale; // 0x28
    public int octaves; // 0x2c
    public float persistance; // 0x30
    public float lacunarity; // 0x34
    public float blend; // 0x38
    public float blendStrength; // 0x3c
    public int seed; // 0x40
    public Vector2 offset; // 0x44
    // RVA: 0x3804B0 VA: 0x1803804B0
    public NoiseData() : base()
    {
    }
}
