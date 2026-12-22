// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4645

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AudioPauser : MonoBehaviour
{
    public AudioSource audioSource; // 0x20
    // RVA: 0x34CC50 VA: 0x18034CC50
    public void OnValidate()
    {
        this.FindAudioSource(); return;
    }
    // RVA: 0x34C9D0 VA: 0x18034C9D0
    public void FindAudioSource()
    {
        AudioSource audioSource1 = this.audioSource;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(audioSource1 != null))
        {
            AudioSource audioSource2 = (((Component)this)).GetComponent<AudioSource>();
            this.audioSource = audioSource2;
        }
    }
    // RVA: 0x34C880 VA: 0x18034C880
    public void Awake()
    {
        this.FindAudioSource();
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x34CA60 VA: 0x18034CA60
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x34CBB0 VA: 0x18034CBB0
    public void OnPause(bool isPaused)
    {
        AudioSource audioSource1 = this.audioSource;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioSource1 == null)
        {
            return;
        }
        if (this.audioSource == null)
        {
            throw new NullReferenceException();
        }
        if (isPaused)
        {
            this.audioSource.Pause(); return;
        }
        else
        {
            this.audioSource.UnPause();
            return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AudioPauser() : base()
    {
        {} return;
    }
}
