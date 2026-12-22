using System.Collections;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5550

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public partial class Firefield : MonoBehaviour
    {
        [global::System.NonSerialized] public float collisionCooldown; // 0x20
        [global::System.NonSerialized] public float spawnTime; // 0x24
        [global::System.NonSerialized] public float aliveTime; // 0x28
        [global::System.NonSerialized] public float spawnRadius; // 0x2c
        [global::System.NonSerialized] public Vector3 normal; // 0x30
        [global::System.NonSerialized] public WeaponBase weaponBase; // 0x40
        [global::System.NonSerialized] public float damage; // 0x48
        [global::System.NonSerialized] public string damageSource; // 0x50
        [global::System.NonSerialized] public DamageContainer recycledDx; // 0x58
        [global::System.NonSerialized] public float nextCheckDamageTime; // 0x60
        public static Dictionary<Collider, int> numTimesEnemiesHitThisTick; // static @0x0
        public static bool hasDamage; // static @0x8
        public static float damageThisTick; // static @0xc
        [global::System.NonSerialized] public float visualRadius; // 0x64
        [global::System.NonSerialized] public float desiredVisualRadius; // 0x68
        // RVA: 0x41E8E0 VA: 0x18041E8E0
        public void Set(Vector3 pos, Vector3 fallbackPos, float radius, float duration, float damage, WeaponBase weaponBase, string damageSource)
        {
            this.damageSource = damageSource;
            this.weaponBase = weaponBase;
            this.spawnRadius = radius;
            this.damage = Mathf.Clamp(damage, 1f, float.MaxValue);
            this.transform.position = pos;

            RaycastHit hit = default;
            if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 9999f, GameManager.Instance.whatIsGroundAndObjects))
            {
                this.transform.position = hit.point + hit.normal * 0.05f;
                this.normal = hit.normal.normalized;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.forward, hit.normal).normalized;
                this.transform.rotation = Quaternion.LookRotation(projected, hit.normal);
            }
            else
            {
                this.transform.position = fallbackPos + Vector3.up * 0.05f;
            }

            this.transform.localScale = Vector3.zero;
            this.aliveTime = duration;
            this.spawnTime = MyTime.time;
        }
        // RVA: 0x41E280 VA: 0x18041E280
        public void FixedUpdate()
        {
            if ((object)this.weaponBase == null && MyTime.time > this.aliveTime + this.spawnTime)
            {
                this.gameObject.SetActive(false);
                PoolManager.Instance.firefieldPool.Release(this.gameObject);
            }
            this.CheckDamage();
        }
        // RVA: 0x41E5A0 VA: 0x18041E5A0
        public bool IsWeaponAttack()
        {
            return (object)this.weaponBase != null;
        }
        // RVA: 0x41E5B0 VA: 0x18041E5B0
        public void LateUpdate()
        {
            this.TryPopDamage();
            RuntimeHelpers.RunClassConstructor(typeof(Firefield).TypeHandle);
            float real1 = Firefield.damageThisTick;
            if (((real1) > (0f)) != false)
            {
                Firefield.damageThisTick = 0.0f;
            }
        }
        // RVA: 0x41DFA0 VA: 0x18041DFA0
        public void CheckDamage()
        {
            if (this.nextCheckDamageTime > MyTime.time) return;
            this.nextCheckDamageTime = MyTime.time + this.collisionCooldown;

            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.GetHitboxRadius(), out Collider[] colliders);
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                if (!Firefield.numTimesEnemiesHitThisTick.ContainsKey(colliders[i]))
                    Firefield.numTimesEnemiesHitThisTick.Add(colliders[i], 0);
                Firefield.numTimesEnemiesHitThisTick[colliders[i]]++;
                Firefield.hasDamage = true;
            }
        }
        // RVA: 0x41EF60 VA: 0x18041EF60
        public void TryPopDamage()
        {
            if (!Firefield.hasDamage) return;
            Firefield.hasDamage = false;

            int hitIndex = 0;
            foreach (KeyValuePair<Collider, int> entry in Firefield.numTimesEnemiesHitThisTick)
            {
                bool found = EnemyManager.Instance.collidersToEnemies.TryGetValue(entry.Key, out Enemy enemy);
                if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
                if (enemy != null && enemy.IsDeadOrDyingNextFrame()) continue;
                if (!found) continue;

                Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
                DamageContainer damageContainer;
                if (this.weaponBase != null)
                {
                    damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
                    damageContainer.damage *= (float)entry.Value;
                    enemy.DamageFromPlayerWeapon(damageContainer);
                }
                else
                {
                    this.recycledDx.Reuse(0f, this.damageSource);
                    this.recycledDx.damage = this.damage;
                    this.recycledDx.element = EElement.Fire;
                    this.recycledDx.enemy = enemy;
                    this.recycledDx.damage *= (float)entry.Value;
                    enemy.DamageFromPlayerWeapon(this.recycledDx);
                    damageContainer = this.recycledDx;
                }
                Firefield.damageThisTick += damageContainer.damage;
                EffectManager.Instance.EnemyHitEffect(
                    enemy.GetCenterPosition() + UnityEngine.Random.insideUnitSphere * 0.5f,
                    direction, enemy != null, EWeapon.Flamewalker, null, hitIndex == 0);
                hitIndex++;
            }
            Firefield.numTimesEnemiesHitThisTick.Clear();
        }
        // RVA: 0x41E4A0 VA: 0x18041E4A0
        public float GetEffectiveRadius()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return (1.0f - (MyTime.time - this.spawnTime) / this.aliveTime) * this.spawnRadius;
        }
        // RVA: 0x41E520 VA: 0x18041E520
        public float GetHitboxRadius()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return (1.0f - (MyTime.time - this.spawnTime) / this.aliveTime) * this.spawnRadius + 0.5f;
        }
        // RVA: 0x41F730 VA: 0x18041F730
        public void Update()
        {
            Transform transform1 = this.transform;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.localScale;
                float real1 = Vector3.one.x;
                float real2 = vector31.z;
                float real3 = Vector3.one.y;
                float real4 = Vector3.one.x;
                float real5 = vector31.x;
                float real6 = vector31.y;
                float real7 = Vector3.one.z;
                Vector3 vector32 = Vector3.one;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real8 = (MyTime.time - this.spawnTime) / this.aliveTime;
                float real9 = (1.0f - real8) * this.spawnRadius;
                float real10 = ((1.0f - (MyTime.time - this.spawnTime) / this.aliveTime) * this.spawnRadius * vector32).x;
                float real11 = Time.deltaTime;
                float real12 = (0f > real11 * 18.0f) == true ? 0f : ((real11 * 18.0f) > (1.0f)) == false ? real11 * 18.0f : 1.0f;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = (real10 - real5) * real12 + real5, y = (real9 * real3 - real6) * real12 + real6, z = (real9 * real7 - real2) * real12 + real2 };
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41E640 VA: 0x18041E640
        public void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(this.transform.position + Vector3.up * this.GetEffectiveRadius(), this.GetEffectiveRadius());
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(this.transform.position + this.normal * this.GetEffectiveRadius(), this.GetEffectiveRadius());
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(this.transform.position + this.normal * this.GetHitboxRadius(), this.GetHitboxRadius());
        }
        // RVA: 0x41F9B0 VA: 0x18041F9B0
        public Firefield() : base()
        {
            this.collisionCooldown = 0.4f;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            this.recycledDx = damageContainer1;
            {} return;
        }
        // RVA: 0x41F920 VA: 0x18041F920
        static Firefield()
        {
            Dictionary<Collider, int> dictionary21 = new Dictionary<Collider, int>();
            Firefield.numTimesEnemiesHitThisTick = dictionary21;
        }
    }
}
