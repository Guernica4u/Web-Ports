// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5573

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public enum EStatCategory
    {
        Offensive = 0,
        Defensive = 1,
        Movement = 2,
        Utility = 3,
        Difficulty = 4,
        Coolness = 5,
        Null = 6,
    }
}
