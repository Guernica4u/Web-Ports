// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5175

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class BanishItem : MonoBehaviour
{
    public RawImage icon; // 0x20
    public AudioSource audioSource; // 0x28
    // RVA: 0x37F7D0 VA: 0x18037F7D0
    public void Set(UnlockableBase unlockable)
    {
        if (unlockable != null)
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = unlockable.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1;
                if (this.audioSource == null)
                {
                    var obj5 = this.audioSource;
                }
                else
                {
                    this.audioSource.Play(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public BanishItem() : base()
    {
        {} return;
    }
}
