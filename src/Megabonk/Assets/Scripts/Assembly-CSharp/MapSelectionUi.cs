// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5088

using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapSelectionUi : Window
{
    public SelectionGroupToggleSingle mapSelectionGroup; // 0x50
    public SelectionGroupToggleSingle tierSelectionGroup; // 0x58
    public ChallengesUi challengesUi; // 0x60
    [global::System.NonSerialized] public bool firstSelection = true; // 0x68
    [global::System.NonSerialized] public SelectionGroupToggleSingleButton selectedBtn; // 0x70
    [global::System.NonSerialized] public SelectionGroupToggleSingleButton mapBtn; // 0x78
    public MapStatsWindow mapStatsWindow; // 0x80
    public MapSelectionWindow mapButtonsWindow; // 0x88
    public RunConfig runConfig = new RunConfig(); // 0x90
    public MyButton btnConfirm; // 0x98
    public GameObject jukebox; // 0xa0
    public static Action<RunConfig> A_RunConfigChanged; // static @0x0
    public static Action<SelectionGroupToggleSingleButton, MapData> A_MapSelected; // static @0x8
    public MapData defaultMapData; // 0xa8
    [global::System.NonSerialized] public bool isSelectingMap = true; // 0xb0
    [global::System.NonSerialized] public bool newMapSelected = true; // 0xb1
    public static bool isTestFight; // static @0x10
    public static Action A_MapSelectionEnabled; // static @0x18
    // RVA: 0x56FDA0 VA: 0x18056FDA0
    public void Awake()
    {
        SelectionGroupToggleSingle selectionGroupToggleSingle1;
        base.Awake();
        if (this.mapSelectionGroup == null)
        {
            selectionGroupToggleSingle1 = this.mapSelectionGroup;
        }
        else
        {
            Action<SelectionGroupToggleSingleButton> action11 = this.mapSelectionGroup.A_ButtonSelected;
            SelectionGroupToggleSingle selectionGroupToggleSingle2 = this.mapSelectionGroup;
            Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnMapSelected);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                selectionGroupToggleSingle2.A_ButtonSelected = action13;
                Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                selectionGroupToggleSingle2.A_ButtonSelected = null;
            }
            if (this.tierSelectionGroup == null)
            {
                selectionGroupToggleSingle1 = this.tierSelectionGroup;
            }
            else
            {
                Action<SelectionGroupToggleSingleButton> action15 = this.tierSelectionGroup.A_ButtonSelected;
                SelectionGroupToggleSingle selectionGroupToggleSingle3 = this.tierSelectionGroup;
                Action<SelectionGroupToggleSingleButton> action16 = new Action<SelectionGroupToggleSingleButton>(this.OnTierSelected);
                Delegate delegate2 = Delegate.Combine(action15, action16);
                if (delegate2 != null)
                {
                    Action<SelectionGroupToggleSingleButton> action17 = delegate2 as Action<SelectionGroupToggleSingleButton>;
                    if (action17 == null)
                    {
                        throw new InvalidCastException();
                    }
                    selectionGroupToggleSingle3.A_ButtonSelected = action17;
                    Action<SelectionGroupToggleSingleButton> action18 = delegate2 as Action<SelectionGroupToggleSingleButton>;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    selectionGroupToggleSingle3.A_ButtonSelected = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x570290 VA: 0x180570290
    public void OnDestroy()
    {
        SelectionGroupToggleSingle selectionGroupToggleSingle1;
        base.OnDestroy();
        if (this.mapSelectionGroup == null)
        {
            selectionGroupToggleSingle1 = this.mapSelectionGroup;
        }
        else
        {
            Action<SelectionGroupToggleSingleButton> action11 = this.mapSelectionGroup.A_ButtonSelected;
            SelectionGroupToggleSingle selectionGroupToggleSingle2 = this.mapSelectionGroup;
            Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnMapSelected);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                selectionGroupToggleSingle2.A_ButtonSelected = action13;
                Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                selectionGroupToggleSingle2.A_ButtonSelected = null;
            }
            if (this.tierSelectionGroup == null)
            {
                selectionGroupToggleSingle1 = this.tierSelectionGroup;
            }
            else
            {
                Action<SelectionGroupToggleSingleButton> action15 = this.tierSelectionGroup.A_ButtonSelected;
                SelectionGroupToggleSingle selectionGroupToggleSingle3 = this.tierSelectionGroup;
                Action<SelectionGroupToggleSingleButton> action16 = new Action<SelectionGroupToggleSingleButton>(this.OnTierSelected);
                Delegate delegate2 = Delegate.Remove(action15, action16);
                if (delegate2 != null)
                {
                    Action<SelectionGroupToggleSingleButton> action17 = delegate2 as Action<SelectionGroupToggleSingleButton>;
                    if (action17 == null)
                    {
                        throw new InvalidCastException();
                    }
                    selectionGroupToggleSingle3.A_ButtonSelected = action17;
                    Action<SelectionGroupToggleSingleButton> action18 = delegate2 as Action<SelectionGroupToggleSingleButton>;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    selectionGroupToggleSingle3.A_ButtonSelected = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56FF60 VA: 0x18056FF60
    public void Init()
    {
        object obj9;
        object obj14;
        object obj15;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 != null)
        {
            RunConfig runConfig1 = this.runConfig;
            DataManager dataManager1 = DataManager.Instance;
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
                    if (menuMeta1 == null)
                    {
                        obj9 = saveManager2.progression;
                    }
                    else if (dataManager1 == null)
                    {
                        obj9 = saveManager2.progression;
                    }
                    else
                    {
                        MapData mapData1 = dataManager1.GetMap(menuMeta1.lastSelectedMap);
                        if (runConfig1 != null)
                        {
                            runConfig1.mapData = mapData1;
                            RunConfig runConfig2 = this.runConfig;
                            SaveManager saveManager3 = SaveManager.__field_Instance;
                            if (saveManager3 != null)
                            {
                                if (saveManager3.progression == null)
                                {
                                    obj9 = saveManager3.progression;
                                }
                                else if (this.runConfig == null)
                                {
                                    obj9 = saveManager3.progression;
                                    obj14 = this.runConfig;
                                }
                                else if (this.runConfig.mapData == null)
                                {
                                    obj9 = saveManager3.progression;
                                    obj14 = this.runConfig;
                                    obj15 = this.runConfig.mapData;
                                }
                                else
                                {
                                    MenuMeta menuMeta2 = saveManager3.progression.menuMeta;
                                    if (menuMeta2 == null)
                                    {
                                        obj9 = saveManager3.progression;
                                        obj15 = this.runConfig.mapData;
                                    }
                                    else
                                    {
                                        int num1 = menuMeta2.GetLastSelectedTier(this.runConfig.mapData.eMap);
                                        if (runConfig2 != null)
                                        {
                                            runConfig2.mapTierIndex = num1;
                                            if (this.tierSelectionGroup == null)
                                            {
                                                obj14 = this.tierSelectionGroup;
                                            }
                                            else
                                            {
                                                this.tierSelectionGroup.FindButtons();
                                                if (this.runConfig == null)
                                                {
                                                    obj9 = this.runConfig;
                                                }
                                                else if (this.tierSelectionGroup == null)
                                                {
                                                    obj9 = this.runConfig;
                                                    obj14 = this.tierSelectionGroup;
                                                }
                                                else
                                                {
                                                    int num2 = this.runConfig.mapTierIndex;
                                                    this.tierSelectionGroup.startIndex = num2;
                                                    if (this.mapButtonsWindow == null)
                                                    {
                                                        obj14 = this.mapButtonsWindow;
                                                    }
                                                    else
                                                    {
                                                        this.mapButtonsWindow.InitButtons();
                                                        if (this.mapSelectionGroup == null)
                                                        {
                                                            obj14 = this.mapSelectionGroup;
                                                        }
                                                        else
                                                        {
                                                            this.mapSelectionGroup.FindButtons();
                                                            if (this.runConfig == null)
                                                            {
                                                                obj9 = this.runConfig;
                                                            }
                                                            else if (this.runConfig.mapData == null)
                                                            {
                                                                obj9 = this.runConfig.mapData;
                                                            }
                                                            else if (this.mapSelectionGroup == null)
                                                            {
                                                                obj9 = this.runConfig.mapData;
                                                                obj14 = this.mapSelectionGroup;
                                                            }
                                                            else
                                                            {
                                                                int num3 = this.runConfig.mapData.unlockOrder;
                                                                this.mapSelectionGroup.startIndex = num3;
                                                                if (this.runConfig == null)
                                                                {
                                                                    obj9 = this.runConfig;
                                                                    obj14 = this.mapSelectionGroup;
                                                                }
                                                                else if (this.runConfig.mapData == null)
                                                                {
                                                                    obj9 = this.runConfig;
                                                                    obj14 = this.mapSelectionGroup;
                                                                    obj15 = this.runConfig.mapData;
                                                                }
                                                                else if (this.mapSelectionGroup == null)
                                                                {
                                                                    obj9 = this.runConfig;
                                                                    obj14 = this.mapSelectionGroup;
                                                                    obj15 = this.runConfig.mapData;
                                                                }
                                                                else
                                                                {
                                                                    int num4 = this.runConfig.mapData.unlockOrder;
                                                                    SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = this.mapSelectionGroup.GetButton(num4);
                                                                    this.startBtn = selectionGroupToggleSingleButton1;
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
                }
            }
        }
        else if (this.runConfig == null)
        {
            RunConfig runConfig3 = this.runConfig;
        }
        else
        {
            this.runConfig.mapData = this.defaultMapData;
            RunConfig runConfig4 = this.runConfig;
            if (this.tierSelectionGroup == null)
            {
                obj14 = this.tierSelectionGroup;
            }
            else
            {
                this.tierSelectionGroup.FindButtons();
                if (this.runConfig == null)
                {
                    obj9 = this.runConfig;
                }
                else if (this.tierSelectionGroup == null)
                {
                    obj9 = this.runConfig;
                    obj14 = this.tierSelectionGroup;
                }
                else
                {
                    int num5 = this.runConfig.mapTierIndex;
                    this.tierSelectionGroup.startIndex = num5;
                    if (this.mapButtonsWindow == null)
                    {
                        obj14 = this.mapButtonsWindow;
                    }
                    else
                    {
                        this.mapButtonsWindow.InitButtons();
                        if (this.mapSelectionGroup == null)
                        {
                            obj14 = this.mapSelectionGroup;
                        }
                        else
                        {
                            this.mapSelectionGroup.FindButtons();
                            if (this.runConfig == null)
                            {
                                obj9 = this.runConfig;
                            }
                            else if (this.runConfig.mapData == null)
                            {
                                obj9 = this.runConfig.mapData;
                            }
                            else if (this.mapSelectionGroup == null)
                            {
                                obj9 = this.runConfig.mapData;
                                obj14 = this.mapSelectionGroup;
                            }
                            else
                            {
                                int num6 = this.runConfig.mapData.unlockOrder;
                                this.mapSelectionGroup.startIndex = num6;
                                if (this.runConfig == null)
                                {
                                    obj9 = this.runConfig;
                                    obj14 = this.mapSelectionGroup;
                                }
                                else if (this.runConfig.mapData == null)
                                {
                                    obj9 = this.runConfig;
                                    obj14 = this.mapSelectionGroup;
                                    obj15 = this.runConfig.mapData;
                                }
                                else if (this.mapSelectionGroup == null)
                                {
                                    obj9 = this.runConfig;
                                    obj14 = this.mapSelectionGroup;
                                    obj15 = this.runConfig.mapData;
                                }
                                else
                                {
                                    int num7 = this.runConfig.mapData.unlockOrder;
                                    var obj20 = this.mapSelectionGroup.GetButton(num7);
                                    this.startBtn = obj20;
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
    // RVA: 0x570590 VA: 0x180570590
    public void OnMapSelected(SelectionGroupToggleSingleButton btn)
    {
        unsafe
        {
            object obj7;
            object obj10;
            object obj15;
            this.isSelectingMap = true;
            SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = this.mapBtn;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (selectionGroupToggleSingleButton1 == btn);
            bool flag2 = flag1;
            if (!(flag1))
            {
                this.newMapSelected = true;
            }
            this.mapBtn = btn;
            if (btn != null)
            {
                goto L_18057091d;
            }
            L_18057091c:
            throw new NullReferenceException();
            L_18057091d:
            MapEntry mapEntry1 = btn.GetComponent<MapEntry>();
            if (mapEntry1 == null)
            {
                throw new NullReferenceException();
            }
            if (this.runConfig == null)
            {
                throw new NullReferenceException();
            }
            MapData mapData1 = mapEntry1.__field_mapData;
            this.runConfig.mapData = mapData1;
            if (this.mapStatsWindow == null)
            {
                throw new NullReferenceException();
            }
            this.mapStatsWindow.RefreshTiers();
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.progression == null)
            {
                throw new NullReferenceException();
            }
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
            if (menuMeta1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = menuMeta1.GetLastSelectedTier(mapData1.eMap);
            if (this.firstSelection)
            {
                this.firstSelection = false;
            }
            else
            {
                if (flag2)
                {
                    if (this.tierSelectionGroup == null)
                    {
                        throw new NullReferenceException();
                    }
                    SelectionGroupToggleSingleButton selectionGroupToggleSingleButton2 = this.tierSelectionGroup.GetButton(num1);
                    RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                    ButtonManager.ForceHoverButton(selectionGroupToggleSingleButton2);
                }
                if (this.tierSelectionGroup == null)
                {
                    throw new NullReferenceException();
                }
                this.tierSelectionGroup.ForceSelect(num1);
                this.isSelectingMap = false;
            }
            if (this.challengesUi == null)
            {
                throw new NullReferenceException();
            }
            SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.challengesUi.challengesSelectionGroup;
            if (selectionGroupToggleSingle1 == null)
            {
                throw new NullReferenceException();
            }
            ChallengesUi challengesUi1 = this.challengesUi;
            selectionGroupToggleSingle1.SetNone();
            if (challengesUi1.mapSelectionUi == null)
            {
                throw new NullReferenceException();
            }
            challengesUi1.mapSelectionUi.SetChallenge(null);
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager2.progression == null)
            {
                throw new NullReferenceException();
            }
            MenuMeta menuMeta2 = saveManager2.progression.menuMeta;
            if (menuMeta2 == null)
            {
                throw new NullReferenceException();
            }
            menuMeta2.lastSelectedMap = mapData1.eMap;
            SaveManager saveManager3 = SaveManager.__field_Instance;
            if (saveManager3 == null)
            {
                throw new NullReferenceException();
            }
            saveManager3.SaveProgression();
            if (!(flag2))
            {
                this.newMapSelected = true;
            }
            Action<SelectionGroupToggleSingleButton, MapData> action21 = MapSelectionUi.A_MapSelected;
            if (action21 != null)
            {
                action21.Invoke(btn, mapData1);
            }
            Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
            if (action11 != null)
            {
                action11.Invoke(this.runConfig);
            }
            return;
        }
    }
    // RVA: 0x570930 VA: 0x180570930
    public void OnTierSelected(SelectionGroupToggleSingleButton btn)
    {
        unsafe
        {
            object obj8;
            object obj9;
            object obj11;
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                goto L_180570bb9;
            }
            L_180570bb8:
            throw new NullReferenceException();
            L_180570bb9:
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            if (this.runConfig == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (btn == null)
            {
                return;
            }
            if (this.runConfig == null)
            {
                throw new NullReferenceException();
            }
            if (this.tierSelectionGroup == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.runConfig.mapTierIndex;
            RunConfig runConfig1 = this.runConfig;
            int num2 = this.tierSelectionGroup.GetSelectedIndex();
            runConfig1.mapTierIndex = num2;
            if (this.runConfig == null)
            {
                throw new NullReferenceException();
            }
            if (this.runConfig.mapData == null)
            {
                throw new NullReferenceException();
            }
            StageData[] stageDataArray1 = this.runConfig.mapData.stages;
            if (stageDataArray1 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.runConfig.mapTierIndex;
            long num4 = unchecked((long)(int)(num3));
            if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(this.runConfig.mapData.stages.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            if (this.runConfig == null)
            {
                throw new NullReferenceException();
            }
            StageData stageData1 = stageDataArray1[num4];
            this.runConfig.stageData = stageData1;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            var obj14 = SaveManager.__field_Instance;
            if (obj14 == null)
            {
                throw new NullReferenceException();
            }
            if (obj14.progression == null)
            {
                obj11 = obj14.progression;
                throw new NullReferenceException();
            }
            if (this.mapBtn == null)
            {
                obj9 = this.mapBtn;
                obj11 = obj14.progression;
                throw new NullReferenceException();
            }
            MapEntry mapEntry1 = this.mapBtn.GetComponent<MapEntry>();
            var obj16 = obj14.progression.menuMeta;
            if (mapEntry1 == null)
            {
                throw new NullReferenceException();
            }
            MapData mapData1 = mapEntry1.__field_mapData;
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            if (this.tierSelectionGroup == null)
            {
                throw new NullReferenceException();
            }
            EMap eMap1 = mapData1.eMap;
            int num5 = this.tierSelectionGroup.GetSelectedIndex();
            if (obj16 == null)
            {
                throw new NullReferenceException();
            }
            obj16.SetTier(eMap1, num5);
            if (this.tierSelectionGroup == null)
            {
                throw new NullReferenceException();
            }
            int num6 = this.tierSelectionGroup.GetSelectedIndex();
            if (num1 != num6)
            {
                if (this.challengesUi == null)
                {
                    throw new NullReferenceException();
                }
                this.challengesUi.SetNone();
            }
            else if (this.newMapSelected)
            {
            }
            else
            {
                if (!(this.isSelectingMap))
                {
                    MyButton myButton1 = this.btnConfirm;
                    RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                    ButtonManager.ForceHoverButton(myButton1);
                }
            }
            this.newMapSelected = false;
            Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this.runConfig);
            return;
        }
    }
    // RVA: 0x570BD0 VA: 0x180570BD0
    public void SetChallenge(ChallengeData challengeData)
    {
        unsafe
        {
            if (this.runConfig == null)
            {
                throw new NullReferenceException();
            }
            this.runConfig.challenge = challengeData;
            Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
            if (action11 != null)
            {
                action11.Invoke(this.runConfig);
            }
            return;
        }
    }
    // RVA: 0x570D40 VA: 0x180570D40
    public void StartMap()
    {
        MapSelectionUi.isTestFight = false;
        RunConfig runConfig1 = this.runConfig;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapController.StartNewMap(runConfig1); return;
    }
    // RVA: 0x570C60 VA: 0x180570C60
    public void StartBossFightTest()
    {
        MapSelectionUi.isTestFight = true;
        if (this.runConfig != null)
        {
            this.runConfig.mapTierIndex = 2;
            if (this.runConfig != null)
            {
                if (this.runConfig.mapData == null)
                {
                    var obj1 = this.runConfig.mapData;
                }
                else
                {
                    StageData[] stageDataArray1 = this.runConfig.mapData.stages;
                    if (stageDataArray1 != null)
                    {
                        int num1 = this.runConfig.mapTierIndex;
                        long num2 = unchecked((long)(int)(num1));
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(this.runConfig.mapData.stages.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (this.runConfig == null)
                        {
                            var obj3 = this.runConfig;
                        }
                        else
                        {
                            StageData stageData1 = stageDataArray1[num2];
                            this.runConfig.stageData = stageData1;
                            RunConfig runConfig1 = this.runConfig;
                            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                            MapController.TestMap(runConfig1);
                            MapController.LoadFinalStage(); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x570450 VA: 0x180570450
    public void OnDisable()
    {
        base.OnDisable();
        this.savedBtn = this.mapBtn;
        this.startBtn = this.savedBtn;
        this.alwaysUseStartBtn = true;
    }
    // RVA: 0x570490 VA: 0x180570490
    public void OnEnable()
    {
        unsafe
        {
            base.OnEnable();
            this.alwaysUseStartBtn = false;
            GameObject gameObject1 = this.jukebox;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.progression == null)
                {
                    var obj3 = saveManager1.progression;
                }
                else
                {
                    bool flag1 = saveManager1.progression.HasShopItem(EShopItem.Boombox);
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(flag1);
                        Action action1 = MapSelectionUi.A_MapSelectionEnabled;
                        if (action1 == null)
                        {
                            return;
                        }
                        action1.Invoke();
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x570DB0 VA: 0x180570DB0
    public MapSelectionUi() : base()
    {
    }
}
