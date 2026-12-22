// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4740

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class Boulder : MonoBehaviour
{
    public Rigidbody rb; // 0x20
    [global::System.NonSerialized] public float defaultSize; // 0x28
    public float frictionStrength; // 0x2c
    public AudioSource audio; // 0x30
    [global::System.NonSerialized] public float minSpeedVolume; // 0x38
    [global::System.NonSerialized] public float maxVolumeSpeed; // 0x3c
    // RVA: 0x48B690 VA: 0x18048B690
    public void Start()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.localScale;
            if (this.rb == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                var obj5 = this.rb;
                float real4 = vector31.x / this.defaultSize;
            }
            else
            {
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                Rigidbody rigidbody1 = this.rb;
                float real8 = vector31.x / this.defaultSize;
                float real9 = this.rb.mass;
                rigidbody1.mass = real9 * real8; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48B390 VA: 0x18048B390
    public void FixedUpdate()
    {
        float real9;
        float real10;
        float real11;
        float real12;
        float real13;
        float real14;
        float real20;
        object obj15;
        if (this.rb != null)
        {
            goto L_18048b687;
        }
        Rigidbody rigidbody1 = this.rb;
        L_18048b686:
        throw new NullReferenceException();
        L_18048b687:
        Vector3 vector31 = this.rb.velocity;
        float real2 = vector31.y * vector31.y + vector31.x * vector31.x + vector31.z * vector31.z;
        if ((real2 > 0.001f) == false)
        {
            float real3 = vector31.y;
            float real4 = vector31.x;
            float real5 = vector31.y;
            float real6 = vector31.x;
            float real7 = vector31.z;
            float real8 = vector31.z * vector31.z;
        }
        else
        {
            if (this.rb == null)
            {
                real9 = vector31.y;
                real10 = vector31.x;
                real11 = vector31.y;
                real12 = vector31.x;
                real13 = vector31.z;
                rigidbody1 = this.rb;
                real14 = vector31.z * vector31.z;
                throw new NullReferenceException();
            }
            float real15 = vector31.y;
            float real16 = vector31.x;
            float real17 = vector31.z;
            float real18 = vector31.x;
            float real19 = vector31.y;
            vector31 = this.rb.velocity;
            real20 = vector31.z;
            float real21 = vector31.x;
            float real22 = vector31.y;
            float real23 = vector31.z;
            float real24 = vector31.x;
            float real25 = vector31.y;
            Vector3 vector32 = new Vector3 { x = real21, y = real22, z = real23 };
            vector31 = vector32.normalized;
            float real26 = vector31.y;
            float real27 = vector31.x;
            float real28 = vector31.z;
            float real29 = ((-(vector31.x))) * this.frictionStrength;
            float real30 = ((-(vector31.y))) * this.frictionStrength;
            float real31 = ((-(vector31.z))) * this.frictionStrength;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real32 = MyTime.fixedDeltaTime;
            float real33 = real29 * MyTime.fixedDeltaTime * 50.0f;
            if (this.rb == null)
            {
                throw new NullReferenceException();
            }
            float real36 = real29 * MyTime.fixedDeltaTime * 50.0f;
            this.rb.AddForce(new Vector3 { x = real33, y = real30 * real32 * 50.0f, z = real31 * real32 * 50.0f }, ForceMode.Force);
        }
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        vector31 = this.rb.angularVelocity;
        float real37 = vector31.y * vector31.y + vector31.x * vector31.x + vector31.z * vector31.z;
        if ((real37 > 0.001f) == false)
        {
            float real38 = vector31.y;
            float real39 = vector31.x;
            float real40 = vector31.y;
            float real41 = vector31.x;
            float real42 = vector31.z;
            float real43 = vector31.z * vector31.z;
            return;
        }
        if (this.rb == null)
        {
            real9 = vector31.y;
            real10 = vector31.x;
            real11 = vector31.y;
            real12 = vector31.x;
            real13 = vector31.z;
            rigidbody1 = this.rb;
            real14 = vector31.z * vector31.z;
            throw new NullReferenceException();
        }
        float real44 = vector31.y;
        float real45 = vector31.x;
        float real46 = vector31.z;
        float real47 = vector31.x;
        float real48 = vector31.y;
        vector31 = this.rb.angularVelocity;
        real20 = vector31.z;
        float real49 = vector31.x;
        float real50 = vector31.y;
        float real51 = vector31.z;
        float real52 = vector31.x;
        float real53 = vector31.y;
        Vector3 vector33 = new Vector3 { x = real49, y = real50, z = real51 };
        vector31 = vector33.normalized;
        float real54 = vector31.y;
        float real55 = vector31.x;
        float real56 = vector31.z;
        float real57 = ((-(vector31.x))) * this.frictionStrength * 0.2f;
        float real58 = ((-(vector31.y))) * this.frictionStrength * 0.2f;
        float real59 = ((-(vector31.z))) * this.frictionStrength * 0.2f;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real60 = MyTime.fixedDeltaTime;
        float real61 = real57 * MyTime.fixedDeltaTime * 50.0f;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        float real62 = real57 * MyTime.fixedDeltaTime * 50.0f;
        this.rb.AddTorque(new Vector3 { x = real61, y = real58 * real60 * 50.0f, z = real59 * real60 * 50.0f }, ForceMode.Force);
    }
    // RVA: 0x48B700 VA: 0x18048B700
    public void Update()
    {
        AudioSource audioSource1;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        if (this.rb != null)
        {
            goto L_18048b868;
        }
        Rigidbody rigidbody1 = this.rb;
        L_18048b867:
        throw new NullReferenceException();
        L_18048b868:
        Vector3 vector31 = this.rb.velocity;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real2, y = real3, z = real4 };
        float real7 = vector32.magnitude;
        float real8 = this.maxVolumeSpeed - this.minSpeedVolume;
        float real9 = (real7 - this.minSpeedVolume) / (real8);
        float real10 = (0f > real9) == true ? 0f : ((real9) > (1.0f)) == false ? real9 : 1.0f;
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        this.audio.volume = real10 * 0.85f;
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        float real11 = this.audio.volume;
        if (((0f) >= (real11)) != false)
        {
            if (this.audio == null)
            {
                throw new NullReferenceException();
            }
            if (this.audio.isPlaying)
            {
                if (this.audio == null)
                {
                    throw new NullReferenceException();
                }
                this.audio.Stop();
                return;
            }
        }
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        float real12 = this.audio.volume;
        if (((real12) > (0f)) == false)
        {
            return;
        }
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        if (this.audio.isPlaying)
        {
            return;
        }
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        this.audio.Play(); return;
    }
    // RVA: 0x48B870 VA: 0x18048B870
    public Boulder() : base()
    {
        this.defaultSize = 2.0f;
        this.frictionStrength = 0.5f;
        this.minSpeedVolume = 2.0f;
        this.maxVolumeSpeed = 20.0f;
        {} return;
    }
}
