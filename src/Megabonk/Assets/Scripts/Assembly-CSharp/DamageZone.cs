using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4696

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DamageZone : MonoBehaviour
{
    [global::System.NonSerialized] public WeaponBase weaponBase; // 0x20
    public float cooldown; // 0x28
    public TrailRenderer trailRenderer; // 0x30
    public float defaultRadius; // 0x38
    [global::System.NonSerialized] public float radius; // 0x3c
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0x40
    // RVA: 0x48C950 VA: 0x18048C950
    public void Set(WeaponBase weaponBase)
    {
        this.weaponBase = weaponBase;
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        float real2 = real1 * this.defaultRadius;
        this.radius = real2;
        Transform transform1 = this.transform;
        float real3 = (real1 * Vector3.one).x;
        float real4 = real1 * Vector3.one.y;
        float real5 = real1 * Vector3.one.z;
        if (transform1 != null)
        {
            transform1.localScale = new Vector3 { x = real3, y = real4, z = real5 };
            TrailRenderer trailRenderer1 = this.trailRenderer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(trailRenderer1 != null))
            {
                return;
            }
            if (this.trailRenderer == null)
            {
                var obj8 = this.trailRenderer;
            }
            else
            {
                this.trailRenderer.startWidth = real1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48CAA0 VA: 0x18048CAA0
    public void UpdateSize()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        float real2 = real1 * this.defaultRadius;
        this.radius = real2;
        Transform transform1 = this.transform;
        float real3 = (real1 * Vector3.one).x;
        float real4 = real1 * Vector3.one.y;
        float real5 = real1 * Vector3.one.z;
        if (transform1 != null)
        {
            transform1.localScale = new Vector3 { x = real3, y = real4, z = real5 };
            TrailRenderer trailRenderer1 = this.trailRenderer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(trailRenderer1 != null))
            {
                return;
            }
            if (this.trailRenderer == null)
            {
                var obj8 = this.trailRenderer;
            }
            else
            {
                this.trailRenderer.startWidth = real1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48C450 VA: 0x18048C450
    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            Vector3 hitPos = colliders[i].ClosestPoint(this.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPos, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, i == 0);
        }
    }
    // RVA: 0x48C8F0 VA: 0x18048C8F0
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
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.defaultRadius);
    }
    // RVA: 0x48CBE0 VA: 0x18048CBE0
    public DamageZone() : base()
    {
        this.cooldown = 0.25f;
        this.defaultRadius = 1.0f;
        {} return;
    }
}
