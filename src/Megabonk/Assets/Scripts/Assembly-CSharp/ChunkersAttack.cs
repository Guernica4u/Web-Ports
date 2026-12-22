using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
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
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4689

using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChunkersAttack : ConstantAttack
{
    public RandomSfx regenSfx; // 0x28
    public RotatingProjectiles rotatingProjectiles; // 0x30
    [global::System.NonSerialized] public int currentAmount; // 0x38
    [global::System.NonSerialized] public float shieldReadyAtTime; // 0x3c
    [global::System.NonSerialized] public float rotationSpeed; // 0x40
    [global::System.NonSerialized] public float cooldown; // 0x44
    [global::System.NonSerialized] public float minCooldown; // 0x48
    [global::System.NonSerialized] public float duration; // 0x4c
    [global::System.NonSerialized] public int amount; // 0x50
    [global::System.NonSerialized] public float startTime; // 0x54
    [global::System.NonSerialized] public float stopTime; // 0x58
    [global::System.NonSerialized] public float nextStartTime; // 0x5c
    [global::System.NonSerialized] public bool isAttacking; // 0x60
    // RVA: 0x3522D0 VA: 0x1803522D0 Slot: 4
    public override void Init()
    {
        unsafe
        {
            ChunkersAttack chunkersAttack2;
            ChunkersAttack chunkersAttack1 = this;
            RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
            if (rotatingProjectiles1 == null)
            {
                throw new NullReferenceException();
            }
            WeaponBase weaponBase1 = this.weaponBase;
            rotatingProjectiles1.weaponBase = weaponBase1;
            rotatingProjectiles1.TryInit();
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            Type type1 = Type.GetTypeFromHandle(typeof(EStat).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
            Array array1 = Enum.GetValues(type1);
            if (array1 == null)
            {
                throw new NullReferenceException();
            }
            IEnumerator enumerator1 = array1.GetEnumerator();
            IEnumerator enumerator2 = enumerator1;
            long num2 = 0;
            object obj10 = null;
            IEnumerator enumerator3 = enumerator1;
            try
            {
                while (enumerator3 != null)
                {
                    IEnumerator enumerator4 = enumerator3;
                    IEnumerator enumerator5 = enumerator3;
                    IEnumerator enumerator6 = enumerator4;
                    IEnumerator enumerator7 = enumerator5;
                    bool obj27 = enumerator7.MoveNext();
                    if (!obj27)
                    {
                        goto L_180352534;
                    }
                    if (enumerator6 == null)
                    {
                        throw new NullReferenceException();
                    }
                    IEnumerator enumerator10 = enumerator6;
                    IEnumerator enumerator11 = enumerator6;
                    IEnumerator enumerator12 = enumerator10;
                    IEnumerator enumerator13 = enumerator11;
                    object obj42 = enumerator13.Current;
                    if (obj42 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(obj42 is EStat))
                    {
                        throw new InvalidCastException();
                    }
                    EStat obj43 = (EStat)obj42;
                    this.OnStatUpdate((EStat)(((int)obj43)));
                    enumerator3 = enumerator12;
                }
                throw new NullReferenceException();
            }
            catch (System.Exception __ex)
            {
                (enumerator2 as System.IDisposable)?.Dispose();
                throw;
                chunkersAttack2 = chunkersAttack1;
            }
            L_180352534:
            (enumerator2 as System.IDisposable)?.Dispose();
            chunkersAttack2 = this;
            chunkersAttack2.nextStartTime = 2.0f;
            return;
            L_180352571:
            throw new InvalidCastException();
            L_180352579:
            throw new NullReferenceException();
            L_18035257e:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x352040 VA: 0x180352040
    public void FindNewTimes()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        this.startTime = real1;
        this.stopTime = real1 + this.duration;
        this.nextStartTime = real1 + this.duration + this.cooldown;
    }
    // RVA: 0x352C20 VA: 0x180352C20
    public void StartAttack()
    {
        this.isAttacking = true;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        this.startTime = real1;
        this.stopTime = real1 + this.duration;
        float real2 = real1 + this.duration + this.cooldown;
        this.nextStartTime = real2;
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        if (rotatingProjectiles1 != null)
        {
            AudioSource audioSource1;
            rotatingProjectiles1.fadeTimer = 0.0f;
            rotatingProjectiles1.isActive = true;
            if (rotatingProjectiles1.audioSpawn == null)
            {
                audioSource1 = rotatingProjectiles1.audioSpawn;
            }
            else
            {
                rotatingProjectiles1.audioSpawn.Play();
                if (rotatingProjectiles1.audioLoop == null)
                {
                    audioSource1 = rotatingProjectiles1.audioLoop;
                }
                else
                {
                    rotatingProjectiles1.audioLoop.Play();
                    float real3 = MyTime.time;
                    rotatingProjectiles1.startTime = real3;
                    rotatingProjectiles1.endTime = real3 + rotatingProjectiles1.duration;
                    GameObject gameObject1 = rotatingProjectiles1.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false);
                        GameObject gameObject2 = rotatingProjectiles1.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(true); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x352D80 VA: 0x180352D80
    public void StopAttack()
    {
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        this.isAttacking = false;
        if (rotatingProjectiles1 == null)
        {
            throw new NullReferenceException();
        }
        rotatingProjectiles1.fadeTimer = 0.0f;
        rotatingProjectiles1.isActive = false;
    }
    // RVA: 0x3520B0 VA: 0x1803520B0
    public void FixedUpdate()
    {
        if (this.isAttacking)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.stopTime)) == false)
            {
                return;
            }
            RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
            this.isAttacking = false;
            if (rotatingProjectiles1 != null)
            {
                rotatingProjectiles1.fadeTimer = 0.0f;
                rotatingProjectiles1.isActive = false;
                return;
            }
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real2 = MyTime.time;
            if (((real2) >= (this.nextStartTime)) == false)
            {
                if (!this.isAttacking)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real3 = MyTime.time;
                if (((real3) >= (this.stopTime)) == false)
                {
                    return;
                }
                RotatingProjectiles rotatingProjectiles2 = this.rotatingProjectiles;
                this.isAttacking = false;
                if (rotatingProjectiles2 != null)
                {
                    rotatingProjectiles2.fadeTimer = 0.0f;
                    rotatingProjectiles2.isActive = false;
                    return;
                }
            }
            else
            {
                this.isAttacking = true;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real4 = MyTime.time;
                this.startTime = real4;
                this.stopTime = real4 + this.duration;
                float real5 = real4 + this.duration + this.cooldown;
                this.nextStartTime = real5;
                RotatingProjectiles rotatingProjectiles3 = this.rotatingProjectiles;
                if (rotatingProjectiles3 != null)
                {
                    object obj4;
                    rotatingProjectiles3.fadeTimer = 0.0f;
                    rotatingProjectiles3.isActive = true;
                    if (rotatingProjectiles3.audioSpawn == null)
                    {
                        obj4 = rotatingProjectiles3.audioSpawn;
                    }
                    else
                    {
                        rotatingProjectiles3.audioSpawn.Play();
                        if (rotatingProjectiles3.audioLoop == null)
                        {
                            obj4 = rotatingProjectiles3.audioLoop;
                        }
                        else
                        {
                            rotatingProjectiles3.audioLoop.Play();
                            float real6 = MyTime.time;
                            rotatingProjectiles3.startTime = real6;
                            rotatingProjectiles3.endTime = real6 + rotatingProjectiles3.duration;
                            GameObject gameObject1 = rotatingProjectiles3.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(false);
                                GameObject gameObject2 = rotatingProjectiles3.gameObject;
                                if (gameObject2 != null)
                                {
                                    gameObject2.SetActive(true); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 7
    public override float GetAuraRotationSpeed()
    {
        return 0f;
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
    // RVA: 0x352590 VA: 0x180352590 Slot: 6
    public override void OnStatUpdate(EStat stat)
    {
        switch (stat)
        {
            case EStat.SizeMultiplier:
            {
                float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
                this.rotatingProjectiles.TryInit();
                this.rotatingProjectiles.scaleMultiplier = sizeMultiplier;
                this.rotatingProjectiles.projectileScale = this.rotatingProjectiles.defaultScale * sizeMultiplier;
                this.rotatingProjectiles.projectileRadius = sizeMultiplier * this.rotatingProjectiles.baseProjectileRadius;
                this.rotatingProjectiles.distance = this.rotatingProjectiles.projectileRadius + this.rotatingProjectiles.baseDistance + sizeMultiplier * 0.33f;
                break;
            }
            case EStat.DurationMultiplier:
                this.duration = WeaponUtility.GetDuration(this.weaponBase);
                this.rotatingProjectiles.duration = this.duration;
                break;
            case EStat.ProjectileSpeedMultiplier:
            {
                float speed = WeaponUtility.GetProjectileSpeed(this.weaponBase) * 50f;
                this.rotatingProjectiles.rotationSpeed = Mathf.Clamp(speed, 0f, this.rotatingProjectiles.maxRotationSpeed);
                break;
            }
            case EStat.DamageMultiplier:
            case EStat.AttackSpeed:
                this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
                this.minCooldown = this.weaponBase.weaponData.endCooldown * 0.1f;
                if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
                break;
            case EStat.Projectiles:
                this.amount = WeaponUtility.GetAttackQuantity(this.weaponBase);
                this.rotatingProjectiles.SetAmount(this.amount);
                break;
        }
    }
    // RVA: 0x352990 VA: 0x180352990
    public void SetDuration()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetDuration(weaponBase1);
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        this.duration = real1;
        if (rotatingProjectiles1 == null)
        {
            throw new NullReferenceException();
        }
        rotatingProjectiles1.duration = real1;
    }
    // RVA: 0x352AB0 VA: 0x180352AB0
    public void SetProjectiles()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        this.amount = num1;
        if (rotatingProjectiles1 == null)
        {
            throw new NullReferenceException();
        }
        rotatingProjectiles1.SetAmount(num1); return;
    }
    // RVA: 0x352B30 VA: 0x180352B30
    public void SetSize()
    {
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        if (rotatingProjectiles1 == null)
        {
            throw new NullReferenceException();
        }
        rotatingProjectiles1.TryInit();
        rotatingProjectiles1.scaleMultiplier = real1;
        float real2 = real1 * rotatingProjectiles1.defaultScale.x;
        float real3 = real1 * rotatingProjectiles1.defaultScale.y;
        rotatingProjectiles1.projectileScale.x = real2;
        rotatingProjectiles1.projectileScale.y = real3;
        float real4 = real1 * rotatingProjectiles1.defaultScale.z;
        rotatingProjectiles1.projectileScale.z = real4;
        float real5 = real1 * rotatingProjectiles1.baseProjectileRadius;
        rotatingProjectiles1.projectileRadius = real5;
        rotatingProjectiles1.distance = real5 + rotatingProjectiles1.baseDistance + real1 * 0.33f;
    }
    // RVA: 0x352A10 VA: 0x180352A10
    public void SetProjectileSpeed()
    {
        float real2;
        RotatingProjectiles rotatingProjectiles1 = this.rotatingProjectiles;
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetProjectileSpeed(weaponBase1);
        if (rotatingProjectiles1 == null)
        {
            throw new NullReferenceException();
        }
        if ((0f > real1 * 50.0f) == true)
        {
            real2 = 0f;
        }
        else if (((real1 * 50.0f) > (rotatingProjectiles1.maxRotationSpeed)) == false)
        {
            real2 = real1 * 50.0f;
            float real3 = rotatingProjectiles1.maxRotationSpeed;
        }
        else
        {
            rotatingProjectiles1.rotationSpeed = rotatingProjectiles1.maxRotationSpeed;
            return;
        }
        rotatingProjectiles1.rotationSpeed = real2;
    }
    // RVA: 0x3528F0 VA: 0x1803528F0
    public void SetCooldown()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetWeaponCooldown(weaponBase1);
        this.cooldown = real1;
        if (this.weaponBase == null)
        {
            var obj4 = this.weaponBase;
        }
        else
        {
            WeaponData weaponData1 = this.weaponBase.weaponData;
            if (weaponData1 != null)
            {
                float real2 = weaponData1.endCooldown * 0.1f;
                this.minCooldown = real2;
                if ((real2 > real1) != false)
                {
                    this.cooldown = real2;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public ChunkersAttack() : base()
    {
    }
}
