// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5655

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemLeechingCrystal : ItemBase
    {
        [global::System.NonSerialized] public float regenAdditivePerAmount; // 0x30
        [global::System.NonSerialized] public float maxHpPerAmount; // 0x34
        public static string damageSource; // static @0x0
        // RVA: 0x45FDE0 VA: 0x18045FDE0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.MaxHealth;
                float real1 = (float)(this.amount) * this.maxHpPerAmount;
                statModifier1.modification = real1;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.stat = EStat.HealthRegen;
                    statModifier2.modifyType = EStatModifyType.Addition;
                    float real2 = (float)(this.amount) * this.regenAdditivePerAmount;
                    statModifier2.modification = real2;
                    this.SetStat(statModifier2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45FF40 VA: 0x18045FF40
        public ItemLeechingCrystal(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.regenAdditivePerAmount = -0.5f;
            this.maxHpPerAmount = 50.0f;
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
        // RVA: 0x45FC10 VA: 0x18045FC10 Slot: 13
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
            float real1 = this.maxHpPerAmount;
            object obj6 = (object)(real1);
            string text3 = string.Format("+{0}", obj6);
            dictionary21.Add("value1", text3);
            string text4 = EnumUtility.EnumToReadable(EStat.HealthRegen);
            string text5 = text4 ?? "";
            dictionary21.Add("stat2", text5);
            float real2 = this.regenAdditivePerAmount * 100.0f;
            object obj10 = (object)(real2);
            string text6 = string.Format("{0}%", obj10);
            dictionary21.Add("value2", text6);
            return dictionary21;
        }
        // RVA: 0x45FEB0 VA: 0x18045FEB0
        static ItemLeechingCrystal()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.Kevin).ToString();
            ItemLeechingCrystal.damageSource = text1;
        }
    }
}
