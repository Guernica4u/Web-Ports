using Rewired;
using UnityEngine.Localization.Components;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI.Menu.Windows;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5117

using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CurrentSettings : MonoBehaviour
{
    public AudioMixer audioMixer; // 0x20
    public Material warningMaterial; // 0x28
    public static CurrentSettings Instance; // static @0x0
    public static Action<EControllerType> A_ControllerTypeChanged; // static @0x8
    public static Action<string, object, object> A_SettingUpdated; // static @0x10
    public static Action<int> A_ResolutionChanged; // static @0x18
    [global::System.NonSerialized] public Resolution resolutionBeforeMonitorChange; // 0x30
    public static bool firstResolutionChange; // static @0x20
    // RVA: 0x365F10 VA: 0x180365F10
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        CurrentSettings currentSettings1 = CurrentSettings.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if ((bool)((UnityEngine.Object)(currentSettings1)))
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1);
            return;
        }
        CurrentSettings.Instance = this;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.UpdateSave);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        if (!SaveManager.loaded)
        {
            return;
        }
        this.UpdateSave(); return;
    }
    // RVA: 0x367A70 VA: 0x180367A70
    public void Start()
    {
        this.Invoke("RefreshAudioMixer", 0f); return;
    }
    // RVA: 0x366350 VA: 0x180366350
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.UpdateSave);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
    }
    // RVA: 0x367DA0 VA: 0x180367DA0
    public void UpdateSave()
    {
        object obj20;
        object obj23;
        RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
        Type type1 = Type.GetTypeFromHandle(typeof(CFGameSettings).TypeHandle);
        if (type1 != null)
        {
            goto L_180368b81;
        }
        object obj14 = typeof(CFGameSettings).TypeHandle;
        L_180368b7a:
        throw new NullReferenceException();
        L_180368b81:
        FieldInfo[] fieldInfoArray1 = type1.GetFields();
        if (fieldInfoArray1 == null)
        {
            obj14 = typeof(CFGameSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num1 = 0;
        var obj16 = typeof(CFGameSettings).TypeHandle;
        while (!(num1 >= fieldInfoArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(fieldInfoArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo1 = fieldInfoArray1[unchecked((long)(int)(num1))];
            if (fieldInfo1 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = fieldInfo1.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.config == null)
            {
                throw new NullReferenceException();
            }
            object obj21 = fieldInfo1.GetValue(saveManager1.config.cfGameSettings);
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager2.config == null)
            {
                throw new NullReferenceException();
            }
            CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
            if (cfGameSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type2 = cfGameSettings1.GetType();
            if (type2 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo2 = type2.GetField(text1);
            if (fieldInfo2 == null)
            {
                throw new NullReferenceException();
            }
            object obj27 = fieldInfo2.GetValue(cfGameSettings1);
            object obj28 = fieldInfo2.GetValue(cfGameSettings1);
            fieldInfo2.SetValue(cfGameSettings1, obj21);
            this.OnSettingUpdated(text1, obj21, obj28);
            num1 += 1;
        }
        Type type3 = Type.GetTypeFromHandle(typeof(CFVideoSettings).TypeHandle);
        if (type3 == null)
        {
            obj14 = typeof(CFVideoSettings).TypeHandle;
            throw new NullReferenceException();
        }
        FieldInfo[] fieldInfoArray2 = type3.GetFields();
        if (fieldInfoArray2 == null)
        {
            obj14 = typeof(CFVideoSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num3 = 0;
        var obj31 = typeof(CFVideoSettings).TypeHandle;
        FieldInfo[] fieldInfoArray3 = fieldInfoArray2;
        while (!(num3 >= fieldInfoArray3.Length))
        {
            if (unchecked((uint)(num3)) >= unchecked((uint)(fieldInfoArray3.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo3 = fieldInfoArray3[unchecked((long)(int)(num3))];
            if (fieldInfo3 == null)
            {
                throw new NullReferenceException();
            }
            string text2 = fieldInfo3.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager3 = SaveManager.__field_Instance;
            if (saveManager3 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager3.config == null)
            {
                throw new NullReferenceException();
            }
            object obj36 = fieldInfo3.GetValue(saveManager3.config.cfVideoSettings);
            SaveManager saveManager4 = SaveManager.__field_Instance;
            if (saveManager4 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager4.config == null)
            {
                throw new NullReferenceException();
            }
            CFVideoSettings cfVideoSettings1 = saveManager4.config.cfVideoSettings;
            if (cfVideoSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type4 = cfVideoSettings1.GetType();
            if (type4 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo4 = type4.GetField(text2);
            if (fieldInfo4 == null)
            {
                throw new NullReferenceException();
            }
            object obj41 = fieldInfo4.GetValue(cfVideoSettings1);
            object obj42 = fieldInfo4.GetValue(cfVideoSettings1);
            fieldInfo4.SetValue(cfVideoSettings1, obj36);
            this.OnSettingUpdated(text2, obj36, obj42);
            num3 += 1;
        }
        Type type5 = Type.GetTypeFromHandle(typeof(CFControlSettings).TypeHandle);
        if (type5 == null)
        {
            obj14 = typeof(CFControlSettings).TypeHandle;
            throw new NullReferenceException();
        }
        FieldInfo[] fieldInfoArray4 = type5.GetFields();
        if (fieldInfoArray4 == null)
        {
            obj14 = typeof(CFControlSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num4 = 0;
        var obj45 = typeof(CFControlSettings).TypeHandle;
        FieldInfo[] fieldInfoArray5 = fieldInfoArray4;
        while (!(num4 >= fieldInfoArray5.Length))
        {
            if (unchecked((uint)(num4)) >= unchecked((uint)(fieldInfoArray5.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo5 = fieldInfoArray5[unchecked((long)(int)(num4))];
            if (fieldInfo5 == null)
            {
                throw new NullReferenceException();
            }
            string text3 = fieldInfo5.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager5 = SaveManager.__field_Instance;
            if (saveManager5 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager5.config == null)
            {
                throw new NullReferenceException();
            }
            object obj50 = fieldInfo5.GetValue(saveManager5.config.cfControlSettings);
            SaveManager saveManager6 = SaveManager.__field_Instance;
            if (saveManager6 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager6.config == null)
            {
                throw new NullReferenceException();
            }
            CFControlSettings cfControlSettings1 = saveManager6.config.cfControlSettings;
            if (cfControlSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type6 = cfControlSettings1.GetType();
            if (type6 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo6 = type6.GetField(text3);
            if (fieldInfo6 == null)
            {
                throw new NullReferenceException();
            }
            object obj55 = fieldInfo6.GetValue(cfControlSettings1);
            object obj56 = fieldInfo6.GetValue(cfControlSettings1);
            fieldInfo6.SetValue(cfControlSettings1, obj50);
            this.OnSettingUpdated(text3, obj50, obj56);
            num4 += 1;
        }
        Type type7 = Type.GetTypeFromHandle(typeof(CFAudioSettings).TypeHandle);
        if (type7 == null)
        {
            obj14 = typeof(CFAudioSettings).TypeHandle;
            throw new NullReferenceException();
        }
        FieldInfo[] fieldInfoArray6 = type7.GetFields();
        if (fieldInfoArray6 == null)
        {
            obj14 = typeof(CFAudioSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num5 = 0;
        var obj59 = typeof(CFAudioSettings).TypeHandle;
        FieldInfo[] fieldInfoArray7 = fieldInfoArray6;
        while (!(num5 >= fieldInfoArray7.Length))
        {
            if (unchecked((uint)(num5)) >= unchecked((uint)(fieldInfoArray7.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo7 = fieldInfoArray7[unchecked((long)(int)(num5))];
            if (fieldInfo7 == null)
            {
                throw new NullReferenceException();
            }
            string text4 = fieldInfo7.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager7 = SaveManager.__field_Instance;
            if (saveManager7 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager7.config == null)
            {
                throw new NullReferenceException();
            }
            object obj64 = fieldInfo7.GetValue(saveManager7.config.cfAudioSettings);
            SaveManager saveManager8 = SaveManager.__field_Instance;
            if (saveManager8 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager8.config == null)
            {
                throw new NullReferenceException();
            }
            CFAudioSettings cfAudioSettings1 = saveManager8.config.cfAudioSettings;
            if (cfAudioSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type8 = cfAudioSettings1.GetType();
            if (type8 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo8 = type8.GetField(text4);
            if (fieldInfo8 == null)
            {
                throw new NullReferenceException();
            }
            object obj69 = fieldInfo8.GetValue(cfAudioSettings1);
            object obj70 = fieldInfo8.GetValue(cfAudioSettings1);
            fieldInfo8.SetValue(cfAudioSettings1, obj64);
            this.OnSettingUpdated(text4, obj64, obj70);
            num5 += 1;
        }
        RuntimeTypeHandle runtimeTypeHandle1 = typeof(CFVisualsSettings).TypeHandle;
        Type type9 = Type.GetTypeFromHandle(runtimeTypeHandle1);
        if (type9 == null)
        {
            obj14 = typeof(CFVisualsSettings).TypeHandle;
            throw new NullReferenceException();
        }
        FieldInfo[] fieldInfoArray8 = type9.GetFields();
        if (fieldInfoArray8 == null)
        {
            obj14 = typeof(CFVisualsSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num6 = 0;
        var obj74 = typeof(CFVisualsSettings).TypeHandle;
        FieldInfo[] fieldInfoArray9 = fieldInfoArray8;
        while (!(num6 >= fieldInfoArray9.Length))
        {
            if (unchecked((uint)(num6)) >= unchecked((uint)(fieldInfoArray9.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo9 = fieldInfoArray9[unchecked((long)(int)(num6))];
            if (fieldInfo9 == null)
            {
                throw new NullReferenceException();
            }
            string text5 = fieldInfo9.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager9 = SaveManager.__field_Instance;
            if (saveManager9 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager9.config == null)
            {
                throw new NullReferenceException();
            }
            object obj79 = fieldInfo9.GetValue(saveManager9.config.cfVisualsSettings);
            SaveManager saveManager10 = SaveManager.__field_Instance;
            if (saveManager10 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager10.config == null)
            {
                throw new NullReferenceException();
            }
            CFVisualsSettings cfVisualsSettings1 = saveManager10.config.cfVisualsSettings;
            if (cfVisualsSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type10 = cfVisualsSettings1.GetType();
            if (type10 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo10 = type10.GetField(text5);
            if (fieldInfo10 == null)
            {
                throw new NullReferenceException();
            }
            object obj84 = fieldInfo10.GetValue(cfVisualsSettings1);
            object obj85 = fieldInfo10.GetValue(cfVisualsSettings1);
            fieldInfo10.SetValue(cfVisualsSettings1, obj79);
            this.OnSettingUpdated(text5, obj79, obj85);
            num6 += 1;
        }
        Type type11 = Type.GetTypeFromHandle(typeof(CFOtherSettings).TypeHandle);
        if (type11 == null)
        {
            obj14 = typeof(CFOtherSettings).TypeHandle;
            throw new NullReferenceException();
        }
        FieldInfo[] fieldInfoArray10 = type11.GetFields();
        if (fieldInfoArray10 == null)
        {
            obj14 = typeof(CFOtherSettings).TypeHandle;
            throw new NullReferenceException();
        }
        int num7 = 0;
        var obj88 = typeof(CFOtherSettings).TypeHandle;
        FieldInfo[] fieldInfoArray11 = fieldInfoArray10;
        while (!(num7 >= fieldInfoArray11.Length))
        {
            if (unchecked((uint)(num7)) >= unchecked((uint)(fieldInfoArray11.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            FieldInfo fieldInfo11 = fieldInfoArray11[unchecked((long)(int)(num7))];
            if (fieldInfo11 == null)
            {
                throw new NullReferenceException();
            }
            string text6 = fieldInfo11.Name;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager11 = SaveManager.__field_Instance;
            if (saveManager11 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager11.config == null)
            {
                throw new NullReferenceException();
            }
            object obj93 = fieldInfo11.GetValue(saveManager11.config.cfOtherSettings);
            SaveManager saveManager12 = SaveManager.__field_Instance;
            if (saveManager12 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager12.config == null)
            {
                throw new NullReferenceException();
            }
            CFOtherSettings cfOtherSettings1 = saveManager12.config.cfOtherSettings;
            if (cfOtherSettings1 == null)
            {
                throw new NullReferenceException();
            }
            Type type12 = cfOtherSettings1.GetType();
            if (type12 == null)
            {
                throw new NullReferenceException();
            }
            FieldInfo fieldInfo12 = type12.GetField(text6);
            if (fieldInfo12 == null)
            {
                throw new NullReferenceException();
            }
            object obj98 = fieldInfo12.GetValue(cfOtherSettings1);
            object obj99 = fieldInfo12.GetValue(cfOtherSettings1);
            fieldInfo12.SetValue(cfOtherSettings1, obj93);
            this.OnSettingUpdated(text6, obj93, obj99);
            num7 += 1;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager13 = SaveManager.__field_Instance;
        if (saveManager13 == null)
        {
            throw new NullReferenceException();
        }
        saveManager13.SaveConfig();
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        RuntimePlatform runtimePlatform1 = Application.platform;
        if (runtimePlatform1 == RuntimePlatform.OSXPlayer)
        {
            MyLogger.LogInBuild("im on osx, setting vsync on and capping fps", null);
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 60;
        }
        return;
        L_180368b80:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x366150 VA: 0x180366150
    public void BetterUpdateCfSettings(string settingName, object value, CFSettings cfSettings)
    {
        if (cfSettings != null)
        {
            Type type1 = cfSettings.GetType();
            if (type1 != null)
            {
                FieldInfo fieldInfo1 = type1.GetField(settingName);
                if (fieldInfo1 != null)
                {
                    object obj9 = fieldInfo1.GetValue(cfSettings);
                    object obj10 = fieldInfo1.GetValue(cfSettings);
                    fieldInfo1.SetValue(cfSettings, value);
                    this.OnSettingUpdated(settingName, value, obj10); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x366490 VA: 0x180366490
    public void OnSettingUpdated(string name, object value, object oldValue)
    {
        switch (name)
        {
            case "resolution":
                if (oldValue is int oldRes && value is int newRes) this.StartCoroutine(this.DoUpdateResolution(newRes, oldRes));
                break;
            case "vsync":
                if (value is int vs) QualitySettings.vSyncCount = vs;
                break;
            case "ui": if (value is float fUi) this.UpdateMixerVolume(fUi, "UiVolume"); break;
            case "ambience": if (value is float fAmb) this.UpdateMixerVolume(fAmb, "AmbienceVolume"); break;
            case "music": if (value is float fMus) this.UpdateMixerVolume(fMus, "MusicVolume"); break;
            case "master_volume": if (value is float fMas) this.UpdateMixerVolume(fMas, "MasterVolume"); break;
            case "game_sfx": if (value is float fSfx) this.UpdateMixerVolume(fSfx, "GameSfxVolume"); break;
            case "warning_color":
                if (value is int wc && this.warningMaterial != null)
                {
                    Color c = MyColorUtility.GetWarningColor((EHpBarColor)wc);
                    this.warningMaterial.SetColor("_MainColor", new Color(c.r, c.g, c.b, 0.5f));
                }
                break;
            case "soft_particles":
                if (value is int sp) QualitySettings.softParticles = sp == 1;
                break;
            case "fps_limit":
                if (value is float fps) this.UpdateMaxFps((int)fps);
                break;
            case "shadow_resolution":
                if (value is int sr) { QualitySettings.shadowResolution = (UnityEngine.ShadowResolution)sr; QualitySettings.shadowDistance = sr * 40; }
                break;
            case "target_monitor":
                if (oldValue is int oldMon && value is int newMon) this.StartCoroutine(this.DoUpdateTargetMonitor(newMon, oldMon));
                break;
            case "fullscreen_mode":
                if (value is int fm && !IsWeb) Screen.fullScreenMode = (FullScreenMode)fm;
                break;
            case "texture_quality":
                if (value is int tq) QualitySettings.globalTextureMipmapLimit = 3 - tq;
                break;
            case "language":
                if (value is int lang)
                {
                    var locales = LocalizationSettings.AvailableLocales?.Locales;
                    if (locales != null && lang >= 0 && lang < locales.Count) LocalizationSettings.Instance.SetSelectedLocale(locales[lang]);
                }
                break;
            case "input_delay":
                if (value is float idl)
                {
                    int frames = (int)idl;
                    QualitySettings.maxQueuedFrames = frames < 7 ? (frames < 0 ? 0 : frames) : 6;
                }
                break;
            case "controller_type":
                if (CurrentSettings.A_ControllerTypeChanged != null && value is int ct) CurrentSettings.A_ControllerTypeChanged.Invoke((EControllerType)ct);
                break;
            case "shadow_quality":
                if (value is int sq) { QualitySettings.shadows = (UnityEngine.ShadowQuality)sq; QualitySettings.shadowCascades = sq * 2; }
                break;
            case "anti_aliasing":
                if (value is int aa) QualitySettings.antiAliasing = aa != 0 ? (int)Mathf.Pow(2f, aa) : 0;
                break;
            case "skip_chest_animation":
                if (value is int skip && skip != 0)
                {
                    var prefs = SaveManager.__field_Instance.config.preferences;
                    if (!prefs.hasShownWarningForChestSkip)
                    {
                        prefs.hasShownWarningForChestSkip = true;
                        AlwaysUi.Instance.dynamicWindows.NewWindow(
                            LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING"),
                            LocalizationUtility.GetLocalizedString("DynamicWindows", "CHESTSKIPWARNING"));
                    }
                }
                break;
        }
        CurrentSettings.A_SettingUpdated?.Invoke(name, oldValue, value);
    }
    // RVA: 0x367B00 VA: 0x180367B00
    public void UpdateInputDelay(int i)
    {
        if (i < 7)
        {
            QualitySettings.maxQueuedFrames = ((i < 0) ? 0 : i); return;
        }
        else
        {
            QualitySettings.maxQueuedFrames = 6; return;
        }
    }
    // RVA: 0x367B30 VA: 0x180367B30
    public void UpdateLanguage(int i)
    {
        ILocalesProvider localesProvider1 = LocalizationSettings.AvailableLocales;
        if (localesProvider1 != null)
        {
            List<Locale> list11 = localesProvider1.Locales;
            if (list11 == null)
            {
                return;
            }
            if (i < 0)
            {
                return;
            }
            if (i >= global::WebPort.Raw.L(list11)._size)
            {
                return;
            }
            LocalizationSettings localizationSettings1 = LocalizationSettings.Instance;
            Locale locale1 = list11[i];
            if (localizationSettings1 != null)
            {
                localizationSettings1.SetSelectedLocale(locale1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x368BE0 VA: 0x180368BE0
    public void UpdateSkipChestAnimation(int i)
    {
        if (i == 0)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj4;
            if (saveManager1.config == null)
            {
                obj4 = saveManager1.config;
            }
            else
            {
                Preferences preferences1 = saveManager1.config.preferences;
                if (preferences1 != null)
                {
                    if (saveManager1.config.preferences.hasShownWarningForChestSkip)
                    {
                        return;
                    }
                    SaveManager saveManager2 = SaveManager.__field_Instance;
                    if (saveManager2 != null)
                    {
                        if (saveManager2.config == null)
                        {
                            obj4 = saveManager2.config;
                        }
                        else
                        {
                            Preferences preferences2 = saveManager2.config.preferences;
                            if (preferences2 == null)
                            {
                                obj4 = saveManager2.config;
                            }
                            else
                            {
                                preferences2.hasShownWarningForChestSkip = true;
                                if (AlwaysUi.Instance == null)
                                {
                                    obj4 = AlwaysUi.Instance;
                                }
                                else
                                {
                                    DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
                                    string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
                                    string text2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "CHESTSKIPWARNING");
                                    if (dynamicWindows1 != null)
                                    {
                                        dynamicWindows1.NewWindow(text1, text2);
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
    // RVA: 0x368DF0 VA: 0x180368DF0
    public void UpdateWarningColor(int i)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = MyColorUtility.GetWarningColor((EHpBarColor)(i));
        if (this.warningMaterial == null)
        {
            throw new NullReferenceException();
        }
        float real1 = color1.r;
        float real2 = color1.b;
        float real3 = color1.g;
        float real4 = color1.a;
        float real5 = color1.b;
        float real6 = color1.g;
        float real7 = color1.r;
        this.warningMaterial.SetColor("_MainColor", new Color { r = real7, g = real6, b = real5, a = 0.5f });
    }
    // RVA: 0x367D20 VA: 0x180367D20
    public void UpdateResolution(int index, int oldValue)
    {
        CurrentSettings._DoUpdateResolution_d__17 obj1 = (global::CurrentSettings._DoUpdateResolution_d__17)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::CurrentSettings._DoUpdateResolution_d__17));
        obj1.__1__state = 0;
        obj1.__4__this = this;
        obj1.index = index;
        obj1.oldValue = oldValue;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj1)); return;
    }
    // RVA: 0x367CA0 VA: 0x180367CA0
    public void UpdateMonitor(int index, int oldValue)
    {
        CurrentSettings._DoUpdateTargetMonitor_d__22 obj1 = (global::CurrentSettings._DoUpdateTargetMonitor_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::CurrentSettings._DoUpdateTargetMonitor_d__22));
        obj1.__1__state = 0;
        obj1.__4__this = this;
        obj1.index = index;
        obj1.oldValue = oldValue;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj1)); return;
    }
    // RVA: 0x366220 VA: 0x180366220
    public IEnumerator DoUpdateResolution(int index, int oldValue)
    {
        CurrentSettings._DoUpdateResolution_d__17 obj1 = (global::CurrentSettings._DoUpdateResolution_d__17)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::CurrentSettings._DoUpdateResolution_d__17));
        obj1.__1__state = 0;
        obj1.__4__this = this;
        obj1.index = index;
        obj1.oldValue = oldValue;
        return obj1;
    }
    // RVA: 0x365BE0 VA: 0x180365BE0
    public void AcceptResolution(int newValue)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj2;
                if (saveManager1.config == null)
                {
                    obj2 = saveManager1.config;
                }
                else
                {
                    CFVideoSettings cfVideoSettings1 = saveManager1.config.cfVideoSettings;
                    if (cfVideoSettings1 == null)
                    {
                        obj2 = saveManager1.config;
                    }
                    else
                    {
                        cfVideoSettings1.resolution = newValue;
                        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
                        Action<int> action11 = CurrentSettings.A_ResolutionChanged;
                        if (action11 == null)
                        {
                            return;
                        }
                        action11.Invoke(newValue);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x367650 VA: 0x180367650
    public void RevertResolution(int oldValue)
    {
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
                CFVideoSettings cfVideoSettings1 = saveManager1.config.cfVideoSettings;
                if (cfVideoSettings1 != null)
                {
                    cfVideoSettings1.resolution = oldValue;
                    SaveManager saveManager2 = SaveManager.__field_Instance;
                    if (saveManager2 != null)
                    {
                        saveManager2.SaveConfig();
                        this.SetResolution(oldValue); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x366290 VA: 0x180366290
    public IEnumerator DoUpdateTargetMonitor(int index, int oldValue)
    {
        CurrentSettings._DoUpdateTargetMonitor_d__22 obj1 = (global::CurrentSettings._DoUpdateTargetMonitor_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::CurrentSettings._DoUpdateTargetMonitor_d__22));
        obj1.__1__state = 0;
        obj1.__4__this = this;
        obj1.index = index;
        obj1.oldValue = oldValue;
        return obj1;
    }
    // RVA: 0x365CD0 VA: 0x180365CD0
    public void AcceptTargetMonitor(int newValue)
    {
        var save = SaveManager.__field_Instance;
        save.config.cfVideoSettings.target_monitor = newValue;
        Resolution[] res = ConfigSettingsUtility.GetMyResolutions();
        if (res != null)
        {
            Resolution cur = Screen.currentResolution;
            for (int i = 0; i < res.Length; i++)
                if (ConfigSettingsUtility.AreResolutionSame(res[i], cur))
                    this.BetterUpdateCfSettings("resolution", i, SaveManager.__field_Instance.config.cfVideoSettings);
        }
        if (Settings.Instance != null) Settings.Instance.RefreshSettings();
    }
    // RVA: 0x367760 VA: 0x180367760
    public void RevertTargetMonitor(int oldValue)
    {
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
                CFVideoSettings cfVideoSettings1 = saveManager1.config.cfVideoSettings;
                if (cfVideoSettings1 != null)
                {
                    cfVideoSettings1.target_monitor = oldValue;
                    SaveManager saveManager2 = SaveManager.__field_Instance;
                    if (saveManager2 != null)
                    {
                        saveManager2.SaveConfig();
                        CurrentSettings._DoUpdateTargetMonitor_d__22 obj9 = (global::CurrentSettings._DoUpdateTargetMonitor_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::CurrentSettings._DoUpdateTargetMonitor_d__22));
                        obj9.__1__state = 0;
                        obj9.__4__this = this;
                        obj9.index = oldValue;
                        obj9.oldValue = oldValue;
                        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj9)));
                        if (Settings.Instance == null)
                        {
                            var obj11 = Settings.Instance;
                        }
                        else
                        {
                            Settings.Instance.RefreshSettings(); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x367910 VA: 0x180367910
    public void SetResolution(int index)
    {
        if (IsWeb) return;
        Resolution[] res = ConfigSettingsUtility.GetMyResolutions();
        if (res == null || index < 0 || index >= res.Length) return;
        Screen.SetResolution(res[index].width, res[index].height, (FullScreenMode)SaveManager.__field_Instance.config.cfVideoSettings.fullscreen_mode);
    }
    // RVA: 0x366300 VA: 0x180366300
    public IEnumerator MoveToPrimaryDisplay()
    {
        return new CurrentSettings._MoveToPrimaryDisplay_d__27(0);
    }
    // RVA: 0x367AF0 VA: 0x180367AF0
    public void UpdateFullscreenMode(int i)
    {
        Screen.fullScreenMode = (FullScreenMode)(i); return;
    }
    // RVA: 0x368DE0 VA: 0x180368DE0
    public void UpdateVSync(int i)
    {
        QualitySettings.vSyncCount = i; return;
    }
    // RVA: 0x367BF0 VA: 0x180367BF0
    public void UpdateMaxFps(int i)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        Application.targetFrameRate = i; return;
    }
    // RVA: 0x368B90 VA: 0x180368B90
    public void UpdateShadowQuality(int i)
    {
        QualitySettings.shadows = ((global::UnityEngine.ShadowQuality)((ShadowQuality)(i)));
        QualitySettings.shadowCascades = i * 2; return;
    }
    // RVA: 0x368BB0 VA: 0x180368BB0
    public void UpdateShadowResolution(int i)
    {
        QualitySettings.shadowResolution = ((global::UnityEngine.ShadowResolution)((ShadowResolution)(i)));
        QualitySettings.shadowDistance = (float)(i * 5 << 3); return;
    }
    // RVA: 0x368DD0 VA: 0x180368DD0
    public void UpdateTextureQuality(int i)
    {
        QualitySettings.globalTextureMipmapLimit = 3 - i; return;
    }
    // RVA: 0x367AB0 VA: 0x180367AB0
    public void UpdateAntiAliasing(int i)
    {
        if (i != 0)
        {
            float real1 = Mathf.Pow(2.0f, (float)(i));
            QualitySettings.antiAliasing = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue); return;
        }
        else
        {
            QualitySettings.antiAliasing = 0; return;
        }
    }
    // RVA: 0x368DC0 VA: 0x180368DC0
    public void UpdateSoftParticles(int b)
    {
        QualitySettings.softParticles = (b == 1); return;
    }
    // RVA: 0x367C40 VA: 0x180367C40
    public void UpdateMixerVolume(float f, string groupVolumeName)
    {
        if (this.audioMixer == null) return;
        this.audioMixer.SetFloat(groupVolumeName, f <= 0.0001f ? -80f : Mathf.Log10(f) * 20f);
    }
    // RVA: 0x367A30 VA: 0x180367A30
    public float SliderToDb(float sliderValue)
    {
        if ((0.0001f >= sliderValue) == true)
        {
            return -80.0f;
        }
        float real1 = Mathf.Log10(sliderValue);
        return real1 * 20.0f;
    }
    // RVA: 0x3672C0 VA: 0x1803672C0
    public void RefreshAudioMixer()
    {
        var save = SaveManager.__field_Instance;
        if (save == null || save.config == null) return;
        var a = save.config.cfAudioSettings;
        if (a == null) return;
        void Apply(string n, float v) { try { this.OnSettingUpdated(n, v, v); } catch (Exception e) { Debug.LogWarning("RefreshAudioMixer " + n + ": " + e.Message); } }
        Apply("master_volume", a.master_volume);
        Apply("music", a.music);
        Apply("game_sfx", a.game_sfx);
        Apply("ambience", a.ambience);
        Apply("ui", a.ui);
        Apply("xp_and_gold", a.xp_and_gold);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CurrentSettings() : base()
    {
        {} return;
    }
    // RVA: 0x368EB0 VA: 0x180368EB0
    static CurrentSettings()
    {
        CurrentSettings.firstResolutionChange = true;
    }

    // iterator state machine for DoUpdateResolution (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoUpdateResolution_d__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public int index; // 0x20
        public CurrentSettings __4__this; // 0x28
        public int oldValue; // 0x30
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoUpdateResolution_d__17(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x378E60 VA: 0x180378E60 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) return false;
            this.__1__state = -1;
            CurrentSettings owner = this.__4__this;
            Resolution[] res = ConfigSettingsUtility.GetMyResolutions();
            if (res == null) return false;
            if (this.index < 0 || this.index >= res.Length)
            {
                // invalid saved index: remember the resolution we are actually running at
                Resolution cur = Screen.currentResolution;
                for (int i = 0; i < res.Length; i++)
                    if (ConfigSettingsUtility.AreResolutionSame(cur, res[i])) { SaveManager.__field_Instance.config.cfVideoSettings.resolution = i; break; }
                return false;
            }
            if (CurrentSettings.IsWeb) return false;
            if (ConfigSettingsUtility.AreResolutionSame(res[this.index], Screen.currentResolution)) return false;
            owner.SetResolution(this.index);
            if (this.index == this.oldValue) return false;
            if (ResolutionListener.Instance != null)
                ResolutionListener.Instance.NewResolution(this.index, this.oldValue, new Action<int>(owner.RevertResolution), new Action<int>(owner.AcceptResolution));
            return false;
        }
        // RVA: 0x379140 VA: 0x180379140 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for DoUpdateTargetMonitor (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoUpdateTargetMonitor_d__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public int index; // 0x20
        public CurrentSettings __4__this; // 0x28
        public int oldValue; // 0x30
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoUpdateTargetMonitor_d__22(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x379180 VA: 0x180379180 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) return false;
            this.__1__state = -1;
            if (CurrentSettings.IsWeb) return false;
            CurrentSettings owner = this.__4__this;
            if (this.index == MonitorController.GetCurrentDisplayIndex()) return false;
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);
            if (displays.Count == 0) { Debug.LogError("No monitors found..."); return false; }
            if (this.index < 0 || this.index >= displays.Count)
            {
                owner.BetterUpdateCfSettings("target_monitor", 0, SaveManager.__field_Instance.config.cfVideoSettings);
                return false;
            }
            MonitorController.UseMonitor(displays[this.index]);
            if (this.index == this.oldValue) return false;
            if (ResolutionListener.Instance != null)
                ResolutionListener.Instance.NewResolution(this.index, this.oldValue, new Action<int>(owner.RevertTargetMonitor), new Action<int>(owner.AcceptTargetMonitor));
            return false;
        }
        // RVA: 0x379470 VA: 0x180379470 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for MoveToPrimaryDisplay (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _MoveToPrimaryDisplay_d__27 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _MoveToPrimaryDisplay_d__27(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x3794B0 VA: 0x1803794B0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) { this.__1__state = -1; return false; }
            this.__1__state = -1;
            if (CurrentSettings.IsWeb) return false;
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);
            if (displays.Count <= 1) return false;
            DisplayInfo d = displays[0];
            this.__2__current = Screen.MoveMainWindowTo(d, new Vector2Int(d.width / 2, d.height / 2));
            this.__1__state = 1;
            return true;
        }
        // RVA: 0x379640 VA: 0x180379640 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
