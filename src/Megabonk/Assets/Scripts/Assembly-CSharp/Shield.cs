// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4798

using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class Shield : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x20
    [global::System.NonSerialized] public float destroyTimer; // 0x2c
    [global::System.NonSerialized] public Renderer renderer; // 0x30
    [global::System.NonSerialized] public Material shieldMaterial; // 0x38
    public AudioSource sfx; // 0x40
    [global::System.NonSerialized] public float defaultVolume; // 0x48
    [global::System.NonSerialized] public float scaleTime; // 0x4c
    // RVA: 0x4F4A60 VA: 0x1804F4A60
    public void Awake()
    {
        object obj4;
        Renderer renderer1 = (((Component)this)).GetComponent<Renderer>();
        this.renderer = renderer1;
        if (this.renderer == null)
        {
            obj4 = this.renderer;
        }
        else
        {
            Material material1 = (Material)(((Renderer)(object)(this.renderer)).sharedMaterial);
            this.shieldMaterial = material1;
            float real1 = (float)(global::Assets.Scripts.Inventory__Items__Pickups.Pickups.PowerupConstants.GetRageTime());
            this.destroyTimer = real1;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.localScale;
                float real2 = vector31.x;
                float real3 = vector31.x;
                float real4 = vector31.y;
                float real5 = vector31.y;
                this.defaultScale.x = real3;
                this.defaultScale.y = real5;
                float real6 = vector31.z;
                this.defaultScale.z = real6;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    Vector3 vector32 = Vector3.zero;
                    float real7 = vector32.z;
                    float real8 = Vector3.zero.x;
                    float real9 = Vector3.zero.y;
                    Vector3 vector33 = Vector3.zero;
                    transform2.localScale = new Vector3 { x = real8, y = real9, z = real7 };
                    if (this.sfx == null)
                    {
                        obj4 = this.sfx;
                    }
                    else
                    {
                        float real10 = this.sfx.volume;
                        this.defaultVolume = real10;
                        Action<Pickup> action11 = Pickup.A_PickupTriggered;
                        Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
                        Delegate delegate1 = Delegate.Combine(action11, action12);
                        if (delegate1 != null)
                        {
                            Action<Pickup> action13 = delegate1 as Action<Pickup>;
                            if (action13 == null)
                            {
                                throw new InvalidCastException();
                            }
                            Pickup.A_PickupTriggered = action13;
                            Action<Pickup> action14 = delegate1 as Action<Pickup>;
                            if (action14 == null)
                            {
                                throw new InvalidCastException();
                            }
                        }
                        else
                        {
                            Pickup.A_PickupTriggered = null;
                        }
                        this.UpdateAlpha(1.0f); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F4CB0 VA: 0x1804F4CB0
    public void OnDestroy()
    {
        Action<Pickup> action11 = Pickup.A_PickupTriggered;
        Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Pickup> action13 = delegate1 as Action<Pickup>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Pickup.A_PickupTriggered = action13;
            Action<Pickup> action14 = delegate1 as Action<Pickup>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Pickup.A_PickupTriggered = null;
        }
    }
    // RVA: 0x4F4DE0 VA: 0x1804F4DE0
    public void OnPickup(Pickup pickup)
    {
        if (pickup == null)
        {
            throw new NullReferenceException();
        }
        if (pickup.ePickup == EPickup.Shield)
        {
            float real1 = (float)(global::Assets.Scripts.Inventory__Items__Pickups.Pickups.PowerupConstants.GetRageTime());
            this.destroyTimer = real1;
        }
    }
    // RVA: 0x4F4EB0 VA: 0x1804F4EB0
    public void Update()
    {
        if ((this.scaleTime >= this.destroyTimer) == true)
        {
            float real1 = this.destroyTimer / this.scaleTime;
            float real2 = 1.0f - this.destroyTimer / this.scaleTime;
            Transform transform1 = this.transform;
            float real3 = Vector3.zero.y;
            float real4 = Vector3.zero.z;
            float real5 = this.defaultScale.x;
            float real6 = this.defaultScale.y;
            float real7 = this.defaultScale.z;
            Vector3 vector31 = Vector3.zero;
            float real8 = Easing.InOutCirc(real2);
            float real9 = (0f > real8) == true ? 0f : ((real8) > (1.0f)) == false ? real8 : 1.0f;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            float real13 = (vector31.x - real5) * real9 + real5;
            transform1.localScale = new Vector3 { x = real13, y = (real3 - real6) * real9 + real6, z = (real4 - real7) * real9 + real7 };
            if (this.sfx == null)
            {
                throw new NullReferenceException();
            }
            this.sfx.volume = (1.0f - real2) * this.defaultVolume;
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real14 = MyTime.deltaTime / this.scaleTime;
            Transform transform2 = this.transform;
            Transform transform3 = this.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform3.localScale;
            float real15 = (0f > real14) == true ? 0f : ((real14) > (1.0f)) == false ? real14 : 1.0f;
            float real16 = (this.defaultScale.x - vector32.x) * real15 + vector32.x;
            float real17 = (this.defaultScale.y - vector32.y) * real15 + vector32.y;
            float real18 = (this.defaultScale.z - vector32.z) * real15 + vector32.z;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            transform2.localScale = new Vector3 { x = real16, y = real17, z = real18 };
        }
        float real25 = this.destroyTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real26 = real25 - MyTime.deltaTime;
        this.destroyTimer = real26;
        if ((0f >= real26) == true)
        {
            GameObject gameObject1 = this.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject1);
        }
        else if (((3.0f) >= (real26)) == false)
        {
        }
        else
        {
            float real27 = Mathf.Sin(MyTime.time * 3.0f * 3.1415927f + MyTime.time * 3.0f * 3.1415927f);
            float real28 = (real27 + 1.0f) * 0.5f;
            float real29 = (0f > real28) == true ? 0f : ((real28) > (1.0f)) == false ? real28 : 1.0f;
            this.UpdateAlpha(real29 * 0.9f + 0.1f);
        }
    }
    // RVA: 0x4F4E10 VA: 0x1804F4E10
    public void UpdateAlpha(float alpha)
    {
        if (this.shieldMaterial == null)
        {
            Material material1 = this.shieldMaterial;
        }
        else
        {
            Color color1 = this.shieldMaterial.GetColor("_MainColor");
            if (this.shieldMaterial == null)
            {
                float real1 = color1.a;
                float real2 = color1.b;
                float real3 = color1.g;
                float real4 = color1.r;
                var obj5 = this.shieldMaterial;
            }
            else
            {
                float real5 = color1.r;
                float real6 = color1.b;
                float real7 = color1.g;
                float real9 = color1.a;
                float real10 = color1.b;
                float real11 = color1.g;
                float real12 = color1.r;
                this.shieldMaterial.SetColor("_MainColor", new Color { r = real12, g = real11, b = real10, a = alpha });
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F5290 VA: 0x1804F5290
    public Shield() : base()
    {
        this.scaleTime = 0.3f;
        {} return;
    }
}
