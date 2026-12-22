using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4745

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

public partial class Water : MonoBehaviour
{
    public MeshRenderer waterUpper; // 0x20
    public MeshRenderer waterUnder; // 0x28
    [global::System.NonSerialized] public bool isCameraUnder; // 0x30
    [global::System.NonSerialized] public bool isPlayerUnder; // 0x31
    [global::System.NonSerialized] public bool isDamageZone; // 0x32
    [global::System.NonSerialized] public MapData mapData; // 0x38
    [global::System.NonSerialized] public StageData stageData; // 0x40
    [global::System.NonSerialized] public Color __field_color; // 0x48
    public static Action<Water> A_CameraEnterWater; // static @0x0
    public static Action<Water> A_CameraExitWater; // static @0x8
    public static Action<Water> A_PlayerEnterWater; // static @0x10
    public static Action<Water> A_PlayerExitWater; // static @0x18
    [global::System.NonSerialized] public GameObject splashFx; // 0x58
    public GameObject lavaSplashFx; // 0x60
    public Material lavaMaterial; // 0x68
    [global::System.NonSerialized] public float nextDamageTime; // 0x70
    [global::System.NonSerialized] public float damageInterval; // 0x74
    [global::System.NonSerialized] public float damage; // 0x78
    [global::System.NonSerialized] public float threshold; // 0x7c
    [global::System.NonSerialized] public float nextSplashTime; // 0x80
    [global::System.NonSerialized] public float splashInterval; // 0x84
    public Color color
    {
        // RVA: 0x4DA1D0 VA: 0x1804DA1D0
        get
        {
            Color __ret = default;
            __ret = this.__field_color;
            return __ret;
        }
        // RVA: 0x4DA1E0 VA: 0x1804DA1E0
        set
        {
            this.__field_color = value;
        }
    }
    // RVA: 0x4D98A0 VA: 0x1804D98A0
    public void Set(MapData mapData, StageData stageData)
    {
        this.mapData = mapData;
        this.stageData = stageData;
        if (stageData != null)
        {
            MeshRenderer meshRenderer1;
            Material material1 = stageData.waterMaterial;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (material1 == null)
            {
                return;
            }
            if (this.waterUpper == null)
            {
                meshRenderer1 = this.waterUpper;
            }
            else
            {
                ((Renderer)(object)(this.waterUpper)).material = (Material)(object)(stageData.waterMaterial);
                if (this.waterUnder == null)
                {
                    meshRenderer1 = this.waterUnder;
                }
                else
                {
                    ((Renderer)(object)(this.waterUnder)).material = (Material)(object)(stageData.waterMaterial);
                    if (stageData.waterMaterial == null)
                    {
                        Material material2 = stageData.waterMaterial;
                    }
                    else
                    {
                        Color color1 = stageData.waterMaterial.GetColor("_MidColor");
                        this.__field_color = color1;
                        if (mapData == null)
                        {
                            float real1 = color1.a;
                            float real2 = color1.b;
                            float real3 = color1.g;
                            float real4 = color1.r;
                        }
                        else
                        {
                            bool flag2 = mapData.isWaterDamaging;
                            this.isDamageZone = flag2;
                            this.splashFx = stageData.waterSplashFx;
                            float real5 = color1.a;
                            float real6 = color1.b;
                            float real7 = color1.g;
                            float real8 = color1.r;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D9800 VA: 0x1804D9800
    public void SetFloorIsLava()
    {
        MeshRenderer meshRenderer1;
        this.splashFx = this.lavaSplashFx;
        this.isDamageZone = true;
        if (this.waterUpper == null)
        {
            meshRenderer1 = this.waterUpper;
        }
        else
        {
            ((Renderer)(object)(this.waterUpper)).material = (Material)(object)(this.lavaMaterial);
            if (this.waterUnder == null)
            {
                meshRenderer1 = this.waterUnder;
            }
            else
            {
                ((Renderer)(object)(this.waterUnder)).material = (Material)(object)(this.lavaMaterial);
                if (this.lavaMaterial == null)
                {
                    Material material1 = this.lavaMaterial;
                }
                else
                {
                    Color color1 = this.lavaMaterial.GetColor("_MidColor");
                    this.__field_color = color1;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D9640 VA: 0x1804D9640
    public void FixedUpdate()
    {
        if (!this.isDamageZone)
        {
            return;
        }
        if (!this.isPlayerUnder)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextDamageTime > MyTime.time) == true)
        {
            float real1 = this.nextDamageTime;
            return;
        }
        float real2 = this.damage * 1.1f;
        this.damage = real2;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj6;
            if (myPlayer1.inventory == null)
            {
                obj6 = myPlayer1.inventory;
            }
            else
            {
                PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                if (playerHealth1 == null)
                {
                    obj6 = myPlayer1.inventory;
                    float real3 = this.damage;
                }
                else
                {
                    Vector3 vector31 = Vector3.zero;
                    float real4 = vector31.z;
                    float real6 = this.damage;
                    float real7 = Vector3.zero.x;
                    float real8 = Vector3.zero.y;
                    Vector3 vector32 = Vector3.zero;
                    (playerHealth1).DamagePlayerExternal(this.damage, 0f, new Vector3 { x = real7, y = real8, z = real4 }, false, "Drowning", (DcFlags)(7), EDamageEffect.None, null);
                    float real9 = MyTime.time + this.damageInterval;
                    this.nextDamageTime = real9;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D99D0 VA: 0x1804D99D0
    public void Update()
    {
        if (PlayerCamera.Instance == null) return;
        if (!this.isCameraUnder)
        {
            if (this.transform.position.y > PlayerCamera.Instance.transform.position.y)
            {
                this.isCameraUnder = true;
                Action<Water> action = Water.A_CameraEnterWater;
                if (action != null) action(this);
            }
        }
        else if (PlayerCamera.Instance.transform.position.y > this.transform.position.y)
        {
            this.isCameraUnder = false;
            Action<Water> action = Water.A_CameraExitWater;
            if (action != null) action(this);
        }
        if (!this.isPlayerUnder)
        {
            Vector3 feetPosition = MyPlayer.Instance.GetFeetPosition();
            if (!(this.transform.position.y - this.threshold > feetPosition.y)) return;
            if (MyTime.time > this.nextDamageTime + 4f)
            {
                PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
                this.damage = (float)Mathf.FloorToInt(Mathf.Clamp((float)playerHealth.maxHp * 0.005f - 1f, 0f, (float)PlayerHealth.maxMaxHp) + 1f);
            }
            this.isPlayerUnder = true;
            if (MyTime.time > this.nextSplashTime && MyPlayer.Instance.playerMovement.fallSpeed < -1f && this.splashFx != null)
            {
                UnityEngine.Object.Instantiate(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                this.nextSplashTime = MyTime.time + this.splashInterval;
            }
            Action<Water> action2 = Water.A_PlayerEnterWater;
            if (action2 != null) action2(this);
            return;
        }
        Vector3 feetPosition2 = MyPlayer.Instance.GetFeetPosition();
        if (!(feetPosition2.y > this.transform.position.y - this.threshold)) return;
        this.isPlayerUnder = false;
        Action<Water> action3 = Water.A_PlayerExitWater;
        if (action3 != null) action3(this);
        if (MyTime.time > this.nextSplashTime && MyPlayer.Instance.playerMovement.fallSpeed > 1f && this.splashFx != null)
        {
            UnityEngine.Object.Instantiate(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
            this.nextSplashTime = MyTime.time + this.splashInterval;
        }
    }
    // RVA: 0x4DA1A0 VA: 0x1804DA1A0
    public Water() : base()
    {
        this.damageInterval = 1.0f;
        this.damage = 1.0f;
        this.threshold = 0.15f;
        this.splashInterval = 1.0f;
        {} return;
    }
}
