// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5454

namespace Assets.Scripts.Tools
{

    public enum EPotatoFlags
    {
        None = 0,
        Collision = 1,
        Kills = 2,
        Gold = 4,
        Hp = 8,
        Damage = 16,
        KillsPerMinute = 32,
        HpTamper = 64,
    }
}
