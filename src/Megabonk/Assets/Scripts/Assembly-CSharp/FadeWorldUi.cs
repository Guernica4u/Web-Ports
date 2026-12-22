// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5178

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class FadeWorldUi : MonoBehaviour
{
    public MaskableGraphic damageText; // 0x20
    public MaskableGraphic otherText; // 0x28
    [global::System.NonSerialized] public Vector3 randomDir; // 0x30
    public CanvasGroup cGroup; // 0x40
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x48
    [global::System.NonSerialized] public float fadeTime; // 0x54
    public float startFadeoutTime; // 0x58
    [global::System.NonSerialized] public bool started; // 0x5c
    [global::System.NonSerialized] public IEnumerator shakeRoutine; // 0x60
    [global::System.NonSerialized] public float moveMultiplier; // 0x68
    [global::System.NonSerialized] public float speed; // 0x6c
    [global::System.NonSerialized] public Vector3 moveDir; // 0x70
    [global::System.NonSerialized] public float desiredScale; // 0x7c
    // RVA: 0x384B10 VA: 0x180384B10
    public void StartFadeOut()
    {
        MaskableGraphic maskableGraphic1;
        if (this.damageText == null)
        {
            maskableGraphic1 = this.damageText;
        }
        else
        {
            this.damageText.CrossFadeAlpha(0f, this.fadeTime, true);
            if (this.otherText == null)
            {
                maskableGraphic1 = this.otherText;
            }
            else
            {
                this.otherText.CrossFadeAlpha(0f, this.fadeTime, true);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x384B80 VA: 0x180384B80
    public void Start()
    {
        if (this.damageText != null)
        {
            goto L_180384ed3;
        }
        var obj7 = this.damageText;
        L_180384ed2:
        throw new NullReferenceException();
        L_180384ed3:
        this.damageText.CrossFadeAlpha(1.0f, 0f, true);
        if (this.otherText == null)
        {
            throw new NullReferenceException();
        }
        this.otherText.CrossFadeAlpha(1.0f, 0f, true);
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true);
        this.speed = 8.0f;
        this.desiredScale = 4.0f;
        float real1 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
        float real2 = (this.defaultScale.y - Vector3.zero.y) * (this.defaultScale.y - Vector3.zero.y) + real1 + (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
        if (((9.9999994e-11f) > (real2)) != false)
        {
            float real3 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.localScale;
            float real4 = vector31.x;
            float real5 = vector31.x;
            float real6 = vector31.y;
            float real7 = vector31.y;
            this.defaultScale.x = real5;
            this.defaultScale.y = real7;
            float real8 = vector31.z;
            this.defaultScale.z = real8;
        }
        Transform transform2 = this.transform;
        float real9 = this.defaultScale.x * 0.1f;
        float real10 = this.defaultScale.y * 0.1f;
        float real11 = this.defaultScale.z * 0.1f;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        float real12 = real9;
        transform2.localScale = new Vector3 { x = real9, y = real10, z = real11 };
        if (PlayerCamera.Instance == null)
        {
            throw new NullReferenceException();
        }
        Transform transform3 = PlayerCamera.Instance.transform;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector32 = transform3.position;
        float real15 = vector32.x;
        float real16 = vector32.y;
        float real17 = vector32.z;
        Transform transform4 = this.transform;
        if (transform4 == null)
        {
            throw new NullReferenceException();
        }
        vector32 = transform4.position;
        float real18 = vector32.x;
        float real19 = vector32.y;
        float real20 = vector32.z;
        vector32 = UnityEngine.Random.insideUnitSphere;
        float real21 = vector32.x;
        float real22 = vector32.x;
        float real23 = vector32.y;
        float real24 = vector32.y;
        this.randomDir.x = real22;
        this.randomDir.y = real24;
        float real25 = vector32.z;
        this.randomDir.z = real25;
        real12 = Vector3.up.x;
        float real26 = Vector3.up.z;
        Vector3 vector33 = Vector3.up;
        float real27 = Vector3.up.x;
        float real28 = Vector3.up.y;
        Transform transform5 = this.transform;
        if (transform5 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector34 = transform5.forward;
        float real29 = vector34.x;
        float real30 = (this.randomDir.x + vector34.x) * this.moveMultiplier + vector33.x;
        float real31 = vector34.y;
        float real32 = (vector34.y + this.randomDir.y) * this.moveMultiplier + real28;
        this.moveDir.x = real30;
        this.moveDir.y = real32;
        float real33 = vector34.z;
        float real34 = (vector34.z + this.randomDir.z) * this.moveMultiplier + real26;
        this.moveDir.z = real34;
        this.Invoke("StartFadeOut", this.startFadeoutTime);
        this.Invoke("DestroySelf", this.startFadeoutTime + this.fadeTime);
        this.started = true;
    }
    // RVA: 0x384EE0 VA: 0x180384EE0
    public void Update()
    {
        if (!(this.started))
        {
            return;
        }
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            float real1 = this.moveDir.z;
            float real2 = vector31.z;
            float real3 = this.moveDir.x;
            float real4 = vector31.x;
            float real5 = this.moveDir.y;
            float real6 = vector31.y;
            float real7 = Time.deltaTime;
            float real8 = real3 * real7 * this.speed + real4;
            float real9 = real5 * real7 * this.speed + real6;
            float real10 = real1 * real7 * this.speed + real2;
            float real11 = real1 * real7 * this.speed + real2;
            float real12 = real3 * real7 * this.speed + real4;
            float real13 = real5 * real7 * this.speed + real6;
            transform1.position = new Vector3 { x = real8, y = real9, z = real10 };
            float real14 = this.speed;
            float real15 = Time.deltaTime;
            float real16 = (0f > real15 * 6.0f) == true ? 0f : ((real15 * 6.0f) > (1.0f)) == false ? real15 * 6.0f : 1.0f;
            float real17 = (0.02f - real14) * real16 + real14;
            this.speed = real17;
            Transform transform2 = this.transform;
            Transform transform3 = this.transform;
            if (transform3 != null)
            {
                vector31 = transform3.localScale;
                float real18 = vector31.x;
                float real19 = vector31.y;
                float real20 = vector31.z;
                float real21 = this.desiredScale * this.defaultScale.z;
                float real22 = this.desiredScale * this.defaultScale.x;
                float real23 = this.desiredScale * this.defaultScale.y;
                float real24 = Time.deltaTime;
                float real25 = (0f > real24 * 10.0f) == true ? 0f : ((real24 * 10.0f) > (1.0f)) == false ? real24 * 10.0f : 1.0f;
                if (transform2 != null)
                {
                    transform2.localScale = new Vector3 { x = (real22 - real18) * real25 + real18, y = (real23 - real19) * real25 + real19, z = (real21 - real20) * real25 + real20 };
                    float real26 = this.desiredScale;
                    float real27 = Time.deltaTime;
                    float real28 = (0f > real27 * 3.0f) == true ? 0f : ((real27 * 3.0f) > (1.0f)) == false ? real27 * 3.0f : 1.0f;
                    this.desiredScale = (3.0f - real26) * real28 + real26;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x384AB0 VA: 0x180384AB0
    public void DestroySelf()
    {
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1); return;
    }
    // RVA: 0x385180 VA: 0x180385180
    public FadeWorldUi() : base()
    {
        this.fadeTime = 0.6f;
        this.startFadeoutTime = 0.5f;
        this.moveMultiplier = 1.0f;
        this.speed = 8.0f;
        this.desiredScale = 4.0f;
        {} return;
    }
}
