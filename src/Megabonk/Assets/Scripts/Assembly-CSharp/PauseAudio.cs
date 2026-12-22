// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4651

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PauseAudio : MonoBehaviour
{
    public AudioSource source; // 0x20
    [global::System.NonSerialized] public bool isPaused; // 0x28
    // RVA: 0x35AFE0 VA: 0x18035AFE0
    public void Awake()
    {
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
    // RVA: 0x35B130 VA: 0x18035B130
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
    // RVA: 0x35B2F0 VA: 0x18035B2F0
    public void OnValidate()
    {
        AudioSource audioSource1 = (((Component)this)).GetComponent<AudioSource>();
        this.source = audioSource1;
    }
    // RVA: 0x35B280 VA: 0x18035B280
    public void OnPause(bool paused)
    {
        if (this.source != null)
        {
            bool flag1 = this.source.isPlaying;
            if ((paused & flag1) == false)
            {
                if (!this.isPaused)
                {
                    return;
                }
                if (this.source != null)
                {
                    this.source.UnPause();
                    this.isPaused = false;
                    return;
                }
            }
            else if (this.source == null)
            {
            }
            else
            {
                this.source.Pause();
                this.isPaused = true;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PauseAudio() : base()
    {
        {} return;
    }
}
