// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5344

namespace ProGrids
{

    public enum Axis
    {
        None = 0,
        X = 1,
        Y = 2,
        Z = 4,
        NegX = 8,
        NegY = 22,
        NegZ = 50,
    }
}
