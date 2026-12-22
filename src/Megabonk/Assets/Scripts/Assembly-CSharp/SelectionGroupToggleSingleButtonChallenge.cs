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
        if (challengeData != null)
        {
            object obj5;
            if (challengeData.CanShow())
            {
                ChallengeData challengeData1 = this.__field_challengeData;
                if (challengeData1 != null)
                {
                    TextMeshProUGUI textMeshProUgui1 = this.t_name;
                    string text1 = challengeData1.GetDisplayName();
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        ChallengeData challengeData2 = this.__field_challengeData;
                        if (challengeData2 != null)
                        {
                            TextMeshProUGUI textMeshProUgui2 = this.t_silver;
                            string text2 = challengeData2.GetSilverMultiplier();
                            string text3 = string.Concat("<sprite name=silver> ", text2, "x");
                            if (textMeshProUgui2 != null)
                            {
                                textMeshProUgui2.text = text3;
                                GameObject gameObject1 = this.completedIcon;
                                ChallengeData challengeData3 = this.__field_challengeData;
                                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                bool flag4 = MyAchievements.IsUnlocked(challengeData3);
                                if (gameObject1 != null)
                                {
                                    gameObject1.SetActive(flag4);
                                    GameObject gameObject2 = this.completedOverlay;
                                    bool flag5 = MyAchievements.IsUnlocked(this.__field_challengeData);
                                    if (gameObject2 != null)
                                    {
                                        gameObject2.SetActive(flag5);
                                        if (this.disabledOverlay == null)
                                        {
                                            obj5 = this.disabledOverlay;
                                        }
                                        else
                                        {
                                            this.disabledOverlay.SetActive(false);
                                            this.__field_canSelect = true;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else if (this.t_name == null)
            {
                obj5 = this.t_name;
            }
            else
            {
                this.t_name.text = "??";
                if (this.t_silver == null)
                {
                    obj5 = this.t_silver;
                }
                else
                {
                    this.t_silver.text = "";
                    GameObject gameObject3 = this.completedIcon;
                    ChallengeData challengeData4 = this.__field_challengeData;
                    RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                    bool flag2 = MyAchievements.IsUnlocked(challengeData4);
                    if (gameObject3 != null)
                    {
                        gameObject3.SetActive(flag2);
                        GameObject gameObject4 = this.completedOverlay;
                        bool flag3 = MyAchievements.IsUnlocked(this.__field_challengeData);
                        if (gameObject4 != null)
                        {
                            gameObject4.SetActive(flag3);
                            if (this.disabledOverlay == null)
                            {
                                obj5 = this.disabledOverlay;
                            }
                            else
                            {
                                this.disabledOverlay.SetActive(true);
                                this.__field_canSelect = false;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3721F0 VA: 0x1803721F0
    public void SetVisible()
    {
        ChallengeData challengeData1 = this.__field_challengeData;
        if (challengeData1 != null)
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_name;
            string text1 = challengeData1.GetDisplayName();
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text1;
                ChallengeData challengeData2 = this.__field_challengeData;
                if (challengeData2 != null)
                {
                    TextMeshProUGUI textMeshProUgui2 = this.t_silver;
                    string text2 = challengeData2.GetSilverMultiplier();
                    string text3 = string.Concat("<sprite name=silver> ", text2, "x");
                    if (textMeshProUgui2 != null)
                    {
                        textMeshProUgui2.text = text3;
                        GameObject gameObject1 = this.completedIcon;
                        ChallengeData challengeData3 = this.__field_challengeData;
                        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                        bool flag1 = MyAchievements.IsUnlocked(challengeData3);
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive(flag1);
                            GameObject gameObject2 = this.completedOverlay;
                            bool flag2 = MyAchievements.IsUnlocked(this.__field_challengeData);
                            if (gameObject2 != null)
                            {
                                gameObject2.SetActive(flag2);
                                if (this.disabledOverlay == null)
                                {
                                    var obj15 = this.disabledOverlay;
                                }
                                else
                                {
                                    this.disabledOverlay.SetActive(false);
                                    this.__field_canSelect = true;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3720C0 VA: 0x1803720C0
    public void SetHidden()
    {
        object obj3;
        if (this.t_name == null)
        {
            obj3 = this.t_name;
        }
        else
        {
            this.t_name.text = "??";
            if (this.t_silver == null)
            {
                obj3 = this.t_silver;
            }
            else
            {
                this.t_silver.text = "";
                GameObject gameObject1 = this.completedIcon;
                ChallengeData challengeData1 = this.__field_challengeData;
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                bool flag1 = MyAchievements.IsUnlocked(challengeData1);
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(flag1);
                    GameObject gameObject2 = this.completedOverlay;
                    bool flag2 = MyAchievements.IsUnlocked(this.__field_challengeData);
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(flag2);
                        if (this.disabledOverlay == null)
                        {
                            obj3 = this.disabledOverlay;
                        }
                        else
                        {
                            this.disabledOverlay.SetActive(true);
                            this.__field_canSelect = false;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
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
