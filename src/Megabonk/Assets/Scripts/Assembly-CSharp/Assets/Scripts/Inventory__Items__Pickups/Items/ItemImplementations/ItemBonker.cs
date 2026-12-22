using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5611

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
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

    public partial class ItemBonker : ItemBase
    {
        [global::System.NonSerialized] public float baseChance; // 0x30
        [global::System.NonSerialized] public float baseDamageMultiplier; // 0x34
        [global::System.NonSerialized] public float chancePerStack; // 0x38
        [global::System.NonSerialized] public float damageMultiplierPerStack; // 0x3c
        [global::System.NonSerialized] public float radiusPerStack; // 0x40
        [global::System.NonSerialized] public float radius; // 0x44
        [global::System.NonSerialized] public float maxRadius; // 0x48
        [global::System.NonSerialized] public float chance; // 0x4c
        [global::System.NonSerialized] public float damageMultiplier; // 0x50
        [global::System.NonSerialized] public string damageSource; // 0x58
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x60
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x68
        [global::System.NonSerialized] public int numProcsThisTick; // 0x6c
        // RVA: 0x43B1C0 VA: 0x18043B1C0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.amount;
            this.chance = this.baseChance;
            float real1 = this.baseDamageMultiplier;
            this.damageMultiplier = real1;
            if (!(num1 <= 0))
            {
                int num2 = this.amount;
                int num3 = this.amount;
                float real2 = (float)(num2 - 1) * this.chancePerStack + this.baseChance;
                this.chance = real2;
                float real3 = (float)(num3 - 1) * this.damageMultiplierPerStack + this.baseDamageMultiplier;
                this.damageMultiplier = real3;
            }
            float real4 = (float)(this.amount) * this.radiusPerStack + 6.0f;
            this.radius = real4;
            if ((real4 > this.maxRadius) != false)
            {
                this.radius = this.maxRadius;
                float real5 = this.maxRadius;
            }
        }
        // RVA: 0x43B230 VA: 0x18043B230 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.chance)) return;
            this.numProcsThisTick++;
            GameObject fx = PoolManager.Instance.bonkPool.Get();
            if (fx != null)
            {
                fx.transform.position = dc.enemy.transform.position + Vector3.up * dc.enemy.GetHeight() * 0.5f;
            }
            this.reuseDc.damage = this.damageMultiplier * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            this.reuseDc.damageEffect = EDamageEffect.Bonk;
            this.reuseDc.direction = dc.direction;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = dc.damage;
                this.reuseDc.enemy = enemy;
                this.reuseDc.knockback = dc.knockback * 1.25f;
                this.reuseDc.direction = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x43B790 VA: 0x18043B790 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x43B7A0 VA: 0x18043B7A0
        public ItemBonker(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.baseChance = 0.02f;
            this.baseDamageMultiplier = 20.0f;
            this.chancePerStack = 0.015f;
            this.damageMultiplierPerStack = 10.0f;
            this.radiusPerStack = 1.0f;
            this.radius = 3.5f;
            this.maxRadius = 10.0f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.Bonker).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.Bonker).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0f, text2);
            this.reuseDc = damageContainer1;
            this.maxProcsPerTick = 5;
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
        // RVA: 0x43B030 VA: 0x18043B030 Slot: 13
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
            float real1 = this.baseChance * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            float real3 = this.baseDamageMultiplier;
            object obj8 = (object)(real3);
            string text4 = string.Format("{0}x", obj8);
            dictionary21.Add("value2", text4);
            return dictionary21;
        }
    }
}
