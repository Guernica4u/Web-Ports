// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5696

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive
{

    public abstract partial class PassiveAbility
    {
        public Dictionary<EStat, StatModifiersContainer> statModifiers; // 0x10
        public static Action<EStat> A_StatModified; // static @0x0
        // RVA: 0x4807F0 VA: 0x1804807F0
        public void SetStat(StatModifier statModifier)
        {
            unsafe
            {
                object obj9;
                if (statModifier != null)
                {
                    goto L_180480929;
                }
                L_180480928:
                throw new NullReferenceException();
                L_180480929:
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
                Action<EStat> action11 = PassiveAbility.A_StatModified;
                if (action11 != null)
                {
                    action11.Invoke(statModifier.stat);
                }
                return;
            }
        }
        public abstract void Init();
        public abstract void Cleanup();
        public abstract void Tick();
        public abstract EPassive GetPassiveType();
        // RVA: 0x479650 VA: 0x180479650 Slot: 8
        public virtual string GetDescription(LocalizedString localizedString)
        {
            if (localizedString == null)
            {
                throw new NullReferenceException();
            }
            return localizedString.GetLocalizedString(); /* tail */
        }
        // RVA: 0x480930 VA: 0x180480930
        public PassiveAbility() : base()
        {
            Dictionary<EStat, StatModifiersContainer> dictionary21 = new Dictionary<EStat, StatModifiersContainer>();
            this.statModifiers = dictionary21;
        }
    }
}
