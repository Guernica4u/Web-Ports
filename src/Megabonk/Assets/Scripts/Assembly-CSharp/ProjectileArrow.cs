using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4809

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ProjectileArrow : ProjectileBase
{
    public TrailRenderer trailRenderer; // 0x68
    [global::System.NonSerialized] public float upOffset; // 0x70
    [global::System.NonSerialized] public Vector3 pushDir; // 0x74
    [global::System.NonSerialized] public float trailStartWidth; // 0x80
    public static Vector3 baseDir; // static @0x0
    [global::System.NonSerialized] public float speedReduction; // 0x84
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0x88
    // RVA: 0x4E0CA0 VA: 0x1804E0CA0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        if (this.trailRenderer != null)
        {
            if (this.trailStartWidth <= 0f) this.trailStartWidth = this.trailRenderer.startWidth;
            this.trailRenderer.Clear();
            this.trailRenderer.startWidth = this.trailStartWidth * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        }

        this.projectileSpeed = ProjectileUtility.GetArrowSpeed(this.weaponBase);
        this.speedReduction = ProjectileUtility.GetArrowSpeedReduction(this.weaponBase);

        if (projectileIndex == 0)
        {
            float maxDistance = this.projectileSpeed * this.projectileSpeed / (this.speedReduction + this.speedReduction);
            ProjectileArrow.baseDir = SpawnPositions.INVALID_POS;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, maxDistance, 0, true, null);
            if (enemy == null) return false;
            ProjectileArrow.baseDir = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
        }

        if ((ProjectileArrow.baseDir - SpawnPositions.INVALID_POS).sqrMagnitude < 1e-10f) return false;

        Vector3 normalVector = MyPlayer.Instance.playerMovement.normalVector;
        int attackQuantity = WeaponUtility.GetAttackQuantity(this.weaponBase);
        float angle = attackQuantity <= 1 ? 0f : this.GetAngle(projectileIndex, attackQuantity);
        Quaternion rotation = Quaternion.AngleAxis(angle, normalVector);
        Vector3 direction = rotation * ProjectileArrow.baseDir;
        this.transform.rotation = Quaternion.LookRotation(direction, normalVector);
        this.transform.rotation = Quaternion.LookRotation(direction);
        this.transform.position = MyPlayer.Instance.transform.position;
        return true;
    }
    // RVA: 0x4E0B10 VA: 0x1804E0B10
    public float GetAngle(int projectileIndex, int maxIndex)
    {
        if (maxIndex <= 1)
        {
            return 0f;
        }
        float real1 = (float)(maxIndex) * 2.5f;
        float real2 = (0f > real1) == true ? 0f : (real1 > 357.5f) == false ? real1 : 357.5f;
        float real3 = (float)((maxIndex - 0x1));
        float real4 = (float)(projectileIndex) / real3;
        float real5 = (-(real2));
        if ((0f > real4) == true)
        {
            float real6 = 0f;
            return (real2 - real5) * real6 + real5;
        }
        if ((real4 > 1.0f) == false)
        {
            return (real2 - real5) * real4 + real5;
        }
        return (real2 - ((-(real2)))) * 1.0f + real5;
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
    // RVA: 0x4E0C00 VA: 0x1804E0C00 Slot: 8
    public override void MyFixedUpdate()
    {
        float real2;
        if ((0f >= this.projectileSpeed) == true)
        {
            return;
        }
        float real1 = this.projectileSpeed - this.speedReduction;
        if ((0f > real1) == true)
        {
            real2 = 0f;
        }
        else if (((real1) > (99.0f)) == false)
        {
            real2 = real1;
        }
        else
        {
            this.projectileSpeed = 99.0f;
            return;
        }
        this.projectileSpeed = real2;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x4E0C40 VA: 0x1804E0C40
    public void OnDrawGizmosSelected()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.projectileRadius);
    }
    // RVA: 0x4E12D0 VA: 0x1804E12D0
    public ProjectileArrow() : base()
    {
    }
}
