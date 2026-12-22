using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4814

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ProjectileBluetooth : ProjectileBase
{
    [global::System.NonSerialized] public Enemy target; // 0x68
    [global::System.NonSerialized] public GameObject lastTarget; // 0x70
    // RVA: 0x4E6980 VA: 0x1804E6980 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.lastHitEnemy = null;

        Vector3 forward = this.transform.forward;
        this.transform.position = this.transform.position + forward * this.weaponBase.weaponData.spawnOffset.z;

        this.target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (this.target == null) return false;

        this.lastTarget = this.target.gameObject;
        this.direction = (this.target.GetCenterPosition() - this.transform.position).normalized;
        this.transform.rotation = Quaternion.LookRotation(this.direction);
        return true;
    }
    // RVA: 0x4E5EC0 VA: 0x1804E5EC0 Slot: 12
    public override void FindMovementDirection()
    {
        this.target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), 1, this.weaponBase.weaponData.useVision, this.lastTarget);
        if (this.target == null)
        {
            this.direction = Vector3.zero;
            return;
        }
        this.direction = (this.target.GetCenterPosition() - this.transform.position).normalized;
        this.lastTarget = this.target.gameObject;
    }
    // RVA: 0x4E6140 VA: 0x1804E6140 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        Enemy enemy1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            float real1 = this.direction.x;
            float real2 = this.direction.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.direction.z;
            __ret.z = real3;
            return __ret;
        }
        if (this.target == null)
        {
            Enemy enemy2 = this.target;
        }
        else
        {
            Vector3 vector31 = this.target.GetCenterPosition();
            float real4 = vector31.x;
            float real5 = vector31.y;
            float real6 = vector31.z;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector32 = transform1.position;
                float real7 = real4 - vector32.x;
                float real8 = real5 - vector32.y;
                float real9 = real6 - vector32.z;
                float real10 = real4 - vector32.x;
                float real11 = real5 - vector32.y;
                float real12 = real6 - vector32.z;
                float real13 = vector32.x;
                float real14 = vector32.y;
                float real15 = vector32.z;
                Vector3 vector33 = new Vector3 { x = real7, y = real8, z = real9 };
                vector32 = vector33.normalized;
                float real16 = vector32.x;
                float real17 = vector32.x;
                float real18 = vector32.y;
                float real19 = vector32.y;
                this.direction.x = real17;
                this.direction.y = real19;
                __ret.x = real17;
                __ret.y = real19;
                float real20 = vector32.z;
                this.direction.z = real20;
                __ret.z = real20;
                return __ret;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E65D0 VA: 0x1804E65D0 Slot: 7
    public override void StepMovement()
    {
        if (this.target == null || this.target.IsDead()) this.FindMovementDirection();
        if (this.target == null)
        {
            this.ProjectileDone();
            return;
        }

        Vector3 toTarget = this.target.GetCenterPosition() - this.transform.position;
        Vector3 moveDir = this.GetMovementDirection();
        Vector3 velocity = moveDir * this.projectileSpeed;

        if (this.projectileRadius >= toTarget.sqrMagnitude) this.HitTarget();

        Vector3 move = velocity.sqrMagnitude > toTarget.sqrMagnitude ? toTarget : velocity;
        this.transform.position = this.transform.position + move;

        this.transform.rotation = move.sqrMagnitude < 1e-10f ? Quaternion.identity : Quaternion.LookRotation(move);
    }
    // RVA: 0x4E6320 VA: 0x1804E6320
    public void HitTarget()
    {
        WeaponBase weaponBase = this.weaponBase;
        Enemy enemy = this.target;
        Vector3 direction = this.GetMovementDirection().normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);

        this.target.DamageFromPlayerWeapon(damageContainer);
        this.weaponAttack.ProjectileHit(this.target.collider.ClosestPointOnBounds(this.transform.position), this.GetMovementDirection(), true, true);

        int bounces = this.bounces;
        this.bounces = bounces + 1;
        if (bounces >= this.maxBounces) this.ProjectileDone();

        if (this.weaponBase.weaponData.amplificationMode == 0 && this.weaponBase.weaponData.canBounce)
        {
            this.FindMovementDirection();
            if (this.direction.sqrMagnitude < 1e-10f) this.ProjectileDone();
        }
    }
    // RVA: 0x4E62A0 VA: 0x1804E62A0 Slot: 11
    public override bool HitEnemy(Collider collider, Vector3 normal)
    {
        Enemy enemy1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            return false;
        }
        if (this.target == null)
        {
            throw new NullReferenceException();
        }
        bool flag2 = this.target.IsDead();
        return false;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 13
    public override void HitOther(Collider collider, Vector3 normal)
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x4E6CF0 VA: 0x1804E6CF0
    public ProjectileBluetooth() : base()
    {
    }
}
