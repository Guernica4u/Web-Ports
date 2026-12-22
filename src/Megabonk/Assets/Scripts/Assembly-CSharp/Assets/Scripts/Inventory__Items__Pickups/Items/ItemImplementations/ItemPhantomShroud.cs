// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5664

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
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

    public partial class ItemPhantomShroud : ItemBase
    {
        [global::System.NonSerialized] public float evasionPerAmount; // 0x30
        [global::System.NonSerialized] public float damageMultiplierBase; // 0x34
        [global::System.NonSerialized] public float damageMultiplierPerAmount; // 0x38
        [global::System.NonSerialized] public float speedAdditionBase; // 0x3c
        [global::System.NonSerialized] public float speedAdditionPerAmount; // 0x40
        [global::System.NonSerialized] public float timeout; // 0x44
        [global::System.NonSerialized] public float attackSpeedPerStack; // 0x48
        [global::System.NonSerialized] public float damagePerStack; // 0x4c
        [global::System.NonSerialized] public int stacks; // 0x50
        [global::System.NonSerialized] public int maxStacks; // 0x54
        [global::System.NonSerialized] public bool hasEvaded; // 0x58
        [global::System.NonSerialized] public float speedResetAtTime; // 0x5c
        [global::System.NonSerialized] public bool hasSpeed; // 0x60
        // RVA: 0x4626A0 VA: 0x1804626A0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.amount;
            this.maxStacks = num1 << 2;
            int num2 = this.amount;
            float real1 = (float)(num2 - 1) * 0.5f + 3.0f;
            this.timeout = real1;
            if ((real1 > 6.0f) != false)
            {
                this.timeout = 6.0f;
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Evasion;
            float real2 = (float)(this.amount) * this.evasionPerAmount;
            statModifier1.modification = real2;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x462530 VA: 0x180462530
        public void OnEvade(Enemy enemy)
        {
            this.hasEvaded = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            int num1 = this.maxStacks;
            float real1 = MyTime.time + this.timeout;
            this.speedResetAtTime = real1;
            if (!(this.stacks >= num1))
            {
                this.stacks += 1;
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.MoveSpeedMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                int num2 = this.amount;
                float real2 = (float)(num2 - 1) * this.speedAdditionPerAmount + this.speedAdditionBase;
                statModifier1.modification = real2;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.stat = EStat.DamageMultiplier;
                    statModifier2.modifyType = EStatModifyType.Addition;
                    float real3 = (float)(this.stacks) * this.damagePerStack;
                    statModifier2.modification = real3;
                    this.SetStat(statModifier2);
                    StatModifier statModifier3 = new StatModifier();
                    if (statModifier3 != null)
                    {
                        statModifier3.stat = EStat.AttackSpeed;
                        statModifier3.modifyType = EStatModifyType.Addition;
                        float real4 = (float)(this.stacks) * this.attackSpeedPerStack;
                        statModifier3.modification = real4;
                        this.SetStat(statModifier3);
                        this.hasSpeed = true;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4627B0 VA: 0x1804627B0 Slot: 7
        public override void Tick()
        {
            if (!this.hasSpeed)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.speedResetAtTime)) == false)
            {
                return;
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.MoveSpeedMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                statModifier1.modification = 0.0f;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.stat = EStat.DamageMultiplier;
                    statModifier2.modifyType = EStatModifyType.Addition;
                    statModifier2.modification = 0.0f;
                    this.SetStat(statModifier2);
                    StatModifier statModifier3 = new StatModifier();
                    if (statModifier3 != null)
                    {
                        statModifier3.stat = EStat.AttackSpeed;
                        statModifier3.modifyType = EStatModifyType.Addition;
                        statModifier3.modification = 0.0f;
                        this.SetStat(statModifier3);
                        this.hasSpeed = false;
                        this.stacks = 0;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x462760 VA: 0x180462760 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (!(this.hasEvaded))
            {
                return;
            }
            this.hasEvaded = false;
            if (itemAttackModifier == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.amount;
            itemAttackModifier.AddMultiplier((float)(num1 - 1) * this.damageMultiplierPerAmount + this.damageMultiplierBase); return;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return true;
        }
        // RVA: 0x4623E0 VA: 0x1804623E0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy> action11 = PlayerHealth.A_Evaded;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEvade);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<Enemy> action13 = delegate1 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action13;
                Action<Enemy> action14 = delegate1 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
        }
        // RVA: 0x4620A0 VA: 0x1804620A0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy> action11 = PlayerHealth.A_Evaded;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEvade);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<Enemy> action13 = delegate1 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action13;
                Action<Enemy> action14 = delegate1 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
        }
        // RVA: 0x462900 VA: 0x180462900
        public ItemPhantomShroud(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.evasionPerAmount = 0.05f;
            this.damageMultiplierBase = 2.0f;
            this.damageMultiplierPerAmount = 0.5f;
            this.speedAdditionBase = 0.5f;
            this.speedAdditionPerAmount = 0.15f;
            this.timeout = 2.0f;
            this.attackSpeedPerStack = 0.25f;
            this.damagePerStack = 0.5f;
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
        // RVA: 0x4621F0 VA: 0x1804621F0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.damageMultiplierBase;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}x", obj6);
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("value1", text1);
                string text2 = EnumUtility.EnumToReadable(EStat.AttackSpeed);
                string text3 = text2 ?? "";
                dictionary21.Add("stat1", text3);
                string text4 = EnumUtility.EnumToReadable(EStat.MoveSpeedMultiplier);
                string text5 = text4 ?? "";
                dictionary21.Add("stat2", text5);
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
                        return localizedString.GetLocalizedString(objectArray1); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
