// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4652

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PlaySfxOnEnable : MonoBehaviour
{
    public RandomSfx randomSfx; // 0x20
    public AudioSource audioSource; // 0x28
    // RVA: 0x35B340 VA: 0x18035B340
    public void OnEnable()
    {
        object obj4;
        RandomSfx randomSfx1 = this.randomSfx;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (randomSfx1 == null)
        {
            if (this.audioSource == null)
            {
                obj4 = this.audioSource;
            }
            else
            {
                this.audioSource.Play(); return;
            }
        }
        else
        {
            if (this.randomSfx == null)
            {
                obj4 = this.randomSfx;
            }
            else
            {
                this.randomSfx.Play(0f, 1.0f); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35B3E0 VA: 0x18035B3E0
    public void OnValidate()
    {
        RandomSfx randomSfx1 = (((Component)this)).GetComponent<RandomSfx>();
        this.randomSfx = randomSfx1;
        AudioSource audioSource1 = (((Component)this)).GetComponent<AudioSource>();
        this.audioSource = audioSource1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PlaySfxOnEnable() : base()
    {
        {} return;
    }
}
