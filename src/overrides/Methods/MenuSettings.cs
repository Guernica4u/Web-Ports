using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Rewired;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;

// Hand-ported settings / options menu (recovered bodies + disassembly).
// WebGL: resolution / monitor / fullscreen changes make no sense in a browser canvas and are no-ops there.
public partial class CurrentSettings
{
    private static bool IsWeb => Application.platform == RuntimePlatform.WebGLPlayer;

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

    public void UpdateMixerVolume(float f, string groupVolumeName)
    {
        if (this.audioMixer == null) return;
        this.audioMixer.SetFloat(groupVolumeName, f <= 0.0001f ? -80f : Mathf.Log10(f) * 20f);
    }

    // The original walks CFAudioSettings by reflection (GetValue/SetValue on every public field) and re-applies each.
    // That threw TargetException in the WebGL player, so the saved volumes are applied directly instead.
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

    public void SetResolution(int index)
    {
        if (IsWeb) return;
        Resolution[] res = ConfigSettingsUtility.GetMyResolutions();
        if (res == null || index < 0 || index >= res.Length) return;
        Screen.SetResolution(res[index].width, res[index].height, (FullScreenMode)SaveManager.__field_Instance.config.cfVideoSettings.fullscreen_mode);
    }

    public sealed partial class _DoUpdateResolution_d__17
    {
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
    }

    public sealed partial class _DoUpdateTargetMonitor_d__22
    {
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
    }

    public sealed partial class _MoveToPrimaryDisplay_d__27
    {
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
    }
}

namespace Assets.Scripts.Settings___Saves
{
    public static partial class MonitorController
    {
        public static void UseMonitor(DisplayInfo display)
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return;
            Vector2Int pos = Screen.fullScreenMode == FullScreenMode.Windowed ? Vector2Int.zero : new Vector2Int(display.width / 2, display.height / 2);
            Screen.MoveMainWindowTo(display, pos);
        }

        public static int GetCurrentDisplayIndex()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return 0;
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);
            return displays.IndexOf(Screen.mainWindowDisplayInfo);
        }
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
    public static partial class ConfigSettingsUtility
    {
        public static Resolution[] GetMyResolutions()
        {
            var list = new List<Resolution>();
            foreach (Resolution r in Screen.resolutions)
            {
                bool dup = false;
                foreach (Resolution have in list) if (have.width == r.width && have.height == r.height) { dup = true; break; }
                if (!dup) list.Add(r);
            }
            return list.ToArray();
        }

        public static string[] GetControllers()
        {
            var list = new List<string> { "None" };
            if (ReInput.isReady)
                foreach (Joystick j in ReInput.controllers.Joysticks) list.Add(j.name);
            return list.ToArray();
        }

        public static bool AreResolutionSame(Resolution r1, Resolution r2) => r1.width == r2.width && r1.height == r2.height;

        public static string[] GetMonitorNames()
        {
            var displays = new List<DisplayInfo>();
            if (Application.platform != RuntimePlatform.WebGLPlayer) Screen.GetDisplayLayout(displays);
            var names = new List<string>();
            foreach (DisplayInfo d in displays) names.Add(d.name);
            if (names.Count == 0) names.Add("Browser");
            return names.ToArray();
        }

        public static string[] GetResolutionNames()
        {
            var names = new List<string>();
            foreach (Resolution r in GetMyResolutions()) names.Add(string.Format("{0}x{1}", r.width, r.height));
            return names.ToArray();
        }

        public static string GetSettingEnumLocalized(string settingEnumValue)
        {
            if (LocalizationUtility.HasLocalizedString("SettingEnums", settingEnumValue))
                return LocalizationUtility.GetLocalizedString("SettingEnums", settingEnumValue);
            string lang = LocalizationUtility.GetLanguageName(settingEnumValue);
            return string.IsNullOrEmpty(lang) ? settingEnumValue : lang;
        }

        public static SettingType GetSettingType(FieldInfo field)
        {
            switch (field.Name)
            {
                case "resolution": return SettingType.Resolution;
                case "language": return SettingType.Language;
                case "controller": return SettingType.ControllerDisplay;
            }
            Type t = field.FieldType;
            if (t == typeof(int[])) return SettingType.Control;
            if (t == typeof(bool) || t == typeof(int)) return SettingType.Enum;
            return t == typeof(float) ? SettingType.Slider : SettingType.ControlNew;
        }
    }

    public partial class CFGameSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader>
        {
            new SettingHeader(0, "GAME"), new SettingHeader(4, "UI"), new SettingHeader(9, "OTHER"), new SettingHeader(25, "ADVANCED"),
        };
    }

    public partial class CFControlSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader>
        {
            new SettingHeader(0, "GENERAL"), new SettingHeader(9, "KEYBOARD INPUT"), new SettingHeader(19, "CONTROLLER INPUT"), new SettingHeader(27, "EXTRA"), new SettingHeader(30, "ADVANCED"),
        };
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves
{
    public partial class ConfigSaveFile
    {
        public ConfigSaveFile()
        {
            this.cfAudioSettings = new CFAudioSettings { master_volume = 0.69f, music = 0.48f, game_sfx = 1f, ambience = 1f, ui = 1f, xp_and_gold = 1f };
            this.cfControlSettings = new CFControlSettings();
            this.cfVisualsSettings = new CFVisualsSettings { damage_numbers = 1, damage_flash = 1, low_hp_effects = 1, particle_opacity = 1f, particle_auto_opacity = 1, xp_gold_hud = 1 };
            this.cfOtherSettings = new CFOtherSettings();
            this.otherSettings = new ConfigSettingsExtra { lastSteamLanguage = "en" };
            this.preferences = new Preferences { characterSkins = new Dictionary<ECharacter, int>(), characterHats = new Dictionary<ECharacter, Assets.Scripts._Data.Hats.EHat>() };
        }
    }
}

public partial class Settings
{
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

    public void ResetControls()
    {
        foreach (ControllerType t in Enum.GetValues(typeof(ControllerType)))
            ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(t);
        AudioManager.Instance.uiAbort.Play(0f, 1f);
        this.RefreshSettings();
        KeyListener.hasChangedKey = true;
        Settings.A_ResetRewiredControls?.Invoke();
    }
}

public partial class SettingsHeaderMonoObject
{
    public void CheckVisibility()
    {
        if (this.settingHeader == null || this.settingHeader.header != "ADVANCED") return;
        this.gameObject.SetActive(SaveManager.__field_Instance.config.cfGameSettings.show_advanced_settings != 0);
    }
}

public partial class BetterSetting
{
    public void CheckVisibility()
    {
        if (this.hiddenSettings.Contains(this._settingName)) { this.gameObject.SetActive(false); return; }
        if (!this.advancedSettings.Contains(this._settingName)) return;
        this.gameObject.SetActive(SaveManager.__field_Instance.config.cfGameSettings.show_advanced_settings != 0);
    }

    public void UpdateValue()
    {
        FieldInfo field = this.cfSettings.GetType().GetField(this._settingName);
        if (field == null) return;
        this._settingValue = field.GetValue(this.cfSettings);
        this.options = ConfigSettingsUtility.GetSettingValues(this._settingName);
        this.OnSetting();
        this.ShowValue();
    }
}

public partial class ResolutionWindow
{
    public void Refresh()
    {
        Resolution[] res = ConfigSettingsUtility.GetMyResolutions();
        int current = SaveManager.__field_Instance.config.cfVideoSettings.resolution;
        if (this.resolutionButtons.Count == 0) this.resolutionButtons.Add(this.resolutionButtonPrefab.GetComponent<MyButtonResolution>());
        foreach (MyButtonResolution b in this.resolutionButtons) b.gameObject.SetActive(false);
        for (int i = 0; i < res.Length; i++)
        {
            if (i >= this.resolutionButtons.Count)
            {
                GameObject go = UnityEngine.Object.Instantiate<GameObject>(this.resolutionButtonPrefab, this.resolutionButtonPrefab.transform.parent);
                this.resolutionButtons.Add(go.GetComponent<MyButtonResolution>());
            }
            this.resolutionButtons[i].gameObject.SetActive(true);
            this.resolutionButtons[i].SetResolution(res[i], i == current, i);
            if (i == current) this.savedBtn = this.resolutionButtons[i];
        }
    }
}
