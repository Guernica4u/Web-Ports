using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4830

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileShotgun : ProjectileBase
{
    public ParticleSystem psBullets; // 0x68
    [global::System.NonSerialized] public ParticleSystem.EmissionModule psBulletsEmission; // 0x70
    public float testMultiplier; // 0x78
    [global::System.NonSerialized] public float forwardOffset; // 0x7c
    [global::System.NonSerialized] public float upOffset; // 0x80
    [global::System.NonSerialized] public Vector3 attackDir; // 0x84
    // RVA: 0x4F2F20 VA: 0x1804F2F20 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.attackDir = this.GetAttackDir();
        this.forwardOffset = this.weaponBase.weaponData.spawnOffset.z;
        this.transform.position = MyPlayer.Instance.transform.position + this.attackDir * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.transform.rotation = Quaternion.LookRotation(this.attackDir);

        this.psBulletsEmission = this.psBullets.emission;
        int burstCount = Mathf.Clamp((int)(this.weaponBase.GetValue(EStat.Projectiles) + PlayerStats.GetStat(EStat.Projectiles)) + 2, 1, 20);
        ParticleSystem.Burst burst = this.psBulletsEmission.GetBurst(0);
        burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
        this.psBulletsEmission.SetBurst(0, burst);

        this.psBullets.Play();
        this.CheckZone(this.weaponBase);
        return true;
    }
    // RVA: 0x4F2C50 VA: 0x1804F2C50
    public Vector3 GetShootingPosition()
    {
        Vector3 __ret = default;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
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
    // RVA: 0x4F24B0 VA: 0x1804F24B0
    public Vector3 GetAttackDir()
    {
        Vector3 ret = default;
        ret = MyPlayer.Instance.playerRenderer.transform.forward;
        if (MyPlayer.Instance.playerInput.aiming)
        {
            Vector3 crosshair = CrosshairUi.GetCrosshairRaycastPosition();
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(crosshair.x, crosshair.y, 0f));
            ret = ray.direction;
            RaycastHit hit;
            if (Physics.SphereCast(ray, 1f, out hit, 999f, (int)GameManager.Instance.whatIsEnemy))
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(hit.collider, out enemy)) return ret;
                Vector3 hitPoint = hit.point;
                Vector3 enemyFeet = enemy.GetFeetPosition();
                Vector3 playerFeet = MyPlayer.Instance.GetFeetPosition();
                ret = new Vector3(hitPoint.x - playerFeet.x, enemyFeet.y - playerFeet.y, hitPoint.z - playerFeet.z).normalized;
                return ret;
            }
            else if (Physics.SphereCast(ray, 1f, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
            {
                ret = (hit.point - this.GetShootingPosition()).normalized;
                return ret;
            }
            return ret;
        }

        Enemy target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), 0, this.weaponBase.weaponData.useVision, null);
        if (target == null) return ret;
        return (target.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
    }
    // RVA: 0x4F2D90 VA: 0x1804F2D90
    public void SetBurstCount()
    {
        this.psBulletsEmission = this.psBullets.emission;
        int burstCount = Mathf.Clamp((int)(this.weaponBase.GetValue(EStat.Projectiles) + PlayerStats.GetStat(EStat.Projectiles)) + 2, 1, 20);
        ParticleSystem.Burst burst = this.psBulletsEmission.GetBurst(0);
        burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
        this.psBulletsEmission.SetBurst(0, burst);
        this.psBullets.Play();
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRange()
    {
        return this.projectileRadius;
    }
    // RVA: 0x4F1E00 VA: 0x1804F1E00
    public void CheckZone(WeaponBase weaponBase)
    {
        unsafe
        {
            Assets.Scripts.Actors.Enemies.Enemy num1 = default;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                float real4 = this.attackDir.z;
                float real5 = vector31.x;
                float real6 = vector31.y;
                float real7 = this.attackDir.x;
                float real8 = this.attackDir.y;
                float real9 = this.projectileRadius;
                RuntimeHelpers.RunClassConstructor(typeof(RaycastUtility).TypeHandle);
                float real10 = this.attackDir.x;
                float real11 = real4;
                float real12 = real1;
                HashSet<Collider> hashSet11 = RaycastUtility.ConeCastNew(new Vector3 { x = real5, y = real6, z = real1 }, new Vector3 { x = real7, y = real8, z = real4 }, real9, 35.0f);
                if (hashSet11 == null)
                {
                    var obj30 = this.attackDir.x;
                }
                else
                {
                    HashSet<Collider>.Enumerator hashSet12 = hashSet11.GetEnumerator();
                    HashSet<Collider>.Enumerator hashSet13 = hashSet12;
                    ;
                    long num3 = 0;
                    object obj34 = null;
                    try
                    {
                        float real13 = 0.0f;
                        float real14 = 0.2f;
                        float real15 = 0.25f;
                        float real16 = -1.0f;
                        var obj35 = this.attackDir.x;
                        float real17 = 1.0f;
                        while (true)
                        {
                            if (!(hashSet13.MoveNext()))
                            {
                                break;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                            EnemyManager enemyManager1 = EnemyManager.Instance;
                            if (enemyManager1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (enemyManager1.GetEnemy(hashSet13.Current, out num1))
                            {
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer1 = MyPlayer.Instance;
                                if (myPlayer1 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Transform transform2 = myPlayer1.transform;
                                if (transform2 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Vector3 vector32 = transform2.position;
                                if (hashSet13.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                real12 = vector32.z;
                                float real18 = vector32.z;
                                float real19 = vector32.y;
                                float real20 = vector32.x;
                                float real21 = vector32.x;
                                float real22 = vector32.y;
                                Vector3 vector33 = hashSet13.Current.ClosestPointOnBounds(new Vector3 { x = real20, y = real19, z = real18 });
                                MyPlayer myPlayer2 = MyPlayer.Instance;
                                if (myPlayer2 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                float real23 = vector33.z;
                                float real24 = vector33.y;
                                float real25 = vector33.x;
                                float real26 = vector33.x;
                                float real27 = vector33.y;
                                Transform transform3 = myPlayer2.transform;
                                if (transform3 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Vector3 vector34 = transform3.position;
                                float real28 = vector34.z;
                                float real30 = vector34.x;
                                float real31 = vector34.y;
                                float real32 = vector34.z;
                                float real33 = vector34.x;
                                float real34 = vector34.y;
                                float real35 = Vector3.Distance(new Vector3 { x = real26, y = real27, z = real23 }, new Vector3 { x = real30, y = real31, z = real32 });
                                float real36 = this.projectileRadius * real14;
                                float real39;
                                if (float.IsNaN(this.projectileRadius) || float.IsNaN(real36))
                                {
                                    float real37 = real36 - this.projectileRadius;
                                    float real38 = (real35 - this.projectileRadius) / (real37);
                                    real39 = (real13 > real38) == true ? real13 : (real38 > real17) == false ? real38 : real17;
                                }
                                else if ((this.projectileRadius == this.projectileRadius * real14 || float.IsNaN(this.projectileRadius) || float.IsNaN(this.projectileRadius * real14)))
                                {
                                    real39 = real13;
                                }
                                else
                                {
                                    float real40 = real36 - this.projectileRadius;
                                    float real41 = (real35 - this.projectileRadius) / (real40);
                                    real39 = (real13 > real41) == true ? real13 : (real41 > real17) == false ? real41 : real17;
                                }
                                float real42 = (real13 > real39) == true ? real13 : (real39 > real17) == false ? real39 : real17;
                                if ((real35 > this.projectileRadius) == true)
                                {
                                    float real43 = this.projectileRadius;
                                }
                                else
                                {
                                    int num4 = this.GetRawQuantity();
                                    if (num1 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    Vector3 vector35 = num1.GetCenterPosition();
                                    float real44 = vector35.z;
                                    float real45 = vector35.y;
                                    float real46 = vector35.x;
                                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    Transform transform4 = myPlayer3.transform;
                                    if (transform4 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    Vector3 vector36 = transform4.position;
                                    real10 = real46 - vector36.x;
                                    float real47 = real45 - vector36.y;
                                    real11 = real44 - vector36.z;
                                    float real48 = real45 - vector36.y;
                                    float real49 = real46 - vector36.x;
                                    float real50 = real44 - vector36.z;
                                    float real51 = vector36.x;
                                    float real52 = vector36.y;
                                    float real53 = vector36.z;
                                    Vector3 vector37 = new Vector3 { x = real10, y = real47, z = real11 };
                                    Vector3 vector38 = vector37.normalized;
                                    float real54 = vector38.z;
                                    float real55 = vector38.y;
                                    float real56 = vector38.x;
                                    float real57 = vector38.x;
                                    float real58 = vector38.y;
                                    RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                                    DamageContainer damageContainer1 = WeaponUtility.GetDamageContainer(weaponBase, this, num1, new Vector3 { x = real57, y = real58, z = real54 }, real16);
                                    if (damageContainer1 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    float real60 = ((float)(num4) * real15 + real17) * real42 * damageContainer1.damage;
                                    float real61 = (real60 > real17) == true ? real60 : real17;
                                    damageContainer1.damage = real61;
                                    if (num1 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    num1.DamageFromPlayerWeapon(damageContainer1);
                                    WeaponAttack weaponAttack1 = this.weaponAttack;
                                    Transform transform5 = this.transform;
                                    if (transform5 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    Vector3 vector39 = transform5.position;
                                    float real62 = vector39.z;
                                    float real63 = vector39.x;
                                    float real64 = vector39.y;
                                    float real65 = vector39.z;
                                    float real66 = vector39.x;
                                    float real67 = vector39.y;
                                    Vector3 vector310 = hashSet13.Current.ClosestPoint(new Vector3 { x = real63, y = real64, z = real65 });
                                    if (weaponAttack1 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    var obj64 = damageContainer1.direction.x;
                                    float real68 = damageContainer1.direction.z;
                                    float real69 = vector310.z;
                                    float real70 = vector310.z;
                                    float real71 = vector310.y;
                                    float real72 = vector310.x;
                                    float real73 = damageContainer1.direction.x;
                                    float real74 = damageContainer1.direction.y;
                                    float real75 = damageContainer1.direction.x;
                                    float real76 = damageContainer1.direction.y;
                                    float real77 = vector310.x;
                                    float real78 = vector310.y;
                                    (weaponAttack1).ProjectileHit(new Vector3 { x = real72, y = real71, z = real70 }, new Vector3 { x = real73, y = real74, z = real68 }, true, true);
                                }
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    hashSet13.Dispose();
                    return;
                }
            }
            throw new NullReferenceException();
            L_1804f2460:
            throw new NullReferenceException();
            L_1804f2466:
            throw new NullReferenceException();
            L_1804f246b:
            throw new NullReferenceException();
            L_1804f2470:
            throw new NullReferenceException();
            L_1804f2475:
            throw new NullReferenceException();
            L_1804f247a:
            throw new NullReferenceException();
            L_1804f247f:
            throw new NullReferenceException();
            L_1804f2484:
            throw new NullReferenceException();
            L_1804f2489:
            throw new NullReferenceException();
            L_1804f248e:
            throw new NullReferenceException();
            L_1804f2493:
            throw new NullReferenceException();
            L_1804f2498:
            throw new NullReferenceException();
            L_1804f249d:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F2C00 VA: 0x1804F2C00
    public int GetRawQuantity()
    {
        float real1 = PlayerStats.GetStat(EStat.Projectiles);
        if (this.weaponBase == null)
        {
            throw new NullReferenceException();
        }
        float real2 = this.weaponBase.GetValue(EStat.Projectiles);
        float real3 = real2 + real1;
        return (real3 >= -2147483648f && real3 < 2147483648f ? unchecked((int)real3) : int.MinValue) - 1;
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x44B7D0 VA: 0x18044B7D0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        float real1 = this.attackDir.x;
        float real2 = this.attackDir.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.attackDir.z;
        __ret.z = real3;
        return __ret;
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
    // RVA: 0x4F32B0 VA: 0x1804F32B0
    public ProjectileShotgun() : base()
    {
        this.testMultiplier = 1.0f;
    }
}
