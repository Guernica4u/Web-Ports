using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5707

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityLockIn : PassiveAbility
    {
        public int thornsPerLevel = 2; // 0x18
        [global::System.NonSerialized] public float maxDamage; // 0x1c
        [global::System.NonSerialized] public float maxDamagePerLevel; // 0x20
        [global::System.NonSerialized] public float updateCooldown; // 0x24
        [global::System.NonSerialized] public float nextUpdateTime; // 0x28
        [global::System.NonSerialized] public float lastValue; // 0x2c
        // RVA: 0x47A9D0 VA: 0x18047A9D0 Slot: 4
        public override void Init()
        {
            this.maxDamage = 1.0f;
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
            Action<int> action15 = AegisAttack.A_Used;
            Action<int> action16 = new Action<int>(this.OnAegisChange);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<int> action17 = delegate2 as Action<int>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                AegisAttack.A_Used = action17;
                Action<int> action18 = delegate2 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                AegisAttack.A_Used = null;
            }
            Action<int> action19 = AegisAttack.A_Regen;
            Action<int> action110 = new Action<int>(this.OnAegisChange);
            Delegate delegate3 = Delegate.Combine(action19, action110);
            if (delegate3 != null)
            {
                Action<int> action111 = delegate3 as Action<int>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                AegisAttack.A_Regen = action111;
                Action<int> action112 = delegate3 as Action<int>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                AegisAttack.A_Regen = null;
            }
        }
        // RVA: 0x47A500 VA: 0x18047A500 Slot: 5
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
            Action<int> action15 = AegisAttack.A_Used;
            Action<int> action16 = new Action<int>(this.OnAegisChange);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<int> action17 = delegate2 as Action<int>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                AegisAttack.A_Used = action17;
                Action<int> action18 = delegate2 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                AegisAttack.A_Used = null;
            }
            Action<int> action19 = AegisAttack.A_Regen;
            Action<int> action110 = new Action<int>(this.OnAegisChange);
            Delegate delegate3 = Delegate.Remove(action19, action110);
            if (delegate3 != null)
            {
                Action<int> action111 = delegate3 as Action<int>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                AegisAttack.A_Regen = action111;
                Action<int> action112 = delegate3 as Action<int>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                AegisAttack.A_Regen = null;
            }
        }
        // RVA: 0x47ACF0 VA: 0x18047ACF0
        public void OnAegisChange(int currentAmount)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.AttackSpeed;
            statModifier.modifyType = EStatModifyType.Flat;
            statModifier.modification = currentAmount > 0 ? 0f : 1.5f;
            this.SetStat(statModifier);
        }
        // RVA: 0x47AE40 VA: 0x18047AE40 Slot: 6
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
                goto L_18047b04c;
            }
            L_18047b04b:
            throw new NullReferenceException();
            L_18047b04c:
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
            float real2 = 1.0f - (float)(num1) / (float)(num2);
            float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
            float real5;
            float real4;
            if (1 != 0)
            {
                real4 = this.lastValue;
                real5 = real3 * this.maxDamage;
            }
            else
            {
                float real6 = this.lastValue;
                float real7 = real3 * this.maxDamage;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                real4 = real6;
                real5 = real7;
            }
            if ((0.02f > (global::WebPort.Raw.Abs(real4 - real5))) != true)
            {
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modification = real5;
                statModifier1.stat = EStat.DamageMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                this.SetStat(statModifier1);
                this.lastValue = real5;
            }
        }
        // RVA: 0x47AD90 VA: 0x18047AD90
        public void OnLevelup(int level)
        {
            float real1 = (float)(level) * this.maxDamagePerLevel + 1.0f;
            this.maxDamage = real1;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.thornsPerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Thorns;
            float real2 = (float)(level * num1);
            statModifier1.modification = real2;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x47A9C0 VA: 0x18047A9C0 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(19));
        }
        // RVA: 0x47A810 VA: 0x18047A810 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.Thorns);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    int num1 = this.thornsPerLevel;
                    object obj8 = (object)(num1);
                    string text3 = string.Format("{0}", obj8);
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
        // RVA: 0x47B060 VA: 0x18047B060
        public PassiveAbilityLockIn() : base()
        {
            this.maxDamage = 1.0f;
            this.maxDamagePerLevel = 0.01f;
            this.updateCooldown = 1.0f;
            this.lastValue = -1.0f;
        }
    }
}
