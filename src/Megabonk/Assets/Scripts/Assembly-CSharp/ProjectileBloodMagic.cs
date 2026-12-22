using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4813

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ProjectileBloodMagic : ProjectileBase
{
    [global::System.NonSerialized] public Enemy target; // 0x68
    // RVA: 0x4E58F0 VA: 0x1804E58F0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
            projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float meshRadius = enemy.__field_meshRadius;
        Vector3 random = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere);
        this.transform.position = enemy.GetFeetPosition() + new Vector3(
            meshRadius * 0.4f * random.x, meshRadius * 0.4f * random.y, meshRadius * 0.4f * random.z);
        this.target = enemy;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return true;

        for (int i = 0; i < count; i++)
        {
            Enemy hitEnemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out hitEnemy)) continue;
            if (hitEnemy.IsDead()) continue;

            Vector3 direction = hitEnemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, hitEnemy, direction, -1f);
            hitEnemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(hitEnemy.collider.ClosestPoint(MyPlayer.Instance.transform.position),
                this.GetMovementDirection(), true, true);
        }
        return true;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x331AB0 VA: 0x180331AB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        __ret.x = Vector3.zero.x;
        __ret.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        __ret.z = real1;
        return __ret;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x4E5820 VA: 0x1804E5820 Slot: 9
    public override void MyUpdate()
    {
        Enemy enemy1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            return;
        }
        if (this.target == null)
        {
            Enemy enemy2 = this.target;
        }
        else
        {
            if (this.target.IsDead())
            {
                return;
            }
            Transform transform1 = this.transform;
            if (this.target == null)
            {
                Enemy enemy3 = this.target;
            }
            else
            {
                Vector3 vector31 = this.target.GetFeetPosition();
                if (transform1 == null)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                }
                else
                {
                    float real4 = vector31.z;
                    float real5 = vector31.z;
                    float real6 = vector31.y;
                    float real7 = vector31.x;
                    float real8 = vector31.x;
                    float real9 = vector31.y;
                    transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x4E5E70 VA: 0x1804E5E70
    public ProjectileBloodMagic() : base()
    {
    }
}
