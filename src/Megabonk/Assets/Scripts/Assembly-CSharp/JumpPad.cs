// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4628

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class JumpPad : MonoBehaviour
{
    public float force; // 0x20
    public Transform spring; // 0x28
    public Transform direction; // 0x30
    [global::System.NonSerialized] public float animationTime; // 0x38
    [global::System.NonSerialized] public float animationScale; // 0x3c
    [global::System.NonSerialized] public float animationSpeed; // 0x40
    public AudioSource audioSource; // 0x48
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x50
    // RVA: 0x337210 VA: 0x180337210
    public void Awake()
    {
        Transform transform1 = this.spring;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(transform1 != null))
        {
            return;
        }
        if (this.spring == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.spring.localScale;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultScale.x = real2;
        this.defaultScale.y = real4;
        float real5 = vector31.z;
        this.defaultScale.z = real5;
    }
    // RVA: 0x3372A0 VA: 0x1803372A0
    public Vector3 GetForce()
    {
        Vector3 __ret = default;
        float real1;
        float real2;
        float real3;
        float real4;
        float real5;
        Transform transform1 = this.direction;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            Vector3 vector31 = Vector3.up;
            real1 = Vector3.up.y;
            real2 = Vector3.up.x;
            real3 = (this.force * vector31).x;
            real4 = this.force * Vector3.up.y;
            real5 = this.force * Vector3.up.z;
        }
        else
        {
            if (this.direction == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = this.direction.forward;
            float real6 = vector32.z;
            real1 = vector32.y;
            real2 = vector32.x;
            real3 = this.force * vector32.x;
            real4 = this.force * vector32.y;
            real5 = this.force * vector32.z;
        }
        __ret.z = real5;
        __ret.y = real4;
        __ret.x = real3;
        return __ret;
    }
    // RVA: 0x3373B0 VA: 0x1803373B0
    public void OnTriggerEnter(Collider other)
    {
        object obj9;
        if (other != null)
        {
            goto L_18033751d;
        }
        L_18033751c:
        throw new NullReferenceException();
        L_18033751d:
        GameObject gameObject1 = other.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject2 = myPlayer1.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject1 != gameObject2)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        myPlayer2.playerMovement.JumpPad(this);
        AudioSource audioSource1 = this.audioSource;
        if (audioSource1 != null)
        {
            if (this.audioSource == null)
            {
                throw new NullReferenceException();
            }
            this.audioSource.Play();
        }
        this.animationTime = 0.0f;
    }
    // RVA: 0x337190 VA: 0x180337190
    public void AnimateSpring()
    {
        AudioSource audioSource1 = this.audioSource;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioSource1 != null)
        {
            if (this.audioSource == null)
            {
                throw new NullReferenceException();
            }
            this.audioSource.Play();
        }
        this.animationTime = 0.0f;
    }
    // RVA: 0x337530 VA: 0x180337530
    public void Update()
    {
        float real5;
        float real6;
        float real8;
        Transform transform3;
        if ((0f > this.animationTime) == true)
        {
            return;
        }
        if ((this.animationTime >= 1.0f) == true)
        {
            float real1 = this.animationTime;
            return;
        }
        Transform transform1 = this.spring;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            return;
        }
        float real2 = this.animationTime;
        float real3 = Time.deltaTime;
        float real4 = real3 * this.animationSpeed + real2;
        this.animationTime = real4;
        if ((real4 > 1.0f) == true)
        {
            this.animationTime = 1.0f;
            if (this.spring == null)
            {
                throw new NullReferenceException();
            }
            real5 = this.defaultScale.x;
            real6 = this.defaultScale.z;
            float real7 = this.defaultScale.y;
            real8 = real7;
            transform3 = this.spring;
            float real9 = this.defaultScale.z;
            float real10 = this.defaultScale.y;
        }
        else
        {
            float real11 = (real4 > 0.5f) == false ? real4 + real4 : 2.0f - (real4 + real4);
            float real12 = Easing.InOutCubic(real11);
            if (this.spring == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.spring;
            float real13 = real12 * this.animationScale;
            Vector3 vector31 = this.spring.localScale;
            float real14 = (0f > real13) == true ? 0f : ((real13) > (1.0f)) == false ? real13 : 1.0f;
            float real15 = (real13 + this.defaultScale.y - vector31.y) * real14 + vector31.y;
            float real16 = (this.defaultScale.x - vector31.x) * real14 + vector31.x;
            float real17 = (this.defaultScale.z - vector31.z) * real14 + vector31.z;
            real5 = real16;
            real6 = real17;
            real8 = real15;
            transform3 = transform5;
            float real18 = vector31.x;
            float real19 = vector31.y;
            float real20 = vector31.z;
        }
        transform3.localScale = new Vector3 { x = real5, y = real8, z = real6 };
    }
    // RVA: 0x337710 VA: 0x180337710
    public JumpPad() : base()
    {
        this.force = 35.0f;
        this.animationTime = -1.0f;
        this.animationScale = 5.0f;
        this.animationSpeed = 5.0f;
        {} return;
    }
}
