using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4710

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

public partial class EnemySpecialAttackTargetLaser : EnemySpecialAttackPrefab
{
    public Transform laser; // 0x50
    public Transform laserEnd; // 0x58
    [global::System.NonSerialized] public float speed; // 0x60
    [global::System.NonSerialized] public float defaultMaxSpeed; // 0x64
    [global::System.NonSerialized] public float maxSpeed; // 0x68
    public Transform blackhole; // 0x70
    [global::System.NonSerialized] public float maxLaserLength; // 0x78
    [global::System.NonSerialized] public float laserLength; // 0x7c
    [global::System.NonSerialized] public float overAtTime; // 0x80
    [global::System.NonSerialized] public float timeToMaxSpeed; // 0x84
    [global::System.NonSerialized] public float speedTimer; // 0x88
    [global::System.NonSerialized] public float damageCooldown; // 0x8c
    [global::System.NonSerialized] public float nextDamageReadyTime; // 0x90
    // RVA: 0x490CB0 VA: 0x180490CB0 Slot: 4
    public override void Init()
    {
        this.maxSpeed = this.defaultMaxSpeed;
        if (MapController.index == 1) this.maxSpeed *= 1.5f;
        if (MapController.index >= 2) this.maxSpeed *= 2f;
        this.speedTimer = 0f;
        this.speed = 0f;
        this.laser.transform.position = this.GetLaserPosition();
        Vector3 playerPos = MyPlayer.Instance.transform.position;
        Vector3 center = this.enemy.GetCenterPosition();
        Vector3 direction = (playerPos - center).normalized;
        float distance = (playerPos - center).magnitude;
        Vector3 midpoint = center + direction * distance * 0.5f;
        this.laser.transform.position = RaycastUtility.RayToGround(midpoint + Vector3.up * 500f, 9999f);
        this.overAtTime = MyTime.time + this.__field_specialAttack.duration;
        this.blackhole.transform.localScale = Vector3.zero;
    }
    // RVA: 0x490B80 VA: 0x180490B80
    public Vector3 GetLaserPosition()
    {
        Vector3 __ret = default;
        if (this.enemy == null)
        {
            Enemy enemy1 = this.enemy;
        }
        else
        {
            Vector3 vector31 = this.enemy.GetHeadPosition();
            if (this.enemy == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                var obj11 = this.enemy;
            }
            else
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                Vector3 vector32 = Vector3.up;
                float real7 = Vector3.up.y;
                float real8 = Vector3.up.z;
                float real9 = (float)(this.enemy.__field_meshHeight);
                __ret.x = (vector32 * real9 * 0.1f).x + real6;
                __ret.y = real7 * real9 * 0.1f + real5;
                __ret.z = real8 * real9 * 0.1f + real4;
                return __ret;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x491450 VA: 0x180491450
    public void Update()
    {
        if (this.blackhole == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.blackhole;
        Vector3 vector31 = transform1.localScale;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        Vector3 vector32 = Vector3.one * 10.0f;
        float real4 = Vector3.one.y * 10.0f;
        float real5 = Vector3.one.z * 10.0f;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real6 = MyTime.deltaTime + MyTime.deltaTime;
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        float real10 = (vector32.x - real3) * real7 + real3;
        transform1.localScale = new Vector3 { x = real10, y = (real4 - real2) * real7 + real2, z = (real5 - real1) * real7 + real1 };
    }
    // RVA: 0x490290 VA: 0x180490290
    public void FixedUpdate()
    {
        if (MyTime.time >= this.overAtTime)
        {
            this.ReturnToPool();
            this.gameObject.SetActive(false);
            return;
        }
        this.transform.position = this.GetLaserPosition();
        this.laser.transform.position = this.GetLaserPosition();
        if (1f > this.speedTimer)
        {
            this.speedTimer = Mathf.Clamp01(this.speedTimer + MyTime.fixedDeltaTime / this.timeToMaxSpeed);
            float num = Mathf.Clamp01(this.speedTimer * this.speedTimer * this.speedTimer);
            this.speed = this.maxSpeed * num;
            this.laserLength = this.maxLaserLength * num;
        }
        Quaternion target = Quaternion.LookRotation(MyPlayer.Instance.transform.position - this.laser.position);
        Quaternion current = this.laser.rotation;
        float dot = Mathf.Min(1f, Mathf.Abs(Quaternion.Dot(current, target)));
        Quaternion result;
        if (dot > 0.999999f)
        {
            result = target;
        }
        else
        {
            float angle = Mathf.Acos(dot) * 2f * 57.29578f;
            if (angle == 0f)
            {
                result = target;
            }
            else
            {
                float t = this.speed * MyTime.fixedDeltaTime / angle;
                if (t > 1f) t = 1f;
                result = Quaternion.SlerpUnclamped(current, target, t);
            }
        }
        this.laser.rotation = result;
        if (Physics.Raycast(this.laser.position, this.laser.forward, out RaycastHit hit, this.laserLength, GameManager.Instance.whatIsGroundAndObjects))
            this.laser.localScale = new Vector3(1f, 1f, hit.distance);
        else
            this.laser.localScale = new Vector3(1f, 1f, this.laserLength);
        if (Physics.Raycast(this.laser.position, this.laser.forward, out RaycastHit hitPlayer, this.laser.localScale.z, GameManager.Instance.whatIsPlayer))
            this.laser.localScale = new Vector3(1f, 1f, hitPlayer.distance + 0.5f);
        this.laserEnd.position = this.laser.position + this.laser.forward * this.laser.localScale.z;
    }
    // RVA: 0x491280 VA: 0x180491280
    public void OnTriggerStay(Collider other)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = this.nextDamageReadyTime;
        if ((real1 > MyTime.time) == true)
        {
            return;
        }
        EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
        float real2 = MyTime.time + this.damageCooldown;
        this.nextDamageReadyTime = real2;
        if (enemySpecialAttack1 != null)
        {
            float real3 = enemySpecialAttack1.GetDamage(this.enemy);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj11 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    float real4 = Vector3.up.z;
                    Vector3 vector31 = Vector3.up;
                    DcFlags dcFlags1 = this.GetDamageFlags();
                    if (playerHealth1 != null)
                    {
                        float real6 = vector31.x;
                        float real7 = vector31.y;
                        (playerHealth1).DamagePlayerExternal(real3, 0f, new Vector3 { x = real6, y = real7, z = real4 }, false, "Enemy", dcFlags1, EDamageEffect.None, null);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4915F0 VA: 0x1804915F0
    public EnemySpecialAttackTargetLaser() : base()
    {
        this.defaultMaxSpeed = 35.0f;
        this.maxSpeed = 35.0f;
        this.maxLaserLength = 999.0f;
        this.timeToMaxSpeed = 5.0f;
        this.damageCooldown = 0.1f;
    }
}
