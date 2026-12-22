using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5601

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles
{

    public partial class ItemProjectileOrb : ItemProjectile
    {
        [global::System.NonSerialized] public float startTime; // 0xa8
        [global::System.NonSerialized] public float hoverTime; // 0xac
        [global::System.NonSerialized] public float offsetTime; // 0xb0
        [global::System.NonSerialized] public float spinSpeed; // 0xb4
        [global::System.NonSerialized] public float currentAngle; // 0xb8
        [global::System.NonSerialized] public float moveTimer; // 0xbc
        [global::System.NonSerialized] public Vector3 offset; // 0xc0
        [global::System.NonSerialized] public Transform orbitTarget; // 0xd0
        [global::System.NonSerialized] public Vector3 defaultScale; // 0xd8
        [global::System.NonSerialized] public bool fired; // 0xe4
        public GameObject fireSfx; // 0xe8
        [global::System.NonSerialized] public Vector3 movementDirection; // 0xf0
        // RVA: 0x444130 VA: 0x180444130 Slot: 4
        public override void Init()
        {
            unsafe
            {
                if (this.fireSfx != null)
                {
                    goto L_1804443f4;
                }
                var obj7 = this.fireSfx;
                L_1804443f3:
                throw new NullReferenceException();
                L_1804443f4:
                this.fireSfx.SetActive(false);
                float real1 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
                float real2 = (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
                float real3 = (this.defaultScale.y - Vector3.zero.y) * (this.defaultScale.y - Vector3.zero.y) + real1 + real2;
                if (((9.9999994e-11f) > (real3)) != false)
                {
                    float real4 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
                    float real5 = (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
                    Transform transform1 = this.transform;
                    if (transform1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = transform1.localScale;
                    float real6 = vector31.x;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    float real9 = vector31.y;
                    this.defaultScale.x = real7;
                    this.defaultScale.y = real9;
                    float real10 = vector31.z;
                    this.defaultScale.z = real10;
                }
                { this.currentAngle = default; this.moveTimer = default; }
                this.fired = false;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = myPlayer1.transform;
                this.orbitTarget = transform2;
                float real11 = (float)(this.projectileIndex);
                float real12 = 360.0f / (float)(this.projectilesCount) * (float)(this.projectileIndex) * 0.017453292f;
                float real13 = Mathf.Cos(360.0f / (float)(this.projectilesCount) * (float)(this.projectileIndex) * 0.017453292f);
                float real14 = Mathf.Sin(real12);
                this.offset.x = real13 * 4.0f;
                this.offset.y = 0.0f;
                this.offset.z = real14 * 4.0f;
                float real15 = this.offset.x;
                float real16 = (Vector3.up * 1.5f).x + this.offset.x;
                float real17 = this.offset.y;
                float real18 = Vector3.up.y * 1.5f + this.offset.y;
                float real19 = (Vector3.up * 1.5f).y;
                this.offset.x = real16;
                this.offset.y = real18;
                float real20 = Vector3.up.z * 1.5f + real14 * 4.0f;
                this.offset.z = real20;
                float real21 = (float)(this.projectilesCount) * 0.2f;
                float real22 = (real21 < 1.5f ? real21 : 1.5f) / (float)(this.projectilesCount) * (float)(this.projectileIndex);
                this.offsetTime = real22;
                this.expirationTime = this.startTime + this.spawnedAtTime + this.hoverTime + real22 + 2.5f;
                return;
            }
        }
        // RVA: 0x443D80 VA: 0x180443D80
        public void FireOrb()
        {
            this.fired = true;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, 70f, this.projectileIndex, false, null);
            if (enemy != null)
            {
                this.movementDirection = (enemy.GetCenterPosition() - this.transform.position).normalized;
            }
            else
            {
                Vector3 toOrbit = this.transform.position - this.orbitTarget.position;
                this.movementDirection = Vector3.Cross(Vector3.up, toOrbit.normalized).normalized;
                if (this.spinSpeed < 0f) this.movementDirection = -this.movementDirection;
            }
            this.fireSfx.SetActive(true);
        }
        // RVA: 0x4447D0 VA: 0x1804447D0 Slot: 5
        public override void Step()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.startTime + this.spawnedAtTime + this.hoverTime + this.offsetTime;
            if ((real1 > MyTime.time) == true)
            {
                this.StepHoverMovement(); return;
            }
            else
            {
                if (!(this.fired))
                {
                    this.FireOrb();
                }
                this.StepAttackMovement();
                return;
            }
        }
        // RVA: 0x444110 VA: 0x180444110 Slot: 6
        public override Vector3 GetMovementDirection()
        {
            Vector3 __ret = default;
            float real1 = this.movementDirection.x;
            float real2 = this.movementDirection.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.movementDirection.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x444490 VA: 0x180444490
        public void StepHoverMovement()
        {
            unsafe
            {
                Transform transform2;
                float real31;
                float real32;
                float real33;
                Transform transform5;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.fixedDeltaTime * this.spinSpeed + this.currentAngle;
                this.currentAngle = real1;
                float num1 = 0;
                float num2 = 0;
                float real3 = MyTime.time - this.spawnedAtTime;
                Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = real1 * 0.017453292f, z = 0.0f });
                num1 = this.offset.x;
                num2 = this.offset.z;
                float real4 = this.offset.x;
                float real5 = this.offset.y;
                float real6 = quaternion1.x;
                float real7 = quaternion1.y;
                float real8 = quaternion1.z;
                float real9 = quaternion1.w;
                float real10 = this.offset.x;
                float real11 = this.offset.y;
                float real12 = quaternion1.x;
                float real13 = quaternion1.y;
                float real14 = quaternion1.z;
                float real15 = quaternion1.w;
                Vector3 vector31 = new Quaternion { x = real6, y = real7, z = real8, w = real9 } * new Vector3 { x = real4, y = real5, z = num2 };
                if ((this.startTime > real3) == true)
                {
                    float real17;
                    if ((0f > real3 / this.startTime) == true)
                    {
                        float real16 = this.startTime;
                        real17 = 0f;
                    }
                    else
                    {
                        real17 = ((real3 / this.startTime) > (1.0f)) == false ? real3 / this.startTime : 1.0f;
                    }
                    float real18 = vector31.z;
                    float real19 = vector31.y;
                    float real20 = vector31.x;
                    float real21 = Easing.OutBack(real17);
                    Transform transform1 = this.orbitTarget;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(transform1 != null))
                    {
                        return;
                    }
                    if (this.orbitTarget == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector31 = this.orbitTarget.position;
                    float real22 = real21 * real20 + vector31.x;
                    float real23 = real21 * real19 + vector31.y;
                    float real24 = real21 * real18 + vector31.z;
                    float real25 = vector31.x;
                    float real26 = vector31.y;
                    float real27 = vector31.z;
                    Transform transform3 = this.transform;
                    if (transform3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    num1 = real22;
                    num2 = real24;
                    transform3.position = new Vector3 { x = real22, y = real23, z = real24 };
                    Transform transform4 = this.transform;
                    float real28 = real21 * this.defaultScale.x;
                    float real29 = real21 * this.defaultScale.y;
                    float real30 = real21 * this.defaultScale.z;
                    if (transform4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    num1 = real28;
                    num2 = real30;
                    real31 = num2;
                    real32 = real29;
                    real33 = num1;
                    transform5 = transform4;
                }
                else
                {
                    float real34 = vector31.z;
                    float real35 = vector31.y;
                    float real36 = vector31.x;
                    Transform transform6 = this.orbitTarget;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(transform6 != null))
                    {
                        return;
                    }
                    if (this.orbitTarget == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector31 = this.orbitTarget.position;
                    float real37 = real34 + vector31.z;
                    float real38 = real36 + vector31.x;
                    float real39 = real35 + vector31.y;
                    float real40 = vector31.x;
                    float real41 = vector31.y;
                    float real42 = vector31.z;
                    Transform transform7 = this.transform;
                    if (transform7 == null)
                    {
                        throw new NullReferenceException();
                    }
                    num1 = real38;
                    num2 = real37;
                    transform7.position = new Vector3 { x = real38, y = real39, z = real37 };
                    Transform transform8 = this.transform;
                    if (transform8 == null)
                    {
                        throw new NullReferenceException();
                    }
                    num1 = this.defaultScale.x;
                    num2 = this.defaultScale.z;
                    real31 = num2;
                    real32 = this.defaultScale.y;
                    real33 = this.defaultScale.x;
                    transform5 = transform8;
                    float real43 = this.defaultScale.z;
                    float real44 = this.defaultScale.x;
                }
                transform5.localScale = new Vector3 { x = real33, y = real32, z = real31 };
                return;
            }
        }
        // RVA: 0x444400 VA: 0x180444400 Slot: 10
        public override void ProjectileDone()
        {
            base.ProjectileDone();
            GameObject gameObject1 = this.fireSfx;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 != null))
            {
                return;
            }
            if (this.fireSfx == null)
            {
                throw new NullReferenceException();
            }
            this.fireSfx.SetActive(false);
        }
        // RVA: 0x444880 VA: 0x180444880
        public ItemProjectileOrb() : base()
        {
            this.startTime = 0.5f;
            this.hoverTime = 0.5f;
            this.spinSpeed = 90.0f;
            this.defaultScale.x = Vector3.zero.x;
            this.defaultScale.y = Vector3.zero.y;
            float real1 = Vector3.zero.z;
            Vector3 vector31 = Vector3.zero;
            this.defaultScale.z = real1;
            this.movementDirection.x = Vector3.zero.x;
            this.movementDirection.y = Vector3.zero.y;
            float real2 = Vector3.zero.z;
            Vector3 vector32 = Vector3.zero;
            this.movementDirection.z = real2;
        }
    }
}
