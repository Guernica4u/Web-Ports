// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5727

namespace Assets.Scripts.Game.Spawning
{

    public enum EWaveType
    {
        Normal = 0,
        Swarm = 1,
        Boss = 2,
        FinalSwarm = 3,
    }
}
