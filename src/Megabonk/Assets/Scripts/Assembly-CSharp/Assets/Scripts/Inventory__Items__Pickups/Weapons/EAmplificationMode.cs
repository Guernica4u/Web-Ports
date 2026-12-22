// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5549

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public enum EAmplificationMode
    {
        Bounce = 0,
        Pierce = 1,
        ShieldStack = 2,
    }
}
