// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5588

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{

    public enum EPickup
    {
        Xp = 0,
        Gold = 1,
        Health = 2,
        Nuke = 3,
        Time = 4,
        Shield = 5,
        Rage = 6,
        Haste = 7,
        Stonks = 8,
        Magnet = 9,
        Silver = 10,
    }
}
