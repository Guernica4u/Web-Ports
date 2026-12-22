// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5586

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class TemporaryStat
    {
        public StatModifier modifier; // 0x10
        public float expirationTime; // 0x18
        // RVA: 0x401450 VA: 0x180401450
        public TemporaryStat(StatModifier modifier, float expirationTime) : base()
        {
            this.modifier = modifier;
            this.expirationTime = expirationTime;
        }
    }
}
