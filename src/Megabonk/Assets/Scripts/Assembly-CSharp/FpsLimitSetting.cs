// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5118

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

using static __SharedBodyStubs;

public partial class FpsLimitSetting : MonoBehaviour
{
    [global::System.NonSerialized] public BetterSetting betterSetting; // 0x20
    // RVA: 0x3699E0 VA: 0x1803699E0
    public void Start()
    {
        BetterSetting betterSetting1 = (((Component)this)).GetComponent<BetterSetting>();
        this.betterSetting = betterSetting1;
        this.Refresh();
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
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged += action11; return;
    }
    // RVA: 0x369450 VA: 0x180369450
    public void OnDestroy()
    {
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
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged -= action11; return;
    }
    // RVA: 0x3695F0 VA: 0x1803695F0
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if (settingName == "vsync")
        {
            this.Refresh();
        }
    }
    // RVA: 0x3695E0 VA: 0x1803695E0
    public void OnLocaleChanged(Locale locale)
    {
        this.Refresh(); return;
    }
    // RVA: 0x369650 VA: 0x180369650
    public void Refresh()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if ((SaveManager.__field_Instance).config == null)
            {
                return;
            }
            SaveManager saveManager3 = SaveManager.__field_Instance;
            if (saveManager3 != null)
            {
                object obj6;
                if (saveManager3.config == null)
                {
                    obj6 = saveManager3.config;
                }
                else
                {
                    CFVideoSettings cfVideoSettings1 = saveManager3.config.cfVideoSettings;
                    if (cfVideoSettings1 == null)
                    {
                        obj6 = saveManager3.config;
                    }
                    else
                    {
                        object obj17;
                        int num1 = saveManager3.config.cfVideoSettings.vsync;
                        if (num1 != 0)
                        {
                            BetterSetting betterSetting1 = this.betterSetting;
                            string[] textArray1 = new string[5];
                            LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Other", "REQUIRES");
                            if (localizedString1 != null)
                            {
                                string text1 = localizedString1.GetLocalizedString();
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
                                    LocalizedString localizedString2 = LocalizationUtility.GetLocalizedStringReference("SettingsVideo", "vsync");
                                    if (localizedString2 != null)
                                    {
                                        string text2 = localizedString2.GetLocalizedString();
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
                                        LocalizedString localizedString3 = LocalizationUtility.GetLocalizedStringReference("SettingEnums", "Off");
                                        if (localizedString3 != null)
                                        {
                                            string text3 = localizedString3.GetLocalizedString();
                                            if (unchecked((uint)(textArray1.Length)) <= 4)
                                            {
                                                throw new IndexOutOfRangeException();
                                            }
                                            textArray1[0x4] = text3;
                                            string text4 = string.Concat(textArray1);
                                            if (betterSetting1 != null)
                                            {
                                                betterSetting1.Disable(text4); return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (this.betterSetting == null)
                        {
                            obj6 = saveManager3.config;
                            obj17 = this.betterSetting;
                        }
                        else
                        {
                            GameObject gameObject1 = this.betterSetting.disabledOverlay;
                            if (gameObject1 == null)
                            {
                                obj6 = saveManager3.config;
                                obj17 = this.betterSetting;
                            }
                            else
                            {
                                BetterSetting betterSetting2 = this.betterSetting;
                                gameObject1.SetActive(false);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public FpsLimitSetting() : base()
    {
        {} return;
    }
}
