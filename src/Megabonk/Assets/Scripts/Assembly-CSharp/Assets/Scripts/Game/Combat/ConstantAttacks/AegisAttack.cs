using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using System.Collections;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5778

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{

    public partial class AegisAttack : ConstantAttack
    {
        public RandomSfx shieldUseSfx; // 0x28
        public RandomSfx shieldRegenSfx; // 0x30
        public Transform renderer; // 0x38
        public AegisRenderer aegisRenderer; // 0x40
        public Transform[] particles; // 0x48
        public ParticleSystem rootParticles; // 0x50
        [global::System.NonSerialized] public bool isActive; // 0x58
        [global::System.NonSerialized] public int currentAmount; // 0x5c
        [global::System.NonSerialized] public float minAegisCooldown; // 0x60
        [global::System.NonSerialized] public float shieldReadyAtTime; // 0x64
        public static Action<int> A_Used; // static @0x0
        public static Action<int> A_Regen; // static @0x8
        [global::System.NonSerialized] public float nextAmountTime; // 0x68
        // RVA: 0x4A45E0 VA: 0x1804A45E0 Slot: 4
        public override void Init()
        {
            object obj1;
            if (this.renderer == null)
            {
                obj1 = this.renderer;
            }
            else
            {
                GameObject gameObject1 = this.renderer.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    if (this.shieldRegenSfx == null)
                    {
                        obj1 = this.shieldRegenSfx;
                    }
                    else
                    {
                        this.shieldRegenSfx.Play(0f, 1.0f);
                        this.isActive = true;
                        this.currentAmount = 0;
                        this.AmplifyShield(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A44D0 VA: 0x1804A44D0
        public void FixedUpdate()
        {
            if (!this.isActive && MyTime.time > this.shieldReadyAtTime) this.RegenShield();
            if (MyTime.time > this.nextAmountTime) this.AmplifyShield();
        }
        // RVA: 0x4A45E0 VA: 0x1804A45E0
        public void RegenShield()
        {
            object obj1;
            if (this.renderer == null)
            {
                obj1 = this.renderer;
            }
            else
            {
                GameObject gameObject1 = this.renderer.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    if (this.shieldRegenSfx == null)
                    {
                        obj1 = this.shieldRegenSfx;
                    }
                    else
                    {
                        this.shieldRegenSfx.Play(0f, 1.0f);
                        this.isActive = true;
                        this.currentAmount = 0;
                        this.AmplifyShield(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A43D0 VA: 0x1804A43D0
        public void AmplifyShield()
        {
            unsafe
            {
                object obj6;
                this.ResetNextAmountTime();
                if (!this.isActive)
                {
                    return;
                }
                int num1 = this.currentAmount;
                WeaponBase weaponBase1 = this.weaponBase;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                int num2 = WeaponUtility.GetAttackQuantity(weaponBase1);
                if (num1 >= num2)
                {
                    return;
                }
                int num3 = this.currentAmount;
                this.currentAmount = num3 + 1;
                if (this.aegisRenderer == null)
                {
                    obj6 = this.aegisRenderer;
                }
                else
                {
                    this.aegisRenderer.SetAmount(num3 + 1);
                    if (this.shieldRegenSfx == null)
                    {
                        obj6 = this.shieldRegenSfx;
                    }
                    else
                    {
                        this.shieldRegenSfx.Play(0f, 1.0f);
                        Action<int> action11 = AegisAttack.A_Regen;
                        if (action11 == null)
                        {
                            return;
                        }
                        int num4 = this.currentAmount;
                        action11.Invoke(num4);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4A4720 VA: 0x1804A4720
        public void ResetNextAmountTime()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            WeaponBase weaponBase1 = this.weaponBase;
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real2 = WeaponUtility.GetWeaponCooldown(weaponBase1);
            this.nextAmountTime = real2 * 1.5f + real1;
        }
        // RVA: 0x4A4590 VA: 0x1804A4590
        public int GetMaxShields()
        {
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            return WeaponUtility.GetAttackQuantity(weaponBase1); /* tail */
        }
        // RVA: 0x4A47D0 VA: 0x1804A47D0
        public void UseShield(Vector3 enemyFeetPosition)
        {
            float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
            Vector3 position = enemyFeetPosition + Vector3.up * this.transform.localPosition.y;
            Vector3 direction = position - this.transform.position;

            foreach (Transform particle in this.particles)
            {
                particle.transform.localScale = Vector3.one * 5f * sizeMultiplier;
            }
            this.rootParticles.gameObject.SetActive(true);
            this.rootParticles.transform.rotation = Quaternion.LookRotation(direction);
            this.rootParticles.Play();

            List<Collider> colliders = RaycastUtility.ConeCastAll(this.transform.position, direction, sizeMultiplier * 10f, 60f);
            bool useSfx = true;
            foreach (Collider collider in colliders)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
                enemy.DamageFromPlayerWeapon(damageContainer);
                Vector3 hitPosition = collider.ClosestPoint(this.transform.position);
                EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, useSfx);
                useSfx = false;
            }

            this.currentAmount--;
            this.aegisRenderer.SetAmount(this.currentAmount);
            if (this.currentAmount <= 0)
            {
                this.renderer.gameObject.SetActive(false);
                this.isActive = false;
            }
            this.shieldUseSfx.Play(0f, 1f);
            float cooldown = Mathf.Max(WeaponUtility.GetWeaponCooldown(this.weaponBase), this.minAegisCooldown);
            this.shieldReadyAtTime = cooldown + MyTime.time;
            this.nextAmountTime = WeaponUtility.GetWeaponCooldown(this.weaponBase) * 1.5f + MyTime.time;
            Action<int> action = AegisAttack.A_Used;
            if (action != null) action(this.currentAmount);
        }
        // RVA: 0x3D2960 VA: 0x1803D2960
        public bool IsActive()
        {
            return this.isActive;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
        {
        }
        // RVA: 0x4A4650 VA: 0x1804A4650 Slot: 6
        public override void OnStatUpdate(EStat stat)
        {
            if (stat == EStat.AttackSpeed)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                WeaponBase weaponBase1 = this.weaponBase;
                float real1 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                float real2 = WeaponUtility.GetWeaponCooldown(weaponBase1);
                if (((this.shieldReadyAtTime) > (real2 * 1.5f + real1)) == false)
                {
                    float real3 = this.shieldReadyAtTime;
                }
                else
                {
                    float real4 = this.shieldReadyAtTime;
                    this.shieldReadyAtTime = real2 * 1.5f + real1;
                }
                if (((this.nextAmountTime) > (real2 * 1.5f + real1)) == false)
                {
                    float real5 = this.nextAmountTime;
                }
                else
                {
                    float real6 = this.nextAmountTime;
                    this.nextAmountTime = real2 * 1.5f + real1;
                }
            }
        }
        // RVA: 0x4A4580 VA: 0x1804A4580 Slot: 7
        public override float GetAuraRotationSpeed()
        {
            return -3.5f;
        }
        // RVA: 0x4A5030 VA: 0x1804A5030
        public AegisAttack() : base()
        {
            this.minAegisCooldown = 0.2f;
            {} return;
        }
    }
}
