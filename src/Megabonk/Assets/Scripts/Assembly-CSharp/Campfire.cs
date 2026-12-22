// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4672

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Campfire : MonoBehaviour
{
    public ParticleSystem createFx; // 0x20
    public AudioSource audioSource; // 0x28
    public RandomSfx randomSfx; // 0x30
    [global::System.NonSerialized] public float animationTimer; // 0x38
    [global::System.NonSerialized] public bool isActive; // 0x3c
    [global::System.NonSerialized] public float animateTime; // 0x40
    [global::System.NonSerialized] public Vector3 fromScale; // 0x44
    // RVA: 0x350D00 VA: 0x180350D00
    public void StartFire(Vector3 pos)
    {
        unsafe
        {
            if (this.createFx != null)
            {
                goto L_180350f57;
            }
            var obj5 = this.createFx;
            L_180350f56:
            throw new NullReferenceException();
            L_180350f57:
            Transform transform1 = this.createFx.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (transform2 != null)
            {
                if (this.createFx == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform3 = this.createFx.transform;
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                global::WebPort.Raw.SetParent(transform3, null);
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            Transform transform4 = this.transform;
            if (transform4 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = pos.z;
            float real2 = pos.x;
            float real3 = pos.x;
            float real4 = pos.y;
            float real5 = pos.x;
            float real6 = pos.y;
            transform4.position = new Vector3 { x = real3, y = real4, z = real1 };
            if (this.createFx == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.createFx.transform;
            float real7 = (Vector3.up * 0.1f).x + pos.x;
            float real8 = Vector3.up.y * 0.1f + pos.y;
            float real9 = Vector3.up.z * 0.1f + pos.z;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            real2 = real7;
            real1 = real9;
            float real11 = (Vector3.up * 0.1f).x + pos.x;
            float real12 = (Vector3.up * 0.1f).x + pos.x;
            float real13 = (Vector3.up * 0.1f).y;
            float real14 = (Vector3.up * 0.1f).z;
            transform5.position = new Vector3 { x = real11, y = real8, z = real9 };
            if (this.createFx == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.createFx.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(true);
            if (this.createFx == null)
            {
                throw new NullReferenceException();
            }
            this.createFx.Play();
            if (this.audioSource == null)
            {
                throw new NullReferenceException();
            }
            this.audioSource.enabled = true;
            if (this.randomSfx == null)
            {
                throw new NullReferenceException();
            }
            this.randomSfx.Play(0f, 1.0f);
            this.isActive = true;
            this.fromScale.x = Vector3.zero.x;
            this.fromScale.y = Vector3.zero.y;
            float real15 = Vector3.zero.z;
            Vector3 vector31 = Vector3.zero;
            this.fromScale.z = real15;
            return;
        }
    }
    // RVA: 0x350CF0 VA: 0x180350CF0
    public void EndFire()
    {
        this.isActive = false;
    }
    // RVA: 0x350F60 VA: 0x180350F60
    public void Update()
    {
        float real6;
        bool flag1 = this.isActive;
        float real1 = this.animationTimer;
        float real3;
        if (flag1)
        {
            float real2 = Time.deltaTime;
            real3 = real2 + real1;
        }
        else
        {
            float real4 = Time.deltaTime;
            real3 = real1 - real4;
        }
        float real5;
        if ((0f > real3) == true)
        {
            real5 = 0f;
        }
        else if (((real3) > (this.animateTime)) == false)
        {
            real6 = this.animateTime;
            real5 = real3;
        }
        else
        {
            real6 = this.animateTime;
            real5 = this.animateTime;
        }
        this.animationTimer = real5;
        float real7 = real5 / this.animateTime;
        float real8 = Easing.InOutCirc(real5 / this.animateTime);
        Transform transform1 = this.transform;
        float real9 = (0f > real8) == true ? 0.0f : ((real8) > (1.0f)) == false ? real8 : 1.0f;
        float real10 = ((Vector3.one * 1.5f).x - this.fromScale.x) * real9 + this.fromScale.x;
        float real11 = (Vector3.one.y * 1.5f - this.fromScale.y) * real9 + this.fromScale.y;
        float real12 = (Vector3.one.z * 1.5f - this.fromScale.z) * real9 + this.fromScale.z;
        if (transform1 == null)
        {
            float real13 = this.fromScale.z;
            float real14 = this.fromScale.x;
            float real15 = this.fromScale.y;
        }
        else
        {
            float real19 = this.fromScale.z;
            float real20 = this.fromScale.x;
            float real21 = this.fromScale.y;
            float real22 = ((Vector3.one * 1.5f).x - this.fromScale.x) * real9 + this.fromScale.x;
            float real23 = ((Vector3.one * 1.5f).x - this.fromScale.x) * real9 + this.fromScale.x;
            float real24 = (Vector3.one * 1.5f).y;
            float real25 = (Vector3.one * 1.5f).z;
            transform1.localScale = new Vector3 { x = real22, y = real11, z = real12 };
            if (((0f) >= (this.animationTimer)) == false)
            {
                return;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                if (this.createFx == null)
                {
                    var obj15 = this.createFx;
                }
                else
                {
                    GameObject gameObject2 = this.createFx.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(false);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351140 VA: 0x180351140
    public Campfire() : base()
    {
        this.animateTime = 0.2f;
        {} return;
    }
}
