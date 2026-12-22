// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5600

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public partial class StatModifiersContainer
    {
        [global::System.NonSerialized] public Dictionary<EStatModifyType, StatModifier> statContainers; // 0x10
        // RVA: 0x44D7A0 VA: 0x18044D7A0
        public void SetModifier(StatModifier statModifier)
        {
            if (statModifier != null)
            {
                if (this.statContainers == null)
                {
                    var obj3 = this.statContainers;
                }
                else
                {
                    this.statContainers[statModifier.modifyType] = statModifier; return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x44D750 VA: 0x18044D750
        public IEnumerable<StatModifier> GetModifiers()
        {
            if (this.statContainers == null)
            {
                throw new NullReferenceException();
            }
            return (IEnumerable<StatModifier>)(this.statContainers.Values);
        }
        // RVA: 0x44D800 VA: 0x18044D800
        public StatModifiersContainer() : base()
        {
            Dictionary<EStatModifyType, StatModifier> dictionary21 = new Dictionary<EStatModifyType, StatModifier>();
            this.statContainers = dictionary21;
        }
    }
}
