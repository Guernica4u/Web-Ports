// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4862

using System;
using System.Runtime.CompilerServices;

using static __RawAddr;

public partial class MeshSettings : UpdatableData
{
    public const int numSupportedLODs = 5;
    public const int numSupportedChunkSizes = 9;
    public const int numSupportedFlatshadedChunkSizes = 3;
    public static int[] supportedChunkSizes; // static @0x0
    public float meshScale; // 0x28
    public bool useFlatShading; // 0x2c
    public int chunkSizeIndex; // 0x30
    public int flatshadedChunkSizeIndex; // 0x34
    public int numVertsPerLine
    {
        // RVA: 0x50B470 VA: 0x18050B470
        get
{ global::WebPort.NotPorted.Hit("MeshSettings.get_numVertsPerLine"); return default; }
    }
    public float meshWorldSize
    {
        // RVA: 0x50B3D0 VA: 0x18050B3D0
        get
{ global::WebPort.NotPorted.Hit("MeshSettings.get_meshWorldSize"); return default; }
    }
    // RVA: 0x50B3C0 VA: 0x18050B3C0
    public MeshSettings() : base()
    {
        this.meshScale = 2.5f;
    }
    // RVA: 0x50B330 VA: 0x18050B330
    static MeshSettings()
    {
        int[] intArray1 = new int[9] { 48, 72, 96, 120, 144, 168, 192, 216, 240 };
        MeshSettings.supportedChunkSizes = intArray1;
    }
}
