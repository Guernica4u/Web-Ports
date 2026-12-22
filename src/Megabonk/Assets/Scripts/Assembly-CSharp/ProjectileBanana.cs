using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4811

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ProjectileBanana : ProjectileBase
{
    public Transform renderer; // 0x68
    public TrailRenderer trailRenderer; // 0x70
    [global::System.NonSerialized] public float trailStartWidth; // 0x78
    [global::System.NonSerialized] public Vector3 startDirection; // 0x7c
    [global::System.NonSerialized] public Vector3 movementVelocity; // 0x88
    [global::System.NonSerialized] public Dictionary<Collider, float> enemyHitCooldowns; // 0x98
    [global::System.NonSerialized] public float hitCooldown; // 0xa0
    [global::System.NonSerialized] public float readyToCollectTime; // 0xa4
    [global::System.NonSerialized] public float sqrCollectDistance; // 0xa8
    [global::System.NonSerialized] public float maxSpeed; // 0xac
    [global::System.NonSerialized] public float returnTime; // 0xb0
    [global::System.NonSerialized] public Vector3 dirToPlayer; // 0xb4
    public Rigidbody rb; // 0xc0
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0xc8
    public static Dictionary<Collider, int> numTimesEnemiesHitThisTick; // static @0x0
    public static bool hasDamage; // static @0x8
    public static float damageThisTick; // static @0xc
    [global::System.NonSerialized] public float distToPlayer; // 0xcc
    [global::System.NonSerialized] public bool isCloseToPlayer; // 0xd0
    // RVA: 0x4E3970 VA: 0x1804E3970 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        if (this.trailRenderer != null)
        {
            if (this.trailStartWidth <= 0f)
                this.trailStartWidth = this.trailRenderer.startWidth;
            this.trailRenderer.Clear();
            this.trailRenderer.startWidth = this.trailStartWidth * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        }

        this.readyToCollectTime = MyTime.time + 0.5f;
        this.hitEnemies.Clear();
        this.enemyHitCooldowns.Clear();

        Vector3 position = this.transform.position;
        Enemy enemy = EnemyTargeting.GetEnemy(position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        Vector3 toEnemy = enemy.GetCenterPosition() - position;
        this.startDirection = toEnemy.normalized;
        this.maxSpeed = this.projectileSpeed * 55f;
        this.returnTime = 0f;
        this.movementVelocity = this.startDirection * this.maxSpeed;
        this.rb.MovePosition(this.transform.position);
        float halfRadius = this.projectileRadius * 0.5f;
        this.sqrCollectDistance = halfRadius * halfRadius;
        return true;
    }
    // RVA: 0x4E2D60 VA: 0x1804E2D60 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        float real1 = this.movementVelocity.x;
        float real2 = this.movementVelocity.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.movementVelocity.z;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x4E3190 VA: 0x1804E3190 Slot: 8
    public override void MyFixedUpdate()
    {
        float real1;
        float real5;
        float real6;
        float real7;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.readyToCollectTime > MyTime.time) == true)
        {
            real1 = this.readyToCollectTime;
            this.CheckRadiusDamage();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.z;
                    Transform transform2 = this.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector32 = transform2.position;
                        real5 = real2 - vector32.x;
                        real6 = real3 - vector32.y;
                        real7 = real4 - vector32.z;
                        float real8 = real2 - vector32.x;
                        float real9 = real3 - vector32.y;
                        float real10 = real4 - vector32.z;
                        float real11 = vector32.x;
                        float real12 = vector32.y;
                        float real13 = vector32.z;
                        Vector3 vector33 = new Vector3 { x = real5, y = real6, z = real7 };
                        vector32 = vector33.normalized;
                        float real14 = vector32.x;
                        float real15 = vector32.x;
                        float real16 = vector32.y;
                        float real17 = vector32.y;
                        this.dirToPlayer.x = real15;
                        this.dirToPlayer.y = real17;
                        float real18 = vector32.z;
                        this.dirToPlayer.z = real18;
                        float real19 = this.returnTime;
                        float real20 = MyTime.fixedDeltaTime * 0.7f + real19;
                        float real21 = (0f > real20) == true ? 0f : ((real20) > (1.0f)) == false ? real20 : 1.0f;
                        this.returnTime = real21;
                        float real22 = (0f > real21) == true ? 0f : ((real21) > (1.0f)) == false ? real21 : 1.0f;
                        float real23 = ((this.dirToPlayer.x - this.startDirection.x) * real22 + this.startDirection.x) * this.maxSpeed;
                        float real24 = ((this.dirToPlayer.y - this.startDirection.y) * real22 + this.startDirection.y) * this.maxSpeed;
                        this.movementVelocity.x = real23;
                        this.movementVelocity.y = real24;
                        float real25 = ((this.dirToPlayer.z - this.startDirection.z) * real22 + this.startDirection.z) * this.maxSpeed;
                        this.movementVelocity.z = real25;
                        return;
                    }
                }
            }
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                Transform transform3 = myPlayer2.transform;
                if (transform3 != null)
                {
                    Vector3 vector34 = transform3.position;
                    float real26 = vector34.y;
                    float real27 = vector34.x;
                    float real28 = vector34.z;
                    Transform transform4 = this.transform;
                    if (transform4 != null)
                    {
                        vector34 = transform4.position;
                        float real29 = (real27 - vector34.x) * (real27 - vector34.x);
                        float real30 = (real28 - vector34.z) * (real28 - vector34.z);
                        float real31 = (real26 - vector34.y) * (real26 - vector34.y) + real29 + real30;
                        this.distToPlayer = real31;
                        if ((this.sqrCollectDistance > real31) == false)
                        {
                            float real32 = vector34.z;
                            float real33 = vector34.y;
                            float real34 = vector34.x;
                            real1 = this.sqrCollectDistance;
                            this.CheckRadiusDamage();
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer3 = MyPlayer.Instance;
                            if (myPlayer3 != null)
                            {
                                Transform transform5 = myPlayer3.transform;
                                if (transform5 != null)
                                {
                                    Vector3 vector35 = transform5.position;
                                    float real35 = vector35.x;
                                    float real36 = vector35.y;
                                    float real37 = vector35.z;
                                    Transform transform6 = this.transform;
                                    if (transform6 != null)
                                    {
                                        Vector3 vector36 = transform6.position;
                                        real5 = real35 - vector36.x;
                                        real6 = real36 - vector36.y;
                                        real7 = real37 - vector36.z;
                                        float real38 = real35 - vector36.x;
                                        float real39 = real36 - vector36.y;
                                        float real40 = real37 - vector36.z;
                                        float real41 = vector36.x;
                                        float real42 = vector36.y;
                                        float real43 = vector36.z;
                                        Vector3 vector37 = new Vector3 { x = real5, y = real6, z = real7 };
                                        vector36 = vector37.normalized;
                                        float real44 = vector36.x;
                                        float real45 = vector36.x;
                                        float real46 = vector36.y;
                                        float real47 = vector36.y;
                                        this.dirToPlayer.x = real45;
                                        this.dirToPlayer.y = real47;
                                        float real48 = vector36.z;
                                        this.dirToPlayer.z = real48;
                                        float real49 = this.returnTime;
                                        float real50 = MyTime.fixedDeltaTime * 0.7f + real49;
                                        float real51 = (0f > real50) == true ? 0f : ((real50) > (1.0f)) == false ? real50 : 1.0f;
                                        this.returnTime = real51;
                                        float real52 = (0f > real51) == true ? 0f : ((real51) > (1.0f)) == false ? real51 : 1.0f;
                                        float real53 = ((this.dirToPlayer.x - this.startDirection.x) * real52 + this.startDirection.x) * this.maxSpeed;
                                        float real54 = ((this.dirToPlayer.y - this.startDirection.y) * real52 + this.startDirection.y) * this.maxSpeed;
                                        this.movementVelocity.x = real53;
                                        this.movementVelocity.y = real54;
                                        float real55 = ((this.dirToPlayer.z - this.startDirection.z) * real52 + this.startDirection.z) * this.maxSpeed;
                                        this.movementVelocity.z = real55;
                                        return;
                                    }
                                }
                            }
                        }
                        else
                        {
                            float real56 = vector34.z;
                            float real57 = vector34.y;
                            float real58 = vector34.x;
                            float real59 = (real27 - vector34.x) * (real27 - vector34.x);
                            float real60 = (real28 - vector34.z) * (real28 - vector34.z);
                            this.ProjectileDone();
                            this.CheckRadiusDamage();
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer4 = MyPlayer.Instance;
                            if (myPlayer4 != null)
                            {
                                Transform transform7 = myPlayer4.transform;
                                if (transform7 != null)
                                {
                                    Vector3 vector38 = transform7.position;
                                    float real61 = vector38.x;
                                    float real62 = vector38.y;
                                    float real63 = vector38.z;
                                    Transform transform8 = this.transform;
                                    if (transform8 != null)
                                    {
                                        Vector3 vector39 = transform8.position;
                                        real5 = real61 - vector39.x;
                                        real6 = real62 - vector39.y;
                                        real7 = real63 - vector39.z;
                                        float real64 = real61 - vector39.x;
                                        float real65 = real62 - vector39.y;
                                        float real66 = real63 - vector39.z;
                                        float real67 = vector39.x;
                                        float real68 = vector39.y;
                                        float real69 = vector39.z;
                                        Vector3 vector310 = new Vector3 { x = real5, y = real6, z = real7 };
                                        vector39 = vector310.normalized;
                                        float real70 = vector39.x;
                                        float real71 = vector39.x;
                                        float real72 = vector39.y;
                                        float real73 = vector39.y;
                                        this.dirToPlayer.x = real71;
                                        this.dirToPlayer.y = real73;
                                        float real74 = vector39.z;
                                        this.dirToPlayer.z = real74;
                                        float real75 = this.returnTime;
                                        float real76 = MyTime.fixedDeltaTime * 0.7f + real75;
                                        float real77 = (0f > real76) == true ? 0f : ((real76) > (1.0f)) == false ? real76 : 1.0f;
                                        this.returnTime = real77;
                                        float real78 = (0f > real77) == true ? 0f : ((real77) > (1.0f)) == false ? real77 : 1.0f;
                                        float real79 = ((this.dirToPlayer.x - this.startDirection.x) * real78 + this.startDirection.x) * this.maxSpeed;
                                        float real80 = ((this.dirToPlayer.y - this.startDirection.y) * real78 + this.startDirection.y) * this.maxSpeed;
                                        this.movementVelocity.x = real79;
                                        this.movementVelocity.y = real80;
                                        float real81 = ((this.dirToPlayer.z - this.startDirection.z) * real78 + this.startDirection.z) * this.maxSpeed;
                                        this.movementVelocity.z = real81;
                                        return;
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
    // RVA: 0x4E3580 VA: 0x1804E3580 Slot: 7
    public override void StepMovement()
    {
        Vector3 position = this.transform.position;
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out colliders);
        for (int i = 0; i < count; i++)
        {
            this.CheckCollision(colliders[i], Vector3.zero);
        }

        Vector3 moveDir = this.GetMovementDirection().normalized;
        int attackQuantity = WeaponUtility.GetAttackQuantity(this.weaponBase);
        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        if (attackQuantity < 7 || sizeMultiplier < 2.5f)
        {
            Ray ray = new Ray(this.transform.position, moveDir);
            RaycastHit hit;
            if (Physics.SphereCast(ray, this.projectileRadius, out hit, MyTime.fixedDeltaTime * this.projectileSpeed, GameManager.Instance.whatIsProjectileRaycast))
            {
                this.CheckCollision(hit.collider, hit.normal);
            }
        }

        this.rb.velocity = this.movementVelocity;
    }
    // RVA: 0x4E3100 VA: 0x1804E3100
    public bool IsUsingSphereCast()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        if (num1 < 7)
        {
            return true;
        }
        return (real1 >= 2.5f) == false;
    }
    // RVA: 0x4E29C0 VA: 0x1804E29C0
    public void CheckRadiusDamage()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.hitCooldown;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            float lastHit;
            if (this.enemyHitCooldowns.TryGetValue(colliders[i], out lastHit))
            {
                if (this.hitCooldown > MyTime.time - lastHit) continue;
            }
            if (!ProjectileBanana.numTimesEnemiesHitThisTick.ContainsKey(colliders[i]))
                ProjectileBanana.numTimesEnemiesHitThisTick.Add(colliders[i], 0);
            ProjectileBanana.numTimesEnemiesHitThisTick[colliders[i]] = ProjectileBanana.numTimesEnemiesHitThisTick[colliders[i]] + 1;
            ProjectileBanana.hasDamage = true;
        }
    }
    // RVA: 0x4E3180 VA: 0x1804E3180
    public void LateUpdate()
    {
        this.TryPopDamage(); return;
    }
    // RVA: 0x4E3D80 VA: 0x1804E3D80
    public void TryPopDamage()
    {
        if (!ProjectileBanana.hasDamage) return;
        ProjectileBanana.hasDamage = false;

        int hitCount = 0;
        foreach (KeyValuePair<Collider, int> pair in ProjectileBanana.numTimesEnemiesHitThisTick)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(pair.Key, out enemy)) continue;

            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy,
                new Vector3(-this.dirToPlayer.x, -this.dirToPlayer.y, -this.dirToPlayer.z), -1f);
            damageContainer.damage = (float)pair.Value * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            ProjectileBanana.damageThisTick += damageContainer.damage;
            this.enemyHitCooldowns[pair.Key] = MyTime.time;

            if (hitCount < 5)
            {
                Vector3 closestPoint = pair.Key.ClosestPoint(this.transform.position);
                Vector3 toEnemy = enemy.transform.position - MyPlayer.Instance.transform.position;
                EffectManager.Instance.EnemyHitEffect(closestPoint, VectorExtensions.XZVector(toEnemy), enemy != null,
                    this.weaponBase.weaponData.eWeapon, null, hitCount == 0);
            }
            hitCount++;
        }
        ProjectileBanana.numTimesEnemiesHitThisTick.Clear();
    }
    // RVA: 0x4E2860 VA: 0x1804E2860
    public void CheckHitPlayer()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.readyToCollectTime > MyTime.time) == true)
        {
            float real1 = this.readyToCollectTime;
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real2 = vector31.y;
                float real3 = vector31.x;
                float real4 = vector31.z;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.position;
                    float real5 = (real3 - vector31.x) * (real3 - vector31.x);
                    float real6 = (real4 - vector31.z) * (real4 - vector31.z);
                    float real7 = (real2 - vector31.y) * (real2 - vector31.y) + real5 + real6;
                    this.distToPlayer = real7;
                    if ((this.sqrCollectDistance > real7) == false)
                    {
                        float real8 = vector31.z;
                        float real9 = vector31.y;
                        float real10 = vector31.x;
                        float real11 = this.sqrCollectDistance;
                    }
                    else
                    {
                        float real12 = vector31.z;
                        float real13 = vector31.y;
                        float real14 = vector31.x;
                        float real15 = (real3 - vector31.x) * (real3 - vector31.x);
                        float real16 = (real4 - vector31.z) * (real4 - vector31.z);
                        this.ProjectileDone();
                    }
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E27C0 VA: 0x1804E27C0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            return this.HitEnemy(collider);
        return false;
    }
    // RVA: 0x4E2D80 VA: 0x1804E2D80
    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return false;

        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy,
            new Vector3(-this.dirToPlayer.x, -this.dirToPlayer.y, -this.dirToPlayer.z), -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);
        ProjectileBanana.damageThisTick += damageContainer.damage;

        Vector3 hitPos = collider.ClosestPoint(this.transform.position);
        this.weaponAttack.ProjectileHit(hitPos, this.GetMovementDirection(), true, true);
        this.enemyHitCooldowns[collider] = MyTime.time;
        return true;
    }
    // RVA: 0x4E34E0 VA: 0x1804E34E0 Slot: 9
    public override void MyUpdate()
    {
        Transform transform1 = this.renderer;
        float real1 = Vector3.up.z;
        Vector3 vector31 = Vector3.up;
        float real2 = Time.deltaTime;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real4 = vector31.x;
        float real5 = vector31.y;
        transform1.Rotate(new Vector3 { x = real4, y = real5, z = real1 }, real2 * 1200.0f, Space.Self);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x4E44C0 VA: 0x1804E44C0
    public ProjectileBanana() : base()
    {
        Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>();
        this.enemyHitCooldowns = dictionary21;
        this.hitCooldown = 0.24f;
    }
    // RVA: 0x4E4430 VA: 0x1804E4430
    static ProjectileBanana()
    {
        Dictionary<Collider, int> dictionary21 = new Dictionary<Collider, int>();
        ProjectileBanana.numTimesEnemiesHitThisTick = dictionary21;
    }
}
