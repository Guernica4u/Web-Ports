using System.Collections;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5151

using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class LanguageWindow : Window
{
    public GameObject languageButtonPrefab; // 0x50
    public SelectionGroupToggleSingle selectionGroup; // 0x58
    [global::System.NonSerialized] public List<SelectionGroupToggleSingleButton> buttons; // 0x60
    // RVA: 0x36FC30 VA: 0x18036FC30
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
        Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButton> action13 = delegate1 as Action<MyButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ButtonManager.A_ButtonHover = action13;
            Action<MyButton> action14 = delegate1 as Action<MyButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ButtonManager.A_ButtonHover = null;
        }
        if (this.selectionGroup == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action15 = this.selectionGroup.A_ButtonSelected;
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.selectionGroup;
        Action<SelectionGroupToggleSingleButton> action16 = new Action<SelectionGroupToggleSingleButton>(this.OnLanguageSelected);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<SelectionGroupToggleSingleButton> action17 = delegate2 as Action<SelectionGroupToggleSingleButton>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action17;
            Action<SelectionGroupToggleSingleButton> action18 = delegate2 as Action<SelectionGroupToggleSingleButton>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x370920 VA: 0x180370920
    public void Start()
    {
        unsafe
        {
            this.FindAllButtonsInWindow();
            Transform transform1 = this.transform;
            UiUtility.RebuildUi(transform1);
            Action action1 = Window.A_WindowOpenedFirstTime;
            if (action1 != null)
            {
                action1.Invoke();
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj7;
                if (saveManager1.config == null)
                {
                    obj7 = saveManager1.config;
                }
                else
                {
                    object obj9;
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 == null)
                    {
                        obj7 = saveManager1.config;
                    }
                    else if (this.selectionGroup == null)
                    {
                        obj7 = saveManager1.config;
                        obj9 = this.selectionGroup;
                    }
                    else
                    {
                        int num1 = cfGameSettings1.language;
                        this.selectionGroup.ForceSelect(num1);
                        if (this.selectionGroup == null)
                        {
                            obj9 = this.selectionGroup;
                        }
                        else
                        {
                            SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = this.selectionGroup.GetButton(num1);
                            this.startBtn = selectionGroupToggleSingleButton1;
                            MyButton myButton1 = this.startBtn;
                            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                            ButtonManager.ForceHoverButton(myButton1); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x36FE60 VA: 0x18036FE60
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
        Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButton> action13 = delegate1 as Action<MyButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ButtonManager.A_ButtonHover = action13;
            Action<MyButton> action14 = delegate1 as Action<MyButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ButtonManager.A_ButtonHover = null;
        }
        if (this.selectionGroup == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action15 = this.selectionGroup.A_ButtonSelected;
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.selectionGroup;
        Action<SelectionGroupToggleSingleButton> action16 = new Action<SelectionGroupToggleSingleButton>(this.OnLanguageSelected);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<SelectionGroupToggleSingleButton> action17 = delegate2 as Action<SelectionGroupToggleSingleButton>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action17;
            Action<SelectionGroupToggleSingleButton> action18 = delegate2 as Action<SelectionGroupToggleSingleButton>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x370090 VA: 0x180370090
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.WindowOpened(this);
        this.Refresh(); return;
    }
    // RVA: 0x3702C0 VA: 0x1803702C0
    public void Refresh()
    {
        if (this.buttons == null)
            this.buttons = new List<SelectionGroupToggleSingleButton> { this.languageButtonPrefab.GetComponent<SelectionGroupToggleSingleButton>() };
        foreach (SelectionGroupToggleSingleButton b in this.buttons) b.gameObject.SetActive(false);
        List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
        for (int i = 0; i < locales.Count; i++)
        {
            if (i >= this.buttons.Count)
            {
                this.buttons.Add(UnityEngine.Object.Instantiate<GameObject>(this.languageButtonPrefab, this.languageButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButton>());
                Button added = this.buttons[i].GetButton(), prev = this.buttons[i - 1].GetButton();
                Navigation nav = added.navigation;
                nav.selectOnUp = prev;
                nav.selectOnDown = null;
                added.navigation = nav;
                nav = prev.navigation;
                nav.selectOnDown = added;
                prev.navigation = nav;
            }
            this.buttons[i].gameObject.SetActive(true);
            this.buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = LocalizationUtility.GetLanguageName(locales[i]);
        }
    }
    // RVA: 0x3700F0 VA: 0x1803700F0
    public void OnLanguageSelected(SelectionGroupToggleSingleButton btn)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
        Type type1 = Type.GetTypeFromHandle(typeof(CFGameSettings).TypeHandle);
        if (type1 == null)
        {
            var obj6 = typeof(CFGameSettings).TypeHandle;
        }
        else
        {
            FieldInfo fieldInfo1 = type1.GetField("language");
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            if (fieldInfo1 != null)
            {
                CurrentSettings currentSettings1 = CurrentSettings.Instance;
                string text1 = fieldInfo1.Name;
                if (btn != null)
                {
                    Transform transform1 = btn.transform;
                    if (transform1 != null)
                    {
                        int num1 = transform1.GetSiblingIndex();
                        object obj11 = (object)(num1);
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        SaveManager saveManager1 = SaveManager.__field_Instance;
                        if (saveManager1 != null)
                        {
                            ConfigSaveFile configSaveFile1;
                            if (saveManager1.config == null)
                            {
                                configSaveFile1 = saveManager1.config;
                            }
                            else if (currentSettings1 == null)
                            {
                                configSaveFile1 = saveManager1.config;
                            }
                            else
                            {
                                currentSettings1.BetterUpdateCfSettings(text1, obj11, saveManager1.config.cfGameSettings);
                                this.startBtn = btn;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x370A90 VA: 0x180370A90
    public LanguageWindow() : base()
    {
    }
}
