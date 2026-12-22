// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5575

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public enum EStatusEffect
    {
        Haste = 0,
        Rage = 1,
        Shield = 2,
        Stonks = 3,
        TimeFreeze = 4,
        Invulnerability = 5,
        Slow = 6,
        Freeze = 7,
        Bleed = 8,
        Poison = 9,
        BossPoison = 10,
    }
}
