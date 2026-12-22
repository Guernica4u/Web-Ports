using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4815

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

public partial class ProjectileCringeSword : ProjectileBase
{
    public GameObject movingProjectile; // 0x68
    [global::System.NonSerialized] public Vector3 movingProjectileDir; // 0x70
    [global::System.NonSerialized] public Vector3 hitboxPos; // 0x7c
    [global::System.NonSerialized] public Quaternion movingProjectileRotation; // 0x88
    [global::System.NonSerialized] public float movingProjectileDuration; // 0x98
    [global::System.NonSerialized] public float startTime; // 0x9c
    public Vector3 colliderOffset; // 0xa0
    public float testMultiplier; // 0xac
    [global::System.NonSerialized] public float forwardOffset; // 0xb0
    [global::System.NonSerialized] public float upOffset; // 0xb4
    [global::System.NonSerialized] public Vector3 posOffset; // 0xb8
    [global::System.NonSerialized] public float actualProjectileSpeed; // 0xc4
    [global::System.NonSerialized] public HashSet<Collider> hitEnemies; // 0xc8
    [global::System.NonSerialized] public Vector3 movingProjectilePosition; // 0xd0
    // RVA: 0x4E7B10 VA: 0x1804E7B10 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.forwardOffset = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.weaponBase.weaponData.spawnOffset.z;

        Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
        this.posOffset = forward * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;

        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;

        Quaternion angleAxis = Quaternion.AngleAxis(180f, MyPlayer.Instance.playerRenderer.transform.up);
        Quaternion rotation = angleAxis * this.transform.rotation;
        Vector3 projectileForward = rotation * Vector3.forward;

        this.movingProjectile.transform.position = this.transform.position + projectileForward * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.movingProjectile.transform.rotation = rotation;

        this.movingProjectilePosition = this.movingProjectile.transform.position;
        this.hitboxPos = this.movingProjectilePosition;
        this.movingProjectileDir = projectileForward.normalized;
        this.movingProjectileRotation = this.movingProjectile.transform.rotation;

        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        this.actualProjectileSpeed = ((sizeMultiplier - 1f) * 0.5f + 1f) * this.projectileSpeed;
        this.startTime = MyTime.time;
        this.hitEnemies.Clear();
        this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
        return true;
    }
    // RVA: 0x4E0BB0 VA: 0x1804E0BB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.forward;
        return vector31;
    }
    // RVA: 0x4E7480 VA: 0x1804E7480 Slot: 8
    public override void MyFixedUpdate()
    {
        if (MyTime.time > this.startTime + this.movingProjectileDuration) return;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.hitboxPos, this.projectileRadius, out colliders);
        float damageMultiplier = 0.5f;
        for (int i = 0; i < count; i++)
        {
            this.CheckColliderCustom(colliders[i], damageMultiplier);
        }

        Vector3 dir = this.movingProjectileDir.normalized;
        int hitCount = Physics.SphereCastNonAlloc(this.hitboxPos, this.projectileRadius, dir, ProjectileBase.raycastBuffer,
            MyTime.fixedDeltaTime * this.actualProjectileSpeed, (int)GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = ProjectileBase.raycastBuffer[i].collider;
            if (collider != null) this.CheckColliderCustom(collider, damageMultiplier);
        }

        this.hitboxPos = this.hitboxPos + this.movingProjectileDir * (MyTime.fixedDeltaTime * this.actualProjectileSpeed);
    }
    // RVA: 0x4E78C0 VA: 0x1804E78C0 Slot: 9
    public override void MyUpdate()
    {
        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.movingProjectilePosition = this.movingProjectilePosition + this.movingProjectileDir * (this.actualProjectileSpeed * MyTime.deltaTime);
        this.movingProjectile.transform.position = this.movingProjectilePosition;
        this.movingProjectile.transform.rotation = this.movingProjectileRotation;
    }
    // RVA: 0x4E71E0 VA: 0x1804E71E0
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        unsafe
        {
            UnityEngine.Collider[] num1 = default;
            float real1 = this.colliderOffset.x;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.right;
                float real2 = real1 * vector31.z;
                float real3 = real1 * vector31.x;
                float real4 = real1 * vector31.y;
                float real5 = this.colliderOffset.y;
                float real6 = vector31.x;
                float real7 = vector31.y;
                float real8 = vector31.z;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.up;
                    float real9 = real5 * vector31.x + real3;
                    float real10 = real5 * vector31.y + real4;
                    float real11 = this.colliderOffset.z;
                    float real12 = real5 * vector31.z + real2;
                    float real13 = vector31.x;
                    float real14 = vector31.y;
                    float real15 = vector31.z;
                    Transform transform3 = this.transform;
                    if (transform3 != null)
                    {
                        vector31 = transform3.forward;
                        float real16 = vector31.z;
                        float real17 = vector31.y;
                        float real18 = vector31.x;
                        float real19 = real11 * vector31.x + real9;
                        float real20 = real11 * vector31.z + real12;
                        float real21 = real11 * vector31.y + real10;
                        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                        float real22 = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
                        Transform transform4 = this.transform;
                        if (transform4 != null)
                        {
                            float real26;
                            float real27;
                            vector31 = transform4.position;
                            float real28;
                            if (1 != 0)
                            {
                                float real23 = vector31.z;
                                float real24 = vector31.y;
                                float real25 = vector31.x;
                                real26 = real19 * real22 + vector31.x;
                                real27 = real20 * real22 + vector31.z;
                                real28 = real21 * real22 + vector31.y;
                            }
                            else
                            {
                                float real29 = vector31.z;
                                float real30 = vector31.y;
                                float real31 = vector31.x;
                                float real32 = real19 * real22 + vector31.x;
                                float real33 = real20 * real22 + vector31.z;
                                float real34 = real21 * real22 + vector31.y;
                                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                real26 = real32;
                                real27 = real33;
                                real28 = real34;
                            }
                            int num3 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real26, y = real28, z = real27 }, radius, out num1);
                            if (num3 <= 0)
                            {
                                return;
                            }
                            int num4 = 0;
                            int num5 = num3;
                            float real36 = 1.0f;
                            while (num1 != null)
                            {
                                int num6 = num1.Length;
                                if (unchecked((uint)(num4)) >= unchecked((uint)(num6)))
                                {
                                    throw new IndexOutOfRangeException();
                                }
                                this.CheckColliderCustom(num1[num4], real36);
                                if (!(num4 + 1 < num5))
                                {
                                    return;
                                }
                                num4 += 1;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_1804e7477:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x4E6D40 VA: 0x1804E6D40
    public void CheckColliderCustom(Collider collider, float damageMultiplier)
    {
        if (collider == null) return;
        if (this.hitEnemies.Contains(collider)) return;

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return;
        this.hitEnemies.Add(collider);

        int hp = MyPlayer.Instance.inventory.playerHealth.GetCombinedHp();
        int maxHp = MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp();
        float ratio = Mathf.Clamp01((float)hp / (float)maxHp);
        float invEased = Mathf.Clamp01(1f - Easing.OutQuad(ratio));
        float multiplier = hp != 1 ? invEased * 1.85f + 0.4f : 3f;

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        if (damageContainer != null)
        {
            damageContainer.damage = multiplier * damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPointOnBounds(this.transform.position), direction, true, true);
        }
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x4E82D0 VA: 0x1804E82D0
    public ProjectileCringeSword() : base()
    {
        this.movingProjectileDuration = 0.3f;
        this.colliderOffset.x = default;
        this.colliderOffset.y = default;
        this.colliderOffset.z = 0.5f;
        this.testMultiplier = 1.0f;
        HashSet<Collider> hashSet11 = new HashSet<Collider>();
        this.hitEnemies = hashSet11;
    }
}
