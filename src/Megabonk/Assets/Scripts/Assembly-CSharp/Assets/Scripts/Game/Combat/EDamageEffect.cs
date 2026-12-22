// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5750

namespace Assets.Scripts.Game.Combat
{

    public enum EDamageEffect
    {
        None = 0,
        Bonk = 1,
        Megacrit = 2,
        Poison = 3,
        Lightning = 4,
        Fire = 5,
        Execute = 6,
        Cursed = 7,
        Echo = 8,
        Bloodmark = 9,
    }
}
