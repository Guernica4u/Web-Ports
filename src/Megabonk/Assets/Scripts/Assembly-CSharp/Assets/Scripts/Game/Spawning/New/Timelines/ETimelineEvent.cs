// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5733

namespace Assets.Scripts.Game.Spawning.New.Timelines
{

    public enum ETimelineEvent
    {
        EAddEnemyCard = 0,
        EMiniBoss = 1,
        ESwarm = 2,
    }
}
