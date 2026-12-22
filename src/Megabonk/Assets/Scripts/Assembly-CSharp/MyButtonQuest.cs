using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5035

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonQuest : MyButton
{
    public TextMeshProUGUI t_description; // 0x58
    public TextMeshProUGUI t_reward; // 0x60
    public TextMeshProUGUI t_progress; // 0x68
    public TextMeshProUGUI t_claimAmount; // 0x70
    public RawImage i_icon; // 0x78
    public RawImage i_progressBar; // 0x80
    public RawImage i_outline; // 0x88
    public RawImage i_background; // 0x90
    public MaskableGraphic i_colorBg; // 0x98
    public MaskableGraphic i_colorOutline; // 0xa0
    public MaskableGraphic i_completeCheck; // 0xa8
    public GameObject claimOverlay; // 0xb0
    public GameObject incompleteOverlay; // 0xb8
    public GameObject rewardContainer; // 0xc0
    public GameObject hoveringOverlay; // 0xc8
    [global::System.NonSerialized] public MyAchievement __field_achievement; // 0xd0
    public Color bgColorDefault; // 0xd8
    public Color bgColorCompleted; // 0xe8
    public static Action<MyButtonQuest> A_Select; // static @0x0
    public static Action<MyButtonQuest> A_Hover; // static @0x8
    public MyAchievement achievement
    {
        // RVA: 0x3AE620 VA: 0x1803AE620
        get
        {
            return this.__field_achievement;
        }
        // RVA: 0x553E90 VA: 0x180553E90
        set
        {
            this.__field_achievement = value;
        }
    }
    // RVA: 0x553690 VA: 0x180553690
    public void Set(MyAchievement achievement)
    {
        this.__field_achievement = achievement;
        bool completed = achievement.IsCompleted();
        bool claimed = achievement.IsClaimed();
        this.t_description.text = achievement.GetUnlockRequirement();
        this.t_reward.text = string.Format("<size=110%><sprite name=silver></size> {0}", achievement.GetSilverReward());
        Color dc = MyColorUtility.DifficultyToColor(achievement.difficulty);
        this.i_colorOutline.color = dc;
        this.i_completeCheck.color = Color.Lerp(dc, Color.white, 0.4f);
        this.i_colorBg.color = completed ? this.bgColorCompleted : this.bgColorDefault;
        float frac;
        if (achievement.IsTrackingStat())
        {
            float v = Mathf.Clamp(MyStats.GetStat(achievement.statName), 0f, achievement.targetValue);
            this.t_progress.text = string.Format("{0:N0}/{1:N0}", v, achievement.targetValue);
            frac = v / achievement.targetValue;
        }
        else
        {
            frac = (claimed || completed) ? 1f : 0f;
            this.t_progress.text = frac > 0f ? "1 / 1" : "0 / 1";
        }
        this.i_progressBar.transform.localScale = new Vector3(frac, 1f, 1f);
        this.i_progressBar.color = MyColorUtility.GetRedToGreenGradient(frac);
        this.i_icon.texture = achievement.GetIcon();
        float ic = completed ? 1f : 0f;
        this.i_icon.color = new Color(ic, ic, ic, 1f);
        this.t_claimAmount.text = "<size=115%><sprite name=silver></size> " + achievement.GetSilverReward().ToString();
        this.claimOverlay.SetActive(completed && !claimed);
        this.rewardContainer.SetActive(!completed && !claimed);
        this.i_completeCheck.gameObject.SetActive(completed || claimed);
    }
    // RVA: 0x553D80 VA: 0x180553D80 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            if (this.hoveringOverlay == null)
            {
                throw new NullReferenceException();
            }
            this.hoveringOverlay.SetActive(true);
            this.isHovering = true;
            if (MyButtonQuest.A_Hover == null)
            {
                return;
            }
            MyButtonQuest.A_Hover.Invoke(this);
            return;
        }
    }
    // RVA: 0x553E00 VA: 0x180553E00 Slot: 6
    public override void StopHover()
    {
        if (this.hoveringOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoveringOverlay.SetActive(false);
        this.isHovering = false;
    }
    // RVA: 0x5535E0 VA: 0x1805535E0 Slot: 7
    public override void OnClick()
    {
        unsafe
        {
            float real1 = Time.time;
            if ((this.selectedAtTime > real1 - 0.1f) == true)
            {
                float real2 = this.selectedAtTime;
                return;
            }
            MyAchievement myAchievement1 = this.__field_achievement;
            if (myAchievement1 != null)
            {
                goto L_180553687;
            }
            float real3 = this.selectedAtTime;
            L_180553686:
            throw new NullReferenceException();
            L_180553687:
            if (myAchievement1.IsCompleted())
            {
                MyAchievement myAchievement2 = this.__field_achievement;
                if (myAchievement2 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(myAchievement2.IsClaimed()))
                {
                    this.Claim();
                }
            }
            if (MyButtonQuest.A_Select == null)
            {
                Action<MyButtonQuest> action11 = MyButtonQuest.A_Select;
                return;
            }
            MyButtonQuest.A_Select.Invoke(this);
            return;
        }
    }
    // RVA: 0x553E30 VA: 0x180553E30
    public void TryClaimButton()
    {
        MyAchievement myAchievement1 = this.__field_achievement;
        if (myAchievement1 != null)
        {
            if (!(myAchievement1.IsCompleted()))
            {
                return;
            }
            MyAchievement myAchievement2 = this.__field_achievement;
            if (myAchievement2 != null)
            {
                if (myAchievement2.IsClaimed())
                {
                    return;
                }
                this.Claim(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5534B0 VA: 0x1805534B0
    public void Claim()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.progression == null)
            {
                obj2 = saveManager1.progression;
            }
            else
            {
                saveManager1.progression.ClaimAchievement(this.__field_achievement);
                if (this.claimOverlay == null)
                {
                    obj2 = this.claimOverlay;
                }
                else
                {
                    this.claimOverlay.SetActive(false);
                    if (this.t_claimAmount == null)
                    {
                        obj2 = this.t_claimAmount;
                    }
                    else
                    {
                        MenuParticles menuParticles1 = MenuParticles.Instance;
                        Transform transform1 = this.t_claimAmount.transform;
                        if (transform1 != null)
                        {
                            Vector3 vector31 = transform1.position;
                            if (menuParticles1 == null)
                            {
                                float real1 = vector31.z;
                                float real2 = vector31.y;
                                float real3 = vector31.x;
                            }
                            else
                            {
                                float real4 = vector31.z;
                                float real5 = vector31.z;
                                float real6 = vector31.y;
                                float real7 = vector31.x;
                                float real8 = vector31.x;
                                float real9 = vector31.y;
                                menuParticles1.CoinEffect(new Vector3 { x = real7, y = real6, z = real5 });
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonQuest() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
