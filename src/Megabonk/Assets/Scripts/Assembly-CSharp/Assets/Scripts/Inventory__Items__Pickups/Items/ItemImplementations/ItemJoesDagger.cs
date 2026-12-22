using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5652

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemJoesDagger : ItemBase
    {
        [global::System.NonSerialized] public float attackDamagePerProcPerAmount; // 0x30
        [global::System.NonSerialized] public float attackDamagePerProc; // 0x34
        [global::System.NonSerialized] public float executionChance; // 0x38
        [global::System.NonSerialized] public float accumulatedDamaged; // 0x3c
        [global::System.NonSerialized] public int stacks; // 0x40
        [global::System.NonSerialized] public int maxStacks; // 0x44
        [global::System.NonSerialized] public int lastUsedStacks; // 0x48
        [global::System.NonSerialized] public float nextUpdateTime; // 0x4c
        [global::System.NonSerialized] public string damageSource; // 0x50
        public const float maxRollsPerMinute = 200.0f;
        [global::System.NonSerialized] public float rollCooldown; // 0x58
        [global::System.NonSerialized] public float nextRollTime; // 0x5c
        [global::System.NonSerialized] public int joesProcs; // 0x60
        [global::System.NonSerialized] public float nextProcTime; // 0x64
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.attackDamagePerProcPerAmount;
            this.attackDamagePerProc = real1;
        }
        // RVA: 0x45EF70 VA: 0x18045EF70 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            int num1 = this.lastUsedStacks;
            float real2 = MyTime.time + 1.0f;
            this.nextUpdateTime = real2;
            if (this.stacks <= num1)
            {
                return;
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modification = this.accumulatedDamaged;
            statModifier1.modifyType = EStatModifyType.Addition;
            this.SetStat(statModifier1);
            int num2 = this.stacks;
            this.lastUsedStacks = num2;
        }
        // RVA: 0x45ED60 VA: 0x18045ED60
        public void OnEnemyDamage(Enemy e, DamageContainer dc)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextRollTime > MyTime.time) == true)
            {
                float real1 = this.nextRollTime;
                return;
            }
            if (e == null)
            {
                float real2 = this.nextRollTime;
            }
            else
            {
                bool flag1 = e.IsBoss();
                if (flag1)
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.isExecute == flag1)
                    {
                        return;
                    }
                    this.stacks += 1;
                    this.nextRollTime = MyTime.time + this.rollCooldown;
                    float real3 = this.accumulatedDamaged + this.attackDamagePerProc;
                    this.accumulatedDamaged = real3;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45EC10 VA: 0x18045EC10 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
        }
        // RVA: 0x45E8B0 VA: 0x18045E8B0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
        }
        // RVA: 0x45F070 VA: 0x18045F070
        public ItemJoesDagger(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.attackDamagePerProcPerAmount = 0.01f;
            this.attackDamagePerProc = 0.01f;
            this.executionChance = 0.01f;
            this.maxStacks = 999999;
            Type type1 = typeof(EItem);
            string text1 = (EItem.JoesDagger).ToString();
            this.damageSource = text1;
            this.rollCooldown = 0.3f;
        }
        // RVA: 0x45EE40 VA: 0x18045EE40 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc == null) throw new NullReferenceException();
            if (!dc.canProcJoe) return;
            if (this.nextProcTime > MyTime.time) return;
            if (this.executionChance <= MyRandom.random.NextDouble()) return;
            dc.damageSource = this.damageSource;
            dc.isExecute = true;
            this.joesProcs++;
            this.nextProcTime = MyTime.time + this.rollCooldown;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return true;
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
        // RVA: 0x45EA00 VA: 0x18045EA00 Slot: 13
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
            float real1 = this.executionChance * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            float real3 = this.attackDamagePerProc * 100.0f;
            object obj8 = (object)(real3);
            string text4 = string.Format("{0}%", obj8);
            dictionary21.Add("value2", text4);
            Type type1 = typeof(EDamageEffect);
            string text5 = (EDamageEffect.Execute).ToString();
            string text6 = LocalizationUtility.GetLocalizedString("DamageSources", text5);
            string text7 = text6 ?? "";
            dictionary21.Add("execute", text7);
            return dictionary21;
        }
    }
}
