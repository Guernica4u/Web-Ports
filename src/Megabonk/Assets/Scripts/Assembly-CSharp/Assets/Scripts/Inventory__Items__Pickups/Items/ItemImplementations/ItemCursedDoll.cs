using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5623

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemCursedDoll : ItemBase
    {
        [global::System.NonSerialized] public int maxNumCursedEnemies; // 0x30
        [global::System.NonSerialized] public float damageMaxHpPercentage; // 0x34
        [global::System.NonSerialized] public int enemiesCursedPerDoll; // 0x38
        [global::System.NonSerialized] public int maxNumCursesPerCheck; // 0x3c
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x40
        [global::System.NonSerialized] public string damageSource; // 0x48
        [global::System.NonSerialized] public HashSet<Enemy> cursedEnemies; // 0x50
        [global::System.NonSerialized] public float attackCooldown; // 0x58
        [global::System.NonSerialized] public float nextAttackTime; // 0x5c
        // RVA: 0x43FC60 VA: 0x18043FC60 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.enemiesCursedPerDoll;
            int num2 = this.amount;
            this.maxNumCursedEnemies = num1 * num2;
        }
        // RVA: 0x43FC70 VA: 0x18043FC70 Slot: 7
        public override void Tick()
        {
            if (this.nextAttackTime > MyTime.time) return;
            this.nextAttackTime = MyTime.time + this.attackCooldown;
            if (this.cursedEnemies.Count >= this.maxNumCursedEnemies)
            {
                foreach (Enemy enemy in this.cursedEnemies)
                {
                    if (enemy == null) continue;
                    if (enemy.IsDead()) continue;
                    GameObject fx = PoolManager.Instance.cursedHitPool.Get();
                    if (fx != null) fx.transform.position = enemy.GetHeadPosition();
                    float damage = enemy.IsBoss() ? MyPlayer.Instance.baseDamage * 0.7f : enemy.maxHp * this.damageMaxHpPercentage;
                    this.reuseDc.damage = damage;
                    this.reuseDc.enemy = enemy;
                    this.reuseDc.damageEffect = EDamageEffect.Cursed;
                    enemy.DamageFromPlayerOther(this.reuseDc);
                }
                this.cursedEnemies.RemoveWhere(e => e == null || e.IsDead());
                return;
            }
            foreach (Enemy enemy in EnemyManager.Instance.enemies.Values)
            {
                if (enemy == null) continue;
                if (enemy.IsDead()) continue;
                GameObject fx = PoolManager.Instance.cursedHitPool.Get();
                if (fx != null) fx.transform.position = enemy.GetHeadPosition();
                float damage = enemy.IsBoss() ? MyPlayer.Instance.baseDamage * 0.7f : enemy.maxHp * this.damageMaxHpPercentage;
                this.reuseDc.damage = damage;
                this.reuseDc.enemy = enemy;
                this.reuseDc.damageEffect = EDamageEffect.Cursed;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            this.cursedEnemies.RemoveWhere(e => e == null || e.IsDead());
        }
        // RVA: 0x43FBE0 VA: 0x18043FBE0
        public void OnEnemyDied(Enemy enemy)
        {
            HashSet<Enemy> hashSet11;
            if (this.cursedEnemies == null)
            {
                hashSet11 = this.cursedEnemies;
            }
            else
            {
                if (!(this.cursedEnemies.Contains(enemy)))
                {
                    return;
                }
                if (this.cursedEnemies == null)
                {
                    hashSet11 = this.cursedEnemies;
                }
                else
                {
                    bool flag2 = this.cursedEnemies.Remove(enemy);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43FA90 VA: 0x18043FA90 Slot: 4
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
        // RVA: 0x43F7D0 VA: 0x18043F7D0 Slot: 5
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
        // RVA: 0x440450 VA: 0x180440450
        public ItemCursedDoll(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damageMaxHpPercentage = 0.3f;
            this.enemiesCursedPerDoll = 2;
            this.maxNumCursesPerCheck = 5;
            Type type1 = typeof(EItem);
            string text1 = (EItem.CursedDoll).ToString();
            DamageContainer damageContainer1 = new DamageContainer(1.0f, text1);
            this.reuseDc = damageContainer1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.CursedDoll).ToString();
            this.damageSource = text2;
            HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
            this.cursedEnemies = hashSet11;
            this.attackCooldown = 1.0f;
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
        // RVA: 0x43F920 VA: 0x18043F920 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.damageMaxHpPercentage * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}%", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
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
                            string text2 = localizedString.GetLocalizedString(objectArray1);
                            return text2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }

        [Serializable]
        public sealed partial class __c
        {
            public static ItemCursedDoll.__c __9; // static @0x0
            public static Predicate<Enemy> __9__10_0; // static @0x8
            // RVA: 0x44EEC0 VA: 0x18044EEC0
            static __c()
            {
                ItemCursedDoll.__c obj1 = new ItemCursedDoll.__c();
                ItemCursedDoll.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x44EE50 VA: 0x18044EE50
            public bool _Tick_b__10_0(Enemy enemy)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(enemy == null))
                {
                    if (enemy == null)
                    {
                        throw new NullReferenceException();
                    }
                    return enemy.IsDead(); /* tail */
                }
                return true;
            }
        }
    }
}
