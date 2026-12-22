// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5042

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyButtonTabsQuest : MyButtonTabs
{
    public TextMeshProUGUI t_progress; // 0x98
    public TextMeshProUGUI t_unlcaimed; // 0xa0
    public RawImage i_progressBar; // 0xa8
    public GameObject unclaimedUi; // 0xb0
    [global::System.NonSerialized] public EAchievementType achievementType; // 0xb8
    [global::System.NonSerialized] public int unclaimed; // 0xbc
    // RVA: 0x554C00 VA: 0x180554C00
    public void Awake()
    {
        base.Awake();
        Action<MyAchievement> action11 = ProgressionSaveFile.A_AchievementClaimed;
        Action<MyAchievement> action12 = new Action<MyAchievement>(this.OnClaimed);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyAchievement> action13 = delegate1 as Action<MyAchievement>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_AchievementClaimed = action13;
            Action<MyAchievement> action14 = delegate1 as Action<MyAchievement>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_AchievementClaimed = null;
        }
    }
    // RVA: 0x554E80 VA: 0x180554E80
    public void OnDestroy()
    {
        Action<MyAchievement> action11 = ProgressionSaveFile.A_AchievementClaimed;
        Action<MyAchievement> action12 = new Action<MyAchievement>(this.OnClaimed);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyAchievement> action13 = delegate1 as Action<MyAchievement>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_AchievementClaimed = action13;
            Action<MyAchievement> action14 = delegate1 as Action<MyAchievement>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_AchievementClaimed = null;
        }
    }
    // RVA: 0x554FB0 VA: 0x180554FB0
    public void Set(EAchievementType achievementType)
    {
        object obj5;
        int num1;
        int num2;
        int num3;
        num1 = 0;
        num2 = 0;
        num3 = 0;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.GetAchievementTypeProgress(achievementType, out num1, out num2, out num3);
        this.unclaimed = num3;
        this.achievementType = achievementType;
        object obj1 = (object)(num1);
        object obj2 = (object)(num2);
        TextMeshProUGUI textMeshProUgui1 = this.t_progress;
        string text1 = string.Format("{0} / {1}", obj1, obj2);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        if (num2 <= 0)
        {
            if (this.unclaimedUi == null)
            {
                obj5 = this.unclaimedUi;
            }
            else
            {
                this.unclaimedUi.SetActive((num3 > 0));
                TextMeshProUGUI textMeshProUgui2 = this.t_unlcaimed;
                string text2 = num3.ToString();
                if (textMeshProUgui2 != null)
                {
                    textMeshProUgui2.text = text2;
                    return;
                }
            }
        }
        else
        {
            if (this.i_progressBar == null)
            {
                obj5 = this.i_progressBar;
            }
            else
            {
                Transform transform1 = this.i_progressBar.transform;
                float real1 = (float)(num1) / (float)(num2);
                if (transform1 == null)
                {
                    float real2 = (float)(num2);
                }
                else
                {
                    transform1.localScale = new Vector3 { x = (float)(num1) / (float)(num2), y = 1.0f, z = 1.0f };
                    RawImage rawImage1 = this.i_progressBar;
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    Color color1 = MyColorUtility.GetRedToGreenGradient((float)(num1) / (float)(num2));
                    if (rawImage1 == null)
                    {
                        float real4 = color1.a;
                        float real5 = color1.b;
                        float real6 = color1.g;
                        float real7 = color1.r;
                    }
                    else
                    {
                        float real8 = color1.r;
                        float real9 = color1.g;
                        float real10 = color1.b;
                        float real11 = color1.a;
                        float real12 = color1.r;
                        float real13 = color1.g;
                        float real14 = color1.b;
                        float real15 = color1.a;
                        rawImage1.color = new Color { r = real8, g = real9, b = real10, a = real11 };
                        if (this.unclaimedUi == null)
                        {
                            obj5 = this.unclaimedUi;
                        }
                        else
                        {
                            this.unclaimedUi.SetActive((num3 > 0));
                            var obj13 = this.t_unlcaimed;
                            string text3 = num3.ToString();
                            if (obj13 != null)
                            {
                                obj13.text = text3;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x554D40 VA: 0x180554D40
    public void OnClaimed(MyAchievement achievement)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (achievement == null)
        {
            return;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_unlcaimed;
        if (!(textMeshProUgui1 == null))
        {
            GameObject gameObject1 = this.unclaimedUi;
            if (!(gameObject1 == null))
            {
                if (achievement == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((int)(achievement.achievementType)) != unchecked((int)(this.achievementType)))
                {
                    var obj7 = this.achievementType;
                }
                else
                {
                    this.unclaimed -= 1;
                    TextMeshProUGUI textMeshProUgui2 = this.t_unlcaimed;
                    string text1 = this.unclaimed.ToString();
                    if (textMeshProUgui2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    textMeshProUgui2.text = text1;
                    if (this.unclaimed > 0)
                    {
                        return;
                    }
                    if (this.unclaimedUi == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.unclaimedUi.SetActive(false);
                    return;
                }
            }
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonTabsQuest() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
