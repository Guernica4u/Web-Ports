using System.Collections;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4807

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

public partial class LaserBeamAttack : ConstantAttack
{
    public LineRenderer linerenderer; // 0x28
    public GameObject laserStart; // 0x30
    public GameObject laserEnd; // 0x38
    [global::System.NonSerialized] public float radius; // 0x40
    [global::System.NonSerialized] public Vector3 laserDir; // 0x44
    [global::System.NonSerialized] public Enemy target; // 0x50
    [global::System.NonSerialized] public float laserStopTime; // 0x58
    [global::System.NonSerialized] public float laserStartedAtTime; // 0x5c
    [global::System.NonSerialized] public float laserReadyTime; // 0x60
    [global::System.NonSerialized] public bool isShooting; // 0x64
    [global::System.NonSerialized] public Vector3 prevStart; // 0x68
    [global::System.NonSerialized] public Vector3 prevEnd; // 0x74
    [global::System.NonSerialized] public Vector3 center; // 0x80
    [global::System.NonSerialized] public Quaternion rotation; // 0x8c
    [global::System.NonSerialized] public Vector3 halfExtents; // 0x9c
    public AudioSource audioLoop; // 0xa8
    public GameObject explosionFx; // 0xb0
    [global::System.NonSerialized] public Dictionary<Collider, float> enemyHitCooldowns; // 0xb8
    [global::System.NonSerialized] public float hitCooldown; // 0xc0
    public int whipSegments; // 0xc4
    public float whipAmplitude; // 0xc8
    public float whipFrequency; // 0xcc
    public float animateWhipTime; // 0xd0
    [global::System.NonSerialized] public float whipAnimationTime; // 0xd4
    public static Collider[] sphereHits; // static @0x0
    public static Collider[] boxHits; // static @0x8
    [global::System.NonSerialized] public float laserRadius; // 0xd8
    // RVA: 0x4DAE50 VA: 0x1804DAE50
    public void Awake()
    {
        base.Awake();
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponToggled);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
    }
    // RVA: 0x4DBD70 VA: 0x1804DBD70
    public void OnDestroy()
    {
        base.OnDestroy();
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponToggled);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
    }
    // RVA: 0x4DBF00 VA: 0x1804DBF00
    public void OnWeaponToggled(WeaponBase weaponBase)
    {
        this.StopLaser(); return;
    }
    // RVA: 0x4DBD60 VA: 0x1804DBD60 Slot: 4
    public override void Init()
    {
        this.UpdateSize(); return;
    }
    // RVA: 0x4DD150 VA: 0x1804DD150
    public void Update()
    {
        if (!(this.isShooting))
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.laserReadyTime)) != false)
            {
                this.StartLaser();
            }
        }
        this.RenderLaser(); return;
    }
    // RVA: 0x4DC980 VA: 0x1804DC980
    public void StartLaser()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            object obj14;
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
                obj14 = this.weaponBase;
            }
            else
            {
                WeaponData weaponData1 = this.weaponBase.weaponData;
                if (weaponData1 != null)
                {
                    bool flag1 = weaponData1.useVision;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                    long num2 = 0;
                    Enemy enemy1 = EnemyTargeting.GetEnemy(new Vector3 { x = real4, y = real5, z = real1 }, real6, 0, flag1, null);
                    this.target = enemy1;
                    Enemy enemy2 = this.target;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (enemy2 == null)
                    {
                        this.laserReadyTime += 0.5f;
                        return;
                    }
                    WeaponBase obj20;
                    Enemy obj19;
                    if (1 != 0)
                    {
                        obj19 = this.target;
                        obj20 = this.weaponBase;
                    }
                    else
                    {
                        Enemy enemy3 = this.target;
                        WeaponBase weaponBase2 = this.weaponBase;
                        obj19 = enemy3;
                        obj20 = weaponBase2;
                    }
                    float real9 = WeaponUtility.GetDuration(obj20);
                    if (obj19 != null)
                    {
                        object obj23;
                        num2 = unchecked((long)(((ulong)num2 & 0xffffffff00000000) | (ulong)(uint)(1)));
                        obj19.AddDebuff(EDebuff.Echo, null, real9 + real9, unchecked((int)(num2)));
                        this.isShooting = true;
                        if (this.linerenderer == null)
                        {
                            obj23 = this.linerenderer;
                        }
                        else
                        {
                            this.linerenderer.enabled = true;
                            if (this.laserStart == null)
                            {
                                obj23 = this.laserStart;
                            }
                            else
                            {
                                this.laserStart.SetActive(true);
                                if (this.laserEnd == null)
                                {
                                    obj23 = this.laserEnd;
                                }
                                else
                                {
                                    this.laserEnd.SetActive(true);
                                    if (this.linerenderer == null)
                                    {
                                        obj23 = this.linerenderer;
                                    }
                                    else
                                    {
                                        this.linerenderer.startWidth = this.laserRadius;
                                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                        float real10;
                                        WeaponBase obj24;
                                        if (1 != 0)
                                        {
                                            obj24 = this.weaponBase;
                                            real10 = MyTime.time;
                                        }
                                        else
                                        {
                                            WeaponBase weaponBase3 = this.weaponBase;
                                            float real11 = MyTime.time;
                                            obj24 = weaponBase3;
                                            real10 = real11;
                                        }
                                        float real12 = WeaponUtility.GetDuration(obj24);
                                        this.laserStopTime = real12 + real10;
                                        WeaponBase obj26;
                                        if (1 != 0)
                                        {
                                            obj26 = this.weaponBase;
                                        }
                                        else
                                        {
                                            WeaponBase weaponBase4 = this.weaponBase;
                                            obj26 = weaponBase4;
                                        }
                                        float real13 = WeaponUtility.GetWeaponCooldown(obj26);
                                        this.laserReadyTime = real13 + 1.0f + (real12 + real10);
                                        this.laserStartedAtTime = MyTime.time;
                                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                        MyPlayer myPlayer1 = MyPlayer.Instance;
                                        if (myPlayer1 != null)
                                        {
                                            if (myPlayer1.playerRenderer == null)
                                            {
                                                obj14 = myPlayer1.playerRenderer;
                                            }
                                            else
                                            {
                                                Transform transform2 = myPlayer1.playerRenderer.hips;
                                                if (transform2 == null)
                                                {
                                                    obj14 = myPlayer1.playerRenderer;
                                                }
                                                else
                                                {
                                                    vector31 = transform2.position;
                                                    float real14 = vector31.x;
                                                    float real15 = vector31.x;
                                                    float real16 = vector31.y;
                                                    float real17 = vector31.y;
                                                    this.prevStart.x = real15;
                                                    this.prevStart.y = real17;
                                                    float real18 = vector31.z;
                                                    this.prevStart.z = real18;
                                                    vector31 = this.GetBeamEnd();
                                                    float real19 = vector31.x;
                                                    float real20 = vector31.x;
                                                    float real21 = vector31.y;
                                                    float real22 = vector31.y;
                                                    this.prevEnd.x = real20;
                                                    this.prevEnd.y = real22;
                                                    float real23 = vector31.z;
                                                    this.prevEnd.z = real23;
                                                    this.whipAnimationTime = 0.0f;
                                                    if (this.audioLoop == null)
                                                    {
                                                        obj23 = this.audioLoop;
                                                    }
                                                    else
                                                    {
                                                        this.audioLoop.Play();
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
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DCD90 VA: 0x1804DCD90
    public void StopLaser()
    {
        this.isShooting = false;
        this.linerenderer.enabled = false;
        this.laserStart.SetActive(false);
        this.laserEnd.SetActive(false);
        this.audioLoop.Stop();
        this.explosionFx.SetActive(true);
        this.explosionFx.transform.position = this.laserEnd.transform.position;
        this.target.RemoveDebuff(EDebuff.Echo, false);

        Enemy enemy = this.target;
        Vector3 direction = (this.GetBeamEnd() - MyPlayer.Instance.playerRenderer.hips.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        damageContainer.damage = WeaponUtility.GetDuration(this.weaponBase) * 3f * damageContainer.damage;
        this.target.DamageFromPlayerWeapon(damageContainer);
    }
    // RVA: 0x4DBF80 VA: 0x1804DBF80
    public void RenderLaser()
    {
        object obj32;
        float real13;
        float real14;
        float real15;
        object obj35;
        float real20;
        float real32;
        float real33;
        float real34;
        float real89;
        float real90;
        if (!this.isShooting)
        {
            return;
        }
        Enemy enemy1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            this.StopLaser();
        }
        Vector3 vector31 = this.GetBeamEnd();
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_1804dc96a;
        }
        L_1804dc969:
        throw new NullReferenceException();
        L_1804dc96a:
        if (myPlayer1.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = myPlayer1.playerRenderer.hips;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform1.position;
        float real4 = real3 - vector31.x;
        float real5 = real2 - vector31.y;
        float real6 = real1 - vector31.z;
        float real7 = real3 - vector31.x;
        float real8 = real2 - vector31.y;
        float real9 = real1 - vector31.z;
        float real10 = vector31.x;
        float real11 = vector31.y;
        float real12 = vector31.z;
        Vector3 vector32 = new Vector3 { x = real4, y = real5, z = real6 };
        vector31 = vector32.normalized;
        if (this.target == null)
        {
            throw new NullReferenceException();
        }
        float real16 = vector31.z;
        float real17 = vector31.z;
        float real18 = vector31.y;
        float real19 = vector31.x;
        CapsuleCollider capsuleCollider1 = this.target.collider;
        vector31 = this.target.GetCenterPosition();
        if (capsuleCollider1 == null)
        {
            real13 = vector31.z;
            real14 = vector31.y;
            real15 = vector31.x;
            real20 = vector31.z - real17 * 5.0f;
            float real21 = vector31.x - real19 * 5.0f;
            float real22 = vector31.y - real18 * 5.0f;
            throw new NullReferenceException();
        }
        float real23 = vector31.x - real19 * 5.0f;
        float real24 = vector31.y - real18 * 5.0f;
        float real25 = vector31.z - real17 * 5.0f;
        Vector3 vector33 = capsuleCollider1.ClosestPoint(new Vector3 { x = real23, y = real24, z = real25 });
        float real26 = vector33.z;
        float real27 = vector33.y;
        float real28 = vector33.x;
        float real29 = real19 * 0.5f + vector33.x;
        float real30 = real18 * 0.5f + vector33.y;
        float real31 = real17 * 0.5f + vector33.z;
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = myPlayer2.playerRenderer.hips;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector33 = transform2.position;
        if (this.laserStart == null)
        {
            throw new NullReferenceException();
        }
        float real35 = vector33.x;
        float real36 = vector33.y;
        float real37 = vector33.z;
        float real38 = vector33.z;
        float real39 = vector33.y;
        float real40 = vector33.x;
        Transform transform3 = this.laserStart.transform;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        real23 = real40;
        real24 = real39;
        real25 = real38;
        transform3.position = new Vector3 { x = real40, y = real39, z = real38 };
        if (this.laserEnd == null)
        {
            throw new NullReferenceException();
        }
        Transform transform4 = this.laserEnd.transform;
        if (transform4 == null)
        {
            throw new NullReferenceException();
        }
        real23 = real29;
        real24 = real30;
        real25 = real31;
        transform4.position = new Vector3 { x = real29, y = real30, z = real31 };
        if (this.laserStart == null)
        {
            throw new NullReferenceException();
        }
        Transform transform5 = this.laserStart.transform;
        real23 = real19;
        real24 = real18;
        real25 = real17;
        Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real19, y = real18, z = real17 });
        if (transform5 == null)
        {
            throw new NullReferenceException();
        }
        float real42 = quaternion1.x;
        float real43 = quaternion1.y;
        float real44 = quaternion1.z;
        float real45 = quaternion1.w;
        float real46 = quaternion1.x;
        float real47 = quaternion1.y;
        float real48 = quaternion1.z;
        float real49 = quaternion1.w;
        transform5.rotation = new Quaternion { x = real42, y = real43, z = real44, w = real45 };
        float real50 = this.whipAnimationTime;
        float real51 = this.animateWhipTime;
        float real52 = Time.deltaTime;
        float real53 = (real52 + real50 > real51) == true ? real51 : real52 + real50;
        this.whipAnimationTime = real53;
        float real54 = real53 / this.animateWhipTime;
        float real55 = this.whipAmplitude;
        float real56 = (0f > real54) == true ? 0f : (real54 > 1.0f) == true ? 1.0f : real54;
        float real57 = (0f - this.whipAmplitude) * real56;
        float real58 = real57;
        float real59 = Easing.OutCubic(real54);
        float real60 = (0f > real59 + real59) == true ? 0f : ((real59 + real59) > (1.0f)) == false ? real59 + real59 : 1.0f;
        float real61 = (0f > real60) == true ? 0f : ((real60) > (1.0f)) == false ? real60 : 1.0f;
        if ((this.animateWhipTime > this.whipAnimationTime) == true)
        {
            float real76;
            float real77;
            float real78;
            int num1 = this.whipSegments;
            Vector3[] vector3Array1 = new Vector3[num1 + 1];
            Vector3 vector34 = Vector3.up;
            float real64 = vector34.z;
            float real65 = vector34.y;
            float real66 = Vector3.up.y * real17;
            float real67 = Vector3.up.z * real18 - Vector3.up.y * real17;
            float real68 = Vector3.up.x * real17 - real64 * real19;
            real4 = Vector3.up.z * real18 - real66;
            real5 = real68;
            real6 = real65 * real19 - (vector34 * real18).x;
            float real69 = Vector3.up.x * real17 - real64 * real19;
            float real70 = Vector3.up.x * real17 - real64 * real19;
            float real71 = Vector3.up.y;
            float real72 = Vector3.up.z;
            Vector3 vector35 = new Vector3 { x = real4, y = real69, z = real65 * real19 - (vector34 * real18).x };
            Vector3 vector36 = vector35.normalized;
            float real73 = vector36.x;
            float real74 = vector36.y;
            real16 = vector36.z;
            float real75 = vector36.y * vector36.y + vector36.x * vector36.x + vector36.z * vector36.z;
            if (((0.01f) > (real75)) == false)
            {
                real76 = vector36.y;
                real77 = vector36.x;
                real78 = vector36.z;
                float real79 = vector36.z * vector36.z;
                float real80 = vector36.z;
            }
            else
            {
                Vector3 vector37 = Vector3.right;
                float real81 = vector37.z;
                float real82 = vector37.y;
                float real83 = Vector3.right.y * real17;
                float real84 = Vector3.right.x * real17 - real81 * real19;
                real73 = vector37.z * real18 - vector37.y * real17;
                real74 = real84;
                real16 = real82 * real19 - (vector37 * real18).x;
                real76 = Vector3.right.x * real17 - real81 * real19;
                real77 = real73;
                real78 = real82 * real19 - (vector37 * real18).x;
            }
            if (!(num1 + 1 <= 0))
            {
                goto L_1804dc96c;
            }
            float real85 = vector36.z;
            float real86 = vector36.y;
            float real87 = vector36.x;
            int num2 = num1 + 1;
            Vector3[] vector3Array2 = vector3Array1;
            float real119 = 1.0f;
            float real88 = 0f;
            L_1804dc822:
            if (this.linerenderer == null)
            {
                throw new NullReferenceException();
            }
            this.linerenderer.positionCount = num2;
            if (this.linerenderer == null)
            {
                throw new NullReferenceException();
            }
            this.linerenderer.SetPositions(vector3Array2);
            real89 = real119;
            real90 = real88;
            goto L_1804dc96d;
            L_1804dc96c:
            float real91 = real58 + real55;
            real58 = real91;
            float real92 = vector36.z;
            float real93 = vector36.y;
            float real94 = vector36.x;
            float real95 = real76;
            float real97 = real59 * 3.1415927f;
            float real99 = real78;
            float real100 = real38;
            float real101 = real91;
            float real102 = real39;
            int num3 = num1 + 1;
            bool flag2 = (0f > real59) == true;
            int num4 = 0;
            Vector3[] vector3Array3 = vector3Array1;
            float real103 = (real29 - real40) * real61 + real40 - real40;
            float real105 = (real30 - real39) * real61 + real39 - real39;
            float real106 = (real31 - real38) * real61 + real38 - real38;
            float real107 = 1.0f;
            float real108 = 0.0f;
            while (true)
            {
                float real109 = (float)(num4) / (float)(this.whipSegments);
                float real110 = (real108 > real109) == true ? real108 : (real109 > real107) == true ? real107 : real109;
                float real111 = (float)(num4) / (float)(this.whipSegments);
                float real112 = Mathf.Sin((float)(num4) / (float)(this.whipSegments) * this.whipFrequency * 3.1415927f + (float)(num4) / (float)(this.whipSegments) * this.whipFrequency * 3.1415927f - (real97 + real97));
                float real113 = flag2 ? real108 : (real59 > real107) == true ? real107 : real59;
                float real114 = ((real111 - real107) * real113 + real107) * (real112 * real91) * real77 + (real103 * real110 + real40);
                if (vector3Array3 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num4)) >= unchecked((uint)(vector3Array3.Length)))
                {
                    break;
                }
                long num5 = unchecked((long)(uint)(num4)) * 3;
                vector3Array3[unchecked((long)(uint)(num4))].y = ((real111 - real107) * real113 + real107) * (real112 * real101) * real95 + (real105 * real110 + real102);
                vector3Array3[unchecked((long)(uint)(num4))].x = real114;
                vector3Array3[unchecked((long)(uint)(num4))].z = ((real111 - real107) * real113 + real107) * (real112 * real101) * real99 + (real110 * real106 + real100);
                if (!(num4 + 1 < num3))
                {
                    num2 = num3;
                    vector3Array2 = vector3Array3;
                    real119 = real107;
                    real88 = real108;
                    goto L_1804dc822;
                }
                num4 += 1;
            }
            throw new IndexOutOfRangeException();
            L_1804dc96d: ;
        }
        else
        {
            if (this.linerenderer == null)
            {
                throw new NullReferenceException();
            }
            this.linerenderer.positionCount = 2;
            if (this.linerenderer == null)
            {
                throw new NullReferenceException();
            }
            real24 = real39;
            real25 = real38;
            real23 = real40;
            this.linerenderer.SetPosition(0, new Vector3 { x = real40, y = real39, z = real38 });
            if (this.linerenderer == null)
            {
                throw new NullReferenceException();
            }
            real23 = real29;
            real24 = real30;
            real25 = real31;
            this.linerenderer.SetPosition(1, new Vector3 { x = real29, y = real30, z = real31 });
            real89 = 1.0f;
            real90 = 0f;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real115 = (MyTime.time - this.laserStartedAtTime) / (this.laserStopTime - this.laserStartedAtTime);
        float real116 = (real90 > real115) == true ? real90 : (real115 > real89) == false ? real115 : real89;
        AudioSource audioSource1 = this.audioLoop;
        float real117 = Easing.InPower(real116, 6);
        float real118 = (real90 > real117) == true ? real90 : (real117 > real89) == false ? real117 : real89;
        if (audioSource1 == null)
        {
            throw new NullReferenceException();
        }
        audioSource1.pitch = real118 + real89;
    }
    // RVA: 0x4DB780 VA: 0x1804DB780
    public Vector3 GetBeamStart()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.playerRenderer == null)
            {
                obj2 = myPlayer1.playerRenderer;
            }
            else
            {
                Transform transform1 = myPlayer1.playerRenderer.hips;
                if (transform1 == null)
                {
                    obj2 = myPlayer1.playerRenderer;
                }
                else
                {
                    Vector3 vector31 = transform1.position;
                    return vector31;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DB670 VA: 0x1804DB670
    public Vector3 GetBeamEnd()
    {
        if (this.target == null) return MyPlayer.Instance.playerRenderer.hips.position;
        return this.target.GetCenterPosition();
    }
    // RVA: 0x4DAF90 VA: 0x1804DAF90
    public void FindTarget()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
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
                var obj12 = this.weaponBase;
            }
            else
            {
                WeaponData weaponData1 = this.weaponBase.weaponData;
                if (weaponData1 != null)
                {
                    bool flag1 = weaponData1.useVision;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                    Enemy enemy1 = EnemyTargeting.GetEnemy(new Vector3 { x = real4, y = real5, z = real1 }, real6, 0, flag1, null);
                    this.target = enemy1;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DB0B0 VA: 0x1804DB0B0
    public void FixedUpdate()
    {
        if (!this.isShooting) return;
        if (MyTime.time > this.laserStopTime)
        {
            this.StopLaser();
            return;
        }

        Vector3 start = MyPlayer.Instance.playerRenderer.hips.position;
        Vector3 end = this.GetBeamEnd();
        Vector3 delta = end - this.prevStart;
        float length = delta.magnitude;

        if (length >= Mathf.Epsilon)
        {
            int sphereCount = Physics.OverlapSphereNonAlloc(start, this.laserRadius, LaserBeamAttack.sphereHits, GameManager.Instance.whatIsEnemy);
            if (sphereCount > 0)
            {
                for (int i = 0; i < sphereCount; i++) this.HitEnemy(LaserBeamAttack.sphereHits[i]);
            }
        }

        this.halfExtents.x = this.laserRadius;
        this.halfExtents.y = this.laserRadius;
        this.halfExtents.z = length * 0.5f + this.laserRadius;
        this.center = (end + this.prevStart) * 0.5f;
        Vector3 direction = delta.normalized;
        this.rotation = Quaternion.LookRotation(direction, Vector3.up);

        int boxCount = Physics.OverlapBoxNonAlloc(this.center, this.halfExtents, LaserBeamAttack.boxHits, this.rotation, GameManager.Instance.whatIsEnemy);
        if (boxCount > 0)
        {
            for (int i = 0; i < boxCount; i++) this.HitEnemy(LaserBeamAttack.boxHits[i]);
        }

        this.prevStart = start;
        this.prevEnd = end;
    }
    // RVA: 0x4DBF10 VA: 0x1804DBF10
    public void ProcessHits(Collider[] colliders, int count)
    {
        if (count <= 0)
        {
            return;
        }
        if (colliders == null)
        {
            throw new NullReferenceException();
        }
        for (int num1 = 0; !(unchecked((uint)(num1)) >= unchecked((uint)(colliders.Length))); num1++)
        {
            Collider collider1 = colliders[unchecked((long)(int)(num1))];
            this.HitEnemy(collider1);
            if (!(num1 + 1 < count))
            {
                return;
            }
        }
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4DB8D0 VA: 0x1804DB8D0
    public void HitEnemy(Collider collider)
    {
        if (this.target == null) return;
        if (collider == this.target.collider) return;
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHitTime) && this.hitCooldown > MyTime.time - lastHitTime) return;

        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return;
        if (enemy == null) return;
        if (enemy.IsDead()) return;

        Vector3 direction = (this.prevEnd - this.prevStart).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);

        Vector3 center = enemy.GetCenterPosition();
        Vector3 hitPoint = collider.ClosestPoint(center - direction * 5f);
        Vector3 hitPosition = hitPoint + direction * 0.5f;
        EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
        this.enemyHitCooldowns[collider] = MyTime.time;
    }
    // RVA: 0x4DD0C0 VA: 0x1804DD0C0
    public void UpdateSize()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        float real1 = this.radius;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        this.laserRadius = real2 * real1;
        if (this.linerenderer == null)
        {
            throw new NullReferenceException();
        }
        this.linerenderer.startWidth = real2 * real1; return;
    }
    // RVA: 0x4DB8C0 VA: 0x1804DB8C0
    public float GetRadius()
    {
        return this.laserRadius;
    }
    // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 7
    public override float GetAuraRotationSpeed()
    {
        return 0f;
    }
    // RVA: 0x4DB870 VA: 0x1804DB870
    public float GetDuration()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        return WeaponUtility.GetDuration(weaponBase1); /* tail */
    }
    // RVA: 0x4DB810 VA: 0x1804DB810
    public float GetCooldown()
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetWeaponCooldown(weaponBase1);
        return real1 + 1.0f;
    }
    // RVA: 0x4DBEC0 VA: 0x1804DBEC0 Slot: 5
    public override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
    {
        if (this.weaponBase == null)
        {
            var obj1 = this.weaponBase;
        }
        else
        {
            WeaponData weaponData1 = this.weaponBase.weaponData;
            if (weaponData1 != null)
            {
                if (unchecked((int)(weapon)) != unchecked((int)(this.weaponBase.weaponData.eWeapon)))
                {
                    return;
                }
                this.OnStatUpdate(stat);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DBEB0 VA: 0x1804DBEB0 Slot: 6
    public override void OnStatUpdate(EStat stat)
    {
        if (stat != EStat.SizeMultiplier)
        {
            return;
        }
        this.UpdateSize(); return;
    }
    // RVA: 0x4DD2C0 VA: 0x1804DD2C0
    public LaserBeamAttack() : base()
    {
        this.radius = 0.5f;
        Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>();
        this.enemyHitCooldowns = dictionary21;
        this.hitCooldown = 0.5f;
        this.whipSegments = 20;
        this.whipAmplitude = 1.0f;
        this.whipFrequency = 2.0f;
        this.animateWhipTime = 1.0f;
        this.laserRadius = 0.5f;
    }
    // RVA: 0x4DD1D0 VA: 0x1804DD1D0
    static LaserBeamAttack()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        Collider[] colliderArray1 = new Collider[EnemyManager.maxNumEnemiesPooled];
        LaserBeamAttack.sphereHits = colliderArray1;
        Collider[] colliderArray2 = new Collider[EnemyManager.maxNumEnemiesPooled];
        LaserBeamAttack.boxHits = colliderArray2;
    }
}
