// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5607

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBeer : ItemBase
    {
        [global::System.NonSerialized] public float damagePerStack; // 0x30
        [global::System.NonSerialized] public float maxHealthPerStack; // 0x34
        // RVA: 0x439860 VA: 0x180439860 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.DamageMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                float real1 = (float)(this.amount) * this.damagePerStack;
                statModifier1.modification = real1;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.stat = EStat.MaxHealth;
                    statModifier2.modifyType = EStatModifyType.Addition;
                    float real2 = (float)(this.amount) * this.maxHealthPerStack;
                    statModifier2.modification = real2;
                    this.SetStat(statModifier2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x439930 VA: 0x180439930
        public ItemBeer(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerStack = 0.2f;
            this.maxHealthPerStack = -0.05f;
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
        // RVA: 0x439690 VA: 0x180439690 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.damagePerStack * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("+{0}%", obj6);
            dictionary21.Add("value1", text3);
            string text4 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text5 = text4 ?? "";
            dictionary21.Add("stat2", text5);
            float real3 = this.maxHealthPerStack * 100.0f;
            object obj10 = (object)(real3);
            string text6 = string.Format("{0}%", obj10);
            dictionary21.Add("value2", text6);
            return dictionary21;
        }
    }
}
