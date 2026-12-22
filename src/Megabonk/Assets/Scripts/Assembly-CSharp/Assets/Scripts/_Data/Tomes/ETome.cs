// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5382

namespace Assets.Scripts._Data.Tomes
{

    public enum ETome
    {
        Damage = 0,
        Agility = 1,
        Cooldown = 2,
        Quantity = 3,
        Knockback = 4,
        Armor = 5,
        Health = 6,
        Regeneration = 7,
        Size = 8,
        ProjectileSpeed = 9,
        Duration = 10,
        Evasion = 11,
        Attraction = 12,
        Luck = 13,
        Xp = 14,
        Golden = 15,
        Precision = 16,
        Shield = 17,
        Blood = 18,
        Thorns = 19,
        Bounce = 20,
        Cursed = 21,
        Silver = 22,
        Balance = 23,
        Chaos = 24,
        Gambler = 25,
        Hoarder = 26,
    }
}
