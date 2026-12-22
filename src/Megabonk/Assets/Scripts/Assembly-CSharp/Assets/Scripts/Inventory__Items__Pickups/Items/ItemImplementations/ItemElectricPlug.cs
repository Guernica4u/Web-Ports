using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5630

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemElectricPlug : ItemBase
    {
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x30
        [global::System.NonSerialized] public float radius; // 0x38
        [global::System.NonSerialized] public float radiusPerAmount; // 0x3c
        [global::System.NonSerialized] public int targets; // 0x40
        [global::System.NonSerialized] public int targetsPerAmount; // 0x44
        [global::System.NonSerialized] public int targetsDefault; // 0x48
        // RVA: 0x455B60 VA: 0x180455B60 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = this.radiusPerAmount;
            float real2 = PlayerStats.GetStat(EStat.SizeMultiplier);
            int num1 = this.amount;
            int num2 = this.targetsPerAmount;
            int num3 = this.targetsDefault;
            this.targets = (num1 - 1) * num2 + num3;
            this.radius = real2 * real1 + 12.0f;
        }
        // RVA: 0x4559B0 VA: 0x1804559B0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage * 0.8f;
        }
        // RVA: 0x455A20 VA: 0x180455A20 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action1 = PlayerHealth.A_DamagePlayerCalled;
            Action action2 = new Action(this.OnPlayerHit);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
        }
        // RVA: 0x455870 VA: 0x180455870 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action1 = PlayerHealth.A_DamagePlayerCalled;
            Action action2 = new Action(this.OnPlayerHit);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
        }
        // RVA: 0x455BB0 VA: 0x180455BB0
        public void OnPlayerHit()
        {
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            int hitCount = 0;
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, this.GetDamage(), 0.5f, ItemElectricPlug.damageSource, direction, enemy);
                this.reuseDc.element = EElement.Lightning;
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 1.5f;
                enemy.DamageFromPlayerOther(this.reuseDc);
                EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, true, ItemElectricPlug.damageSource, null, true);
                hitCount++;
                if (hitCount >= this.targets) break;
            }
            EffectManager.Instance.ElectricalPlugEffect();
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
        // RVA: 0x4561A0 VA: 0x1804561A0
        public ItemElectricPlug(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.ElectricPlug).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0.5f, text1);
            this.reuseDc = damageContainer1;
            this.radius = 13.0f;
            this.radiusPerAmount = 4.0f;
            this.targets = 15;
            this.targetsPerAmount = 4;
            this.targetsDefault = 6;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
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
        // RVA: 0x456110 VA: 0x180456110
        static ItemElectricPlug()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.ElectricPlug).ToString();
            ItemElectricPlug.damageSource = text1;
        }
    }
}
