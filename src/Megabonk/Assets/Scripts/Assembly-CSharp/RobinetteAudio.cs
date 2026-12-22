// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4654

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class RobinetteAudio : MonoBehaviour
{
    public AudioSource audioSource; // 0x20
    public float desiredVolume; // 0x28
    public Animator animator; // 0x30
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Awake()
    {
    }
    // RVA: 0x35E8B0 VA: 0x18035E8B0
    public void Update()
    {
        object obj8;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        if (this.animator == null)
        {
            obj8 = this.animator;
        }
        else
        {
            float real1 = !(this.animator.GetBool("grounded")) ? 1.0f : 0f;
            if (this.audioSource == null)
            {
                obj8 = this.audioSource;
            }
            else
            {
                AudioSource audioSource1 = this.audioSource;
                float real2 = this.audioSource.volume;
                float real3 = real1 * this.desiredVolume;
                float real4 = Time.deltaTime;
                float real5 = (0f > real4 * 20.0f) == true ? 0f : ((real4 * 20.0f) > (1.0f)) == false ? real4 * 20.0f : 1.0f;
                audioSource1.volume = (real3 - real2) * real5 + real2;
                if (this.audioSource == null)
                {
                    obj8 = this.audioSource;
                }
                else
                {
                    float real6 = this.audioSource.volume;
                    if (this.audioSource == null)
                    {
                        obj8 = this.audioSource;
                    }
                    else if ((0.01f >= real6) == true)
                    {
                        this.audioSource.volume = 0f;
                        if (this.audioSource == null)
                        {
                            obj8 = this.audioSource;
                        }
                        else
                        {
                            this.audioSource.Stop();
                            return;
                        }
                    }
                    else
                    {
                        if (this.audioSource.isPlaying)
                        {
                            return;
                        }
                        if (this.audioSource == null)
                        {
                            obj8 = this.audioSource;
                        }
                        else
                        {
                            this.audioSource.Play();
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35EAB0 VA: 0x18035EAB0
    public RobinetteAudio() : base()
    {
        this.desiredVolume = 0.4f;
        {} return;
    }
}
