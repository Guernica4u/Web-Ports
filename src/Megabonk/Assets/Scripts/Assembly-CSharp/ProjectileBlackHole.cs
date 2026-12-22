using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4812

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

public partial class ProjectileBlackHole : ProjectileBase
{
    public float collisionCooldown; // 0x68
    [global::System.NonSerialized] public float forwardOffset; // 0x6c
    [global::System.NonSerialized] public float upOffset; // 0x70
    [global::System.NonSerialized] public Vector3 pushDir; // 0x74
    [global::System.NonSerialized] public Vector3 defaultSize; // 0x80
    [global::System.NonSerialized] public float startFadeTime; // 0x8c
    [global::System.NonSerialized] public float maxSize; // 0x90
    [global::System.NonSerialized] public Vector3 desiredPosition; // 0x94
    [global::System.NonSerialized] public Vector3 startPosition; // 0xa0
    [global::System.NonSerialized] public float moveTime; // 0xac
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0xb0
    [global::System.NonSerialized] public HashSet<Enemy> suckedEnemies; // 0xb8
    [global::System.NonSerialized] public float moveTimer; // 0xc0
    [global::System.NonSerialized] public Vector3 startScaleSize; // 0xc4
    // RVA: 0x4E50B0 VA: 0x1804E50B0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        if (this.defaultSize.sqrMagnitude < 1e-10f)
        {
            this.defaultSize = this.transform.localScale;
        }

        if (this.transform.localScale.x > this.maxSize)
        {
            this.transform.localScale = this.maxSize * Vector3.one;
        }

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
        this.forwardOffset = this.projectileRadius * 1.1f + 8f;

        this.transform.position = MyPlayer.Instance.transform.position;
        this.moveTimer = 0f;
        this.desiredPosition = this.transform.position + this.direction * this.forwardOffset;
        this.startPosition = this.transform.position;
        this.nextCheckDamageTime = 0f;

        this.projectileRadius = Mathf.Min(this.projectileRadius, this.maxSize * 0.5f);
        this.startFadeTime = this.expirationTime - 0.3f;
        this.startScaleSize = Vector3.zero;

        RaycastHit hit;
        if (Physics.Raycast(this.transform.position, this.direction, out hit, this.forwardOffset, (int)GameManager.Instance.whatIsGroundAndObjects))
        {
            this.desiredPosition = hit.point - this.transform.forward * this.projectileRadius;
        }
        return true;
    }
    // RVA: 0x4E0BB0 VA: 0x1804E0BB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.forward;
        return vector31;
    }
    // RVA: 0x4E4B30 VA: 0x1804E4B30 Slot: 8
    public override void MyFixedUpdate()
    {
        this.CheckDamage(); return;
    }
    // RVA: 0x4E4570 VA: 0x1804E4570
    public void CheckDamage()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.collisionCooldown;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy))
            {
                continue;
            }
            if (enemy.IsDead())
            {
                continue;
            }

            Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            damageContainer.knockback = 0f;
            enemy.DamageFromPlayerWeapon(damageContainer);

            if (!enemy.IsStageBoss())
            {
                enemy.enemyMovement.Suck(this.transform);
                this.suckedEnemies.Add(enemy);
            }

            EffectManager.Instance.EnemyHitEffect(colliders[i].ClosestPoint(this.transform.position), direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, first);
            first = false;
        }
    }
    // RVA: 0x4E4F20 VA: 0x1804E4F20
    public void OnDisable()
    {
        unsafe
        {
            ProjectileBlackHole projectileBlackHole1 = this;
            if (this.suckedEnemies == null)
            {
                HashSet<Enemy> hashSet11 = this.suckedEnemies;
            }
            else
            {
                ProjectileBlackHole projectileBlackHole2;
                HashSet<Enemy>.Enumerator hashSet12 = this.suckedEnemies.GetEnumerator();
                HashSet<Enemy>.Enumerator hashSet13 = hashSet12;
                long num1 = 0;
                object obj10 = null;
                try
                {
                    while (true)
                    {
                        if (!(hashSet13.MoveNext()))
                        {
                            break;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (hashSet13.Current != null)
                        {
                            if (hashSet13.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (hashSet13.Current.enemyMovement == null)
                            {
                                throw new NullReferenceException();
                            }
                            (hashSet13.Current.enemyMovement).StopSuck();
                        }
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                    projectileBlackHole2 = projectileBlackHole1;
                }
                hashSet13.Dispose();
                projectileBlackHole2 = this;
                if (projectileBlackHole2.suckedEnemies == null)
                {
                    var obj12 = projectileBlackHole2.suckedEnemies;
                }
                else
                {
                    projectileBlackHole2.suckedEnemies.Clear();
                    return;
                }
            }
            throw new NullReferenceException();
            L_1804e5099:
            throw new NullReferenceException();
            L_1804e509f:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4E4B40 VA: 0x1804E4B40 Slot: 9
    public override void MyUpdate()
    {
        if ((this.moveTimer >= 1.0f) == true)
        {
            float real1 = this.moveTimer;
            return;
        }
        float real2 = this.moveTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = MyTime.deltaTime / this.moveTime + real2;
        this.moveTimer = real3;
        if ((real3 > 1.0f) != false)
        {
            this.moveTimer = 1.0f;
        }
        Transform transform1 = this.transform;
        float real4 = this.desiredPosition.z;
        float real5 = this.startPosition.x;
        float real6 = this.startPosition.y;
        float real7 = this.startPosition.z;
        float real8 = this.desiredPosition.x;
        float real9 = this.desiredPosition.y;
        float real10 = Easing.OutQuad(this.moveTimer);
        float real11 = (0f > real10) == true ? 0f : ((real10) > (1.0f)) == false ? real10 : 1.0f;
        if (transform1 != null)
        {
            goto L_1804e4f19;
        }
        L_1804e4f18:
        throw new NullReferenceException();
        L_1804e4f19:
        transform1.position = new Vector3 { x = (real8 - real5) * real11 + real5, y = (real9 - real6) * real11 + real6, z = (real4 - real7) * real11 + real7 };
        float real17 = MyTime.time;
        if (((real17) > (this.startFadeTime)) != false)
        {
            float real18 = (this.startScaleSize.x - Vector3.zero.x) * (this.startScaleSize.x - Vector3.zero.x);
            float real19 = (this.startScaleSize.y - Vector3.zero.y) * (this.startScaleSize.y - Vector3.zero.y) + real18;
            float real20 = (this.startScaleSize.z - Vector3.zero.z) * (this.startScaleSize.z - Vector3.zero.z);
            float real21 = real19 + (this.startScaleSize.z - Vector3.zero.z) * (this.startScaleSize.z - Vector3.zero.z);
            if (((9.9999994e-11f) > (real19 + real20)) != false)
            {
                float real22 = (this.startScaleSize.z - Vector3.zero.z) * (this.startScaleSize.z - Vector3.zero.z);
                float real23 = real19 + (this.startScaleSize.z - Vector3.zero.z) * (this.startScaleSize.z - Vector3.zero.z);
                float real24 = (this.startScaleSize.x - Vector3.zero.x) * (this.startScaleSize.x - Vector3.zero.x);
                Transform transform2 = this.transform;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform2.localScale;
                float real25 = vector31.x;
                float real26 = vector31.x;
                float real27 = vector31.y;
                float real28 = vector31.y;
                this.startScaleSize.x = real26;
                this.startScaleSize.y = real28;
                float real29 = vector31.z;
                this.startScaleSize.z = real29;
            }
            float real30 = this.expirationTime - this.startFadeTime;
            float real31 = (MyTime.time - this.startFadeTime) / (real30);
            float real32 = (0f > real31) == true ? 0.0f : ((real31) > (1.0f)) == false ? real31 : 1.0f;
            Transform transform3 = this.transform;
            float real33 = (0f > real32) == true ? 0.0f : ((real32) > (1.0f)) == false ? real32 : 1.0f;
            float real34 = (Vector3.zero.x - this.startScaleSize.x) * real33 + this.startScaleSize.x;
            float real35 = (Vector3.zero.y - this.startScaleSize.y) * real33 + this.startScaleSize.y;
            float real36 = (Vector3.zero.z - this.startScaleSize.z) * real33 + this.startScaleSize.z;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            float real40 = this.startScaleSize.y;
            float real41 = this.startScaleSize.z;
            float real42 = this.startScaleSize.x;
            float real43 = (Vector3.zero.x - this.startScaleSize.x) * real33 + this.startScaleSize.x;
            float real44 = (Vector3.zero.x - this.startScaleSize.x) * real33 + this.startScaleSize.x;
            float real45 = Vector3.zero.y;
            float real46 = Vector3.zero.z;
            transform3.localScale = new Vector3 { x = real43, y = real35, z = real36 };
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x4E0C40 VA: 0x1804E0C40
    public void OnDrawGizmosSelected()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.projectileRadius);
    }
    // RVA: 0x4E5760 VA: 0x1804E5760
    public ProjectileBlackHole() : base()
    {
        this.collisionCooldown = 0.3f;
        this.maxSize = 35.0f;
        this.moveTime = 2.0f;
        HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
        this.suckedEnemies = hashSet11;
    }
}
