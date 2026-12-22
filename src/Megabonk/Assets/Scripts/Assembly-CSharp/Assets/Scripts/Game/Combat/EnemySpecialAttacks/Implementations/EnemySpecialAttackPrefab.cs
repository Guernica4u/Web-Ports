using System.Linq;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5764

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{

    public abstract partial class EnemySpecialAttackPrefab : MonoBehaviour
    {
        public GameObject attackEffectPrefab; // 0x20
        public EEnemyAttack eAttack; // 0x28
        [global::System.NonSerialized] public EnemySpecialAttack __field_specialAttack; // 0x30
        [global::System.NonSerialized] public Enemy enemy; // 0x38
        [global::System.NonSerialized] public CircleWarning circleWarning; // 0x40
        [global::System.NonSerialized] public bool isActive; // 0x48
        public EnemySpecialAttack specialAttack
        {
            // RVA: 0x3A0E60 VA: 0x1803A0E60
            get
            {
                return this.__field_specialAttack;
            }
            // RVA: 0x3A5070 VA: 0x1803A5070
            set
            {
                this.__field_specialAttack = value;
            }
        }
        // RVA: 0x4AAE70 VA: 0x1804AAE70
        public void Set(EnemySpecialAttack attack, Enemy enemy)
        {
            this.isActive = true;
            this.__field_specialAttack = attack;
            this.enemy = enemy;
            this.Init();
        }
        public abstract void Init();
        // RVA: 0x4AA9E0 VA: 0x1804AA9E0
        public void CreateWarningSphere(Vector3 pos, Action completeAction)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
                if (enemySpecialAttack1 != null)
                {
                    if (EffectManager.Instance == null)
                    {
                        EffectManager effectManager1 = EffectManager.Instance;
                    }
                    else
                    {
                        var obj7 = pos.x;
                        float real1 = pos.z;
                        float real2 = pos.x;
                        float real3 = pos.y;
                        float real4 = pos.x;
                        float real5 = pos.y;
                        CircleWarning circleWarning1 = (EffectManager.Instance).WarningSphere(new Vector3 { x = real2, y = real3, z = real1 }, enemySpecialAttack1.attackRadius, enemySpecialAttack1.attackChargeTime, completeAction);
                        this.circleWarning = circleWarning1;
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4AA8E0 VA: 0x1804AA8E0
        public bool CreateWarningHitscan(Vector3 pos, Vector3 dir, float distance, Action completeAction)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
                if (enemySpecialAttack1 != null)
                {
                    if (EffectManager.Instance == null)
                    {
                        EffectManager effectManager1 = EffectManager.Instance;
                    }
                    else
                    {
                        var obj9 = dir.x;
                        float real1 = dir.z;
                        float real2 = pos.z;
                        var obj11 = pos.x;
                        float real3 = enemySpecialAttack1.attackChargeTime;
                        float real5 = dir.x;
                        float real6 = dir.y;
                        float real7 = pos.x;
                        float real8 = pos.y;
                        float real9 = dir.x;
                        float real10 = dir.y;
                        float real11 = pos.x;
                        float real12 = pos.y;
                        bool flag1 = (EffectManager.Instance).WarningTube(new Vector3 { x = real7, y = real8, z = real2 }, new Vector3 { x = real5, y = real6, z = real1 }, enemySpecialAttack1.attackRadius, distance, real3, completeAction);
                        return flag1;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4AAB20 VA: 0x1804AAB20
        public GameObject GetEffectPrefab()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 == null)
            {
                throw new NullReferenceException();
            }
            return poolManager1.GetEnemyAttackFx(this); /* tail */
        }
        // RVA: 0x4AA790 VA: 0x1804AA790
        public void Awake()
        {
            Enemy.A_EnemyReleasedFromPool += this.OnEnemyDied;
        }
        // RVA: 0x4AAB90 VA: 0x1804AAB90
        public void OnDestroy()
        {
            Enemy.A_EnemyReleasedFromPool -= this.OnEnemyDied;
        }
        // RVA: 0x4AACE0 VA: 0x1804AACE0 Slot: 5
        public virtual void OnEnemyDied(Enemy enemy)
        {
            Enemy enemy1 = this.enemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(enemy == enemy1))
            {
                return;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeSelf))
                {
                    return;
                }
                if (!this.isActive)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                PoolManager poolManager1 = PoolManager.Instance;
                if (poolManager1 != null)
                {
                    poolManager1.ReturnEnemyAttack(this);
                    this.isActive = false;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AADD0 VA: 0x1804AADD0
        public void ReturnToPool()
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeSelf))
                {
                    return;
                }
                if (!this.isActive)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                PoolManager poolManager1 = PoolManager.Instance;
                if (poolManager1 != null)
                {
                    poolManager1.ReturnEnemyAttack(this);
                    this.isActive = false;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AAEC0 VA: 0x1804AAEC0
        public IEnumerator WaitForSecondsCustom(float time)
        {
            EnemySpecialAttackPrefab._WaitForSecondsCustom_d__18 obj3 = (global::Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations.EnemySpecialAttackPrefab._WaitForSecondsCustom_d__18)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations.EnemySpecialAttackPrefab._WaitForSecondsCustom_d__18));
            obj3.time = time;
            obj3.__1__state = 0;
            return obj3;
        }
        // RVA: 0x4AAAB0 VA: 0x1804AAAB0
        public DcFlags GetDamageFlags()
        {
            if (this.enemy == null)
            {
                var obj1 = this.enemy;
            }
            else
            {
                Enemy enemy1;
                if ((bool)(((int)(this.enemy.enemyFlag) & (int)(32)) != 0))
                {
                    return unchecked((DcFlags)(11));
                }
                if (this.enemy == null)
                {
                    enemy1 = this.enemy;
                }
                else
                {
                    EnemyData enemyData1 = this.enemy.__field_enemyData;
                    if (enemyData1 == null)
                    {
                        enemy1 = this.enemy;
                    }
                    else
                    {
                        return unchecked((DcFlags)((((this.enemy.__field_enemyData).enemyName != EEnemy.GhostKing) ? 3 : 11)));
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public EnemySpecialAttackPrefab() : base()
        {
            {} return;
        }

        // iterator state machine for WaitForSecondsCustom (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _WaitForSecondsCustom_d__18 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public float time; // 0x20
            public float _timer_5__2; // 0x24
            object IEnumerator<object>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public _WaitForSecondsCustom_d__18(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BE800 VA: 0x1804BE800 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this._timer_5__2 = 0f;
                }
                else if (state != 1)
                {
                    return false;
                }
                this.__1__state = -1;
                if (!(this.time > this._timer_5__2)) return false;
                this.__2__current = null;
                this._timer_5__2 += MyTime.deltaTime;
                this.__1__state = 1;
                return true;
            }
            // RVA: 0x4BE8C0 VA: 0x1804BE8C0 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
