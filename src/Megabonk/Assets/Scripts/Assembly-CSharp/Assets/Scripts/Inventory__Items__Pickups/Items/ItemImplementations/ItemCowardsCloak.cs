// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5619

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemCowardsCloak : ItemBase
    {
        [global::System.NonSerialized] public float speedPerAmount; // 0x30
        [global::System.NonSerialized] public float speedPerStack; // 0x34
        [global::System.NonSerialized] public int maxStacks; // 0x38
        [global::System.NonSerialized] public int stacksPerAmount; // 0x3c
        [global::System.NonSerialized] public float extraDurationPerAmount; // 0x40
        [global::System.NonSerialized] public float stacksResetAtTime; // 0x44
        [global::System.NonSerialized] public int stacks; // 0x48
        // RVA: 0x43E590 VA: 0x18043E590 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.RefreshStats(); return;
        }
        // RVA: 0x43E4D0 VA: 0x18043E4D0
        public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if ((0f >= dc.damage) == true)
            {
                return;
            }
            int num1 = this.maxStacks;
            if (!(this.stacks >= num1))
            {
                this.stacks += 1;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time + 3.0f;
            float real2 = (float)(this.amount) * 0.5f - 1.0f + (MyTime.time + 3.0f);
            this.stacksResetAtTime = (float)(this.amount) * 0.5f - 1.0f + (real1);
            this.RefreshStats(); return;
        }
        // RVA: 0x43DFE0 VA: 0x18043DFE0
        public void AddTemporaryStack()
        {
            int num1 = this.maxStacks;
            if (!(this.stacks >= num1))
            {
                this.stacks += 1;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time + 3.0f;
            float real2 = (float)(this.amount) * 0.5f - 1.0f + (MyTime.time + 3.0f);
            this.stacksResetAtTime = (float)(this.amount) * 0.5f - 1.0f + (real1);
            this.RefreshStats(); return;
        }
        // RVA: 0x43E6C0 VA: 0x18043E6C0 Slot: 7
        public override void Tick()
        {
            if (this.stacks <= 0)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.stacksResetAtTime)) == false)
            {
                return;
            }
            this.stacks = 0;
            this.RefreshStats(); return;
        }
        // RVA: 0x43E5A0 VA: 0x18043E5A0
        public void RefreshStats()
        {
            float real1 = this.speedPerStack;
            float real2 = this.speedPerAmount;
            float real3 = (float)(this.stacks);
            float real4 = (float)(this.amount);
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.MoveSpeedMultiplier;
                statModifier1.modification = real2 * real4;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.modifyType = EStatModifyType.Multiplication;
                    statModifier2.stat = EStat.MoveSpeedMultiplier;
                    statModifier2.modification = real1 * real3 + 1.0f;
                    this.SetStat(statModifier2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43E380 VA: 0x18043E380 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x43E080 VA: 0x18043E080 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x43E740 VA: 0x18043E740
        public ItemCowardsCloak(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.speedPerAmount = 0.05f;
            this.speedPerStack = 0.3f;
            this.maxStacks = 2;
            this.stacksPerAmount = 2;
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
        // RVA: 0x43E1D0 VA: 0x18043E1D0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.MoveSpeedMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.speedPerAmount * 100.0f;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("+{0}%", obj8);
                    dictionary21.Add("value1", text3);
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
                            string text4 = localizedString.GetLocalizedString(objectArray1);
                            return text4;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
