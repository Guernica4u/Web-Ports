// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5665

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemPotSteel : ItemBase
    {
        [global::System.NonSerialized] public int weaponLevelsPerAmountMax = 10; // 0x30
        [global::System.NonSerialized] public int weaponLevelsPerAmountMin = 2; // 0x34
        [global::System.NonSerialized] public int startFalloffAtAmount = 1; // 0x38
        public int weaponLevels; // 0x3c
        // RVA: 0x462B60 VA: 0x180462B60 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.amount;
            int num2 = this.startFalloffAtAmount;
            int num3 = this.weaponLevels;
            int num4 = this.weaponLevelsPerAmountMax;
            if (num1 - num2 <= 0)
            {
                this.weaponLevels = num4 + num3;
                return;
            }
            int num5 = this.weaponLevelsPerAmountMin;
            this.weaponLevels = num3 + ((num4 - (num1 - num2) >= num5) ? num4 - (num1 - num2) : num5);
        }
        // RVA: 0x462B40 VA: 0x180462B40
        public int GetLevelsForAmount(int minPerAmount, int maxPerAmount)
        {
            int num4;
            int num1 = this.amount;
            int num2 = this.startFalloffAtAmount;
            if (num1 - num2 <= 0)
            {
                int num3 = maxPerAmount;
                num4 = num3;
            }
            else
            {
                int num5 = maxPerAmount - (num1 - num2);
                if (num5 < minPerAmount)
                {
                    num4 = minPerAmount;
                }
                else
                {
                    num4 = num5;
                }
            }
            return num4;
        }
        // RVA: 0x462B90 VA: 0x180462B90
        public ItemPotSteel(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x462940 VA: 0x180462940 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                int num1 = this.weaponLevelsPerAmountMax;
                object obj6 = (object)(num1);
                string text1 = string.Format("{0}", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    int num3 = this.weaponLevelsPerAmountMin;
                    object obj8 = (object)(num3);
                    string text2 = string.Format("{0}", obj8);
                    dictionary21.Add("value2", text2);
                    int num5 = this.startFalloffAtAmount;
                    int num6 = this.weaponLevelsPerAmountMin;
                    int num7 = this.weaponLevelsPerAmountMax;
                    int num8 = num5 - num6 + num7;
                    object obj10 = (object)(num8);
                    string text3 = string.Format("{0}", obj10);
                    dictionary21.Add("value3", text3);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj13 = dictionary21;
                        if (obj13 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            string text4 = localizedString.GetLocalizedString(objectArray1);
                            return text4;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
