using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards.Effects;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5559

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{

    public partial class WeaponPassiveBloodMagic : WeaponPassive
    {
        [global::System.NonSerialized] public int stacks; // 0x20
        [global::System.NonSerialized] public float stackChance; // 0x24
        public static string bloodMagicDamageSource; // static @0x0
        public static float maxRollsUpgradesPerMinute; // static @0x8
        [global::System.NonSerialized] public float rollCooldown; // 0x28
        [global::System.NonSerialized] public float nextReadyTime; // 0x2c
        // RVA: 0x433370 VA: 0x180433370 Slot: 4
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
        // RVA: 0x433220 VA: 0x180433220 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Remove(action21, action22);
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
        // RVA: 0x4334C0 VA: 0x1804334C0
        public void OnEnemyDied(Enemy enemy, DamageContainer dc)
        {
            if (dc == null) return;
            if (this.nextReadyTime > MyTime.time) return;
            if (dc.damageSource != WeaponPassiveBloodMagic.bloodMagicDamageSource) return;
            if (this.stackChance > MyRandom.random.NextDouble())
            {
                this.stacks++;
                this.nextReadyTime = MyTime.time + this.rollCooldown;
                StatInventory statInventory = MyPlayer.Instance.inventory.statInventory;
                StatModifier statModifier = new StatModifier();
                statModifier.modifyType = EStatModifyType.Flat;
                statModifier.stat = EStat.MaxHealth;
                statModifier.modification = (float)this.stacks;
                statInventory.ChangeMovingStat(WeaponPassiveBloodMagic.bloodMagicDamageSource, statModifier);
                MyStats.AddValue(EMyStat.bloodMagicProcs, 1f);
            }
        }
        // RVA: 0x4337E0 VA: 0x1804337E0
        public WeaponPassiveBloodMagic(WeaponBase weaponBase) : base(weaponBase)
        {
            this.stackChance = 0.05f;
            float real1 = WeaponPassiveBloodMagic.maxRollsUpgradesPerMinute / 60.0f;
            this.rollCooldown = real1;
        }
        // RVA: 0x433740 VA: 0x180433740
        static WeaponPassiveBloodMagic()
        {
            Type type1 = typeof(EWeapon);
            string text1 = (EWeapon.BloodMagic).ToString();
            WeaponPassiveBloodMagic.bloodMagicDamageSource = text1;
            WeaponPassiveBloodMagic.maxRollsUpgradesPerMinute = 100.0f;
        }
    }
}
