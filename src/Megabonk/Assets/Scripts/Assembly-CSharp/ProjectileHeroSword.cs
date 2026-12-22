using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4820

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ProjectileHeroSword : ProjectileBase
{
    public GameObject movingProjectile; // 0x68
    [global::System.NonSerialized] public Vector3 movingProjectileDir; // 0x70
    [global::System.NonSerialized] public Vector3 hitboxPos; // 0x7c
    [global::System.NonSerialized] public Quaternion movingProjectileRotation; // 0x88
    [global::System.NonSerialized] public float movingProjectileDuration; // 0x98
    [global::System.NonSerialized] public float startTime; // 0x9c
    public Vector3 colliderOffset; // 0xa0
    public float testMultiplier; // 0xac
    [global::System.NonSerialized] public float forwardOffset; // 0xb0
    [global::System.NonSerialized] public float upOffset; // 0xb4
    [global::System.NonSerialized] public Vector3 posOffset; // 0xb8
    [global::System.NonSerialized] public float actualProjectileSpeed; // 0xc4
    [global::System.NonSerialized] public HashSet<Collider> hitEnemies; // 0xc8
    [global::System.NonSerialized] public Vector3 movingProjectilePosition; // 0xd0
    // RVA: 0x4ECA00 VA: 0x1804ECA00 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        object obj30;
        object obj34;
        float real9;
        float real10;
        float real15;
        float real16;
        float real17;
        float real27;
        float real28;
        float real29;
        float real40;
        float real41;
        float real47;
        float real48;
        float real49;
        float real70;
        float real71;
        float real72;
        float real73;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            goto L_1804ed268;
        }
        L_1804ed267:
        throw new NullReferenceException();
        L_1804ed268:
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        WeaponBase weaponBase1 = this.weaponBase;
        float real4 = vector31.x;
        float real5 = vector31.y;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real6 = WeaponUtility.GetWeaponRange(weaponBase1);
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        WeaponData weaponData1 = this.weaponBase.weaponData;
        if (weaponData1 == null)
        {
            throw new NullReferenceException();
        }
        bool flag1 = weaponData1.useVision;
        RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
        float real7 = real1;
        Enemy enemy1 = EnemyTargeting.GetEnemy(new Vector3 { x = real4, y = real5, z = real1 }, real6, projectileIndex, flag1, null);
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer1.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = myPlayer1.playerRenderer.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.forward;
        float real11;
        if (1 != 0)
        {
            real9 = vector31.z;
            real10 = vector31.y;
            real11 = vector31.x;
        }
        else
        {
            float real12 = vector31.z;
            float real13 = vector31.y;
            float real14 = vector31.x;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            real9 = real12;
            real10 = real13;
            real11 = real14;
        }
        if (!(enemy1 != null))
        {
            real15 = real9;
            real16 = real10;
            real17 = real11;
        }
        else
        {
            float real21;
            float real22;
            if (enemy1 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = enemy1.GetFeetPosition();
            float real23;
            if (1 != 0)
            {
                float real18 = vector31.z;
                float real19 = vector31.y;
                float real20 = vector31.x;
                real21 = vector31.x;
                real22 = vector31.y;
                real23 = vector31.z;
            }
            else
            {
                float real24 = vector31.z;
                float real25 = vector31.y;
                float real26 = vector31.x;
                real21 = real26;
                real22 = real25;
                real23 = real24;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = myPlayer2.GetFeetPosition();
            real27 = real21 - vector31.x;
            real28 = real22 - vector31.y;
            real29 = real23 - vector31.z;
            float real30 = real21 - vector31.x;
            float real31 = real22 - vector31.y;
            float real32 = real23 - vector31.z;
            float real33 = vector31.x;
            float real34 = vector31.y;
            float real35 = vector31.z;
            Vector3 vector32 = new Vector3 { x = real27, y = real28, z = real29 };
            vector31 = vector32.normalized;
            real15 = vector31.z;
            real16 = vector31.y;
            real17 = vector31.x;
        }
        MyPlayer myPlayer3 = MyPlayer.Instance;
        if (myPlayer3 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Transform transform3 = myPlayer3.playerRenderer.transform;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform3.up;
        real27 = real17;
        real28 = real16;
        real29 = real15;
        float real36 = vector31.y;
        float real37 = vector31.z;
        float real38 = vector31.x;
        vector31 = VectorExtensions.XZVector(new Vector3 { x = real17, y = real16, z = real15 });
        float real39 = Mathf.Epsilon;
        float real42;
        if ((real39 > real36 * real36 + real38 * real38 + real37 * real37) == true)
        {
            real40 = vector31.x;
            real41 = vector31.y;
            real42 = vector31.z;
        }
        else
        {
            float real43 = vector31.y * real36 + vector31.x * real38 + vector31.z * real37;
            float real44 = (vector31.y * real36 + vector31.x * real38 + vector31.z * real37) * real38 / (real36 * real36 + real38 * real38 + real37 * real37);
            float real45 = real43 * real36 / (real36 * real36 + real38 * real38 + real37 * real37);
            float real46 = real43 * real37 / (real36 * real36 + real38 * real38 + real37 * real37);
            real40 = vector31.x - (vector31.y * real36 + vector31.x * real38 + vector31.z * real37) * real38 / (real36 * real36 + real38 * real38 + real37 * real37);
            real41 = vector31.y - real43 * real36 / (real36 * real36 + real38 * real38 + real37 * real37);
            real42 = vector31.z - real43 * real37 / (real36 * real36 + real38 * real38 + real37 * real37);
        }
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        WeaponData weaponData2 = this.weaponBase.weaponData;
        if (weaponData2 == null)
        {
            throw new NullReferenceException();
        }
        float real53;
        WeaponBase obj42;
        if (1 != 0)
        {
            float real50 = vector31.z;
            float real51 = vector31.y;
            float real52 = vector31.x;
            WeaponBase weaponBase2 = this.weaponBase;
            obj42 = this.weaponBase;
            real53 = this.weaponBase.weaponData.spawnOffset.z;
        }
        else
        {
            float real54 = vector31.z;
            float real55 = vector31.y;
            float real56 = vector31.x;
            WeaponBase weaponBase3 = this.weaponBase;
            float real57 = this.weaponBase.weaponData.spawnOffset.z;
            obj42 = weaponBase3;
            real53 = real57;
        }
        float real58 = WeaponUtility.GetAttackSizeMultiplier(obj42);
        this.forwardOffset = real58 * real53;
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        WeaponData weaponData3 = this.weaponBase.weaponData;
        if (weaponData3 == null)
        {
            throw new NullReferenceException();
        }
        float real59 = this.weaponBase.weaponData.spawnOffset.y;
        float real60 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + real40 * (real58 * real53);
        float real61 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + real41 * (real58 * real53);
        float real62 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + real42 * (real58 * real53);
        this.posOffset.x = real60;
        this.posOffset.y = real61;
        this.posOffset.z = real62;
        Transform transform4 = this.transform;
        MyPlayer myPlayer4 = MyPlayer.Instance;
        if (myPlayer4 == null)
        {
            throw new NullReferenceException();
        }
        Transform transform5 = myPlayer4.transform;
        if (transform5 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform5.position;
        float real63 = this.posOffset.x + vector31.x;
        float real64 = this.posOffset.y + vector31.y;
        float real65 = this.posOffset.z + vector31.z;
        if (transform4 == null)
        {
            throw new NullReferenceException();
        }
        real27 = real63;
        real28 = real64;
        real29 = real65;
        float real66 = vector31.z;
        float real67 = vector31.y;
        float real68 = vector31.x;
        transform4.position = new Vector3 { x = real63, y = real64, z = real65 };
        Transform transform6 = this.transform;
        real27 = real38;
        real28 = real36;
        real29 = real37;
        real7 = real42;
        Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real40, y = real41, z = real42 }, new Vector3 { x = real38, y = real36, z = real37 });
        if (transform6 == null)
        {
            throw new NullReferenceException();
        }
        float real74 = quaternion1.w;
        float real75 = quaternion1.z;
        float real76 = quaternion1.y;
        float real77 = quaternion1.x;
        float real78 = quaternion1.x;
        float real79 = quaternion1.y;
        float real80 = quaternion1.z;
        float real81 = quaternion1.w;
        transform6.rotation = new Quaternion { x = real77, y = real76, z = real75, w = real74 };
        if (this.movingProjectile == null)
        {
            throw new NullReferenceException();
        }
        Transform transform7 = this.movingProjectile.transform;
        Transform transform8 = this.transform;
        if (transform8 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector33 = transform8.position;
        if (transform7 == null)
        {
            throw new NullReferenceException();
        }
        real7 = vector33.z;
        float real85 = vector33.z;
        float real86 = vector33.y;
        float real87 = vector33.x;
        float real88 = vector33.x;
        float real89 = vector33.y;
        transform7.position = new Vector3 { x = real87, y = real86, z = real85 };
        if (this.movingProjectile == null)
        {
            throw new NullReferenceException();
        }
        Transform transform9 = this.movingProjectile.transform;
        Transform transform10 = this.transform;
        if (transform10 == null)
        {
            throw new NullReferenceException();
        }
        quaternion1 = transform10.rotation;
        if (transform9 == null)
        {
            throw new NullReferenceException();
        }
        float real90 = quaternion1.w;
        float real91 = quaternion1.z;
        float real92 = quaternion1.y;
        float real93 = quaternion1.x;
        float real94 = quaternion1.x;
        float real95 = quaternion1.y;
        float real96 = quaternion1.z;
        float real97 = quaternion1.w;
        transform9.rotation = new Quaternion { x = real93, y = real92, z = real91, w = real90 };
        if (this.movingProjectile == null)
        {
            throw new NullReferenceException();
        }
        Transform transform11 = this.movingProjectile.transform;
        if (transform11 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform11.position;
        float real98 = vector31.x;
        float real99 = vector31.x;
        float real100 = vector31.y;
        float real101 = vector31.y;
        this.movingProjectilePosition.x = real99;
        this.movingProjectilePosition.y = real101;
        float real102 = vector31.z;
        this.movingProjectilePosition.z = real102;
        this.movingProjectileDir.x = real40;
        this.movingProjectileDir.y = real41;
        this.movingProjectileDir.z = real42;
        if (this.movingProjectile == null)
        {
            throw new NullReferenceException();
        }
        Transform transform12 = this.movingProjectile.transform;
        if (transform12 == null)
        {
            throw new NullReferenceException();
        }
        quaternion1 = transform12.rotation;
        this.movingProjectileRotation = quaternion1;
        float real103 = quaternion1.x;
        float real104 = quaternion1.y;
        float real105 = quaternion1.z;
        float real106 = quaternion1.w;
        Transform transform13 = this.transform;
        if (transform13 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform13.position;
        float real107 = vector31.x;
        float real108 = vector31.x;
        float real109 = vector31.y;
        float real110 = vector31.y;
        this.hitboxPos.x = real108;
        this.hitboxPos.y = real110;
        float real111 = vector31.z;
        this.hitboxPos.z = real111;
        float real112 = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        float real113 = ((real112 - 1.0f) * 0.5f + 1.0f) * this.projectileSpeed;
        this.actualProjectileSpeed = real113;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.startTime = MyTime.time;
        if (this.hitEnemies == null)
        {
            throw new NullReferenceException();
        }
        this.hitEnemies.Clear();
        if (this.weaponAttack == null)
        {
            throw new NullReferenceException();
        }
        this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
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
    // RVA: 0x4EC370 VA: 0x1804EC370 Slot: 8
    public override void MyFixedUpdate()
    {
        if (MyTime.time > this.startTime + this.movingProjectileDuration) return;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.hitboxPos, this.projectileRadius, out colliders);
        float damageMultiplier = 0.5f;
        for (int i = 0; i < count; i++)
        {
            this.CheckColliderCustom(colliders[i], damageMultiplier);
        }

        Vector3 dir = this.movingProjectileDir.normalized;
        int hitCount = Physics.SphereCastNonAlloc(this.hitboxPos, this.projectileRadius, dir, ProjectileBase.raycastBuffer,
            MyTime.fixedDeltaTime * this.actualProjectileSpeed, (int)GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = ProjectileBase.raycastBuffer[i].collider;
            if (collider != null) this.CheckColliderCustom(collider, damageMultiplier);
        }

        this.hitboxPos = this.hitboxPos + this.movingProjectileDir * (MyTime.fixedDeltaTime * this.actualProjectileSpeed);
    }
    // RVA: 0x4EC7B0 VA: 0x1804EC7B0 Slot: 9
    public override void MyUpdate()
    {
        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.movingProjectilePosition = this.movingProjectilePosition + this.movingProjectileDir * (this.actualProjectileSpeed * MyTime.deltaTime);
        this.movingProjectile.transform.position = this.movingProjectilePosition;
        this.movingProjectile.transform.rotation = this.movingProjectileRotation;
    }
    // RVA: 0x4EC0D0 VA: 0x1804EC0D0
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        unsafe
        {
            UnityEngine.Collider[] num1 = default;
            float real1 = this.colliderOffset.x;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.right;
                float real2 = real1 * vector31.z;
                float real3 = real1 * vector31.x;
                float real4 = real1 * vector31.y;
                float real5 = this.colliderOffset.y;
                float real6 = vector31.x;
                float real7 = vector31.y;
                float real8 = vector31.z;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.up;
                    float real9 = real5 * vector31.x + real3;
                    float real10 = real5 * vector31.y + real4;
                    float real11 = this.colliderOffset.z;
                    float real12 = real5 * vector31.z + real2;
                    float real13 = vector31.x;
                    float real14 = vector31.y;
                    float real15 = vector31.z;
                    Transform transform3 = this.transform;
                    if (transform3 != null)
                    {
                        vector31 = transform3.forward;
                        float real16 = vector31.z;
                        float real17 = vector31.y;
                        float real18 = vector31.x;
                        float real19 = real11 * vector31.x + real9;
                        float real20 = real11 * vector31.z + real12;
                        float real21 = real11 * vector31.y + real10;
                        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                        float real22 = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
                        Transform transform4 = this.transform;
                        if (transform4 != null)
                        {
                            float real26;
                            float real27;
                            vector31 = transform4.position;
                            float real28;
                            if (1 != 0)
                            {
                                float real23 = vector31.z;
                                float real24 = vector31.y;
                                float real25 = vector31.x;
                                real26 = real19 * real22 + vector31.x;
                                real27 = real20 * real22 + vector31.z;
                                real28 = real21 * real22 + vector31.y;
                            }
                            else
                            {
                                float real29 = vector31.z;
                                float real30 = vector31.y;
                                float real31 = vector31.x;
                                float real32 = real19 * real22 + vector31.x;
                                float real33 = real20 * real22 + vector31.z;
                                float real34 = real21 * real22 + vector31.y;
                                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                real26 = real32;
                                real27 = real33;
                                real28 = real34;
                            }
                            int num3 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real26, y = real28, z = real27 }, radius, out num1);
                            if (num3 <= 0)
                            {
                                return;
                            }
                            int num4 = 0;
                            int num5 = num3;
                            float real36 = 1.0f;
                            while (num1 != null)
                            {
                                int num6 = num1.Length;
                                if (unchecked((uint)(num4)) >= unchecked((uint)(num6)))
                                {
                                    throw new IndexOutOfRangeException();
                                }
                                this.CheckColliderCustom(num1[num4], real36);
                                if (!(num4 + 1 < num5))
                                {
                                    return;
                                }
                                num4 += 1;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_1804ec367:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x4EBD60 VA: 0x1804EBD60
    public void CheckColliderCustom(Collider collider, float damageMultiplier)
    {
        if (collider == null) return;
        if (this.hitEnemies.Contains(collider)) return;

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return;
        this.hitEnemies.Add(collider);

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        if (damageContainer != null)
        {
            damageContainer.damage = damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPointOnBounds(this.transform.position), this.movingProjectileDir, true, true);
        }
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x4ED270 VA: 0x1804ED270
    public ProjectileHeroSword() : base()
    {
        this.movingProjectileDuration = 0.3f;
        this.colliderOffset.x = default;
        this.colliderOffset.y = default;
        this.colliderOffset.z = 0.5f;
        this.testMultiplier = 1.0f;
        HashSet<Collider> hashSet11 = new HashSet<Collider>();
        this.hitEnemies = hashSet11;
    }
}
