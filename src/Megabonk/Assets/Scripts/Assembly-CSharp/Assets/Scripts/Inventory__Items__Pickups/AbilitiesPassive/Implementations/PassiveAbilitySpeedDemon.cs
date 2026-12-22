// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5714

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilitySpeedDemon : PassiveAbility
    {
        [global::System.NonSerialized] public float increaseInterval; // 0x18
        [global::System.NonSerialized] public float increasePerInterval; // 0x1c
        [global::System.NonSerialized] public float speedIncrease; // 0x20
        [global::System.NonSerialized] public float nextInterval; // 0x24
        [global::System.NonSerialized] public float cap; // 0x28
        [global::System.NonSerialized] public float updateStatsInterval; // 0x2c
        [global::System.NonSerialized] public float nextUpdateDamageTime; // 0x30
        [global::System.NonSerialized] public float damagePerSpeedMultiplier; // 0x34
        [global::System.NonSerialized] public float damagePerLevel; // 0x38
        [global::System.NonSerialized] public int hitsToFullyResetSpeedMin; // 0x3c
        [global::System.NonSerialized] public int hitsToFullyResetSpeedMax; // 0x40
        [global::System.NonSerialized] public int hitsToFullyResetSpeed; // 0x44
        [global::System.NonSerialized] public int levelPerHitIncrease; // 0x48
        // RVA: 0x47D7A0 VA: 0x18047D7A0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.nextInterval = MyTime.time + this.increaseInterval;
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
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<int> action13 = delegate2 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate2 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x47D530 VA: 0x18047D530 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
            Delegate delegate1 = Delegate.Remove(action31, action32);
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
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<int> action13 = delegate2 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate2 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x47E040 VA: 0x18047E040 Slot: 6
        public override void Tick()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameManager1 != null))
            {
                return;
            }
            if (GameManager.Instance == null)
            {
                GameManager gameManager2 = GameManager.Instance;
            }
            else
            {
                float real6;
                if (GameManager.Instance.__field_isCrypt)
                {
                    var obj5 = GameManager.Instance;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if ((this.nextInterval > MyTime.time) != true)
                {
                    goto L_18047e1d9;
                }
                float real1 = this.nextInterval;
                L_18047e1d8:
                this.TickDamageIncrease();
                return;
                L_18047e1d9:
                if (1 != 0)
                {
                    float real2 = this.nextInterval;
                }
                float real3 = MyTime.time + this.increaseInterval;
                float real4 = this.speedIncrease + this.increasePerInterval;
                this.nextInterval = real3;
                float real5;
                if ((0f > real4) == true)
                {
                    real5 = 0f;
                }
                else if (((real4) > (this.cap)) == false)
                {
                    real6 = this.cap;
                    real5 = real4;
                }
                else
                {
                    real6 = this.cap;
                    real5 = this.cap;
                }
                float real7 = this.speedIncrease;
                this.speedIncrease = real5;
                if (!(float.IsNaN(real5) || float.IsNaN(real7)))
                {
                    if (real5 == real7 || float.IsNaN(real5) || float.IsNaN(real7))
                    {
                        goto L_18047e1d8;
                    }
                }
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 != null)
                {
                    float real8 = this.speedIncrease + 1.0f;
                    statModifier1.modifyType = EStatModifyType.Multiplication;
                    statModifier1.stat = EStat.MoveSpeedMultiplier;
                    statModifier1.modification = real8;
                    this.SetStat(statModifier1);
                    goto L_18047e1d8;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x47DF10 VA: 0x18047DF10
        public void TickSpeedIncrease()
        {
            float real6;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextInterval > MyTime.time) == true)
            {
                float real1 = this.nextInterval;
                return;
            }
            if (1 != 0)
            {
                float real2 = this.nextInterval;
            }
            float real3 = MyTime.time + this.increaseInterval;
            float real4 = this.speedIncrease + this.increasePerInterval;
            this.nextInterval = real3;
            float real5;
            if ((0f > real4) == true)
            {
                real5 = 0f;
            }
            else if (((real4) > (this.cap)) == false)
            {
                real6 = this.cap;
                real5 = real4;
            }
            else
            {
                real6 = this.cap;
                real5 = this.cap;
            }
            float real7 = this.speedIncrease;
            this.speedIncrease = real5;
            if (!(float.IsNaN(real5) || float.IsNaN(real7)))
            {
                if (real5 == real7 || float.IsNaN(real5) || float.IsNaN(real7))
                {
                    return;
                }
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real8 = this.speedIncrease + 1.0f;
            statModifier1.modifyType = EStatModifyType.Multiplication;
            statModifier1.stat = EStat.MoveSpeedMultiplier;
            statModifier1.modification = real8;
            this.SetStat(statModifier1);
        }
        // RVA: 0x47DCB0 VA: 0x18047DCB0
        public void TickDamageIncrease()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.nextUpdateDamageTime;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            this.nextUpdateDamageTime = MyTime.time + this.updateStatsInterval;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj10;
                if (myPlayer1.playerMovement == null)
                {
                    obj10 = myPlayer1.playerMovement;
                }
                else
                {
                    float real2 = myPlayer1.playerMovement.GetSpeedHorizontal();
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        object obj12;
                        if (myPlayer2.playerMovement == null)
                        {
                            obj12 = myPlayer2.playerMovement;
                        }
                        else
                        {
                            PlayerMovementValues playerMovementValues1 = myPlayer2.playerMovement.movementValues;
                            if (playerMovementValues1 == null)
                            {
                                obj12 = myPlayer2.playerMovement;
                            }
                            else
                            {
                                float real3 = playerMovementValues1.GetMaxSpeed();
                                float real4 = (0f > real2 * 0.75f / real3) == true ? 0.0f : ((real2 * 0.75f / real3) > (1.0f)) == false ? real2 * 0.75f / real3 : 1.0f;
                                float real5 = PlayerStats.GetStat(EStat.MoveSpeedMultiplier);
                                MyPlayer myPlayer3 = MyPlayer.Instance;
                                if (myPlayer3 != null)
                                {
                                    if (myPlayer3.inventory == null)
                                    {
                                        obj10 = myPlayer3.inventory;
                                    }
                                    else
                                    {
                                        float real6 = this.damagePerLevel;
                                        float real7 = this.damagePerSpeedMultiplier;
                                        int num1 = myPlayer3.inventory.GetCharacterLevel();
                                        StatModifier statModifier1 = new StatModifier();
                                        float real8 = (float)(num1) * real6 + (real5 - 1.0f) * real7;
                                        if (statModifier1 != null)
                                        {
                                            statModifier1.modifyType = EStatModifyType.Flat;
                                            statModifier1.stat = EStat.DamageMultiplier;
                                            statModifier1.modification = ((float)(num1) * real6 + (real5 - 1.0f) * real7) * real4;
                                            this.SetStat(statModifier1);
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x47D490 VA: 0x18047D490
        public bool CanTick()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (gameManager1 != null);
            if (flag1)
            {
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                bool flag2 = GameManager.Instance.__field_isCrypt;
                return !flag2;
            }
            return flag1;
        }
        // RVA: 0x47DC10 VA: 0x18047DC10
        public void OnLevelup(int level)
        {
            int num1 = this.hitsToFullyResetSpeedMin;
            float real1 = (float)(level) / (float)(this.levelPerHitIncrease);
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real2 = Math.Floor(real1);
            int num2 = this.hitsToFullyResetSpeedMin;
            int num3 = (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue) + num1;
            if (!((num3) < num2))
            {
                int num4 = this.hitsToFullyResetSpeedMax;
                if (!(num3 <= num4))
                {
                    this.hitsToFullyResetSpeed = num4;
                    return;
                }
            }
            this.hitsToFullyResetSpeed = ((num3 < num2) ? num2 : num3);
        }
        // RVA: 0x47DA40 VA: 0x18047DA40
        public void OnDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
        {
            if (dc != null)
            {
                if (dc.damageSource == "fallDamage")
                {
                    return;
                }
                string text1 = dc.damageSource;
                RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
                if (text1 == DebuffPoison.poisonDamageSource)
                {
                    return;
                }
                string text2 = dc.damageSource;
                RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
                if (text2 == ItemKevin.damageSource)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time + this.increaseInterval;
                float real2 = (float)(this.hitsToFullyResetSpeed);
                float real3 = this.cap / (float)(this.hitsToFullyResetSpeed);
                this.nextInterval = real1;
                float real4 = this.speedIncrease - this.cap / real2;
                this.speedIncrease = real4;
                if ((0f > real4) != false)
                {
                    this.speedIncrease = 0.0f;
                }
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 != null)
                {
                    float real5 = this.speedIncrease + 1.0f;
                    statModifier1.modifyType = EStatModifyType.Multiplication;
                    statModifier1.stat = EStat.MoveSpeedMultiplier;
                    statModifier1.modification = real5;
                    this.SetStat(statModifier1);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x47D790 VA: 0x18047D790 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(2));
        }
        // RVA: 0x47E200 VA: 0x18047E200
        public PassiveAbilitySpeedDemon() : base()
        {
            this.increaseInterval = 1.0f;
            this.increasePerInterval = 0.0085f;
            this.cap = 1.5f;
            this.updateStatsInterval = 0.25f;
            this.damagePerSpeedMultiplier = 0.5f;
            this.damagePerLevel = 0.0075f;
            this.hitsToFullyResetSpeedMin = 4;
            this.hitsToFullyResetSpeedMax = 15;
            this.hitsToFullyResetSpeed = 4;
            this.levelPerHitIncrease = 10;
        }
    }
}
