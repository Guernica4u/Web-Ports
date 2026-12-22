using System.Collections.Generic;
using UnityEngine.Pool;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4827

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ProjectileRocket : ProjectileBase
{
    public Rocket rocket; // 0x68
    [global::System.NonSerialized] public string damageSource; // 0x70
    // RVA: 0x4F0A10 VA: 0x1804F0A10
    public void Awake()
    {
        if (this.rocket == null)
        {
            throw new NullReferenceException();
        }
        Action action1 = this.rocket.A_ProjectileDone;
        Rocket rocket1 = this.rocket;
        Action action2 = new Action(this.OnRocketDone);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            rocket1.A_ProjectileDone = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            rocket1.A_ProjectileDone = null;
        }
    }
    // RVA: 0x4F0C10 VA: 0x1804F0C10 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        Vector3 position = this.transform.position;
        float range = WeaponUtility.GetWeaponRange(this.weaponBase);
        bool useVision = this.weaponBase.weaponData.useVision;
        Enemy enemy = EnemyTargeting.GetEnemy(position, range, projectileIndex, useVision, null);
        if (enemy == null) return false;

        this.rocket.Set(this.transform.position, 0f, 0f, this.weaponBase, false, this.damageSource);
        this.rocket.targetEnemy = enemy;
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
    // RVA: 0x4F0B10 VA: 0x1804F0B10
    public void OnDestroy()
    {
        if (this.rocket == null)
        {
            throw new NullReferenceException();
        }
        Action action1 = this.rocket.A_ProjectileDone;
        Rocket rocket1 = this.rocket;
        Action action2 = new Action(this.OnRocketDone);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            rocket1.A_ProjectileDone = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            rocket1.A_ProjectileDone = null;
        }
    }
    // RVA: 0x44C360 VA: 0x18044C360
    public void OnRocketDone()
    {
        this.ProjectileDone(); return;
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
    // RVA: 0x4F0E10 VA: 0x1804F0E10
    public ProjectileRocket() : base()
    {
        Type type1 = typeof(EWeapon);
        string text1 = (EWeapon.Rockets).ToString();
        this.damageSource = text1;
    }
}
