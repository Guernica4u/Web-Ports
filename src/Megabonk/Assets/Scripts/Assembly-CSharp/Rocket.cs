using System.Collections.Generic;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4808

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Rocket : MonoBehaviour
{
    [global::System.NonSerialized] public float damage; // 0x20
    [global::System.NonSerialized] public float spawnedAtTime; // 0x24
    [global::System.NonSerialized] public float projectileSpeed; // 0x28
    public float projectileRadius; // 0x2c
    [global::System.NonSerialized] public float upTime; // 0x30
    [global::System.NonSerialized] public float expirationTime; // 0x34
    [global::System.NonSerialized] public WeaponBase weaponBase; // 0x38
    [global::System.NonSerialized] public bool useGenericPool; // 0x40
    [global::System.NonSerialized] public string damageSource; // 0x48
    public Action A_ProjectileDone; // 0x50
    [global::System.NonSerialized] public Vector3 startDirection; // 0x58
    [global::System.NonSerialized] public Vector3 lastDirection; // 0x64
    [global::System.NonSerialized] public Enemy targetEnemy; // 0x70
    [global::System.NonSerialized] public Vector3 currentDir; // 0x78
    [global::System.NonSerialized] public float nextFindTime; // 0x84
    public static RaycastHit[] raycastBuffer; // static @0x0
    [global::System.NonSerialized] public float procCoefficient; // 0x88
    [global::System.NonSerialized] public DamageContainer reuseDc; // 0x90
    // RVA: 0x4F4220 VA: 0x1804F4220
    public void Set(Vector3 pos, float damage, float procCoefficient, WeaponBase weaponBase, bool useGenericPool, string damageSource)
    {
        this.damageSource = damageSource;
        this.gameObject.SetActive(true);
        this.useGenericPool = useGenericPool;
        this.weaponBase = weaponBase;
        this.damage = damage;
        float speed = weaponBase != null ? WeaponUtility.GetProjectileSpeed(weaponBase) : PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.projectileSpeed = speed * 0.45f;
        this.upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.transform.position = pos;
        this.spawnedAtTime = MyTime.time;
        this.expirationTime = this.spawnedAtTime + 3f;
        this.CheckSpawnCollision();
        this.lastDirection = Vector3.up;
        this.procCoefficient = procCoefficient;
        this.startDirection = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.5f).normalized;
    }
    // RVA: 0x4F3740 VA: 0x1804F3740
    public void FixedUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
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
        float real1 = MyTime.time;
        if (((real1) >= (this.expirationTime)) == false)
        {
            return;
        }
        this.ProjectileDone(); return;
    }
    // RVA: 0x4F3830 VA: 0x1804F3830
    public Vector3 GetMovementDirection()
    {
        if (this.targetEnemy == null || this.targetEnemy.IsDead())
        {
            if (!(this.nextFindTime > MyTime.time))
            {
                this.nextFindTime = MyTime.time + 0.5f;
                this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, 30f, true, null);
            }
        }
        if (this.targetEnemy == null) return this.lastDirection;

        float t = Mathf.Clamp01((MyTime.time - this.spawnedAtTime) / this.upTime);
        Vector3 center = this.targetEnemy.GetCenterPosition();
        Vector3 target = (center - this.transform.position).normalized;
        float k = Mathf.Clamp01(Time.fixedDeltaTime * 10f * this.projectileSpeed);
        Vector3 current = this.currentDir;
        this.currentDir = new Vector3(current.x + (target.x - current.x) * k,
            current.y + (target.y - current.y) * k,
            current.z + (target.z - current.z) * k);

        if (1f - t > 0f)
        {
            Vector3 blend = new Vector3((1f - t) * this.startDirection.x + t * this.currentDir.x,
                (1f - t) * this.startDirection.y + t * this.currentDir.y,
                (1f - t) * this.startDirection.z + t * this.currentDir.z);
            this.lastDirection = blend.normalized;
        }
        else
        {
            this.lastDirection = this.currentDir;
        }
        return this.lastDirection;
    }
    // RVA: 0x4F4210 VA: 0x1804F4210
    public void SetTarget(Enemy targetEnemy)
    {
        this.targetEnemy = targetEnemy;
    }
    // RVA: 0x4F3600 VA: 0x1804F3600
    public void FindTarget()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextFindTime > MyTime.time) == true)
        {
            float real1 = this.nextFindTime;
            return;
        }
        float real2 = MyTime.time + 0.5f;
        this.nextFindTime = real2;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real3 = vector31.z;
        float real4 = vector31.y;
        float real5 = vector31.x;
        float real6 = vector31.x;
        float real7 = vector31.y;
        RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
        Enemy enemy1 = EnemyTargeting.GetRandomEnemyInRadius(new Vector3 { x = real6, y = real7, z = real3 }, 30.0f, true, null);
        this.targetEnemy = enemy1;
    }
    // RVA: 0x4F44D0 VA: 0x1804F44D0 Slot: 4
    public virtual void StepMovement()
    {
        Collider[] enemies;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out enemies);
        bool collided = false;
        for (int i = 0; i < count; i++)
        {
            collided = this.CheckCollision(enemies[i], Vector3.zero);
        }

        Vector3 direction = this.GetMovementDirection().normalized;
        if (!collided)
        {
            int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, Rocket.raycastBuffer,
                this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hits > 0)
            {
                this.CheckCollision(Rocket.raycastBuffer[0].collider, Rocket.raycastBuffer[0].normal);
            }
        }

        this.transform.rotation = Quaternion.LookRotation(direction);
        Transform transform = this.transform;
        Vector3 current = transform.position;
        transform.position = new Vector3(current.x + direction.x * this.projectileSpeed,
            current.y + direction.y * this.projectileSpeed,
            current.z + direction.z * this.projectileSpeed);
    }
    // RVA: 0x4F3420 VA: 0x1804F3420 Slot: 5
    public virtual void CheckSpawnCollision()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;
        this.CheckCollision(colliders[0], Vector3.zero);
    }
    // RVA: 0x4F3300 VA: 0x1804F3300 Slot: 6
    public virtual bool CheckCollision(Collider collider, Vector3 normal)
    {
        int layer = collider.gameObject.layer;
        if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object"))
        {
            this.ProjectileDone();
            return true;
        }
        if (layer == LayerMask.NameToLayer("Enemy"))
        {
            return this.HitEnemy(collider, normal);
        }
        return false;
    }
    // RVA: 0x4F3CB0 VA: 0x1804F3CB0
    public bool HitEnemy(Collider collider, Vector3 normal)
    {
        int num3;
        Assets.Scripts.Actors.Enemies.Enemy num1 = default;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_1804f3f86;
        }
        L_1804f3f85:
        throw new NullReferenceException();
        L_1804f3f86:
        if (gameObject1.activeSelf)
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (enemyManager1.GetEnemy(collider, out num1))
            {
                if (num1 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(num1.IsDead()))
                {
                    DamageContainer damageContainer1;
                    if (this.weaponBase == null)
                    {
                        object obj13;
                        if (this.reuseDc == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.reuseDc.Reuse(this.procCoefficient, this.damageSource);
                        if (this.reuseDc == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real1 = this.damage;
                        this.reuseDc.damage = real1;
                        if (this.reuseDc == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.reuseDc.enemy = num1;
                        if (num1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        damageContainer1 = this.reuseDc;
                    }
                    else
                    {
                        if (num1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        WeaponBase weaponBase1 = this.weaponBase;
                        Vector3 vector31 = num1.GetCenterPosition();
                        float real2 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Transform transform1 = myPlayer1.transform;
                        if (transform1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Vector3 vector32 = transform1.position;
                        float real5 = real4 - vector32.x;
                        float real6 = real3 - vector32.y;
                        float real7 = real2 - vector32.z;
                        float real8 = real4 - vector32.x;
                        float real9 = real3 - vector32.y;
                        float real10 = real2 - vector32.z;
                        float real11 = vector32.x;
                        float real12 = vector32.y;
                        float real13 = vector32.z;
                        Vector3 vector33 = new Vector3 { x = real5, y = real6, z = real7 };
                        vector32 = vector33.normalized;
                        float real14 = vector32.z;
                        float real15 = vector32.y;
                        float real16 = vector32.x;
                        float real17 = vector32.x;
                        float real18 = vector32.y;
                        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                        float real19 = -1.0f;
                        real5 = vector32.x;
                        real7 = real14;
                        DamageContainer damageContainer2 = WeaponUtility.GetDamageContainer(weaponBase1, null, num1, new Vector3 { x = real17, y = real18, z = real14 }, real19);
                        if (num1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        damageContainer1 = damageContainer2;
                    }
                    num1.DamageFromPlayerWeapon(damageContainer1);
                    this.ProjectileDone();
                    num3 = 1;
                    return unchecked((byte)(num3)) != 0;
                }
            }
        }
        num3 = 0;
        return unchecked((byte)(num3)) != 0;
    }
    // RVA: 0x4F3F90 VA: 0x1804F3F90
    public void HitOther(Collider collider, Vector3 normal)
    {
        this.ProjectileDone(); return;
    }
    // RVA: 0x4F3570 VA: 0x1804F3570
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
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) >= (this.expirationTime)) == false)
        {
            return;
        }
        this.ProjectileDone(); return;
    }
    // RVA: 0x4F3FA0 VA: 0x1804F3FA0
    public void ProjectileDone()
    {
        if (!this.gameObject.activeSelf) return;

        GameObject explosion = PoolManager.Instance.explosionPool.Get();
        if (explosion != null)
        {
            explosion.transform.position = this.transform.position + this.transform.forward;
            explosion.SetActive(true);
        }

        if (this.useGenericPool)
        {
            this.gameObject.SetActive(false);
            PoolManager.Instance.rocketPool.Release(this.gameObject);
        }

        if (this.A_ProjectileDone != null) this.A_ProjectileDone();
    }
    // RVA: 0x4F49D0 VA: 0x1804F49D0
    public Rocket() : base()
    {
        this.upTime = 0.5f;
        DamageContainer damageContainer1 = new DamageContainer(0f, "");
        this.reuseDc = damageContainer1;
        {} return;
    }
    // RVA: 0x4F4960 VA: 0x1804F4960
    static Rocket()
    {
        RaycastHit[] raycastHitArray1 = new RaycastHit[1];
        Rocket.raycastBuffer = raycastHitArray1;
    }
}
