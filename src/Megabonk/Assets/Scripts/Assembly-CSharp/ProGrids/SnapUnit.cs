// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5345

namespace ProGrids
{

    public enum SnapUnit
    {
        Meter = 0,
        Centimeter = 1,
        Millimeter = 2,
        Inch = 3,
        Foot = 4,
        Yard = 5,
        Parsec = 6,
    }
}
