using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4818

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileExploding : ProjectileBasic
{
    public float explosionRadius; // 0x70
    [global::System.NonSerialized] public float fxCooldown; // 0x74
    public GameObject explosionEffect; // 0x78
    [global::System.NonSerialized] public bool exploded; // 0x80
    // RVA: 0x4EB660 VA: 0x1804EB660 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.currentTarget = null;
        this.exploded = false;

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
        if (!(this.direction.sqrMagnitude < 1e-10f))
        {
            this.transform.rotation = Quaternion.LookRotation(this.direction);
        }
        this.transform.position = this.transform.position + this.transform.forward * this.weaponBase.weaponData.spawnOffset.z;
        return true;
    }
    // RVA: 0x4EAD40 VA: 0x1804EAD40 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        object obj8;
        int num3;
        if (collider != null)
        {
            goto L_1804eb0f6;
        }
        L_1804eb0f5:
        throw new NullReferenceException();
        L_1804eb0f6:
        GameObject gameObject1 = collider.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = gameObject1.layer;
        if (GameManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        int num2 = ((int)(GameManager.Instance.whatIsProjectileRaycast));
        if (((num2) & (1 << unchecked((int)(num1)))) != 0)
        {
            if (!(this.exploded))
            {
                this.exploded = true;
                this.Hitscan(collider);
                this.ProjectileDone();
                RuntimeHelpers.RunClassConstructor(typeof(FxUtility).TypeHandle);
                if (this.weaponBase == null)
                {
                    throw new NullReferenceException();
                }
                WeaponData weaponData1 = this.weaponBase.weaponData;
                if (weaponData1 == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<EWeapon, float> dictionary21 = FxUtility.weaponCooldowns;
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                if (!((bool)(dictionary21.ContainsKey(weaponData1.eWeapon))))
                {
                    if (this.weaponBase == null)
                    {
                        throw new NullReferenceException();
                    }
                    WeaponData weaponData2 = this.weaponBase.weaponData;
                    if (weaponData2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Dictionary<EWeapon, float> dictionary22 = FxUtility.weaponCooldowns;
                    if (dictionary22 == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary22.Add(weaponData2.eWeapon, 0f);
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                if (this.weaponBase == null)
                {
                    throw new NullReferenceException();
                }
                WeaponData weaponData3 = this.weaponBase.weaponData;
                if (weaponData3 == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<EWeapon, float> dictionary23 = FxUtility.weaponCooldowns;
                if (dictionary23 == null)
                {
                    throw new NullReferenceException();
                }
                float real2 = dictionary23[weaponData3.eWeapon];
                if (((real1) > (real2)) != false)
                {
                    if (this.weaponBase == null)
                    {
                        throw new NullReferenceException();
                    }
                    WeaponData weaponData4 = this.weaponBase.weaponData;
                    if (weaponData4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Dictionary<EWeapon, float> dictionary24 = FxUtility.weaponCooldowns;
                    EWeapon eWeapon1 = weaponData4.eWeapon;
                    if (dictionary24 == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary24[eWeapon1] = MyTime.time + this.fxCooldown;
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    if (this.weaponBase == null)
                    {
                        throw new NullReferenceException();
                    }
                    WeaponData weaponData5 = this.weaponBase.weaponData;
                    if (weaponData5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject2 = poolManager1.GetProjectileDoneFx(weaponData5.eWeapon, this.explosionEffect);
                    if (gameObject2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform1 = gameObject2.transform;
                    Transform transform2 = this.transform;
                    if (transform2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = transform2.position;
                    if (transform1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real6 = vector31.z;
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    float real10 = vector31.x;
                    float real11 = vector31.y;
                    transform1.position = new Vector3 { x = real9, y = real8, z = real7 };
                }
                num3 = 1;
                return unchecked((byte)(num3)) != 0;
            }
        }
        num3 = 0;
        return unchecked((byte)(num3)) != 0;
    }
    // RVA: 0x4EB100 VA: 0x1804EB100
    public void Hitscan(Collider collider)
    {
        float radius = this.explosionRadius * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);

        Enemy lastEnemy = null;
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Enemy hitEnemy;
            lastEnemy = EnemyManager.Instance.GetEnemy(collider, out hitEnemy) ? hitEnemy : null;
        }

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        if (count <= 0) return;

        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            float damageMultiplier = lastEnemy == null ? 1f : (lastEnemy != enemy ? 0.75f : 1f);
            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            damageContainer.damage = damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction, true, first);
            first = false;
        }
    }
    // RVA: 0x4EBA10 VA: 0x1804EBA10
    public ProjectileExploding() : base()
    {
        this.explosionRadius = 5.0f;
        this.fxCooldown = 0.06f;
    }
}
