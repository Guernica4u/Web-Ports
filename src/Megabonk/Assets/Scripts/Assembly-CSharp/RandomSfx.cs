using System.Collections.Generic;
using UnityEngine.Audio;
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
        if (float.IsNaN(this.defaultVolume)) return;
        if (this.defaultVolume != -1f && !float.IsNaN(this.defaultVolume)) return;
        if (this.s == null) this.s = this.GetComponent<AudioSource>();
        if (this.s == null) return;
        this.defaultVolume = this.s.volume;
    }
    // RVA: 0x35E700 VA: 0x18035E700
    public void Play(float delay = 0.0f, float volumeMultiplier = 1.0f)
    {
        this.Init();
        if (this.sounds == null || this.sounds.Length == 0) return;
        if (this.s == null) return;
        this.s.volume = this.defaultVolume * volumeMultiplier * (UnityEngine.Random.Range(-this.randomVolume, this.randomVolume) + 1f);
        this.s.clip = this.sounds[UnityEngine.Random.Range(0, this.sounds.Length)];
        this.s.pitch = UnityEngine.Random.Range(this.minPitch, this.maxPitch);
        if (this.s.enabled) this.s.PlayDelayed(delay);
    }
    // RVA: 0x35E860 VA: 0x18035E860
    public void Stop()
    {
        if (this.s != null) this.s.Stop();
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
