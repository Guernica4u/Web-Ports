using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4832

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

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileWhirlwind : ProjectileBase
{
    public Rigidbody rb; // 0x68
    [global::System.NonSerialized] public Dictionary<Collider, float> enemyHitCooldowns; // 0x70
    [global::System.NonSerialized] public float hitCooldown; // 0x78
    [global::System.NonSerialized] public Vector3 startDirection; // 0x7c
    [global::System.NonSerialized] public float maxSpeed; // 0x88
    [global::System.NonSerialized] public float speed; // 0x8c
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0x90
    // RVA: 0x50DFD0 VA: 0x18050DFD0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.hitEnemies.Clear();
        this.enemyHitCooldowns.Clear();

        this.transform.position = MyPlayer.Instance.GetFeetPosition();
        Vector3 position = this.transform.position;
        Enemy enemy = EnemyTargeting.GetEnemy(position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.startDirection = (enemy.GetCenterPosition() - this.transform.position).normalized;
        if (this.startDirection.y > 0f) this.startDirection.y = 0f;

        this.maxSpeed = this.projectileSpeed;
        this.speed = this.projectileSpeed;
        this.rb.MovePosition(this.transform.position);
        return true;
    }
    // RVA: 0x50D6E0 VA: 0x18050D6E0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        float real1 = this.startDirection.x;
        float real2 = this.startDirection.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.startDirection.z;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x50D560 VA: 0x18050D560 Slot: 8
    public override void MyFixedUpdate()
    {
        unsafe
        {
            UnityEngine.Collider[] num1 = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.nextCheckDamageTime;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            float real2 = MyTime.time + this.hitCooldown;
            this.nextCheckDamageTime = real2;
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                Vector3 vector31 = this.rb.position;
                float real3 = vector31.z;
                float real4 = vector31.y;
                float real5 = vector31.x;
                float real6 = vector31.x;
                float real7 = vector31.y;
                float real8 = this.projectileRadius;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                int num3 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real6, y = real7, z = real3 }, real8, out num1);
                if (num3 <= 0)
                {
                    return;
                }
                int num4 = 0;
                while (num1 != null)
                {
                    int num5 = num1.Length;
                    if (unchecked((uint)(num4)) >= unchecked((uint)(num5)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    bool flag1 = this.HitEnemy(num1[num4]);
                    if (!(num4 + 1 < num3))
                    {
                        return;
                    }
                    num4 += 1;
                }
            }
            throw new NullReferenceException();
            L_18050d6ce:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x50D700 VA: 0x18050D700
    public Vector3 GetRaycastPosition()
    {
        Vector3 __ret = default;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        Vector3 vector32 = Vector3.up;
        float real1 = Vector3.up.x;
        float real2 = (this.projectileRadius * vector32).x + vector31.x;
        __ret.x = real2;
        float real3 = vector31.z;
        float real4 = this.projectileRadius * Vector3.up.z + vector31.z;
        __ret.z = real4;
        float real5 = this.projectileRadius * Vector3.up.y + vector31.y;
        float real6 = Vector3.up.y;
        __ret.y = real5;
        return __ret;
    }
    // RVA: 0x50DBB0 VA: 0x18050DBB0 Slot: 7
    public override void StepMovement()
    {
        Vector3 raycastPosition = this.GetRaycastPosition();
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, raycastPosition, this.projectileRadius, out colliders);

        bool hit = false;
        for (int i = 0; i < count; i++)
        {
            hit = this.CheckCollision(colliders[i], Vector3.zero);
            if (hit) break;
        }

        if (!hit)
        {
            Vector3 moveDir = this.GetMovementDirection().normalized;
            int hitCount = Physics.SphereCastNonAlloc(this.GetRaycastPosition(), this.projectileRadius, moveDir, ProjectileBase.raycastBuffer,
                MyTime.fixedDeltaTime * this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hitCount > 0)
            {
                Collider collider = ProjectileBase.raycastBuffer[0].collider;
                Vector3 normal = ProjectileBase.raycastBuffer[0].normal;
                this.CheckCollision(collider, normal);
            }
        }

        Vector3 velocityDir = this.GetMovementDirection();
        this.rb.velocity = new Vector3(this.speed * velocityDir.x, this.speed * velocityDir.y, this.speed * velocityDir.z);
    }
    // RVA: 0x50D560 VA: 0x18050D560
    public void CheckRadiusDamage()
    {
        unsafe
        {
            UnityEngine.Collider[] num1 = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.nextCheckDamageTime;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            float real2 = MyTime.time + this.hitCooldown;
            this.nextCheckDamageTime = real2;
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                Vector3 vector31 = this.rb.position;
                float real3 = vector31.z;
                float real4 = vector31.y;
                float real5 = vector31.x;
                float real6 = vector31.x;
                float real7 = vector31.y;
                float real8 = this.projectileRadius;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                int num3 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real6, y = real7, z = real3 }, real8, out num1);
                if (num3 <= 0)
                {
                    return;
                }
                int num4 = 0;
                while (num1 != null)
                {
                    int num5 = num1.Length;
                    if (unchecked((uint)(num4)) >= unchecked((uint)(num5)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    bool flag1 = this.HitEnemy(num1[num4]);
                    if (!(num4 + 1 < num3))
                    {
                        return;
                    }
                    num4 += 1;
                }
            }
            throw new NullReferenceException();
            L_18050d6ce:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x50D4C0 VA: 0x18050D4C0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            return this.HitEnemy(collider);
        return false;
    }
    // RVA: 0x50D7E0 VA: 0x18050D7E0
    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (EnemyManager.Instance.GetEnemy(collider, out enemy) && !enemy.IsDead())
        {
            Vector3 toEnemy = enemy.transform.position - MyPlayer.Instance.transform.position;
            Vector3 direction = VectorExtensions.XZVector(toEnemy);
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
            this.enemyHitCooldowns[collider] = MyTime.time;
            return true;
        }
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x50E320 VA: 0x18050E320
    public ProjectileWhirlwind() : base()
    {
        Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>();
        this.enemyHitCooldowns = dictionary21;
        this.hitCooldown = 0.5f;
    }
}
