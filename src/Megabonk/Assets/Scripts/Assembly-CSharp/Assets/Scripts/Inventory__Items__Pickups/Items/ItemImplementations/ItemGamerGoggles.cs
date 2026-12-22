// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5634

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

    public partial class ItemGamerGoggles : ItemBase
    {
        [global::System.NonSerialized] public float maxDamagePerAmount; // 0x30
        [global::System.NonSerialized] public float maxDamage; // 0x34
        [global::System.NonSerialized] public float updateCooldown; // 0x38
        [global::System.NonSerialized] public float nextUpdateTime; // 0x3c
        [global::System.NonSerialized] public float lastValue; // 0x40
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.maxDamagePerAmount;
            this.maxDamage = real1;
        }
        // RVA: 0x4570A0 VA: 0x1804570A0 Slot: 7
        public override void Tick()
        {
            object obj6;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            this.nextUpdateTime = MyTime.time + this.updateCooldown;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_1804572a2;
            }
            L_1804572a1:
            throw new NullReferenceException();
            L_1804572a2:
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
            if (playerHealth1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = playerHealth1.GetCombinedHp();
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth2 = myPlayer2.inventory.playerHealth;
            if (playerHealth2 == null)
            {
                throw new NullReferenceException();
            }
            int num2 = playerHealth2.GetCombinedMaxHp();
            float real2 = (float)(num1) / (float)(num2);
            float real3 = (0.5f > real2) == false ? 0f : (0.5f - real2 + (0.5f - real2)) * this.maxDamage;
            float real4 = this.lastValue;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            if ((0.02f > (global::WebPort.Raw.Abs(real4 - real3))) != true)
            {
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modification = real3;
                statModifier1.stat = EStat.DamageMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                this.SetStat(statModifier1);
                this.lastValue = real3;
            }
        }
        // RVA: 0x4572B0 VA: 0x1804572B0
        public ItemGamerGoggles(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.maxDamagePerAmount = 1.0f;
            this.updateCooldown = 1.0f;
            this.lastValue = -1.0f;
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
        // RVA: 0x456FE0 VA: 0x180456FE0 Slot: 13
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
            return dictionary21;
        }
    }
}
