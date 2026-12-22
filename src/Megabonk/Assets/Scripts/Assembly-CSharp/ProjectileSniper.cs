using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4831

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileSniper : ProjectileBase
{
    public Vector3 attackDir; // 0x68
    [global::System.NonSerialized] public float bulletSpeed; // 0x74
    [global::System.NonSerialized] public float maxDistance; // 0x78
    [global::System.NonSerialized] public float distTravelled; // 0x7c
    [global::System.NonSerialized] public RaycastHit hitRaycast; // 0x80
    public static RaycastHit[] raycastBuffer; // static @0x0
    // RVA: 0x50D090 VA: 0x18050D090 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        RaycastHit hit = default;
        this.attackDir = this.GetAttackDir(projectileIndex).normalized;
        this.transform.position = this.GetShootingPosition();
        this.transform.rotation = Quaternion.LookRotation(this.attackDir);
        this.transform.localScale = Vector3.one * this.projectileRadius;
        if (Physics.Raycast(this.transform.position, this.attackDir, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
        {
            this.hitRaycast = hit;
            this.maxDistance = hit.distance;
        }
        else
        {
            this.maxDistance = 999f;
        }
        this.distTravelled = 0f;
        this.Hitscan(this.weaponBase, this.projectileRadius);
        return true;
    }
    // RVA: 0x50C7A0 VA: 0x18050C7A0
    public Vector3 GetShootingPosition()
    {
        Vector3 __ret = default;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                float real1;
                float real2;
                float real3;
                object obj12;
                Vector3 vector31 = transform1.position;
                if (this.weaponBase == null)
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    obj12 = this.weaponBase;
                }
                else
                {
                    WeaponData weaponData1 = this.weaponBase.weaponData;
                    if (weaponData1 == null)
                    {
                        real1 = vector31.z;
                        real2 = vector31.y;
                        real3 = vector31.x;
                        obj12 = this.weaponBase;
                    }
                    else
                    {
                        float real4 = this.weaponBase.weaponData.spawnOffset.y;
                        float real5 = vector31.x;
                        float real6 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + vector31.x;
                        __ret.x = real6;
                        float real7 = vector31.y;
                        float real8 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + vector31.z;
                        float real9 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + vector31.y;
                        __ret.y = real9;
                        float real10 = vector31.z;
                        __ret.z = real8;
                        return __ret;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50C120 VA: 0x18050C120
    public Vector3 GetAttackDir(int projectileIndex)
    {
        Vector3 ret = default;
        ret = MyPlayer.Instance.playerRenderer.transform.forward;
        if (MyPlayer.Instance.playerInput.aiming)
        {
            Vector3 crosshair = CrosshairUi.GetCrosshairRaycastPosition();
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(crosshair.x, crosshair.y, 0f));
            ret = ray.direction;
            RaycastHit hit;
            if (Physics.SphereCast(ray, this.projectileRadius, out hit, 999f, (int)GameManager.Instance.whatIsEnemy))
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(hit.collider, out enemy)) return ret;
                Vector3 hitPoint = hit.point;
                Vector3 enemyFeet = enemy.GetFeetPosition();
                Vector3 playerFeet = MyPlayer.Instance.GetFeetPosition();
                ret = new Vector3(hitPoint.x - playerFeet.x, enemyFeet.y - playerFeet.y, hitPoint.z - playerFeet.z).normalized;
                return ret;
            }
            else if (Physics.SphereCast(ray, this.projectileRadius, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
            {
                ret = (hit.point - this.GetShootingPosition()).normalized;
                return ret;
            }
            return ret;
        }

        Enemy target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (target == null) return ret;
        return (target.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
    }
    // RVA: 0x50C780 VA: 0x18050C780 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        float real1 = this.attackDir.x;
        float real2 = this.attackDir.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.attackDir.z;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x50CDB0 VA: 0x18050CDB0 Slot: 9
    public override void MyUpdate()
    {
        if (this.distTravelled >= this.maxDistance) return;

        float step = this.bulletSpeed * MyTime.deltaTime;
        this.transform.position = this.transform.position + this.attackDir * step;
        this.distTravelled += step;
        if (this.distTravelled < this.maxDistance) return;

        GameObject hit = PoolManager.Instance.bulletHitPool.Get();
        if (hit == null) return;
        hit.transform.position = this.hitRaycast.point + this.hitRaycast.normal * 0.01f;
        hit.transform.rotation = Quaternion.LookRotation(this.hitRaycast.normal);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x50C8E0 VA: 0x18050C8E0
    public void Hitscan(WeaponBase weaponBase, float radius)
    {
        int count = Physics.SphereCastNonAlloc(this.transform.position, radius, this.attackDir, ProjectileSniper.raycastBuffer,
            this.maxDistance, (int)GameManager.Instance.whatIsEnemy);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Collider collider = ProjectileSniper.raycastBuffer[i].collider;
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
        }
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x50D430 VA: 0x18050D430
    public ProjectileSniper() : base()
    {
        this.attackDir.x = Vector3.forward.x;
        this.attackDir.y = Vector3.forward.y;
        float real1 = Vector3.forward.z;
        this.attackDir.z = real1;
        this.bulletSpeed = 800.0f;
    }
    // RVA: 0x50D390 VA: 0x18050D390
    static ProjectileSniper()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        RaycastHit[] raycastHitArray1 = new RaycastHit[EnemyManager.maxNumEnemiesPooled + 1];
        ProjectileSniper.raycastBuffer = raycastHitArray1;
    }
}
