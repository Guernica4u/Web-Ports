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
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5675

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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

    public partial class ItemSoulHarvester : ItemBase
    {
        [global::System.NonSerialized] public string damageSource; // 0x30
        public const int maxProjectiles = 100;
        [global::System.NonSerialized] public int numProjectiles; // 0x38
        [global::System.NonSerialized] public float damageMultiplier; // 0x3c
        [global::System.NonSerialized] public float range; // 0x40
        [global::System.NonSerialized] public Dictionary<GameObject, ItemProjectile> projectileLookup; // 0x48
        // RVA: 0x465A20 VA: 0x180465A20 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<Enemy> action13 = delegate1 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action13;
                Action<Enemy> action14 = delegate1 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
        }
        // RVA: 0x465770 VA: 0x180465770 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<Enemy> action13 = delegate1 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action13;
                Action<Enemy> action14 = delegate1 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
        }
        // RVA: 0x465F00 VA: 0x180465F00 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.damageMultiplier = (float)(this.amount);
        }
        // RVA: 0x4658C0 VA: 0x1804658C0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage * this.damageMultiplier * 1.75f - 9.0f;
        }
        // RVA: 0x465B70 VA: 0x180465B70
        public void OnEnemyDied(Enemy enemy)
        {
            if (this.numProjectiles <= 0) return;
            for (int i = 0; i < this.numProjectiles; i++)
            {
                if (enemy == null) throw new NullReferenceException();
                Vector3 pos = enemy.transform.position;
                GameObject orb = PoolManager.Instance.angrySoulPool.Get();
                if (orb == null) continue;
                orb.SetActive(true);
                if (!this.projectileLookup.ContainsKey(orb))
                {
                    this.projectileLookup.Add(orb, orb.GetComponent<ItemProjectile>());
                }
                ItemProjectile projectile = this.projectileLookup[orb];
                float damage = MyPlayer.Instance.baseDamage * this.damageMultiplier * 1.75f - 9f;
                projectile.Set(pos, damage, 0.85f, this.damageSource, PoolManager.Instance.angrySoulPool, 0, 1, 3.5f, this.range);
            }
        }
        // RVA: 0x465F10 VA: 0x180465F10
        public void SpawnProjectile(Vector3 pos)
        {
            GameObject orb = PoolManager.Instance.angrySoulPool.Get();
            if (orb == null) return;
            orb.SetActive(true);
            if (!this.projectileLookup.ContainsKey(orb))
            {
                this.projectileLookup.Add(orb, orb.GetComponent<ItemProjectile>());
            }
            ItemProjectile projectile = this.projectileLookup[orb];
            float damage = MyPlayer.Instance.baseDamage * this.damageMultiplier * 1.75f - 9f;
            projectile.Set(pos, damage, 0.85f, this.damageSource, PoolManager.Instance.angrySoulPool, 0, 1, 3.5f, this.range);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x4661E0 VA: 0x1804661E0
        public ItemSoulHarvester(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.SoulHarvester).ToString();
            this.damageSource = text1;
            this.numProjectiles = 2;
            this.range = 50.0f;
            Dictionary<GameObject, ItemProjectile> dictionary21 = new Dictionary<GameObject, ItemProjectile>(100);
            this.projectileLookup = dictionary21;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x465940 VA: 0x180465940 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            int num1 = this.numProjectiles;
            object obj4 = (object)(num1);
            string text1 = string.Format("{0}", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
    }
}
