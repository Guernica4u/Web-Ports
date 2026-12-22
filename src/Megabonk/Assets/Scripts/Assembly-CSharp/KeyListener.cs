using System.Collections;
using System.Linq;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5121

using Assets.Scripts.UI.Localization;
using Rewired;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class KeyListener : MonoBehaviour
{
    public InputSettingNew currentlyChanging; // 0x20
    public TextMeshProUGUI alertText; // 0x28
    public TextMeshProUGUI t_countdown; // 0x30
    public RawImage overlay; // 0x38
    [global::System.NonSerialized] public bool __field_justClosed; // 0x40
    [global::System.NonSerialized] public float readyForKeyTime; // 0x44
    [global::System.NonSerialized] public List<InputMapper.Context> contexts; // 0x48
    public GameObject window; // 0x50
    [global::System.NonSerialized] public bool result; // 0x58
    [global::System.NonSerialized] public float timeout; // 0x5c
    public static KeyListener Instance; // static @0x0
    [global::System.NonSerialized] public List<InputMapper> mappers; // 0x60
    [global::System.NonSerialized] public bool __field_isListening; // 0x68
    [global::System.NonSerialized] public EventSystem eventSystem; // 0x70
    [global::System.NonSerialized] public GameObject focusedObject; // 0x78
    [global::System.NonSerialized] public bool hasSet; // 0x80
    public static Action A_MapChanged; // static @0x8
    public static bool hasChangedKey; // static @0x10
    public bool justClosed
    {
        // RVA: 0x3653E0 VA: 0x1803653E0
        get
        {
            return this.__field_justClosed;
        }
        // RVA: 0x36FC20 VA: 0x18036FC20
        set
        {
            this.__field_justClosed = value;
        }
    }
    public bool isListening
    {
        // RVA: 0x36FC00 VA: 0x18036FC00
        get
        {
            return this.__field_isListening;
        }
        // RVA: 0x36FC10 VA: 0x18036FC10
        set
        {
            this.__field_isListening = value;
        }
    }
    // RVA: 0x36E910 VA: 0x18036E910
    public void Awake()
    {
        KeyListener keyListener1 = KeyListener.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if ((bool)((UnityEngine.Object)(keyListener1)))
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            KeyListener.Instance = this;
            if (this.window == null)
            {
                throw new NullReferenceException();
            }
            this.window.SetActive(false);
            KeyListener.hasChangedKey = false;
            return;
        }
    }
    // RVA: 0x36F380 VA: 0x18036F380
    public void StartListening(InputSettingNew listener, List<InputMapper.Context> contexts)
    {
        unsafe
        {
            object obj7;
            if (this.overlay == null)
            {
                obj7 = this.overlay;
            }
            else
            {
                bool flag1 = this.overlay.enabled;
                if (flag1)
                {
                    return;
                }
                if (this.__field_justClosed != flag1)
                {
                    return;
                }
                if (this.window == null)
                {
                    obj7 = this.window;
                }
                else
                {
                    this.window.SetActive(true);
                    this.contexts = contexts;
                    Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                    if (listener != null)
                    {
                        if (listener.settingName == null)
                        {
                            obj7 = listener.settingName;
                        }
                        else
                        {
                            string text1 = listener.settingName.text;
                            string text2 = string.Concat("</size>\n", text1);
                            if (dictionary21 != null)
                            {
                                dictionary21.Add("action", text2);
                                TextMeshProUGUI textMeshProUgui1 = this.alertText;
                                LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("SettingsUi", "INPUT_LISTENER");
                                object[] objectArray1 = new object[1];
                                if (objectArray1 != null)
                                {
                                    var obj14 = dictionary21;
                                    if (obj14 == null)
                                    {
                                        throw new System.ArrayTypeMismatchException();
                                    }
                                    if (unchecked((uint)(objectArray1.Length)) <= 0)
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    objectArray1[0x0] = dictionary21;
                                    if (localizedString1 != null)
                                    {
                                        string text3 = localizedString1.GetLocalizedString(objectArray1);
                                        string text4 = string.Concat("<size=70%>", text3);
                                        if (textMeshProUgui1 != null)
                                        {
                                            textMeshProUgui1.text = text4;
                                            this.result = false;
                                            this.currentlyChanging = listener;
                                            if (this.overlay == null)
                                            {
                                                obj7 = this.overlay;
                                            }
                                            else
                                            {
                                                this.overlay.enabled = true;
                                                this.hasSet = false;
                                                float real1 = Time.time;
                                                this.__field_isListening = false;
                                                this.timeout = 5.0f;
                                                this.readyForKeyTime = real1 + 0.2f;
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
            throw new NullReferenceException();
        }
    }
    // RVA: 0x36EA10 VA: 0x18036EA10
    public bool CanChange()
    {
        float real1 = Time.time;
        if ((this.readyForKeyTime > real1) == true)
        {
            return false;
        }
        bool flag1 = this.hasSet;
        return !flag1;
    }
    // RVA: 0x36EE70 VA: 0x18036EE70
    public void OnInputMapped(InputMapper.InputMappedEventData mapEvent)
    {
        unsafe
        {
            this.result = true;
            if (mapEvent == null)
            {
                throw new NullReferenceException();
            }
            this.CloseListener(mapEvent.actionElementMap);
            Action action1 = KeyListener.A_MapChanged;
            if (action1 != null)
            {
                action1.Invoke();
            }
            return;
        }
    }
    // RVA: 0x36F930 VA: 0x18036F930
    public void StopMappers()
    {
        if (this.mappers == null)
        {
            throw new NullReferenceException();
        }
        List<InputMapper>.Enumerator list11 = this.mappers.GetEnumerator();
        List<InputMapper>.Enumerator list12 = list11;
        long num1 = 0;
        object obj4 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.Stop();
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
        return;
        L_18036fa1a:
        throw new NullReferenceException();
    }
    // RVA: 0x36EEF0 VA: 0x18036EEF0
    public bool OnIsElementAllowed(ControllerPollingInfo info) => true;
    // RVA: 0x36FA30 VA: 0x18036FA30
    public void Update() { }
    // RVA: 0x36F620 VA: 0x18036F620
    public void StartMappers() { this.__field_isListening = true; }
    // RVA: 0x36EC60 VA: 0x18036EC60
    public void OnDestroy()
    {
        if (this.mappers == null)
        {
            throw new NullReferenceException();
        }
        List<InputMapper>.Enumerator list11 = this.mappers.GetEnumerator();
        List<InputMapper>.Enumerator list12 = list11;
        long num1 = 0;
        object obj4 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                Action<InputMapper.InputMappedEventData> action11 = new Action<InputMapper.InputMappedEventData>(this.OnInputMapped);
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.InputMappedEvent -= action11;
                InputMapper.Options options1 = list12.Current.options;
                if (options1 == null)
                {
                    throw new NullReferenceException();
                }
                Predicate<ControllerPollingInfo> predicate11 = options1.isElementAllowedCallback;
                Predicate<ControllerPollingInfo> predicate12 = new Predicate<ControllerPollingInfo>(this.OnIsElementAllowed);
                Delegate delegate1 = Delegate.Remove(predicate11, predicate12);
                if (delegate1 == null)
                {
                    Predicate<ControllerPollingInfo> predicate13 = ((global::System.Predicate<global::Rewired.ControllerPollingInfo>)(delegate1));
                    options1.isElementAllowedCallback = predicate13;
                }
                else
                {
                    Predicate<ControllerPollingInfo> predicate14 = delegate1 as Predicate<ControllerPollingInfo>;
                    if (predicate14 == null)
                    {
                        throw new InvalidCastException();
                    }
                    Predicate<ControllerPollingInfo> predicate13 = predicate14;
                    options1.isElementAllowedCallback = predicate14;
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
        L_18036ee48:
        throw new InvalidCastException();
        L_18036ee53:
        throw new NullReferenceException();
        L_18036ee58:
        throw new NullReferenceException();
    }
    // RVA: 0x36EA50 VA: 0x18036EA50
    public void CloseListener(ActionElementMap newActionElementMap)
    {
        if (this.hasSet)
        {
            return;
        }
        if (this.__field_justClosed)
        {
            return;
        }
        if (this.window != null)
        {
            goto L_18036ebf3;
        }
        var obj3 = this.window;
        L_18036ebf2:
        throw new NullReferenceException();
        L_18036ebf3:
        if (!(this.window.activeInHierarchy))
        {
            return;
        }
        InputSettingNew inputSettingNew1 = this.currentlyChanging;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (inputSettingNew1 == null)
        {
            return;
        }
        if (this.currentlyChanging == null)
        {
            throw new NullReferenceException();
        }
        bool flag3 = this.result;
        this.currentlyChanging.UpdateMapping(flag3, newActionElementMap);
        this.StopMappers();
        if (this.result)
        {
            object obj7;
            if (AudioManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            RandomSfx randomSfx1 = AudioManager.Instance.uiInputSet;
            if (randomSfx1 == null)
            {
                throw new NullReferenceException();
            }
            randomSfx1.Play(0f, 1.0f);
            if (this.result)
            {
                KeyListener.hasChangedKey = true;
            }
        }
        this.hasSet = true;
        this.currentlyChanging = null;
        this.__field_justClosed = true;
        this.Invoke("Close", 0.1f);
        this.Invoke("Cooldown", 0.25f);
    }
    // RVA: 0x36EC00 VA: 0x18036EC00
    public void Close()
    {
        object obj1;
        if (this.window == null)
        {
            obj1 = this.window;
        }
        else
        {
            this.window.SetActive(false);
            if (this.overlay == null)
            {
                obj1 = this.overlay;
            }
            else
            {
                this.overlay.enabled = false;
                this.__field_isListening = false;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36EC40 VA: 0x18036EC40
    public void Cooldown()
    {
        this.__field_justClosed = false;
    }
    // RVA: 0x36EC50 VA: 0x18036EC50
    public bool IsListening()
    {
        bool flag1 = this.__field_isListening;
        bool flag2;
        if (flag1)
        {
            flag2 = true;
        }
        else
        {
            bool flag3 = this.__field_justClosed;
            flag2 = flag3;
        }
        return flag2;
    }
    // RVA: 0x36FB80 VA: 0x18036FB80
    public KeyListener() : base()
    {
        List<InputMapper> list11 = new List<InputMapper>();
        this.mappers = list11;
        this.hasSet = true;
        {} return;
    }
}
