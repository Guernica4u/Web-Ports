using System.Collections;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5759

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    public partial class SpecialAttackController
    {
        public static bool enabled; // static @0x0
        [global::System.NonSerialized] public HashSet<EnemySpecialAttack> attacks; // 0x10
        [global::System.NonSerialized] public Dictionary<EnemySpecialAttack, float> cooldowns; // 0x18
        [global::System.NonSerialized] public float updateRate; // 0x20
        [global::System.NonSerialized] public float nextCheckTime; // 0x24
        [global::System.NonSerialized] public Enemy enemy; // 0x28
        [global::System.NonSerialized] public bool isAttacking; // 0x30
        [global::System.NonSerialized] public float attackOverAtTime; // 0x34
        [global::System.NonSerialized] public EnemySpecialAttack currentAttack; // 0x38
        // RVA: 0x4858C0 VA: 0x1804858C0
        public SpecialAttackController(Enemy enemy)
        {
            this.updateRate = 1f;
            this.enemy = enemy;
            this.nextCheckTime = MyTime.time + 3f + (float)MyRandom.random.NextDouble() * this.updateRate + (float)MyRandom.random.NextDouble() * 5f;
            this.attacks = new HashSet<EnemySpecialAttack>();
            this.cooldowns = new Dictionary<EnemySpecialAttack, float>();
            foreach (EnemySpecialAttack attack in enemy.__field_enemyData.specialAttacks)
            {
                this.attacks.Add(attack);
                this.cooldowns.Add(attack, MyTime.time + attack.initialCooldown);
            }
        }
        // RVA: 0x4850B0 VA: 0x1804850B0
        public void Tick()
        {
            if (!SpecialAttackController.enabled) return;
            if (GameManager.Instance.IsTimeFreeze()) return;
            if (this.isAttacking)
            {
                if (!(MyTime.time > this.attackOverAtTime)) return;
                this.isAttacking = false;
                this.enemy.EndSpecialAttack();
                this.nextCheckTime = MyTime.time + this.currentAttack.nextSpecialAttackCooldown;
                return;
            }
            if (this.enemy.IsTeleporting()) return;
            if (this.nextCheckTime > MyTime.time) return;
            if (this.enemy.state != EEnemyState.Default) return;
            this.nextCheckTime = MyTime.time + this.updateRate;
            foreach (EnemySpecialAttack attack in this.attacks.OrderBy(a => a.priority).ThenBy(_ => MyRandom.random.Next()))
            {
                if (Application.isEditor && !attack.isEnabled) continue;
                if (this.cooldowns[attack] > MyTime.time) continue;
                if (this.enemy.enemyMovement.distanceToTarget > attack.triggerDistance) continue;
                this.UseSpecialAttack(attack);
                return;
            }
        }
        // RVA: 0x485650 VA: 0x180485650
        public void UseSpecialAttack(EnemySpecialAttack attack)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 != null)
            {
                GameObject gameObject1 = poolManager1.GetEnemyAttack(attack);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 == null)
                {
                    if (attack != null)
                    {
                        string text1 = string.Concat("Attasck prefab was null, pool is too small? Attack: ", attack.attackName);
                        object obj10 = null;
                        return;
                    }
                }
                else
                {
                    if (gameObject1 != null)
                    {
                        EnemySpecialAttackPrefab enemySpecialAttackPrefab1 = gameObject1.GetComponent<EnemySpecialAttackPrefab>();
                        if (enemySpecialAttackPrefab1 != null)
                        {
                            enemySpecialAttackPrefab1.Set(attack, this.enemy);
                            this.isAttacking = true;
                            this.currentAttack = attack;
                            if (this.enemy == null)
                            {
                                var obj12 = this.enemy;
                            }
                            else
                            {
                                this.enemy.StartSpecialAttack();
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                if (attack != null)
                                {
                                    this.attackOverAtTime = MyTime.time + attack.attackChargeTime + attack.endLag;
                                    float real1 = attack.attackCooldownMax;
                                    float real2;
                                    if (((real1) > (attack.attackCooldown)) == false)
                                    {
                                        real2 = attack.attackCooldown;
                                    }
                                    else
                                    {
                                        float real3 = attack.attackCooldown;
                                        float real4 = UnityEngine.Random.Range(attack.attackCooldown, real1);
                                        real2 = real4;
                                    }
                                    Dictionary<EnemySpecialAttack, float> dictionary21 = this.cooldowns;
                                    if (dictionary21 != null)
                                    {
                                        float real5 = real2 + MyTime.time;
                                        dictionary21[attack] = real2 + MyTime.time;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x485020 VA: 0x180485020
        public void FinishAttack()
        {
            object obj1;
            this.isAttacking = false;
            if (this.enemy == null)
            {
                obj1 = this.enemy;
            }
            else
            {
                this.enemy.EndSpecialAttack();
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (this.currentAttack == null)
                {
                    obj1 = this.currentAttack;
                }
                else
                {
                    this.nextCheckTime = MyTime.time + this.currentAttack.nextSpecialAttackCooldown;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x485880 VA: 0x180485880
        static SpecialAttackController()
        {
            SpecialAttackController.enabled = true;
        }

        [Serializable]
        public sealed partial class __c
        {
            public static SpecialAttackController.__c __9; // static @0x0
            public static Func<EnemySpecialAttack, int> __9__8_0; // static @0x8
            public static Func<EnemySpecialAttack, int> __9__8_1; // static @0x10
            // RVA: 0x48A300 VA: 0x18048A300
            static __c()
            {
                SpecialAttackController.__c obj1 = new SpecialAttackController.__c();
                SpecialAttackController.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x48A230 VA: 0x18048A230
            public int _Tick_b__8_0(EnemySpecialAttack a)
            {
                if (a == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = a.priority;
                return num1;
            }
            // RVA: 0x48A250 VA: 0x18048A250
            public int _Tick_b__8_1(EnemySpecialAttack _)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                if (MyRandom.random == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = MyRandom.random.Next();
                return num1;
            }
        }
    }
}
