// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5678

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemSpikyShield : ItemBase
    {
        [global::System.NonSerialized] public float armorPerAmount; // 0x30
        [global::System.NonSerialized] public float retaliationPerArmorPerAmount; // 0x34
        [global::System.NonSerialized] public float lastStoredArmor; // 0x38
        [global::System.NonSerialized] public float nextUpdateTime; // 0x3c
        // RVA: 0x4678B0 VA: 0x1804678B0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Armor;
            float real1 = (float)(this.amount) * this.armorPerAmount;
            statModifier1.modification = real1;
            this.SetStat(statModifier1);
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.nextUpdateTime = MyTime.time + 1.0f;
        }
        // RVA: 0x467AC0 VA: 0x180467AC0
        public void UpdateRetaliation()
        {
            float real1 = PlayerStats.GetStatRaw(EStat.Armor);
            if (!(float.IsNaN(this.lastStoredArmor) || float.IsNaN(real1)))
            {
                if (this.lastStoredArmor == real1 || float.IsNaN(this.lastStoredArmor) || float.IsNaN(real1))
                {
                    float real2 = this.lastStoredArmor;
                    return;
                }
            }
            float real3 = (float)(this.amount) * this.retaliationPerArmorPerAmount;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Thorns;
            statModifier1.modification = real3 * real1;
            this.SetStat(statModifier1);
            this.lastStoredArmor = real1;
        }
        // RVA: 0x467980 VA: 0x180467980 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            float real2 = MyTime.time + 1.0f;
            this.nextUpdateTime = real2;
            float real3 = PlayerStats.GetStatRaw(EStat.Armor);
            if (float.IsNaN(this.lastStoredArmor) || float.IsNaN(real3))
            {
                float real4 = (float)(this.amount) * this.retaliationPerArmorPerAmount;
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.Thorns;
                statModifier1.modification = real4 * real3;
                this.SetStat(statModifier1);
                this.lastStoredArmor = real3;
            }
            else if ((this.lastStoredArmor == real3 || float.IsNaN(this.lastStoredArmor) || float.IsNaN(real3)))
            {
                float real5 = this.lastStoredArmor;
            }
            else
            {
                float real6 = (float)(this.amount) * this.retaliationPerArmorPerAmount;
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier2.modifyType = EStatModifyType.Flat;
                statModifier2.stat = EStat.Thorns;
                statModifier2.modification = real6 * real3;
                this.SetStat(statModifier2);
                this.lastStoredArmor = real3;
            }
        }
        // RVA: 0x467B80 VA: 0x180467B80
        public ItemSpikyShield(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.armorPerAmount = 0.1f;
            this.retaliationPerArmorPerAmount = 200.0f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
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
        // RVA: 0x4676A0 VA: 0x1804676A0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.Thorns);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            string text3 = EnumUtility.EnumToReadable(EStat.Armor);
            string text4 = text3 ?? "";
            dictionary21.Add("stat2", text4);
            float real1 = this.retaliationPerArmorPerAmount / 100.0f;
            object obj8 = (object)(real1);
            string text5 = string.Format("+{0}", obj8);
            dictionary21.Add("value1", text5);
            dictionary21.Add("value2", "1%");
            float real3 = this.armorPerAmount * 100.0f;
            object obj10 = (object)(real3);
            string text6 = string.Format("{0}%", obj10);
            dictionary21.Add("value3", text6);
            return dictionary21;
        }
    }
}
