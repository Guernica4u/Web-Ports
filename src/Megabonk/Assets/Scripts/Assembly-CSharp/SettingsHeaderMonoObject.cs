using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Rewired;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5135

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class SettingsHeaderMonoObject : MonoBehaviour
{
    [global::System.NonSerialized] public SettingHeader settingHeader; // 0x20
    // RVA: 0x3734A0 VA: 0x1803734A0
    public void Set(SettingHeader settingHeader)
    {
        this.settingHeader = settingHeader;
    }
    // RVA: 0x3734B0 VA: 0x1803734B0
    public void Start()
    {
        this.CheckVisibility(); return;
    }
    // RVA: 0x373030 VA: 0x180373030
    public void Awake()
    {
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
    // RVA: 0x3732F0 VA: 0x1803732F0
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
    }
    // RVA: 0x373440 VA: 0x180373440
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if ((settingName) == ("show_advanced_settings"))
        {
            this.CheckVisibility();
        }
    }
    // RVA: 0x373180 VA: 0x180373180
    public void CheckVisibility()
    {
        if (this.settingHeader == null || this.settingHeader.header != "ADVANCED") return;
        this.gameObject.SetActive(SaveManager.__field_Instance.config.cfGameSettings.show_advanced_settings != 0);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SettingsHeaderMonoObject() : base()
    {
        {} return;
    }
}
