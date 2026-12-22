using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5720

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra
{

    public partial class BullseyeMarker : MonoBehaviour
    {
        [global::System.NonSerialized] public Enemy markedEnemy; // 0x20
        [global::System.NonSerialized] public float doneAtTime; // 0x28
        // RVA: 0x46DFA0 VA: 0x18046DFA0
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate2 = Delegate.Combine(action21, action22);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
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
        // RVA: 0x46E3D0 VA: 0x18046E3D0
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate2 = Delegate.Remove(action21, action22);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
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
        // RVA: 0x46E690 VA: 0x18046E690
        public void Set(Enemy enemy, float duration)
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            this.markedEnemy = enemy;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.doneAtTime = duration + MyTime.time;
        }
        // RVA: 0x46E740 VA: 0x18046E740
        public void Update()
        {
            if (MyTime.time > this.doneAtTime)
            {
                this.Cleanup();
                return;
            }
            Transform t = this.transform;
            t.position = this.markedEnemy.GetCenterPosition();

            // face the marker away from the camera, then spin it around its forward axis
            Vector3 direction = t.position - PlayerCamera.Instance.transform.position;
            Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
            Quaternion spin = Quaternion.AngleAxis(Time.time * 90f, Vector3.forward);
            t.rotation = look * spin;
        }
        // RVA: 0x46E610 VA: 0x18046E610
        public void OnEnemyReleasedFromPool(Enemy enemy)
        {
            Enemy enemy1 = this.markedEnemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemy == enemy1)
            {
                this.Cleanup();
            }
        }
        // RVA: 0x46E610 VA: 0x18046E610
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            Enemy enemy1 = this.markedEnemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemy == enemy1)
            {
                this.Cleanup();
            }
        }
        // RVA: 0x46E1E0 VA: 0x18046E1E0
        public void Cleanup()
        {
            if (!this.gameObject.activeInHierarchy) return;
            this.gameObject.SetActive(false);
            PoolManager.Instance.bullseyePool.Release(this.gameObject);
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public BullseyeMarker() : base()
        {
            {} return;
        }
    }
}
