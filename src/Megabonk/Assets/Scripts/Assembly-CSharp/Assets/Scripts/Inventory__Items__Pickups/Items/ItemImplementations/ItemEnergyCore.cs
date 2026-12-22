using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5631

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemEnergyCore : ItemBase
    {
        [global::System.NonSerialized] public int orbsPerAmount = 2; // 0x30
        [global::System.NonSerialized] public int numOrbs = 4; // 0x34
        [global::System.NonSerialized] public float range; // 0x38
        [global::System.NonSerialized] public float cooldown; // 0x3c
        [global::System.NonSerialized] public float cooldownPerOrb; // 0x40
        [global::System.NonSerialized] public float nextSpawnTime; // 0x44
        [global::System.NonSerialized] public int orbsLeftToShoot; // 0x48
        [global::System.NonSerialized] public float nextOrbTime; // 0x4c
        [global::System.NonSerialized] public string damageSource; // 0x50
        // RVA: 0x4565C0 VA: 0x1804565C0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.orbsPerAmount;
            int num2 = this.amount;
            this.numOrbs = num1 * num2 + 5;
            this.cooldownPerOrb = ((float)(num1 * num2 + 5) * 0.3f < 1.5f ? (float)(num1 * num2 + 5) * 0.3f : 1.5f) / (float)(num1 * num2 + 5);
        }
        // RVA: 0x456550 VA: 0x180456550
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage + myPlayer1.baseDamage + 8.0f;
        }
        // RVA: 0x456600 VA: 0x180456600 Slot: 7
        public override void Tick()
        {
            int num1 = this.orbsLeftToShoot;
            if (num1 > 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                if (((real1) >= (this.nextOrbTime)) != false)
                {
                    int num2 = this.numOrbs;
                    int num3 = this.orbsLeftToShoot;
                    this.FireOrb(num2 - num3);
                    this.orbsLeftToShoot -= 1;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real2 = MyTime.time + this.cooldownPerOrb;
                    this.nextOrbTime = real2;
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real3 = MyTime.time;
                if (((real3) >= (this.nextSpawnTime)) != false)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    int num4 = this.numOrbs;
                    float real4 = MyTime.time + this.cooldown;
                    this.orbsLeftToShoot = num4;
                    this.nextSpawnTime = real4;
                    float real5 = MyTime.time;
                    this.nextOrbTime = real5;
                }
                if (!(this.orbsLeftToShoot <= 0))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real6 = MyTime.time;
                    if (((real6) >= (this.nextOrbTime)) != false)
                    {
                        int num5 = this.numOrbs;
                        int num6 = this.orbsLeftToShoot;
                        this.FireOrb(num5 - num6);
                        this.orbsLeftToShoot -= 1;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real7 = MyTime.time + this.cooldownPerOrb;
                        this.nextOrbTime = real7;
                    }
                }
            }
        }
        // RVA: 0x456280 VA: 0x180456280
        public void FireOrb(int index)
        {
            GameObject orb = PoolManager.Instance.orbPool.Get();
            if (orb == null) return;
            orb.SetActive(true);
            ItemProjectile projectile = orb.GetComponent<ItemProjectile>();
            Vector3 pos = MyPlayer.Instance.transform.position;
            float damage = MyPlayer.Instance.baseDamage + MyPlayer.Instance.baseDamage + 8f;
            projectile.Set(pos, damage, 1f, this.damageSource, PoolManager.Instance.orbPool, index, this.numOrbs, 5f, this.range);
        }
        // RVA: 0x456730 VA: 0x180456730
        public ItemEnergyCore(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.range = 70.0f;
            this.cooldown = 4.0f;
            this.cooldownPerOrb = 0.2f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.EnergyCore).ToString();
            this.damageSource = text1;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
    }
}
