using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4825

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileMines : ProjectileBase
{
    public Rigidbody rb; // 0x68
    [global::System.NonSerialized] public float checkInterval; // 0x70
    [global::System.NonSerialized] public float nextCheckTime; // 0x74
    [global::System.NonSerialized] public float checkRadius; // 0x78
    [global::System.NonSerialized] public float scaleInTime; // 0x7c
    [global::System.NonSerialized] public float spawnedAtTime; // 0x80
    [global::System.NonSerialized] public float scaleMultiplier; // 0x84
    // RVA: 0x4EF150 VA: 0x1804EF150 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.spawnedAtTime = MyTime.time;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            float real15;
            Vector3 vector31 = Vector3.zero;
            float real1 = vector31.z;
            float real2 = Vector3.zero.x;
            float real3 = Vector3.zero.y;
            Vector3 vector32 = Vector3.zero;
            transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real4 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
            float real5 = (real4 - 1.0f) * 0.3f + 1.0f;
            float real6;
            if ((1.0f > real5) == true)
            {
                real15 = 1.0f;
                real6 = real15;
            }
            else if (((real5) > (3.0f)) == false)
            {
                real6 = real5;
            }
            else
            {
                real15 = 3.0f;
                real6 = real15;
            }
            this.scaleMultiplier = real6;
            this.checkRadius = real6 + real6;
            Rigidbody rigidbody1 = this.rb;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform2 = myPlayer1.transform;
                if (transform2 != null)
                {
                    Vector3 vector33 = transform2.position;
                    if (rigidbody1 == null)
                    {
                        float real7 = vector33.z;
                        float real8 = vector33.y;
                        float real9 = vector33.x;
                    }
                    else
                    {
                        real1 = vector33.z;
                        float real10 = vector33.z;
                        float real11 = vector33.y;
                        float real12 = vector33.x;
                        float real13 = vector33.x;
                        float real14 = vector33.y;
                        rigidbody1.MovePosition(new Vector3 { x = real12, y = real11, z = real10 });
                        return true;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4EF310 VA: 0x1804EF310
    public void Update()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.localScale;
            if ((vector31.x >= this.scaleMultiplier) == true)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                float real4 = vector31.x;
                return;
            }
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real8 = (MyTime.time - this.spawnedAtTime) / this.scaleInTime;
            float real9 = (0f > real8) == true ? 0f : ((real8) > (1.0f)) == false ? real8 : 1.0f;
            Transform transform2 = this.transform;
            float real10 = Vector3.zero.x;
            Vector3 vector32 = Vector3.one;
            float real11 = Vector3.zero.y;
            float real12 = Vector3.zero.x;
            Vector3 vector33 = Vector3.zero;
            float real13 = Vector3.zero.z;
            float real14 = this.scaleMultiplier * Vector3.one.z;
            float real15 = (this.scaleMultiplier * vector32).x;
            float real16 = this.scaleMultiplier * Vector3.one.y;
            float real17 = Vector3.one.x;
            float real18 = Vector3.one.y;
            Vector3 vector34 = Vector3.one;
            float real19 = Easing.OutQuad(real9);
            float real20 = (0f > real19) == true ? 0f : ((real19) > (1.0f)) == false ? real19 : 1.0f;
            if (transform2 != null)
            {
                transform2.localScale = new Vector3 { x = (real15 - vector33.x) * real20 + vector33.x, y = (real16 - real11) * real20 + real11, z = (real14 - real13) * real20 + real13 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4EEF10 VA: 0x1804EEF10 Slot: 8
    public override void MyFixedUpdate()
    {
        unsafe
        {
            UnityEngine.Collider[] num1 = default;
            Assets.Scripts.Actors.Enemies.Enemy num2 = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.spawnedAtTime + this.scaleInTime;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            float real2 = MyTime.time;
            if (((real2) >= (this.nextCheckTime)) == false)
            {
                return;
            }
            float real3 = MyTime.time + this.checkInterval;
            this.nextCheckTime = real3;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                goto L_1804ef13c;
            }
            L_1804ef135:
            throw new NullReferenceException();
            L_1804ef13c:
            Vector3 vector31 = transform1.position;
            float real4 = vector31.z;
            float real5 = vector31.y;
            float real6 = vector31.x;
            float real7 = vector31.x;
            float real8 = vector31.y;
            float real9 = this.checkRadius;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
            int num4 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real7, y = real8, z = real4 }, real9, out num1);
            if (num4 <= 0)
            {
                return;
            }
            int num5 = 0;
            int num6 = num4;
            do
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                if (num1 == null)
                {
                    throw new NullReferenceException();
                }
                int num7 = num1.Length;
                if (unchecked((uint)(num5)) >= unchecked((uint)(num7)))
                {
                    throw new IndexOutOfRangeException();
                }
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (enemyManager1.GetEnemy(num1[num5], out num2))
                {
                    if (num2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(num2.IsDead()))
                    {
                        break;
                    }
                }
                if (!(num5 + 1 < num6))
                {
                    return;
                }
                num5 += 1;
            }
            while (true);
            this.Explode();
            return;
            L_1804ef13b:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x4EE9A0 VA: 0x1804EE9A0
    public void Explode()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count > 0)
        {
            for (int i = 0; i < count; i++)
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

                Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
                DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
                enemy.DamageFromPlayerWeapon(damageContainer);
                this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
            }
        }

        GameObject explosion = PoolManager.Instance.explosionPool.Get();
        if (explosion != null)
        {
            explosion.transform.position = this.transform.position;
            explosion.transform.localScale = this.projectileRadius * Vector3.one;
        }
        this.ProjectileDone();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Timeout()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x331AB0 VA: 0x180331AB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        __ret.x = Vector3.zero.x;
        __ret.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        __ret.z = real1;
        return __ret;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x4EF570 VA: 0x1804EF570
    public ProjectileMines() : base()
    {
        this.checkInterval = 0.5f;
        this.checkRadius = 2.0f;
        this.scaleInTime = 0.5f;
    }
}
