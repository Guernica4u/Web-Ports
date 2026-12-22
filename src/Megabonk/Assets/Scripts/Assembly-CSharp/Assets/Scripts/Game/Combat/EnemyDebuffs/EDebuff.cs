// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5770

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public enum EDebuff
    {
        Poison = 1,
        Freeze = 2,
        Burn = 4,
        Stun = 8,
        Echo = 16,
        Charm = 32,
        Bloodmark = 64,
        DebuffsWithCap = 42,
    }
}
