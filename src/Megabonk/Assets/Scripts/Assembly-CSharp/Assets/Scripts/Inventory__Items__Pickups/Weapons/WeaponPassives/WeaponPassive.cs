// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5558

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{

    public abstract partial class WeaponPassive
    {
        public Dictionary<EStat, StatModifiersContainer> statModifiers; // 0x10
        [global::System.NonSerialized] public WeaponBase weaponBase; // 0x18
        // RVA: 0x434050 VA: 0x180434050
        public WeaponPassive(WeaponBase weaponBase) : base()
        {
            Dictionary<EStat, StatModifiersContainer> dictionary21 = new Dictionary<EStat, StatModifiersContainer>();
            this.statModifiers = dictionary21;
            this.weaponBase = weaponBase;
        }
        // RVA: 0x433F20 VA: 0x180433F20
        public void SetStat(StatModifier statModifier)
        {
            object obj9;
            if (statModifier != null)
            {
                goto L_18043403c;
            }
            L_18043403b:
            throw new NullReferenceException();
            L_18043403c:
            if (this.statModifiers == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.statModifiers.ContainsKey(statModifier.stat)))
            {
                EStat eStat1 = statModifier.stat;
                Dictionary<EStat, StatModifiersContainer> dictionary21 = this.statModifiers;
                StatModifiersContainer statModifiersContainer1 = new StatModifiersContainer();
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add(eStat1, statModifiersContainer1);
            }
            if (this.statModifiers == null)
            {
                throw new NullReferenceException();
            }
            var obj13 = this.statModifiers[statModifier.stat];
            if (obj13 == null)
            {
                throw new NullReferenceException();
            }
            obj13.SetModifier(statModifier);
            if (this.weaponBase == null)
            {
                throw new NullReferenceException();
            }
            this.weaponBase.UpdateStat(statModifier.stat); return;
        }
        public abstract void Init();
        public abstract void Cleanup();
    }
}
