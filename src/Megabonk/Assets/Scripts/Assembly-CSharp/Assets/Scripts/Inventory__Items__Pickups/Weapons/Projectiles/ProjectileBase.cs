using UnityEngine.Pool;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5563

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public abstract partial class ProjectileBase : MonoBehaviour
    {
        public WeaponBase weaponBase; // 0x20
        [global::System.NonSerialized] public WeaponAttack weaponAttack; // 0x28
        public float projectileRadius; // 0x30
        [global::System.NonSerialized] public float baseProjectileRadius; // 0x34
        public Vector3 direction; // 0x38
        public int bounces; // 0x44
        public int maxBounces; // 0x48
        [global::System.NonSerialized] public bool timedOut; // 0x4c
        [global::System.NonSerialized] public float expirationTime; // 0x50
        [global::System.NonSerialized] public float projectileSpeed; // 0x54
        public static RaycastHit[] raycastBuffer; // static @0x0
        [global::System.NonSerialized] public Collider lastHitEnemy; // 0x58
        [global::System.NonSerialized] public HashSet<Collider> hitEnemies; // 0x60
        // RVA: 0x42C870 VA: 0x18042C870
        public void Set(WeaponBase weaponBase, WeaponAttack weaponAttack, int projectileIndex)
        {
            if (((0f) >= (this.baseProjectileRadius)) != false)
            {
                this.baseProjectileRadius = this.projectileRadius;
                float real1 = this.projectileRadius;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                this.bounces = 0;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                if (weaponBase != null)
                {
                    object obj10;
                    if (weaponBase.weaponStats == null)
                    {
                        obj10 = weaponBase.weaponStats;
                    }
                    else
                    {
                        float real2 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(45)))];
                        float real3 = PlayerStats.GetStat(EStat.ProjectileBounces);
                        int num1 = (real3 >= -2147483648f && real3 < 2147483648f ? unchecked((int)real3) : int.MinValue);
                        this.timedOut = false;
                        this.lastHitEnemy = null;
                        this.maxBounces = num1 + (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                        if (this.hitEnemies == null)
                        {
                            obj10 = this.hitEnemies;
                        }
                        else
                        {
                            this.hitEnemies.Clear();
                            this.weaponBase = weaponBase;
                            this.weaponAttack = weaponAttack;
                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                            WeaponBase weaponBase1 = this.weaponBase;
                            float real4 = MyTime.time;
                            if (weaponBase1 != null)
                            {
                                if (weaponBase1.weaponStats == null)
                                {
                                    obj10 = weaponBase1.weaponStats;
                                }
                                else
                                {
                                    object obj12;
                                    float real5 = weaponBase1.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(10)))];
                                    float real6 = PlayerStats.GetStat(EStat.DurationMultiplier);
                                    if (weaponBase1.weaponData == null)
                                    {
                                        obj12 = weaponBase1.weaponData;
                                    }
                                    else
                                    {
                                        float real7 = weaponBase1.weaponData.maxDuration;
                                        float real8 = (real7 > 0f) == false ? real6 * real5 : ((real6 * real5) > (real7)) == false ? real6 * real5 : real7;
                                        this.expirationTime = real4 + real8;
                                        if (weaponBase.weaponStats == null)
                                        {
                                            obj12 = weaponBase1.weaponData;
                                            obj10 = weaponBase.weaponStats;
                                        }
                                        else
                                        {
                                            float real9 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(11)))];
                                            float real10 = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
                                            this.projectileSpeed = real10 * real9;
                                            if (weaponAttack != null)
                                            {
                                                float real11 = this.baseProjectileRadius;
                                                float real12 = weaponAttack.GetSize();
                                                this.projectileRadius = real12 * real11;
                                                if (this.TryInit(projectileIndex))
                                                {
                                                    weaponAttack.SuccessfullySpawnedProjectile(this);
                                                    this.CheckSpawnCollision();
                                                    return;
                                                }
                                                GameObject gameObject2 = this.gameObject;
                                                if (gameObject2 != null)
                                                {
                                                    if (!(gameObject2.activeInHierarchy))
                                                    {
                                                        return;
                                                    }
                                                    GameObject gameObject3 = this.gameObject;
                                                    if (gameObject3 != null)
                                                    {
                                                        gameObject3.SetActive(false);
                                                        if (this.weaponAttack == null)
                                                        {
                                                            obj10 = this.weaponAttack;
                                                        }
                                                        else
                                                        {
                                                            this.weaponAttack.ProjectileDone(this);
                                                            return;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x42BCE0 VA: 0x18042BCE0
        public float GetDuration()
        {
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            if (weaponBase1 != null)
            {
                if (weaponBase1.weaponStats == null)
                {
                    Dictionary<EStat, float> dictionary21 = weaponBase1.weaponStats;
                }
                else
                {
                    float real1 = weaponBase1.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(10)))];
                    float real2 = PlayerStats.GetStat(EStat.DurationMultiplier);
                    if (weaponBase1.weaponData == null)
                    {
                        WeaponData weaponData1 = weaponBase1.weaponData;
                    }
                    else
                    {
                        float real3 = weaponBase1.weaponData.maxDuration;
                        float real4 = (real3 > 0f) == false ? real2 * real1 : ((real2 * real1) > (real3)) == false ? real2 * real1 : real3;
                        return real4;
                    }
                }
            }
            throw new NullReferenceException();
        }
        public abstract bool TryInit(int projectileIndex);
        // RVA: 0x42BBD0 VA: 0x18042BBD0
        public void FixedUpdate()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            this.MyFixedUpdate();
            this.StepMovement();
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            if (this.timedOut)
            {
                return;
            }
            float real1 = MyTime.time;
            if (((real1) >= (this.expirationTime)) == false)
            {
                return;
            }
            this.timedOut = true;
            this.ProjectileDone(); return;
        }
        // RVA: 0x42B9E0 VA: 0x18042B9E0 Slot: 5
        public virtual void CheckSpawnCollision()
        {
            Collider[] colliders;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
            if (count <= 0) return;
            this.CheckCollision(colliders[0], Vector3.zero);
        }
        public abstract Vector3 GetMovementDirection();
        // RVA: 0x42CBD0 VA: 0x18042CBD0 Slot: 7
        public virtual void StepMovement()
        {
            Collider[] enemies;
            Vector3 position = this.transform.position;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out enemies);
            bool collided = false;
            for (int i = 0; i < count; i++)
            {
                if (this.CheckCollision(enemies[i], Vector3.zero))
                {
                    collided = true;
                    break;
                }
            }

            Vector3 direction = this.GetMovementDirection().normalized;
            if (!collided)
            {
                int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, ProjectileBase.raycastBuffer,
                    this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
                if (hits > 0)
                {
                    this.CheckCollision(ProjectileBase.raycastBuffer[0].collider, ProjectileBase.raycastBuffer[0].normal);
                }
            }

            Transform transform = this.transform;
            Vector3 current = transform.position;
            transform.position = new Vector3(current.x + direction.x * this.projectileSpeed,
                current.y + direction.y * this.projectileSpeed,
                current.z + direction.z * this.projectileSpeed);
        }
        // RVA: 0x42D020 VA: 0x18042D020
        public void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            this.MyUpdate();
        }
        // RVA: 0x42BB30 VA: 0x18042BB30
        public void CheckTimeout()
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            if (this.timedOut)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.expirationTime)) == false)
            {
                return;
            }
            this.timedOut = true;
            this.ProjectileDone(); return;
        }
        // RVA: 0x42C800 VA: 0x18042C800
        public void ProjectileDone()
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                GameObject gameObject2 = this.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(false);
                    if (this.weaponAttack == null)
                    {
                        WeaponAttack weaponAttack1 = this.weaponAttack;
                    }
                    else
                    {
                        this.weaponAttack.ProjectileDone(this); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        public abstract void MyFixedUpdate();
        public abstract void MyUpdate();
        // RVA: 0x42B880 VA: 0x18042B880 Slot: 10
        public virtual bool CheckCollision(Collider collider, Vector3 normal)
        {
            int layer = collider.gameObject.layer;
            if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object"))
            {
                this.HitOther(collider, normal);
                return true;
            }
            if (layer == LayerMask.NameToLayer("Enemy"))
            {
                return this.HitEnemy(collider, normal);
            }
            return false;
        }
        // RVA: 0x42BDB0 VA: 0x18042BDB0 Slot: 11
        public virtual bool HitEnemy(Collider collider, Vector3 normal)
        {
            if (this.lastHitEnemy == collider) return false;
            if (this.hitEnemies.Contains(collider)) return false;

            bool found = EnemyManager.Instance.collidersToEnemies.TryGetValue(collider, out Enemy enemy);
            if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
            if (enemy != null && enemy.IsDeadOrDyingNextFrame()) return false;
            if (!found) return false;
            if (enemy.IsDead()) return false;

            this.lastHitEnemy = collider;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, this.GetMovementDirection().normalized, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            if (enemy.IsDead()) this.lastHitEnemy = null;

            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);

            int bounces = this.bounces;
            this.bounces = bounces + 1;
            if (bounces >= this.maxBounces) this.ProjectileDone();

            if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.Bounce)
            {
                if (this.weaponBase.weaponData.canBounce)
                {
                    this.FindMovementDirection();
                    if (1e-10f > this.direction.sqrMagnitude)
                    {
                        this.ProjectileDone();
                        return true;
                    }
                }
            }
            else if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.Pierce)
            {
                this.hitEnemies.Add(collider);
            }
            return true;
        }
        public abstract void FindMovementDirection();
        // RVA: 0x42C260 VA: 0x18042C260 Slot: 13
        public virtual void HitOther(Collider collider, Vector3 normal)
        {
            WeaponAttack weaponAttack = this.weaponAttack;
            Vector3 hitPos = collider.ClosestPointOnBounds(this.transform.position);
            Vector3 direction = this.GetMovementDirection();
            weaponAttack.ProjectileHit(hitPos, direction, false, true);

            if (this.weaponBase.weaponData.canBounce)
            {
                int bounces = this.bounces;
                this.bounces = bounces + 1;
                if (bounces < this.maxBounces)
                {
                    direction = this.GetMovementDirection();
                    this.transform.position -= direction * this.projectileSpeed;

                    if (1e-10f > normal.sqrMagnitude)
                    {
                        Ray ray = new Ray(this.transform.position, direction.normalized);
                        if (Physics.Raycast(ray, out RaycastHit hit, 999f, (int)GameManager.Instance.whatIsProjectileRaycast))
                        {
                            normal = hit.normal;
                        }
                    }

                    if (1e-10f > normal.sqrMagnitude)
                    {
                        this.transform.position += direction * this.projectileSpeed;
                        return;
                    }

                    float dot = normal.y * direction.y + normal.x * direction.x + normal.z * direction.z;
                    this.direction.x = direction.x + normal.x * (dot * -2f);
                    this.direction.y = direction.y + normal.y * (dot * -2f);
                    this.direction.z = direction.z + normal.z * (dot * -2f);
                    return;
                }
            }

            if (!this.gameObject.activeInHierarchy) return;
            this.gameObject.SetActive(false);
            this.weaponAttack.ProjectileDone(this);
        }
        // RVA: 0x42D130 VA: 0x18042D130
        public ProjectileBase() : base()
        {
            this.projectileRadius = 0.5f;
            HashSet<Collider> hashSet11 = new HashSet<Collider>();
            this.hitEnemies = hashSet11;
            {} return;
        }
        // RVA: 0x42D090 VA: 0x18042D090
        static ProjectileBase()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            RaycastHit[] raycastHitArray1 = new RaycastHit[EnemyManager.maxNumEnemiesPooled + 1];
            ProjectileBase.raycastBuffer = raycastHitArray1;
        }
    }
}
