using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5201

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChallengeData : MyAchievement
{
    public EMap map; // 0x80
    public int tier; // 0x84
    public float silverMultiplier; // 0x88
    public string suggestionAuthor; // 0x90
    public int requiresNumChallengesCompleted; // 0x98
    public ChallengeData prerequisiteChallenge; // 0xa0
    public ChallengeModifier[] challengeModifiers; // 0xa8
    public ChallengeWinCondition winCondition; // 0xb0
    // RVA: 0x3800C0 VA: 0x1803800C0 Slot: 5
    public override string GetDisplayName()
    {
        if (this.localizedName == null)
        {
            UnlockableBase unlockableBase1 = this.__field_unlockable;
            if (unlockableBase1 != null)
            {
                string text1 = unlockableBase1.GetName();
                return text1;
            }
        }
        else if (this.localizedName.IsEmpty)
        {
            UnlockableBase unlockableBase2 = this.__field_unlockable;
            if (unlockableBase2 != null)
            {
                string text2 = unlockableBase2.GetName();
                return text2;
            }
        }
        else
        {
            int num1 = this.tier;
            if (num1 > 0)
            {
                if (this.localizedName == null)
                {
                    throw new NullReferenceException();
                }
                string text3 = this.localizedName.GetLocalizedString();
                int num2 = this.tier;
                int num3 = num2 + 1;
                object obj8 = (object)(num3);
                string text4 = string.Format(" {0}", obj8);
                string text5 = string.Concat(text3, text4);
                return text5;
            }
            if (this.localizedName == null)
            {
                var obj11 = this.localizedName;
            }
            else
            {
                return this.localizedName.GetLocalizedString(); /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3801C0 VA: 0x1803801C0 Slot: 6
    public override string GetUnlockRequirement()
    {
        unsafe
        {
            LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
            object[] objectArray1 = new object[1];
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            int num1 = this.tier;
            int num2 = num1 + 1;
            string text1 = num2.ToString();
            if (dictionary21 != null)
            {
                dictionary21.Add("tier", text1);
                if (objectArray1 != null)
                {
                    var obj5 = dictionary21;
                    if (obj5 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                    if (unchecked((uint)(objectArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    objectArray1[0x0] = dictionary21;
                    if (localizedString1 != null)
                    {
                        string text2 = localizedString1.GetLocalizedString(objectArray1);
                        string[] textArray1 = new string[6];
                        if (textArray1 != null)
                        {
                            if (unchecked((uint)(textArray1.Length)) <= 0)
                            {
                                throw new IndexOutOfRangeException();
                            }
                            textArray1[0x0] = "[";
                            if (DataManager.Instance == null)
                            {
                                DataManager dataManager1 = DataManager.Instance;
                            }
                            else
                            {
                                MapData mapData1 = DataManager.Instance.GetMap(this.map);
                                if (mapData1 != null)
                                {
                                    string text3 = mapData1.GetName();
                                    if (unchecked((uint)(textArray1.Length)) <= 1)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    textArray1[0x1] = text3;
                                    if (unchecked((uint)(textArray1.Length)) <= 2)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    textArray1[0x2] = " ";
                                    if (unchecked((uint)(textArray1.Length)) <= 3)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    textArray1[0x3] = text2;
                                    if (unchecked((uint)(textArray1.Length)) <= 4)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    textArray1[0x4] = " - ";
                                    string text4 = this.GetDisplayName();
                                    if (unchecked((uint)(textArray1.Length)) <= 5)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    textArray1[0x5] = text4;
                                    string text5 = string.Concat(textArray1);
                                    return text5;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x37FDF0 VA: 0x18037FDF0
    public bool CanShow()
    {
        ChallengeData challengeData1 = this.prerequisiteChallenge;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (challengeData1 != null)
        {
            ChallengeData challengeData2 = this.prerequisiteChallenge;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(challengeData2);
            if (!(flag2))
            {
                return flag2;
            }
        }
        Type type1 = typeof(EMyStat);
        string text1 = (EMyStat.challengesCompleted).ToString();
        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
        float real1 = MyStats.GetStat(text1);
        int num3 = this.requiresNumChallengesCompleted;
        return (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue) >= num3;
    }
    // RVA: 0x3801B0 VA: 0x1803801B0
    public string GetSilverMultiplier()
    {
        return MyStringUtil.ShowOnlyDecimals(this.silverMultiplier); /* tail */
    }
    // RVA: 0x37FF10 VA: 0x18037FF10 Slot: 7
    public override int CompareTo(MyAchievement otherAch)
    {
        ChallengeData o = otherAch as ChallengeData;
        if (o == null) return base.CompareTo(otherAch);
        if (this == o) return 0;
        int c = this.map.CompareTo(o.map);
        if (c != 0) return c;
        c = this.tier.CompareTo(o.tier);
        if (c != 0) return c;
        c = this.sortingOrder.CompareTo(o.sortingOrder);
        if (c != 0) return c;
        return string.Compare(this.internalName, o.internalName, StringComparison.Ordinal);
    }
    // RVA: 0x380490 VA: 0x180380490
    public ChallengeData() : base()
    {
        this.silverMultiplier = 1.0f;
    }
}
