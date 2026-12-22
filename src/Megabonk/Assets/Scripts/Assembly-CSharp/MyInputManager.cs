using System.Collections;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4751

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Rewired;
using Rewired.Integration.UnityUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyInputManager : MonoBehaviour
{
    public UserDataStore_FileCustom userDataStore; // 0x20
    public RewiredStandaloneInputModule rewiredEventSystem; // 0x28
    public static Controller __field_currentController; // static @0x0
    public static Player player; // static @0x8
    public static bool isSpaceNavigationActive; // static @0x10
    public static bool isHorizontalNavigationDuringChestActive; // static @0x11
    public static Action<Controller> A_SetCurrentController; // static @0x18
    public static string Jump; // static @0x20
    public static string JumpBhop; // static @0x28
    public static string Slide; // static @0x30
    public static string Aim; // static @0x38
    public static string Interact; // static @0x40
    public static string QuickReset; // static @0x48
    public static string MapOverlay; // static @0x50
    public static string Wallrun; // static @0x58
    public static string MoveHorizontal; // static @0x60
    public static string MoveVertical; // static @0x68
    public static string LookHorizontal; // static @0x70
    public static string LookVertical; // static @0x78
    public static string UIHorizontal; // static @0x80
    public static string UIVertical; // static @0x88
    public static string UISubmit; // static @0x90
    public static string UICancel; // static @0x98
    public static string UIAbort; // static @0xa0
    public static string UIShoulderLeft; // static @0xa8
    public static string UIShoulderRight; // static @0xb0
    public static double mouseLastActiveTime; // static @0xb8
    [global::System.NonSerialized] public bool isVerticalEnabled; // 0x30
    [global::System.NonSerialized] public float vertUiInputDeadzoneEnter; // 0x34
    [global::System.NonSerialized] public float vertUiInputDeadzoneExit; // 0x38
    [global::System.NonSerialized] public float stoppedInputAtTime; // 0x3c
    [global::System.NonSerialized] public float resumeInputDelay; // 0x40
    public static Controller currentController
    {
        // RVA: 0x4D6B30 VA: 0x1804D6B30
        get
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            return MyInputManager.__field_currentController;
        }
        // RVA: 0x4D6B80 VA: 0x1804D6B80
        set
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            MyInputManager.__field_currentController = value;
        }
    }
    // RVA: 0x4D4460 VA: 0x1804D4460
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        Player player1 = MyInputManager.GetPlayer();
        MyInputManager.player = player1;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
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
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate2 = Delegate.Combine(action31, action32);
        if (delegate2 != null)
        {
            Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        Action<Window> action11 = WindowManager.A_WindowOpened;
        Action<Window> action12 = new Action<Window>(this.OnWindowOpened);
        Delegate delegate3 = Delegate.Combine(action11, action12);
        if (delegate3 != null)
        {
            Action<Window> action13 = delegate3 as Action<Window>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WindowManager.A_WindowOpened = action13;
            Action<Window> action14 = delegate3 as Action<Window>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WindowManager.A_WindowOpened = null;
        }
    }
    // RVA: 0x4D5320 VA: 0x1804D5320
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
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
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate2 = Delegate.Remove(action31, action32);
        if (delegate2 != null)
        {
            Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        Action<Window> action11 = WindowManager.A_WindowOpened;
        Action<Window> action12 = new Action<Window>(this.OnWindowOpened);
        Delegate delegate3 = Delegate.Remove(action11, action12);
        if (delegate3 != null)
        {
            Action<Window> action13 = delegate3 as Action<Window>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WindowManager.A_WindowOpened = action13;
            Action<Window> action14 = delegate3 as Action<Window>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WindowManager.A_WindowOpened = null;
        }
    }
    // RVA: 0x4D56A0 VA: 0x1804D56A0
    public void OnSavesLoaded()
    {
        UserDataStore_FileCustom userDataStoreFileCustom1;
        if (this.userDataStore == null)
        {
            userDataStoreFileCustom1 = this.userDataStore;
        }
        else
        {
            this.userDataStore.UpdatePath();
            if (this.userDataStore == null)
            {
                userDataStoreFileCustom1 = this.userDataStore;
            }
            else
            {
                this.userDataStore.Load();
                RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                MyInputManager.RefreshSpaceNavigation(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D6320 VA: 0x1804D6320
    public void Update()
    {
        this.CheckCurrentController();
        this.WindowUpdate();
        Vector3 vector31 = Input.mousePositionDelta;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real2, y = real3, z = real4 };
        float real7 = vector32.magnitude;
        if ((real7 > 2.0f) == false)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.TimeHelper timeHelper1 = ReInput.time;
        if (timeHelper1 == null)
        {
            throw new NullReferenceException();
        }
        double real8 = timeHelper1.unscaledTime;
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        MyInputManager.mouseLastActiveTime = real8;
    }
    // RVA: 0x4D5230 VA: 0x1804D5230
    public static bool IsUsingController() => false;
    // RVA: 0x4D48F0 VA: 0x1804D48F0
    public void CheckCurrentController() { }
    // RVA: 0x4D4EE0 VA: 0x1804D4EE0
    public static Rewired.Player GetPlayer() => null;
    // RVA: 0x4D4E70 VA: 0x1804D4E70
    public static Rewired.Controller GetLastActiveController() => null;
    // RVA: 0x4D4DE0 VA: 0x1804D4DE0
    public static bool GetButton(string action) => WebPort.WebInput.Get(action);
    // RVA: 0x4D4CC0 VA: 0x1804D4CC0
    public static bool GetButtonDown(string action) => WebPort.WebInput.Down(action);
    // RVA: 0x4D4D50 VA: 0x1804D4D50
    public static bool GetButtonUp(string action) => WebPort.WebInput.Up(action);
    // RVA: 0x4D4C30 VA: 0x1804D4C30
    public static float GetAxis(string action) => WebPort.WebInput.Axis(action);
    // RVA: 0x4D6180 VA: 0x1804D6180
    public void SetController(Controller c) { }
    // RVA: 0x4D5D20 VA: 0x1804D5D20
    public static void RefreshSpaceNavigation() { }
    // RVA: 0x4D58B0 VA: 0x1804D58B0
    public static void RefreshHorizontalNavigationForChests(bool isChestWindowOpen) { }
    // RVA: 0x4D5080 VA: 0x1804D5080
    public static bool IsActionBound(string action) => WebPort.WebInput.IsBound(action);
    // RVA: 0x4D5720 VA: 0x1804D5720
    public void OnSettingUpdated(string settingName, object o1, object o2)
    {
        if (settingName != "space_navigation")
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        MyInputManager.RefreshSpaceNavigation(); return;
    }
    // RVA: 0x4D5790 VA: 0x1804D5790
    public void OnWindowOpened(Window window)
    {
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!((bool)((UnityEngine.Object)(gameManager1))))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        float real1 = MyInputManager.GetAxis(MyInputManager.UIVertical);
        if (!(this.isVerticalEnabled))
        {
            return;
        }
        float real2 = global::WebPort.Raw.Abs(real1);
        if (((real2) > (this.vertUiInputDeadzoneEnter)) == false)
        {
            return;
        }
        this.isVerticalEnabled = false;
        if (this.rewiredEventSystem == null)
        {
            throw new NullReferenceException();
        }
        this.rewiredEventSystem.verticalAxis = string.Empty;
        float real3 = Time.time;
        this.stoppedInputAtTime = real3;
    }
    // RVA: 0x4D6410 VA: 0x1804D6410
    public void WindowUpdate()
    {
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (gameManager1 == null);
        bool flag2 = this.isVerticalEnabled;
        if (!(flag1))
        {
            goto L_1804d653f;
        }
        if (!(flag2))
        {
            goto L_1804d6541;
        }
        return;
        L_1804d6541:
        L_1804d653e:
        this.isVerticalEnabled = true;
        RewiredStandaloneInputModule rewiredStandaloneInputModule1 = this.rewiredEventSystem;
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (rewiredStandaloneInputModule1 == null)
        {
            throw new NullReferenceException();
        }
        rewiredStandaloneInputModule1.verticalAxis = MyInputManager.UIVertical;
        return;
        goto L_1804d6540;
        L_1804d653f:
        if (flag2)
        {
            return;
        }
        float real1 = Time.time;
        float real2 = this.resumeInputDelay + this.stoppedInputAtTime;
        if ((real1 >= real2) != true)
        {
            RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
            if (!(WindowManager.HasOpenWindow()))
            {
                goto L_1804d653e;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            float real3 = MyInputManager.GetAxis(MyInputManager.UIVertical);
            if (this.isVerticalEnabled)
            {
                return;
            }
            float real4 = global::WebPort.Raw.Abs(real3);
            float real5 = this.vertUiInputDeadzoneExit;
            if (((real5) > (real4)) == false)
            {
                return;
            }
        }
        goto L_1804d653e;
        L_1804d6540: ;
    }
    // RVA: 0x4D4830 VA: 0x1804D4830
    public void ChangeVerticalUI(bool active)
    {
        this.isVerticalEnabled = active;
        if (this.rewiredEventSystem != null) this.rewiredEventSystem.verticalAxis = active ? UIVertical : string.Empty;
        if (!active) this.stoppedInputAtTime = Time.time;
    }
    // RVA: 0x4D6B10 VA: 0x1804D6B10
    public MyInputManager() : base()
    {
        this.vertUiInputDeadzoneEnter = 0.2f;
        this.vertUiInputDeadzoneExit = 0.2f;
        this.resumeInputDelay = 4.0f;
        {} return;
    }
    // RVA: 0x4D65A0 VA: 0x1804D65A0
    static MyInputManager()
    {
        MyInputManager.isSpaceNavigationActive = true;
        MyInputManager.isHorizontalNavigationDuringChestActive = false;
        MyInputManager.Jump = "Jump";
        MyInputManager.JumpBhop = "Jump Bhop";
        MyInputManager.Slide = "Slide";
        MyInputManager.Aim = "Aim";
        MyInputManager.Interact = "Interact";
        MyInputManager.QuickReset = "QuickReset";
        MyInputManager.MapOverlay = "MapOverlay";
        MyInputManager.Wallrun = "Wallrun";
        MyInputManager.MoveHorizontal = "Move Horizontal";
        MyInputManager.MoveVertical = "Move Vertical";
        MyInputManager.LookHorizontal = "Look Horizontal";
        MyInputManager.LookVertical = "Look Vertical";
        MyInputManager.UIHorizontal = "UIHorizontal";
        MyInputManager.UIVertical = "UIVertical";
        MyInputManager.UISubmit = "UISubmit";
        MyInputManager.UICancel = "UICancel";
        MyInputManager.UIAbort = "UIAbort";
        MyInputManager.UIShoulderLeft = "UIShoulderLeft";
        MyInputManager.UIShoulderRight = "UIShoulderRight";
    }
}
