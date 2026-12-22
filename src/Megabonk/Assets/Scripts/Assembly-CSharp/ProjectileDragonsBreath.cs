using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4817

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileDragonsBreath : ConstantAttack
{
    public ParticleSystem ps; // 0x28
    public AudioSource sfx; // 0x30
    public AudioClip sfxStart; // 0x38
    public AudioClip sfxLoop; // 0x40
    [global::System.NonSerialized] public float defaultVolume; // 0x48
    [global::System.NonSerialized] public ParticleSystem.VelocityOverLifetimeModule[] velocities; // 0x50
    [global::System.NonSerialized] public ParticleSystem[] particles; // 0x58
    [global::System.NonSerialized] public float startTime; // 0x60
    [global::System.NonSerialized] public float stopTime; // 0x64
    [global::System.NonSerialized] public float previousStopTime; // 0x68
    [global::System.NonSerialized] public float stopHitboxTime; // 0x6c
    [global::System.NonSerialized] public Dictionary<Collider, float> enemyHitCooldowns; // 0x70
    [global::System.NonSerialized] public float enemyHitCooldown; // 0x78
    [global::System.NonSerialized] public float hitboxCooldown; // 0x7c
    [global::System.NonSerialized] public float nextHitboxTime; // 0x80
    [global::System.NonSerialized] public bool isActive; // 0x84
    [global::System.NonSerialized] public float range; // 0x88
    [global::System.NonSerialized] public float duration; // 0x8c
    [global::System.NonSerialized] public float rotationSpeed; // 0x90
    [global::System.NonSerialized] public float cooldown; // 0x94
    [global::System.NonSerialized] public float minCooldown; // 0x98
    [global::System.NonSerialized] public Vector3 attackDir; // 0x9c
    [global::System.NonSerialized] public float nextFindTargetTime; // 0xa8
    [global::System.NonSerialized] public float findTargetInterval; // 0xac
    [global::System.NonSerialized] public Enemy enemyTarget; // 0xb0
    [global::System.NonSerialized] public float lingerTime; // 0xb8
    [global::System.NonSerialized] public float scaleTimer; // 0xbc
    [global::System.NonSerialized] public float scaleOverTime; // 0xc0
    [global::System.NonSerialized] public float oldRange; // 0xc4
    [global::System.NonSerialized] public float scale; // 0xc8
    [global::System.NonSerialized] public float oldScale; // 0xcc
    // RVA: 0x4E9F90 VA: 0x1804E9F90 Slot: 4
    public override void Init()
    {
        object obj9;
        if (this.ps != null)
        {
            goto L_1804ea187;
        }
        object obj5 = this.ps;
        L_1804ea180:
        throw new NullReferenceException();
        L_1804ea187:
        ParticleSystem[] valueArray1 = this.ps.GetComponentsInChildren<ParticleSystem>();
        this.particles = valueArray1;
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.particles.Length;
        ParticleSystem.VelocityOverLifetimeModule[] velocityOverLifetimeModuleArray1 = new ParticleSystem.VelocityOverLifetimeModule[num1];
        this.velocities = velocityOverLifetimeModuleArray1;
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        while (!(num2 >= this.particles.Length))
        {
            if (this.particles == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num2)) >= unchecked((uint)(this.particles.Length)))
            {
                ParticleSystem[] particleSystemArray2 = this.particles;
                throw new IndexOutOfRangeException();
            }
            long num3 = unchecked((long)(int)(num2));
            ParticleSystem particleSystem1 = this.particles[num3];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            ParticleSystem.VelocityOverLifetimeModule[] velocityOverLifetimeModuleArray2 = this.velocities;
            ParticleSystem.VelocityOverLifetimeModule velocityOverLifetimeModule1 = (ParticleSystem.VelocityOverLifetimeModule)(particleSystem1.velocityOverLifetime);
            if (velocityOverLifetimeModuleArray2 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num2)) >= unchecked((uint)(velocityOverLifetimeModuleArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            velocityOverLifetimeModuleArray2[unchecked((long)(int)(num2))] = velocityOverLifetimeModule1;
            if (this.particles == null)
            {
                throw new NullReferenceException();
            }
            num2 += 1;
        }
        this.OnStatUpdate(EStat.SizeMultiplier);
        this.OnStatUpdate(EStat.AttackSpeed);
        this.OnStatUpdate(EStat.DurationMultiplier);
        this.OnStatUpdate(EStat.ProjectileSpeedMultiplier);
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time + this.cooldown;
        this.startTime = real1;
        this.stopTime = real1 + this.duration;
        if (this.sfx == null)
        {
            obj5 = this.sfx;
            float real2 = real1 + this.duration;
            throw new NullReferenceException();
        }
        float real3 = this.sfx.volume;
        this.defaultVolume = real3;
        return;
        L_1804ea186:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4EAA40 VA: 0x1804EAA40
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        Transform transform1 = this.transform;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_1804eac62;
        }
        L_1804eac61:
        throw new NullReferenceException();
        L_1804eac62:
        Transform transform2 = myPlayer1.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform2.position;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = vector31.z;
        float real6 = vector31.z;
        float real7 = vector31.y;
        float real8 = vector31.x;
        float real9 = vector31.x;
        float real10 = vector31.y;
        transform1.position = new Vector3 { x = real8, y = real7, z = real6 };
        if ((this.scaleTimer >= 1.0f) == true)
        {
            float real11 = this.scaleTimer;
        }
        else
        {
            float real12 = this.scaleTimer;
            float real13 = MyTime.deltaTime / this.scaleOverTime + real12;
            this.scaleTimer = real13;
            if ((real13 > 1.0f) != false)
            {
                this.scaleTimer = 1.0f;
            }
            float real14 = this.scale;
            float real15 = this.oldScale;
            float real16 = Easing.InOutCirc(this.scaleTimer);
            float real17 = (0f > real16) == true ? 0f : ((real16) > (1.0f)) == false ? real16 : 1.0f;
            Transform transform3 = this.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            float real18 = (real14 - real15) * real17 + real15;
            transform3.localScale = new Vector3 { x = real18, y = real18, z = real18 };
        }
        this.UpdateSfx();
    }
    // RVA: 0x4E9030 VA: 0x1804E9030
    public void FindClosestTarget()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.range + 5f, out colliders);
        if (count <= 0) return;

        float best = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Vector3 position = this.transform.position;
            Vector3 colliderPosition = colliders[i].transform.position;
            Vector3 diff = new Vector3(position.x - colliderPosition.x, position.y - colliderPosition.y, position.z - colliderPosition.z);
            float distance = diff.magnitude;
            if (best > distance)
            {
                Enemy enemy;
                if (EnemyManager.Instance.GetEnemy(colliders[i], out enemy))
                {
                    this.enemyTarget = enemy;
                    best = distance;
                }
            }
        }
    }
    // RVA: 0x4E9350 VA: 0x1804E9350
    public void FixedUpdate()
    {
        if (MyTime.time >= this.nextFindTargetTime) this.FindClosestTarget();
        this.StepActive();

        if (this.isActive)
        {
            if (this.enemyTarget == null) this.FindClosestTarget();
            Vector3 toTarget = this.enemyTarget.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition();
            Quaternion targetRotation = Quaternion.LookRotation(toTarget);
            if (this.enemyTarget.IsDeadOrDyingNextFrame()) this.enemyTarget = null;

            Quaternion myRotation = this.transform.rotation;
            float dot = Mathf.Min(Mathf.Abs(Quaternion.Dot(myRotation, targetRotation)), 1f);
            Quaternion newRotation;
            if (dot > 0.999999f)
            {
                newRotation = targetRotation;
            }
            else
            {
                float angle = Mathf.Acos(dot) * 2f * 57.29578f;
                if (angle == 0f || float.IsNaN(angle))
                {
                    newRotation = targetRotation;
                }
                else
                {
                    float t = this.rotationSpeed * Time.fixedDeltaTime / angle;
                    if (t > 1f) t = 1f;
                    newRotation = Quaternion.SlerpUnclamped(myRotation, targetRotation, t);
                }
            }
            this.transform.rotation = newRotation;
            this.attackDir = this.transform.forward;
        }
        else if (MyTime.time >= this.stopHitboxTime)
        {
            return;
        }

        Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
        Vector3 wishDir = MyPlayer.Instance.playerMovement.GetWishDir();
        float wishSqr = wishDir.sqrMagnitude;
        Vector3 moveVector;
        if (Mathf.Epsilon > wishSqr)
        {
            moveVector = Vector3.zero;
        }
        else
        {
            float dot = velocity.x * wishDir.x + velocity.y * wishDir.y + velocity.z * wishDir.z;
            moveVector = new Vector3(dot * wishDir.x / wishSqr, dot * wishDir.y / wishSqr, dot * wishDir.z / wishSqr);
        }
        this.ps.startSpeed = moveVector.magnitude + 15f;

        if (this.nextHitboxTime > MyTime.time) return;
        this.nextHitboxTime = MyTime.time + this.hitboxCooldown;

        HashSet<Collider> hits = RaycastUtility.ConeCastNew(this.transform.position, this.attackDir, this.range, 30f);
        foreach (Collider collider in hits) this.HitEnemy(collider);
    }
    // RVA: 0x4E9B50 VA: 0x1804E9B50
    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (EnemyManager.Instance.GetEnemy(collider, out enemy) && !enemy.IsDead())
        {
            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            Vector3 closestPoint = collider.ClosestPoint(this.transform.position);
            EffectManager.Instance.EnemyHitEffect(closestPoint, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
            this.enemyHitCooldowns[collider] = MyTime.time;
            return true;
        }
        return false;
    }
    // RVA: 0x4EA4C0 VA: 0x1804EA4C0
    public void StepActive()
    {
        object obj8;
        if (this.isActive)
        {
            goto L_1804ea75a;
        }
        L_1804ea600:
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) > (this.startTime)) != false)
        {
            goto L_1804ea75c;
        }
        return;
        L_1804ea75c:
        this.isActive = true;
        if (this.particles != null)
        {
            goto L_1804ea75e;
        }
        ParticleSystem[] particleSystemArray1 = this.particles;
        L_1804ea753:
        throw new NullReferenceException();
        L_1804ea75e:
        int num1 = 0;
        ParticleSystem[] particleSystemArray2 = this.particles;
        while (!(num1 >= particleSystemArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem1 = particleSystemArray2[unchecked((long)(int)(num1))];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            particleSystem1.Play();
            num1 += 1;
        }
        if (this.sfx == null)
        {
            throw new NullReferenceException();
        }
        this.sfx.clip = this.sfxStart;
        if (this.sfx == null)
        {
            throw new NullReferenceException();
        }
        this.sfx.loop = false;
        if (this.sfx == null)
        {
            throw new NullReferenceException();
        }
        this.sfx.volume = this.defaultVolume;
        if (this.sfx == null)
        {
            throw new NullReferenceException();
        }
        this.sfx.Play();
        Transform transform1 = this.transform;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer1.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = myPlayer1.playerRenderer.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Quaternion quaternion1 = transform2.rotation;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real6 = quaternion1.x;
        float real7 = quaternion1.y;
        float real8 = quaternion1.z;
        float real9 = quaternion1.w;
        float real10 = quaternion1.x;
        float real11 = quaternion1.y;
        float real12 = quaternion1.z;
        float real13 = quaternion1.w;
        transform1.rotation = new Quaternion { x = real6, y = real7, z = real8, w = real9 };
        return;
        throw new IndexOutOfRangeException();
        L_1804ea75a:
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real14 = MyTime.time;
        if (((real14) >= (this.stopTime)) == false)
        {
            if (this.isActive)
            {
                return;
            }
            goto L_1804ea600;
        }
        this.isActive = false;
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        ParticleSystem[] particleSystemArray3 = this.particles;
        while (!(num2 >= particleSystemArray3.Length))
        {
            if (unchecked((uint)(num2)) >= unchecked((uint)(particleSystemArray3.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem2 = particleSystemArray3[unchecked((long)(int)(num2))];
            if (particleSystem2 == null)
            {
                throw new NullReferenceException();
            }
            particleSystem2.Stop();
            num2 += 1;
        }
        this.previousStopTime = this.stopTime;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real15 = MyTime.time + this.cooldown;
        this.startTime = real15;
        this.stopTime = real15 + this.duration;
        float real16 = MyTime.time + this.lingerTime;
        this.stopHitboxTime = real16;
        return;
        L_1804ea75b:
        L_1804ea759:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4EA190 VA: 0x1804EA190
    public bool IsAttacking()
    {
        return this.isActive;
    }
    // RVA: 0x4EA390 VA: 0x1804EA390
    public void SizeUpdate()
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
        float real4 = this.scale;
        float real5 = this.oldScale;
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
    // RVA: 0x4EA1A0 VA: 0x1804EA1A0 Slot: 6
    public override void OnStatUpdate(EStat stat)
    {
        switch (stat)
        {
            case EStat.SizeMultiplier:
                this.scaleTimer = 0f;
                this.oldScale = this.scale;
                this.range = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * 8f;
                float size = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
                this.scale = size + size;
                return;
            case EStat.DurationMultiplier:
                this.duration = WeaponUtility.GetDuration(this.weaponBase);
                return;
            case EStat.ProjectileSpeedMultiplier:
                this.rotationSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * 1500f;
                return;
            case EStat.DamageMultiplier:
            case EStat.Unused0:
            case EStat.EffectDurationMultiplier:
                return;
            case EStat.AttackSpeed:
                this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
                this.minCooldown = this.weaponBase.weaponData.endCooldown * 0.5f;
                if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
                return;
            default:
                return;
        }
    }
    // RVA: 0x4EA9A0 VA: 0x1804EA9A0
    public void UpdateSize()
    {
        this.scaleTimer = 0.0f;
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        this.oldScale = this.scale;
        this.range = real1 * 8.0f;
        float real2 = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        this.scale = real2 + real2;
    }
    // RVA: 0x4EA760 VA: 0x1804EA760
    public void UpdateCooldown()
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
                float real2 = weaponData1.endCooldown * 0.5f;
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
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool IsManualRotation()
    {
        return true;
    }
    // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 7
    public override float GetAuraRotationSpeed()
    {
        return 0f;
    }
    // RVA: 0x4EA800 VA: 0x1804EA800
    public void UpdateSfx()
    {
        if (!(this.isActive))
        {
            if (this.sfx != null)
            {
                if (!(this.sfx.isPlaying))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = (MyTime.time - this.previousStopTime) / 0.6f;
                float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
                float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
                if (this.sfx != null)
                {
                    this.sfx.volume = (0f - this.defaultVolume) * real3 + this.defaultVolume;
                    if (this.sfx != null)
                    {
                        float real4 = this.sfx.volume;
                        if (((0f) >= (real4)) == false)
                        {
                            return;
                        }
                        if (this.sfx != null)
                        {
                            this.sfx.Stop();
                            if (this.sfx != null)
                            {
                                this.sfx.volume = 1.0f; return;
                            }
                        }
                    }
                }
            }
        }
        else
        {
            if (this.sfx != null)
            {
                if (this.sfx.isPlaying)
                {
                    if (this.isActive)
                    {
                        return;
                    }
                    if (this.sfx != null)
                    {
                        if (!(this.sfx.isPlaying))
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real5 = (MyTime.time - this.previousStopTime) / 0.6f;
                        float real6 = (0f > real5) == true ? 0f : ((real5) > (1.0f)) == false ? real5 : 1.0f;
                        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
                        if (this.sfx != null)
                        {
                            this.sfx.volume = (0f - this.defaultVolume) * real7 + this.defaultVolume;
                            if (this.sfx != null)
                            {
                                float real8 = this.sfx.volume;
                                if (((0f) >= (real8)) == false)
                                {
                                    return;
                                }
                                if (this.sfx != null)
                                {
                                    this.sfx.Stop();
                                    if (this.sfx != null)
                                    {
                                        this.sfx.volume = 1.0f; return;
                                    }
                                }
                            }
                        }
                    }
                }
                else if (this.sfx == null)
                {
                }
                else
                {
                    this.sfx.clip = this.sfxLoop;
                    if (this.sfx != null)
                    {
                        this.sfx.loop = true;
                        if (this.sfx != null)
                        {
                            this.sfx.Play();
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnDrawGizmosSelected()
    {
    }
    // RVA: 0x4EAC70 VA: 0x1804EAC70
    public ProjectileDragonsBreath() : base()
    {
        Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>();
        this.enemyHitCooldowns = dictionary21;
        this.enemyHitCooldown = 0.25f;
        this.hitboxCooldown = 0.06f;
        this.minCooldown = 1.0f;
        this.findTargetInterval = 0.25f;
        this.lingerTime = 0.2f;
        this.scaleOverTime = 0.8f;
        this.scale = 2.0f;
        this.oldScale = 2.0f;
    }
}
