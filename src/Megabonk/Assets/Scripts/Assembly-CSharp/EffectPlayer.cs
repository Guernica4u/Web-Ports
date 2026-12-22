// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4896

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EffectPlayer : MonoBehaviour
{
    public float psMinInterval; // 0x20
    public ParticleSystem ps; // 0x28
    public AudioSpamFilter audioSpamFilter; // 0x30
    public RandomSfx randomSfx; // 0x38
    [global::System.NonSerialized] public float nextPlayTime; // 0x40
    public bool playOnEnable; // 0x44
    public Action A_Played; // 0x48
    // RVA: 0x517A00 VA: 0x180517A00
    public void OnEnable()
    {
        unsafe
        {
            if (!(this.playOnEnable))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextPlayTime > MyTime.time) == true)
            {
                float real1 = this.nextPlayTime;
                return;
            }
            float real2 = MyTime.time + this.psMinInterval;
            this.nextPlayTime = real2;
            if (this.ps != null)
            {
                goto L_180517b53;
            }
            var obj3 = this.ps;
            L_180517b52:
            throw new NullReferenceException();
            L_180517b53:
            this.ps.Play();
            AudioSpamFilter audioSpamFilter1 = this.audioSpamFilter;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (audioSpamFilter1 != null)
            {
                if (this.audioSpamFilter == null)
                {
                    throw new NullReferenceException();
                }
                this.audioSpamFilter.OnEnable();
            }
            else
            {
                RandomSfx randomSfx1 = this.randomSfx;
                if (randomSfx1 != null)
                {
                    if (this.randomSfx == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.randomSfx.Play(0f, 1.0f);
                }
            }
            if (this.A_Played == null)
            {
                Action action1 = this.A_Played;
            }
            else
            {
                this.A_Played.Invoke();
            }
            return;
        }
    }
    // RVA: 0x517CA0 VA: 0x180517CA0
    public void Play()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextPlayTime > MyTime.time) == true)
            {
                float real1 = this.nextPlayTime;
                return;
            }
            float real2 = MyTime.time + this.psMinInterval;
            this.nextPlayTime = real2;
            if (this.ps != null)
            {
                goto L_180517de9;
            }
            var obj3 = this.ps;
            L_180517de8:
            throw new NullReferenceException();
            L_180517de9:
            this.ps.Play();
            AudioSpamFilter audioSpamFilter1 = this.audioSpamFilter;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (audioSpamFilter1 != null)
            {
                if (this.audioSpamFilter == null)
                {
                    throw new NullReferenceException();
                }
                this.audioSpamFilter.OnEnable();
            }
            else
            {
                RandomSfx randomSfx1 = this.randomSfx;
                if (randomSfx1 != null)
                {
                    if (this.randomSfx == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.randomSfx.Play(0f, 1.0f);
                }
            }
            if (this.A_Played == null)
            {
                Action action1 = this.A_Played;
            }
            else
            {
                this.A_Played.Invoke();
            }
            return;
        }
    }
    // RVA: 0x517B60 VA: 0x180517B60
    public void OnValidate()
    {
        ParticleSystem particleSystem1 = this.ps;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (particleSystem1 == null)
        {
            ParticleSystem particleSystem2 = (((Component)this)).GetComponent<ParticleSystem>();
            this.ps = particleSystem2;
        }
        AudioSpamFilter audioSpamFilter1 = this.audioSpamFilter;
        if (audioSpamFilter1 == null)
        {
            AudioSpamFilter audioSpamFilter2 = (((Component)this)).GetComponent<AudioSpamFilter>();
            this.audioSpamFilter = audioSpamFilter2;
        }
        RandomSfx randomSfx1 = this.randomSfx;
        if (randomSfx1 == null)
        {
            RandomSfx randomSfx2 = (((Component)this)).GetComponent<RandomSfx>();
            this.randomSfx = randomSfx2;
        }
    }
    // RVA: 0x517DF0 VA: 0x180517DF0
    public EffectPlayer() : base()
    {
        this.psMinInterval = 0.1f;
        {} return;
    }
}
