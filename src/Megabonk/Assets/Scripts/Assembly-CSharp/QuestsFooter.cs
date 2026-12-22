// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5099

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class QuestsFooter : MonoBehaviour
{
    public UnlockContainer achievementContainer; // 0x20
    public TextMeshProUGUI t_description; // 0x28
    public TextMeshProUGUI t_unlock; // 0x30
    public TextMeshProUGUI t_reward; // 0x38
    public GameObject checkMark; // 0x40
    public RawImage i_progressBar; // 0x48
    public TextMeshProUGUI t_progress; // 0x50
    // RVA: 0x574700 VA: 0x180574700
    public void Awake()
    {
        UnlockContainer unlockContainer1 = this.achievementContainer;
        if (unlockContainer1 != null)
        {
            object obj2;
            unlockContainer1.SetEmpty();
            if (this.t_description == null)
            {
                obj2 = this.t_description;
            }
            else
            {
                this.t_description.text = string.Empty;
                if (this.t_unlock == null)
                {
                    obj2 = this.t_unlock;
                }
                else
                {
                    this.t_unlock.text = string.Empty;
                    if (this.t_reward == null)
                    {
                        obj2 = this.t_reward;
                    }
                    else
                    {
                        this.t_reward.text = string.Empty;
                        Action<MyButtonQuest> action11 = MyButtonQuest.A_Hover;
                        Action<MyButtonQuest> action12 = new Action<MyButtonQuest>(this.OnAchievementHover);
                        Delegate delegate1 = Delegate.Combine(action11, action12);
                        if (delegate1 != null)
                        {
                            Action<MyButtonQuest> action13 = delegate1 as Action<MyButtonQuest>;
                            if (action13 == null)
                            {
                                throw new InvalidCastException();
                            }
                            MyButtonQuest.A_Hover = action13;
                            Action<MyButtonQuest> action14 = delegate1 as Action<MyButtonQuest>;
                            if (action14 == null)
                            {
                                throw new InvalidCastException();
                            }
                        }
                        else
                        {
                            MyButtonQuest.A_Hover = null;
                        }
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x574E40 VA: 0x180574E40
    public void OnDestroy()
    {
        Action<MyButtonQuest> action11 = MyButtonQuest.A_Hover;
        Action<MyButtonQuest> action12 = new Action<MyButtonQuest>(this.OnAchievementHover);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonQuest> action13 = delegate1 as Action<MyButtonQuest>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonQuest.A_Hover = action13;
            Action<MyButtonQuest> action14 = delegate1 as Action<MyButtonQuest>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonQuest.A_Hover = null;
        }
    }
    // RVA: 0x574F70 VA: 0x180574F70
    public void SetEmpty()
    {
        UnlockContainer unlockContainer1 = this.achievementContainer;
        if (unlockContainer1 != null)
        {
            object obj2;
            unlockContainer1.SetEmpty();
            if (this.t_description == null)
            {
                obj2 = this.t_description;
            }
            else
            {
                this.t_description.text = string.Empty;
                if (this.t_unlock == null)
                {
                    obj2 = this.t_unlock;
                }
                else
                {
                    this.t_unlock.text = string.Empty;
                    if (this.t_reward == null)
                    {
                        obj2 = this.t_reward;
                    }
                    else
                    {
                        this.t_reward.text = string.Empty;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5748E0 VA: 0x1805748E0
    public void OnAchievementHover(MyButtonQuest questButton)
    {
        object obj13;
        float real20;
        float real21;
        float real22;
        float real23;
        if (questButton != null)
        {
            goto L_180574e2a;
        }
        L_180574e29:
        throw new NullReferenceException();
        L_180574e2a:
        UnlockContainer unlockContainer1 = this.achievementContainer;
        if (unlockContainer1 == null)
        {
            throw new NullReferenceException();
        }
        unlockContainer1.SetAchievement(questButton.__field_achievement);
        MyAchievement myAchievement1 = questButton.__field_achievement;
        if (myAchievement1 == null)
        {
            throw new NullReferenceException();
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_description;
        string text1 = myAchievement1.GetUnlockRequirement();
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        MyAchievement myAchievement2 = questButton.__field_achievement;
        if (myAchievement2 == null)
        {
            throw new NullReferenceException();
        }
        TextMeshProUGUI textMeshProUgui2 = this.t_unlock;
        string text2 = myAchievement2.GetUnlockedString();
        if (textMeshProUgui2 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui2.text = text2;
        MyAchievement myAchievement3 = questButton.__field_achievement;
        if (myAchievement3 == null)
        {
            throw new NullReferenceException();
        }
        TextMeshProUGUI textMeshProUgui3 = this.t_reward;
        string text3 = myAchievement3.GetRewardString();
        if (textMeshProUgui3 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui3.text = text3;
        if (this.t_unlock == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.t_unlock.gameObject;
        if (this.t_unlock == null)
        {
            throw new NullReferenceException();
        }
        string text4 = this.t_unlock.text;
        bool flag1 = string.IsNullOrEmpty(text4);
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(!(flag1));
        MyAchievement myAchievement4 = questButton.__field_achievement;
        if (myAchievement4 == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject2 = this.checkMark;
        bool flag2 = myAchievement4.IsCompleted();
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(flag2);
        MyAchievement myAchievement5 = questButton.__field_achievement;
        if (myAchievement5 == null)
        {
            throw new NullReferenceException();
        }
        bool flag3 = myAchievement5.IsTrackingStat();
        MyAchievement myAchievement6 = questButton.__field_achievement;
        if (flag3)
        {
            if (myAchievement6 != null)
            {
                string text5 = myAchievement6.statName;
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                float real1 = MyStats.GetStat(text5);
                MyAchievement myAchievement7 = questButton.__field_achievement;
                if (myAchievement7 != null)
                {
                    float real2 = (float)(myAchievement7.targetValue);
                    float real3 = (0f > real1) == true ? 0.0f : (real1 > real2) == true ? (float)(myAchievement7.targetValue) : real1;
                    object obj26 = (object)(real3);
                    MyAchievement myAchievement8 = questButton.__field_achievement;
                    if (myAchievement8 == null)
                    {
                        var obj28 = this.t_progress;
                    }
                    else
                    {
                        int num1 = myAchievement8.targetValue;
                        object obj29 = (object)(num1);
                        TextMeshProUGUI textMeshProUgui4 = this.t_progress;
                        string text6 = string.Format("{0:N0}/{1:N0}", obj26, obj29);
                        if (textMeshProUgui4 != null)
                        {
                            textMeshProUgui4.text = text6;
                            MyAchievement myAchievement9 = questButton.__field_achievement;
                            if (myAchievement9 != null)
                            {
                                float real5 = (float)(myAchievement9.targetValue);
                                if (this.i_progressBar == null)
                                {
                                    var obj33 = this.i_progressBar;
                                    float real6 = real3 / (float)(myAchievement9.targetValue);
                                }
                                else
                                {
                                    float real7 = real3 / (float)(myAchievement9.targetValue);
                                    Transform transform1 = this.i_progressBar.transform;
                                    if (transform1 != null)
                                    {
                                        transform1.localScale = new Vector3 { x = real7, y = 1.0f, z = 1.0f };
                                        RawImage rawImage1 = this.i_progressBar;
                                        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                        Color color1 = MyColorUtility.GetRedToGreenGradient(real7);
                                        if (rawImage1 == null)
                                        {
                                            float real8 = color1.a;
                                            float real9 = color1.b;
                                            float real10 = color1.g;
                                            float real11 = color1.r;
                                        }
                                        else
                                        {
                                            float real12 = color1.r;
                                            float real13 = color1.g;
                                            float real14 = color1.b;
                                            float real15 = color1.a;
                                            float real16 = color1.r;
                                            float real17 = color1.g;
                                            float real18 = color1.b;
                                            float real19 = color1.a;
                                            rawImage1.color = new Color { r = real12, g = real13, b = real14, a = real15 };
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        if (myAchievement6 == null)
        {
            throw new NullReferenceException();
        }
        if (!(myAchievement6.IsCompleted()))
        {
            MyAchievement myAchievement10 = questButton.__field_achievement;
            if (myAchievement10 == null)
            {
                throw new NullReferenceException();
            }
            if (!(myAchievement10.IsClaimed()))
            {
                if (this.i_progressBar == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = this.i_progressBar.transform;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                transform2.localScale = new Vector3 { x = 0.0f, y = 1.0f, z = 1.0f };
                RawImage rawImage2 = this.i_progressBar;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color2 = MyColorUtility.GetRedToGreenGradient(0f);
                if (rawImage2 == null)
                {
                    throw new NullReferenceException();
                }
                float real24 = color2.r;
                float real25 = color2.g;
                float real26 = color2.b;
                float real27 = color2.a;
                float real28 = color2.r;
                float real29 = color2.g;
                float real30 = color2.b;
                float real31 = color2.a;
                rawImage2.color = new Color { r = real24, g = real25, b = real26, a = real27 };
                if (this.t_progress == null)
                {
                    throw new NullReferenceException();
                }
                this.t_progress.text = "0 / 1";
                return;
            }
        }
        if (this.i_progressBar == null)
        {
            throw new NullReferenceException();
        }
        Transform transform3 = this.i_progressBar.transform;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        transform3.localScale = new Vector3 { x = 1.0f, y = 1.0f, z = 1.0f };
        RawImage rawImage3 = this.i_progressBar;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color3 = MyColorUtility.GetRedToGreenGradient(1.0f);
        if (rawImage3 == null)
        {
            throw new NullReferenceException();
        }
        float real32 = color3.r;
        float real33 = color3.g;
        float real34 = color3.b;
        float real35 = color3.a;
        float real36 = color3.r;
        float real37 = color3.g;
        float real38 = color3.b;
        float real39 = color3.a;
        rawImage3.color = new Color { r = real32, g = real33, b = real34, a = real35 };
        if (this.t_progress == null)
        {
            throw new NullReferenceException();
        }
        this.t_progress.text = "1 / 1";
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public QuestsFooter() : base()
    {
        {} return;
    }
}
