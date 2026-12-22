// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5813

using System;
using System.Collections.Generic;
using UnityEngine;

namespace RetroArsenal
{

    [Serializable]
    public partial class TargetEffects
    {
        public GameObject hitParticle; // 0x10
        public GameObject respawnParticle; // 0x18
        public List<GameObject> deathParticles; // 0x20
        public AudioClip destroySound; // 0x28
        public AudioClip respawnSound; // 0x30
        // RVA: 0x4BD220 VA: 0x1804BD220
        public TargetEffects() : base()
        {
            List<GameObject> list11 = new List<GameObject>();
            this.deathParticles = list11;
        }
    }
}
