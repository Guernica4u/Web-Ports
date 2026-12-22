using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4684

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class BossOrbBleed : MonoBehaviour
{
    public Rigidbody rb; // 0x20
    public SphereCollider collider; // 0x28
    public GameObject explosion; // 0x30
    public GameObject trail; // 0x38
    public RandomSfx randomSfx; // 0x40
    [global::System.NonSerialized] public Enemy boss; // 0x48
    [global::System.NonSerialized] public float acceleration; // 0x50
    [global::System.NonSerialized] public bool isFired; // 0x54
    [global::System.NonSerialized] public float speed; // 0x58
    [global::System.NonSerialized] public float moveAtTime; // 0x5c
    [global::System.NonSerialized] public float destroyAtTime; // 0x60
    [global::System.NonSerialized] public Vector3 offset; // 0x64
    [global::System.NonSerialized] public Vector3 velocity; // 0x70
    [global::System.NonSerialized] public float moveTimer; // 0x7c
    [global::System.NonSerialized] public float moveOverSeconds; // 0x80
    public float spinSpeed; // 0x84
    [global::System.NonSerialized] public float currentAngle; // 0x88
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
    // RVA: 0x34E300 VA: 0x18034E300
    public void Set(Enemy boss, int currentPhase, int numOrbs, int orbIndex)
    {
        this.boss = boss;
        this.acceleration = (float)(currentPhase) * 300.0f + 3000.0f;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.destroyAtTime = MyTime.time + 8.0f + (float)(currentPhase);
        float real1 = (float)(orbIndex) * 0.5f;
        float real2 = MyTime.time + this.moveOverSeconds + 1.5f + (float)(orbIndex) * 0.5f;
        this.moveAtTime = MyTime.time + this.moveOverSeconds + 1.5f + real1;
        if (!(numOrbs <= 1))
        {
            float real3 = (float)(orbIndex);
            float real4 = 360.0f / (float)(numOrbs) * (float)(orbIndex) * 0.017453292f;
            float real5 = Mathf.Cos(real4);
            float real6 = Mathf.Sin(real4);
            this.offset.x = real5 * 15.0f;
            this.offset.y = 0.0f;
            this.offset.z = real6 * 15.0f;
            float real7 = (Vector3.down * 15.0f).x + this.offset.x;
            float real8 = Vector3.down.y * 15.0f + this.offset.y;
            float real9 = (Vector3.down * 15.0f).y;
            this.offset.x = real7;
            this.offset.y = real8;
            float real10 = Vector3.down.z * 15.0f + real6 * 15.0f;
            this.offset.z = real10;
        }
    }
    // RVA: 0x34D790 VA: 0x18034D790
    public void FixedUpdate()
    {
        if (!(this.isFired))
        {
            object obj9;
            this.FloatMovement();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.moveAtTime)) == false)
            {
                return;
            }
            this.isFired = true;
            if (this.randomSfx == null)
            {
                obj9 = this.randomSfx;
            }
            else
            {
                this.randomSfx.Play(0f, 1.0f);
                if (this.rb == null)
                {
                    obj9 = this.rb;
                }
                else
                {
                    this.rb.drag = 0.7f;
                    return;
                }
            }
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.z;
                    Transform transform2 = this.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector32 = transform2.position;
                        float real5 = real2 - vector32.x;
                        float real6 = real3 - vector32.y;
                        float real7 = real4 - vector32.z;
                        float real8 = real2 - vector32.x;
                        float real9 = real3 - vector32.y;
                        float real10 = real4 - vector32.z;
                        float real11 = vector32.x;
                        float real12 = vector32.y;
                        float real13 = vector32.z;
                        Vector3 vector33 = new Vector3 { x = real5, y = real6, z = real7 };
                        vector32 = vector33.normalized;
                        float real14 = vector32.z;
                        float real15 = vector32.y;
                        float real16 = vector32.x;
                        Rigidbody rigidbody1 = this.rb;
                        float real17 = this.acceleration * vector32.z;
                        float real18 = this.acceleration * vector32.x;
                        float real19 = this.acceleration * vector32.y;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real20 = MyTime.fixedDeltaTime;
                        float real21 = real18 * MyTime.fixedDeltaTime;
                        if (rigidbody1 != null)
                        {
                            float real22 = real18 * MyTime.fixedDeltaTime;
                            rigidbody1.AddForce(new Vector3 { x = real21, y = real19 * real20, z = real17 * real20 });
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34E590 VA: 0x18034E590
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
                        this.Explode();
                    }
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34E510 VA: 0x18034E510
    public void ShootOrb()
    {
        object obj1;
        this.isFired = true;
        if (this.randomSfx == null)
        {
            obj1 = this.randomSfx;
        }
        else
        {
            this.randomSfx.Play(0f, 1.0f);
            if (this.rb == null)
            {
                obj1 = this.rb;
            }
            else
            {
                this.rb.drag = 0.7f; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34DD10 VA: 0x18034DD10
    public void Movement()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.x;
                float real2 = vector31.y;
                float real3 = vector31.z;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    Vector3 vector32 = transform2.position;
                    float real4 = real1 - vector32.x;
                    float real5 = real2 - vector32.y;
                    float real6 = real3 - vector32.z;
                    float real7 = real1 - vector32.x;
                    float real8 = real2 - vector32.y;
                    float real9 = real3 - vector32.z;
                    float real10 = vector32.x;
                    float real11 = vector32.y;
                    float real12 = vector32.z;
                    Vector3 vector33 = new Vector3 { x = real4, y = real5, z = real6 };
                    vector32 = vector33.normalized;
                    float real13 = vector32.z;
                    float real14 = vector32.y;
                    float real15 = vector32.x;
                    Rigidbody rigidbody1 = this.rb;
                    float real16 = this.acceleration * vector32.z;
                    float real17 = this.acceleration * vector32.x;
                    float real18 = this.acceleration * vector32.y;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real19 = MyTime.fixedDeltaTime;
                    float real20 = real17 * MyTime.fixedDeltaTime;
                    if (rigidbody1 != null)
                    {
                        float real21 = real17 * MyTime.fixedDeltaTime;
                        rigidbody1.AddForce(new Vector3 { x = real20, y = real18 * real19, z = real16 * real19 });
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34D9E0 VA: 0x18034D9E0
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
    // RVA: 0x34DEC0 VA: 0x18034DEC0
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        this.Explode();
        Collider[] colliders = Physics.OverlapSphere(this.rb.transform.position, this.transform.localScale.x * this.collider.radius * 1.2f, GameManager.Instance.whatIsPlayer);
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player") && colliders.Length == 0) return;

        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out _, out _, out _);
        Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        playerHealth.DamagePlayerExternal((damageMultiplier + 1f) * 18f, 20f, direction, false, "Enemy", (DcFlags)11, EDamageEffect.None, null);
        MyPlayer.Instance.inventory.statusEffects.BleedPlayer(5f);
    }
    // RVA: 0x34D6D0 VA: 0x18034D6D0
    public void Explode()
    {
        GameObject gameObject1;
        if (this.explosion == null)
        {
            gameObject1 = this.explosion;
        }
        else
        {
            GameObject gameObject2 = this.explosion.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(true);
                if (this.explosion == null)
                {
                    gameObject1 = this.explosion;
                }
                else
                {
                    Transform transform1 = this.explosion.transform;
                    if (transform1 != null)
                    {
                        global::WebPort.Raw.SetParent(transform1, null);
                        GameObject gameObject3 = this.gameObject;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        UnityEngine.Object.Destroy(gameObject3);
                        UnityEngine.Object.Destroy(this.trail); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34DC90 VA: 0x18034DC90
    public float GetDamage()
    {
        float num1 = default;
        float num2 = default;
        float num3 = default;
        RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
        float real1 = CombatScaling.GetDamageMultiplierAddition(out num1, out num2, out num3);
        return (real1 + 1.0f) * 18.0f;
    }
    // RVA: 0x34E660 VA: 0x18034E660
    public BossOrbBleed() : base()
    {
        this.acceleration = 90.0f;
        this.speed = 20.0f;
        this.moveOverSeconds = 1.5f;
        this.spinSpeed = 90.0f;
        {} return;
    }
}
