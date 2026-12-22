// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5191

using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PixelRuler : MonoBehaviour
{
    public Color boxColor; // 0x20
    // RVA: 0x38D0A0 VA: 0x18038D0A0
    public PixelRuler() : base()
    {
        unsafe
        {
            { this.boxColor.r = 1f; this.boxColor.g = default; }
            this.boxColor.b = 0.0f;
            this.boxColor.a = 1.0f;
            {} return;
        }
    }
}
