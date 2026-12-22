// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5428

namespace Assets.Scripts.UI.InGame.Levelup
{

    public enum ERewardWindowType
    {
        Levelup = 0,
        ChargeShrine = 1,
    }
}
