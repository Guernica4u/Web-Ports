using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5677

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemSpicyMeatball : ItemBase
    {
        [global::System.NonSerialized] public float baseRadius; // 0x30
        [global::System.NonSerialized] public float radiusPerAmount; // 0x34
        [global::System.NonSerialized] public float maxRadius; // 0x38
        [global::System.NonSerialized] public float radius; // 0x3c
        [global::System.NonSerialized] public float damageSpreadMultiplier; // 0x40
        [global::System.NonSerialized] public float procChance; // 0x44
        [global::System.NonSerialized] public string damageSource; // 0x48
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x50
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x58
        [global::System.NonSerialized] public int numProcsThisTick; // 0x5c
        // RVA: 0x467150 VA: 0x180467150 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real6;
            int num1 = this.amount;
            float real1 = this.radiusPerAmount;
            float real2 = this.baseRadius;
            float real3 = PlayerStats.GetStat(EStat.SizeMultiplier);
            float real4 = (float)(num1) * real1 + real2;
            float real5 = real3 * (real4);
            if ((1.0f > real5) == true)
            {
                this.radius = 1.0f;
            }
            else if (((real5) > (this.maxRadius)) == false)
            {
                this.radius = real5;
                real6 = this.maxRadius;
            }
            else
            {
                this.radius = this.maxRadius;
                real6 = this.maxRadius;
            }
        }
        // RVA: 0x4671E0 VA: 0x1804671E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = this.damageSpreadMultiplier * dc.damage;
                this.reuseDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            GameObject fx = PoolManager.Instance.spicyMeatballPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
            fx.SetActive(true);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x4596B0 VA: 0x1804596B0 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x467590 VA: 0x180467590
        public ItemSpicyMeatball(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.baseRadius = 3.0f;
            this.radiusPerAmount = 1.0f;
            this.maxRadius = 8.0f;
            this.damageSpreadMultiplier = 0.65f;
            this.procChance = 0.25f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.SpicyMeatball).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.SpicyMeatball).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0f, text2);
            this.reuseDc = damageContainer1;
            this.maxProcsPerTick = 50;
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
        // RVA: 0x466FC0 VA: 0x180466FC0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.procChance * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            float real3 = this.damageSpreadMultiplier * 100.0f;
            object obj8 = (object)(real3);
            string text4 = string.Format("{0}%", obj8);
            dictionary21.Add("value2", text4);
            return dictionary21;
        }
    }
}
