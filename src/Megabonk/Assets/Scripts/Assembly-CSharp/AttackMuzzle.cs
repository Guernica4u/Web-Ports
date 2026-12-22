// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4805

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AttackMuzzle : MonoBehaviour
{
    public RandomSfx randomSfx; // 0x20
    public ParticleSystem ps; // 0x28
    [global::System.NonSerialized] public float cliplength; // 0x30
    [global::System.NonSerialized] public float volumeMultiplier; // 0x34
    public float minVolumeMultiplier; // 0x38
    public float maxInterval; // 0x3c
    public float minAudioCooldown; // 0x40
    [global::System.NonSerialized] public float lastPlayedTime; // 0x44
    // RVA: 0x4DAD20 VA: 0x1804DAD20
    public void Set(int quantity, float burstInterval)
    {
        object obj3;
        if (this.randomSfx == null)
        {
            obj3 = this.randomSfx;
        }
        else if (this.randomSfx.sounds == null)
        {
            obj3 = this.randomSfx.sounds;
        }
        else
        {
            if (unchecked((uint)(this.randomSfx.sounds.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            AudioClip audioClip1 = this.randomSfx.sounds[0x0];
            if (audioClip1 == null)
            {
                obj3 = this.randomSfx.sounds;
            }
            else
            {
                float real1 = audioClip1.length;
                this.cliplength = real1;
                float real2 = Time.fixedDeltaTime;
                float real3 = this.maxInterval;
                float real4 = this.minVolumeMultiplier;
                RuntimeHelpers.RunClassConstructor(typeof(AudioSpamFilter).TypeHandle);
                float real5 = AudioSpamFilter.FindVolumeMultiplier(real2, real3, burstInterval, real4, false);
                this.volumeMultiplier = real5;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DAC20 VA: 0x1804DAC20
    public void Play()
    {
        object obj5;
        float real1 = Time.time;
        float real2 = this.lastPlayedTime + this.minAudioCooldown;
        if ((real2 > real1) == true)
        {
            return;
        }
        float real3 = Time.time;
        this.lastPlayedTime = real3;
        RandomSfx randomSfx1 = this.randomSfx;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(randomSfx1 != null))
        {
            ParticleSystem particleSystem1 = this.ps;
            if (!(particleSystem1 != null))
            {
                return;
            }
            if (this.ps == null)
            {
                obj5 = this.ps;
            }
            else
            {
                this.ps.Play();
                return;
            }
        }
        else if (this.randomSfx == null)
        {
            obj5 = this.randomSfx;
        }
        else if (!(this.randomSfx.enabled))
        {
            var obj6 = this.ps;
            if (!(obj6 != null))
            {
                return;
            }
            if (this.ps == null)
            {
                obj5 = this.ps;
            }
            else
            {
                this.ps.Play();
                return;
            }
        }
        else if (this.randomSfx == null)
        {
            obj5 = this.randomSfx;
        }
        else
        {
            this.randomSfx.Play(0f, this.volumeMultiplier);
            var obj7 = this.ps;
            if (!(obj7 != null))
            {
                return;
            }
            if (this.ps == null)
            {
                obj5 = this.ps;
            }
            else
            {
                this.ps.Play();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DABA0 VA: 0x1804DABA0
    public void OnValidate()
    {
        RandomSfx randomSfx1 = (((Component)this)).GetComponent<RandomSfx>();
        this.randomSfx = randomSfx1;
        ParticleSystem particleSystem1 = (((Component)this)).GetComponent<ParticleSystem>();
        this.ps = particleSystem1;
    }
    // RVA: 0x4DAE20 VA: 0x1804DAE20
    public AttackMuzzle() : base()
    {
        this.volumeMultiplier = 1.0f;
        this.minVolumeMultiplier = 0.5f;
        this.maxInterval = 0.4f;
        this.minAudioCooldown = 0.06f;
        {} return;
    }
}
