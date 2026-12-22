using System.Collections;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5152

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ResolutionWindow : Window
{
    public GameObject resolutionButtonPrefab; // 0x50
    [global::System.NonSerialized] public List<MyButtonResolution> resolutionButtons; // 0x58
    // RVA: 0x371B80 VA: 0x180371B80
    public void OnEnable()
    {
        this.Refresh();
        if (this.resolutionButtons == null)
        {
            throw new NullReferenceException();
        }
        MyButtonResolution myButtonResolution1 = this.resolutionButtons[0];
        this.savedBtn = myButtonResolution1;
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.WindowOpened(this); return;
    }
    // RVA: 0x371C20 VA: 0x180371C20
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
    // RVA: 0x372040 VA: 0x180372040
    public ResolutionWindow() : base()
    {
        List<MyButtonResolution> list11 = new List<MyButtonResolution>();
        this.resolutionButtons = list11;
    }
}
