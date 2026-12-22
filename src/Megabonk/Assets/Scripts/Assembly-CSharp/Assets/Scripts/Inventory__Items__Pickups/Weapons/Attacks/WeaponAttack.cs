using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5570

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{

    public partial class WeaponAttack : MonoBehaviour
    {
        public GameObject prefabProjectile; // 0x20
        public GameObject prefabMuzzle; // 0x28
        public GameObject prefabHit; // 0x30
        public WeaponBase weaponBase; // 0x38
        [global::System.NonSerialized] public MyPlayer player; // 0x40
        [global::System.NonSerialized] public bool attackDone; // 0x48
        public float projectileSizeMultiplier; // 0x4c
        public Action A_SpawnedProjectile; // 0x50
        public static Action<ProjectileBase> A_SpawnedProjectileSuccessfully; // static @0x0
        [global::System.NonSerialized] public float expirationTime; // 0x58
        [global::System.NonSerialized] public bool isAttacking; // 0x5c
        [global::System.NonSerialized] public int maxNumProjectilesWithoutInterval; // 0x60
        [global::System.NonSerialized] public float timer; // 0x64
        [global::System.NonSerialized] public int attackQuantity; // 0x68
        [global::System.NonSerialized] public int attackQuantityCurrent; // 0x6c
        [global::System.NonSerialized] public float burstInterval; // 0x70
        public static WaitForEndOfFrame waitEndOfFrame; // static @0x8
        [global::System.NonSerialized] public EnemyScanContainer lastCheckSphere; // 0x78
        [global::System.NonSerialized] public EnemyScanContainer reuseContainer; // 0x80
        public bool lastWasSkip; // 0x88
        [global::System.NonSerialized] public float muzzleCooldown; // 0x8c
        [global::System.NonSerialized] public AttackMuzzle muzzle; // 0x90
        // RVA: 0x4505F0 VA: 0x1804505F0
        public void SetAttack(WeaponBase weaponBase, MyPlayer player)
        {
            this.attackDone = false;
            this.weaponBase = weaponBase;
            this.player = player;
            this.isAttacking = true;
            this.attackQuantityCurrent = 0;
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
            this.attackQuantity = num1;
            float real1 = WeaponUtility.GetBurstInterval(this.weaponBase);
            this.burstInterval = real1;
            this.timer = real1;
            AttackMuzzle attackMuzzle1 = this.muzzle;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(attackMuzzle1 != null))
            {
                return;
            }
            if (this.muzzle == null)
            {
                throw new NullReferenceException();
            }
            int num2 = this.attackQuantity;
            this.muzzle.Set(num2, this.burstInterval);
        }
        // RVA: 0x450C30 VA: 0x180450C30
        public void StartAttackNoCoroutine()
        {
            this.isAttacking = true;
            this.attackQuantityCurrent = 0;
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
            this.attackQuantity = num1;
            float real1 = WeaponUtility.GetBurstInterval(this.weaponBase);
            this.burstInterval = real1;
            this.timer = real1;
            AttackMuzzle attackMuzzle1 = this.muzzle;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(attackMuzzle1 != null))
            {
                return;
            }
            if (this.muzzle == null)
            {
                throw new NullReferenceException();
            }
            int num2 = this.attackQuantity;
            this.muzzle.Set(num2, this.burstInterval);
        }
        // RVA: 0x450150 VA: 0x180450150
        public void FixedUpdate()
        {
            if (!(this.isAttacking))
            {
                return;
            }
            int num1 = this.attackQuantity;
            if (this.attackQuantityCurrent >= num1)
            {
                return;
            }
            float real1 = this.timer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real2 = real1 + MyTime.fixedDeltaTime;
            this.timer = real2;
            if ((0f >= this.burstInterval) == true)
            {
                int num2 = this.attackQuantity;
                if (!(this.attackQuantityCurrent >= num2))
                {
                    while (true)
                    {
                        int num3 = this.maxNumProjectilesWithoutInterval;
                        if (this.attackQuantityCurrent >= num3)
                        {
                            break;
                        }
                        int num4 = this.attackQuantityCurrent;
                        this.SpawnProjectile(num4);
                        int num5 = this.attackQuantityCurrent;
                        this.attackQuantityCurrent = num5 + 1;
                        if (!(num5 + 1 < this.attackQuantity))
                        {
                            break;
                        }
                    }
                }
            }
            else
            {
                if (((real2) >= (this.burstInterval)) != false)
                {
                    int num6 = this.attackQuantityCurrent;
                    this.timer = 0.0f;
                    this.SpawnProjectile(num6);
                    this.attackQuantityCurrent += 1;
                }
                int num7 = this.attackQuantity;
                if (!(this.attackQuantityCurrent >= num7))
                {
                    return;
                }
            }
            this.StopAttackNoCoroutine();
        }
        // RVA: 0x450150 VA: 0x180450150
        public void FixedUpdateAttack()
        {
            if (!(this.isAttacking))
            {
                return;
            }
            int num1 = this.attackQuantity;
            if (this.attackQuantityCurrent >= num1)
            {
                return;
            }
            float real1 = this.timer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real2 = real1 + MyTime.fixedDeltaTime;
            this.timer = real2;
            if ((0f >= this.burstInterval) == true)
            {
                int num2 = this.attackQuantity;
                if (!(this.attackQuantityCurrent >= num2))
                {
                    while (true)
                    {
                        int num3 = this.maxNumProjectilesWithoutInterval;
                        if (this.attackQuantityCurrent >= num3)
                        {
                            break;
                        }
                        int num4 = this.attackQuantityCurrent;
                        this.SpawnProjectile(num4);
                        int num5 = this.attackQuantityCurrent;
                        this.attackQuantityCurrent = num5 + 1;
                        if (!(num5 + 1 < this.attackQuantity))
                        {
                            break;
                        }
                    }
                }
            }
            else
            {
                if (((real2) >= (this.burstInterval)) != false)
                {
                    int num6 = this.attackQuantityCurrent;
                    this.timer = 0.0f;
                    this.SpawnProjectile(num6);
                    this.attackQuantityCurrent += 1;
                }
                int num7 = this.attackQuantity;
                if (!(this.attackQuantityCurrent >= num7))
                {
                    return;
                }
            }
            this.StopAttackNoCoroutine();
        }
        // RVA: 0x450D80 VA: 0x180450D80
        public void StopAttackNoCoroutine()
        {
            this.isAttacking = false;
            this.attackDone = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            WeaponBase weaponBase1 = this.weaponBase;
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real2 = WeaponUtility.GetDuration(weaponBase1);
            this.expirationTime = real2 + real1 + 0.5f;
        }
        // RVA: 0x450D10 VA: 0x180450D10
        public IEnumerator StartAttack()
        {
            WeaponAttack._StartAttack_d__22 obj3 = (global::Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks.WeaponAttack._StartAttack_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks.WeaponAttack._StartAttack_d__22));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4506F0 VA: 0x1804506F0 Slot: 4
        public virtual void SpawnProjectile(int projectileIndex)
        {
            float weaponRange = WeaponUtility.GetWeaponRange(this.weaponBase);
            if (this.weaponBase.weaponData.onlySpawnWhenCloseEnemies)
            {
                this.reuseContainer.Set(this.transform.position, MyTime.time, weaponRange);
                if (!this.reuseContainer.IsEqual(this.lastCheckSphere))
                {
                    this.lastCheckSphere.Set(this.reuseContainer.position, this.reuseContainer.time, this.reuseContainer.range);
                    int enemiesInRadius = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, weaponRange, out Collider[] _);
                    this.lastWasSkip = enemiesInRadius == 0;
                    if (enemiesInRadius == 0)
                    {
                        return;
                    }
                }
                else if (this.lastWasSkip)
                {
                    return;
                }
            }

            ProjectileBase projectile = PoolManager.Instance.GetProjectile(this);
            if (projectile == null)
            {
                return;
            }

            projectile.gameObject.SetActive(true);
            Vector3 prefabScale = this.prefabProjectile.transform.localScale;
            float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.projectileSizeMultiplier - this.projectileSizeMultiplier + 1f;
            projectile.transform.localScale = prefabScale * sizeMultiplier;
            projectile.transform.rotation = this.player.playerMovement.orientation.rotation;
            projectile.transform.position = this.player.transform.position + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;

            projectile.Set(this.weaponBase, this, projectileIndex);
            this.A_SpawnedProjectile?.Invoke();
        }
        // RVA: 0x4503A0 VA: 0x1804503A0
        public float GetSize()
        {
            WeaponBase weaponBase1 = this.weaponBase;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
            return real1 * this.projectileSizeMultiplier - this.projectileSizeMultiplier + 1.0f;
        }
        // RVA: 0x450410 VA: 0x180450410
        public void ProjectileDone(ProjectileBase projectile)
        {
            if (projectile != null)
            {
                GameObject gameObject1 = projectile.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    GameObject gameObject2 = projectile.gameObject;
                    if (poolManager1 != null)
                    {
                        poolManager1.ReturnProjectile(this, gameObject2); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4504D0 VA: 0x1804504D0
        public void ProjectileHit(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, bool useSfx)
        {
            unsafe
            {
                object obj2;
                GameObject gameObject1 = this.prefabHit;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 == null)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (this.weaponBase == null)
                {
                    obj2 = this.weaponBase;
                }
                else
                {
                    WeaponData weaponData1 = this.weaponBase.weaponData;
                    if (weaponData1 == null)
                    {
                        obj2 = this.weaponBase;
                    }
                    else if (EffectManager.Instance == null)
                    {
                        obj2 = EffectManager.Instance;
                    }
                    else
                    {
                        float real1 = moveDir.z;
                        float real2 = hitPos.z;
                        GameObject gameObject2 = this.prefabHit;
                        var obj5 = moveDir.x;
                        var obj6 = hitPos.x;
                        EWeapon eWeapon1 = weaponData1.eWeapon;
                        float real3 = moveDir.x;
                        float real4 = moveDir.y;
                        float real5 = hitPos.x;
                        float real6 = hitPos.y;
                        float real7 = moveDir.x;
                        float real8 = moveDir.y;
                        float real9 = hitPos.x;
                        float real10 = hitPos.y;
                        (EffectManager.Instance).EnemyHitEffect(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 }, hitEnemy, eWeapon1, gameObject2, useSfx);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x450E40 VA: 0x180450E40
        public void SuccessfullySpawnedProjectile(ProjectileBase projectile)
        {
            unsafe
            {
                GameObject gameObject1 = this.prefabMuzzle;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 != null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(FxUtility).TypeHandle);
                    if (this.weaponBase != null)
                    {
                        goto L_1804513ec;
                    }
                    var obj12 = this.weaponBase;
                    L_1804513eb:
                    throw new NullReferenceException();
                    L_1804513ec:
                    WeaponData weaponData1 = this.weaponBase.weaponData;
                    if (weaponData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Dictionary<EWeapon, float> dictionary21 = FxUtility.muzzleCooldowns;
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
                        Dictionary<EWeapon, float> dictionary22 = FxUtility.muzzleCooldowns;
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
                    Dictionary<EWeapon, float> dictionary23 = FxUtility.muzzleCooldowns;
                    if (dictionary23 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real2 = dictionary23[weaponData3.eWeapon];
                    if (((real1) >= (real2)) != false)
                    {
                        float real6;
                        if (this.weaponBase == null)
                        {
                            throw new NullReferenceException();
                        }
                        WeaponData weaponData4 = this.weaponBase.weaponData;
                        if (weaponData4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        EWeapon eWeapon1 = weaponData4.eWeapon;
                        Dictionary<EWeapon, float> dictionary24 = FxUtility.muzzleCooldowns;
                        if (dictionary24 == null)
                        {
                            throw new NullReferenceException();
                        }
                        dictionary24[eWeapon1] = MyTime.time + this.muzzleCooldown;
                        AttackMuzzle attackMuzzle1 = this.muzzle;
                        if (attackMuzzle1 != null)
                        {
                            float real3;
                            float real4;
                            float real5;
                            if (this.muzzle == null)
                            {
                                throw new NullReferenceException();
                            }
                            GameObject gameObject2 = this.muzzle.gameObject;
                            if (gameObject2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (!(gameObject2.activeSelf))
                            {
                                if (this.muzzle == null)
                                {
                                    throw new NullReferenceException();
                                }
                                GameObject gameObject3 = this.muzzle.gameObject;
                                if (gameObject3 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                gameObject3.SetActive(true);
                            }
                            if (this.muzzle == null)
                            {
                                throw new NullReferenceException();
                            }
                            Transform transform1 = this.muzzle.transform;
                            if (projectile == null)
                            {
                                throw new NullReferenceException();
                            }
                            Transform transform2 = projectile.transform;
                            if (transform2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Vector3 vector31 = transform2.position;
                            if (transform1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            real6 = vector31.z;
                            float real7 = vector31.z;
                            float real8 = vector31.y;
                            float real9 = vector31.x;
                            float real10 = vector31.x;
                            float real11 = vector31.y;
                            transform1.position = new Vector3 { x = real9, y = real8, z = real7 };
                            if (this.muzzle == null)
                            {
                                throw new NullReferenceException();
                            }
                            Transform transform3 = this.muzzle.transform;
                            Transform transform4 = projectile.transform;
                            if (transform4 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Quaternion quaternion1 = transform4.rotation;
                            if (transform3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            float real13 = quaternion1.x;
                            float real14 = quaternion1.y;
                            float real15 = quaternion1.z;
                            float real16 = quaternion1.w;
                            float real17 = quaternion1.x;
                            float real18 = quaternion1.y;
                            float real19 = quaternion1.z;
                            float real20 = quaternion1.w;
                            transform3.rotation = new Quaternion { x = real13, y = real14, z = real15, w = real16 };
                        }
                        else
                        {
                            if (projectile == null)
                            {
                                throw new NullReferenceException();
                            }
                            GameObject gameObject4 = this.prefabMuzzle;
                            Transform transform5 = projectile.transform;
                            if (transform5 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Vector3 vector32 = transform5.position;
                            float real21 = vector32.z;
                            float real22 = vector32.x;
                            float real23 = vector32.y;
                            float real24 = vector32.x;
                            float real25 = vector32.y;
                            Transform transform6 = projectile.transform;
                            if (transform6 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Quaternion quaternion2 = transform6.rotation;
                            float real26 = quaternion2.w;
                            float real27 = quaternion2.z;
                            float real28 = quaternion2.y;
                            float real29 = quaternion2.x;
                            float real30 = quaternion2.x;
                            float real31 = quaternion2.y;
                            float real32 = quaternion2.z;
                            float real33 = quaternion2.w;
                            real6 = real21;
                            GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(gameObject4, new Vector3 { x = real22, y = real23, z = real21 }, new Quaternion { x = real30, y = real31, z = real32, w = real33 });
                            if (gameObject5 == null)
                            {
                                throw new NullReferenceException();
                            }
                            AttackMuzzle attackMuzzle2 = gameObject5.GetComponent<AttackMuzzle>();
                            this.muzzle = attackMuzzle2;
                            WeaponBase weaponBase1 = this.weaponBase;
                            AttackMuzzle attackMuzzle3 = this.muzzle;
                            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                            int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
                            float real34 = WeaponUtility.GetBurstInterval(this.weaponBase);
                            if (attackMuzzle3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            attackMuzzle3.Set(num1, real34);
                        }
                        if (this.muzzle == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.muzzle.Play();
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(WeaponAttack).TypeHandle);
                Action<ProjectileBase> action11 = WeaponAttack.A_SpawnedProjectileSuccessfully;
                if (action11 != null)
                {
                    action11.Invoke(projectile);
                }
                return;
            }
        }
        // RVA: 0x451400 VA: 0x180451400
        public void Update()
        {
            if (!this.attackDone)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.expirationTime)) == false)
            {
                return;
            }
            AttackMuzzle attackMuzzle1 = this.muzzle;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(attackMuzzle1 != null))
            {
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        poolManager1.ReturnAttack(this); return;
                    }
                }
            }
            else if (this.muzzle == null)
            {
                var obj6 = this.muzzle;
            }
            else
            {
                GameObject gameObject2 = this.muzzle.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(false);
                    GameObject gameObject3 = this.gameObject;
                    if (gameObject3 != null)
                    {
                        gameObject3.SetActive(false);
                        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                        PoolManager poolManager2 = PoolManager.Instance;
                        if (poolManager2 != null)
                        {
                            poolManager2.ReturnAttack(this); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x450060 VA: 0x180450060
        public void AttackTimeout()
        {
            AttackMuzzle attackMuzzle1 = this.muzzle;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(attackMuzzle1 != null))
            {
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        poolManager1.ReturnAttack(this); return;
                    }
                }
            }
            else if (this.muzzle == null)
            {
                var obj6 = this.muzzle;
            }
            else
            {
                GameObject gameObject2 = this.muzzle.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(false);
                    GameObject gameObject3 = this.gameObject;
                    if (gameObject3 != null)
                    {
                        gameObject3.SetActive(false);
                        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                        PoolManager poolManager2 = PoolManager.Instance;
                        if (poolManager2 != null)
                        {
                            poolManager2.ReturnAttack(this); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x450250 VA: 0x180450250
        public Vector3 GetProjectilePosition()
        {
            Vector3 __ret = default;
            if (this.player == null)
            {
                MyPlayer myPlayer1 = this.player;
            }
            else
            {
                Transform transform1 = this.player.transform;
                if (transform1 != null)
                {
                    float real1;
                    float real2;
                    float real3;
                    object obj12;
                    Vector3 vector31 = transform1.position;
                    if (this.weaponBase == null)
                    {
                        real1 = vector31.z;
                        real2 = vector31.y;
                        real3 = vector31.x;
                        obj12 = this.weaponBase;
                    }
                    else
                    {
                        WeaponData weaponData1 = this.weaponBase.weaponData;
                        if (weaponData1 == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                            obj12 = this.weaponBase;
                        }
                        else
                        {
                            float real4 = this.weaponBase.weaponData.spawnOffset.y;
                            float real5 = vector31.x;
                            float real6 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + vector31.x;
                            __ret.x = real6;
                            float real7 = vector31.y;
                            float real8 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + vector31.z;
                            float real9 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + vector31.y;
                            __ret.y = real9;
                            float real10 = vector31.z;
                            __ret.z = real8;
                            return __ret;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x450350 VA: 0x180450350
        public Quaternion GetProjectileRotation()
        {
            if (this.player == null)
            {
                var obj1 = this.player;
            }
            else
            {
                PlayerMovement playerMovement1 = this.player.playerMovement;
                if (playerMovement1 != null)
                {
                    if (playerMovement1.orientation == null)
                    {
                        var obj3 = playerMovement1.orientation;
                    }
                    else
                    {
                        Quaternion quaternion1 = playerMovement1.orientation.rotation;
                        return quaternion1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4515D0 VA: 0x1804515D0
        public WeaponAttack() : base()
        {
            this.projectileSizeMultiplier = 1.0f;
            this.maxNumProjectilesWithoutInterval = 80;
            float real1 = Vector3.zero.z;
            Vector3 vector31 = Vector3.zero;
            float real3 = vector31.x;
            float real4 = vector31.y;
            EnemyScanContainer enemyScanContainer1 = new EnemyScanContainer(new Vector3 { x = real3, y = real4, z = real1 }, -1.0f, -1.0f);
            this.lastCheckSphere = enemyScanContainer1;
            float real5 = Vector3.zero.z;
            Vector3 vector32 = Vector3.zero;
            float real6 = vector32.x;
            float real7 = vector32.y;
            EnemyScanContainer enemyScanContainer2 = new EnemyScanContainer(new Vector3 { x = real6, y = real7, z = real5 }, -1.0f, -1.0f);
            this.reuseContainer = enemyScanContainer2;
            this.muzzleCooldown = 0.1f;
            {} return;
        }
        // RVA: 0x451550 VA: 0x180451550
        static WeaponAttack() { WeaponAttack.waitEndOfFrame = new WaitForEndOfFrame(); }

        // iterator state machine for StartAttack (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _StartAttack_d__22 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public WeaponAttack __4__this; // 0x20
            public float _timer_5__2; // 0x28
            public int _quantity_5__3; // 0x2c
            public float _burstInterval_5__4; // 0x30
            public int _i_5__5; // 0x34
            object IEnumerator<object>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public _StartAttack_d__22(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x44EB60 VA: 0x18044EB60 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int num1 = this.__1__state;
                if (num1 == 0)
                {
                    goto L_18044ee07;
                }
                if (num1 == 1)
                {
                    goto L_18044ee09;
                }
                int num2 = num1;
                WeaponAttack weaponAttack1 = this.__4__this;
                goto L_18044ee0a;
                L_18044ee09:
                this.__1__state = -1;
                WeaponAttack weaponAttack2 = this.__4__this;
                int num3 = 0;
                float real1 = 0f;
                L_18044ec8f:
                while (true)
                {
                    float real2 = this._burstInterval_5__4;
                    if (((real2) > (this._timer_5__2)) == false)
                    {
                        break;
                    }
                    if (weaponAttack2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    WeaponBase weaponBase1 = weaponAttack2.weaponBase;
                    RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                    float real3 = WeaponUtility.GetBurstInterval(weaponBase1);
                    if ((real3 > real1) != false)
                    {
                        goto L_18044ece4;
                    }
                }
                if (weaponAttack2 != null)
                {
                    goto L_18044ee0b;
                }
                L_18044ee06:
                throw new NullReferenceException();
                L_18044ee0b:
                int num4 = this._i_5__5;
                weaponAttack2.SpawnProjectile(num4);
                this._timer_5__2 = 0.0f;
                if (!(num3 + 1 >= weaponAttack2.maxNumProjectilesWithoutInterval))
                {
                    goto L_18044ee0d;
                }
                WeaponAttack weaponAttack3 = weaponAttack2;
                goto L_18044ee0e;
                L_18044ee0d:
                this._i_5__5 = this._i_5__5 + 1;
                WeaponAttack weaponAttack4 = weaponAttack2;
                int num5 = num3 + 1;
                float real9 = real1;
                L_18044ed76:
                int num6 = this._quantity_5__3;
                int num7 = this._i_5__5;
                if (num7 < num6)
                {
                    weaponAttack2 = weaponAttack4;
                    num3 = num5;
                    real1 = real9;
                    goto L_18044ec8f;
                }
                weaponAttack3 = weaponAttack4;
                L_18044ee0e:
                weaponAttack3.attackDone = true;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                WeaponBase weaponBase2 = weaponAttack3.weaponBase;
                float real4 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                float real5 = WeaponUtility.GetDuration(weaponBase2);
                weaponAttack3.expirationTime = real5 + real4 + 0.5f;
                L_18044ee0a:
                int num8 = 0;
                return unchecked((byte)(num8)) != 0;
                L_18044ee07:
                this.__1__state = -1;
                this._timer_5__2 = 0.0f;
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                WeaponAttack weaponAttack6 = this.__4__this;
                WeaponBase weaponBase3 = (this.__4__this).weaponBase;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                int num9 = WeaponUtility.GetAttackQuantity(weaponBase3);
                this._quantity_5__3 = num9;
                float real6 = WeaponUtility.GetBurstInterval(weaponAttack6.weaponBase);
                this._burstInterval_5__4 = real6;
                AttackMuzzle obj21;
                if (1 != 0)
                {
                    obj21 = weaponAttack6.muzzle;
                }
                else
                {
                    AttackMuzzle attackMuzzle1 = weaponAttack6.muzzle;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    obj21 = attackMuzzle1;
                }
                if (obj21 != null)
                {
                    if (weaponAttack6.muzzle == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num10 = this._quantity_5__3;
                    weaponAttack6.muzzle.Set(num10, this._burstInterval_5__4);
                }
                this._i_5__5 = 0;
                weaponAttack4 = weaponAttack6;
                num5 = 0;
                real9 = 0f;
                goto L_18044ed76;
                L_18044ece4:
                float real7 = this._timer_5__2;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                this._timer_5__2 = real7 + MyTime.deltaTime;
                float real8 = real7 + MyTime.deltaTime;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponAttack).TypeHandle);
                WaitForEndOfFrame waitForEndOfFrame1 = WeaponAttack.waitEndOfFrame;
                this.__2__current = waitForEndOfFrame1;
                this.__1__state = 1;
                num8 = 1;
                return unchecked((byte)(num8)) != 0;
            }
            // RVA: 0x44EE10 VA: 0x18044EE10 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
