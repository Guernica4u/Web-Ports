// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4658

using UnityEngine;

using static __SharedBodyStubs;

public partial class DisableFogForCamera : MonoBehaviour
{
    [global::System.NonSerialized] public bool originalFogState; // 0x20
    // RVA: 0x354A00 VA: 0x180354A00
    public void OnPreRender()
    {
        bool flag1 = RenderSettings.fog;
        this.originalFogState = flag1;
        RenderSettings.fog = false; return;
    }
    // RVA: 0x3549F0 VA: 0x1803549F0
    public void OnPostRender()
    {
        bool flag1 = this.originalFogState;
        RenderSettings.fog = flag1; return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DisableFogForCamera() : base()
    {
        {} return;
    }
}
