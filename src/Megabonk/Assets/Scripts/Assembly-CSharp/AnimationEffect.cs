// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4668

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AnimationEffect : MonoBehaviour
{
    public RandomSfx[] audioSources; // 0x20
    public ParticleSystem[] particles; // 0x28
    // RVA: 0x34B6E0 VA: 0x18034B6E0
    public void PlayEffect(int index)
    {
        if (this.particles != null)
        {
            if (unchecked((uint)(index)) >= unchecked((uint)(this.particles.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem1 = this.particles[unchecked((long)(int)(index))];
            if (particleSystem1 != null)
            {
                particleSystem1.Play(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34B690 VA: 0x18034B690
    public void PlayAudio(int index)
    {
        if (this.audioSources != null)
        {
            if (unchecked((uint)(index)) >= unchecked((uint)(this.audioSources.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            RandomSfx randomSfx1 = this.audioSources[unchecked((long)(int)(index))];
            if (randomSfx1 != null)
            {
                randomSfx1.Play(0f, 1.0f); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AnimationEffect() : base()
    {
        {} return;
    }
}
