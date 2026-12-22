// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5792

namespace Assets.Scripts.Actors
{

    public enum DcFlags
    {
        None = 0,
        BypassEvade = 1,
        BossDamage = 2,
        BypassAegis = 4,
        FinalBossDamage = 8,
        IgnoreArmor = 16,
        BypassAll = 5,
    }
}
