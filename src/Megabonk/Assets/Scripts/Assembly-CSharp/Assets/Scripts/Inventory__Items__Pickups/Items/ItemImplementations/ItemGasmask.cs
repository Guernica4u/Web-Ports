// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5635

using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGasmask : ItemBase
    {
        [global::System.NonSerialized] public float armorPerStack; // 0x30
        [global::System.NonSerialized] public float overhealPerStack; // 0x34
        [global::System.NonSerialized] public float maxArmorPerAmount; // 0x38
        [global::System.NonSerialized] public float maxOverhealPerAmount; // 0x3c
        [global::System.NonSerialized] public float maxArmor; // 0x40
        [global::System.NonSerialized] public float maxOverheal; // 0x44
        [global::System.NonSerialized] public int lastStoredStacks; // 0x48
        [global::System.NonSerialized] public float updateInverval; // 0x4c
        [global::System.NonSerialized] public float nextUpdateTime; // 0x50
        // RVA: 0x457680 VA: 0x180457680 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.nextUpdateTime = MyTime.time + this.updateInverval;
            float real1 = (float)(this.amount) * this.maxArmorPerAmount;
            this.maxArmor = real1;
            float real2 = (float)(this.amount) * this.maxOverhealPerAmount;
            this.maxOverheal = real2;
        }
        // RVA: 0x457930 VA: 0x180457930
        public void UpdateRetaliation()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            int num1 = DebuffPoison.numPoisonedEnemies;
            if (this.lastStoredStacks == num1)
            {
                return;
            }
            int num2 = DebuffPoison.numPoisonedEnemies;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.Overheal;
                float real1 = (float)(num2) * this.overhealPerStack;
                float real2 = this.maxOverheal;
                float real3 = (real1 < real2 ? real1 : real2);
                statModifier1.modification = real3;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.modifyType = EStatModifyType.Flat;
                    statModifier2.stat = EStat.Armor;
                    float real4 = (float)(num2) * this.armorPerStack;
                    float real5 = this.maxArmor;
                    float real6 = (real4 < real5 ? real4 : real5);
                    statModifier2.modification = real6;
                    this.SetStat(statModifier2);
                    this.lastStoredStacks = num2;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x457500 VA: 0x180457500
        public int GetNumPoisonedEnemies()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            return DebuffPoison.numPoisonedEnemies;
        }
        // RVA: 0x457710 VA: 0x180457710
        public void OnStageStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            DebuffPoison.numPoisonedEnemies = 0;
        }
        // RVA: 0x457770 VA: 0x180457770 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            this.nextUpdateTime = MyTime.time + this.updateInverval;
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            int num1 = DebuffPoison.numPoisonedEnemies;
            if (this.lastStoredStacks != num1)
            {
                int num2 = DebuffPoison.numPoisonedEnemies;
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.Overheal;
                float real2 = (float)(num2) * this.overhealPerStack;
                float real3 = this.maxOverheal;
                float real4 = (real2 < real3 ? real2 : real3);
                statModifier1.modification = real4;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier2.modifyType = EStatModifyType.Flat;
                statModifier2.stat = EStat.Armor;
                float real5 = (float)(num2) * this.armorPerStack;
                float real6 = this.maxArmor;
                float real7 = (real5 < real6 ? real5 : real6);
                statModifier2.modification = real7;
                this.SetStat(statModifier2);
                this.lastStoredStacks = num2;
            }
        }
        // RVA: 0x457A70 VA: 0x180457A70
        public ItemGasmask(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.armorPerStack = 0.005f;
            this.overhealPerStack = 0.005f;
            this.maxArmorPerAmount = 0.4f;
            this.maxOverhealPerAmount = 0.25f;
            this.updateInverval = 1.0f;
        }
        // RVA: 0x457550 VA: 0x180457550 Slot: 4
        public override void Init()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
        }
        // RVA: 0x4572D0 VA: 0x1804572D0 Slot: 5
        public override void Cleanup()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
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
        // RVA: 0x457400 VA: 0x180457400 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.Armor);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            string text3 = EnumUtility.EnumToReadable(EStat.Overheal);
            string text4 = text3 ?? "";
            dictionary21.Add("stat2", text4);
            return dictionary21;
        }
    }
}
