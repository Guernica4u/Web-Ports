// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5794

namespace Assets.Scripts.Actors.Enemies
{

    public enum EEnemyFlag
    {
        None = 0,
        Elite = 1,
        Boss = 2,
        StageBoss = 4,
        Challenge = 8,
        SummonerMiniboss = 16,
        FinalBoss = 32,
        AnyBoss = 54,
    }
}
