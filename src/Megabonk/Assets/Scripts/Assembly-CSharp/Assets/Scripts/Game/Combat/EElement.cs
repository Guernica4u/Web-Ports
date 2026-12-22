// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5751

namespace Assets.Scripts.Game.Combat
{

    public enum EElement
    {
        Neutral = 0,
        Lightning = 1,
        Ice = 2,
        Fire = 3,
        Bleed = 4,
    }
}
