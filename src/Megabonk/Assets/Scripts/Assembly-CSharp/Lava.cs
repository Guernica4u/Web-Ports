using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4744

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Lava : MonoBehaviour
{
    [global::System.NonSerialized] public bool isCameraUnder; // 0x20
    [global::System.NonSerialized] public bool isPlayerUnder; // 0x21
    [global::System.NonSerialized] public bool isDamageZone; // 0x22
    [global::System.NonSerialized] public MapData mapData; // 0x28
    [global::System.NonSerialized] public StageData stageData; // 0x30
    [global::System.NonSerialized] public Color __field_color; // 0x38
    public static Action A_CameraEnterWater; // static @0x0
    public static Action A_CameraExitWater; // static @0x8
    public static Action A_PlayerEnterWater; // static @0x10
    public static Action A_PlayerExitWater; // static @0x18
    public GameObject splashFx; // 0x48
    [global::System.NonSerialized] public float nextDamageTime; // 0x50
    [global::System.NonSerialized] public float damageInterval; // 0x54
    [global::System.NonSerialized] public float damage; // 0x58
    [global::System.NonSerialized] public string damageSource; // 0x60
    [global::System.NonSerialized] public Collider collider; // 0x68
    [global::System.NonSerialized] public Bounds bounds; // 0x70
    [global::System.NonSerialized] public Vector3 lastPos; // 0x88
    [global::System.NonSerialized] public float threshold; // 0x94
    [global::System.NonSerialized] public float nextSplashTime; // 0x98
    [global::System.NonSerialized] public float splashInterval; // 0x9c
    public Color color
    {
        // RVA: 0x4D3720 VA: 0x1804D3720
        get
        {
            Color __ret = default;
            __ret = this.__field_color;
            return __ret;
        }
        // RVA: 0x4D3730 VA: 0x1804D3730
        set
        {
            this.__field_color = value;
        }
    }
    // RVA: 0x4D2E30 VA: 0x1804D2E30
    public void Start()
    {
        Collider collider1 = (((Component)this)).GetComponent<Collider>();
        this.collider = collider1;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.lastPos.x = real2;
        this.lastPos.y = real4;
        float real5 = vector31.z;
        this.lastPos.z = real5;
        this.Invoke("UpdateBounds", 0.25f); return;
    }
    // RVA: 0x4D2EE0 VA: 0x1804D2EE0
    public void UpdateBounds()
    {
        this.bounds = this.collider.bounds;
        this.lastPos = this.transform.position;
    }
    // RVA: 0x4D2AA0 VA: 0x1804D2AA0
    public void CheckBounds()
    {
        if ((this.transform.position - this.lastPos).sqrMagnitude < 1e-10f) return;
        this.bounds = this.collider.bounds;
        this.lastPos = this.transform.position;
    }
    // RVA: 0x4D2B90 VA: 0x1804D2B90
    public void FixedUpdate()
    {
        this.CheckBounds();
        if (!this.isPlayerUnder) return;
        if (this.nextDamageTime > MyTime.time) return;
        this.damage *= 1.15f;
        MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(this.damage, 0f, Vector3.zero, false, this.damageSource, DcFlags.BypassAll, EDamageEffect.None, null);
        this.nextDamageTime = MyTime.time + this.damageInterval;
    }
    // RVA: 0x4D2F60 VA: 0x1804D2F60
    public void Update()
    {
        if (PlayerCamera.Instance == null) return;

        bool cameraInside = this.bounds.Contains(PlayerCamera.Instance.transform.position);
        if (!this.isCameraUnder && cameraInside)
        {
            this.isCameraUnder = true;
            Action action = Lava.A_CameraEnterWater;
            if (action != null) action();
        }
        else if (this.isCameraUnder && !cameraInside)
        {
            this.isCameraUnder = false;
            Action action = Lava.A_CameraExitWater;
            if (action != null) action();
        }

        Vector3 feetPosition = MyPlayer.Instance.GetFeetPosition() + Vector3.up * 0.5f;
        bool playerInside = this.bounds.Contains(feetPosition);
        if (!this.isPlayerUnder && playerInside)
        {
            if (MyTime.time > this.nextDamageTime + 4f)
            {
                int maxHp = MyPlayer.Instance.inventory.playerHealth.maxHp;
                this.damage = Mathf.RoundToInt(Mathf.Clamp((float)maxHp * 0.05f, 0f, (float)PlayerHealth.maxMaxHp) + 1f);
            }
            this.isPlayerUnder = true;
            if (MyTime.time > this.nextSplashTime)
            {
                if (MyPlayer.Instance.playerMovement.fallSpeed < -1f)
                {
                    if (this.splashFx != null)
                    {
                        UnityEngine.Object.Instantiate<GameObject>(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                        this.nextSplashTime = MyTime.time + this.splashInterval;
                    }
                }
            }
            Action enterWater = Lava.A_PlayerEnterWater;
            if (enterWater != null) enterWater();
        }
        else if (this.isPlayerUnder && !playerInside)
        {
            this.isPlayerUnder = false;
            Action exitWater = Lava.A_PlayerExitWater;
            if (exitWater != null) exitWater();
            if (MyTime.time > this.nextSplashTime)
            {
                if (MyPlayer.Instance.playerMovement.fallSpeed > 1f)
                {
                    if (this.splashFx != null)
                    {
                        UnityEngine.Object.Instantiate<GameObject>(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                        this.nextSplashTime = MyTime.time + this.splashInterval;
                    }
                }
            }
        }
    }
    // RVA: 0x4D36A0 VA: 0x1804D36A0
    public Lava() : base()
    {
        this.nextDamageTime = -99.0f;
        this.damageInterval = 1.0f;
        this.damage = 1.0f;
        this.damageSource = "Lava";
        this.threshold = 0.15f;
        this.splashInterval = 1.0f;
        {} return;
    }
}
