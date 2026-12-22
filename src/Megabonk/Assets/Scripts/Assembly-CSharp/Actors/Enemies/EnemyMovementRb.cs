using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5378

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Actors.Enemies
{

    public partial class EnemyMovementRb : MonoBehaviour
    {
        public Enemy enemy; // 0x20
        public Rigidbody rb; // 0x28
        [global::System.NonSerialized] public float nextStepTime; // 0x30
        [global::System.NonSerialized] public Vector3 offsetBias; // 0x34
        [global::System.NonSerialized] public Vector3 desiredVelocity; // 0x40
        [global::System.NonSerialized] public Quaternion desiredRotation; // 0x4c
        [global::System.NonSerialized] public float knockbackResetSpeed; // 0x5c
        [global::System.NonSerialized] public Vector3 knockbackVelocity; // 0x60
        [global::System.NonSerialized] public float randomOffset; // 0x6c
        [global::System.NonSerialized] public float randomGroundedCheckOffset; // 0x70
        public EnemyMovementRb.State state; // 0x74
        [global::System.NonSerialized] public float flyingKnockupVel; // 0x78
        [global::System.NonSerialized] public bool canRotate; // 0x7c
        [global::System.NonSerialized] public string ignoreTag; // 0x80
        [global::System.NonSerialized] public bool isClimbing; // 0x88
        [global::System.NonSerialized] public float nextClimbCheckTime; // 0x8c
        [global::System.NonSerialized] public float nextGroundedCheckTime; // 0x90
        [global::System.NonSerialized] public float groundCheckInterval; // 0x94
        [global::System.NonSerialized] public bool __field_grounded; // 0x98
        [global::System.NonSerialized] public bool dashing; // 0x99
        [global::System.NonSerialized] public float dashStopTime; // 0x9c
        [global::System.NonSerialized] public Vector3 dashDirection; // 0xa0
        [global::System.NonSerialized] public float dashSpeed; // 0xac
        [global::System.NonSerialized] public bool isDashingWall; // 0xb0
        [global::System.NonSerialized] public HashSet<EDebuff> debuffs; // 0xb8
        [global::System.NonSerialized] public Vector3 baseVelocity; // 0xc0
        public const float baseRotationSpeed = 10.0f;
        [global::System.NonSerialized] public float rotationSpeed; // 0xcc
        [global::System.NonSerialized] public Vector3 flyingOffset; // 0xd0
        public float distanceToTarget; // 0xdc
        [global::System.NonSerialized] public bool isStationary; // 0xe0
        [global::System.NonSerialized] public float nextGetSpeedTime; // 0xe4
        [global::System.NonSerialized] public float getSpeedCooldown; // 0xe8
        [global::System.NonSerialized] public float storedSpeed; // 0xec
        public static float knockbackConstant; // static @0x0
        public const float maxKnockback = 5.0f;
        public const float maxBossKnockback = 2.25f;
        [global::System.NonSerialized] public float maxKnockbackVelSqrBoss; // 0xf0
        [global::System.NonSerialized] public bool isBoss; // 0xf4
        [global::System.NonSerialized] public float knockbackResistance; // 0xf8
        [global::System.NonSerialized] public float lastFoundKnockbackResTime; // 0xfc
        [global::System.NonSerialized] public Transform suckTarget; // 0x100
        [global::System.NonSerialized] public float totalSuckTime; // 0x108
        [global::System.NonSerialized] public float totalSuckTimeMax; // 0x10c
        [global::System.NonSerialized] public float nextCheckDamageTime; // 0x110
        public bool grounded
        {
            // RVA: 0x3AE430 VA: 0x1803AE430
            get
            {
                return this.__field_grounded;
            }
            // RVA: 0x3AEBD0 VA: 0x1803AEBD0
            set
            {
                this.__field_grounded = value;
            }
        }
        // RVA: 0x3BE610 VA: 0x1803BE610
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action1 = MyTime.A_TimeScaleChange;
            Action action2 = new Action(this.TimescaleVelocity);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_TimeScaleChange = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_TimeScaleChange = null;
            }
        }
        // RVA: 0x3C0C50 VA: 0x1803C0C50
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action1 = MyTime.A_TimeScaleChange;
            Action action2 = new Action(this.TimescaleVelocity);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_TimeScaleChange = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_TimeScaleChange = null;
            }
        }
        // RVA: 0x3BFD30 VA: 0x1803BFD30
        public void Init()
        {
            object obj3;
            this.nextGetSpeedTime = 0.0f;
            this.__field_grounded = true;
            this.state = EnemyMovementRb.State.Normal;
            this.totalSuckTime = 0.0f;
            if (this.enemy == null)
            {
                obj3 = this.enemy;
            }
            else
            {
                object obj14;
                if (!(this.enemy.IsImportantEnemy()))
                {
                    Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
                    float real1 = vector31.z;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.z;
                    float real5 = vector31.x;
                    float real6 = vector31.y;
                    vector31 = VectorExtensions.XZVector(new Vector3 { x = real2, y = real3, z = real4 });
                    real1 = vector31.z;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    float real9 = vector31.z;
                    float real10 = vector31.x;
                    float real11 = vector31.y;
                    Vector3 vector32 = new Vector3 { x = real7, y = real8, z = real9 };
                    vector31 = vector32.normalized;
                    float real12 = vector31.y;
                    float real13 = vector31.z;
                    float real14 = vector31.x;
                    float real15 = UnityEngine.Random.Range(0.5f, 1.0f);
                    this.offsetBias.x = real14 * real15;
                    this.offsetBias.y = real12 * real15;
                    this.offsetBias.z = real13 * real15;
                }
                else
                {
                    this.offsetBias.x = Vector3.zero.x;
                    this.offsetBias.y = Vector3.zero.y;
                    float real16 = Vector3.zero.z;
                    Vector3 vector33 = Vector3.zero;
                    this.offsetBias.z = real16;
                }
                this.knockbackVelocity.x = Vector3.zero.x;
                this.knockbackVelocity.y = Vector3.zero.y;
                float real17 = Vector3.zero.z;
                Vector3 vector34 = Vector3.zero;
                this.knockbackVelocity.z = real17;
                if (this.enemy == null)
                {
                    obj14 = this.enemy;
                }
                else
                {
                    EnemyData enemyData1 = this.enemy.__field_enemyData;
                    if (enemyData1 == null)
                    {
                        obj14 = this.enemy;
                    }
                    else if (this.rb == null)
                    {
                        obj14 = this.enemy;
                        obj3 = this.rb;
                    }
                    else
                    {
                        bool flag2 = (this.enemy.__field_enemyData).isFlying;
                        this.rb.useGravity = (!flag2);
                        float real18 = UnityEngine.Random.Range(0f, 1.0f);
                        this.randomOffset = real18;
                        float real19 = UnityEngine.Random.Range(0f, 0.35f);
                        this.randomGroundedCheckOffset = real19;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        this.distanceToTarget = 100.0f;
                        this.dashing = false;
                        float real20 = MyTime.time + this.randomGroundedCheckOffset;
                        this.nextGroundedCheckTime = real20;
                        if (this.debuffs == null)
                        {
                            obj3 = this.debuffs;
                        }
                        else
                        {
                            this.debuffs.Clear();
                            if (this.enemy == null)
                            {
                                obj3 = this.enemy;
                            }
                            else
                            {
                                bool flag3 = this.enemy.IsBoss();
                                this.isBoss = flag3;
                                if (this.enemy == null)
                                {
                                    obj3 = this.enemy;
                                }
                                else
                                {
                                    float real21 = this.enemy.GetSpeed();
                                    if (this.enemy == null)
                                    {
                                        obj3 = this.enemy;
                                    }
                                    else
                                    {
                                        float real22 = this.enemy.GetSpeed();
                                        this.maxKnockbackVelSqrBoss = real22 * real21 + 5.0625f;
                                        if (this.enemy == null)
                                        {
                                            obj14 = this.enemy;
                                        }
                                        else
                                        {
                                            EnemyData enemyData2 = this.enemy.__field_enemyData;
                                            if (enemyData2 != null)
                                            {
                                                this.totalSuckTimeMax = enemyData2.maxSuckTime;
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
            throw new NullReferenceException();
        }
        // RVA: 0x3C04C0 VA: 0x1803C04C0
        public void MyFixedUpdate()
        {
            if (this.state == State.Sucked)
            {
                this.totalSuckTime += MyTime.fixedDeltaTime;
                if (this.totalSuckTime > this.totalSuckTimeMax) this.state = State.Normal;
            }
            if (!this.enemy.CanMove()) return;
            if (MyTime.time >= this.nextStepTime) this.FindNextPosition();
            bool flying = this.enemy.__field_enemyData.isFlying;
            float y = flying ? this.desiredVelocity.y : this.rb.velocity.y;
            if (flying && this.flyingKnockupVel > 0f)
            {
                y += this.flyingKnockupVel;
                this.flyingKnockupVel += Physics.gravity.y * MyTime.fixedDeltaTime;
            }
            float climb = this.TryClimbWall();
            if (this.isClimbing) y = climb;
            if (this.nextGroundedCheckTime <= MyTime.time)
            {
                if (flying) this.__field_grounded = false;
                else
                {
                    this.nextGroundedCheckTime = MyTime.time + this.randomGroundedCheckOffset + this.groundCheckInterval;
                    this.__field_grounded = Physics.Raycast(this.enemy.GetGroundCheckPosition(), Vector3.down, 1.5f, GameManager.Instance.whatIsGroundAndObjects);
                }
            }
            if (this.knockbackVelocity != Vector3.zero)
            {
                this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, MyTime.fixedDeltaTime * this.knockbackResetSpeed);
                if (this.knockbackVelocity.sqrMagnitude <= 1f) this.knockbackVelocity = Vector3.zero;
            }
            this.rb.velocity = new Vector3(this.knockbackVelocity.x + this.desiredVelocity.x, y, this.knockbackVelocity.z + this.desiredVelocity.z);
            if (this.state != State.Normal && this.state != State.Charmed) return;
            if (!this.canRotate) return;
            if (Mathf.Abs(this.desiredRotation.eulerAngles.y - this.rb.rotation.eulerAngles.y) > 8f)
                this.rb.MoveRotation(Quaternion.Lerp(this.rb.rotation, this.desiredRotation, Time.deltaTime * this.rotationSpeed));
        }
        // RVA: 0x3C1390 VA: 0x1803C1390
        public float TryClimbWall()
        {
            if (!this.isClimbing)
            {
                if (this.nextClimbCheckTime > MyTime.time) return 0f;
                this.nextClimbCheckTime = MyTime.time + 1f + this.randomOffset;
            }
            float radius = this.enemy.collider.radius;
            Vector3 bottom = this.enemy.GetBottomPosition();
            Vector3 dir = VectorExtensions.XZVector(this.GetTargetPosition() - this.enemy.GetCenterPosition());
            RaycastHit hit;
            bool wall = this.enemy.IsImportantEnemy()
                ? Physics.SphereCast(bottom + Vector3.up * (radius * 0.75f + 0.1f), radius * 0.75f, dir, out hit, radius + 1f, GameManager.Instance.whatIsGround)
                : Physics.Raycast(bottom + Vector3.up * 0.1f, dir, out hit, radius + 1f, GameManager.Instance.whatIsGroundAndObjects);
            this.isClimbing = wall && !hit.collider.gameObject.CompareTag(this.ignoreTag);
            return this.isClimbing ? 8f : 0f;
        }
        // RVA: 0x3BE7B0 VA: 0x1803BE7B0
        public void CheckGrounded()
        {
            object obj5;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.nextGroundedCheckTime;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            if (this.enemy == null)
            {
                obj5 = this.enemy;
            }
            else
            {
                EnemyData enemyData1 = this.enemy.__field_enemyData;
                if (enemyData1 == null)
                {
                    obj5 = this.enemy;
                }
                else
                {
                    if ((this.enemy.__field_enemyData).isFlying)
                    {
                        this.__field_grounded = false;
                        return;
                    }
                    float real2 = MyTime.time + this.randomGroundedCheckOffset + this.groundCheckInterval;
                    this.nextGroundedCheckTime = real2;
                    if (this.enemy == null)
                    {
                        var obj7 = this.enemy;
                    }
                    else
                    {
                        Vector3 vector31 = this.enemy.GetGroundCheckPosition();
                        if (GameManager.Instance == null)
                        {
                            float real3 = vector31.z;
                            float real4 = vector31.y;
                            float real5 = vector31.x;
                            GameManager gameManager1 = GameManager.Instance;
                        }
                        else
                        {
                            float real6 = vector31.z;
                            float real7 = vector31.y;
                            float real8 = vector31.x;
                            float real9 = Vector3.down.z;
                            float real10 = vector31.x;
                            float real11 = vector31.y;
                            Vector3 vector32 = Vector3.down;
                            int num1 = ((int)(GameManager.Instance.whatIsGroundAndObjects));
                            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                            float real14 = vector32.x;
                            float real15 = vector32.y;
                            bool flag1 = Physics.Raycast(new Vector3 { x = real10, y = real11, z = real6 }, new Vector3 { x = real14, y = real15, z = real9 }, 1.5f, num1);
                            this.__field_grounded = flag1;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BFBA0 VA: 0x1803BFBA0
        public Vector3 GetTargetPosition()
        {
            Vector3 __ret = default;
            Transform transform1;
            object obj11;
            object obj16;
            if (this.state == EnemyMovementRb.State.Sucked)
            {
                transform1 = this.suckTarget;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    __ret.x = real2;
                    __ret.y = real4;
                    float real5 = vector31.z;
                    __ret.z = real5;
                    return __ret;
                }
            }
            else if (this.enemy == null)
            {
                obj11 = this.enemy;
            }
            else if (this.enemy.IsRunningFromPlayer())
            {
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    float real6;
                    float real7;
                    float real8;
                    Vector3 vector32 = transform2.position;
                    if (this.enemy == null)
                    {
                        real6 = vector32.z;
                        real7 = vector32.y;
                        real8 = vector32.x;
                        obj11 = this.enemy;
                    }
                    else
                    {
                        Rigidbody rigidbody1 = this.enemy.__field_target;
                        if (rigidbody1 == null)
                        {
                            real6 = vector32.z;
                            real7 = vector32.y;
                            real8 = vector32.x;
                            obj11 = this.enemy;
                        }
                        else
                        {
                            float real9 = vector32.z;
                            float real10 = vector32.y;
                            float real11 = vector32.x;
                            vector32 = rigidbody1.position;
                            float real12 = real11 - vector32.x;
                            float real13 = real10 - vector32.y;
                            float real14 = real9 - vector32.z;
                            float real15 = vector32.x;
                            float real16 = vector32.y;
                            float real17 = vector32.z;
                            Transform transform3 = this.transform;
                            if (transform3 != null)
                            {
                                vector32 = transform3.position;
                                float real18 = real12 + vector32.x;
                                float real19 = vector32.x;
                                __ret.x = real18;
                                float real20 = real13 + vector32.y;
                                float real21 = vector32.y;
                                __ret.y = real20;
                                float real22 = real14 + vector32.z;
                                float real23 = vector32.z;
                                __ret.z = real22;
                                return __ret;
                            }
                        }
                    }
                }
            }
            else if (this.enemy == null)
            {
                obj16 = this.enemy;
            }
            else if (this.enemy.state == EEnemyState.FollowTarget)
            {
                Enemy enemy1 = this.enemy;
                transform1 = enemy1.__field_followTarget;
                if (transform1 != null)
                {
                    Vector3 vector33 = transform1.position;
                    float real24 = vector33.x;
                    float real25 = vector33.x;
                    float real26 = vector33.y;
                    float real27 = vector33.y;
                    __ret.x = real25;
                    __ret.y = real27;
                    float real28 = vector33.z;
                    __ret.z = real28;
                    return __ret;
                }
            }
            else
            {
                Rigidbody rigidbody2 = this.enemy.__field_target;
                if (rigidbody2 == null)
                {
                    obj16 = this.enemy;
                }
                else
                {
                    Vector3 vector34 = rigidbody2.position;
                    float real29 = vector34.x;
                    float real30 = vector34.x;
                    float real31 = vector34.y;
                    float real32 = vector34.y;
                    __ret.x = real30;
                    __ret.y = real32;
                    float real33 = vector34.z;
                    __ret.z = real33;
                    return __ret;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BE9C0 VA: 0x1803BE9C0
        public void DashStart(Vector3 dir, float dashTime, float dashSpeed)
        {
            if (this.rb != null) this.rb.isKinematic = false;
            this.dashSpeed = dashSpeed;
            this.dashDirection = VectorExtensions.XZVector(dir).normalized;
            this.dashing = true;
            this.dashStopTime = dashTime + MyTime.time;
            this.rb.MoveRotation(Quaternion.LookRotation(dir));
            this.isDashingWall = false;
        }
        // RVA: 0x3C0DD0 VA: 0x1803C0DD0
        public void SetDashDirection(Vector3 dir)
        {
            unsafe
            {
                var obj1 = dir.x;
                float real1 = dir.z;
                Rigidbody rigidbody1 = this.rb;
                float real2 = dir.x;
                float real3 = dir.y;
                float real4 = dir.x;
                float real5 = dir.y;
                Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real2, y = real3, z = real1 });
                if (rigidbody1 == null)
                {
                    throw new NullReferenceException();
                }
                float real6 = quaternion1.w;
                float real7 = quaternion1.z;
                float real8 = quaternion1.y;
                float real9 = quaternion1.x;
                float real10 = quaternion1.x;
                float real11 = quaternion1.y;
                float real12 = quaternion1.z;
                float real13 = quaternion1.w;
                rigidbody1.MoveRotation(new Quaternion { x = real9, y = real8, z = real7, w = real6 });
                return;
            }
        }
        // RVA: 0x3BEB20 VA: 0x1803BEB20
        public void Dashing()
        {
            float y = this.rb.velocity.y, radius = this.enemy.collider.radius;
            Vector3 origin = this.enemy.GetBottomPosition() + Vector3.up * (radius * 0.75f + 0.1f);
            Vector3 dir = VectorExtensions.XZVector(this.GetTargetPosition() - this.enemy.GetCenterPosition()).normalized;
            if (Physics.SphereCast(new Ray(origin, dir), radius * 0.75f, radius + 1f, GameManager.Instance.whatIsGround)) { this.isDashingWall = true; y = 15f; }
            else
            {
                if (this.isDashingWall) y = 10f;
                this.isDashingWall = false;
                if (Physics.Raycast(new Ray(this.transform.position, Vector3.down), out RaycastHit hit, 1000f, GameManager.Instance.whatIsGround))
                    this.dashDirection = Vector3.ProjectOnPlane(this.dashDirection, hit.normal).normalized;
            }
            this.rb.velocity = new Vector3(this.dashSpeed * this.dashDirection.x, y, this.dashSpeed * this.dashDirection.z);
        }
        // RVA: 0x3C11C0 VA: 0x1803C11C0
        public void StopDash()
        {
            this.dashing = false;
        }
        // RVA: 0x3C11D0 VA: 0x1803C11D0
        public void StopMovement()
        {
            if (this.rb == null)
            {
                throw new NullReferenceException();
            }
            this.rb.isKinematic = true; return;
        }
        // RVA: 0x3C1190 VA: 0x1803C1190
        public void StartMovement()
        {
            if (this.rb == null)
            {
                throw new NullReferenceException();
            }
            this.rb.isKinematic = false; return;
        }
        // RVA: 0x3C0F00 VA: 0x1803C0F00
        public void SetVelocity(Vector3 vel)
        {
            if (this.enemy.debuffs.ContainsKey(EDebuff.Stun)) this.desiredVelocity = Vector3.zero;
            else if (this.enemy.debuffs.ContainsKey(EDebuff.Freeze)) this.desiredVelocity = vel * DebuffIce.slowMultiplier;
            else this.desiredVelocity = vel;
            this.baseVelocity = this.desiredVelocity;
            this.desiredVelocity = this.baseVelocity * MyTime.__field_timeScale;
            this.rotationSpeed = MyTime.__field_timeScale * 10f;
        }
        // RVA: 0x3C1260 VA: 0x1803C1260
        public void TimescaleVelocity()
        {
            float real1 = this.baseVelocity.x;
            float real2 = this.baseVelocity.y;
            float real3 = this.baseVelocity.z;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real4 = MyTime.__field_timeScale;
            this.desiredVelocity.x = real1 * MyTime.__field_timeScale;
            this.desiredVelocity.y = real2 * real4;
            this.desiredVelocity.z = real3 * real4;
            float real5 = real1 * MyTime.__field_timeScale;
            this.rotationSpeed = MyTime.__field_timeScale * 10.0f;
        }
        // RVA: 0x3BF100 VA: 0x1803BF100
        public void FindNextPosition()
        {
            Vector3 target = this.GetTargetPosition();
            float d = this.distanceToTarget = Vector3.Distance(target, this.transform.position);
            float now = MyTime.time;
            this.nextStepTime = d < 20f || MyTime.finalSwarmTimer > 60f ? now : d < 40f ? now + 0.2f : d < 80f ? now + 0.5f : d < 150f ? now + 1f : d < 300f ? now + 3f : now + 5f;
            this.groundCheckInterval = d < 20f ? 0.5f : d < 40f ? 0.8f : d < 80f ? 1.5f : d < 150f ? 2.5f : d < 300f ? 4f : 5f;
            float spread = d < 20f ? 0f : Mathf.Min(d * 0.4f, 50f);
            Vector3 goal = target + this.offsetBias * spread, dir;
            if (this.enemy.__field_enemyData.isFlying)
            {
                goal += this.flyingOffset;
                dir = goal + Vector3.up - this.rb.position;
            }
            else dir = VectorExtensions.XZVector(goal - this.rb.position);
            this.SetVelocity(dir.normalized * this.GetSpeed());
            Vector3 look = VectorExtensions.XZVector(goal - this.enemy.GetCenterPosition());
            this.desiredRotation = look == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(look);
            this.canRotate = !this.enemy.debuffs.ContainsKey(EDebuff.Stun);
        }
        // RVA: 0x3C0E30 VA: 0x1803C0E30
        public void SetDesiredRotation(Vector3 targetPos)
        {
            if (this.enemy == null)
            {
                Enemy enemy1 = this.enemy;
            }
            else
            {
                Vector3 vector31 = this.enemy.GetCenterPosition();
                float real1 = targetPos.x - vector31.x;
                float real2 = targetPos.y - vector31.y;
                float real3 = targetPos.z - vector31.z;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = vector31.z;
                vector31 = VectorExtensions.XZVector(new Vector3 { x = real1, y = real2, z = real3 });
                real3 = vector31.z;
                float real7 = vector31.x;
                float real8 = vector31.y;
                float real9 = vector31.z;
                float real10 = vector31.x;
                float real11 = vector31.y;
                Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real7, y = real8, z = real9 });
                this.desiredRotation = quaternion1;
                if (this.rb == null)
                {
                    float real12 = quaternion1.w;
                    float real13 = quaternion1.z;
                    float real14 = quaternion1.y;
                    float real15 = quaternion1.x;
                    var obj7 = this.rb;
                }
                else
                {
                    float real16 = quaternion1.x;
                    float real17 = quaternion1.y;
                    float real18 = quaternion1.z;
                    float real19 = quaternion1.w;
                    float real20 = quaternion1.x;
                    float real21 = quaternion1.y;
                    float real22 = quaternion1.z;
                    float real23 = quaternion1.w;
                    this.rb.MoveRotation(new Quaternion { x = real16, y = real17, z = real18, w = real19 });
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BFAD0 VA: 0x1803BFAD0
        public float GetSpeed()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.nextGetSpeedTime)) != false)
            {
                float real2 = MyTime.time + this.getSpeedCooldown;
                this.nextGetSpeedTime = real2;
                if (this.enemy == null)
                {
                    throw new NullReferenceException();
                }
                float real3 = this.enemy.GetSpeed();
                this.storedSpeed = real3;
            }
            float real4 = this.state != EnemyMovementRb.State.Sucked ? this.storedSpeed : (this.storedSpeed < 20.0f ? this.storedSpeed : 20.0f);
            return real4;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void MyUpdate()
        {
        }
        // RVA: 0x3C0D90 VA: 0x1803C0D90
        public void Pause(bool isPaused)
        {
            if (this.rb == null)
            {
                throw new NullReferenceException();
            }
            if (isPaused)
            {
                this.rb.constraints = RigidbodyConstraints.FreezeAll; return;
            }
            else
            {
                this.rb.constraints = RigidbodyConstraints.FreezeRotation; return;
            }
        }
        // RVA: 0x3C0010 VA: 0x1803C0010
        public void KnockUp(float knockbackForce)
        {
            object obj7;
            if (this.rb == null)
            {
                obj7 = this.rb;
            }
            else
            {
                object obj8;
                if (this.rb.isKinematic)
                {
                    return;
                }
                if (this.enemy == null)
                {
                    obj8 = this.enemy;
                }
                else
                {
                    EnemyData enemyData1 = this.enemy.__field_enemyData;
                    if (enemyData1 == null)
                    {
                        obj8 = this.enemy;
                    }
                    else
                    {
                        if ((this.enemy.__field_enemyData).nukeProtection)
                        {
                            var obj10 = this.enemy;
                            return;
                        }
                        Enemy enemy1 = this.enemy;
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                        float real1 = EnemyStats.GetKnockbackResistance(enemy1);
                        float real2 = knockbackForce + 1.0f - real1 * 0.5f;
                        if ((0f > real2) == true)
                        {
                            return;
                        }
                        if ((real2 > 10.0f) != true)
                        {
                            if ((0f >= real2) == true)
                            {
                                return;
                            }
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyMovementRb).TypeHandle);
                        float real3 = knockbackForce * EnemyMovementRb.knockbackConstant * 0.5f;
                        if (this.enemy == null)
                        {
                            obj8 = this.enemy;
                        }
                        else
                        {
                            EnemyData enemyData2 = this.enemy.__field_enemyData;
                            if (enemyData2 != null)
                            {
                                bool flag2 = (this.enemy.__field_enemyData).isFlying;
                                float real4 = (20.0f < real3 ? 20.0f : real3);
                                if (flag2)
                                {
                                    this.flyingKnockupVel = real4;
                                    return;
                                }
                                if (this.rb == null)
                                {
                                    obj7 = this.rb;
                                }
                                else
                                {
                                    Rigidbody rigidbody1;
                                    if (this.rb.isKinematic)
                                    {
                                        return;
                                    }
                                    if (this.rb == null)
                                    {
                                        rigidbody1 = this.rb;
                                    }
                                    else
                                    {
                                        Rigidbody rigidbody2 = this.rb;
                                        Vector3 vector31 = rigidbody2.velocity;
                                        if (this.rb == null)
                                        {
                                            float real5 = vector31.z;
                                            float real6 = vector31.y;
                                            float real7 = vector31.x;
                                            rigidbody1 = this.rb;
                                        }
                                        else
                                        {
                                            float real8 = vector31.x;
                                            float real10 = vector31.z;
                                            float real11 = vector31.x;
                                            Vector3 vector32 = this.rb.velocity;
                                            float real12 = vector32.z;
                                            float real13 = vector32.x;
                                            float real14 = vector32.y;
                                            float real15 = vector32.z;
                                            rigidbody2.velocity = new Vector3 { x = real11, y = (20.0f < real3 ? 20.0f : real3), z = real15 };
                                            return;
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
        // RVA: 0x3C01F0 VA: 0x1803C01F0
        public void Knockback(DamageContainer dc)
        {
            unsafe
            {
                if (this.rb == null)
                {
                    Rigidbody rigidbody1 = this.rb;
                }
                else
                {
                    if (this.rb.isKinematic)
                    {
                        return;
                    }
                    if (dc != null)
                    {
                        if ((0f >= dc.knockback) == true)
                        {
                            return;
                        }
                        var obj4 = dc.direction.x;
                        float real1 = dc.direction.z;
                        float real2 = dc.direction.x;
                        float real3 = dc.direction.y;
                        float real4 = dc.direction.x;
                        float real5 = dc.direction.y;
                        this.Knockback(new Vector3 { x = real2, y = real3, z = real1 }, dc.knockback);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3C0260 VA: 0x1803C0260
        public void Knockback(Vector3 dir, float knockback)
        {
            if ((0f >= knockback + 1.0f) != true)
            {
                float real1 = !this.isBoss ? 5.0f : 2.25f;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.time;
                if (((real2) > (this.lastFoundKnockbackResTime)) != false)
                {
                    this.lastFoundKnockbackResTime = MyTime.fixedDeltaTime;
                    Enemy enemy1 = this.enemy;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                    float real3 = EnemyStats.GetKnockbackResistance(enemy1);
                    this.knockbackResistance = real3;
                }
                float real4 = knockback + 1.0f - this.knockbackResistance;
                if ((0f > real4) != true)
                {
                    float real5 = (real4 > real1) == false ? real4 : real1;
                    if ((0f >= real5) != true)
                    {
                        float real6;
                        float real7;
                        float real8;
                        Vector3 vector31;
                        float real9;
                        float real10;
                        float real11;
                        float real12;
                        float real13;
                        float real14;
                        float real15;
                        if (!(this.isBoss))
                        {
                            real6 = this.knockbackVelocity.y;
                            real7 = this.knockbackVelocity.z;
                            real8 = this.knockbackVelocity.x;
                            vector31 = dir.normalized;
                            real9 = vector31.z;
                            real10 = vector31.y;
                            real11 = vector31.x;
                            real12 = real5 * vector31.z;
                            real13 = real5 * vector31.x;
                            real14 = real5 * vector31.y;
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyMovementRb).TypeHandle);
                            real15 = EnemyMovementRb.knockbackConstant;
                            this.knockbackVelocity.x = EnemyMovementRb.knockbackConstant * real13 + real8;
                            this.knockbackVelocity.y = real15 * real14 + real6;
                            this.knockbackVelocity.z = real15 * real12 + real7;
                        }
                        else
                        {
                            float real16 = this.knockbackVelocity.y * this.knockbackVelocity.y;
                            float real17 = this.knockbackVelocity.z * this.knockbackVelocity.z;
                            float real18 = this.knockbackVelocity.x * this.knockbackVelocity.x + this.knockbackVelocity.y * this.knockbackVelocity.y + this.knockbackVelocity.z * this.knockbackVelocity.z;
                            if ((this.knockbackVelocity.x * this.knockbackVelocity.x + real16 + real17 > this.maxKnockbackVelSqrBoss) != true)
                            {
                                real6 = this.knockbackVelocity.y;
                                real7 = this.knockbackVelocity.z;
                                real8 = this.knockbackVelocity.x;
                                vector31 = dir.normalized;
                                real9 = vector31.z;
                                real10 = vector31.y;
                                real11 = vector31.x;
                                real12 = real5 * vector31.z;
                                real13 = real5 * vector31.x;
                                real14 = real5 * vector31.y;
                                RuntimeHelpers.RunClassConstructor(typeof(EnemyMovementRb).TypeHandle);
                                real15 = EnemyMovementRb.knockbackConstant;
                                this.knockbackVelocity.x = EnemyMovementRb.knockbackConstant * real13 + real8;
                                this.knockbackVelocity.y = real15 * real14 + real6;
                                this.knockbackVelocity.z = real15 * real12 + real7;
                            }
                        }
                    }
                }
            }
        }
        // RVA: 0x3C1210 VA: 0x1803C1210
        public void Suck(Transform target)
        {
            if (this.state == EnemyMovementRb.State.Sucked)
            {
                return;
            }
            if ((this.totalSuckTime >= this.totalSuckTimeMax) == true)
            {
                float real1 = this.totalSuckTime;
                return;
            }
            this.suckTarget = target;
            this.state = EnemyMovementRb.State.Sucked;
            this.FindNextPosition(); return;
        }
        // RVA: 0x3C1200 VA: 0x1803C1200
        public void StopSuck()
        {
            this.state = EnemyMovementRb.State.Normal;
        }
        // RVA: 0x3BE750 VA: 0x1803BE750
        public bool CanFindNextPosition()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return (MyTime.time >= this.nextStepTime) == true;
        }
        // RVA: 0x3BF8F0 VA: 0x1803BF8F0
        public float GetNextStepTime(float distanceToTarget)
        {
            if ((20.0f > distanceToTarget) != true)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.finalSwarmTimer;
                if ((real1 > 60.0f) != true)
                {
                    if ((40.0f > distanceToTarget) == true)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        return MyTime.time + 0.2f;
                    }
                    if ((80.0f > distanceToTarget) == true)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        return MyTime.time + 0.5f;
                    }
                    if ((150.0f > distanceToTarget) == true)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        return MyTime.time + 1.0f;
                    }
                    if ((300.0f > distanceToTarget) == true)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        return MyTime.time + 3.0f;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    return MyTime.time + 5.0f;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return MyTime.time;
        }
        // RVA: 0x3BF7E0 VA: 0x1803BF7E0
        public float GetNextGroundCheckOffset(float distanceToTarget)
        {
            if ((20.0f > distanceToTarget) == true)
            {
                return 0.5f;
            }
            if ((40.0f > distanceToTarget) == true)
            {
                return 0.8f;
            }
            if ((80.0f > distanceToTarget) == true)
            {
                return 1.5f;
            }
            if ((150.0f > distanceToTarget) == true)
            {
                return 2.5f;
            }
            if ((300.0f > distanceToTarget) == true)
            {
                return 4.0f;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return MyTime.time + 5.0f;
        }
        // RVA: 0x3C19B0 VA: 0x1803C19B0
        public EnemyMovementRb() : base()
        {
            this.knockbackResetSpeed = 2.5f;
            this.canRotate = true;
            this.ignoreTag = "Ignore";
            this.groundCheckInterval = 0.25f;
            this.__field_grounded = true;
            HashSet<EDebuff> hashSet11 = new HashSet<EDebuff>();
            this.debuffs = hashSet11;
            this.rotationSpeed = 10.0f;
            this.getSpeedCooldown = 2.0f;
            this.maxKnockbackVelSqrBoss = 10.125f;
            this.totalSuckTimeMax = 15.0f;
            float real1 = (Vector3.up * 1.6f).x;
            float real2 = Vector3.up.y * 1.6f;
            float real3 = (Vector3.up * 1.6f).y;
            this.flyingOffset.x = real1;
            this.flyingOffset.y = real2;
            float real4 = Vector3.up.z * 1.6f;
            this.flyingOffset.z = real4;
            {} return;
        }
        // RVA: 0x3C1970 VA: 0x1803C1970
        static EnemyMovementRb()
        {
            EnemyMovementRb.knockbackConstant = 10.0f;
        }

        public enum State
        {
            Normal = 0,
            Sucked = 1,
            Charmed = 2,
        }
    }
}
