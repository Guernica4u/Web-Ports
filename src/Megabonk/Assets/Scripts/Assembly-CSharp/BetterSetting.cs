using System.Collections;
using Rewired;
using UnityEngine.Audio;
using UnityEngine.Localization.Components;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5126

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

using static __SharedBodyStubs;

using static __RawAddr;

public abstract partial class BetterSetting : MonoBehaviour
{
    [global::System.NonSerialized] public int value; // 0x20
    [global::System.NonSerialized] public int settingType; // 0x24
    [global::System.NonSerialized] public string[] options; // 0x28
    public TextMeshProUGUI settingName; // 0x30
    [global::System.NonSerialized] public string description; // 0x38
    [global::System.NonSerialized] public Settings settings; // 0x40
    public GameObject disabledOverlay; // 0x48
    public TextMeshProUGUI t_disabledText; // 0x50
    [global::System.NonSerialized] public bool hasSubscribed; // 0x58
    [global::System.NonSerialized] public RectTransform rectTransform; // 0x60
    [global::System.NonSerialized] public bool subscribed; // 0x68
    [global::System.NonSerialized] public Action<string, object, CFSettings> saveAction; // 0x70
    [global::System.NonSerialized] public string _settingName; // 0x78
    [global::System.NonSerialized] public object _settingValue; // 0x80
    [global::System.NonSerialized] public CFSettings cfSettings; // 0x88
    [global::System.NonSerialized] public HashSet<string> hiddenSettings; // 0x90
    [global::System.NonSerialized] public HashSet<string> advancedSettings; // 0x98
    [global::System.NonSerialized] public bool mouseOver; // 0xa0
    // RVA: 0x363F60 VA: 0x180363F60
    public void Awake()
    {
        RectTransform rectTransform1 = (((Component)this)).GetComponent<RectTransform>();
        this.rectTransform = rectTransform1;
        if (!(this.subscribed))
        {
            this.subscribed = true;
            Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
            LocalizationSettings.SelectedLocaleChanged += action11;
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action33;
                Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
        }
        this.CheckVisibility(); return;
    }
    // RVA: 0x364AE0 VA: 0x180364AE0
    public void TrySubscribe()
    {
        if (this.subscribed)
        {
            return;
        }
        this.subscribed = true;
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged += action11;
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x364A60 VA: 0x180364A60
    public void Start()
    {
        Locale locale1 = LocalizationSettings.SelectedLocale;
        TextMeshProUGUI textMeshProUgui1 = this.settingName;
        string text1 = ConfigSettingsUtility.SettingNameToReadable(this._settingName, this.cfSettings);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        this.ShowValue();
        this.CheckVisibility(); return;
    }
    // RVA: 0x364610 VA: 0x180364610
    public void OnDestroy()
    {
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged -= action11;
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x364820 VA: 0x180364820
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if (settingName == "show_advanced_settings")
        {
            this.CheckVisibility();
        }
    }
    // RVA: 0x3643F0 VA: 0x1803643F0
    public void Update()
    {
        if (this.rectTransform == null)
        {
            RectTransform rectTransform1 = this.rectTransform;
        }
        else
        {
            Rect rect1 = this.rectTransform.rect;
            RectTransform rectTransform2 = this.rectTransform;
            float real1 = rect1.height;
            float real2 = rect1.width;
            float real3 = rect1.yMin;
            float real4 = rect1.xMin;
            Vector3 vector31 = Input.mousePosition;
            if (rectTransform2 == null)
            {
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
            }
            else
            {
                float real16;
                float real8 = vector31.z;
                float real9 = vector31.z;
                float real10 = vector31.y;
                float real11 = vector31.x;
                float real12 = vector31.x;
                float real13 = vector31.y;
                vector31 = rectTransform2.InverseTransformPoint(new Vector3 { x = real11, y = real10, z = real9 });
                if ((vector31.x >= real4) != false)
                {
                    goto L_1803644ee;
                }
                float real14 = vector31.x;
                L_1803644ed:
                if (this.mouseOver)
                {
                    this.mouseOver = false;
                }
                goto L_1803644ef;
                L_1803644ee:
                if ((real2 + real4 > vector31.x) == false)
                {
                    real14 = vector31.x;
                    goto L_1803644ed;
                }
                if ((vector31.y >= real3) == false)
                {
                    real14 = vector31.y;
                    goto L_1803644ed;
                }
                bool flag3 = this.mouseOver;
                bool flag4 = (real1 + real3 > vector31.y) == true;
                if ((real1 + real3 > vector31.y) != true)
                {
                    float real15 = vector31.y;
                    if (flag3)
                    {
                        this.mouseOver = false;
                    }
                }
                else if (flag3)
                {
                    real16 = vector31.y;
                }
                else
                {
                    this.mouseOver = true;
                    real16 = vector31.y;
                }
                L_1803644ef:
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x364880 VA: 0x180364880 Slot: 4
    public virtual void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
    {
        this.saveAction = saveAction;
        this._settingName = settingName;
        this._settingValue = currentValue;
        this.settings = settings;
        this.cfSettings = cfSettings;
        string[] textArray1 = ConfigSettingsUtility.GetSettingValues(settingName);
        this.options = textArray1;
        string text1 = ConfigSettingsUtility.GetSettingDescription(settingName);
        this.description = text1;
        TextMeshProUGUI textMeshProUgui1 = this.settingName;
        string text2 = ConfigSettingsUtility.SettingNameToReadable(settingName, cfSettings);
        if (textMeshProUgui1 != null)
        {
            goto L_180364a57;
        }
        L_180364a56:
        throw new NullReferenceException();
        L_180364a57:
        textMeshProUgui1.text = text2;
        this.OnSetting();
        this.ShowValue();
        if (this._settingName == "fps_limit")
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            FpsLimitSetting fpsLimitSetting1 = gameObject1.AddComponent<FpsLimitSetting>();
        }
        if (this._settingName != "inverted_horizontal_axis")
        {
            if (this._settingName != "inverted_vertical_axis")
            {
                return;
            }
        }
        GameObject gameObject2 = this.gameObject;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        InvertedSettingTroll invertedSettingTroll1 = gameObject2.AddComponent<InvertedSettingTroll>();
    }
    // RVA: 0x364230 VA: 0x180364230
    public void CheckVisibility()
    {
        if (this.hiddenSettings.Contains(this._settingName)) { this.gameObject.SetActive(false); return; }
        if (!this.advancedSettings.Contains(this._settingName)) return;
        this.gameObject.SetActive(SaveManager.__field_Instance.config.cfGameSettings.show_advanced_settings != 0);
    }
    // RVA: 0x3647A0 VA: 0x1803647A0
    public void OnLocaleChanged(Locale locale)
    {
        TextMeshProUGUI textMeshProUgui1 = this.settingName;
        string text1 = ConfigSettingsUtility.SettingNameToReadable(this._settingName, this.cfSettings);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        this.ShowValue();
    }
    // RVA: 0x3647A0 VA: 0x1803647A0
    public void RefreshLanguage()
    {
        TextMeshProUGUI textMeshProUgui1 = this.settingName;
        string text1 = ConfigSettingsUtility.SettingNameToReadable(this._settingName, this.cfSettings);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        this.ShowValue();
    }
    // RVA: 0x364C80 VA: 0x180364C80
    public void UpdateValue()
    {
        FieldInfo field = this.cfSettings.GetType().GetField(this._settingName);
        if (field == null) return;
        this._settingValue = field.GetValue(this.cfSettings);
        this.options = ConfigSettingsUtility.GetSettingValues(this._settingName);
        this.OnSetting();
        this.ShowValue();
    }
    public abstract void ControllerInputDir(int dir, float multiplier);
    // RVA: 0x363F10 VA: 0x180363F10
    public void SaveValue()
    {
        unsafe
        {
            if (this.saveAction == null)
            {
                throw new NullReferenceException();
            }
            IntPtr num1 = default;
            this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
            return;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public virtual void OnSetting()
    {
    }
    public abstract void ShowValue();
    // RVA: 0x364810 VA: 0x180364810
    public void OnMouseEnter()
    {
        this.mouseOver = true;
    }
    // RVA: 0x3643F0 VA: 0x1803643F0
    public void CustomPointerHandler()
    {
        if (this.rectTransform == null)
        {
            RectTransform rectTransform1 = this.rectTransform;
        }
        else
        {
            Rect rect1 = this.rectTransform.rect;
            RectTransform rectTransform2 = this.rectTransform;
            float real1 = rect1.height;
            float real2 = rect1.width;
            float real3 = rect1.yMin;
            float real4 = rect1.xMin;
            Vector3 vector31 = Input.mousePosition;
            if (rectTransform2 == null)
            {
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
            }
            else
            {
                float real16;
                float real8 = vector31.z;
                float real9 = vector31.z;
                float real10 = vector31.y;
                float real11 = vector31.x;
                float real12 = vector31.x;
                float real13 = vector31.y;
                vector31 = rectTransform2.InverseTransformPoint(new Vector3 { x = real11, y = real10, z = real9 });
                if ((vector31.x >= real4) != false)
                {
                    goto L_1803644ee;
                }
                float real14 = vector31.x;
                L_1803644ed:
                if (this.mouseOver)
                {
                    this.mouseOver = false;
                }
                goto L_1803644ef;
                L_1803644ee:
                if ((real2 + real4 > vector31.x) == false)
                {
                    real14 = vector31.x;
                    goto L_1803644ed;
                }
                if ((vector31.y >= real3) == false)
                {
                    real14 = vector31.y;
                    goto L_1803644ed;
                }
                bool flag3 = this.mouseOver;
                bool flag4 = (real1 + real3 > vector31.y) == true;
                if ((real1 + real3 > vector31.y) != true)
                {
                    float real15 = vector31.y;
                    if (flag3)
                    {
                        this.mouseOver = false;
                    }
                }
                else if (flag3)
                {
                    real16 = vector31.y;
                }
                else
                {
                    this.mouseOver = true;
                    real16 = vector31.y;
                }
                L_1803644ef:
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x364140 VA: 0x180364140
    public void CheckExtraScripts()
    {
        if (this._settingName != "fps_limit")
        {
            if (this._settingName != "inverted_horizontal_axis")
            {
                if (this._settingName != "inverted_vertical_axis")
                {
                    return;
                }
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.AddComponent<InvertedSettingTroll>(); return;
            }
        }
        else
        {
            GameObject gameObject2 = this.gameObject;
            if (gameObject2 != null)
            {
                FpsLimitSetting fpsLimitSetting1 = gameObject2.AddComponent<FpsLimitSetting>();
                if (this._settingName != "inverted_horizontal_axis")
                {
                    if (this._settingName != "inverted_vertical_axis")
                    {
                        return;
                    }
                }
                GameObject gameObject3 = this.gameObject;
                if (gameObject3 != null)
                {
                    gameObject3.AddComponent<InvertedSettingTroll>(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x364510 VA: 0x180364510
    public void Disable(string disableText)
    {
        object obj3;
        if (this.disabledOverlay == null)
        {
            obj3 = this.disabledOverlay;
        }
        else
        {
            this.disabledOverlay.SetActive(true);
            if (this.t_disabledText == null)
            {
                obj3 = this.t_disabledText;
            }
            else
            {
                this.t_disabledText.text = disableText;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x364560 VA: 0x180364560
    public void Enable()
    {
        if (this.disabledOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.disabledOverlay.SetActive(false); return;
    }
    // RVA: 0x364590 VA: 0x180364590
    public bool IsDisabled()
    {
        GameObject gameObject1 = this.disabledOverlay;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject1 == null)
        {
            return false;
        }
        if (this.disabledOverlay == null)
        {
            throw new NullReferenceException();
        }
        return this.disabledOverlay.activeSelf; /* tail */
    }
    // RVA: 0x364D60 VA: 0x180364D60
    public BetterSetting() : base()
    {
        HashSet<string> hashSet11 = new HashSet<string>();
        if (hashSet11 != null)
        {
            bool flag1 = hashSet11.Add("pege_mode");
            bool flag2 = hashSet11.Add("unlock_all");
            bool flag3 = hashSet11.Add("debug_enemy_scaling");
            bool flag4 = hashSet11.Add("quick_reset_time");
            this.hiddenSettings = hashSet11;
            HashSet<string> hashSet12 = new HashSet<string>();
            if (hashSet12 != null)
            {
                bool flag5 = hashSet12.Add("keyboard_jump_ignore_extra_jumps");
                bool flag6 = hashSet12.Add("space_navigation");
                bool flag7 = hashSet12.Add("show_hud");
                bool flag8 = hashSet12.Add("skip_chest_animation");
                bool flag9 = hashSet12.Add("skip_portal_animation");
                bool flag10 = hashSet12.Add("enable_silver_pots");
                bool flag11 = hashSet12.Add("show_item_feed");
                bool flag12 = hashSet12.Add("super_quick_resets");
                bool flag13 = hashSet12.Add("keyboard_hold_to_wallrun");
                bool flag14 = hashSet12.Add("xp_gold_hud");
                this.advancedSettings = hashSet12;
                {} return;
            }
        }
        throw new NullReferenceException();
    }
}
