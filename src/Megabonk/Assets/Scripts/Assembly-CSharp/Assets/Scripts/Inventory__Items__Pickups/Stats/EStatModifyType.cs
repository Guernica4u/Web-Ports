// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5574

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public enum EStatModifyType
    {
        Addition = 0,
        Multiplication = 1,
        Flat = 2,
    }
}
