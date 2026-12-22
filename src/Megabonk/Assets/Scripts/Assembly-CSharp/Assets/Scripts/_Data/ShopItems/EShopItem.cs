// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5383

namespace Assets.Scripts._Data.ShopItems
{

    public enum EShopItem
    {
        Refresh = 0,
        Skip = 1,
        Banish = 2,
        Weapons = 3,
        Tomes = 4,
        Gold = 5,
        Silver = 6,
        Boombox = 7,
        Toggler = 8,
    }
}
