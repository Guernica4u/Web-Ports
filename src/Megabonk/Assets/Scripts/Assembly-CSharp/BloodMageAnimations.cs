// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4671

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class BloodMageAnimations : MonoBehaviour
{
    public AudioSource audioHoverLoop; // 0x20
    [global::System.NonSerialized] public float defaultVolume; // 0x28
    [global::System.NonSerialized] public float currentPitch; // 0x2c
    // RVA: 0x34D400 VA: 0x18034D400
    public void Awake()
    {
        if (this.audioHoverLoop == null)
        {
            throw new NullReferenceException();
        }
        float real1 = this.audioHoverLoop.volume;
        this.defaultVolume = real1;
    }
    // RVA: 0x34D430 VA: 0x18034D430
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            object obj15;
            if (myPlayer2.playerMovement == null)
            {
                obj15 = myPlayer2.playerMovement;
            }
            else
            {
                float real3;
                float real1 = myPlayer2.playerMovement.GetSpeedHorizontal();
                float real2 = (0f > real1 / 50.0f) == true ? 0f : ((real1 / 50.0f) > (1.0f)) == false ? real1 / 50.0f : 1.0f;
                float real4;
                if ((0f > real2) == true)
                {
                    real3 = 0f;
                    real4 = 1.0f;
                }
                else if ((real2 > 1.0f) == true)
                {
                    real3 = 1.0f;
                    real4 = 1.05f;
                }
                else
                {
                    real3 = real2;
                    real4 = real2 * 0.049999952f + 1.0f;
                }
                float real5;
                if (1 != 0)
                {
                    real5 = this.currentPitch;
                }
                else
                {
                    float real6 = this.currentPitch;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    real5 = real6;
                }
                float real7 = MyTime.deltaTime + MyTime.deltaTime;
                float real8 = (0f > real7) == true ? 0f : ((real7) > (1.0f)) == false ? real7 : 1.0f;
                float real9 = (real4 - real5) * real8 + real5;
                this.currentPitch = real9;
                if (this.audioHoverLoop == null)
                {
                    obj15 = this.audioHoverLoop;
                }
                else
                {
                    this.audioHoverLoop.pitch = real9;
                    AudioSource audioSource1 = this.audioHoverLoop;
                    float real10 = MyTime.time * 0.6f;
                    float real11 = Mathf.Floor(MyTime.time * 0.6f / 0.3f);
                    float real12 = (0f > real10 - real11 * 0.3f) == true ? 0f : ((real10 - real11 * 0.3f) > (0.3f)) == false ? real10 - real11 * 0.3f : 0.3f;
                    if (audioSource1 != null)
                    {
                        float real13 = (real3 * 0.7f + 0.3f) * this.defaultVolume;
                        float real14 = global::WebPort.Raw.Abs(real12 - 0.15f);
                        audioSource1.volume = (0.15f - (global::WebPort.Raw.Abs(real12 - 0.15f)) + 1.0f) * ((real3 * 0.7f + 0.3f) * this.defaultVolume);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public BloodMageAnimations() : base()
    {
        {} return;
    }
}
