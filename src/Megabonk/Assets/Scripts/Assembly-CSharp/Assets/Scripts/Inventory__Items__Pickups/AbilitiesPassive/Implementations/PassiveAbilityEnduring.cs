// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5701

using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityEnduring : PassiveAbility
    {
        [global::System.NonSerialized] public float sizePerLevel; // 0x18
        [global::System.NonSerialized] public float maxSize; // 0x1c
        [global::System.NonSerialized] public float damageMultiplierPerFrozenEnemy; // 0x20
        [global::System.NonSerialized] public float maxDamageFromFrozenEnemies; // 0x24
        [global::System.NonSerialized] public int lastNumFrozenEnemies; // 0x28
        // RVA: 0x476A40 VA: 0x180476A40 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffIce).TypeHandle);
            DebuffIce.numFrozenEnemies = 0;
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate2 as Action;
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
        // RVA: 0x476D70 VA: 0x180476D70
        public void OnStageStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffIce).TypeHandle);
            DebuffIce.numFrozenEnemies = 0;
        }
        // RVA: 0x476DD0 VA: 0x180476DD0 Slot: 6
        public override void Tick()
        {
            int num1 = this.lastNumFrozenEnemies;
            RuntimeHelpers.RunClassConstructor(typeof(DebuffIce).TypeHandle);
            if (num1 == DebuffIce.numFrozenEnemies)
            {
                return;
            }
            this.lastNumFrozenEnemies = DebuffIce.numFrozenEnemies;
            float real1 = this.maxDamageFromFrozenEnemies;
            float real2 = (float)(DebuffIce.numFrozenEnemies) * this.damageMultiplierPerFrozenEnemy + 1.0f;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modifyType = EStatModifyType.Multiplication;
            statModifier1.modification = (real1 < real2 ? real1 : real2);
            this.SetStat(statModifier1);
        }
        // RVA: 0x476CC0 VA: 0x180476CC0
        public void OnLevelup(int level)
        {
            float real1 = this.maxSize;
            float real2 = (float)(level) * this.sizePerLevel;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.SizeMultiplier;
            statModifier1.modification = (real1 < real2 ? real1 : real2);
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x476600 VA: 0x180476600 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate2 as Action;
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
        // RVA: 0x476A30 VA: 0x180476A30 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(11));
        }
        // RVA: 0x476840 VA: 0x180476840 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.SizeMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("stat1", text2);
                float real1 = this.sizePerLevel * 100.0f;
                object obj8 = (object)(real1);
                string text3 = string.Format("{0}%", obj8);
                dictionary21.Add("value1", text3);
                string text4 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
                string text5 = text4 ?? "";
                dictionary21.Add("damage", text5);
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
        // RVA: 0x476EF0 VA: 0x180476EF0
        public PassiveAbilityEnduring() : base()
        {
            this.sizePerLevel = 0.0075f;
            this.maxSize = 4.0f;
            this.damageMultiplierPerFrozenEnemy = 0.015f;
            this.maxDamageFromFrozenEnemies = 3.0f;
        }
    }
}
