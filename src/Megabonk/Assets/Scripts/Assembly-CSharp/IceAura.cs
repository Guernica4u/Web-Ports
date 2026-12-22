using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4693

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class IceAura : ConstantAttack
{
    [global::System.NonSerialized] public float defaultRadius; // 0x28
    public AttackMuzzle attackMuzzle; // 0x30
    [global::System.NonSerialized] public float radius; // 0x38
    [global::System.NonSerialized] public float cooldown; // 0x3c
    [global::System.NonSerialized] public float oldRadius; // 0x40
    [global::System.NonSerialized] public float scaleTimer; // 0x44
    [global::System.NonSerialized] public float scaleOverTime; // 0x48
    [global::System.NonSerialized] public float minCooldown; // 0x4c
    public ParticleSystem psRing; // 0x50
    public ParticleSystem psSmoke; // 0x58
    public ParticleSystem psSnow; // 0x60
    [global::System.NonSerialized] public ParticleSystem.EmissionModule emissionSmoke; // 0x68
    [global::System.NonSerialized] public ParticleSystem.EmissionModule emissionSnow; // 0x70
    [global::System.NonSerialized] public bool inited; // 0x78
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0x7c
    // RVA: 0x4991C0 VA: 0x1804991C0 Slot: 4
    public override void Init()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        this.defaultRadius = vector31.x;
        float real1 = vector31.x;
        float real2 = vector31.y;
        float real3 = vector31.z;
        this.UpdateSize();
        this.UpdateCooldown(); return;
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
    // RVA: 0x499210 VA: 0x180499210 Slot: 6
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
    // RVA: 0x499540 VA: 0x180499540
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
    // RVA: 0x4995F0 VA: 0x1804995F0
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
    // RVA: 0x4994A0 VA: 0x1804994A0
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
        if (this.attackMuzzle == null)
        {
            throw new NullReferenceException();
        }
        this.attackMuzzle.Set(1, this.cooldown);
        this.RefreshParticles(); return;
    }
    // RVA: 0x499230 VA: 0x180499230
    public void RefreshParticles()
    {
        if (!this.inited)
        {
            this.emissionSmoke = this.psSmoke.emission;
            this.emissionSnow = this.psSnow.emission;
        }
        float t = Mathf.Clamp01((0.4f - this.cooldown) / 0.34f);
        ParticleSystem.Burst[] smokeBursts = new ParticleSystem.Burst[1];
        smokeBursts[0] = new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Clamp01(t) * -9f + 11f));
        this.emissionSmoke.SetBursts(smokeBursts);
        ParticleSystem.Burst[] snowBursts = new ParticleSystem.Burst[1];
        snowBursts[0] = new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Clamp01(t) * -13f + 15f));
        this.emissionSnow.SetBursts(snowBursts);
    }
    // RVA: 0x499160 VA: 0x180499160
    public void InitParticles()
    {
        ParticleSystem particleSystem1;
        if (this.inited)
        {
            return;
        }
        if (this.psSmoke == null)
        {
            particleSystem1 = this.psSmoke;
        }
        else
        {
            ParticleSystem.EmissionModule emissionModule1 = (ParticleSystem.EmissionModule)(this.psSmoke.emission);
            this.emissionSmoke = emissionModule1;
            if (this.psSnow == null)
            {
                particleSystem1 = this.psSnow;
            }
            else
            {
                ParticleSystem.EmissionModule emissionModule2 = (ParticleSystem.EmissionModule)(this.psSnow.emission);
                this.emissionSnow = emissionModule2;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x499130 VA: 0x180499130
    public float GetFreezeTime()
    {
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        return this.weaponBase.GetValue(EStat.DurationMultiplier); /* tail */
    }
    // RVA: 0x498BE0 VA: 0x180498BE0
    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;
        this.attackMuzzle.Play();

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        bool useSfx = true;
        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
            if (enemy.IsDeadOrDyingNextFrame()) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            float freezeTime = this.weaponBase.GetValue(EStat.DurationMultiplier);
            enemy.AddDebuff(EDebuff.Freeze, damageContainer, freezeTime, 1);

            Vector3 hitPosition = colliders[i].ClosestPoint(MyPlayer.Instance.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, useSfx);
            useSfx = false;
        }
    }
    // RVA: 0x499710 VA: 0x180499710
    public IceAura() : base()
    {
        this.scaleOverTime = 1.0f;
        this.minCooldown = 0.06f;
    }
}
