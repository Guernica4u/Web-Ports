using System.Collections.Generic;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4790

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ItemProjectile : MonoBehaviour
{
    public bool ignoreGroundCollision; // 0x20
    public float projectileSpeed; // 0x24
    public float projectileRadius; // 0x28
    [global::System.NonSerialized] public float damage; // 0x2c
    [global::System.NonSerialized] public float spawnedAtTime; // 0x30
    [global::System.NonSerialized] public float finalProjectileSpeed; // 0x34
    [global::System.NonSerialized] public float upTime; // 0x38
    [global::System.NonSerialized] public float expirationTime; // 0x3c
    [global::System.NonSerialized] public string damageSource; // 0x40
    [global::System.NonSerialized] public int projectileIndex; // 0x48
    [global::System.NonSerialized] public int projectilesCount; // 0x4c
    [global::System.NonSerialized] public float range; // 0x50
    [global::System.NonSerialized] public Vector3 startDirection; // 0x54
    [global::System.NonSerialized] public Vector3 lastDirection; // 0x60
    [global::System.NonSerialized] public Enemy targetEnemy; // 0x70
    [global::System.NonSerialized] public Vector3 currentDir; // 0x78
    [global::System.NonSerialized] public float nextFindTime; // 0x84
    public static RaycastHit[] raycastBuffer; // static @0x0
    [global::System.NonSerialized] public float procCoefficient; // 0x88
    [global::System.NonSerialized] public DamageContainer reuseDc; // 0x90
    public ObjectPool<GameObject> projectilePool; // 0x98
    public GameObject projectileHitEffect; // 0xa0
    // RVA: 0x4D1CC0 VA: 0x1804D1CC0
    public void Set(Vector3 pos, float damage, float procCoefficient, string damageSource, ObjectPool<GameObject> projectilePool, int projectileIndex, int totalProjectiles, float duration, float range)
    {
        this.damageSource = damageSource;
        this.gameObject.SetActive(true);
        this.projectilePool = projectilePool;
        this.damage = damage;
        this.projectileIndex = projectileIndex;
        this.projectilesCount = totalProjectiles;
        this.range = range;
        this.finalProjectileSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * this.projectileSpeed;
        this.upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.transform.position = pos;
        this.spawnedAtTime = MyTime.time;
        this.expirationTime = PlayerStats.GetStat(EStat.DurationMultiplier) * duration + this.spawnedAtTime;
        this.CheckSpawnCollision();
        this.procCoefficient = procCoefficient;
        Vector3 direction = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.85f).normalized;
        this.startDirection = direction;
        this.lastDirection = direction;
        this.Init();
    }
    // RVA: 0x4D0C80 VA: 0x1804D0C80
    public void AddDamage(float damage)
    {
        float real1 = damage + this.damage;
        this.damage = real1;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
    public virtual void Init()
    {
    }
    // RVA: 0x4D14D0 VA: 0x1804D14D0
    public void FixedUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        this.Step();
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
        this.ProjectileDone();
    }
    // RVA: 0x36BE70 VA: 0x18036BE70 Slot: 5
    public virtual void Step()
    {
        this.StepAttackMovement();
    }
    // RVA: 0x4D15D0 VA: 0x1804D15D0 Slot: 6
    public virtual Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        Enemy enemy1 = this.targetEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy1 == null))
        {
            goto L_1804d193c;
        }
        L_1804d1695:
        this.FindTarget();
        L_1804d16b3:
        Enemy enemy2 = this.targetEnemy;
        if (enemy2 == null)
        {
            goto L_1804d193e;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = (MyTime.time - this.spawnedAtTime) / this.upTime;
        float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
        if (this.targetEnemy != null)
        {
            goto L_1804d193f;
        }
        Enemy enemy3 = this.targetEnemy;
        L_1804d193b:
        throw new NullReferenceException();
        L_1804d193f:
        float real3 = this.currentDir.x;
        float real4 = this.currentDir.y;
        float real5 = this.currentDir.z;
        Vector3 vector31 = this.targetEnemy.GetCenterPosition();
        float real6 = vector31.x;
        float real7 = vector31.y;
        float real8 = vector31.z;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector32 = transform1.position;
        float real9 = real6 - vector32.x;
        float real10 = real7 - vector32.y;
        float real11 = real8 - vector32.z;
        float real12 = real6 - vector32.x;
        float real13 = real7 - vector32.y;
        float real14 = real8 - vector32.z;
        float real15 = vector32.x;
        float real16 = vector32.y;
        float real17 = vector32.z;
        Vector3 vector33 = new Vector3 { x = real9, y = real10, z = real11 };
        vector32 = vector33.normalized;
        float real18 = vector32.y;
        float real19 = vector32.z;
        float real20 = vector32.x;
        float real21 = Time.fixedDeltaTime;
        float real22 = real21 * 10.0f * this.finalProjectileSpeed;
        float real23 = (0f > real22) == true ? 0f : ((real22) > (1.0f)) == false ? real22 : 1.0f;
        float real24 = (real19 - real5) * real23 + real5;
        this.currentDir.x = (real20 - real3) * real23 + real3;
        this.currentDir.y = (real18 - real4) * real23 + real4;
        this.currentDir.z = real24;
        if ((1.0f - real2 > 0f) == true)
        {
            float real25 = 1.0f - (1.0f - real2);
            float real26 = (1.0f - real2) * this.startDirection.y;
            float real27 = (1.0f - (1.0f - real2)) * this.currentDir.x + (1.0f - real2) * this.startDirection.x;
            float real28 = real25 * this.currentDir.y + (1.0f - real2) * this.startDirection.y;
            real9 = real27;
            real11 = real25 * real24 + (1.0f - real2) * this.startDirection.z;
            real10 = real25 * this.currentDir.y + real26;
            float real29 = real25 * real24 + (1.0f - real2) * this.startDirection.z;
            float real30 = (1.0f - real2) * this.startDirection.z;
            Vector3 vector34 = new Vector3 { x = real27, y = real10, z = real11 };
            vector32 = vector34.normalized;
            float real31 = vector32.x;
            float real32 = vector32.x;
            float real33 = vector32.y;
            float real34 = vector32.y;
            this.lastDirection.x = real32;
            this.lastDirection.y = real34;
            float real35 = vector32.z;
            this.lastDirection.z = real35;
        }
        else
        {
            this.lastDirection.x = (real20 - real3) * real23 + real3;
            this.lastDirection.y = (real18 - real4) * real23 + real4;
            this.lastDirection.z = real24;
        }
        L_1804d193e:
        float real36 = this.lastDirection.x;
        float real37 = this.lastDirection.y;
        __ret.x = real36;
        __ret.y = real37;
        float real38 = this.lastDirection.z;
        __ret.z = real38;
        return __ret;
        L_1804d193c:
        if (this.targetEnemy == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.targetEnemy.IsDead()))
        {
            goto L_1804d16b3;
        }
        goto L_1804d1695;
    }
    // RVA: 0x4D1140 VA: 0x1804D1140
    public void FindTarget()
    {
        if (this.nextFindTime > MyTime.time) return;
        this.nextFindTime = MyTime.time + 0.5f;
        this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, this.range * 0.5f, this.projectileIndex == 0, null);
        if (this.targetEnemy == null)
        {
            this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, this.range * 0.5f, this.projectileIndex == 0, null);
        }
        if (this.targetEnemy == null)
        {
            Vector3 random = UnityEngine.Random.insideUnitSphere;
            Vector3 target = MyPlayer.Instance.transform.position + new Vector3(random.x * 8f, random.y * 8f, random.z * 8f);
            this.lastDirection = (target - this.transform.position).normalized;
        }
    }
    // RVA: 0x4D1F30 VA: 0x1804D1F30 Slot: 7
    public virtual void StepAttackMovement()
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
            int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, ItemProjectile.raycastBuffer,
                this.finalProjectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hits > 0)
            {
                this.CheckCollision(ItemProjectile.raycastBuffer[0].collider, ItemProjectile.raycastBuffer[0].normal);
            }
        }

        this.transform.rotation = Quaternion.LookRotation(direction);
        Transform transform = this.transform;
        Vector3 current = transform.position;
        transform.position = new Vector3(current.x + direction.x * this.finalProjectileSpeed,
            current.y + direction.y * this.finalProjectileSpeed,
            current.z + direction.z * this.finalProjectileSpeed);
    }
    // RVA: 0x4D0F50 VA: 0x1804D0F50 Slot: 8
    public virtual void CheckSpawnCollision()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;
        this.CheckCollision(colliders[0], Vector3.zero);
    }
    // RVA: 0x4D0C90 VA: 0x1804D0C90 Slot: 9
    public virtual bool CheckCollision(Collider collider, Vector3 normal)
    {
        unsafe
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                goto L_1804d0f45;
            }
            L_1804d0f44:
            throw new NullReferenceException();
            L_1804d0f45:
            bool flag1 = gameObject1.activeSelf;
            if (flag1)
            {
                goto L_1804d0f47;
            }
            object obj6 = flag1;
            L_1804d0f40:
            int num1 = 0;
            return unchecked((byte)(num1)) != 0;
            L_1804d0f47:
            if (collider == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = collider.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            int num2 = gameObject2.layer;
            if (!(this.ignoreGroundCollision))
            {
                goto L_1804d0f49;
            }
            L_1804d0d5e:
            GameObject gameObject3 = collider.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = gameObject3.layer;
            int num4 = LayerMask.NameToLayer("Enemy");
            if (num3 != num4)
            {
                obj6 = num4;
                goto L_1804d0f40;
            }
            Assets.Scripts.Actors.Enemies.Enemy num5 = default;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag3 = enemyManager1.GetEnemy(collider, out num5);
            if (!flag3)
            {
                obj6 = flag3;
                goto L_1804d0f40;
            }
            if (num5 == null)
            {
                throw new NullReferenceException();
            }
            bool flag4 = num5.IsDead();
            if (flag4)
            {
                obj6 = flag4;
                goto L_1804d0f40;
            }
            float real1 = this.currentDir.z;
            DamageContainer damageContainer1 = this.reuseDc;
            string text1 = this.damageSource;
            float real2 = this.damage;
            float real3 = this.procCoefficient;
            float real4 = this.currentDir.x;
            float real5 = this.currentDir.y;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            var obj23 = this.currentDir.x;
            DamageContainer damageContainer2 = WeaponUtility.GetDamageContainer(damageContainer1, real2, real3, text1, new Vector3 { x = real4, y = real5, z = real1 }, num5);
            this.reuseDc = damageContainer2;
            if (num5 == null)
            {
                throw new NullReferenceException();
            }
            num5.DamageFromPlayerOther(this.reuseDc);
            goto L_1804d0f4a;
            L_1804d0f49:
            int num8 = LayerMask.NameToLayer("Ground");
            if (num2 != num8)
            {
                int num9 = LayerMask.NameToLayer("Object");
                if (num2 != num9)
                {
                    goto L_1804d0d5e;
                }
            }
            L_1804d0f4a:
            this.ProjectileDone();
            num1 = 1;
            return unchecked((byte)(num1)) != 0;
        }
    }
    // RVA: 0x4D1950 VA: 0x1804D1950
    public bool HitEnemy(Collider collider, Vector3 normal)
    {
        unsafe
        {
            Assets.Scripts.Actors.Enemies.Enemy num1 = default;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 != null)
            {
                if (!(enemyManager1.GetEnemy(collider, out num1)))
                {
                    return false;
                }
                if (num1 != null)
                {
                    if (num1.IsDead())
                    {
                        return false;
                    }
                    float real1 = this.currentDir.z;
                    DamageContainer damageContainer1 = this.reuseDc;
                    string text1 = this.damageSource;
                    float real2 = this.damage;
                    float real3 = this.procCoefficient;
                    float real4 = this.currentDir.x;
                    float real5 = this.currentDir.y;
                    RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                    var obj17 = this.currentDir.x;
                    DamageContainer damageContainer2 = WeaponUtility.GetDamageContainer(damageContainer1, real2, real3, text1, new Vector3 { x = real4, y = real5, z = real1 }, num1);
                    this.reuseDc = damageContainer2;
                    if (num1 != null)
                    {
                        num1.DamageFromPlayerOther(this.reuseDc);
                        this.ProjectileDone();
                        return true;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4D1B30 VA: 0x1804D1B30
    public void HitOther(Collider collider, Vector3 normal)
    {
        this.ProjectileDone();
    }
    // RVA: 0x4D10A0 VA: 0x1804D10A0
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
        this.ProjectileDone();
    }
    // RVA: 0x4D1B50 VA: 0x1804D1B50 Slot: 10
    public virtual void ProjectileDone()
    {
        EffectManager.Instance.EnemyHitEffect(this.transform.position, this.GetMovementDirection(), true, this.damageSource, null, true);
        this.gameObject.SetActive(false);
        this.projectilePool.Release(this.gameObject);
    }
    // RVA: 0x4D2430 VA: 0x1804D2430
    public ItemProjectile() : base()
    {
        this.projectileSpeed = 0.5f;
        this.projectileRadius = 0.5f;
        this.upTime = 0.4f;
        DamageContainer damageContainer1 = new DamageContainer(1.0f, "");
        this.reuseDc = damageContainer1;
        {} return;
    }
    // RVA: 0x4D23C0 VA: 0x1804D23C0
    static ItemProjectile()
    {
        RaycastHit[] raycastHitArray1 = new RaycastHit[1];
        ItemProjectile.raycastBuffer = raycastHitArray1;
    }
}
