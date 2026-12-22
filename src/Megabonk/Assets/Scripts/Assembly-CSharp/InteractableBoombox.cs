// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4781

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableBoombox : BaseInteractable
{
    public LocalizedString interactString; // 0x58
    public GameObject alertIcon; // 0x60
    [global::System.NonSerialized] public bool done; // 0x68
    public GameObject fx; // 0x70
    public AudioSource music; // 0x78
    public Animator animator; // 0x80
    public MusicPauseZone pauseZone; // 0x88
    // RVA: 0x4C5090 VA: 0x1804C5090 Slot: 4
    public override bool Interact()
    {
        object obj1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.fx == null)
        {
            obj1 = this.fx;
        }
        else
        {
            this.fx.SetActive(true);
            if (this.music == null)
            {
                obj1 = this.music;
            }
            else
            {
                this.music.Play();
                if (this.animator == null)
                {
                    obj1 = this.animator;
                }
                else
                {
                    this.animator.Play("Play");
                    GameObject gameObject1 = this.alertIcon;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject1);
                    if (this.pauseZone == null)
                    {
                        obj1 = this.pauseZone;
                    }
                    else
                    {
                        this.pauseZone.enabled = true;
                        return true;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C5060 VA: 0x1804C5060 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.interactString == null)
        {
            throw new NullReferenceException();
        }
        return this.interactString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableBoombox() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
