using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4858

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class BossLamp : MonoBehaviour
{
    [global::System.NonSerialized] public float chargeTime; // 0x20
    [global::System.NonSerialized] public float chargeProgress; // 0x24
    public Renderer zoneRenderer; // 0x28
    public Renderer lampRenderer; // 0x30
    [global::System.NonSerialized] public MaterialPropertyBlock zonePropertyBlock; // 0x38
    public Color zoneColor; // 0x40
    [global::System.NonSerialized] public Color startColor; // 0x50
    public Material lampPostMaterial; // 0x60
    public Material lampPostMaterialOff; // 0x68
    [global::System.NonSerialized] public float zoneRadius; // 0x70
    public static int numPlayers; // static @0x0
    [global::System.NonSerialized] public bool hasPlayer; // 0x74
    public GameObject minimapIcon; // 0x78
    public GameObject altarIcon; // 0x80
    public Image circleProgress; // 0x88
    public CanvasGroup circleParent; // 0x90
    public AudioSource audioStart; // 0x98
    public AudioSource audioLoop; // 0xa0
    public AudioSource audioComplete; // 0xa8
    public AudioSource audioAbort; // 0xb0
    public GameObject light; // 0xb8
    public GameObject lampExplosionPrefab; // 0xc0
    public EffectPlayer finishedFx; // 0xc8
    public EffectPlayer randomGoOutEffect; // 0xd0
    [global::System.NonSerialized] public bool charging; // 0xd8
    [global::System.NonSerialized] public float pitchStart; // 0xdc
    [global::System.NonSerialized] public float pitchEnd; // 0xe0
    [global::System.NonSerialized] public bool isTurnedOn; // 0xe4
    public static Action A_Activate; // static @0x8
    public static Action A_Deactivate; // static @0x10
    [global::System.NonSerialized] public bool wasLoopAudioPlayingWhenPaused; // 0xe5
    [global::System.NonSerialized] public int randomDeactivateTimeMin; // 0xe8
    [global::System.NonSerialized] public int randomDeactivateTimeMax; // 0xec
    [global::System.NonSerialized] public float timeToDeactivate; // 0xf0
    // RVA: 0x4F7650 VA: 0x1804F7650
    public void Awake()
    {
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
    // RVA: 0x4F7E10 VA: 0x1804F7E10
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
    // RVA: 0x4F8110 VA: 0x1804F8110
    public void Start()
    {
        this.hasPlayer = false;
        this.minimapIcon.transform.rotation = global::WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        this.circleParent.alpha = 0f;
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.startColor = this.zoneColor;
        this.startColor.a = 0f;
        this.zonePropertyBlock.SetColor("_MainColor", new Color(0f, 0f, 0f, 0f));
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
        this.zoneRadius = this.zoneRenderer.gameObject.GetComponent<SphereCollider>().bounds.extents.x + 0.25f;
    }
    // RVA: 0x4F7C50 VA: 0x1804F7C50
    public bool HasPlayer()
    {
        if (this.zoneRenderer == null)
        {
            var obj7 = this.zoneRenderer;
        }
        else
        {
            Transform transform1 = this.zoneRenderer.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    Transform transform2 = myPlayer1.transform;
                    if (transform2 != null)
                    {
                        bool flag2;
                        vector31 = transform2.position;
                        float real4 = vector31.z;
                        float real5 = vector31.y;
                        float real6 = vector31.x;
                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                        if (this.isTurnedOn)
                        {
                            double real7 = (double)((real2 - real5) * (real2 - real5) + (real3 - real6) * (real3 - real6) + (real1 - real4) * (real1 - real4));
                            double real8 = (0f > real7) == true ? Math.Sqrt(real7) : Math.Sqrt(real7);
                            flag2 = (this.zoneRadius > (float)(real8)) == true;
                            float real9 = this.zoneRadius;
                            float real10 = (float)(real8);
                        }
                        else
                        {
                            flag2 = false;
                        }
                        return flag2;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F82E0 VA: 0x1804F82E0
    public void Update()
    {
        float real1;
        object obj7;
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
        bool flag2 = this.charging;
        float real6;
        if (flag2)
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
            float real5 = MyTime.deltaTime / this.chargeTime + real3;
            real6 = MyTime.deltaTime / this.chargeTime + real3;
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
            float real10 = MyTime.deltaTime / (this.chargeTime * 0.25f);
            float real11 = this.chargeTime * 0.25f;
            real6 = real8 - MyTime.deltaTime / (this.chargeTime * 0.25f);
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
            obj7 = this.audioLoop;
        }
        else
        {
            this.audioLoop.pitch = (this.pitchEnd - this.pitchStart) * this.chargeProgress + this.pitchStart;
            if (this.circleProgress == null)
            {
                obj7 = this.circleProgress;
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
                    obj7 = this.zonePropertyBlock;
                    float real17 = this.startColor.r;
                    float real18 = this.startColor.g;
                }
                else
                {
                    float real23 = this.startColor.g;
                    this.zonePropertyBlock.SetColor("_MainColor", new Color { r = real13, g = real14, b = real15, a = real16 });
                    if (this.zoneRenderer == null)
                    {
                        obj7 = this.zoneRenderer;
                    }
                    else
                    {
                        ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                        if (((0f) >= (this.chargeProgress)) == false)
                        {
                            return;
                        }
                        this.chargeProgress = 0.0f;
                        if (this.zoneRenderer == null)
                        {
                            obj7 = this.zoneRenderer;
                        }
                        else
                        {
                            this.zoneRenderer.enabled = false;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F7F60 VA: 0x1804F7F60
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
    // RVA: 0x4F78B0 VA: 0x1804F78B0
    public void Complete()
    {
        unsafe
        {
            object obj3;
            if (this.light == null)
            {
                obj3 = this.light;
            }
            else
            {
                this.light.SetActive(true);
                this.isTurnedOn = true;
                if (this.audioLoop == null)
                {
                    obj3 = this.audioLoop;
                }
                else
                {
                    this.audioLoop.Stop();
                    if (this.audioComplete == null)
                    {
                        obj3 = this.audioComplete;
                    }
                    else
                    {
                        this.audioComplete.Play();
                        if (this.circleParent == null)
                        {
                            obj3 = this.circleParent;
                        }
                        else
                        {
                            this.circleParent.alpha = 0f;
                            if (this.finishedFx == null)
                            {
                                obj3 = this.finishedFx;
                            }
                            else
                            {
                                this.finishedFx.Play();
                                if (this.minimapIcon == null)
                                {
                                    obj3 = this.minimapIcon;
                                }
                                else
                                {
                                    this.minimapIcon.SetActive(false);
                                    if (this.altarIcon == null)
                                    {
                                        obj3 = this.altarIcon;
                                    }
                                    else
                                    {
                                        this.altarIcon.SetActive(false);
                                        GameObject gameObject1 = this.lampExplosionPrefab;
                                        Transform transform1 = this.transform;
                                        if (transform1 != null)
                                        {
                                            Vector3 vector31 = transform1.position;
                                            float real1 = vector31.z;
                                            float real2 = vector31.y;
                                            float real3 = vector31.x;
                                            Quaternion quaternion1 = Quaternion.identity;
                                            float real4 = vector31.x;
                                            float real5 = vector31.y;
                                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real4, y = real5, z = real1 }, quaternion1);
                                            ControllerShaker.Shake(0, 0.4f, 0.2f);
                                            this.ExtendRandomDeactivateTime();
                                            if (this.lampRenderer == null)
                                            {
                                                obj3 = this.lampRenderer;
                                            }
                                            else
                                            {
                                                ((Renderer)(object)(this.lampRenderer)).material = (Material)(object)(this.lampPostMaterial);
                                                if (BossLamp.A_Activate == null)
                                                {
                                                    Action action1 = BossLamp.A_Activate;
                                                }
                                                else
                                                {
                                                    BossLamp.A_Activate.Invoke();
                                                }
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
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F7AD0 VA: 0x1804F7AD0
    public void Deactivate()
    {
        unsafe
        {
            object obj1;
            if (!this.isTurnedOn)
            {
                return;
            }
            this.isTurnedOn = false;
            this.charging = false;
            this.chargeProgress = 0.0f;
            if (this.light == null)
            {
                obj1 = this.light;
            }
            else
            {
                this.light.SetActive(false);
                if (this.zoneRenderer == null)
                {
                    obj1 = this.zoneRenderer;
                }
                else
                {
                    this.zoneRenderer.enabled = false;
                    if (this.lampRenderer == null)
                    {
                        obj1 = this.lampRenderer;
                    }
                    else
                    {
                        ((Renderer)(object)(this.lampRenderer)).material = (Material)(object)(this.lampPostMaterialOff);
                        if (this.randomGoOutEffect == null)
                        {
                            obj1 = this.randomGoOutEffect;
                        }
                        else
                        {
                            this.randomGoOutEffect.Play();
                            if (this.minimapIcon == null)
                            {
                                obj1 = this.minimapIcon;
                            }
                            else
                            {
                                this.minimapIcon.SetActive(true);
                                if (BossLamp.A_Deactivate == null)
                                {
                                    Action action1 = BossLamp.A_Deactivate;
                                    return;
                                }
                                BossLamp.A_Deactivate.Invoke();
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F7FD0 VA: 0x1804F7FD0
    public void OnTriggerEnter()
    {
        object obj1;
        if (this.isTurnedOn)
        {
            return;
        }
        if (this.charging)
        {
            return;
        }
        if (this.circleParent == null)
        {
            obj1 = this.circleParent;
        }
        else
        {
            this.circleParent.alpha = 1.0f;
            if (this.zoneRenderer == null)
            {
                obj1 = this.zoneRenderer;
            }
            else
            {
                this.zoneRenderer.enabled = true;
                this.charging = true;
                if (this.audioLoop == null)
                {
                    obj1 = this.audioLoop;
                }
                else
                {
                    this.audioLoop.pitch = 1.0f;
                    if (this.audioLoop == null)
                    {
                        obj1 = this.audioLoop;
                    }
                    else
                    {
                        this.audioLoop.volume = 1.0f;
                        if (this.audioStart == null)
                        {
                            obj1 = this.audioStart;
                        }
                        else
                        {
                            this.audioStart.Play();
                            if (this.audioLoop == null)
                            {
                                obj1 = this.audioLoop;
                            }
                            else
                            {
                                this.audioLoop.Play(); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F77A0 VA: 0x1804F77A0
    public void FixedUpdate()
    {
        if (this.isTurnedOn)
        {
            if (!(this.HasPlayer()))
            {
                RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
                if ((0.85f > GraveyardBossRoom.darknessLightIntensityMultiplier) != true)
                {
                    float real1 = this.timeToDeactivate;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real2 = real1 - MyTime.fixedDeltaTime;
                    this.timeToDeactivate = real2;
                    if ((0f >= real2) != false)
                    {
                        this.Deactivate();
                    }
                }
            }
        }
    }
    // RVA: 0x4F77A0 VA: 0x1804F77A0
    public void CheckRandomDeactivate()
    {
        if (this.isTurnedOn)
        {
            if (!(this.HasPlayer()))
            {
                RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
                if ((0.85f > GraveyardBossRoom.darknessLightIntensityMultiplier) != true)
                {
                    float real1 = this.timeToDeactivate;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real2 = real1 - MyTime.fixedDeltaTime;
                    this.timeToDeactivate = real2;
                    if ((0f >= real2) != false)
                    {
                        this.Deactivate();
                    }
                }
            }
        }
    }
    // RVA: 0x4F7BC0 VA: 0x1804F7BC0
    public void ExtendRandomDeactivateTime()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
        if (MyRandom.random == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.randomDeactivateTimeMax;
        int num2 = this.randomDeactivateTimeMin;
        int num3 = MyRandom.random.Next(num2, num1);
        this.timeToDeactivate = (float)(num3);
    }
    // RVA: 0x4F80A0 VA: 0x1804F80A0
    public void OnTriggerExit()
    {
        if (this.isTurnedOn)
        {
            this.ExtendRandomDeactivateTime(); return;
        }
        else
        {
            object obj1;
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
                        this.audioLoop.Stop(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F8540 VA: 0x1804F8540
    public BossLamp() : base()
    {
        this.chargeTime = 3.0f;
        this.pitchStart = 0.5f;
        this.pitchEnd = 1.5f;
        this.randomDeactivateTimeMin = 20;
        this.randomDeactivateTimeMax = 75;
        {} return;
    }
}
