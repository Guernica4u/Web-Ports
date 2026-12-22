// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4653

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class RandomSfx : MonoBehaviour
{
    public AudioClip[] sounds; // 0x20
    public float maxPitch; // 0x28
    public float minPitch; // 0x2c
    public float randomVolume; // 0x30
    public AudioSource s; // 0x38
    public bool playOnAwake; // 0x40
    [global::System.NonSerialized] public float defaultVolume; // 0x44
    // RVA: 0x35E540 VA: 0x18035E540
    public void Awake()
    {
        this.Init();
        if (!this.playOnAwake)
        {
            return;
        }
        this.Play(0f, 1.0f); return;
    }
    // RVA: 0x35E580 VA: 0x18035E580
    public void Init()
    {
        float real1;
        if (float.IsNaN(this.defaultVolume))
        {
            real1 = this.defaultVolume;
            return;
        }
        if (!(this.defaultVolume == -1.0f || float.IsNaN(this.defaultVolume)))
        {
            real1 = this.defaultVolume;
            return;
        }
        AudioSource audioSource1 = this.s;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioSource1 == null)
        {
            AudioSource audioSource2 = (((Component)this)).GetComponent<AudioSource>();
            this.s = audioSource2;
        }
        AudioSource audioSource3 = this.s;
        if (!(audioSource3 != null))
        {
            return;
        }
        if (this.s == null)
        {
            throw new NullReferenceException();
        }
        float real2 = this.s.volume;
        this.defaultVolume = real2;
    }
    // RVA: 0x35E700 VA: 0x18035E700
    public void Play(float delay = 0.0f, float volumeMultiplier = 1.0f)
    {
        AudioSource audioSource4;
        this.Init();
        if (this.sounds == null)
        {
            return;
        }
        if (unchecked((long)(uint)(this.sounds.Length)) == 0)
        {
            var obj5 = this.sounds;
            return;
        }
        AudioSource audioSource1 = this.s;
        float real1 = this.defaultVolume;
        float real2 = UnityEngine.Random.Range((-(this.randomVolume)), this.randomVolume);
        if (audioSource1 != null)
        {
            goto L_18035e84b;
        }
        L_18035e84a:
        throw new NullReferenceException();
        L_18035e84b:
        audioSource1.volume = real1 * volumeMultiplier * (real2 + 1.0f);
        if (this.sounds == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.sounds.Length;
        AudioSource audioSource2 = this.s;
        AudioClip[] audioClipArray2 = this.sounds;
        int num2 = UnityEngine.Random.Range(0, num1) /* shared icall */;
        if (unchecked((uint)(num2)) >= unchecked((uint)(audioClipArray2.Length)))
        {
            throw new IndexOutOfRangeException();
        }
        if (audioSource2 == null)
        {
            throw new NullReferenceException();
        }
        AudioClip audioClip1 = audioClipArray2[unchecked((long)(int)(num2))];
        audioSource2.clip = audioClip1;
        float real3 = this.maxPitch;
        float real4 = this.minPitch;
        AudioSource audioSource3 = this.s;
        float real5 = UnityEngine.Random.Range(real4, real3);
        if (audioSource3 == null)
        {
            throw new NullReferenceException();
        }
        audioSource3.pitch = real5 /* shared implementation */;
        if (this.s == null)
        {
            throw new NullReferenceException();
        }
        if (this.s.enabled)
        {
            if (this.s == null)
            {
                throw new NullReferenceException();
            }
            this.s.PlayDelayed(delay);
        }
    }
    // RVA: 0x35E860 VA: 0x18035E860
    public void Stop()
    {
        if (this.s == null)
        {
            throw new NullReferenceException();
        }
        this.s.Stop(); return;
    }
    // RVA: 0x35E670 VA: 0x18035E670
    public void OnValidate()
    {
        AudioSource audioSource1 = this.s;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioSource1 == null)
        {
            AudioSource audioSource2 = (((Component)this)).GetComponent<AudioSource>();
            this.s = audioSource2;
        }
    }
    // RVA: 0x35E880 VA: 0x18035E880
    public RandomSfx() : base()
    {
        this.maxPitch = 0.94f;
        this.minPitch = 1.06f;
        this.randomVolume = 0.1f;
        this.playOnAwake = true;
        this.defaultVolume = -1.0f;
        {} return;
    }
}
