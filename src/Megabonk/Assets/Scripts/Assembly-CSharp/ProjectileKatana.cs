using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4821

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ProjectileKatana : ProjectileBase
{
    public float testMultiplier; // 0x68
    // RVA: 0x4ED670 VA: 0x1804ED670 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            float real2;
            float real3;
            float real4;
            object obj14;
            Vector3 vector31 = transform1.position;
            if (this.weaponBase == null)
            {
                real2 = vector31.z;
                real3 = vector31.y;
                real4 = vector31.x;
                obj14 = this.weaponBase;
            }
            else
            {
                WeaponData weaponData1 = this.weaponBase.weaponData;
                if (weaponData1 == null)
                {
                    real2 = vector31.z;
                    real3 = vector31.y;
                    real4 = vector31.x;
                    obj14 = this.weaponBase;
                }
                else
                {
                    int num3;
                    bool flag1 = weaponData1.useVision;
                    float real8;
                    float real5;
                    if (1 != 0)
                    {
                        real5 = vector31.z;
                        float real6 = vector31.y;
                        float real7 = vector31.x;
                        real8 = vector31.x;
                    }
                    else
                    {
                        float real9 = vector31.z;
                        float real10 = vector31.y;
                        float real11 = vector31.x;
                        float real12 = vector31.x;
                        float real13 = vector31.y;
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                        real5 = real9;
                        real8 = real12;
                    }
                    Vector3 vector32 = vector31;
                    float real14 = real5;
                    Enemy enemy1 = EnemyTargeting.GetEnemy(vector31, real1 * 8.0f, projectileIndex, flag1, null);
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (enemy1 == null)
                    {
                        num3 = 0;
                        return unchecked((byte)(num3)) != 0;
                    }
                    if (enemy1 != null)
                    {
                        float real15 = enemy1.__field_meshRadius;
                        vector31 = UnityEngine.Random.insideUnitSphere;
                        float real16 = real15 * 0.5f * vector31.z;
                        float real17 = real15 * 0.5f * vector31.x;
                        float real18 = real15 * 0.5f * vector31.y;
                        float real19 = vector31.x;
                        float real20 = vector31.y;
                        float real21 = vector31.z;
                        Transform transform2 = this.transform;
                        CapsuleCollider capsuleCollider1 = enemy1.collider;
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 != null)
                        {
                            Transform transform3 = myPlayer1.transform;
                            if (transform3 != null)
                            {
                                vector31 = transform3.position;
                                if (capsuleCollider1 == null)
                                {
                                    real2 = vector31.z;
                                    real3 = vector31.y;
                                    real4 = vector31.x;
                                    float real22 = real16 + vector31.z;
                                    float real23 = real17 + vector31.x;
                                    float real24 = real18 + vector31.y;
                                }
                                else
                                {
                                    vector32.x = real17 + vector31.x;
                                    float real25 = real18 + vector31.y;
                                    real14 = real16 + vector31.z;
                                    float real26 = real16 + vector31.z;
                                    float real27 = real17 + vector31.x;
                                    float real28 = real18 + vector31.y;
                                    Vector3 vector33 = capsuleCollider1.ClosestPoint(new Vector3 { x = vector32.x, y = real25, z = real14 });
                                    if (transform2 == null)
                                    {
                                        float real29 = vector33.z;
                                        float real30 = vector33.y;
                                        float real31 = vector33.x;
                                    }
                                    else
                                    {
                                        real14 = vector33.z;
                                        float real32 = vector33.z;
                                        float real33 = vector33.y;
                                        float real34 = vector33.x;
                                        float real35 = vector33.x;
                                        float real36 = vector33.y;
                                        transform2.position = new Vector3 { x = real34, y = real33, z = real32 };
                                        if (this.weaponAttack == null)
                                        {
                                            WeaponAttack weaponAttack1 = this.weaponAttack;
                                        }
                                        else
                                        {
                                            this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
                                            num3 = 1;
                                            return unchecked((byte)(num3)) != 0;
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
    // RVA: 0x4ED340 VA: 0x1804ED340
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;
            if (enemy.IsDead()) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
        }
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
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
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
    // RVA: 0x4ED930 VA: 0x1804ED930
    public ProjectileKatana() : base()
    {
        this.testMultiplier = 1.0f;
    }
}
