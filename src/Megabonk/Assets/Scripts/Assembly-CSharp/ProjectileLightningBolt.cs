using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4822

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ProjectileLightningBolt : ProjectileBase
{
    // RVA: 0x4ED980 VA: 0x1804ED980 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
            projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        Vector3 direction = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        damageContainer.element = EElement.Lightning;
        WeaponUtility.LightningStrike(enemy, this.maxBounces, damageContainer, sizeMultiplier * 7f, 0.5f);
        return true;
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
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x4EDC50 VA: 0x1804EDC50
    public ProjectileLightningBolt() : base()
    {
    }
}
