using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5642

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGlovesPower : ItemBase
    {
        [global::System.NonSerialized] public float knockbackForce; // 0x30
        public float procChancePerAmount; // 0x34
        [global::System.NonSerialized] public float procChance; // 0x38
        [global::System.NonSerialized] public float baseDamageMultiplier; // 0x3c
        [global::System.NonSerialized] public float radiusPerAmount; // 0x40
        [global::System.NonSerialized] public float radius; // 0x44
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x48
        [global::System.NonSerialized] public EffectPlayer fx; // 0x50
        [global::System.NonSerialized] public float readyAtTime; // 0x58
        [global::System.NonSerialized] public float cooldown; // 0x5c
        // RVA: 0x45B070 VA: 0x18045B070
        public ItemGlovesPower(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.knockbackForce = 9999.0f;
            this.procChancePerAmount = 0.08f;
            this.baseDamageMultiplier = 1.25f;
            this.radiusPerAmount = 5.0f;
            this.radius = 9.0f;
            string text1 = ItemGlovesPower.damageSource;
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.reuseDc = damageContainer1;
            this.cooldown = 1.0f;
        }
        // RVA: 0x45A8F0 VA: 0x18045A8F0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = 3.2f - (float)(this.amount) * 0.2f;
            float real2 = (0.2f > real1) == true ? 0.2f : (real1 > 1.5f) == true ? 1.5f : real1;
            this.cooldown = real2;
            float real3 = (float)(this.amount) * this.radiusPerAmount + 10.0f;
            this.radius = real3;
            float real4 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.5f);
            this.procChance = real4;
        }
        // RVA: 0x45A980 VA: 0x18045A980 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.readyAtTime > MyTime.time) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            Vector3 center = dc.enemy.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            if (num <= 0) return;
            this.readyAtTime = MyTime.time + this.cooldown;
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                float damage = this.GetDamage();
                Vector3 enemyPos = enemy.transform.position;
                Vector3 direction = enemyPos - MyPlayer.Instance.transform.position;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, damage, 0f, ItemGlovesPower.damageSource, direction, enemy);
                this.reuseDc.knockback = this.knockbackForce;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            if (this.fx == null)
            {
                this.fx = PoolManager.Instance.megaCritPool.Get().GetComponent<EffectPlayer>();
                this.fx.transform.SetParent(MyPlayer.Instance.feet, false);
                this.fx.transform.localPosition = Vector3.up * 0.01f;
            }
            this.fx.transform.localScale = Vector3.one * this.radius;
            this.fx.Play();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x45A780 VA: 0x18045A780
        public float GetDamage()
        {
            int num1 = this.amount;
            float real1 = this.baseDamageMultiplier;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return (float)(num1) * real1 * myPlayer1.baseDamage;
        }
        // RVA: 0x45A810 VA: 0x18045A810 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.procChancePerAmount * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("chance", text1);
            return dictionary21;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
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
        // RVA: 0x45AFE0 VA: 0x18045AFE0
        static ItemGlovesPower()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.GlovePower).ToString();
            ItemGlovesPower.damageSource = text1;
        }
    }
}
