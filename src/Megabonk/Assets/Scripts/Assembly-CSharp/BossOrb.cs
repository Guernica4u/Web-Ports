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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4683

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

public partial class BossOrb : MonoBehaviour
{
    public Rigidbody rb; // 0x20
    public SphereCollider collider; // 0x28
    public GameObject explosion; // 0x30
    public GameObject trail; // 0x38
    public RandomSfx randomSfx; // 0x40
    [global::System.NonSerialized] public Vector3 offset; // 0x48
    [global::System.NonSerialized] public Enemy boss; // 0x58
    [global::System.NonSerialized] public int iterationsBeforeExplode; // 0x60
    [global::System.NonSerialized] public float overshootDistance; // 0x64
    [global::System.NonSerialized] public float moveInterval; // 0x68
    [global::System.NonSerialized] public float nextMoveTime; // 0x6c
    [global::System.NonSerialized] public float moveTimer; // 0x70
    [global::System.NonSerialized] public float moveOverSeconds; // 0x74
    [global::System.NonSerialized] public float maxMoveDistance; // 0x78
    [global::System.NonSerialized] public Vector3 fromPosition; // 0x7c
    [global::System.NonSerialized] public Vector3 toPosition; // 0x88
    [global::System.NonSerialized] public bool isFired; // 0x94
    public float spinSpeed; // 0x98
    [global::System.NonSerialized] public float currentAngle; // 0x9c
    [global::System.NonSerialized] public float moveDist; // 0xa0
    [global::System.NonSerialized] public Vector3 moveDirection; // 0xa4
    [global::System.NonSerialized] public float moveSpeed; // 0xb0
    [global::System.NonSerialized] public int numMoves; // 0xb4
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
    // RVA: 0x34FD40 VA: 0x18034FD40
    public void Set(float startDelay, int currentPhase, Enemy ignoreCollisionEnemy, int numOrbs, int orbIndex)
    {
        this.boss = ignoreCollisionEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (ignoreCollisionEnemy != null)
        {
            Collider collider1 = this.GetComponent<Collider>();
            if (ignoreCollisionEnemy == null)
            {
                throw new NullReferenceException();
            }
            CapsuleCollider capsuleCollider1 = ignoreCollisionEnemy.collider;
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreCollision(collider1, capsuleCollider1, true);
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.nextMoveTime = MyTime.time + this.moveOverSeconds + 1.5f + (float)(orbIndex) * 0.5f;
        this.overshootDistance = (float)(currentPhase) + 0.5f;
        float real1 = (float)(currentPhase) * 0.1f;
        float real2 = 1.5f - (float)(currentPhase) * 0.1f;
        this.iterationsBeforeExplode = currentPhase + 0x6;
        float real3 = (float)(currentPhase * 5 + currentPhase * 5) + 30.0f;
        this.moveInterval = 1.5f - real1;
        this.maxMoveDistance = real3;
        if (!(numOrbs <= 1))
        {
            float real4 = (float)(orbIndex);
            float real5 = 360.0f / (float)(numOrbs) * (float)(orbIndex) * 0.017453292f;
            float real6 = Mathf.Cos(real5);
            float real7 = Mathf.Sin(real5);
            this.offset.x = real6 * 15.0f;
            this.offset.y = 0.0f;
            this.offset.z = real7 * 15.0f;
            float real8 = (Vector3.down * 20.0f).x + this.offset.x;
            float real9 = Vector3.down.y * 20.0f + this.offset.y;
            float real10 = (Vector3.down * 20.0f).y;
            this.offset.x = real8;
            this.offset.y = real9;
            float real11 = Vector3.down.z * 20.0f + real7 * 15.0f;
            this.offset.z = real11;
        }
    }
    // RVA: 0x34F650 VA: 0x18034F650
    public void FixedUpdate()
    {
        if (!this.isFired)
        {
            this.FloatMovement();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.nextMoveTime)) != false)
            {
                this.isFired = true;
            }
            return;
        }
        this.UpdateMoving();
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextMoveTime > MyTime.time) == true)
        {
            float real2 = this.nextMoveTime;
            return;
        }
        this.StartMoving(); return;
    }
    // RVA: 0x3506E0 VA: 0x1803506E0
    public void Update()
    {
        if (this.trail == null)
        {
            GameObject gameObject1 = this.trail;
        }
        else
        {
            Transform transform1 = this.trail.transform;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.position;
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
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34F710 VA: 0x18034F710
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
    // RVA: 0x3502F0 VA: 0x1803502F0
    public void UpdateMoving()
    {
        if (this.moveTimer >= 1f) return;
        float previousEased = Easing.InOutQuad(this.moveTimer);
        this.moveTimer = Mathf.Clamp01(this.moveTimer + MyTime.fixedDeltaTime / this.moveOverSeconds);
        if (this.moveTimer <= 0f || MyTime.fixedDeltaTime <= 0f) return;

        float eased = Easing.InOutQuad(this.moveTimer);
        float castDistance = this.moveDist * (eased - previousEased);
        Vector3 direction = (this.toPosition - this.fromPosition).normalized;
        // the compiled code normalizes the already-normalized direction a second time
        Vector3 rayDirection = direction.normalized;
        if (Physics.SphereCast(this.rb.position, this.collider.radius, rayDirection, out RaycastHit hit, castDistance, GameManager.Instance.whatIsGroundAndObjects))
        {
            rayDirection = Vector3.up;
        }
        this.rb.velocity = rayDirection * (castDistance / MyTime.fixedDeltaTime);
        if (this.moveTimer >= 1f)
        {
            this.rb.velocity = Vector3.zero;
            if (this.numMoves >= this.iterationsBeforeExplode) this.Explode();
        }
    }
    // RVA: 0x34FFF0 VA: 0x18034FFF0
    public void StartMoving()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.moveTimer = 0.0f;
        float real1 = MyTime.time + this.moveInterval + this.moveOverSeconds;
        this.nextMoveTime = real1;
        if (this.rb == null)
        {
            Rigidbody rigidbody1 = this.rb;
        }
        else
        {
            Vector3 vector31 = this.rb.position;
            float real2 = vector31.x;
            float real3 = vector31.x;
            float real4 = vector31.y;
            float real5 = vector31.y;
            this.fromPosition.x = real3;
            this.fromPosition.y = real5;
            float real6 = vector31.z;
            this.fromPosition.z = real6;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    float real15;
                    float real16;
                    vector31 = transform1.position;
                    float real7 = this.fromPosition.x;
                    float real8 = vector31.x;
                    float real9 = vector31.x;
                    float real10 = this.fromPosition.y;
                    float real11 = vector31.y;
                    float real12 = vector31.y;
                    this.toPosition.x = real9;
                    this.toPosition.y = real12;
                    float real13 = this.fromPosition.z;
                    float real14 = vector31.z;
                    this.toPosition.z = real14;
                    float real17;
                    if (1 != 0)
                    {
                        real15 = this.toPosition.y - real10;
                        real16 = this.toPosition.x - real7;
                        real17 = this.toPosition.z - real13;
                    }
                    else
                    {
                        float real18 = this.toPosition.y - real10;
                        float real19 = this.toPosition.x - real7;
                        float real20 = this.toPosition.z - real13;
                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                        real15 = real18;
                        real16 = real19;
                        real17 = real20;
                    }
                    double real21 = (double)(real15 * real15 + real16 * real16 + real17 * real17);
                    double real22 = (0f > real21) == true ? Math.Sqrt(real21) : Math.Sqrt(real21);
                    this.moveDist = (float)(real22);
                    if (((float)(real22) > this.maxMoveDistance) == false)
                    {
                        float real23 = (float)(real22);
                    }
                    else
                    {
                        float real24 = this.toPosition.y - this.fromPosition.y;
                        float real25 = this.toPosition.x - this.fromPosition.x;
                        float real26 = this.toPosition.z - this.fromPosition.z;
                        float real29 = this.fromPosition.x;
                        float real30 = this.fromPosition.y;
                        float real31 = this.fromPosition.z;
                        Vector3 vector32 = new Vector3 { x = real25, y = real24, z = real26 };
                        Vector3 vector33 = vector32.normalized;
                        this.moveDist = this.maxMoveDistance;
                        float real32 = vector33.x;
                        float real33 = this.maxMoveDistance * vector33.x + real29;
                        float real34 = vector33.y;
                        float real35 = this.maxMoveDistance * vector33.y + real30;
                        this.toPosition.x = real33;
                        this.toPosition.y = real35;
                        float real36 = vector33.z;
                        float real37 = this.maxMoveDistance * vector33.z + real31;
                        this.toPosition.z = real37;
                        var obj19 = this.maxMoveDistance;
                    }
                    float real38 = this.moveDist + this.overshootDistance;
                    this.moveDist = real38;
                    if (this.randomSfx == null)
                    {
                        var obj20 = this.randomSfx;
                    }
                    else
                    {
                        this.randomSfx.Play(0f, 1.0f);
                        this.numMoves += 1;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34FA40 VA: 0x18034FA40
    public void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
        {
            GameObject gameObject1 = collision.gameObject;
            if (gameObject1 != null)
            {
                int num1 = gameObject1.layer;
                int num2 = LayerMask.NameToLayer("Player");
                if (num1 != num2)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj13;
                    if (myPlayer1.inventory == null)
                    {
                        obj13 = myPlayer1.inventory;
                    }
                    else
                    {
                        PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                        if (playerStatusEffects1 == null)
                        {
                            obj13 = myPlayer1.inventory;
                        }
                        else
                        {
                            playerStatusEffects1.FreezePlayer(1.0f);
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                if (myPlayer2.inventory == null)
                                {
                                    obj13 = myPlayer2.inventory;
                                }
                                else
                                {
                                    float num3 = default;
                                    float num4 = default;
                                    float num5 = default;
                                    PlayerHealth playerHealth1 = myPlayer2.inventory.playerHealth;
                                    RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
                                    float real1 = CombatScaling.GetDamageMultiplierAddition(out num3, out num4, out num5);
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        Transform transform1 = myPlayer3.transform;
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
                                                if (playerHealth1 == null)
                                                {
                                                    float real14 = vector32.z;
                                                    float real15 = vector32.y;
                                                    float real16 = vector32.x;
                                                }
                                                else
                                                {
                                                    real7 = vector32.z;
                                                    float real17 = vector32.z;
                                                    float real18 = vector32.y;
                                                    float real19 = vector32.x;
                                                    float real20 = vector32.x;
                                                    float real21 = vector32.y;
                                                    (playerHealth1).DamagePlayerExternal((real1 + 1.0f) * 18.0f, 20.0f, new Vector3 { x = real19, y = real18, z = real17 }, false, "Enemy", (DcFlags)(11), EDamageEffect.None, null);
                                                    this.Explode();
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34F590 VA: 0x18034F590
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
    // RVA: 0x34F9C0 VA: 0x18034F9C0
    public float GetDamage()
    {
        float num1 = default;
        float num2 = default;
        float num3 = default;
        RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
        float real1 = CombatScaling.GetDamageMultiplierAddition(out num1, out num2, out num3);
        return (real1 + 1.0f) * 18.0f;
    }
    // RVA: 0x350760 VA: 0x180350760
    public BossOrb() : base()
    {
        this.overshootDistance = 1.5f;
        this.moveInterval = 1.5f;
        this.moveTimer = 1.0f;
        this.moveOverSeconds = 0.5f;
        this.maxMoveDistance = 30.0f;
        this.spinSpeed = 90.0f;
        {} return;
    }
}
