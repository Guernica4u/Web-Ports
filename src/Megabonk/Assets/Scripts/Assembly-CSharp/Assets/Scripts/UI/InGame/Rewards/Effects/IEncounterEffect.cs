// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5435

namespace Assets.Scripts.UI.InGame.Rewards.Effects
{

    public partial interface IEncounterEffect
    {
        string GetDescription();
        void ApplyEffect();
    }
}
