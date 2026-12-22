// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5430

namespace Assets.Scripts.UI.InGame.Rewards
{

    public enum EEncounter
    {
        Levelup = 0,
        RandomStats = 1,
        GreedAltar = 2,
        ChestNormal = 3,
        ChestFree = 4,
        ChestEvil = 5,
        Moai = 6,
        ShadyGuy = 7,
        BalanceShrine = 8,
        Microwave = 9,
        ChestFreeCrypt = 10,
        ChestGhost = 11,
    }
}
