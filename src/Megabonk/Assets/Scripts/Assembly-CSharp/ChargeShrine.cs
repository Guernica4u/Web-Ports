using System.Collections.Generic;
using System.Linq;
using TMPro;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4747

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChargeShrine : BaseInteractable
{
    [global::System.NonSerialized] public float chargeTime; // 0x58
    [global::System.NonSerialized] public float currentChargeTime; // 0x5c
    [global::System.NonSerialized] public float chargeProgress; // 0x60
    public Renderer zoneRenderer; // 0x68
    public Renderer meshRenderer; // 0x70
    public Transform runeStone; // 0x78
    [global::System.NonSerialized] public MaterialPropertyBlock zonePropertyBlock; // 0x80
    [global::System.NonSerialized] public MaterialPropertyBlock rendererPropertyBlock; // 0x88
    [global::System.NonSerialized] public Color zoneColor; // 0x90
    [global::System.NonSerialized] public Color startColor; // 0xa0
    public GameObject minimapIcon; // 0xb0
    public Image circleProgress; // 0xb8
    public CanvasGroup circleParent; // 0xc0
    public AudioSource audioStart; // 0xc8
    public AudioSource audioLoop; // 0xd0
    public AudioSource audioComplete; // 0xd8
    public AudioSource audioAbort; // 0xe0
    public GameObject finishParticles; // 0xe8
    public GameObject altarIcon; // 0xf0
    public GameObject healingZone; // 0xf8
    [global::System.NonSerialized] public bool notInterrupted; // 0x100
    public static Action A_ChargeShrineSpawned; // static @0x0
    public static Action<bool> A_Charged; // static @0x8
    [global::System.NonSerialized] public float goldChance; // 0x104
    [global::System.NonSerialized] public bool __field_isGolden; // 0x108
    public Material goldMaterial; // 0x110
    [global::System.NonSerialized] public bool wasLoopAudioPlayingWhenPaused; // 0x118
    [global::System.NonSerialized] public float pitchStart; // 0x11c
    [global::System.NonSerialized] public float pitchEnd; // 0x120
    [global::System.NonSerialized] public bool completed; // 0x124
    [global::System.NonSerialized] public float rewardTime; // 0x128
    [global::System.NonSerialized] public bool rewardGiven; // 0x12c
    public static ChargeShrine lastRewardShrine; // static @0x10
    [global::System.NonSerialized] public bool charging; // 0x12d
    [global::System.NonSerialized] public float volumeWhenExit; // 0x130
    public static string debugName; // static @0x18
    public bool isGolden
    {
        // RVA: 0x4C3450 VA: 0x1804C3450
        get
        {
            return this.__field_isGolden;
        }
        // RVA: 0x4C3460 VA: 0x1804C3460
        set
        {
            this.__field_isGolden = value;
        }
    }
    // RVA: 0x4C1D60 VA: 0x1804C1D60
    public void Awake()
    {
        float real1 = UnityEngine.Random.Range(0f, 1.0f);
        if ((this.goldChance > real1) == true)
        {
            this.__field_isGolden = true;
            if (this.meshRenderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.meshRenderer)).material = (Material)(object)(this.goldMaterial);
        }
        else
        {
            this.__field_isGolden = false;
            float real2 = this.goldChance;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x4C2480 VA: 0x1804C2480
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x4C2A60 VA: 0x1804C2A60
    public void Start()
    {
        base.Start();
        this.minimapIcon.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        this.circleParent.alpha = 0f;
        this.runeStone.localScale = Vector3.zero;
        this.runeStone.gameObject.SetActive(false);
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.zoneColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f, 1f, 1f);
        this.startColor = new Color(this.zoneColor.r, this.zoneColor.g, this.zoneColor.b, 0f);
        this.rendererPropertyBlock = new MaterialPropertyBlock();
        this.meshRenderer.GetPropertyBlock(this.rendererPropertyBlock);
        this.rendererPropertyBlock.SetColor("_EmissionColor", Color.clear);
        this.meshRenderer.SetPropertyBlock(this.rendererPropertyBlock);
        this.zonePropertyBlock.SetColor("_MainColor", Color.clear);
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
        ChargeShrine.A_ChargeShrineSpawned?.Invoke();
    }
    // RVA: 0x4C22A0 VA: 0x1804C22A0
    public void FindChargeTime() { this.currentChargeTime = this.ChargeTimeNow(); }
    // RVA: 0x4C2E20 VA: 0x1804C2E20
    public void Update()
    {
        object obj9;
        float real21;
        if (this.rewardGiven)
        {
            float real1;
            if ((this.chargeProgress >= 1.0f) == true)
            {
                real1 = this.chargeProgress;
                return;
            }
            if (!(this.charging))
            {
                if ((0f >= this.chargeProgress) == true)
                {
                    real1 = this.chargeProgress;
                    return;
                }
            }
            bool flag3 = this.charging;
            float real6;
            if (flag3)
            {
                float real3;
                if (1 != 0)
                {
                    float real2 = this.chargeProgress;
                    real3 = this.chargeProgress;
                }
                else
                {
                    float real4 = this.chargeProgress;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    real3 = real4;
                }
                float real5 = MyTime.deltaTime / this.currentChargeTime + real3;
                real6 = MyTime.deltaTime / this.currentChargeTime + real3;
            }
            else
            {
                float real8;
                if (1 != 0)
                {
                    float real7 = this.chargeProgress;
                    real8 = this.chargeProgress;
                }
                else
                {
                    float real9 = this.chargeProgress;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    real8 = real9;
                }
                float real10 = this.currentChargeTime * 0.25f;
                float real11 = MyTime.deltaTime / (real10);
                real6 = real8 - MyTime.deltaTime / (this.currentChargeTime * 0.25f);
            }
            this.chargeProgress = real6;
            if ((real6 >= 1.0f) == true)
            {
                this.chargeProgress = 1.0f;
                this.Complete();
            }
            else if (((0f) >= (real6)) == false)
            {
            }
            else
            {
                this.chargeProgress = 0.0f;
            }
            if (this.audioLoop == null)
            {
                obj9 = this.audioLoop;
            }
            else
            {
                this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
                if (this.circleProgress == null)
                {
                    obj9 = this.circleProgress;
                }
                else
                {
                    this.circleProgress.fillAmount = this.chargeProgress;
                    float real12 = (0f > this.chargeProgress) == true ? 0f : ((this.chargeProgress) > (1.0f)) == false ? this.chargeProgress : 1.0f;
                    float real13 = (this.zoneColor.r - this.startColor.r) * real12 + this.startColor.r;
                    float real14 = (this.zoneColor.g - this.startColor.g) * real12 + this.startColor.g;
                    float real15 = (this.zoneColor.b - this.startColor.b) * real12 + this.startColor.b;
                    float real16 = (this.zoneColor.a - this.startColor.a) * real12 + this.startColor.a;
                    if (this.zonePropertyBlock == null)
                    {
                        obj9 = this.zonePropertyBlock;
                        float real17 = this.startColor.r;
                        float real18 = this.startColor.g;
                    }
                    else
                    {
                        real21 = real15;
                        float real23 = this.startColor.g;
                        this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real13, g = real14, b = real15, a = real16 });
                        if (this.zoneRenderer == null)
                        {
                            obj9 = this.zoneRenderer;
                        }
                        else
                        {
                            ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                            if (this.meshRenderer == null)
                            {
                                obj9 = this.meshRenderer;
                            }
                            else
                            {
                                ((Renderer)(object)(this.meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                MaterialPropertyBlock materialPropertyBlock1 = this.rendererPropertyBlock;
                                float real24 = this.zoneColor.r * 3.0f * this.chargeProgress;
                                float real25 = this.zoneColor.g * 3.0f * this.chargeProgress;
                                float real26 = this.zoneColor.b * 3.0f * this.chargeProgress;
                                float real27 = this.zoneColor.a * 3.0f * this.chargeProgress;
                                if (materialPropertyBlock1 == null)
                                {
                                    var obj11 = this.chargeProgress;
                                }
                                else
                                {
                                    real21 = real26;
                                    materialPropertyBlock1.SetColor("_EmissionColor", new Color { r = real24, g = real25, b = real26, a = real27 });
                                    if (this.meshRenderer == null)
                                    {
                                        obj9 = this.meshRenderer;
                                    }
                                    else
                                    {
                                        ((Renderer)(object)(this.meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                        if (this.runeStone == null)
                                        {
                                            obj9 = this.runeStone;
                                        }
                                        else
                                        {
                                            Transform transform1 = this.runeStone.transform;
                                            Vector3 vector31 = Vector3.one;
                                            Vector3 vector32 = vector31 * this.chargeProgress;
                                            float real28 = Vector3.one.y * this.chargeProgress;
                                            float real29 = Vector3.one.z * this.chargeProgress;
                                            if (transform1 == null)
                                            {
                                                float real30 = Vector3.one.y;
                                                float real31 = Vector3.one.x;
                                                float real32 = this.chargeProgress;
                                            }
                                            else
                                            {
                                                real21 = real29;
                                                float real33 = (vector31 * this.chargeProgress).x;
                                                Vector3 vector33 = vector31 * this.chargeProgress;
                                                transform1.localScale = new Vector3 { x = real33, y = real28, z = real29 };
                                                if (((0f) >= (this.chargeProgress)) == false)
                                                {
                                                    return;
                                                }
                                                this.chargeProgress = 0.0f;
                                                if (this.zoneRenderer == null)
                                                {
                                                    obj9 = this.zoneRenderer;
                                                }
                                                else
                                                {
                                                    this.zoneRenderer.enabled = false;
                                                    if (this.runeStone == null)
                                                    {
                                                        obj9 = this.runeStone;
                                                    }
                                                    else
                                                    {
                                                        Transform transform2 = this.runeStone.transform;
                                                        if (transform2 != null)
                                                        {
                                                            Vector3 vector34 = Vector3.zero;
                                                            real21 = vector34.z;
                                                            float real34 = Vector3.zero.x;
                                                            float real35 = Vector3.zero.y;
                                                            Vector3 vector35 = Vector3.zero;
                                                            transform2.localScale = new Vector3 { x = real34, y = real35, z = real21 };
                                                            if (this.runeStone == null)
                                                            {
                                                                obj9 = this.runeStone;
                                                            }
                                                            else
                                                            {
                                                                GameObject gameObject1 = this.runeStone.gameObject;
                                                                if (gameObject1 != null)
                                                                {
                                                                    gameObject1.SetActive(false);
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
                }
            }
        }
        else if (!(this.completed))
        {
            float real36;
            if ((this.chargeProgress >= 1.0f) == true)
            {
                real36 = this.chargeProgress;
                return;
            }
            if (!(this.charging))
            {
                if ((0f >= this.chargeProgress) == true)
                {
                    real36 = this.chargeProgress;
                    return;
                }
            }
            bool flag6 = this.charging;
            float real41;
            if (flag6)
            {
                float real38;
                if (1 != 0)
                {
                    float real37 = this.chargeProgress;
                    real38 = this.chargeProgress;
                }
                else
                {
                    float real39 = this.chargeProgress;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    real38 = real39;
                }
                float real40 = MyTime.deltaTime / this.currentChargeTime + real38;
                real41 = MyTime.deltaTime / this.currentChargeTime + real38;
            }
            else
            {
                float real43;
                if (1 != 0)
                {
                    float real42 = this.chargeProgress;
                    real43 = this.chargeProgress;
                }
                else
                {
                    float real44 = this.chargeProgress;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    real43 = real44;
                }
                float real45 = this.currentChargeTime * 0.25f;
                float real46 = MyTime.deltaTime / (real45);
                real41 = real43 - MyTime.deltaTime / (this.currentChargeTime * 0.25f);
            }
            this.chargeProgress = real41;
            if ((real41 >= 1.0f) == true)
            {
                this.chargeProgress = 1.0f;
                this.Complete();
            }
            else if (((0f) >= (real41)) == false)
            {
            }
            else
            {
                this.chargeProgress = 0.0f;
            }
            if (this.audioLoop == null)
            {
                obj9 = this.audioLoop;
            }
            else
            {
                this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
                if (this.circleProgress == null)
                {
                    obj9 = this.circleProgress;
                }
                else
                {
                    this.circleProgress.fillAmount = this.chargeProgress;
                    float real47 = (0f > this.chargeProgress) == true ? 0f : ((this.chargeProgress) > (1.0f)) == false ? this.chargeProgress : 1.0f;
                    float real48 = (this.zoneColor.r - this.startColor.r) * real47 + this.startColor.r;
                    float real49 = (this.zoneColor.g - this.startColor.g) * real47 + this.startColor.g;
                    float real50 = (this.zoneColor.b - this.startColor.b) * real47 + this.startColor.b;
                    float real51 = (this.zoneColor.a - this.startColor.a) * real47 + this.startColor.a;
                    if (this.zonePropertyBlock == null)
                    {
                        obj9 = this.zonePropertyBlock;
                        float real52 = this.startColor.r;
                        float real53 = this.startColor.g;
                    }
                    else
                    {
                        real21 = real50;
                        float real54 = this.startColor.g;
                        this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real48, g = real49, b = real50, a = real51 });
                        if (this.zoneRenderer == null)
                        {
                            obj9 = this.zoneRenderer;
                        }
                        else
                        {
                            ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                            if (this.meshRenderer == null)
                            {
                                obj9 = this.meshRenderer;
                            }
                            else
                            {
                                ((Renderer)(object)(this.meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                MaterialPropertyBlock materialPropertyBlock2 = this.rendererPropertyBlock;
                                float real55 = this.zoneColor.r * 3.0f * this.chargeProgress;
                                float real56 = this.zoneColor.g * 3.0f * this.chargeProgress;
                                float real57 = this.zoneColor.b * 3.0f * this.chargeProgress;
                                float real58 = this.zoneColor.a * 3.0f * this.chargeProgress;
                                if (materialPropertyBlock2 == null)
                                {
                                    var obj21 = this.chargeProgress;
                                }
                                else
                                {
                                    real21 = real57;
                                    materialPropertyBlock2.SetColor("_EmissionColor", new Color { r = real55, g = real56, b = real57, a = real58 });
                                    if (this.meshRenderer == null)
                                    {
                                        obj9 = this.meshRenderer;
                                    }
                                    else
                                    {
                                        ((Renderer)(object)(this.meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                        if (this.runeStone == null)
                                        {
                                            obj9 = this.runeStone;
                                        }
                                        else
                                        {
                                            Transform transform3 = this.runeStone.transform;
                                            Vector3 vector36 = Vector3.one;
                                            Vector3 vector37 = vector36 * this.chargeProgress;
                                            float real59 = Vector3.one.y * this.chargeProgress;
                                            float real60 = Vector3.one.z * this.chargeProgress;
                                            if (transform3 == null)
                                            {
                                                float real61 = Vector3.one.y;
                                                float real62 = Vector3.one.x;
                                                float real63 = this.chargeProgress;
                                            }
                                            else
                                            {
                                                real21 = real60;
                                                float real64 = (vector36 * this.chargeProgress).x;
                                                Vector3 vector38 = vector36 * this.chargeProgress;
                                                transform3.localScale = new Vector3 { x = real64, y = real59, z = real60 };
                                                if (((0f) >= (this.chargeProgress)) == false)
                                                {
                                                    return;
                                                }
                                                this.chargeProgress = 0.0f;
                                                if (this.zoneRenderer == null)
                                                {
                                                    obj9 = this.zoneRenderer;
                                                }
                                                else
                                                {
                                                    this.zoneRenderer.enabled = false;
                                                    if (this.runeStone == null)
                                                    {
                                                        obj9 = this.runeStone;
                                                    }
                                                    else
                                                    {
                                                        Transform transform4 = this.runeStone.transform;
                                                        if (transform4 != null)
                                                        {
                                                            Vector3 vector39 = Vector3.zero;
                                                            real21 = vector39.z;
                                                            float real65 = Vector3.zero.x;
                                                            float real66 = Vector3.zero.y;
                                                            Vector3 vector310 = Vector3.zero;
                                                            transform4.localScale = new Vector3 { x = real65, y = real66, z = real21 };
                                                            if (this.runeStone == null)
                                                            {
                                                                obj9 = this.runeStone;
                                                            }
                                                            else
                                                            {
                                                                GameObject gameObject2 = this.runeStone.gameObject;
                                                                if (gameObject2 != null)
                                                                {
                                                                    gameObject2.SetActive(false);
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
                }
            }
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real67 = MyTime.time;
            if (((real67) >= (this.rewardTime)) == false)
            {
                float real68;
                if ((this.chargeProgress >= 1.0f) == true)
                {
                    real68 = this.chargeProgress;
                    return;
                }
                if (!(this.charging))
                {
                    if ((0f >= this.chargeProgress) == true)
                    {
                        real68 = this.chargeProgress;
                        return;
                    }
                }
                bool flag8 = this.charging;
                float real73;
                if (flag8)
                {
                    float real70;
                    if (1 != 0)
                    {
                        float real69 = this.chargeProgress;
                        real70 = this.chargeProgress;
                    }
                    else
                    {
                        float real71 = this.chargeProgress;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        real70 = real71;
                    }
                    float real72 = MyTime.deltaTime / this.currentChargeTime + real70;
                    real73 = MyTime.deltaTime / this.currentChargeTime + real70;
                }
                else
                {
                    float real75;
                    if (1 != 0)
                    {
                        float real74 = this.chargeProgress;
                        real75 = this.chargeProgress;
                    }
                    else
                    {
                        float real76 = this.chargeProgress;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        real75 = real76;
                    }
                    float real77 = this.currentChargeTime * 0.25f;
                    float real78 = MyTime.deltaTime / (real77);
                    real73 = real75 - MyTime.deltaTime / (this.currentChargeTime * 0.25f);
                }
                this.chargeProgress = real73;
                if ((real73 >= 1.0f) == true)
                {
                    this.chargeProgress = 1.0f;
                    this.Complete();
                }
                else if (((0f) >= (real73)) == false)
                {
                }
                else
                {
                    this.chargeProgress = 0.0f;
                }
                if (this.audioLoop == null)
                {
                    obj9 = this.audioLoop;
                }
                else
                {
                    this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
                    if (this.circleProgress == null)
                    {
                        obj9 = this.circleProgress;
                    }
                    else
                    {
                        this.circleProgress.fillAmount = this.chargeProgress;
                        float real79 = (0f > this.chargeProgress) == true ? 0f : ((this.chargeProgress) > (1.0f)) == false ? this.chargeProgress : 1.0f;
                        float real80 = (this.zoneColor.r - this.startColor.r) * real79 + this.startColor.r;
                        float real81 = (this.zoneColor.g - this.startColor.g) * real79 + this.startColor.g;
                        float real82 = (this.zoneColor.b - this.startColor.b) * real79 + this.startColor.b;
                        float real83 = (this.zoneColor.a - this.startColor.a) * real79 + this.startColor.a;
                        if (this.zonePropertyBlock == null)
                        {
                            obj9 = this.zonePropertyBlock;
                            float real84 = this.startColor.r;
                            float real85 = this.startColor.g;
                        }
                        else
                        {
                            real21 = real82;
                            float real86 = this.startColor.g;
                            this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real80, g = real81, b = real82, a = real83 });
                            if (this.zoneRenderer == null)
                            {
                                obj9 = this.zoneRenderer;
                            }
                            else
                            {
                                ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                                if (this.meshRenderer == null)
                                {
                                    obj9 = this.meshRenderer;
                                }
                                else
                                {
                                    ((Renderer)(object)(this.meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                    MaterialPropertyBlock materialPropertyBlock3 = this.rendererPropertyBlock;
                                    float real87 = this.zoneColor.r * 3.0f * this.chargeProgress;
                                    float real88 = this.zoneColor.g * 3.0f * this.chargeProgress;
                                    float real89 = this.zoneColor.b * 3.0f * this.chargeProgress;
                                    float real90 = this.zoneColor.a * 3.0f * this.chargeProgress;
                                    if (materialPropertyBlock3 == null)
                                    {
                                        var obj31 = this.chargeProgress;
                                    }
                                    else
                                    {
                                        real21 = real89;
                                        materialPropertyBlock3.SetColor("_EmissionColor", new Color { r = real87, g = real88, b = real89, a = real90 });
                                        if (this.meshRenderer == null)
                                        {
                                            obj9 = this.meshRenderer;
                                        }
                                        else
                                        {
                                            ((Renderer)(object)(this.meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                            if (this.runeStone == null)
                                            {
                                                obj9 = this.runeStone;
                                            }
                                            else
                                            {
                                                Transform transform5 = this.runeStone.transform;
                                                Vector3 vector311 = Vector3.one;
                                                Vector3 vector312 = vector311 * this.chargeProgress;
                                                float real91 = Vector3.one.y * this.chargeProgress;
                                                float real92 = Vector3.one.z * this.chargeProgress;
                                                if (transform5 == null)
                                                {
                                                    float real93 = Vector3.one.y;
                                                    float real94 = Vector3.one.x;
                                                    float real95 = this.chargeProgress;
                                                }
                                                else
                                                {
                                                    real21 = real92;
                                                    float real96 = (vector311 * this.chargeProgress).x;
                                                    Vector3 vector313 = vector311 * this.chargeProgress;
                                                    transform5.localScale = new Vector3 { x = real96, y = real91, z = real92 };
                                                    if (((0f) >= (this.chargeProgress)) == false)
                                                    {
                                                        return;
                                                    }
                                                    this.chargeProgress = 0.0f;
                                                    if (this.zoneRenderer == null)
                                                    {
                                                        obj9 = this.zoneRenderer;
                                                    }
                                                    else
                                                    {
                                                        this.zoneRenderer.enabled = false;
                                                        if (this.runeStone == null)
                                                        {
                                                            obj9 = this.runeStone;
                                                        }
                                                        else
                                                        {
                                                            Transform transform6 = this.runeStone.transform;
                                                            if (transform6 != null)
                                                            {
                                                                Vector3 vector314 = Vector3.zero;
                                                                real21 = vector314.z;
                                                                float real97 = Vector3.zero.x;
                                                                float real98 = Vector3.zero.y;
                                                                Vector3 vector315 = Vector3.zero;
                                                                transform6.localScale = new Vector3 { x = real97, y = real98, z = real21 };
                                                                if (this.runeStone == null)
                                                                {
                                                                    obj9 = this.runeStone;
                                                                }
                                                                else
                                                                {
                                                                    GameObject gameObject3 = this.runeStone.gameObject;
                                                                    if (gameObject3 != null)
                                                                    {
                                                                        gameObject3.SetActive(false);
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
                    }
                }
            }
            else if (this.rewardGiven)
            {
                float real99;
                if ((this.chargeProgress >= 1.0f) == true)
                {
                    real99 = this.chargeProgress;
                    return;
                }
                if (!(this.charging))
                {
                    if ((0f >= this.chargeProgress) == true)
                    {
                        real99 = this.chargeProgress;
                        return;
                    }
                }
                bool flag11 = this.charging;
                float real104;
                if (flag11)
                {
                    float real101;
                    if (1 != 0)
                    {
                        float real100 = this.chargeProgress;
                        real101 = this.chargeProgress;
                    }
                    else
                    {
                        float real102 = this.chargeProgress;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        real101 = real102;
                    }
                    float real103 = MyTime.deltaTime / this.currentChargeTime + real101;
                    real104 = MyTime.deltaTime / this.currentChargeTime + real101;
                }
                else
                {
                    float real106;
                    if (1 != 0)
                    {
                        float real105 = this.chargeProgress;
                        real106 = this.chargeProgress;
                    }
                    else
                    {
                        float real107 = this.chargeProgress;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        real106 = real107;
                    }
                    float real108 = this.currentChargeTime * 0.25f;
                    float real109 = MyTime.deltaTime / (real108);
                    real104 = real106 - MyTime.deltaTime / (this.currentChargeTime * 0.25f);
                }
                this.chargeProgress = real104;
                if ((real104 >= 1.0f) == true)
                {
                    this.chargeProgress = 1.0f;
                    this.Complete();
                }
                else if (((0f) >= (real104)) == false)
                {
                }
                else
                {
                    this.chargeProgress = 0.0f;
                }
                if (this.audioLoop == null)
                {
                    obj9 = this.audioLoop;
                }
                else
                {
                    this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
                    if (this.circleProgress == null)
                    {
                        obj9 = this.circleProgress;
                    }
                    else
                    {
                        this.circleProgress.fillAmount = this.chargeProgress;
                        float real110 = (0f > this.chargeProgress) == true ? 0f : ((this.chargeProgress) > (1.0f)) == false ? this.chargeProgress : 1.0f;
                        float real111 = (this.zoneColor.r - this.startColor.r) * real110 + this.startColor.r;
                        float real112 = (this.zoneColor.g - this.startColor.g) * real110 + this.startColor.g;
                        float real113 = (this.zoneColor.b - this.startColor.b) * real110 + this.startColor.b;
                        float real114 = (this.zoneColor.a - this.startColor.a) * real110 + this.startColor.a;
                        if (this.zonePropertyBlock == null)
                        {
                            obj9 = this.zonePropertyBlock;
                            float real115 = this.startColor.r;
                            float real116 = this.startColor.g;
                        }
                        else
                        {
                            real21 = real113;
                            float real117 = this.startColor.g;
                            this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real111, g = real112, b = real113, a = real114 });
                            if (this.zoneRenderer == null)
                            {
                                obj9 = this.zoneRenderer;
                            }
                            else
                            {
                                ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                                if (this.meshRenderer == null)
                                {
                                    obj9 = this.meshRenderer;
                                }
                                else
                                {
                                    ((Renderer)(object)(this.meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                    MaterialPropertyBlock materialPropertyBlock4 = this.rendererPropertyBlock;
                                    float real118 = this.zoneColor.r * 3.0f * this.chargeProgress;
                                    float real119 = this.zoneColor.g * 3.0f * this.chargeProgress;
                                    float real120 = this.zoneColor.b * 3.0f * this.chargeProgress;
                                    float real121 = this.zoneColor.a * 3.0f * this.chargeProgress;
                                    if (materialPropertyBlock4 == null)
                                    {
                                        var obj41 = this.chargeProgress;
                                    }
                                    else
                                    {
                                        real21 = real120;
                                        materialPropertyBlock4.SetColor("_EmissionColor", new Color { r = real118, g = real119, b = real120, a = real121 });
                                        if (this.meshRenderer == null)
                                        {
                                            obj9 = this.meshRenderer;
                                        }
                                        else
                                        {
                                            ((Renderer)(object)(this.meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                            if (this.runeStone == null)
                                            {
                                                obj9 = this.runeStone;
                                            }
                                            else
                                            {
                                                Transform transform7 = this.runeStone.transform;
                                                Vector3 vector316 = Vector3.one;
                                                Vector3 vector317 = vector316 * this.chargeProgress;
                                                float real122 = Vector3.one.y * this.chargeProgress;
                                                float real123 = Vector3.one.z * this.chargeProgress;
                                                if (transform7 == null)
                                                {
                                                    float real124 = Vector3.one.y;
                                                    float real125 = Vector3.one.x;
                                                    float real126 = this.chargeProgress;
                                                }
                                                else
                                                {
                                                    real21 = real123;
                                                    float real127 = (vector316 * this.chargeProgress).x;
                                                    Vector3 vector318 = vector316 * this.chargeProgress;
                                                    transform7.localScale = new Vector3 { x = real127, y = real122, z = real123 };
                                                    if (((0f) >= (this.chargeProgress)) == false)
                                                    {
                                                        return;
                                                    }
                                                    this.chargeProgress = 0.0f;
                                                    if (this.zoneRenderer == null)
                                                    {
                                                        obj9 = this.zoneRenderer;
                                                    }
                                                    else
                                                    {
                                                        this.zoneRenderer.enabled = false;
                                                        if (this.runeStone == null)
                                                        {
                                                            obj9 = this.runeStone;
                                                        }
                                                        else
                                                        {
                                                            Transform transform8 = this.runeStone.transform;
                                                            if (transform8 != null)
                                                            {
                                                                Vector3 vector319 = Vector3.zero;
                                                                real21 = vector319.z;
                                                                float real128 = Vector3.zero.x;
                                                                float real129 = Vector3.zero.y;
                                                                Vector3 vector320 = Vector3.zero;
                                                                transform8.localScale = new Vector3 { x = real128, y = real129, z = real21 };
                                                                if (this.runeStone == null)
                                                                {
                                                                    obj9 = this.runeStone;
                                                                }
                                                                else
                                                                {
                                                                    GameObject gameObject4 = this.runeStone.gameObject;
                                                                    if (gameObject4 != null)
                                                                    {
                                                                        gameObject4.SetActive(false);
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
                    }
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
                ChargeShrine.lastRewardShrine = this;
                this.rewardGiven = true;
                if (UiManager.Instance == null)
                {
                    obj9 = UiManager.Instance;
                }
                else
                {
                    EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                    if (encounterWindows1 != null)
                    {
                        float real130;
                        encounterWindows1.AddEncounter(EEncounter.RandomStats);
                        if ((this.chargeProgress >= 1.0f) == true)
                        {
                            real130 = this.chargeProgress;
                            return;
                        }
                        if (!(this.charging))
                        {
                            if ((0f >= this.chargeProgress) == true)
                            {
                                real130 = this.chargeProgress;
                                return;
                            }
                        }
                        bool flag13 = this.charging;
                        float real135;
                        if (flag13)
                        {
                            float real132;
                            if (1 != 0)
                            {
                                float real131 = this.chargeProgress;
                                real132 = this.chargeProgress;
                            }
                            else
                            {
                                float real133 = this.chargeProgress;
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                real132 = real133;
                            }
                            float real134 = MyTime.deltaTime / this.currentChargeTime + real132;
                            real135 = MyTime.deltaTime / this.currentChargeTime + real132;
                        }
                        else
                        {
                            float real137;
                            if (1 != 0)
                            {
                                float real136 = this.chargeProgress;
                                real137 = this.chargeProgress;
                            }
                            else
                            {
                                float real138 = this.chargeProgress;
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                real137 = real138;
                            }
                            float real139 = this.currentChargeTime * 0.25f;
                            float real140 = MyTime.deltaTime / (real139);
                            real135 = real137 - MyTime.deltaTime / (this.currentChargeTime * 0.25f);
                        }
                        this.chargeProgress = real135;
                        if ((real135 >= 1.0f) == true)
                        {
                            this.chargeProgress = 1.0f;
                            this.Complete();
                        }
                        else if (((0f) >= (real135)) == false)
                        {
                        }
                        else
                        {
                            this.chargeProgress = 0.0f;
                        }
                        if (this.audioLoop == null)
                        {
                            obj9 = this.audioLoop;
                        }
                        else
                        {
                            this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
                            if (this.circleProgress == null)
                            {
                                obj9 = this.circleProgress;
                            }
                            else
                            {
                                this.circleProgress.fillAmount = this.chargeProgress;
                                float real141 = (0f > this.chargeProgress) == true ? 0f : ((this.chargeProgress) > (1.0f)) == false ? this.chargeProgress : 1.0f;
                                float real142 = (this.zoneColor.r - this.startColor.r) * real141 + this.startColor.r;
                                float real143 = (this.zoneColor.g - this.startColor.g) * real141 + this.startColor.g;
                                float real144 = (this.zoneColor.b - this.startColor.b) * real141 + this.startColor.b;
                                float real145 = (this.zoneColor.a - this.startColor.a) * real141 + this.startColor.a;
                                if (this.zonePropertyBlock == null)
                                {
                                    obj9 = this.zonePropertyBlock;
                                    float real146 = this.startColor.r;
                                    float real147 = this.startColor.g;
                                }
                                else
                                {
                                    real21 = real144;
                                    float real148 = this.startColor.g;
                                    this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real142, g = real143, b = real144, a = real145 });
                                    if (this.zoneRenderer == null)
                                    {
                                        obj9 = this.zoneRenderer;
                                    }
                                    else
                                    {
                                        ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                                        if (this.meshRenderer == null)
                                        {
                                            obj9 = this.meshRenderer;
                                        }
                                        else
                                        {
                                            ((Renderer)(object)(this.meshRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                            MaterialPropertyBlock materialPropertyBlock5 = this.rendererPropertyBlock;
                                            float real149 = this.zoneColor.r * 3.0f * this.chargeProgress;
                                            float real150 = this.zoneColor.g * 3.0f * this.chargeProgress;
                                            float real151 = this.zoneColor.b * 3.0f * this.chargeProgress;
                                            float real152 = this.zoneColor.a * 3.0f * this.chargeProgress;
                                            if (materialPropertyBlock5 == null)
                                            {
                                                var obj52 = this.chargeProgress;
                                            }
                                            else
                                            {
                                                real21 = real151;
                                                materialPropertyBlock5.SetColor("_EmissionColor", new Color { r = real149, g = real150, b = real151, a = real152 });
                                                if (this.meshRenderer == null)
                                                {
                                                    obj9 = this.meshRenderer;
                                                }
                                                else
                                                {
                                                    ((Renderer)(object)(this.meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.rendererPropertyBlock));
                                                    if (this.runeStone == null)
                                                    {
                                                        obj9 = this.runeStone;
                                                    }
                                                    else
                                                    {
                                                        Transform transform9 = this.runeStone.transform;
                                                        Vector3 vector321 = Vector3.one;
                                                        Vector3 vector322 = vector321 * this.chargeProgress;
                                                        float real153 = Vector3.one.y * this.chargeProgress;
                                                        float real154 = Vector3.one.z * this.chargeProgress;
                                                        if (transform9 == null)
                                                        {
                                                            float real155 = Vector3.one.y;
                                                            float real156 = Vector3.one.x;
                                                            float real157 = this.chargeProgress;
                                                        }
                                                        else
                                                        {
                                                            real21 = real154;
                                                            float real158 = (vector321 * this.chargeProgress).x;
                                                            Vector3 vector323 = vector321 * this.chargeProgress;
                                                            transform9.localScale = new Vector3 { x = real158, y = real153, z = real154 };
                                                            if (((0f) >= (this.chargeProgress)) == false)
                                                            {
                                                                return;
                                                            }
                                                            this.chargeProgress = 0.0f;
                                                            if (this.zoneRenderer == null)
                                                            {
                                                                obj9 = this.zoneRenderer;
                                                            }
                                                            else
                                                            {
                                                                this.zoneRenderer.enabled = false;
                                                                if (this.runeStone == null)
                                                                {
                                                                    obj9 = this.runeStone;
                                                                }
                                                                else
                                                                {
                                                                    Transform transform10 = this.runeStone.transform;
                                                                    if (transform10 != null)
                                                                    {
                                                                        Vector3 vector324 = Vector3.zero;
                                                                        real21 = vector324.z;
                                                                        float real159 = Vector3.zero.x;
                                                                        float real160 = Vector3.zero.y;
                                                                        Vector3 vector325 = Vector3.zero;
                                                                        transform10.localScale = new Vector3 { x = real159, y = real160, z = real21 };
                                                                        if (this.runeStone == null)
                                                                        {
                                                                            obj9 = this.runeStone;
                                                                        }
                                                                        else
                                                                        {
                                                                            GameObject gameObject5 = this.runeStone.gameObject;
                                                                            if (gameObject5 != null)
                                                                            {
                                                                                gameObject5.SetActive(false);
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
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C25D0 VA: 0x1804C25D0
    public void OnPause(bool paused)
    {
        if (!(paused))
        {
            if (this.wasLoopAudioPlayingWhenPaused == paused)
            {
                return;
            }
            if (this.audioLoop != null)
            {
                this.audioLoop.Play(); return;
            }
        }
        else if (this.audioLoop != null)
        {
            bool flag1 = this.audioLoop.isPlaying;
            this.wasLoopAudioPlayingWhenPaused = flag1;
            if (this.audioLoop != null)
            {
                this.audioLoop.Pause(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C1F00 VA: 0x1804C1F00
    public void Complete()
    {
        this.completed = true;
        this.audioLoop.Stop();
        this.audioComplete.Play();
        this.zoneRenderer.enabled = false;
        this.circleParent.alpha = 0f;
        ParticleSystem.MainModule main = UnityEngine.Object.Instantiate(this.finishParticles, this.transform.position, Quaternion.identity).GetComponent<ParticleSystem>().main;
        main.startColor = this.zoneColor;
        this.Invoke("ScorePopup", 0.2f);
        this.rewardTime = MyTime.time + 0.5f;
        this.minimapIcon.SetActive(false);
        this.altarIcon.SetActive(false);
        ControllerShaker.Shake(0, 0.4f, 0.2f);
        if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Beacon) is ItemBeacon)
        {
            this.healingZone.transform.SetParent(null);
            this.healingZone.SetActive(true);
        }
        ChargeShrine.A_Charged?.Invoke(this.notInterrupted);
    }
    // RVA: 0x4C29A0 VA: 0x1804C29A0
    public void ScorePopup()
    {
        if (UiManager.Instance == null)
        {
            var obj3 = UiManager.Instance;
        }
        else
        {
            ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
            string text1 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", "POPUP_SHRINE");
            if (scoreUi1 != null)
            {
                float real1 = 1.0f;
                scoreUi1.AddScore(text1, "+1", true, true, real1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C28D0 VA: 0x1804C28D0
    public void Reward()
    {
        if (this.rewardGiven)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
        ChargeShrine.lastRewardShrine = this;
        this.rewardGiven = true;
        if (UiManager.Instance == null)
        {
            var obj1 = UiManager.Instance;
        }
        else
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 != null)
            {
                encounterWindows1.AddEncounter(EEncounter.RandomStats); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C2640 VA: 0x1804C2640
    public void OnTriggerEnter()
    {
        if (this.completed || this.charging) return;
        this.circleParent.alpha = 1f;
        this.zoneRenderer.enabled = true;
        this.charging = true;
        this.audioLoop.pitch = 1f;
        this.audioLoop.volume = 1f;
        this.audioStart.Play();
        this.audioLoop.Play();
        this.runeStone.gameObject.SetActive(true);
        this.currentChargeTime = this.ChargeTimeNow();
    }
    // RVA: 0x4C2860 VA: 0x1804C2860
    public void OnTriggerExit()
    {
        object obj1;
        if (this.completed)
        {
            return;
        }
        if (this.circleParent == null)
        {
            obj1 = this.circleParent;
        }
        else
        {
            this.circleParent.alpha = 0f;
            this.charging = false;
            if (this.audioAbort == null)
            {
                obj1 = this.audioAbort;
            }
            else
            {
                this.audioAbort.Play();
                if (this.audioLoop == null)
                {
                    obj1 = this.audioLoop;
                }
                else
                {
                    this.audioLoop.Stop();
                    this.notInterrupted = false;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 4
    public override bool Interact()
    {
        return false;
    }
    // RVA: 0x4C2450 VA: 0x1804C2450 Slot: 5
    public override string GetInteractString()
    {
        return "";
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 7
    public override bool CanInteract()
    {
        return false;
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4C2400 VA: 0x1804C2400 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
        return ChargeShrine.debugName;
    }
    // RVA: 0x4C3410 VA: 0x1804C3410
    public ChargeShrine() : base()
    {
        this.chargeTime = 5.0f;
        this.currentChargeTime = 5.0f;
        this.notInterrupted = true;
        this.goldChance = 0.008f;
        this.pitchStart = 0.5f;
        this.pitchEnd = 1.5f;
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4C33A0 VA: 0x1804C33A0
    static ChargeShrine()
    {
        ChargeShrine.debugName = "Charge Shrines";
    }
}
