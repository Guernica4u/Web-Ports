// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5384

namespace Assets.Scripts._Data.Progression
{

    public enum EAchievementDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
        Cooked = 3,
    }
}
