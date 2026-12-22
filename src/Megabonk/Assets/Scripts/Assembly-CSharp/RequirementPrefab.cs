// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5141

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class RequirementPrefab : MonoBehaviour
{
    public GameObject checkMark; // 0x20
    public GameObject progress; // 0x28
    public TextMeshProUGUI t_requirement; // 0x30
    public RawImage progressBar; // 0x38
    public TextMeshProUGUI t_progress; // 0x40
    // RVA: 0x371130 VA: 0x180371130
    public void Set(MyAchievement ach)
    {
        string text2;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (ach != null);
        bool flag3;
        if (flag1)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(ach);
            flag3 = flag2;
        }
        else
        {
            flag3 = flag1;
        }
        if (this.checkMark != null)
        {
            goto L_180371466;
        }
        GameObject gameObject1 = this.checkMark;
        L_180371465:
        throw new NullReferenceException();
        L_180371466:
        this.checkMark.SetActive(flag3);
        TextMeshProUGUI textMeshProUgui1 = this.t_requirement;
        if (!(ach == null))
        {
            if (ach == null)
            {
                throw new NullReferenceException();
            }
            string text1 = ach.GetUnlockRequirement();
            text2 = text1;
        }
        else
        {
            text2 = "Available in Full Game";
        }
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text2;
        if (ach != null)
        {
            if (ach == null)
            {
                throw new NullReferenceException();
            }
            if (ach.IsTrackingStat())
            {
                object obj11;
                if (this.progress == null)
                {
                    obj11 = this.progress;
                }
                else
                {
                    this.progress.SetActive(true);
                    TextMeshProUGUI textMeshProUgui2 = this.t_progress;
                    string text3 = ach.statName;
                    RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                    float real1 = MyStats.GetStat(text3);
                    float real2 = (float)(ach.targetValue);
                    float real3 = (real1 < real2 ? real1 : real2);
                    object obj14 = (object)(real3);
                    int num1 = ach.targetValue;
                    object obj15 = (object)(num1);
                    string text4 = string.Format("{0:N0} / {1:N0}", obj14, obj15);
                    if (textMeshProUgui2 != null)
                    {
                        textMeshProUgui2.text = text4;
                        float real5 = MyStats.GetStat(ach.statName);
                        float real6 = real5 / (float)(ach.targetValue);
                        float real7 = (0f > real6) == true ? 0.0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
                        if (this.progressBar == null)
                        {
                            obj11 = this.progressBar;
                        }
                        else
                        {
                            Transform transform1 = this.progressBar.transform;
                            if (transform1 != null)
                            {
                                transform1.localScale = new Vector3 { x = real7, y = 1.0f, z = 1.0f };
                                RawImage rawImage1 = this.progressBar;
                                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                Color color1 = MyColorUtility.GetRedToGreenGradient(real7);
                                if (rawImage1 == null)
                                {
                                    float real9 = color1.a;
                                    float real10 = color1.b;
                                    float real11 = color1.g;
                                    float real12 = color1.r;
                                }
                                else
                                {
                                    float real13 = color1.r;
                                    float real14 = color1.g;
                                    float real15 = color1.b;
                                    float real16 = color1.a;
                                    float real17 = color1.r;
                                    float real18 = color1.g;
                                    float real19 = color1.b;
                                    float real20 = color1.a;
                                    rawImage1.color = new Color { r = real13, g = real14, b = real15, a = real16 };
                                    return;
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        if (this.progress == null)
        {
            throw new NullReferenceException();
        }
        this.progress.SetActive(false); return;
    }
    // RVA: 0x370F40 VA: 0x180370F40
    public void Set(UnlockableBase unlockable)
    {
        GameObject gameObject1;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.IsPurchased(unlockable);
        if (this.checkMark == null)
        {
            gameObject1 = this.checkMark;
        }
        else
        {
            this.checkMark.SetActive(flag1);
            TextMeshProUGUI textMeshProUgui1 = this.t_requirement;
            string[] textArray1 = new string[5];
            string text1 = LocalizationUtility.GetLocalizedString("Main Menu", "BUTTON_BUY_PURCHASE");
            if (textArray1 != null)
            {
                if (unchecked((uint)(textArray1.Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x0] = text1;
                if (unchecked((uint)(textArray1.Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x1] = ": ";
                if (unlockable != null)
                {
                    string text2 = unlockable.GetUnlockableTypeDisplayString();
                    if (unchecked((uint)(textArray1.Length)) <= 2)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x2] = text2;
                    if (unchecked((uint)(textArray1.Length)) <= 3)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x3] = " - ";
                    string text3 = unlockable.GetName();
                    if (unchecked((uint)(textArray1.Length)) <= 4)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x4] = text3;
                    string text4 = string.Concat(textArray1);
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text4;
                        if (this.progress == null)
                        {
                            gameObject1 = this.progress;
                        }
                        else
                        {
                            this.progress.SetActive(false); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x370ED0 VA: 0x180370ED0
    public void HideBar()
    {
        object obj1;
        if (this.progress == null)
        {
            obj1 = this.progress;
        }
        else
        {
            this.progress.SetActive(false);
            if (this.t_progress == null)
            {
                obj1 = this.t_progress;
            }
            else
            {
                this.t_progress.text = "";
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public RequirementPrefab() : base()
    {
        {} return;
    }
}
