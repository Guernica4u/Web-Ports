// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5560

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{

    public partial class WeaponPassiveDice : WeaponPassive
    {
        [global::System.NonSerialized] public int stacks; // 0x20
        [global::System.NonSerialized] public float critPer6; // 0x24
        [global::System.NonSerialized] public string movingStatName; // 0x28
        public static float maxRollsUpgradesPerMinute; // static @0x0
        [global::System.NonSerialized] public float rollCooldown; // 0x30
        [global::System.NonSerialized] public float nextRollTime; // 0x34
        [global::System.NonSerialized] public float accumulatedCritChance; // 0x38
        // RVA: 0x433990 VA: 0x180433990 Slot: 4
        public override void Init()
        {
            Action action1 = ProjectileDice.A_RollSix;
            Action action2 = new Action(this.OnStackAdded);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ProjectileDice.A_RollSix = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProjectileDice.A_RollSix = null;
            }
        }
        // RVA: 0x433870 VA: 0x180433870 Slot: 5
        public override void Cleanup()
        {
            Action action1 = ProjectileDice.A_RollSix;
            Action action2 = new Action(this.OnStackAdded);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ProjectileDice.A_RollSix = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProjectileDice.A_RollSix = null;
            }
        }
        // RVA: 0x433AB0 VA: 0x180433AB0
        public void OnStackAdded()
        {
            object obj10;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.nextRollTime)) == false)
            {
                return;
            }
            int num1 = this.stacks;
            this.stacks = num1 + 1;
            this.nextRollTime = MyTime.time + this.rollCooldown;
            float real2 = (float)(num1 + 1) * this.critPer6;
            this.accumulatedCritChance = real2;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                goto L_180433c96;
            }
            L_180433c95:
            throw new NullReferenceException();
            L_180433c96:
            statModifier1.modification = this.accumulatedCritChance;
            statModifier1.stat = EStat.CritChance;
            statModifier1.modifyType = EStatModifyType.Flat;
            if (this.statModifiers == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.statModifiers.ContainsKey(statModifier1.stat)))
            {
                EStat eStat1 = statModifier1.stat;
                Dictionary<EStat, StatModifiersContainer> dictionary21 = this.statModifiers;
                StatModifiersContainer statModifiersContainer1 = new StatModifiersContainer();
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add(eStat1, statModifiersContainer1);
            }
            if (this.statModifiers == null)
            {
                throw new NullReferenceException();
            }
            var obj14 = this.statModifiers[statModifier1.stat];
            if (obj14 == null)
            {
                throw new NullReferenceException();
            }
            obj14.SetModifier(statModifier1);
            if (this.weaponBase == null)
            {
                throw new NullReferenceException();
            }
            this.weaponBase.UpdateStat(statModifier1.stat);
        }
        // RVA: 0x433CE0 VA: 0x180433CE0
        public WeaponPassiveDice(WeaponBase weaponBase) : base(weaponBase)
        {
            this.critPer6 = 0.005f;
            this.movingStatName = "DiceCritChance";
            float real1 = WeaponPassiveDice.maxRollsUpgradesPerMinute / 60.0f;
            this.rollCooldown = real1;
        }
        // RVA: 0x433CA0 VA: 0x180433CA0
        static WeaponPassiveDice()
        {
            WeaponPassiveDice.maxRollsUpgradesPerMinute = 100.0f;
        }
    }
}
