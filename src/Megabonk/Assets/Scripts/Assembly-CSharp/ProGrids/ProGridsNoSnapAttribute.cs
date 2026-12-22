// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5347

using System;

namespace ProGrids
{

    public partial class ProGridsNoSnapAttribute : Attribute
    {
        // RVA: 0x334360 VA: 0x180334360
        public ProGridsNoSnapAttribute() : base()
        {
        }
    }
}
