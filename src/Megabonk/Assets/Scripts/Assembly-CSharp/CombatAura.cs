using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4691

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

public partial class CombatAura : ConstantAttack
{
    [global::System.NonSerialized] public float defaultRadius; // 0x28
    public ParticleSystem[] particles; // 0x30
    [global::System.NonSerialized] public Color[] defaultColors; // 0x38
    [global::System.NonSerialized] public float radius; // 0x40
    [global::System.NonSerialized] public float cooldown; // 0x44
    [global::System.NonSerialized] public float oldRadius; // 0x48
    [global::System.NonSerialized] public float scaleTimer; // 0x4c
    [global::System.NonSerialized] public float scaleOverTime; // 0x50
    [global::System.NonSerialized] public float fadeMultiplier; // 0x54
    [global::System.NonSerialized] public float minSizeMultiplier; // 0x58
    [global::System.NonSerialized] public float maxSizeMultiplier; // 0x5c
    [global::System.NonSerialized] public float minCooldown; // 0x60
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0x64
    // RVA: 0x3532F0 VA: 0x1803532F0 Slot: 4
    public override void Init()
    {
        this.defaultColors = new Color[this.particles.Length];
        for (int i = 0; i < this.particles.Length; i++)
        {
            this.defaultColors[i] = this.particles[i].startColor;
        }
        this.defaultRadius = this.transform.localScale.x;
        this.UpdateSize();
        this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
        if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
    }
    // RVA: 0x3528B0 VA: 0x1803528B0 Slot: 5
    public override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
    {
        if (this.weaponBase == null)
        {
            var obj1 = this.weaponBase;
        }
        else
        {
            WeaponData weaponData1 = this.weaponBase.weaponData;
            if (weaponData1 != null)
            {
                if (unchecked((int)(this.weaponBase.weaponData.eWeapon)) != unchecked((int)(weapon)))
                {
                    return;
                }
                this.OnStatUpdate(stat);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x353480 VA: 0x180353480 Slot: 6
    public override void OnStatUpdate(EStat stat)
    {
        if (stat == EStat.SizeMultiplier)
        {
            this.UpdateSize(); return;
        }
        else
        {
            if (stat != EStat.AttackSpeed)
            {
                return;
            }
            this.UpdateCooldown(); return;
        }
    }
    // RVA: 0x3532E0 VA: 0x1803532E0 Slot: 7
    public override float GetAuraRotationSpeed()
    {
        return 2.0f;
    }
    // RVA: 0x353510 VA: 0x180353510
    public void UpdateSize()
    {
        this.oldRadius = this.radius;
        this.scaleTimer = 0.0f;
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        float real2 = real1 * this.defaultRadius;
        this.radius = real2;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real3 = this.radius;
        float real4 = this.radius;
        float real5 = this.radius;
        transform1.localScale = new Vector3 { x = real3, y = real4, z = real5 };
    }
    // RVA: 0x3535C0 VA: 0x1803535C0
    public void Update()
    {
        if ((this.scaleTimer >= 1.0f) == true)
        {
            float real1 = this.scaleTimer;
            return;
        }
        float real2 = this.scaleTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = MyTime.deltaTime / this.scaleOverTime + real2;
        this.scaleTimer = real3;
        if ((real3 > 1.0f) != false)
        {
            this.scaleTimer = 1.0f;
        }
        float real4 = this.radius;
        float real5 = this.oldRadius;
        float real6 = Easing.InOutCirc(this.scaleTimer);
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real8 = (real4 - real5) * real7 + real5;
        transform1.localScale = new Vector3 { x = real8, y = real8, z = real8 };
    }
    // RVA: 0x3534A0 VA: 0x1803534A0
    public void UpdateCooldown()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetWeaponCooldown(weaponBase1);
        this.cooldown = real1;
        if ((this.minCooldown > real1) != false)
        {
            this.cooldown = this.minCooldown;
            float real2 = this.minCooldown;
        }
    }
    // RVA: 0x352DC0 VA: 0x180352DC0
    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        int hits = 0;
        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
            if (enemy.IsDeadOrDyingNextFrame()) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            // at most 20 hit effects per tick; the sound only plays for the first one
            if (hits >= 20) continue;
            Vector3 hitPosition = colliders[i].ClosestPointOnBounds(MyPlayer.Instance.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, hits == 0);
            hits++;
        }
    }
    // RVA: 0x3536E0 VA: 0x1803536E0
    public CombatAura() : base()
    {
        this.scaleOverTime = 1.0f;
        this.fadeMultiplier = 0.25f;
        this.minSizeMultiplier = 1.5f;
        this.maxSizeMultiplier = 8.0f;
        this.minCooldown = 0.04f;
    }
}
