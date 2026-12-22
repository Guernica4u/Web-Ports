// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5691

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public enum EChest
    {
        Normal = 0,
        Corrupt = 1,
        Free = 2,
        FreeCrypt = 3,
        Ghost = 4,
    }
}
