// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5708

using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityMissing : PassiveAbility
    {
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x47B090 VA: 0x18047B090 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(9));
        }
        // RVA: 0x47B0A0 VA: 0x18047B0A0
        public PassiveAbilityMissing() : base()
        {
        }
    }
}
