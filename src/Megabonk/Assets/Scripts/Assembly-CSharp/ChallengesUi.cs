using System.Collections;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5086

using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChallengesUi : Window
{
    public GameObject challengeButtonPrefab; // 0x50
    public SelectionGroupToggleSingle challengesSelectionGroup; // 0x58
    [global::System.NonSerialized] public List<SelectionGroupToggleSingleButtonChallenge> challengeButtons; // 0x60
    public MapSelectionUi mapSelectionUi; // 0x68
    public MyButton btn_confirm; // 0x70
    [global::System.NonSerialized] public SelectionGroupToggleSingleButton hoverBtn; // 0x78
    [global::System.NonSerialized] public Color completedColor; // 0x80
    [global::System.NonSerialized] public Color notCompletedColor; // 0x90
    public TextMeshProUGUI t_name; // 0xa0
    public TextMeshProUGUI t_stats; // 0xa8
    public TextMeshProUGUI t_description; // 0xb0
    public TextMeshProUGUI t_silver; // 0xb8
    public TextMeshProUGUI t_completed; // 0xc0
    public TextMeshProUGUI t_author; // 0xc8
    public TextMeshProUGUI t_header; // 0xd0
    public TextMeshProUGUI t_winCondition; // 0xd8
    public TextMeshProUGUI t_reward; // 0xe0
    public TextMeshProUGUI t_leaderboards; // 0xe8
    // RVA: 0x561F40 VA: 0x180561F40
    public void Awake()
    {
        base.Awake();
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.challengesSelectionGroup;
        if (selectionGroupToggleSingle1 == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action11 = selectionGroupToggleSingle1.A_ButtonSelected;
        Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnChallengeSelected);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action13;
            Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
        Action<SelectionGroupToggleSingleButtonChallenge> action15 = SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered;
        Action<SelectionGroupToggleSingleButtonChallenge> action16 = new Action<SelectionGroupToggleSingleButtonChallenge>(this.OnChallengeHovered);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<SelectionGroupToggleSingleButtonChallenge> action17 = delegate2 as Action<SelectionGroupToggleSingleButtonChallenge>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = action17;
            Action<SelectionGroupToggleSingleButtonChallenge> action18 = delegate2 as Action<SelectionGroupToggleSingleButtonChallenge>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = null;
        }
    }
    // RVA: 0x563FD0 VA: 0x180563FD0
    public void Start()
    {
        unsafe
        {
            base.Start();
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            if (dictionary21 != null)
            {
                dictionary21.Add("reward_icon", "<size=115%><sprite name=silver></size>");
                int num1 = 1065353216;
                object obj8 = (object)(num1);
                string text1 = string.Format("+{0}%", obj8);
                dictionary21.Add("value", text1);
                TextMeshProUGUI textMeshProUgui1 = this.t_reward;
                LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "REWARD");
                object[] objectArray1 = new object[1];
                if (objectArray1 != null)
                {
                    var obj13 = dictionary21;
                    if (obj13 == null)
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
                        string text3 = string.Concat(text2, ":");
                        if (textMeshProUgui1 != null)
                        {
                            textMeshProUgui1.text = text3;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x562B10 VA: 0x180562B10
    public void OnDestroy()
    {
        base.OnDestroy();
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.challengesSelectionGroup;
        if (selectionGroupToggleSingle1 == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action11 = selectionGroupToggleSingle1.A_ButtonSelected;
        Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnChallengeSelected);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action13;
            Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
        Action<SelectionGroupToggleSingleButtonChallenge> action15 = SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered;
        Action<SelectionGroupToggleSingleButtonChallenge> action16 = new Action<SelectionGroupToggleSingleButtonChallenge>(this.OnChallengeHovered);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<SelectionGroupToggleSingleButtonChallenge> action17 = delegate2 as Action<SelectionGroupToggleSingleButtonChallenge>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = action17;
            Action<SelectionGroupToggleSingleButtonChallenge> action18 = delegate2 as Action<SelectionGroupToggleSingleButtonChallenge>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = null;
        }
    }
    // RVA: 0x5621E0 VA: 0x1805621E0
    public void OnChallengeHovered(SelectionGroupToggleSingleButtonChallenge btn)
    {
        this.hoverBtn = btn;
        ChallengeData c = btn.__field_challengeData;
        if (c == null) { this.SetEmpty(); return; }
        if (!c.CanShow()) { this.SetHidden(c); return; }
        this.t_completed.gameObject.SetActive(true);
        this.t_reward.gameObject.SetActive(true);
        this.t_leaderboards.gameObject.SetActive(true);
        this.t_name.text = c.GetDisplayName() ?? "";
        this.UpdateStatsText(c);
        this.t_description.text = c.localizedDescription.IsEmpty ? "" : c.GetUnlockRequirement() ?? "";
        this.t_winCondition.text = c.winCondition.GetDescription() ?? "";
        this.t_silver.text = "<sprite name=silver> <size=90%>" + c.GetSilverMultiplier() + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier);
        this.t_author.text = string.IsNullOrEmpty(c.suggestionAuthor) ? "" : Localized("SUGGESTION", new Dictionary<string, string> { { "name", c.suggestionAuthor } });
        this.t_reward.text = Localized("REWARD", new Dictionary<string, string> { { "reward_icon", "<size=115%><sprite name=silver></size>" }, { "value", "+1%" } });
        bool done = MyAchievements.IsUnlocked((MyAchievement)c);
        this.t_completed.text = done
            ? "<sprite name=\"check\" tint> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "COMPLETED", "Completed", false)
            : "<sprite name=x> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "NOT_COMPLETED", "Not completed", false);
        this.t_completed.color = done ? this.completedColor : this.notCompletedColor;
        this.t_reward.color = done ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
    }
    // RVA: 0x5641F0 VA: 0x1805641F0
    public void UpdateStatsText(ChallengeData challengeData)
    {
        unsafe
        {
            List<StatModifier>.Enumerator list11 = default;
            long num1 = 0;
            if (this.t_stats != null)
            {
                goto L_1805649a0;
            }
            var obj7 = this.t_stats;
            L_180564922:
            throw new NullReferenceException();
            L_1805649a0:
            this.t_stats.text = string.Empty;
            List<StatModifier> list12 = new List<StatModifier>();
            List<StatModifier> list13 = new List<StatModifier>();
            if (challengeData == null)
            {
                throw new NullReferenceException();
            }
            ChallengeModifier[] challengeModifierArray1 = challengeData.challengeModifiers;
            if (challengeModifierArray1 == null)
            {
                throw new NullReferenceException();
            }
            List<StatModifier> list14 = list12;
            ChallengeModifier[] challengeModifierArray2 = challengeModifierArray1;
            int num2 = 0;
            while (!(num2 >= challengeModifierArray2.Length))
            {
                if (unchecked((uint)(num2)) >= unchecked((uint)(challengeModifierArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                ChallengeModifier challengeModifier1 = challengeModifierArray2[unchecked((long)(int)(num2))];
                if (challengeModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                if (challengeModifier1.statModifiers == null)
                {
                    throw new NullReferenceException();
                }
                List<StatModifier> list15 = list14;
                ChallengeModifier[] challengeModifierArray3 = challengeModifierArray2;
                int num3 = num2;
                int num4 = 0;
                StatModifier[] statModifierArray1 = challengeModifier1.statModifiers;
                while (true)
                {
                    object obj21;
                    int num5 = statModifierArray1.Length;
                    if (num4 >= num5)
                    {
                        break;
                    }
                    if (unchecked((uint)(num4)) >= unchecked((uint)(num5)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    StatModifier statModifier1 = statModifierArray1[unchecked((long)(int)(num4))];
                    if (ChallengesUi.IsNegativeModifier(statModifier1))
                    {
                        if (list15 == null)
                        {
                            throw new NullReferenceException();
                        }
                        obj21 = (global::WebPort.Raw.Add(list15, statModifier1));
                        num4 += 1;
                    }
                    else
                    {
                        if (list13 == null)
                        {
                            throw new NullReferenceException();
                        }
                        obj21 = (global::WebPort.Raw.Add(list13, statModifier1));
                        num4 += 1;
                    }
                }
                list14 = list15;
                challengeModifierArray2 = challengeModifierArray3;
                num2 = num3 + 1;
            }
            if (list13 == null)
            {
                throw new NullReferenceException();
            }
            List<StatModifier>.Enumerator list16 = list13.GetEnumerator();
            list11 = list16;
            ;
            List<StatModifier> list17 = list14;
            ChallengesUi challengesUi1 = this;
            while (true)
            {
                if (!(list11.MoveNext()))
                {
                    break;
                }
                TextMeshProUGUI textMeshProUgui1 = challengesUi1.t_stats;
                if (textMeshProUgui1 == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = textMeshProUgui1.text;
                if (new string[8] == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)((new string[8]).Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x0] = text1;
                if (unchecked((uint)((new string[8]).Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x1] = "<color=";
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                if (unchecked((uint)((new string[8]).Length)) <= 2)
                {
                    throw new IndexOutOfRangeException();
                }
                string text2 = MyColorUtility.positiveColorString;
                (new string[8])[0x2] = text2;
                if (unchecked((uint)((new string[8]).Length)) <= 3)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x3] = ">";
                string text3 = StatUtility.GetModificationString(list11.Current, false);
                string text4 = StatUtility.EncapsulateNumber(text3, MyColorUtility.positiveColorString);
                if (unchecked((uint)((new string[8]).Length)) <= 4)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x4] = text4;
                if (unchecked((uint)((new string[8]).Length)) <= 5)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x5] = " ";
                if (list11.Current == null)
                {
                    throw new NullReferenceException();
                }
                string text5 = Tooltip.GetTooltipString((EStat)(((int)list11.Current.stat)), MyColorUtility.positiveColorString);
                if (unchecked((uint)((new string[8]).Length)) <= 6)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x6] = text5;
                if (unchecked((uint)((new string[8]).Length)) <= 7)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x7] = "\n";
                string text6 = string.Concat(new string[8]);
                textMeshProUgui1.text = text6;
                string[] textArray1 = new string[8];
            }
            list11.Dispose();
            List<StatModifier> list18 = list17;
            ChallengesUi challengesUi2 = challengesUi1;
            if (list17 == null)
            {
                throw new NullReferenceException();
            }
            List<StatModifier>.Enumerator list19 = list18.GetEnumerator();
            list11 = list19;
            ;
            ChallengesUi challengesUi3 = challengesUi2;
            while (true)
            {
                if (!(list11.MoveNext()))
                {
                    break;
                }
                TextMeshProUGUI textMeshProUgui2 = challengesUi3.t_stats;
                if (textMeshProUgui2 == null)
                {
                    throw new NullReferenceException();
                }
                string text7 = textMeshProUgui2.text;
                if (new string[8] == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)((new string[8]).Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x0] = text7;
                if (unchecked((uint)((new string[8]).Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x1] = "<color=";
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                if (unchecked((uint)((new string[8]).Length)) <= 2)
                {
                    throw new IndexOutOfRangeException();
                }
                string text8 = MyColorUtility.negativeColorString;
                (new string[8])[0x2] = text8;
                if (unchecked((uint)((new string[8]).Length)) <= 3)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x3] = ">";
                string text9 = StatUtility.GetModificationString(list11.Current, false);
                string text10 = StatUtility.EncapsulateNumber(text9, MyColorUtility.negativeColorString);
                if (unchecked((uint)((new string[8]).Length)) <= 4)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x4] = text10;
                if (unchecked((uint)((new string[8]).Length)) <= 5)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x5] = " ";
                if (list11.Current == null)
                {
                    throw new NullReferenceException();
                }
                string text11 = Tooltip.GetTooltipString((EStat)(((int)list11.Current.stat)), MyColorUtility.negativeColorString);
                if (unchecked((uint)((new string[8]).Length)) <= 6)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x6] = text11;
                if (unchecked((uint)((new string[8]).Length)) <= 7)
                {
                    throw new IndexOutOfRangeException();
                }
                (new string[8])[0x7] = "\n";
                string text12 = string.Concat(new string[8]);
                textMeshProUgui2.text = text12;
                string[] textArray2 = new string[8];
            }
            list11.Dispose();
            ChallengesUi challengesUi4 = challengesUi3;
            if (challengesUi4.t_stats == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = challengesUi4.t_stats.gameObject;
            if (challengesUi4.t_stats == null)
            {
                throw new NullReferenceException();
            }
            string text13 = challengesUi4.t_stats.text;
            bool flag4 = string.IsNullOrEmpty(text13);
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(!(flag4));
            return;
            L_180564928:
            throw new IndexOutOfRangeException();
            L_18056492e:
            throw new IndexOutOfRangeException();
            L_180564934:
            throw new IndexOutOfRangeException();
            L_180564939:
            throw new IndexOutOfRangeException();
            L_18056493e:
            throw new IndexOutOfRangeException();
            L_180564943:
            throw new IndexOutOfRangeException();
            L_180564948:
            throw new IndexOutOfRangeException();
            L_18056494d:
            throw new IndexOutOfRangeException();
            L_180564952:
            throw new IndexOutOfRangeException();
            L_180564957:
            throw new NullReferenceException();
            L_18056495c:
            throw new NullReferenceException();
            L_180564961:
            throw new NullReferenceException();
            L_18056496d:
            throw new IndexOutOfRangeException();
            L_180564972:
            throw new IndexOutOfRangeException();
            L_180564977:
            throw new IndexOutOfRangeException();
            L_18056497c:
            throw new IndexOutOfRangeException();
            L_180564981:
            throw new IndexOutOfRangeException();
            L_180564986:
            throw new IndexOutOfRangeException();
            L_18056498b:
            throw new IndexOutOfRangeException();
            L_180564990:
            throw new IndexOutOfRangeException();
            L_180564995:
            throw new NullReferenceException();
            L_18056499a:
            throw new NullReferenceException();
            L_18056499f:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x562140 VA: 0x180562140
    public static bool IsNegativeModifier(StatModifier statModifier)
    {
        int num1;
        if (statModifier == null)
        {
            throw new NullReferenceException();
        }
        if (statModifier.modifyType == EStatModifyType.Multiplication)
        {
            goto L_18056215e;
        }
        L_18056215d:
        num1 = statModifier.modifyType == EStatModifyType.Addition ? (0f > statModifier.modification) == true ? 1 : 0 : statModifier.modifyType != EStatModifyType.Flat ? 0 : (0f > statModifier.modification) == true ? 1 : 0;
        goto L_18056215f;
        L_18056215e:
        if ((1.0f > statModifier.modification) == true)
        {
            num1 = 1;
        }
        else
        {
            goto L_18056215d;
        }
        L_18056215f:
        if (unchecked((uint)((statModifier.stat - 0x32))) > 5)
        {
            bool flag1 = unchecked((byte)(((!(statModifier.stat == EStat.ChestPriceMultiplier)) ? unchecked((byte)(num1)) : unchecked((byte)(unchecked((byte)(num1)) ^ 1))))) != 0;
            return flag1;
        }
        return unchecked((byte)(((1 == 0) ? unchecked((byte)(num1)) : unchecked((byte)(unchecked((byte)(num1)) ^ 1))))) != 0;
    }
    // RVA: 0x5621C0 VA: 0x1805621C0
    public static bool IsOppositeStat(EStat stat)
    {
        if (unchecked((uint)((stat - 0x32))) > 5)
        {
            return stat == EStat.ChestPriceMultiplier;
        }
        return true;
    }
    // RVA: 0x563910 VA: 0x180563910
    public void SetEmpty()
    {
        TextMeshProUGUI textMeshProUgui1;
        if (this.t_name == null)
        {
            textMeshProUgui1 = this.t_name;
        }
        else
        {
            this.t_name.text = "No challenges";
            if (this.t_stats == null)
            {
                textMeshProUgui1 = this.t_stats;
            }
            else
            {
                this.t_stats.text = string.Empty;
                if (this.t_description == null)
                {
                    textMeshProUgui1 = this.t_description;
                }
                else
                {
                    this.t_description.text = string.Empty;
                    if (this.t_silver == null)
                    {
                        textMeshProUgui1 = this.t_silver;
                    }
                    else
                    {
                        this.t_silver.text = string.Empty;
                        if (this.t_author == null)
                        {
                            textMeshProUgui1 = this.t_author;
                        }
                        else
                        {
                            this.t_author.text = string.Empty;
                            if (this.t_winCondition == null)
                            {
                                textMeshProUgui1 = this.t_winCondition;
                            }
                            else
                            {
                                this.t_winCondition.text = string.Empty;
                                if (this.t_completed == null)
                                {
                                    textMeshProUgui1 = this.t_completed;
                                }
                                else
                                {
                                    GameObject gameObject1 = this.t_completed.gameObject;
                                    if (gameObject1 != null)
                                    {
                                        gameObject1.SetActive(false);
                                        if (this.t_reward == null)
                                        {
                                            textMeshProUgui1 = this.t_reward;
                                        }
                                        else
                                        {
                                            GameObject gameObject2 = this.t_reward.gameObject;
                                            if (gameObject2 != null)
                                            {
                                                gameObject2.SetActive(false);
                                                if (this.t_leaderboards == null)
                                                {
                                                    textMeshProUgui1 = this.t_leaderboards;
                                                }
                                                else
                                                {
                                                    GameObject gameObject3 = this.t_leaderboards.gameObject;
                                                    if (gameObject3 != null)
                                                    {
                                                        gameObject3.SetActive(false);
                                                        this.hoverBtn = null;
                                                        return;
                                                    }
                                                }
                                            }
                                        }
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
    // RVA: 0x563AF0 VA: 0x180563AF0
    public void SetHidden(ChallengeData challengeData)
    {
        this.SetEmpty();
        this.t_name.text = "??";
        ChallengeData before = challengeData.prerequisiteChallenge;
        if (before != null && !MyAchievements.IsUnlocked((MyAchievement)before))
            this.t_description.text = Localized("REQUIREMENT_PRE", new Dictionary<string, string> { { "prerequisite", before.GetDisplayName() ?? "" } });
        else
            this.t_description.text = Localized("REQUIREMENT", new Dictionary<string, string> {
                { "value", string.Format("{0}", MyStats.GetStat(EMyStat.challengesCompleted.ToString())) },
                { "target_value", string.Format("{0}", challengeData.requiresNumChallengesCompleted) } });
    }
    // RVA: 0x562D10 VA: 0x180562D10
    public void OnEnable()
    {
        base.OnEnable();
        this.Refresh(); return;
    }
    // RVA: 0x562D30 VA: 0x180562D30
    public void Refresh()
    {
        if (this.challengeButtons == null || this.challengeButtons.Count == 0)
            this.challengeButtons = new List<SelectionGroupToggleSingleButtonChallenge> { this.challengeButtonPrefab.GetComponent<SelectionGroupToggleSingleButtonChallenge>() };
        foreach (SelectionGroupToggleSingleButtonChallenge b in this.challengeButtons) b.gameObject.SetActive(false);
        RunConfig run = this.mapSelectionUi.runConfig;
        List<ChallengeData> list = run.stageData.challenges.Where(c => c.isEnabled).ToList();
        list.Sort((a, b) => a.sortingOrder.CompareTo(b.sortingOrder));
        for (int i = 0; i < list.Count; i++)
        {
            if (i >= this.challengeButtons.Count)
            {
                this.challengeButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.challengeButtonPrefab, this.challengeButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButtonChallenge>());
                Button added = this.challengeButtons[i].GetButton(), prev = this.challengeButtons[i - 1].GetButton();
                Navigation nav = added.navigation;
                nav.selectOnUp = prev;
                added.navigation = nav;
                nav = prev.navigation;
                nav.selectOnDown = added;
                prev.navigation = nav;
            }
            this.challengeButtons[i].gameObject.SetActive(true);
            this.challengeButtons[i].Set(list[i]);
        }
        MapProgress progress;
        if (SaveManager.__field_Instance.progression.menuMeta.mapsProgress.TryGetValue(run.mapData.eMap, out progress)) progress.tierChallengeNotifications.Remove(run.mapTierIndex);
        if (list.Count > 0)
        {
            if (this.hoverBtn == null) this.startBtn = this.challengeButtons[0];
            this.UpdateStatsText(list[0]);
        }
        else
        {
            this.SetEmpty();
            this.startBtn = this.btn_confirm;
        }
        this.t_header.text = Localized("CHALLENGES_HEADER", new Dictionary<string, string> { { "tier", (run.mapTierIndex + 1).ToString() } });
    }
    // RVA: 0x563F90 VA: 0x180563F90
    public void SetNone()
    {
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.challengesSelectionGroup;
        if (selectionGroupToggleSingle1 != null)
        {
            selectionGroupToggleSingle1.SetNone();
            if (this.mapSelectionUi == null)
            {
                var obj2 = this.mapSelectionUi;
            }
            else
            {
                this.mapSelectionUi.SetChallenge(null); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x562990 VA: 0x180562990
    public void OnChallengeSelected(SelectionGroupToggleSingleButton btn)
    {
        var challenge = btn as SelectionGroupToggleSingleButtonChallenge;
        if (challenge == null) return;
        this.mapSelectionUi.SetChallenge(btn.__field_isSelected ? challenge.__field_challengeData : null);
        Button confirm = this.btn_confirm.GetButton();
        Navigation nav = confirm.navigation;
        nav.selectOnLeft = btn.GetButton();
        confirm.navigation = nav;
        this.startBtn = btn;
    }
    // RVA: 0x5649B0 VA: 0x1805649B0
    public ChallengesUi() : base()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#00C4FF"));
        this.completedColor = color1;
        float real1 = color1.r;
        float real2 = color1.g;
        float real3 = color1.b;
        float real4 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#EC3434"));
        this.notCompletedColor = color1;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static ChallengesUi.__c __9; // static @0x0
        public static Func<ChallengeData, bool> __9__18_0; // static @0x8
        public static Comparison<ChallengeData> __9__18_1; // static @0x10
        // RVA: 0x57B540 VA: 0x18057B540
        static __c()
        {
            ChallengesUi.__c obj1 = new ChallengesUi.__c();
            ChallengesUi.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x57B4C0 VA: 0x18057B4C0
        public bool _Refresh_b__18_0(ChallengeData a)
        {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = a.isEnabled;
            return flag1;
        }
        // RVA: 0x57B4E0 VA: 0x18057B4E0
        public int _Refresh_b__18_1(ChallengeData a, ChallengeData b)
        {
            if (a != null)
            {
                if (b != null)
                {
                    int num1 = b.sortingOrder;
                    return a.sortingOrder.CompareTo(num1); /* tail */
                }
            }
            throw new NullReferenceException();
        }
    }
}
