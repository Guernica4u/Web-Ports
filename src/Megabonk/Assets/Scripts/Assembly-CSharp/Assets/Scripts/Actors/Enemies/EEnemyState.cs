// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5795

namespace Assets.Scripts.Actors.Enemies
{

    public enum EEnemyState
    {
        Default = 0,
        Teleporting = 1,
        Idle = 2,
        FollowTarget = 3,
    }
}
