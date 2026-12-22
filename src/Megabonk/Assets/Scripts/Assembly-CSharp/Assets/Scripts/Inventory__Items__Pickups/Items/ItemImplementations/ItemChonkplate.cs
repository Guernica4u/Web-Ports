// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5617

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemChonkplate : ItemBase
    {
        [global::System.NonSerialized] public float overhealPerAmount; // 0x30
        [global::System.NonSerialized] public float lifestealPerAmount; // 0x34
        // RVA: 0x43DC90 VA: 0x18043DC90 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.Overheal;
                float real1 = (float)(this.amount) * this.overhealPerAmount;
                statModifier1.modification = real1;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.modifyType = EStatModifyType.Flat;
                    statModifier2.stat = EStat.Lifesteal;
                    float real2 = (float)(this.amount) * this.lifestealPerAmount;
                    statModifier2.modification = real2;
                    this.SetStat(statModifier2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43DD70 VA: 0x18043DD70
        public ItemChonkplate(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.overhealPerAmount = 0.75f;
            this.lifestealPerAmount = 0.2f;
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
        // RVA: 0x43DA90 VA: 0x18043DA90 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            string text3 = EnumUtility.EnumToReadable(EStat.Overheal);
            string text4 = text3 ?? "";
            dictionary21.Add("stat2", text4);
            string text5 = EnumUtility.EnumToReadable(EStat.Lifesteal);
            string text6 = text5 ?? "";
            dictionary21.Add("stat3", text6);
            float real1 = this.overhealPerAmount * 100.0f;
            object obj10 = (object)(real1);
            string text7 = string.Format("{0}%", obj10);
            dictionary21.Add("value1", text7);
            float real3 = this.lifestealPerAmount * 100.0f;
            object obj12 = (object)(real3);
            string text8 = string.Format("{0}%", obj12);
            dictionary21.Add("value2", text8);
            return dictionary21;
        }
    }
}
