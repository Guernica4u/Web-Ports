using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4685

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class BossOrbShooty : MonoBehaviour
{
    public Rigidbody rb; // 0x20
    public SphereCollider collider; // 0x28
    public GameObject explosion; // 0x30
    public GameObject trail; // 0x38
    public RandomSfx randomSfx; // 0x40
    [global::System.NonSerialized] public Enemy boss; // 0x48
    [global::System.NonSerialized] public bool isFired; // 0x50
    [global::System.NonSerialized] public float speed; // 0x54
    [global::System.NonSerialized] public float moveAtTime; // 0x58
    [global::System.NonSerialized] public float destroyAtTime; // 0x5c
    [global::System.NonSerialized] public Vector3 offset; // 0x60
    [global::System.NonSerialized] public float moveTimer; // 0x6c
    [global::System.NonSerialized] public float moveOverSeconds; // 0x70
    public float spinSpeed; // 0x74
    [global::System.NonSerialized] public float currentAngle; // 0x78
    // RVA: 0x34E560 VA: 0x18034E560
    public void Start()
    {
        if (this.trail == null)
        {
            GameObject gameObject1 = this.trail;
        }
        else
        {
            Transform transform1 = this.trail.transform;
            if (transform1 != null)
            {
                global::WebPort.Raw.SetParent(transform1, null); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34EED0 VA: 0x18034EED0
    public void Set(Enemy boss, int currentPhase, int numOrbs, int orbIndex)
    {
        this.boss = boss;
        this.speed = (float)(currentPhase) * 10.0f + 75.0f;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time + this.moveOverSeconds + 1.5f + (float)(orbIndex) * 0.5f;
        this.moveAtTime = real1;
        float real2 = MyTime.time + 10.0f;
        this.destroyAtTime = real2;
        if (!(numOrbs <= 1))
        {
            float real3 = (float)(orbIndex);
            float real4 = 360.0f / (float)(numOrbs) * (float)(orbIndex) * 0.017453292f;
            float real5 = Mathf.Cos(real4);
            float real6 = Mathf.Sin(real4);
            this.offset.x = real5 * 15.0f;
            this.offset.y = 0.0f;
            this.offset.z = real6 * 15.0f;
            float real7 = (Vector3.down * 10.0f).x + this.offset.x;
            float real8 = Vector3.down.y * 10.0f + this.offset.y;
            float real9 = (Vector3.down * 10.0f).y;
            this.offset.x = real7;
            this.offset.y = real8;
            float real10 = Vector3.down.z * 10.0f + real6 * 15.0f;
            this.offset.z = real10;
        }
    }
    // RVA: 0x34E690 VA: 0x18034E690
    public void FixedUpdate()
    {
        if (this.isFired)
        {
            return;
        }
        this.FloatMovement();
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) > (this.moveAtTime)) == false)
        {
            return;
        }
        this.ShootOrb(); return;
    }
    // RVA: 0x34F460 VA: 0x18034F460
    public void Update()
    {
        if (this.trail == null)
        {
            GameObject gameObject1 = this.trail;
        }
        else
        {
            Transform transform1 = this.trail.transform;
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                Vector3 vector31 = this.rb.position;
                if (transform1 == null)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                }
                else
                {
                    float real4 = vector31.z;
                    float real5 = vector31.z;
                    float real6 = vector31.y;
                    float real7 = vector31.x;
                    float real8 = vector31.x;
                    float real9 = vector31.y;
                    transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real10 = MyTime.time;
                    if (((real10) > (this.destroyAtTime)) != false)
                    {
                        GameObject gameObject2 = this.trail;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        UnityEngine.Object.Destroy(gameObject2);
                        GameObject gameObject3 = this.gameObject;
                        UnityEngine.Object.Destroy(gameObject3);
                    }
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34F0F0 VA: 0x18034F0F0
    public void ShootOrb()
    {
        this.isFired = true;
        this.randomSfx.Play(0f, 1f);
        Vector3 playerPosition = MyPlayer.Instance.transform.position;
        float timeToReach = Vector3.Distance(playerPosition, this.transform.position) / this.speed;
        Vector3 target = MyRandom.random.NextDouble() < 0.33 ? SpawnPositions.PredictPlayerPosition(timeToReach) : playerPosition;
        target += UnityEngine.Random.insideUnitSphere * 2f;
        Vector3 direction = (target - this.transform.position).normalized;
        this.rb.velocity = direction * this.speed;
    }
    // RVA: 0x34E710 VA: 0x18034E710
    public void FloatMovement()
    {
        unsafe
        {
            float real21;
            float real22;
            float real23;
            if (((1.0f) > (this.moveTimer)) != false)
            {
                float real1 = this.moveTimer;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.fixedDeltaTime / this.moveOverSeconds + real1;
                float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
                this.moveTimer = real3;
            }
            float real4 = Easing.InOutCirc(this.moveTimer);
            float real5 = this.spinSpeed;
            float real6 = this.currentAngle;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real7 = real5 * MyTime.fixedDeltaTime + real6;
            this.currentAngle = real7;
            float num1 = 0;
            float num2 = 0;
            Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = real7 * 0.017453292f, z = 0.0f });
            num1 = this.offset.x;
            num2 = this.offset.z;
            float real9 = this.offset.x;
            float real10 = this.offset.y;
            float real11 = quaternion1.x;
            float real12 = quaternion1.y;
            float real13 = quaternion1.z;
            float real14 = quaternion1.w;
            float real15 = this.offset.x;
            float real16 = this.offset.y;
            float real17 = quaternion1.x;
            float real18 = quaternion1.y;
            float real19 = quaternion1.z;
            float real20 = quaternion1.w;
            Vector3 vector31 = new Quaternion { x = real11, y = real12, z = real13, w = real14 } * new Vector3 { x = real9, y = real10, z = num2 };
            if (this.boss == null)
            {
                real21 = vector31.z;
                real22 = vector31.y;
                real23 = vector31.x;
                Enemy enemy1 = this.boss;
            }
            else
            {
                object obj17;
                float real24 = vector31.z;
                float real25 = vector31.y;
                float real26 = vector31.x;
                vector31 = this.boss.GetCenterPosition();
                if (this.boss == null)
                {
                    real21 = vector31.z;
                    real22 = vector31.y;
                    real23 = vector31.x;
                    obj17 = this.boss;
                }
                else
                {
                    float real27 = vector31.z;
                    float real28 = vector31.y;
                    float real29 = vector31.x;
                    float real30 = (float)(this.boss.__field_meshHeight);
                    float real31 = ((real30 * 0.5f * Vector3.up).x + real26) * real4 + real29;
                    float real32 = (real30 * 0.5f * Vector3.up.y + real25) * real4 + real28;
                    float real33 = (real30 * 0.5f * Vector3.up.z + real24) * real4 + real27;
                    if (this.rb == null)
                    {
                        obj17 = this.rb;
                    }
                    else
                    {
                        num1 = real31;
                        num2 = real33;
                        float real34 = (real30 * 0.5f * Vector3.up.z + real24) * real4 + real27;
                        this.rb.MovePosition(new Vector3 { x = num1, y = real32, z = num2 });
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x34EA30 VA: 0x18034EA30
    public void OnCollisionEnter(Collision collision)
    {
        this.explosion.SetActive(true);
        this.explosion.transform.SetParent(null);
        UnityEngine.Object.Destroy(this.gameObject);
        UnityEngine.Object.Destroy(this.trail);

        Collider[] colliders = Physics.OverlapSphere(this.rb.transform.position, this.transform.localScale.x * this.collider.radius * 1.2f, GameManager.Instance.whatIsPlayer);
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player") && colliders.Length == 0) return;

        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out _, out _, out _);
        Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        playerHealth.DamagePlayerExternal((damageMultiplier + 1f) * 18f, 20f, direction, false, "Enemy", (DcFlags)11, EDamageEffect.None, null);
        MyPlayer.Instance.inventory.statusEffects.BossPoisonPlayer(8f);
    }
    // RVA: 0x34E9B0 VA: 0x18034E9B0
    public float GetDamage()
    {
        float num1 = default;
        float num2 = default;
        float num3 = default;
        RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
        float real1 = CombatScaling.GetDamageMultiplierAddition(out num1, out num2, out num3);
        return (real1 + 1.0f) * 18.0f;
    }
    // RVA: 0x34F570 VA: 0x18034F570
    public BossOrbShooty() : base()
    {
        this.speed = 20.0f;
        this.moveOverSeconds = 1.5f;
        this.spinSpeed = 90.0f;
        {} return;
    }
}
