// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5380

namespace Assets.Scripts._Data
{

    public enum ESkinType
    {
        Default = 0,
        Kills = 1,
        FinalBoss = 3,
        Speedrun = 2,
        Gold = 4,
        Extra1 = 5,
        Extra2 = 6,
        Extra3 = 7,
        Extra4 = 8,
        Extra5 = 9,
        Extra6 = 10,
        Crypt = 11,
        Custom1 = 12,
    }
}
