// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5818

using System;
using UnityEngine;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroPitchRandomizer : MonoBehaviour
    {
        public float randomPercent; // 0x20
        // RVA: 0x4BF440 VA: 0x1804BF440
        public void Start()
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                AudioSource audioSource1 = (((Component)transform1)).GetComponent<AudioSource>();
                if (audioSource1 != null)
                {
                    float real1 = audioSource1.pitch;
                    float real2 = UnityEngine.Random.Range(-this.randomPercent / 100.0f, this.randomPercent / 100.0f);
                    audioSource1.pitch = (real2 + 1.0f) * real1; return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4BF500 VA: 0x1804BF500
        public RetroPitchRandomizer() : base()
        {
            this.randomPercent = 10.0f;
            {} return;
        }
    }
}
