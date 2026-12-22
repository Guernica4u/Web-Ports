using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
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
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5132

using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InputSettingNew : BetterSetting
{
    public MyGlyphDisplay[] glyphContainers; // 0xa8
    public MyButtonSetting b_settingButton; // 0xb0
    [global::System.NonSerialized] public Controller currentController; // 0xb8
    [global::System.NonSerialized] public bool isController; // 0xc0
    [global::System.NonSerialized] public int actionId; // 0xc4
    [global::System.NonSerialized] public bool isInitialized; // 0xc8
    public static int selectedIndex; // static @0x0
    public static Dictionary<InputSettingNew.InputKey, int> elementToGlyphPosition; // static @0x8
    [global::System.NonSerialized] public InputSettingNew.Hostage hostage; // 0xd0
    [global::System.NonSerialized] public ActionElementMap aemKeyboard; // 0xd8
    [global::System.NonSerialized] public ActionElementMap aemMouse; // 0xe0
    [global::System.NonSerialized] public ActionElementMap aemController; // 0xe8
    public static Action A_MappingUpdated; // static @0x10
    // RVA: 0x369E50 VA: 0x180369E50
    public void Awake()
    {
        MyButtonSetting myButtonSetting1;
        base.Awake();
        if (this.b_settingButton == null)
        {
            myButtonSetting1 = this.b_settingButton;
        }
        else
        {
            MyButtonSetting myButtonSetting2 = this.b_settingButton;
            Action action1 = myButtonSetting2.A_StartHover;
            Action action2 = new Action(this.StartHover);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                myButtonSetting2.A_StartHover = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                myButtonSetting2.A_StartHover = null;
            }
            if (this.b_settingButton == null)
            {
                myButtonSetting1 = this.b_settingButton;
            }
            else
            {
                MyButtonSetting myButtonSetting3 = this.b_settingButton;
                Action action4 = myButtonSetting3.A_StopHover;
                Action action5 = new Action(this.StopHover);
                Delegate delegate2 = Delegate.Combine(action4, action5);
                if (delegate2 != null)
                {
                    Action action6 = delegate2 as Action;
                    if (action6 == null)
                    {
                        throw new InvalidCastException();
                    }
                    myButtonSetting3.A_StopHover = action6;
                    Action action7 = delegate2 as Action;
                    if (action7 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    myButtonSetting3.A_StopHover = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                Action<Controller> action11 = MyInputManager.A_SetCurrentController;
                Action<Controller> action12 = new Action<Controller>(this.RefreshController);
                Delegate delegate3 = Delegate.Combine(action11, action12);
                if (delegate3 != null)
                {
                    Action<Controller> action13 = delegate3 as Action<Controller>;
                    if (action13 == null)
                    {
                        throw new InvalidCastException();
                    }
                    MyInputManager.A_SetCurrentController = action13;
                    Action<Controller> action14 = delegate3 as Action<Controller>;
                    if (action14 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    MyInputManager.A_SetCurrentController = null;
                }
                Action action8 = Settings.A_ResetRewiredControls;
                Action action9 = new Action(this.OnControlsReset);
                Delegate delegate4 = Delegate.Combine(action8, action9);
                if (delegate4 != null)
                {
                    Action action10 = delegate4 as Action;
                    if (action10 == null)
                    {
                        throw new InvalidCastException();
                    }
                    Settings.A_ResetRewiredControls = action10;
                    Action action15 = delegate4 as Action;
                    if (action15 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    Settings.A_ResetRewiredControls = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
                Action action16 = InputSettingNew.A_MappingUpdated;
                Action action17 = new Action(this.OnMappingUpdated);
                Delegate delegate5 = Delegate.Combine(action16, action17);
                if (delegate5 != null)
                {
                    Action action18 = delegate5 as Action;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                    InputSettingNew.A_MappingUpdated = action18;
                    Action action19 = delegate5 as Action;
                    if (action19 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    InputSettingNew.A_MappingUpdated = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36B730 VA: 0x18036B730
    public void OnDestroy()
    {
        MyButtonSetting myButtonSetting1;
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
        if (this.b_settingButton == null)
        {
            myButtonSetting1 = this.b_settingButton;
        }
        else
        {
            Action action1 = this.b_settingButton.A_StartHover;
            MyButtonSetting myButtonSetting2 = this.b_settingButton;
            Action action2 = new Action(this.StartHover);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                myButtonSetting2.A_StartHover = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                myButtonSetting2.A_StartHover = null;
            }
            if (this.b_settingButton == null)
            {
                myButtonSetting1 = this.b_settingButton;
            }
            else
            {
                Action action4 = this.b_settingButton.A_StopHover;
                MyButtonSetting myButtonSetting3 = this.b_settingButton;
                Action action5 = new Action(this.StopHover);
                Delegate delegate3 = Delegate.Combine(action4, action5);
                if (delegate3 != null)
                {
                    Action action6 = delegate3 as Action;
                    if (action6 == null)
                    {
                        throw new InvalidCastException();
                    }
                    myButtonSetting3.A_StopHover = action6;
                    Action action7 = delegate3 as Action;
                    if (action7 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    myButtonSetting3.A_StopHover = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                Action<Controller> action12 = MyInputManager.A_SetCurrentController;
                Action<Controller> action13 = new Action<Controller>(this.RefreshController);
                Delegate delegate4 = Delegate.Remove(action12, action13);
                if (delegate4 != null)
                {
                    Action<Controller> action14 = delegate4 as Action<Controller>;
                    if (action14 == null)
                    {
                        throw new InvalidCastException();
                    }
                    MyInputManager.A_SetCurrentController = action14;
                    Action<Controller> action15 = delegate4 as Action<Controller>;
                    if (action15 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    MyInputManager.A_SetCurrentController = null;
                }
                Action action8 = Settings.A_ResetRewiredControls;
                Action action9 = new Action(this.OnControlsReset);
                Delegate delegate5 = Delegate.Remove(action8, action9);
                if (delegate5 != null)
                {
                    Action action10 = delegate5 as Action;
                    if (action10 == null)
                    {
                        throw new InvalidCastException();
                    }
                    Settings.A_ResetRewiredControls = action10;
                    Action action16 = delegate5 as Action;
                    if (action16 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    Settings.A_ResetRewiredControls = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
                Action action17 = InputSettingNew.A_MappingUpdated;
                Action action18 = new Action(this.OnMappingUpdated);
                Delegate delegate6 = Delegate.Remove(action17, action18);
                if (delegate6 != null)
                {
                    Action action19 = delegate6 as Action;
                    if (action19 == null)
                    {
                        throw new InvalidCastException();
                    }
                    InputSettingNew.A_MappingUpdated = action19;
                    Action action20 = delegate6 as Action;
                    if (action20 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    InputSettingNew.A_MappingUpdated = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36BE70 VA: 0x18036BE70
    public void OnMappingUpdated()
    {
        this.ShowValue();
    }
    // RVA: 0x36BD70 VA: 0x18036BD70
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        Controller controller1 = MyInputManager.__field_currentController;
        if (controller1 != this.currentController)
        {
            this.currentController = controller1;
            this.ShowValue();
        }
        this.CheckController(); return;
    }
    // RVA: 0x36A340 VA: 0x18036A340
    public void CheckController() { if (this.isController) this.disabledOverlay.SetActive(true); }
    // RVA: 0x36CBA0 VA: 0x18036CBA0
    public void StartHover()
    {
        MyGlyphDisplay[] myGlyphDisplayArray1 = this.glyphContainers;
        RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
        if (myGlyphDisplayArray1 != null)
        {
            if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(InputSettingNew.selectedIndex)))))) >= unchecked((uint)(myGlyphDisplayArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            MyGlyphDisplay myGlyphDisplay1 = myGlyphDisplayArray1[unchecked((long)(int)(InputSettingNew.selectedIndex))];
            if (myGlyphDisplay1 != null)
            {
                if (myGlyphDisplay1.hoverOverlay == null)
                {
                    var obj3 = myGlyphDisplay1.hoverOverlay;
                }
                else
                {
                    myGlyphDisplay1.hoverOverlay.SetActive(true); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36CCE0 VA: 0x18036CCE0
    public void StopHover()
    {
        MyGlyphDisplay[] myGlyphDisplayArray1 = this.glyphContainers;
        RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
        if (myGlyphDisplayArray1 != null)
        {
            if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(InputSettingNew.selectedIndex)))))) >= unchecked((uint)(myGlyphDisplayArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            MyGlyphDisplay myGlyphDisplay1 = myGlyphDisplayArray1[unchecked((long)(int)(InputSettingNew.selectedIndex))];
            if (myGlyphDisplay1 != null)
            {
                if (myGlyphDisplay1.hoverOverlay == null)
                {
                    var obj3 = myGlyphDisplay1.hoverOverlay;
                }
                else
                {
                    myGlyphDisplay1.hoverOverlay.SetActive(false); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36A430 VA: 0x18036A430 Slot: 5
    public override void ControllerInputDir(int dir, float multiplier)
    {
        RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
        if (this.glyphContainers == null)
        {
            var obj3 = this.glyphContainers;
        }
        else
        {
            int num1;
            object obj5;
            if (dir < 0)
            {
                var obj4 = this.glyphContainers;
                num1 = ((dir < 0) ? 0 : dir);
            }
            else
            {
                int num2 = this.glyphContainers.Length;
                num1 = dir > num2 - 1 ? num2 - 1 : ((dir < 0) ? 0 : dir);
            }
            long num3 = unchecked((long)(int)(InputSettingNew.selectedIndex));
            InputSettingNew.selectedIndex = num1;
            if (unchecked((int)(num3)) == InputSettingNew.selectedIndex)
            {
                return;
            }
            if (this.glyphContainers == null)
            {
                obj5 = this.glyphContainers;
            }
            else
            {
                if (unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(this.glyphContainers.Length)))
                {
                    var obj6 = this.glyphContainers;
                    throw new IndexOutOfRangeException();
                }
                MyGlyphDisplay myGlyphDisplay1 = this.glyphContainers[num3];
                if (myGlyphDisplay1 == null)
                {
                    obj5 = this.glyphContainers;
                }
                else if (myGlyphDisplay1.hoverOverlay == null)
                {
                    obj5 = myGlyphDisplay1.hoverOverlay;
                }
                else
                {
                    myGlyphDisplay1.hoverOverlay.SetActive(false);
                    MyGlyphDisplay[] myGlyphDisplayArray1 = this.glyphContainers;
                    if (myGlyphDisplayArray1 != null)
                    {
                        long num4 = unchecked((long)(int)(InputSettingNew.selectedIndex));
                        if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(myGlyphDisplayArray1.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        MyGlyphDisplay myGlyphDisplay2 = myGlyphDisplayArray1[num4];
                        if (myGlyphDisplay2 != null)
                        {
                            if (myGlyphDisplay2.hoverOverlay == null)
                            {
                                obj5 = myGlyphDisplay2.hoverOverlay;
                            }
                            else
                            {
                                myGlyphDisplay2.hoverOverlay.SetActive(true);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36B250 VA: 0x18036B250
    public ControllerMap GetControllerMap()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.PlayerHelper playerHelper1 = ReInput.players;
        if (playerHelper1 != null)
        {
            Player player1 = playerHelper1.GetPlayer(0);
            if (player1 != null)
            {
                object obj3;
                if (player1.controllers == null)
                {
                    obj3 = player1.controllers;
                }
                else if (player1.controllers.maps == null)
                {
                    obj3 = player1.controllers;
                    Player.ControllerHelper.MapHelper mapHelper1 = player1.controllers.maps;
                }
                else
                {
                    ControllerMap controllerMap1 = player1.controllers.maps.GetMap(this.currentController, "Default", "Default");
                    return controllerMap1;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36B300 VA: 0x18036B300
    public ControllerMap GetKeyboardMap()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.PlayerHelper playerHelper1 = ReInput.players;
        if (playerHelper1 != null)
        {
            Player player1 = playerHelper1.GetPlayer(0);
            if (player1 != null)
            {
                object obj3;
                if (player1.controllers == null)
                {
                    obj3 = player1.controllers;
                }
                else if (player1.controllers.maps == null)
                {
                    obj3 = player1.controllers;
                    Player.ControllerHelper.MapHelper mapHelper1 = player1.controllers.maps;
                }
                else
                {
                    ControllerMap controllerMap1 = player1.controllers.maps.GetMap(ControllerType.Keyboard, 0, "Default", "Default");
                    return controllerMap1;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36B3A0 VA: 0x18036B3A0
    public ControllerMap GetMouseMap()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.PlayerHelper playerHelper1 = ReInput.players;
        if (playerHelper1 != null)
        {
            Player player1 = playerHelper1.GetPlayer(0);
            if (player1 != null)
            {
                object obj3;
                if (player1.controllers == null)
                {
                    obj3 = player1.controllers;
                }
                else if (player1.controllers.maps == null)
                {
                    obj3 = player1.controllers;
                    Player.ControllerHelper.MapHelper mapHelper1 = player1.controllers.maps;
                }
                else
                {
                    ControllerMap controllerMap1 = player1.controllers.maps.GetMap(ControllerType.Mouse, 0, "Default", "Default");
                    return controllerMap1;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36CC30 VA: 0x18036CC30
    public void StartListening() { }
    // RVA: 0x36A570 VA: 0x18036A570
    public void ForceListen(int index) { }
    // RVA: 0x36A660 VA: 0x18036A660
    public List<InputMapper.Context> GetContextController() => new List<InputMapper.Context>();
    // RVA: 0x36AAD0 VA: 0x18036AAD0
    public List<InputMapper.Context> GetContextKeyboardAndMouse() => new List<InputMapper.Context>();
    // RVA: 0x36CE50 VA: 0x18036CE50
    public void TryInit() { this.isInitialized = true; this.isController = this._settingName != null && this._settingName.Contains("controller"); }
    // RVA: 0x36C410 VA: 0x18036C410 Slot: 7
    public override void ShowValue()
    {
        this.TryInit();
        this.CheckController();
        string[] keys = this.WebKeys();
        for (int i = 0; i < this.glyphContainers.Length; i++)
        {
            this.glyphContainers[i].Set(null);
            if (i >= keys.Length) continue;
            this.glyphContainers[i].t_text.enabled = true;
            this.glyphContainers[i].t_text.text = keys[i];
        }
    }
    // RVA: 0x36BEE0 VA: 0x18036BEE0
    public void ShowMapBindings(IList<ControllerMap> maps) { }
    // RVA: 0x36B4A0 VA: 0x18036B4A0
    public bool IsElementMapFilteredOut(ActionElementMap actionElementMap)
    {
        if (this._settingName != "keyboard_move_forward")
        {
            if (this._settingName != "keyboard_move_right")
            {
                if (this._settingName != "keyboard_move_backward")
                {
                    if (this._settingName != "keyboard_move_left")
                    {
                        return false;
                    }
                }
                if (actionElementMap != null)
                {
                    return actionElementMap.axisContribution != Pole.Negative;
                }
            }
            else if (actionElementMap != null)
            {
                if (actionElementMap.axisContribution != Pole.Positive)
                {
                    return true;
                }
                return false;
            }
        }
        else if (actionElementMap != null)
        {
            if (actionElementMap.axisContribution != Pole.Positive)
            {
                return true;
            }
            return false;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36B590 VA: 0x18036B590
    public void ModifyContext(InputMapper.Context context)
    {
        if (this._settingName != "keyboard_move_forward")
        {
            if (this._settingName != "keyboard_move_right")
            {
                if (this._settingName != "keyboard_move_backward")
                {
                    if (this._settingName != "keyboard_move_left")
                    {
                        string text1 = this._settingName;
                        return;
                    }
                }
                if (context != null)
                {
                    string text2 = this._settingName;
                    context.actionRange = AxisRange.Negative;
                    return;
                }
            }
            else if (context != null)
            {
                context.actionRange = AxisRange.Positive; return;
            }
        }
        else if (context != null)
        {
            context.actionRange = AxisRange.Positive; return;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36A3D0 VA: 0x18036A3D0
    public void ClearGlyphs()
    {
        if (this.glyphContainers != null)
        {
            goto L_18036a429;
        }
        MyGlyphDisplay[] myGlyphDisplayArray1 = this.glyphContainers;
        L_18036a428:
        throw new NullReferenceException();
        L_18036a429:
        int num1 = 0;
        MyGlyphDisplay[] myGlyphDisplayArray2 = this.glyphContainers;
        while (!(num1 >= myGlyphDisplayArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(myGlyphDisplayArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            MyGlyphDisplay myGlyphDisplay1 = myGlyphDisplayArray2[unchecked((long)(int)(num1))];
            if (myGlyphDisplay1 == null)
            {
                throw new NullReferenceException();
            }
            myGlyphDisplay1.Set(null);
            num1 += 1;
        }
        return;
        L_18036a422:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x36BE90 VA: 0x18036BE90
    public void RefreshController(Controller c)
    {
        if (c == this.currentController)
        {
            return;
        }
        this.currentController = c;
        this.ShowValue();
    }
    // RVA: 0x36B690 VA: 0x18036B690
    public void OnControlsReset()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
        Dictionary<InputSettingNew.InputKey, int> dictionary21 = InputSettingNew.elementToGlyphPosition;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21.Clear();
        InputSettingNew.selectedIndex = 0;
        this.ShowValue();
    }
    // RVA: 0x36D170 VA: 0x18036D170
    public void UpdateMapping(bool result, ActionElementMap newActionElementMap) { }
    // RVA: 0x36D100 VA: 0x18036D100
    public void TryRemoveInputKey(ActionElementMap aem) { }
    // RVA: 0x36D010 VA: 0x18036D010
    public void TryRemoveInputKey(InputSettingNew.InputKey key) { elementToGlyphPosition.Remove(key); }
    // RVA: 0x36CD70 VA: 0x18036CD70
    public void TryAddInputKey(ActionElementMap aem, int index) { }
    // RVA: 0x36B440 VA: 0x18036B440
    public InputSettingNew.InputKey GetNewInputKey(ActionElementMap aem) => default;
    // RVA: 0x36BE30 VA: 0x18036BE30
    public void OnInputMapped(InputMapper.InputMappedEventData obj)
    {
        if (obj != null)
        {
            if (obj.actionElementMap == null)
            {
                var obj1 = obj.actionElementMap;
            }
            else
            {
                int num1 = this.actionId;
                if (obj.actionElementMap.actionId != num1)
                {
                    return;
                }
                this.ShowValue();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x363F50 VA: 0x180363F50
    public InputSettingNew() : base()
    {
    }
    // RVA: 0x36D390 VA: 0x18036D390
    static InputSettingNew()
    {
        InputSettingNew.selectedIndex = 0;
        Dictionary<InputSettingNew.InputKey, int> dictionary21 = new Dictionary<InputSettingNew.InputKey, int>();
        InputSettingNew.elementToGlyphPosition = dictionary21;
    }

    public partial class Hostage
    {
        public ActionElementMap actionElementMap; // 0x10
        public Controller controller; // 0x18
        public int elementIdentifierId; // 0x20
        // RVA: 0x369BA0 VA: 0x180369BA0
        public Hostage(ActionElementMap actionElementMap) : base() { this.actionElementMap = actionElementMap; }
    }

    public partial struct InputKey : IEquatable<InputSettingNew.InputKey>
    {
        public int elementId; // 0x10
        public ControllerType controllerType; // 0x14
        public int controllerId; // 0x18
        // RVA: 0x369CA0 VA: 0x180369CA0 Slot: 4
        public bool Equals(InputSettingNew.InputKey other)
        {
            object obj1;
            if (this.elementId != other.elementId)
            {
                obj1 = other.elementId;
                return false;
            }
            if (unchecked((int)(this.controllerType)) != unchecked((int)(other.controllerType)))
            {
                obj1 = other.controllerType;
                return false;
            }
            return other.controllerId == this.controllerId;
        }
        // RVA: 0x369C10 VA: 0x180369C10 Slot: 0
        public override bool Equals(object obj) => obj is InputSettingNew.InputKey k && this.Equals(k);
        // RVA: 0x369CC0 VA: 0x180369CC0 Slot: 2
        public override unsafe int GetHashCode() => (this.elementId * 397 ^ (int)this.controllerType) * 397 ^ this.controllerId;
    }
}
