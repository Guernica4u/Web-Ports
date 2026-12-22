using UnityEngine.Audio;
using UnityEngine.Localization.Settings;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5124

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Rewired;
using Rewired.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Settings : MonoBehaviour
{
    public GameObject enumPrefab; // 0x20
    public GameObject sliderPrefab; // 0x28
    public GameObject resolutionPrefab; // 0x30
    public GameObject controlPrefab; // 0x38
    public GameObject controlPrefabNew; // 0x40
    public GameObject controllerDisplayPrefab; // 0x48
    public GameObject headerPrefab; // 0x50
    public GameObject languagePrefab; // 0x58
    public Transform videoContent; // 0x60
    public Transform gameContent; // 0x68
    public Transform audioContent; // 0x70
    public Transform controlContent; // 0x78
    public Transform visualsContent; // 0x80
    public Transform otherContent; // 0x88
    public List<BetterSetting> settings; // 0x90
    public GameObject resolutionWindow; // 0x98
    public Window settingsWindow; // 0xa0
    public GameObject btn_resetSettings; // 0xa8
    public GameObject b_resetControls; // 0xb0
    public TabsExplicitNavigation gameContentNav; // 0xb8
    public TabsExplicitNavigation settingsNav; // 0xc0
    public static Action A_ResetRewiredControls; // static @0x0
    public static Settings Instance; // static @0x8
    public LocalizedString localizedSyncAchievementsHeader; // 0xc8
    public LocalizedString localizedSyncAchievementsPrompt; // 0xd0
    // RVA: 0x3734C0 VA: 0x1803734C0
    public void Awake()
    {
        Settings settings1 = Settings.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if ((bool)((UnityEngine.Object)(settings1)))
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            Settings.Instance = this;
            Action action1 = MyButtonSettingRes.A_Clicked;
            Action action2 = new Action(this.OnResButtonClicked);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MyButtonSettingRes.A_Clicked = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyButtonSettingRes.A_Clicked = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<int> action11 = CurrentSettings.A_ResolutionChanged;
            Action<int> action12 = new Action<int>(this.OnResChanged);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<int> action13 = delegate2 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_ResolutionChanged = action13;
                Action<int> action14 = delegate2 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_ResolutionChanged = null;
            }
            return;
        }
    }
    // RVA: 0x3748F0 VA: 0x1803748F0
    public void Start()
    {
        Settings settings1 = Settings.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (settings1 == this)
        {
            this.UpdateSettings();
        }
        if (this.settingsWindow == null)
        {
            throw new NullReferenceException();
        }
        this.settingsWindow.FindAllButtonsInWindow(); return;
    }
    // RVA: 0x374260 VA: 0x180374260
    public void OnEnable()
    {
        this.Invoke("Rebuild", 0.01f); return;
    }
    // RVA: 0x374320 VA: 0x180374320
    public void Rebuild()
    {
        Transform transform1 = this.transform;
        UiUtility.RebuildUi(transform1); return;
    }
    // RVA: 0x374080 VA: 0x180374080
    public void OnDisable()
    {
        SaveManager.__field_Instance.SaveConfig();
        if (!KeyListener.hasChangedKey) return;
        KeyListener.hasChangedKey = false;
        try
        {
            if (ReInput.isReady) ReInput.userDataStore?.Save();
        }
        catch (Exception e) { Debug.LogError("Failed to save Rewired user data store: " + e.Message); }
    }
    // RVA: 0x373E40 VA: 0x180373E40
    public void OnDestroy()
    {
        Action action1 = MyButtonSettingRes.A_Clicked;
        Action action2 = new Action(this.OnResButtonClicked);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyButtonSettingRes.A_Clicked = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonSettingRes.A_Clicked = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<int> action11 = CurrentSettings.A_ResolutionChanged;
        Action<int> action12 = new Action<int>(this.OnResChanged);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<int> action13 = delegate2 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ResolutionChanged = action13;
            Action<int> action14 = delegate2 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ResolutionChanged = null;
        }
    }
    // RVA: 0x374C50 VA: 0x180374C50
    public void UpdateSettings()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        CurrentSettings currentSettings1 = CurrentSettings.Instance;
        Action<string, object, CFSettings> action31 = new Action<string, object, CFSettings>(currentSettings1.BetterUpdateCfSettings);
        Transform transform1 = this.gameContent;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            ConfigSaveFile configSaveFile1;
            if (saveManager1.config == null)
            {
                configSaveFile1 = saveManager1.config;
            }
            else
            {
                this.CreateGenericSettings(action31, transform1, saveManager1.config.cfGameSettings);
                CurrentSettings currentSettings2 = CurrentSettings.Instance;
                Action<string, object, CFSettings> action32 = new Action<string, object, CFSettings>(currentSettings2.BetterUpdateCfSettings);
                Transform obj14;
                if (1 != 0)
                {
                    obj14 = this.videoContent;
                }
                else
                {
                    Transform transform2 = this.videoContent;
                    obj14 = transform2;
                }
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 != null)
                {
                    if (saveManager2.config == null)
                    {
                        configSaveFile1 = saveManager2.config;
                    }
                    else
                    {
                        this.CreateGenericSettings(action32, obj14, saveManager2.config.cfVideoSettings);
                        CurrentSettings currentSettings3 = CurrentSettings.Instance;
                        Action<string, object, CFSettings> action33 = new Action<string, object, CFSettings>(currentSettings3.BetterUpdateCfSettings);
                        Transform obj19;
                        if (1 != 0)
                        {
                            obj19 = this.controlContent;
                        }
                        else
                        {
                            Transform transform3 = this.controlContent;
                            obj19 = transform3;
                        }
                        SaveManager saveManager3 = SaveManager.__field_Instance;
                        if (saveManager3 != null)
                        {
                            if (saveManager3.config == null)
                            {
                                configSaveFile1 = saveManager3.config;
                            }
                            else
                            {
                                this.CreateGenericSettings(action33, obj19, saveManager3.config.cfControlSettings);
                                CurrentSettings currentSettings4 = CurrentSettings.Instance;
                                Action<string, object, CFSettings> action34 = new Action<string, object, CFSettings>(currentSettings4.BetterUpdateCfSettings);
                                Transform obj24;
                                if (1 != 0)
                                {
                                    obj24 = this.audioContent;
                                }
                                else
                                {
                                    Transform transform4 = this.audioContent;
                                    obj24 = transform4;
                                }
                                SaveManager saveManager4 = SaveManager.__field_Instance;
                                if (saveManager4 != null)
                                {
                                    if (saveManager4.config == null)
                                    {
                                        configSaveFile1 = saveManager4.config;
                                    }
                                    else
                                    {
                                        this.CreateGenericSettings(action34, obj24, saveManager4.config.cfAudioSettings);
                                        CurrentSettings currentSettings5 = CurrentSettings.Instance;
                                        Action<string, object, CFSettings> action35 = new Action<string, object, CFSettings>(currentSettings5.BetterUpdateCfSettings);
                                        Transform obj29;
                                        if (1 != 0)
                                        {
                                            obj29 = this.visualsContent;
                                        }
                                        else
                                        {
                                            Transform transform5 = this.visualsContent;
                                            obj29 = transform5;
                                        }
                                        SaveManager saveManager5 = SaveManager.__field_Instance;
                                        if (saveManager5 != null)
                                        {
                                            if (saveManager5.config == null)
                                            {
                                                configSaveFile1 = saveManager5.config;
                                            }
                                            else
                                            {
                                                this.CreateGenericSettings(action35, obj29, saveManager5.config.cfVisualsSettings);
                                                CurrentSettings currentSettings6 = CurrentSettings.Instance;
                                                Action<string, object, CFSettings> action36 = new Action<string, object, CFSettings>(currentSettings6.BetterUpdateCfSettings);
                                                Transform obj34;
                                                if (1 != 0)
                                                {
                                                    obj34 = this.otherContent;
                                                }
                                                else
                                                {
                                                    Transform transform6 = this.otherContent;
                                                    obj34 = transform6;
                                                }
                                                SaveManager saveManager6 = SaveManager.__field_Instance;
                                                if (saveManager6 != null)
                                                {
                                                    if (saveManager6.config == null)
                                                    {
                                                        configSaveFile1 = saveManager6.config;
                                                    }
                                                    else
                                                    {
                                                        object obj37;
                                                        this.CreateGenericSettings(action36, obj34, saveManager6.config.cfOtherSettings);
                                                        if (this.btn_resetSettings == null)
                                                        {
                                                            obj37 = this.btn_resetSettings;
                                                        }
                                                        else
                                                        {
                                                            Transform transform7 = this.btn_resetSettings.transform;
                                                            if (this.gameContent == null)
                                                            {
                                                                obj37 = this.gameContent;
                                                            }
                                                            else
                                                            {
                                                                int num2 = this.gameContent.childCount;
                                                                if (transform7 != null)
                                                                {
                                                                    transform7.SetSiblingIndex((num2 - 0x1));
                                                                    if (this.b_resetControls == null)
                                                                    {
                                                                        obj37 = this.b_resetControls;
                                                                    }
                                                                    else
                                                                    {
                                                                        Transform transform8 = this.b_resetControls.transform;
                                                                        if (this.controlContent == null)
                                                                        {
                                                                            obj37 = this.controlContent;
                                                                        }
                                                                        else
                                                                        {
                                                                            int num3 = this.controlContent.childCount;
                                                                            if (transform8 != null)
                                                                            {
                                                                                transform8.SetSiblingIndex((num3 - 0x1));
                                                                                if (this.gameContentNav == null)
                                                                                {
                                                                                    obj37 = this.gameContentNav;
                                                                                }
                                                                                else
                                                                                {
                                                                                    this.gameContentNav.Refresh();
                                                                                    if (this.settingsNav == null)
                                                                                    {
                                                                                        obj37 = this.settingsNav;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        this.settingsNav.Refresh(); return;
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
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3737C0 VA: 0x1803737C0
    public void CreateGenericSettings(Action<string, object, CFSettings> saveAction, Transform contentParent, CFSettings cfSettings)
    {
        List<SettingHeader> headers = cfSettings.GetHeaders();
        FieldInfo[] fields = cfSettings.GetType().GetFields();
        for (int index = 0; index < fields.Length; index++)
        {
            FieldInfo field = fields[index];
            int at = index;
            SettingHeader header = headers.Find(h => h.index == at);
            if (header != null)
            {
                GameObject h = UnityEngine.Object.Instantiate<GameObject>(this.headerPrefab, contentParent);
                h.GetComponent<SettingsHeaderMonoObject>().settingHeader = header;
                LocalizeStringEvent lse = h.GetComponentInChildren<LocalizeStringEvent>();
                if (lse != null)
                {
                    lse.StringReference = new LocalizedString { TableReference = "SettingsHeaders", TableEntryReference = header.header };
                    lse.RefreshString();
                }
                else Debug.LogWarning("No LocalizeStringEvent found on prefab.");
            }
            string name = field.Name;
            object value = field.GetValue(cfSettings);
            GameObject go = UnityEngine.Object.Instantiate<GameObject>(this.GetSettingPrefab(ConfigSettingsUtility.GetSettingType(field)), contentParent);
            this.settings.Add(go.GetComponent<BetterSetting>());
            BetterSetting bs = go.GetComponent<BetterSetting>();
            if (bs != null) bs.SetSetting(saveAction, name, value, this, cfSettings);
        }
        TabsExplicitNavigation nav = contentParent.GetComponent<TabsExplicitNavigation>();
        if (nav != null) nav.Refresh();
    }
    // RVA: 0x373D70 VA: 0x180373D70
    public GameObject GetSettingPrefab(SettingType settingType)
    {
        if (unchecked((uint)(unchecked((int)(settingType)))) > 6)
        {
            Exception exception1 = new Exception("OK MAN");
            throw exception1;
        }
        switch (unchecked((long)(int)(settingType)))
        {
            case 0:
            {
                return this.enumPrefab;
            }
            case 1:
            {
                return this.sliderPrefab;
            }
            case 2:
            {
                return this.resolutionPrefab;
            }
            case 3:
            {
                return this.controlPrefab;
            }
            case 4:
            {
                return this.languagePrefab;
            }
            case 5:
            {
                return this.controlPrefabNew;
            }
            case 6:
            default:
            {
                return this.controllerDisplayPrefab;
            }
        }
    }
    // RVA: 0x374B10 VA: 0x180374B10
    public void TryResetSaveFile()
    {
        if (AlwaysUi.Instance == null)
        {
            AlwaysUi alwaysUi1 = AlwaysUi.Instance;
        }
        else
        {
            DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
            string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
            string text2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "RESET_SAVE_FILE");
            Action action1 = new Action(this.ResetSaveFile);
            if (dynamicWindows1 != null)
            {
                dynamicWindows1.NewWindowPrompt(text1, text2, action1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x374480 VA: 0x180374480
    public void ResetControls()
    {
        foreach (ControllerType t in Enum.GetValues(typeof(ControllerType)))
            ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(t);
        AudioManager.Instance.uiAbort.Play(0f, 1f);
        this.RefreshSettings();
        KeyListener.hasChangedKey = true;
        Settings.A_ResetRewiredControls?.Invoke();
    }
    // RVA: 0x3747D0 VA: 0x1803747D0
    public void ResetSaveFile()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            saveManager1.NewSaveConfig();
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            CurrentSettings currentSettings1 = CurrentSettings.Instance;
            if (currentSettings1 != null)
            {
                currentSettings1.UpdateSave();
                this.RefreshSettings();
                if (AudioManager.Instance == null)
                {
                    var obj3 = AudioManager.Instance;
                }
                else
                {
                    RandomSfx randomSfx1 = AudioManager.Instance.uiAbort;
                    if (randomSfx1 != null)
                    {
                        randomSfx1.Play(0f, 1.0f); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x374340 VA: 0x180374340
    public void RefreshSettings()
    {
        if (this.settings == null)
        {
            throw new NullReferenceException();
        }
        List<BetterSetting>.Enumerator list11 = this.settings.GetEnumerator();
        List<BetterSetting>.Enumerator list12 = list11;
        long num1 = 0;
        object obj6 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(list12.Current == null))
                {
                    if (list12.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    list12.Current.UpdateValue();
                }
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
        return;
        L_18037446b:
        throw new NullReferenceException();
    }
    // RVA: 0x374A00 VA: 0x180374A00
    public void SyncSteamAchievements()
    {
        object obj9;
        if (AlwaysUi.Instance == null)
        {
            obj9 = AlwaysUi.Instance;
        }
        else
        {
            LocalizedString localizedString1 = this.localizedSyncAchievementsHeader;
            if (localizedString1 == null)
            {
                obj9 = AlwaysUi.Instance;
            }
            else
            {
                DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
                string text1 = localizedString1.GetLocalizedString();
                LocalizedString localizedString2 = this.localizedSyncAchievementsPrompt;
                if (localizedString2 != null)
                {
                    string text2 = localizedString2.GetLocalizedString();
                    Action action1 = new Action(this.SyncAchievements);
                    if (dynamicWindows1 != null)
                    {
                        dynamicWindows1.NewWindowPrompt(text1, text2, action1);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x374990 VA: 0x180374990
    public void SyncAchievements()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.SyncToSteamAchievements();
        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
        MyStats.SynToSteamStats(); return;
    }
    // RVA: 0x3742B0 VA: 0x1803742B0
    public void OnResButtonClicked()
    {
        if (AlwaysUi.Instance != null)
        {
            GameObject gameObject1 = AlwaysUi.Instance.resolutionWindow;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x374310 VA: 0x180374310
    public void OnResChanged(int resIndex)
    {
        this.RefreshSettings(); return;
    }
    // RVA: 0x3751A0 VA: 0x1803751A0
    public Settings() : base()
    {
        List<BetterSetting> list11 = new List<BetterSetting>();
        this.settings = list11;
        {} return;
    }

    public sealed partial class __c__DisplayClass30_0
    {
        public int index; // 0x10
        public Predicate<SettingHeader> __9__0; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass30_0() : base()
        {
        }
        // RVA: 0x34A550 VA: 0x18034A550
        public bool _CreateGenericSettings_b__0(SettingHeader h)
        {
            if (h == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.index;
            int num2 = h.index;
            return num2 == num1;
        }
    }
}
