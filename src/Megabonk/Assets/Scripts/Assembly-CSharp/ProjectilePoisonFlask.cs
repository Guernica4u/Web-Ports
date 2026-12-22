using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4826

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectilePoisonFlask : ProjectileBase
{
    public Rigidbody rb; // 0x68
    [global::System.NonSerialized] public float defaultProjectileRadius; // 0x70
    [global::System.NonSerialized] public float maxProjectileSpeed; // 0x74
    public static Collider[] enemyCollidersBuffer; // static @0x0
    public float explosionRadius; // 0x78
    public EffectPlayer effect; // 0x80
    [global::System.NonSerialized] public Vector3 explosionSizeDefault; // 0x88
    // RVA: 0x4F0240 VA: 0x1804F0240 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        if (this.explosionSizeDefault.sqrMagnitude >= 1e-10f)
        {
            return this.PjA_InitBallistic(projectileIndex);
        }
        if (this.effect == null) return false;
        this.explosionSizeDefault = this.effect.transform.localScale;
        return this.PjA_InitBallistic(projectileIndex);
    }
    // RVA: 0x4EFDB0 VA: 0x1804EFDB0
    public float GetSpeed()
    {
        float real1 = this.projectileSpeed;
        float real2 = this.maxProjectileSpeed;
        return (real1 < real2 ? real1 : real2);
    }
    // RVA: 0x4EFDF0 VA: 0x1804EFDF0 Slot: 7
    public override void StepMovement()
    {
        Vector3 position = this.transform.position;
        Collider[] buffer = ProjectilePoisonFlask.enemyCollidersBuffer;
        int count = Physics.OverlapSphereNonAlloc(position, this.projectileRadius, buffer);

        bool hit = false;
        for (int i = 0; i < count; i++)
        {
            hit = this.CheckCollision(buffer[i], Vector3.zero);
            if (hit) break;
        }

        Vector3 moveDir = this.GetMovementDirection().normalized;
        Vector3 velocity = this.rb.velocity;
        this.projectileSpeed = Time.fixedDeltaTime * velocity.magnitude;
        if (hit) return;

        int hitCount = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, moveDir, ProjectileBase.raycastBuffer,
            this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
        if (hitCount <= 0) return;

        Collider collider = ProjectileBase.raycastBuffer[0].collider;
        Vector3 normal = ProjectileBase.raycastBuffer[0].normal;
        this.CheckCollision(collider, normal);
    }
    // RVA: 0x4EFDC0 VA: 0x1804EFDC0 Slot: 11
    public override bool HitEnemy(Collider collider, Vector3 normal)
    {
        this.ExplodeFlask();
        return true;
    }
    // RVA: 0x4EFDE0 VA: 0x1804EFDE0 Slot: 13
    public override void HitOther(Collider collider, Vector3 normal)
    {
        this.ExplodeFlask(); return;
    }
    // RVA: 0x4EFC10 VA: 0x1804EFC10
    public float GetExplosionRadius()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        float real1 = this.explosionRadius;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        return real2 * real1;
    }
    // RVA: 0x4EFD60 VA: 0x1804EFD60
    public float GetPoisonDuration()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        return WeaponUtility.GetDuration(weaponBase1); /* tail */
    }
    // RVA: 0x4EFCE0 VA: 0x1804EFCE0
    public int GetNumPoisonStacks()
    {
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        float real1 = this.weaponBase.GetValue(EStat.DamageMultiplier);
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real2 = Math.Floor((double)(real1));
        return (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
    }
    // RVA: 0x4EF5D0 VA: 0x1804EF5D0
    public void ExplodeFlask()
    {
        this.effect.transform.SetParent(null);
        this.effect.transform.position = this.transform.position;
        this.effect.gameObject.SetActive(false);
        this.effect.gameObject.SetActive(true);
        this.effect.transform.localScale = this.explosionSizeDefault * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        this.effect.Play();

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.explosionRadius, out colliders);
        if (count <= 0)
        {
            this.ProjectileDone();
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            int stacks = this.GetNumPoisonStacks();
            for (int j = 0; j < stacks; j++)
            {
                enemy.AddDebuff(EDebuff.Poison, damageContainer, this.GetPoisonDuration(), 1);
            }

            this.weaponAttack.ProjectileHit(enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position), this.GetMovementDirection(), true, true);
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x4EFC80 VA: 0x1804EFC80 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.rb.velocity;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real2, y = real3, z = real4 };
        vector31 = vector32.normalized;
        return vector31;
    }
    // RVA: 0x4F0970 VA: 0x1804F0970
    public ProjectilePoisonFlask() : base()
    {
        this.defaultProjectileRadius = 0.6f;
        this.maxProjectileSpeed = 40.0f;
        this.explosionRadius = 5.0f;
        this.explosionSizeDefault.x = Vector3.zero.x;
        this.explosionSizeDefault.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        this.explosionSizeDefault.z = real1;
    }
    // RVA: 0x4F08D0 VA: 0x1804F08D0
    static ProjectilePoisonFlask()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        Collider[] colliderArray1 = new Collider[EnemyManager.maxNumEnemiesPooled];
        ProjectilePoisonFlask.enemyCollidersBuffer = colliderArray1;
    }
}
