// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5606

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBeefyRing : ItemBase
    {
        [global::System.NonSerialized] public int maxHpPerStack = 10; // 0x30
        [global::System.NonSerialized] public float powerPerHpPerAmount; // 0x34
        [global::System.NonSerialized] public int lastStoredMaxHp; // 0x38
        [global::System.NonSerialized] public float nextUpdateTime; // 0x3c
        // RVA: 0x439320 VA: 0x180439320 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.MaxHealth;
            int num1 = this.maxHpPerStack;
            int num2 = this.amount;
            float real1 = (float)(num1 * num2);
            statModifier1.modification = real1;
            this.SetStat(statModifier1);
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.nextUpdateTime = MyTime.time + 1.0f;
        }
        // RVA: 0x4393F0 VA: 0x1804393F0
        public void RefreshPower()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj6;
                if (myPlayer1.inventory == null)
                {
                    obj6 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj6 = myPlayer1.inventory;
                    }
                    else
                    {
                        int num1 = playerHealth1.GetCombinedMaxHp();
                        if (num1 == this.lastStoredMaxHp)
                        {
                            return;
                        }
                        StatModifier statModifier1 = new StatModifier();
                        if (statModifier1 != null)
                        {
                            statModifier1.stat = EStat.DamageMultiplier;
                            statModifier1.modifyType = EStatModifyType.Addition;
                            float real1 = (float)(this.amount);
                            float real2 = (float)(num1) * this.powerPerHpPerAmount * (float)(this.amount);
                            statModifier1.modification = (float)(num1) * this.powerPerHpPerAmount * real1;
                            this.SetStat(statModifier1);
                            this.lastStoredMaxHp = num1;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4394F0 VA: 0x1804394F0 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            this.nextUpdateTime = MyTime.time + 1.0f;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj6;
                if (myPlayer1.inventory == null)
                {
                    obj6 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj6 = myPlayer1.inventory;
                    }
                    else
                    {
                        int num1 = playerHealth1.GetCombinedMaxHp();
                        if (num1 == this.lastStoredMaxHp)
                        {
                            return;
                        }
                        StatModifier statModifier1 = new StatModifier();
                        if (statModifier1 != null)
                        {
                            statModifier1.stat = EStat.DamageMultiplier;
                            statModifier1.modifyType = EStatModifyType.Addition;
                            float real2 = (float)(this.amount);
                            float real3 = (float)(num1) * this.powerPerHpPerAmount * (float)(this.amount);
                            statModifier1.modification = (float)(num1) * this.powerPerHpPerAmount * real2;
                            this.SetStat(statModifier1);
                            this.lastStoredMaxHp = num1;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x439670 VA: 0x180439670
        public ItemBeefyRing(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.powerPerHpPerAmount = 0.002f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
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
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x439150 VA: 0x180439150 Slot: 13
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
            string text3 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text4 = text3 ?? "";
            dictionary21.Add("stat2", text4);
            float real1 = this.powerPerHpPerAmount * 100.0f * 100.0f;
            object obj8 = (object)(real1);
            string text5 = string.Format("+{0}%", obj8);
            dictionary21.Add("value1", text5);
            int num1 = 100;
            object obj10 = (object)(num1);
            string text6 = string.Format("{0}", obj10);
            dictionary21.Add("value2", text6);
            return dictionary21;
        }
    }
}
