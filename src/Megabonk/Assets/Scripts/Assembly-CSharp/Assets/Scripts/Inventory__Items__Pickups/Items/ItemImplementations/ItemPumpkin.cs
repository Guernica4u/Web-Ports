// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5666

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemPumpkin : ItemBase
    {
        [global::System.NonSerialized] public int extraPotsPerAmount = 8; // 0x30
        [global::System.NonSerialized] public float rewardMultiplierPerAmount; // 0x34
        // RVA: 0x462D90 VA: 0x180462D90
        public float GetRewardMultiplier()
        {
            return (float)(this.amount) * this.rewardMultiplierPerAmount + 1.0f;
        }
        // RVA: 0x439050 VA: 0x180439050
        public int GetExtraPotsSmall()
        {
            int num1 = this.extraPotsPerAmount;
            int num2 = this.amount;
            return num1 * num2;
        }
        // RVA: 0x462D70 VA: 0x180462D70
        public int GetExtraPotsBig()
        {
            int num1 = this.extraPotsPerAmount;
            int num2 = this.amount;
            return Mathf.RoundToInt((float)(num1 * num2) * 0.25f); /* tail */
        }
        // RVA: 0x462DB0 VA: 0x180462DB0
        public ItemPumpkin(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.rewardMultiplierPerAmount = 0.18f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void OnInitOrAmountChanged()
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
        // RVA: 0x462BB0 VA: 0x180462BB0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                int num1 = this.extraPotsPerAmount;
                object obj6 = (object)(num1);
                string text1 = string.Format("+{0}", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value", text1);
                    float real1 = this.rewardMultiplierPerAmount * 100.0f;
                    object obj8 = (object)(real1);
                    string text2 = string.Format("{0}%", obj8);
                    dictionary21.Add("value2", text2);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj11 = dictionary21;
                        if (obj11 == null)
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
                            string text3 = localizedString.GetLocalizedString(objectArray1);
                            return text3;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
