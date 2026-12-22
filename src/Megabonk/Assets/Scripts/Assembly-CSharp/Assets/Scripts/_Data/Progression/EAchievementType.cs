// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5385

namespace Assets.Scripts._Data.Progression
{

    public enum EAchievementType
    {
        General = 0,
        Characters = 1,
        Weapons = 2,
        Challenges = 3,
        Items = 4,
        Tomes = 5,
        Skins = 6,
        Hats = 7,
    }
}
