// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4791

using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Explosion : MonoBehaviour
{
    [global::System.NonSerialized] public Material material; // 0x20
    public ShakePreset shakePreset; // 0x28
    public GameObject explosionFx; // 0x30
    public float sizeMultiplier; // 0x38
    public float lifeTime; // 0x3c
    public bool disableOnFinish; // 0x40
    [global::System.NonSerialized] public Color startColor; // 0x44
    [global::System.NonSerialized] public float startAlpha; // 0x54
    [global::System.NonSerialized] public Vector3 desiredSize; // 0x58
    [global::System.NonSerialized] public Vector3 startSize; // 0x64
    [global::System.NonSerialized] public float myTime; // 0x70
    // RVA: 0x4C4510 VA: 0x1804C4510
    public void Awake()
    {
        MeshRenderer meshRenderer1 = (((Component)this)).GetComponent<MeshRenderer>();
        if (meshRenderer1 != null)
        {
            Material material1 = (Material)(((Renderer)(object)(meshRenderer1)).material);
            this.material = material1;
            if (this.material == null)
            {
                Material material2 = this.material;
            }
            else
            {
                float real1;
                float real2;
                float real3;
                float real4;
                object obj6;
                Color color1 = this.material.GetColor("_MainColor");
                this.startColor = color1;
                this.startAlpha = this.startColor.a;
                if (PlayerCamera.Instance == null)
                {
                    real1 = color1.a;
                    real2 = color1.b;
                    real3 = color1.g;
                    real4 = color1.r;
                    obj6 = PlayerCamera.Instance;
                }
                else
                {
                    Shaker shaker1 = PlayerCamera.Instance.shaker;
                    if (shaker1 == null)
                    {
                        real1 = color1.a;
                        real2 = color1.b;
                        real3 = color1.g;
                        real4 = color1.r;
                    }
                    else
                    {
                        float real5 = color1.a;
                        float real6 = color1.b;
                        float real7 = color1.g;
                        float real8 = color1.r;
                        ShakeInstance shakeInstance1 = shaker1.Shake(this.shakePreset, 0);
                        GameObject gameObject1 = this.explosionFx;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (!(gameObject1 != null))
                        {
                            return;
                        }
                        if (this.explosionFx == null)
                        {
                            obj6 = this.explosionFx;
                        }
                        else
                        {
                            Transform transform1 = this.explosionFx.transform;
                            if (transform1 != null)
                            {
                                global::WebPort.Raw.SetParent(transform1, null); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C4A70 VA: 0x1804C4A70
    public void Start()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.startSize.x = real2;
        this.startSize.y = real4;
        float real5 = vector31.z;
        this.startSize.z = real5;
        object obj9 = Vector3.one;
        float real6 = Vector3.one.y;
        float real7 = Vector3.one.z;
        Vector3 vector32 = Vector3.one;
        float real8 = Vector3.one.x;
        float real9 = PowerupConstants.GetExplosionRadius();
        float real10 = (vector32 * real9 * this.sizeMultiplier).x;
        float real11 = (vector32 * real9 * this.sizeMultiplier).y;
        this.desiredSize.x = real10;
        this.desiredSize.y = real6 * real9 * this.sizeMultiplier;
        this.desiredSize.z = real7 * real9 * this.sizeMultiplier;
    }
    // RVA: 0x4C4910 VA: 0x1804C4910
    public void OnEnable()
    {
        unsafe
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                object obj5;
                float real1 = this.startSize.z;
                var obj4 = this.startSize.x;
                float real2 = this.startSize.x;
                float real3 = this.startSize.y;
                float real4 = this.startSize.x;
                float real5 = this.startSize.y;
                transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                this.myTime = 0.0f;
                if (this.material == null)
                {
                    obj5 = this.material;
                }
                else
                {
                    Color color1 = this.startColor;
                    this.material.SetColor("_MainColor", color1);
                    GameObject gameObject1 = this.explosionFx;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(gameObject1 != null))
                    {
                        return;
                    }
                    if (this.explosionFx == null)
                    {
                        obj5 = this.explosionFx;
                    }
                    else
                    {
                        GameObject gameObject2 = this.explosionFx.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(true);
                            if (this.explosionFx == null)
                            {
                                obj5 = this.explosionFx;
                            }
                            else
                            {
                                Transform transform2 = this.explosionFx.transform;
                                Transform transform3 = this.transform;
                                if (transform3 != null)
                                {
                                    Vector3 vector31 = transform3.position;
                                    if (transform2 == null)
                                    {
                                        float real6 = color1.a;
                                        float real7 = vector31.z;
                                        float real8 = vector31.y;
                                        float real9 = vector31.x;
                                    }
                                    else
                                    {
                                        real1 = vector31.z;
                                        float real10 = color1.a;
                                        float real11 = vector31.z;
                                        float real12 = vector31.y;
                                        float real13 = vector31.x;
                                        float real14 = vector31.x;
                                        float real15 = vector31.y;
                                        transform2.position = new Vector3 { x = real13, y = real12, z = real11 };
                                        return;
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
    // RVA: 0x4C48C0 VA: 0x1804C48C0
    public void OnDestroy()
    {
        Material material1 = this.material;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(material1); return;
    }
    // RVA: 0x4C4650 VA: 0x1804C4650
    public void FixedUpdate()
    {
        object obj10;
        float real1 = this.myTime;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = real1 + MyTime.fixedDeltaTime;
        this.myTime = real2;
        float real3 = real2 / this.lifeTime;
        float real4 = Easing.InOutCirc(real2 / this.lifeTime);
        Transform transform1 = this.transform;
        float real5 = (0f > real4) == true ? 0f : (real4 > 1.0f) == true ? 1.0f : real4;
        float real6 = (this.desiredSize.x - this.startSize.x) * real5 + this.startSize.x;
        float real7 = (this.desiredSize.y - this.startSize.y) * real5 + this.startSize.y;
        float real8 = (this.desiredSize.z - this.startSize.z) * real5 + this.startSize.z;
        if (transform1 != null)
        {
            goto L_1804c48ac;
        }
        float real9 = this.startSize.x;
        float real10 = this.startSize.y;
        L_1804c48ab:
        throw new NullReferenceException();
        L_1804c48ac:
        float real11 = real6;
        float real12 = real7;
        float real13 = real8;
        transform1.localScale = new Vector3 { x = real6, y = real7, z = real8 };
        if (((real4) >= (0.8f)) != false)
        {
            if (this.material == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.material.GetColor("_MainColor");
            float real14 = (real4 - 0.8f) / 0.2f;
            float real15 = (0f > real14) == true ? 0f : ((real14) > (1.0f)) == false ? real14 : 1.0f;
            float real16 = (0f - this.startAlpha) * real15;
            if (this.material == null)
            {
                throw new NullReferenceException();
            }
            real11 = color1.r;
            float real22 = (0f - this.startAlpha) * real15 + this.startAlpha;
            real12 = color1.g;
            real13 = color1.b;
            float real23 = color1.a;
            float real24 = color1.b;
            float real25 = color1.g;
            float real26 = color1.r;
            float real27 = (0f - this.startAlpha) * real15 + this.startAlpha;
            this.material.SetColor("_MainColor", new Color { r = real26, g = real25, b = real24, a = real22 });
        }
        if (((this.myTime) >= (this.lifeTime)) == false)
        {
            float real28 = this.myTime;
            return;
        }
        if (this.disableOnFinish)
        {
            if (this.explosionFx == null)
            {
                throw new NullReferenceException();
            }
            this.explosionFx.SetActive(false);
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            return;
        }
        GameObject gameObject2 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject2);
    }
    // RVA: 0x4C4B50 VA: 0x1804C4B50
    public Explosion() : base()
    {
        this.sizeMultiplier = 1.0f;
        this.lifeTime = 1.0f;
        {} return;
    }
}
