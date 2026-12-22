// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5625

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemDemonicBlood : ItemBase
    {
        public static float hpPerStack; // static @0x0
        [global::System.NonSerialized] public int maxStacksPerAmount; // 0x30
        [global::System.NonSerialized] public int stacks; // 0x34
        [global::System.NonSerialized] public int maxStacks; // 0x38
        [global::System.NonSerialized] public int lastUsedStacks; // 0x3c
        [global::System.NonSerialized] public float nextUpdateTime; // 0x40
        // RVA: 0x454290 VA: 0x180454290 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.maxStacksPerAmount;
            int num2 = this.amount;
            this.maxStacks = num1 * num2;
            if (!(this.stacks <= num1 * num2))
            {
                this.stacks = num1 * num2;
            }
        }
        // RVA: 0x454280 VA: 0x180454280
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            int num1 = this.maxStacks;
            if (!(this.stacks >= num1))
            {
                this.stacks += 1;
            }
        }
        // RVA: 0x4542B0 VA: 0x1804542B0 Slot: 7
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
            statModifier1.stat = EStat.MaxHealth;
            int num2 = this.stacks;
            RuntimeHelpers.RunClassConstructor(typeof(ItemDemonicBlood).TypeHandle);
            float real3 = (float)(num2) * ItemDemonicBlood.hpPerStack;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.modification = real3;
            this.SetStat(statModifier1);
            int num3 = this.stacks;
            this.lastUsedStacks = num3;
        }
        // RVA: 0x454130 VA: 0x180454130 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
        }
        // RVA: 0x453DA0 VA: 0x180453DA0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
        }
        // RVA: 0x454440 VA: 0x180454440
        public ItemDemonicBlood(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            int num1 = Mathf.RoundToInt(100.0f / ItemDemonicBlood.hpPerStack);
            this.maxStacksPerAmount = num1;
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
        // RVA: 0x453EF0 VA: 0x180453EF0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.MaxHealth);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    RuntimeHelpers.RunClassConstructor(typeof(ItemDemonicBlood).TypeHandle);
                    float real1 = ItemDemonicBlood.hpPerStack;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("+{0}", obj8);
                    dictionary21.Add("value1", text3);
                    int num1 = this.maxStacksPerAmount;
                    object obj10 = (object)(num1);
                    string text4 = string.Format("{0}", obj10);
                    dictionary21.Add("value2", text4);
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
                            string text5 = localizedString.GetLocalizedString(objectArray1);
                            return text5;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x454400 VA: 0x180454400
        static ItemDemonicBlood()
        {
            ItemDemonicBlood.hpPerStack = 0.5f;
        }
    }
}
