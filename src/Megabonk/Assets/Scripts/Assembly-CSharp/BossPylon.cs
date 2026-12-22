using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4746

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class BossPylon : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 startPosition; // 0x20
    [global::System.NonSerialized] public float chargeTime; // 0x2c
    [global::System.NonSerialized] public float chargeProgress; // 0x30
    [global::System.NonSerialized] public MaterialPropertyBlock zonePropertyBlock; // 0x38
    public Renderer zoneRenderer; // 0x40
    [global::System.NonSerialized] public Color zoneColor; // 0x48
    [global::System.NonSerialized] public Color startColor; // 0x58
    public GameObject minimapIcon; // 0x68
    public Image circleProgress; // 0x70
    public CanvasGroup circleParent; // 0x78
    public AudioSource audioStart; // 0x80
    public AudioSource audioLoop; // 0x88
    public AudioSource audioComplete; // 0x90
    public AudioSource audioAbort; // 0x98
    public GameObject finishParticles; // 0xa0
    public GameObject altarIcon; // 0xa8
    public static Action<BossPylon> A_Charged; // static @0x0
    [global::System.NonSerialized] public Enemy boss; // 0xb0
    public LineRenderer laser; // 0xb8
    [global::System.NonSerialized] public int arcPointCount; // 0xc0
    [global::System.NonSerialized] public float arcHeight; // 0xc4
    [global::System.NonSerialized] public float moveTime; // 0xc8
    [global::System.NonSerialized] public Vector3 fromPos; // 0xcc
    [global::System.NonSerialized] public Vector3 toPos; // 0xd8
    public ParticleSystem moveFx; // 0xe8
    [global::System.NonSerialized] public float height; // 0xf0
    [global::System.NonSerialized] public float moveOverSeconds; // 0xf4
    [global::System.NonSerialized] public bool burying; // 0xf8
    [global::System.NonSerialized] public float currentChargeTime; // 0xfc
    [global::System.NonSerialized] public bool wasLoopAudioPlayingWhenPaused; // 0x100
    [global::System.NonSerialized] public float pitchStart; // 0x104
    [global::System.NonSerialized] public float pitchEnd; // 0x108
    [global::System.NonSerialized] public bool completed; // 0x10c
    [global::System.NonSerialized] public bool charging; // 0x10d
    [global::System.NonSerialized] public float volumeWhenExit; // 0x110
    // RVA: 0x4C15A0 VA: 0x1804C15A0
    public void Set(Enemy enemy)
    {
        unsafe
        {
            object obj12;
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                goto L_1804c19d1;
            }
            L_1804c19d0:
            throw new NullReferenceException();
            L_1804c19d1:
            gameObject1.SetActive(true);
            float real1 = (this.startPosition.x - Vector3.zero.x) * (this.startPosition.x - Vector3.zero.x);
            float real2 = (this.startPosition.z - Vector3.zero.z) * (this.startPosition.z - Vector3.zero.z);
            float real3 = (this.startPosition.y - Vector3.zero.y) * (this.startPosition.y - Vector3.zero.y) + real1 + real2;
            if (((9.9999994e-11f) > (real3)) != false)
            {
                float real4 = (this.startPosition.x - Vector3.zero.x) * (this.startPosition.x - Vector3.zero.x);
                float real5 = (this.startPosition.z - Vector3.zero.z) * (this.startPosition.z - Vector3.zero.z);
                Transform transform1 = this.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real6 = vector31.x;
                float real7 = vector31.x;
                float real8 = vector31.y;
                float real9 = vector31.y;
                this.startPosition.x = real7;
                this.startPosition.y = real9;
                float real10 = vector31.z;
                this.startPosition.z = real10;
            }
            if (this.moveFx == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = this.moveFx.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            global::WebPort.Raw.SetParent(transform2, null);
            if (this.moveFx == null)
            {
                throw new NullReferenceException();
            }
            Transform transform3 = this.moveFx.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            float real11 = this.startPosition.z;
            float real12 = this.startPosition.x;
            float real13 = this.startPosition.x;
            float real14 = this.startPosition.y;
            float real15 = this.startPosition.x;
            float real16 = this.startPosition.y;
            transform3.position = new Vector3 { x = real13, y = real14, z = real11 };
            this.boss = enemy;
            this.completed = false;
            if (this.laser == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.laser.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(true);
            if (this.minimapIcon == null)
            {
                throw new NullReferenceException();
            }
            this.minimapIcon.SetActive(true);
            if (this.altarIcon == null)
            {
                throw new NullReferenceException();
            }
            this.altarIcon.SetActive(true);
            this.burying = false;
            if (this.circleParent == null)
            {
                throw new NullReferenceException();
            }
            this.circleParent.alpha = 0f;
            MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
            this.zonePropertyBlock = materialPropertyBlock1;
            if (this.zoneRenderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.zoneRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
            this.zoneColor.r = 0.0f;
            this.zoneColor.g = 1.0f;
            this.zoneColor.b = 1.0f;
            MaterialPropertyBlock materialPropertyBlock2 = this.zonePropertyBlock;
            { this.zoneColor.a = 1f; this.startColor.r = default; }
            float real17 = this.zoneColor.g;
            this.startColor.g = real17;
            float real18 = this.zoneColor.b;
            this.startColor.b = real18;
            this.startColor.a = 0.0f;
            if (materialPropertyBlock2 == null)
            {
                throw new NullReferenceException();
            }
            real12 = 0f;
            materialPropertyBlock2.SetColor("_MainColor", new Color(0.0f, 0.0f, 0.0f, 0.0f));
            if (this.zoneRenderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
            if (this.zoneRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.zoneRenderer.enabled = false;
            this.chargeProgress = 0.0f;
            this.completed = false;
            this.charging = false;
            this.moveTime = 0.0f;
            Transform transform4 = this.transform;
            Vector3 vector32 = Vector3.down;
            real12 = vector32.x;
            float real19 = this.height * Vector3.down.y + this.startPosition.y;
            float real20 = this.height * Vector3.down.z + this.startPosition.z;
            float real21 = (this.height * vector32).x + this.startPosition.x;
            if (transform4 == null)
            {
                throw new NullReferenceException();
            }
            real12 = real21;
            real11 = real20;
            float real28 = this.startPosition.x;
            float real29 = this.startPosition.y;
            float real30 = this.startPosition.z;
            transform4.position = new Vector3 { x = real21, y = real19, z = real20 };
            Transform transform5 = this.transform;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector33 = transform5.position;
            float real31 = vector33.x;
            float real32 = vector33.x;
            float real33 = vector33.y;
            float real34 = vector33.y;
            this.fromPos.x = real32;
            this.fromPos.y = real34;
            float real35 = this.startPosition.z;
            float real36 = vector33.z;
            this.fromPos.z = real36;
            float real37 = this.startPosition.x;
            float real38 = this.startPosition.y;
            this.toPos.x = real37;
            this.toPos.y = real38;
            this.toPos.z = real35;
            if (this.moveFx == null)
            {
                obj12 = this.moveFx;
                float real39 = this.startPosition.x;
                throw new NullReferenceException();
            }
            GameObject gameObject3 = this.moveFx.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3.SetActive(true);
            if (this.moveFx == null)
            {
                throw new NullReferenceException();
            }
            this.moveFx.Play(); return;
        }
    }
    // RVA: 0x4C1CE0 VA: 0x1804C1CE0
    public void Update()
    {
        this.ChargeUpdate();
        this.MoveUpdate();
        this.DrawLaser(); return;
    }
    // RVA: 0x4C08B0 VA: 0x1804C08B0
    public void DrawLaser()
    {
        LineRenderer lineRenderer1;
        Enemy enemy1 = this.boss;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            return;
        }
        if (this.laser == null)
        {
            lineRenderer1 = this.laser;
        }
        else
        {
            GameObject gameObject1 = this.laser.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                if (this.laser == null)
                {
                    lineRenderer1 = this.laser;
                }
                else
                {
                    Transform transform1 = this.laser.transform;
                    if (transform1 != null)
                    {
                        float real1;
                        float real2;
                        float real3;
                        Vector3 vector31 = transform1.position;
                        if (this.boss == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                            Enemy enemy2 = this.boss;
                        }
                        else
                        {
                            float real4 = vector31.z;
                            float real5 = vector31.y;
                            float real6 = vector31.x;
                            vector31 = this.boss.GetCenterPosition();
                            if (this.laser == null)
                            {
                                real1 = vector31.z;
                                real2 = vector31.y;
                                real3 = vector31.x;
                                lineRenderer1 = this.laser;
                            }
                            else
                            {
                                int num1 = this.arcPointCount;
                                float real7 = vector31.z;
                                float real8 = vector31.y;
                                float real9 = vector31.x;
                                this.laser.positionCount = num1;
                                int num2 = this.arcPointCount;
                                if (num2 <= 0)
                                {
                                    return;
                                }
                                int num3 = 0;
                                float real10 = real8 - real5;
                                float real11 = real7 - real4;
                                float real12 = real6;
                                float real14 = real4;
                                float real15 = 3.1415927f;
                                float real16 = 1.0f;
                                float real17 = 0f;
                                float real18 = real9 - real6;
                                while (true)
                                {
                                    int num4 = this.arcPointCount;
                                    float real19 = (float)(num3) / (float)(num4 - 1);
                                    float real20 = (real17 > real19) == true ? real17 : (real19 > real16) == true ? real16 : real19;
                                    float real23 = Mathf.Sin((float)(num3) / (float)(num4 - 1) * real15);
                                    float real24 = real23 * this.arcHeight + (real10 * real20 + real5);
                                    if (this.laser == null)
                                    {
                                        lineRenderer1 = this.laser;
                                        break;
                                    }
                                    this.laser.SetPosition(num3, new Vector3 { x = real18 * real20 + real12, y = real24, z = real11 * real20 + real14 });
                                    int num5 = this.arcPointCount;
                                    if (!(num3 + 1 < num5))
                                    {
                                        return;
                                    }
                                    num3 += 1;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C1B60 VA: 0x1804C1B60
    public void Surface()
    {
        unsafe
        {
            this.moveTime = 0.0f;
            Transform transform1 = this.transform;
            Vector3 vector31 = Vector3.down;
            float real2 = this.height * Vector3.down.y + this.startPosition.y;
            float real3 = this.height * Vector3.down.z + this.startPosition.z;
            float real4 = (this.height * vector31).x + this.startPosition.x;
            if (transform1 == null)
            {
                float real5 = Vector3.down.y;
                float real6 = Vector3.down.x;
                float real7 = this.startPosition.x;
                float real8 = this.startPosition.y;
                float real9 = this.startPosition.z;
            }
            else
            {
                float real12 = this.startPosition.x;
                float real13 = this.startPosition.y;
                float real14 = this.startPosition.z;
                transform1.position = new Vector3 { x = real4, y = real2, z = real3 };
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    object obj13;
                    Vector3 vector32 = transform2.position;
                    float real15 = vector32.x;
                    float real16 = vector32.x;
                    float real17 = vector32.y;
                    float real18 = vector32.y;
                    this.fromPos.x = real16;
                    this.fromPos.y = real18;
                    float real19 = this.startPosition.z;
                    float real20 = vector32.z;
                    this.fromPos.z = real20;
                    float real21 = this.startPosition.x;
                    float real22 = this.startPosition.y;
                    this.toPos.x = real21;
                    this.toPos.y = real22;
                    this.toPos.z = real19;
                    if (this.moveFx == null)
                    {
                        obj13 = this.moveFx;
                        float real23 = this.startPosition.x;
                    }
                    else
                    {
                        GameObject gameObject1 = this.moveFx.gameObject;
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive(true);
                            if (this.moveFx == null)
                            {
                                obj13 = this.moveFx;
                            }
                            else
                            {
                                this.moveFx.Play(); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4C0280 VA: 0x1804C0280
    public void Bury()
    {
        ParticleSystem particleSystem1;
        float real1 = this.startPosition.x;
        float real2 = this.startPosition.x;
        float real3 = this.startPosition.y;
        this.fromPos.x = real1;
        this.fromPos.y = real3;
        float real4 = this.startPosition.z;
        this.fromPos.z = real4;
        this.moveTime = 0.0f;
        Vector3 vector31 = Vector3.down;
        float real5 = Vector3.down.x;
        float real6 = this.height * Vector3.down.y + this.startPosition.y;
        float real7 = this.startPosition.y;
        float real8 = Vector3.down.y;
        this.toPos.x = (this.height * vector31).x + real2;
        this.toPos.y = real6;
        float real9 = this.height * Vector3.down.z + this.startPosition.z;
        float real10 = this.startPosition.z;
        this.toPos.z = real9;
        if (this.moveFx == null)
        {
            particleSystem1 = this.moveFx;
        }
        else
        {
            Vector3 vector32 = Vector3.down;
            GameObject gameObject1 = this.moveFx.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.moveFx == null)
                {
                    particleSystem1 = this.moveFx;
                }
                else
                {
                    this.moveFx.Play();
                    this.burying = true;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C0D00 VA: 0x1804C0D00
    public void MoveUpdate()
    {
        if ((this.moveTime >= 1.0f) == true)
        {
            float real1 = this.moveTime;
            return;
        }
        float real2 = this.moveTime;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = MyTime.deltaTime / this.moveOverSeconds + real2;
        float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
        this.moveTime = real4;
        Transform transform1 = this.transform;
        float real5 = this.toPos.z;
        float real6 = this.fromPos.x;
        float real7 = this.fromPos.y;
        float real8 = this.fromPos.z;
        float real9 = this.toPos.x;
        float real10 = this.toPos.y;
        float real11 = Easing.InOutQuad(this.moveTime);
        float real12 = (0f > real11) == true ? 0f : ((real11) > (1.0f)) == false ? real11 : 1.0f;
        if (transform1 != null)
        {
            goto L_1804c0f36;
        }
        L_1804c0f35:
        throw new NullReferenceException();
        L_1804c0f36:
        transform1.position = new Vector3 { x = (real9 - real6) * real12 + real6, y = (real10 - real7) * real12 + real7, z = (real5 - real8) * real12 + real8 };
        if (((this.moveTime) >= (1.0f)) == false)
        {
            float real16 = this.moveTime;
        }
        else
        {
            if (this.moveFx == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.moveFx.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            if (this.burying)
            {
                GameObject gameObject2 = this.gameObject;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject2.SetActive(false);
            }
        }
    }
    // RVA: 0x4C0860 VA: 0x1804C0860
    public void Despawn()
    {
        if (this.laser == null)
        {
            LineRenderer lineRenderer1 = this.laser;
        }
        else
        {
            GameObject gameObject1 = this.laser.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                this.Bury(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C0130 VA: 0x1804C0130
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
    // RVA: 0x4C0F40 VA: 0x1804C0F40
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
    // RVA: 0x4C19E0 VA: 0x1804C19E0
    public void Start()
    {
        this.minimapIcon.transform.rotation = global::WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        this.circleParent.alpha = 0f;
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.zoneColor = new Color(0f, 1f, 1f, 1f);
        this.startColor = this.zoneColor;
        this.startColor.a = 0f;
        this.zonePropertyBlock.SetColor("_MainColor", new Color(0f, 0f, 0f, 0f));
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
    }
    // RVA: 0x4C13B0 VA: 0x1804C13B0
    public void Reset()
    {
        unsafe
        {
            object obj3;
            if (this.circleParent == null)
            {
                obj3 = this.circleParent;
            }
            else
            {
                this.circleParent.alpha = 0f;
                MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
                this.zonePropertyBlock = materialPropertyBlock1;
                if (this.zoneRenderer == null)
                {
                    obj3 = this.zoneRenderer;
                }
                else
                {
                    ((Renderer)(object)(this.zoneRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                    this.zoneColor.r = 0.0f;
                    this.zoneColor.g = 1.0f;
                    this.zoneColor.b = 1.0f;
                    MaterialPropertyBlock materialPropertyBlock2 = this.zonePropertyBlock;
                    { this.zoneColor.a = 1f; this.startColor.r = default; }
                    float real1 = this.zoneColor.g;
                    this.startColor.g = real1;
                    float real2 = this.zoneColor.b;
                    this.startColor.b = real2;
                    this.startColor.a = 0.0f;
                    if (materialPropertyBlock2 != null)
                    {
                        materialPropertyBlock2.SetColor("_MainColor", new Color(0.0f, 0.0f, 0.0f, 0.0f));
                        if (this.zoneRenderer == null)
                        {
                            obj3 = this.zoneRenderer;
                        }
                        else
                        {
                            ((Renderer)(object)(this.zoneRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.zonePropertyBlock));
                            if (this.zoneRenderer == null)
                            {
                                obj3 = this.zoneRenderer;
                            }
                            else
                            {
                                this.zoneRenderer.enabled = false;
                                this.chargeProgress = 0.0f;
                                this.completed = false;
                                this.charging = false;
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4C0B80 VA: 0x1804C0B80
    public void FindChargeTime()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.inventory == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                    if (itemInventory1 == null)
                    {
                        obj2 = myPlayer1.inventory;
                    }
                    else
                    {
                        ItemBase itemBase1 = itemInventory1.GetItem(EItem.Wrench);
                        if (itemBase1 != null)
                        {
                            object obj5;
                            int num1;
                            if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(itemBase1.GetType()))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(ItemWrench)))))))
                            {
                                obj5 = global::WebPort.Raw.Depth(typeof(ItemWrench));
                                num1 = 0;
                            }
                            else
                            {
                                System.Type num2 = global::WebPort.Raw.HierAt(itemBase1.GetType(), typeof(ItemWrench));
                                if (num2 != typeof(ItemWrench))
                                {
                                    obj5 = itemBase1.GetType();
                                    int num3 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemWrench))));
                                    num1 = 0;
                                }
                                else
                                {
                                    num1 = 1;
                                    int num4 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemWrench))));
                                }
                            }
                            ItemBase itemBase2 = ((num1 != 0) ? itemBase1 : null);
                            if (itemBase2 != null)
                            {
                                float real3;
                                int num5 = itemBase2.amount;
                                int num6 = num5 < 11 ? ((num5 < 0) ? 0 : num5) : 10;
                                float real1 = (float)(num6) * ((this.chargeTime - this.chargeTime * 0.9f) / 10.0f);
                                float real2 = this.chargeTime - real1;
                                if ((this.chargeTime * 0.9f > real2) == true)
                                {
                                    real3 = this.chargeTime * 0.9f;
                                }
                                else if (((real2) > (this.chargeTime)) == false)
                                {
                                    float real4 = this.chargeTime;
                                    real3 = real2;
                                }
                                else
                                {
                                    this.currentChargeTime = this.chargeTime;
                                    return;
                                }
                                this.currentChargeTime = real3;
                                return;
                            }
                            this.currentChargeTime = this.chargeTime;
                            return;
                        }
                        this.currentChargeTime = this.chargeTime;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4C03A0 VA: 0x1804C03A0
    public void ChargeUpdate()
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
    // RVA: 0x4C1090 VA: 0x1804C1090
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
    // RVA: 0x4C0600 VA: 0x1804C0600
    public void Complete()
    {
        this.completed = true;
        this.audioLoop.Stop();
        this.audioComplete.Play();
        this.zoneRenderer.enabled = false;
        this.circleParent.alpha = 0f;
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.finishParticles, this.transform.position, Quaternion.identity);
        if (gameObject != null)
        {
            ParticleSystem particleSystem = gameObject.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.startColor = this.zoneColor;
                this.Invoke("ScorePopup", 0.2f);
                this.minimapIcon.SetActive(false);
                this.altarIcon.SetActive(false);
                this.laser.gameObject.SetActive(false);
                this.Bury();
                Action<BossPylon> action = BossPylon.A_Charged;
                if (action != null) action(this);
            }
        }
    }
    // RVA: 0x4C14E0 VA: 0x1804C14E0
    public void ScorePopup()
    {
        if (UiManager.Instance == null)
        {
            var obj3 = UiManager.Instance;
        }
        else
        {
            ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
            string text1 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", "POPUP_PYLON");
            if (scoreUi1 != null)
            {
                float real1 = 1.0f;
                scoreUi1.AddScore(text1, "+1", true, true, real1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C1100 VA: 0x1804C1100
    public void OnTriggerEnter()
    {
        unsafe
        {
            object obj1;
            if (this.completed)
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
                                    this.audioLoop.Play();
                                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                    MyPlayer myPlayer1 = MyPlayer.Instance;
                                    if (myPlayer1 != null)
                                    {
                                        object obj3;
                                        if (myPlayer1.inventory == null)
                                        {
                                            obj3 = myPlayer1.inventory;
                                        }
                                        else
                                        {
                                            ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                                            if (itemInventory1 == null)
                                            {
                                                obj3 = myPlayer1.inventory;
                                            }
                                            else
                                            {
                                                ItemBase itemBase1 = itemInventory1.GetItem(EItem.Wrench);
                                                if (itemBase1 != null)
                                                {
                                                    object obj6;
                                                    int num1;
                                                    if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(itemBase1.GetType()))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(ItemWrench)))))))
                                                    {
                                                        obj6 = global::WebPort.Raw.Depth(typeof(ItemWrench));
                                                        num1 = 0;
                                                    }
                                                    else
                                                    {
                                                        System.Type num2 = global::WebPort.Raw.HierAt(itemBase1.GetType(), typeof(ItemWrench));
                                                        if (num2 != typeof(ItemWrench))
                                                        {
                                                            obj6 = itemBase1.GetType();
                                                            int num3 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemWrench))));
                                                            num1 = 0;
                                                        }
                                                        else
                                                        {
                                                            num1 = 1;
                                                            int num4 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemWrench))));
                                                        }
                                                    }
                                                    ItemBase itemBase2 = ((num1 != 0) ? itemBase1 : null);
                                                    if (itemBase2 != null)
                                                    {
                                                        float real3;
                                                        int num5 = itemBase2.amount;
                                                        int num6 = num5 < 11 ? ((num5 < 0) ? 0 : num5) : 10;
                                                        float real1 = (float)(num6) * ((this.chargeTime - this.chargeTime * 0.9f) / 10.0f);
                                                        float real2 = this.chargeTime - real1;
                                                        if ((this.chargeTime * 0.9f > real2) == true)
                                                        {
                                                            real3 = this.chargeTime * 0.9f;
                                                        }
                                                        else if (((real2) > (this.chargeTime)) == false)
                                                        {
                                                            float real4 = this.chargeTime;
                                                            real3 = real2;
                                                        }
                                                        else
                                                        {
                                                            this.currentChargeTime = this.chargeTime;
                                                            return;
                                                        }
                                                        this.currentChargeTime = real3;
                                                        return;
                                                    }
                                                    this.currentChargeTime = this.chargeTime;
                                                    float real5 = this.chargeTime;
                                                    return;
                                                }
                                                this.currentChargeTime = this.chargeTime;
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
    // RVA: 0x4C1340 VA: 0x1804C1340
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
                    this.audioLoop.Stop(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C1D10 VA: 0x1804C1D10
    public BossPylon() : base()
    {
        this.chargeTime = 5.0f;
        this.arcPointCount = 10;
        this.arcHeight = 15.0f;
        this.height = 14.0f;
        this.moveOverSeconds = 2.0f;
        this.pitchStart = 0.5f;
        this.pitchEnd = 1.5f;
        {} return;
    }
}
