using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5101

using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class QuestsWindowNew : Window
{
    public Button backBtn; // 0x50
    public GameObject questPrefab; // 0x58
    public GameObject tabPrefab; // 0x60
    public ButtonNavigationSelectionOnly tabNavigation; // 0x68
    public TabVerticalNavigation tabVertNavigation; // 0x70
    public LocalizedString localizedGeneral; // 0x78
    public LocalizedString localizedCharacters; // 0x80
    public LocalizedString localizedWeapons; // 0x88
    public LocalizedString localizedChallenges; // 0x90
    public LocalizedString localizedItems; // 0x98
    public LocalizedString localizedTomes; // 0xa0
    public LocalizedString localizedSkins; // 0xa8
    public LocalizedString localizedHats; // 0xb0
    [global::System.NonSerialized] public List<MyButtonQuest> questButtons; // 0xb8
    [global::System.NonSerialized] public EAchievementType achievementTab; // 0xc0
    public RawImage progressBar; // 0xc8
    public TextMeshProUGUI t_totalProgress; // 0xd0
    public MyButtonToggle toggleHideCompleted; // 0xd8
    [global::System.NonSerialized] public List<EAchievementType> tabsEnums; // 0xe0
    // RVA: 0x575020 VA: 0x180575020
    public void Awake()
    {
        base.Awake();
        this.CreateTabs(); return;
    }
    // RVA: 0x5763D0 VA: 0x1805763D0
    public void Start()
    {
        base.Start();
        this.achievementTab = EAchievementType.Characters;
        MyButtonToggle myButtonToggle1 = this.toggleHideCompleted;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj9;
            if (saveManager1.config == null)
            {
                obj9 = saveManager1.config;
            }
            else
            {
                object obj11;
                ConfigSettingsExtra configSettingsExtra1 = saveManager1.config.otherSettings;
                if (configSettingsExtra1 == null)
                {
                    obj9 = saveManager1.config;
                }
                else if (myButtonToggle1 == null)
                {
                    obj9 = saveManager1.config;
                }
                else if (myButtonToggle1.toggleIcon == null)
                {
                    obj9 = saveManager1.config;
                    obj11 = myButtonToggle1.toggleIcon;
                }
                else
                {
                    bool flag1 = configSettingsExtra1.hideCompletedQuests;
                    myButtonToggle1.toggleIcon.SetActive(flag1);
                    this.Refresh();
                    if (this.tabNavigation == null)
                    {
                        obj11 = this.tabNavigation;
                    }
                    else
                    {
                        this.tabNavigation.ButtonPressed(0, true);
                        if (this.tabNavigation == null)
                        {
                            obj11 = this.tabNavigation;
                        }
                        else
                        {
                            TabVerticalNavigation tabVerticalNavigation1 = this.tabVertNavigation;
                            Button button1 = this.tabNavigation.GetSelectedButton();
                            if (tabVerticalNavigation1 != null)
                            {
                                tabVerticalNavigation1.Set(button1);
                                Action<MyButtonQuest> action11 = MyButtonQuest.A_Hover;
                                Action<MyButtonQuest> action12 = new Action<MyButtonQuest>(this.OnQuestButtonHover);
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
                                if (this.tabNavigation == null)
                                {
                                    var obj19 = this.tabNavigation;
                                }
                                else
                                {
                                    ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabNavigation;
                                    Action<int> action15 = buttonNavigationSelectionOnly1.A_ButtonSelected;
                                    Action<int> action16 = new Action<int>(this.OnTabSelected);
                                    Delegate delegate2 = Delegate.Combine(action15, action16);
                                    if (delegate2 != null)
                                    {
                                        Action<int> action17 = delegate2 as Action<int>;
                                        if (action17 == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                        buttonNavigationSelectionOnly1.A_ButtonSelected = action17;
                                        Action<int> action18 = delegate2 as Action<int>;
                                        if (action18 == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                    }
                                    else
                                    {
                                        buttonNavigationSelectionOnly1.A_ButtonSelected = null;
                                    }
                                    MyButtonToggle myButtonToggle2 = this.toggleHideCompleted;
                                    if (myButtonToggle2 != null)
                                    {
                                        Action<bool> action19 = myButtonToggle2.A_Toggled;
                                        Action<bool> action110 = new Action<bool>(this.OnToggle);
                                        Delegate delegate3 = Delegate.Combine(action19, action110);
                                        if (delegate3 != null)
                                        {
                                            Action<bool> action111 = delegate3 as Action<bool>;
                                            if (action111 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                            myButtonToggle2.A_Toggled = action111;
                                            Action<bool> action112 = delegate3 as Action<bool>;
                                            if (action112 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                        }
                                        else
                                        {
                                            myButtonToggle2.A_Toggled = null;
                                        }
                                        SaveManager saveManager2 = SaveManager.__field_Instance;
                                        if (saveManager2 != null)
                                        {
                                            if (saveManager2.progression == null)
                                            {
                                                obj9 = saveManager2.progression;
                                            }
                                            else
                                            {
                                                MenuMeta menuMeta1 = saveManager2.progression.menuMeta;
                                                if (menuMeta1 != null)
                                                {
                                                    menuMeta1.hasVisitedQuests = true;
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
        throw new NullReferenceException();
    }
    // RVA: 0x575BE0 VA: 0x180575BE0
    public void OnEnable()
    {
        base.OnEnable();
        this.Refresh();
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        int num1 = MyAchievements.NumCompletedAchievements();
        int num2 = MyAchievements.NumTotalAchievements();
        object obj7 = (object)(num1);
        object obj8 = (object)(num2);
        TextMeshProUGUI textMeshProUgui1 = this.t_totalProgress;
        string text1 = string.Format("{0:N0}/{1:N0}", obj7, obj8);
        if (textMeshProUgui1 != null)
        {
            textMeshProUgui1.text = text1;
            float real1 = (float)(num1) / (float)(num2);
            if (this.progressBar == null)
            {
                RawImage rawImage1 = this.progressBar;
                float real2 = (float)(num2);
            }
            else
            {
                Transform transform1 = this.progressBar.transform;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = (float)(num1) / (float)(num2), y = 1.0f, z = 1.0f };
                    RawImage rawImage2 = this.progressBar;
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    Color color1 = MyColorUtility.GetRedToGreenGradient(real1);
                    if (rawImage2 == null)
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
                        rawImage2.color = new Color { r = real8, g = real9, b = real10, a = real11 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x575910 VA: 0x180575910
    public void OnDestroy()
    {
        base.OnDestroy();
        Action<MyButtonQuest> action11 = MyButtonQuest.A_Hover;
        Action<MyButtonQuest> action12 = new Action<MyButtonQuest>(this.OnQuestButtonHover);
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
        if (this.tabNavigation == null)
        {
            var obj12 = this.tabNavigation;
        }
        else
        {
            Action<int> action15 = this.tabNavigation.A_ButtonSelected;
            ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabNavigation;
            Action<int> action16 = new Action<int>(this.OnTabSelected);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<int> action17 = delegate2 as Action<int>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                buttonNavigationSelectionOnly1.A_ButtonSelected = action17;
                Action<int> action18 = delegate2 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                buttonNavigationSelectionOnly1.A_ButtonSelected = null;
            }
            MyButtonToggle myButtonToggle1 = this.toggleHideCompleted;
            if (myButtonToggle1 != null)
            {
                Action<bool> action19 = myButtonToggle1.A_Toggled;
                Action<bool> action110 = new Action<bool>(this.OnToggle);
                Delegate delegate3 = Delegate.Remove(action19, action110);
                if (delegate3 != null)
                {
                    Action<bool> action111 = delegate3 as Action<bool>;
                    if (action111 == null)
                    {
                        throw new InvalidCastException();
                    }
                    myButtonToggle1.A_Toggled = action111;
                    Action<bool> action112 = delegate3 as Action<bool>;
                    if (action112 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    myButtonToggle1.A_Toggled = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x575E30 VA: 0x180575E30
    public void OnToggle(bool on)
    {
        this.Refresh();
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj4 = saveManager1.config;
            }
            else
            {
                ConfigSettingsExtra configSettingsExtra1 = saveManager1.config.otherSettings;
                if (configSettingsExtra1 != null)
                {
                    configSettingsExtra1.hideCompletedQuests = on;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x575EF0 VA: 0x180575EF0
    public void Refresh()
    {
        object obj10;
        List<MyAchievement> list19;
        List<MyAchievement> list110;
        int num2;
        int num3;
        QuestsWindowNew questsWindowNew2;
        QuestsWindowNew questsWindowNew1 = this;
        if (DataManager.Instance != null)
        {
            goto L_1805763c1;
        }
        var obj2 = DataManager.Instance;
        L_1805763c0:
        throw new NullReferenceException();
        L_1805763c1:
        List<MyAchievement> list11 = DataManager.Instance.unsortedAchievements;
        Func<MyAchievement, bool> func21 = new Func<MyAchievement, bool>(this._Refresh_b__23_0);
        IEnumerable<MyAchievement> enumerable11 = Enumerable.Where<MyAchievement>(list11, func21);
        List<MyAchievement> list12 = Enumerable.ToList(enumerable11);
        List<MyAchievement> list13 = list12;
        Comparison<MyAchievement> comparison11 = new Comparison<MyAchievement>(this._Refresh_b__23_1);
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        list12.Sort(comparison11);
        if (this.questButtons == null)
        {
            List<MyButtonQuest> list14 = new List<MyButtonQuest>();
            this.questButtons = list14;
            if (this.questPrefab == null)
            {
                throw new NullReferenceException();
            }
            List<MyButtonQuest> list15 = this.questButtons;
            MyButtonQuest myButtonQuest1 = this.questPrefab.GetComponent<MyButtonQuest>();
            if (list15 == null)
            {
                throw new NullReferenceException();
            }
            object obj13 = (global::WebPort.Raw.Add(list15, myButtonQuest1));
        }
        if (this.questButtons == null)
        {
            throw new NullReferenceException();
        }
        List<MyButtonQuest>.Enumerator list17 = this.questButtons.GetEnumerator();
        List<MyButtonQuest>.Enumerator list18 = list17;
        ;
        long num1 = 0;
        object obj18 = null;
        try
        {
            while (true)
            {
                if (!(list18.MoveNext()))
                {
                    break;
                }
                if (list18.Current == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = list18.Current.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            list19 = list13;
            list110 = list13;
            num2 = 0;
            num3 = 0;
            questsWindowNew2 = questsWindowNew1;
        }
        list18.Dispose();
        list19 = list12;
        list110 = list12;
        num2 = 0;
        num3 = 0;
        questsWindowNew2 = this;
        while (true)
        {
            int num4;
            if (num2 >= global::WebPort.Raw.L(list110)._size)
            {
                goto L_18057639e;
            }
            MyAchievement myAchievement1 = list19[num2];
            if (myAchievement1 == null)
            {
                break;
            }
            if (!(myAchievement1.IsVisible()))
            {
                num4 = num3;
                num2 += 1;
                num3 = num4;
            }
            else
            {
                object obj24;
                if (questsWindowNew2.questButtons == null)
                {
                    obj24 = questsWindowNew2.questButtons;
                    break;
                }
                if (num3 < global::WebPort.Raw.L(questsWindowNew2.questButtons)._size)
                {
                    List<MyButtonQuest> list111 = questsWindowNew2.questButtons;
                }
                else
                {
                    if (questsWindowNew2.questPrefab == null)
                    {
                        obj24 = questsWindowNew2.questButtons;
                        obj10 = questsWindowNew2.questPrefab;
                        break;
                    }
                    GameObject gameObject2 = questsWindowNew2.questPrefab;
                    Transform transform1 = questsWindowNew2.questPrefab.transform;
                    if (transform1 == null)
                    {
                        break;
                    }
                    Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, transform2);
                    if (gameObject3 == null)
                    {
                        break;
                    }
                    MyButtonQuest myButtonQuest2 = gameObject3.GetComponent<MyButtonQuest>();
                    if (questsWindowNew2.questButtons == null)
                    {
                        obj10 = questsWindowNew2.questButtons;
                        break;
                    }
                    object obj31 = (global::WebPort.Raw.Add(questsWindowNew2.questButtons, myButtonQuest2));
                }
                if (questsWindowNew2.questButtons == null)
                {
                    obj10 = questsWindowNew2.questButtons;
                    break;
                }
                MyButtonQuest myButtonQuest3 = questsWindowNew2.questButtons[num3];
                if (myButtonQuest3 == null)
                {
                    break;
                }
                GameObject gameObject4 = myButtonQuest3.gameObject;
                if (gameObject4 == null)
                {
                    break;
                }
                gameObject4.SetActive(true);
                if (questsWindowNew2.questButtons == null)
                {
                    obj10 = questsWindowNew2.questButtons;
                    break;
                }
                MyButtonQuest myButtonQuest4 = questsWindowNew2.questButtons[num3];
                MyAchievement myAchievement2 = list19[num2];
                if (myButtonQuest4 == null)
                {
                    break;
                }
                myButtonQuest4.Set(myAchievement2);
                num4 = num3 + 1;
                num2 += 1;
                num3 = num4;
            }
        }
        throw new NullReferenceException();
        L_18057639e:
        return;
        L_1805763ae:
        throw new NullReferenceException();
        L_1805763b4:
        throw new NullReferenceException();
    }
    // RVA: 0x575040 VA: 0x180575040
    public void CreateTabs()
    {
        this.tabsEnums = new List<EAchievementType>();
        foreach (EAchievementType type in Enum.GetValues(typeof(EAchievementType)))
            if (DataManager.Instance.unsortedAchievements.Any(a => a.achievementType == type && a.isEnabled && a.IsVisible())) this.tabsEnums.Add(type);
        this.tabsEnums.Sort(this._CreateTabs_b__25_0);
        for (int i = 0; i < this.tabsEnums.Count; i++)
        {
            GameObject tab = i == 0 ? this.tabPrefab : UnityEngine.Object.Instantiate<GameObject>(this.tabPrefab, this.tabPrefab.transform.parent);
            MyButtonTabsQuest button = tab.GetComponent<MyButtonTabsQuest>();
            button.text.GetComponent<LocalizeStringEvent>().StringReference = this.GetTabLocalizedString(this.tabsEnums[i]);
            button.Set(this.tabsEnums[i]);
        }
        Transform tabs = this.tabNavigation.transform;
        for (int i = 0; i < this.tabsEnums.Count; i++)
        {
            Button button = tabs.GetChild(i).GetComponent<Button>();
            Navigation nav = button.navigation;
            if (i > 0) nav.selectOnLeft = tabs.GetChild(i - 1).GetComponent<Button>();
            nav.selectOnRight = i < this.tabsEnums.Count - 1 ? tabs.GetChild(i + 1).GetComponent<Button>() : this.backBtn;
            button.navigation = nav;
        }
    }
    // RVA: 0x575DA0 VA: 0x180575DA0
    public void OnTabSelected(int index)
    {
        object obj3;
        if (this.tabsEnums == null)
        {
            obj3 = this.tabsEnums;
        }
        else
        {
            EAchievementType eAchievementType1 = (EAchievementType)(this.tabsEnums[index]);
            this.achievementTab = eAchievementType1;
            this.Refresh();
            if (this.tabNavigation == null)
            {
                obj3 = this.tabNavigation;
            }
            else
            {
                TabVerticalNavigation tabVerticalNavigation1 = this.tabVertNavigation;
                Button button1 = this.tabNavigation.GetSelectedButton();
                if (tabVerticalNavigation1 != null)
                {
                    tabVerticalNavigation1.Set(button1); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x375D60 VA: 0x180375D60
    public void OnQuestButtonHover(MyButtonQuest btn)
    {
        this.startBtn = btn;
    }
    // RVA: 0x575820 VA: 0x180575820
    public int GetAchievementTypeIndex(int index)
    {
        if (unchecked((uint)(index)) > 7)
        {
            return -1;
        }
        long num1 = unchecked((long)(int)(index));
        switch (num1)
        {
            case 0:
            {
                return 4;
            }
            case 1:
            {
                return 0;
            }
            case 2:
            {
                return 1;
            }
            case 3:
            {
                return 5;
            }
            case 4:
            {
                return 3;
            }
            case 5:
            {
                return 2;
            }
            case 6:
            {
                return 6;
            }
            case 7:
            default:
            {
                return 7;
            }
        }
    }
    // RVA: 0x575890 VA: 0x180575890
    public LocalizedString GetTabLocalizedString(EAchievementType achType)
    {
        if (unchecked((uint)(unchecked((int)(achType)))) > 7)
        {
            return null;
        }
        switch (unchecked((long)(int)(achType)))
        {
            case 0:
            {
                return this.localizedGeneral;
            }
            case 1:
            {
                return this.localizedCharacters;
            }
            case 2:
            {
                return this.localizedWeapons;
            }
            case 3:
            {
                return this.localizedChallenges;
            }
            case 4:
            {
                return this.localizedItems;
            }
            case 5:
            {
                return this.localizedTomes;
            }
            case 6:
            {
                return this.localizedSkins;
            }
            case 7:
            default:
            {
                return this.localizedHats;
            }
        }
    }
    // RVA: 0x370A90 VA: 0x180370A90
    public QuestsWindowNew() : base()
    {
    }
    // RVA: 0x576870 VA: 0x180576870
    public bool _Refresh_b__23_0(MyAchievement a)
    {
        if (a == null)
        {
            throw new NullReferenceException();
        }
        if (unchecked((int)(a.achievementType)) == unchecked((int)(this.achievementTab)))
        {
            bool flag1 = a.isEnabled;
            return flag1;
        }
        return false;
    }
    // RVA: 0x5768A0 VA: 0x1805768A0
    public int _Refresh_b__23_1(MyAchievement a, MyAchievement b)
    {
        bool claimA = a.IsUnlocked() && !a.IsClaimed(), claimB = b.IsUnlocked() && !b.IsClaimed();
        if (claimA != claimB) return claimA ? -1 : 1;
        if (this.toggleHideCompleted.toggleIcon.activeInHierarchy)
        {
            int c = a.IsClaimed().CompareTo(b.IsClaimed());
            if (c != 0) return c;
        }
        return a.CompareTo(b);
    }
    // RVA: 0x576820 VA: 0x180576820
    public int _CreateTabs_b__25_0(EAchievementType a, EAchievementType b) => this.GetAchievementTypeIndex((int)a).CompareTo(this.GetAchievementTypeIndex((int)b));

    public sealed partial class __c__DisplayClass25_0
    {
        public EAchievementType type; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass25_0() : base()
        {
        }
        // RVA: 0x418310 VA: 0x180418310
        public bool _CreateTabs_b__1(MyAchievement a)
        {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((int)(a.achievementType)) != unchecked((int)(this.type)))
            {
                return false;
            }
            if (!a.isEnabled)
            {
                return false;
            }
            return a.IsVisible(); /* tail */
        }
    }
}
