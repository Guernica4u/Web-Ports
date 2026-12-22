
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5108

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __RawAddr;

public partial class SelectionGroupToggleSingleButtonChallenge : SelectionGroupToggleSingleButton
{
    public static Action<SelectionGroupToggleSingleButtonChallenge> A_ChallengeHovered; // static @0x0
    public TextMeshProUGUI t_name; // 0x70
    public TextMeshProUGUI t_silver; // 0x78
    public GameObject completedIcon; // 0x80
    public GameObject completedOverlay; // 0x88
    [global::System.NonSerialized] public bool __field_isShowing; // 0x90
    [global::System.NonSerialized] public ChallengeData __field_challengeData; // 0x98
    public bool isShowing
    {
        // RVA: 0x3726C0 VA: 0x1803726C0
        get
        {
            return this.__field_isShowing;
        }
        // RVA: 0x3726F0 VA: 0x1803726F0
        set
        {
            this.__field_isShowing = value;
        }
    }
    public ChallengeData challengeData
    {
        // RVA: 0x3726B0 VA: 0x1803726B0
        get
        {
            return this.__field_challengeData;
        }
        // RVA: 0x3726D0 VA: 0x1803726D0
        set
        {
            this.__field_challengeData = value;
        }
    }
    // RVA: 0x372370 VA: 0x180372370
    public void Set(ChallengeData challengeData)
    {
        this.__field_challengeData = challengeData;
        if (challengeData == null) return;             // binary: NRE on null challenge data
        if (challengeData.CanShow()) this.Mj2_Show();
        else this.Mj2_Hide();
    }
    // RVA: 0x3721F0 VA: 0x1803721F0
    public void SetVisible()
    {
        this.Mj2_Show();
    }
    // RVA: 0x3720C0 VA: 0x1803720C0
    public void SetHidden()
    {
        this.Mj2_Hide();
    }
    // RVA: 0x372630 VA: 0x180372630 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            this.isHovering = true;
            Action<SelectionGroupToggleSingleButtonChallenge> action11 = SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this);
            return;
        }
    }
    // RVA: 0x372690 VA: 0x180372690 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
    }
    // RVA: 0x3726A0 VA: 0x1803726A0
    public SelectionGroupToggleSingleButtonChallenge() : base()
    {
    }
}
