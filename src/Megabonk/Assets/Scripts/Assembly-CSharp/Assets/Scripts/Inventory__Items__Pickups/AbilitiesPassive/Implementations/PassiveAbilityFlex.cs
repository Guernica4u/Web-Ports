using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5702

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityFlex : PassiveAbility
    {
        public static Action<bool> A_FlexReady; // static @0x0
        public static float cooldown; // static @0x8
        public static float minCooldown; // static @0xc
        public static float maxCooldown; // static @0x10
        [global::System.NonSerialized] public float cooldownReductionPerLevel; // 0x18
        [global::System.NonSerialized] public float radius; // 0x1c
        public static float flexReadyAtTime; // static @0x14
        public float damagePerFlex; // 0x20
        [global::System.NonSerialized] public int stacks; // 0x24
        [global::System.NonSerialized] public bool canFlex; // 0x28
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x30
        [global::System.NonSerialized] public string damageSource; // 0x38
        // RVA: 0x477CA0 VA: 0x180477CA0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<DamageContainer, bool> action21 = PlayerHealth.A_CheckStopDamage;
            Action<DamageContainer, bool> action22 = new Action<DamageContainer, bool>(this.OnCheckStopDamage);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<DamageContainer, bool> action23 = delegate1 as Action<DamageContainer, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_CheckStopDamage = action23;
                Action<DamageContainer, bool> action24 = delegate1 as Action<DamageContainer, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_CheckStopDamage = null;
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
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
            PassiveAbilityFlex.cooldown = PassiveAbilityFlex.maxCooldown;
            this.stacks = 0;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            PassiveAbilityFlex.flexReadyAtTime = MyTime.time + 4.0f;
        }
        // RVA: 0x477690 VA: 0x180477690 Slot: 5
        public override void Cleanup()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                Action<DamageContainer, bool> action21 = PlayerHealth.A_CheckStopDamage;
                Action<DamageContainer, bool> action22 = new Action<DamageContainer, bool>(this.OnCheckStopDamage);
                Delegate delegate1 = Delegate.Remove(action21, action22);
                if (delegate1 != null)
                {
                    Action<DamageContainer, bool> action23 = delegate1 as Action<DamageContainer, bool>;
                    if (action23 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerHealth.A_CheckStopDamage = action23;
                    Action<DamageContainer, bool> action24 = delegate1 as Action<DamageContainer, bool>;
                    if (action24 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerHealth.A_CheckStopDamage = null;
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
                RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
                Action<bool> action15 = PassiveAbilityFlex.A_FlexReady;
                if (action15 != null)
                {
                    action15.Invoke(false);
                }
                return;
            }
        }
        // RVA: 0x478120 VA: 0x180478120
        public void OnLevelup(int level)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
            float real1 = PassiveAbilityFlex.maxCooldown - (float)(level) * this.cooldownReductionPerLevel;
            float real2 = PassiveAbilityFlex.minCooldown;
            if ((real2 > real1) == true)
            {
                float real3 = (float)(level) * this.cooldownReductionPerLevel;
                PassiveAbilityFlex.cooldown = real2;
                return;
            }
            float real4 = PassiveAbilityFlex.maxCooldown;
            if (((real1) > (real4)) == false)
            {
                PassiveAbilityFlex.cooldown = real1;
                return;
            }
            PassiveAbilityFlex.cooldown = real4;
        }
        // RVA: 0x4781D0 VA: 0x1804781D0 Slot: 6
        public override void Tick()
        {
            unsafe
            {
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                if (!(GameManager.Instance.__field_isCrypt))
                {
                    var obj1 = GameManager.Instance;
                }
                else
                {
                    if (1 != 0)
                    {
                        GameManager gameManager1 = GameManager.Instance;
                    }
                    else
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    }
                    if ((0f >= MyTime.cryptTimer) == true)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real1 = MyTime.cryptTimer;
                    if ((real1 >= 600.0f) == true)
                    {
                        return;
                    }
                }
                if (this.canFlex)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
                if ((real2 > PassiveAbilityFlex.flexReadyAtTime) == false)
                {
                    return;
                }
                this.canFlex = true;
                Action<bool> action11 = PassiveAbilityFlex.A_FlexReady;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(true);
                return;
            }
        }
        // RVA: 0x477FA0 VA: 0x180477FA0
        public void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
            if ((real1 > PassiveAbilityFlex.flexReadyAtTime) == false)
            {
                return;
            }
            if (dc != null)
            {
                goto L_180478112;
            }
            L_180478111:
            throw new NullReferenceException();
            L_180478112:
            string text1 = dc.damageSource;
            RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
            if (text1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(text1.Equals(ItemKevin.damageSource)))
            {
                if (dc.damageSource == null)
                {
                    throw new NullReferenceException();
                }
                if (!(dc.damageSource.Equals(nameof(EStat.HealthRegen))))
                {
                    if ((unchecked((sbyte)(unchecked((int)(dc.flags)) & 5))) == 5)
                    {
                        int num1 = unchecked((int)(dc.flags)) & 5;
                        return;
                    }
                    var obj9 = unchecked((int)(dc.flags)) & 5;
                }
            }
            float real2 = (unchecked((sbyte)(unchecked((byte)(dc.flags)))) & 2) != 0 ? dc.damage * 0.25f : 0f;
            dc.damage = real2;
            this.UseFlex();
        }
        // RVA: 0x477940 VA: 0x180477940
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage;
        }
        // RVA: 0x477BD0 VA: 0x180477BD0
        public float GetKnockback()
        {
            float real1 = PlayerStats.GetStat(EStat.KnockbackMultiplier);
            return real1 + real1;
        }
        // RVA: 0x478340 VA: 0x180478340
        public void UseFlex()
        {
            float now = MyTime.time;
            PassiveAbilityFlex.flexReadyAtTime = now + PassiveAbilityFlex.cooldown;
            this.stacks++;
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.DamageMultiplier;
            statModifier.modifyType = EStatModifyType.Flat;
            statModifier.modification = (float)this.stacks * this.damagePerFlex;
            this.SetStat(statModifier);
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, this.GetDamage(), 1f, this.damageSource, direction, enemy);
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) + PlayerStats.GetStat(EStat.KnockbackMultiplier);
                enemy.DamageFromPlayerOther(this.reuseDc);
                enemy.AddDebuff(EDebuff.Stun, this.reuseDc, 3f, 1);
            }
            EffectManager.Instance.PopupText("FLEX", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
            MyPlayer.Instance.playerSfxs.Flex();
            this.canFlex = false;
            PassiveAbilityFlex.A_FlexReady?.Invoke(false);
        }
        // RVA: 0x477C00 VA: 0x180477C00
        public bool HasFlex()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
            return (real1 > PassiveAbilityFlex.flexReadyAtTime) == true;
        }
        // RVA: 0x477BF0 VA: 0x180477BF0 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(7));
        }
        // RVA: 0x4779B0 VA: 0x1804779B0 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.cooldownReductionPerLevel;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}", obj6);
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("value1", text1);
                string text2 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
                string text3 = text2 ?? "";
                dictionary21.Add("statDamage", text3);
                float real3 = this.damagePerFlex * 100.0f;
                object obj10 = (object)(real3);
                string text4 = string.Format("{0}%", obj10);
                dictionary21.Add("valueDamage", text4);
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
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4789F0 VA: 0x1804789F0
        public PassiveAbilityFlex() : base()
        {
            this.cooldownReductionPerLevel = 0.2f;
            this.radius = 10.0f;
            this.damagePerFlex = 0.025f;
            DamageContainer damageContainer1 = new DamageContainer(1.0f, "Flex");
            this.reuseDc = damageContainer1;
            this.damageSource = "Flex";
        }
        // RVA: 0x478980 VA: 0x180478980
        static PassiveAbilityFlex()
        {
            PassiveAbilityFlex.cooldown = 12.0f;
            PassiveAbilityFlex.minCooldown = 4.0f;
            PassiveAbilityFlex.maxCooldown = 12.0f;
        }
    }
}
