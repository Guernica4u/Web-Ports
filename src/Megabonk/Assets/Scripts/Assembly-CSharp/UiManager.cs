using System.Collections;
using TMPro;
using Assets.Scripts.Saves___Serialization.SaveFiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5024

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Debug;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class UiManager : MonoBehaviour
{
    public DeathScreen deathScreen; // 0x20
    public ScoreUi scoreUi; // 0x28
    public EncounterWindows encounterWindows; // 0x30
    public MapTitle mapTile; // 0x38
    public PauseUi pause; // 0x40
    public ShrineLogs shrineLogs; // 0x48
    public ObjectiveArrow objectiveArrow; // 0x50
    public AlertUi alertUi; // 0x58
    public ServerFeed feed; // 0x60
    public ObjectiveUi objective; // 0x68
    public ColorFilterUI colorFilterUi; // 0x70
    public GameObject hud; // 0x78
    public CinematicBars cinematicBars; // 0x80
    [global::System.NonSerialized] public bool inited; // 0x88
    public static UiManager Instance; // static @0x0
    public CanvasGroup hudGroup; // 0x90
    // RVA: 0x55E460 VA: 0x18055E460
    public void Awake()
    {
        this.TryInit(); return;
    }
    // RVA: 0x55E970 VA: 0x18055E970
    public void Start()
    {
        this.RefreshHud();
        UiUtility.RebuildUi(this.transform);
        this.Hd_ReapplyHudVisibility();
        this.StartCoroutine(this.Hd_HudRecovery());
    }
    // RVA: 0x55E9A0 VA: 0x18055E9A0
    public void TryInit()
    {
        if (this.inited)
        {
            return;
        }
        this.inited = true;
        UiManager uiManager1 = UiManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (uiManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            UiManager.Instance = this;
            if (this.hud == null)
            {
                throw new NullReferenceException();
            }
            this.hud.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.IsFirstStage())
            {
                RuntimeHelpers.RunClassConstructor(typeof(ShrineLogs).TypeHandle);
                List<StatModifier> list11 = new List<StatModifier>();
                ShrineLogs.backLog = list11;
                List<StatModifier> list12 = new List<StatModifier>();
                ShrineLogs.shownLog = list12;
            }
            Action action1 = SpawnPlayerPortal.A_PortalOpen;
            Action action2 = new Action(this.OnPortalOpen);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SpawnPlayerPortal.A_PortalOpen = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SpawnPlayerPortal.A_PortalOpen = null;
            }
            Action action4 = SpawnPlayerPortal.A_PortalClosed;
            Action action5 = new Action(this.OnPortalClose);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                SpawnPlayerPortal.A_PortalClosed = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SpawnPlayerPortal.A_PortalClosed = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate3 = Delegate.Combine(action31, action32);
            if (delegate3 != null)
            {
                Action<string, object, object> action33 = delegate3 as Action<string, object, object>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action33;
                Action<string, object, object> action34 = delegate3 as Action<string, object, object>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
            return;
        }
    }
    // RVA: 0x55EEE0 VA: 0x18055EEE0
    public void Update()
    {
        object obj4;
        DebugConsole debugConsole1 = DebugConsole.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (debugConsole1 != null)
        {
            goto L_18055ef82;
        }
        L_18055ef81:
        if (this.pause == null)
        {
            obj4 = this.pause;
        }
        else
        {
            GameObject gameObject1 = this.pause.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                    if (!(MyInputManager.GetButtonDown(MyInputManager.UIAbort)))
                    {
                        return;
                    }
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                    if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                        if (!(MyInputManager.GetButtonDown(MyInputManager.UIAbort)))
                        {
                            return;
                        }
                    }
                }
                if (this.pause == null)
                {
                    obj4 = this.pause;
                }
                else
                {
                    this.pause.Toggle();
                    return;
                }
            }
        }
        throw new NullReferenceException();
        L_18055ef82:
        DebugConsole debugConsole2 = DebugConsole.Instance;
        if (debugConsole2 != null)
        {
            if (debugConsole2.IsActive())
            {
                return;
            }
            goto L_18055ef81;
        }
        L_18055ef83:
        throw new NullReferenceException();
    }
    // RVA: 0x55E820 VA: 0x18055E820
    public void RefreshHud()
    {
        object obj2;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            return;
        }
        if (saveManager1.config == null)
        {
            obj2 = saveManager1.config;
            return;
        }
        if (saveManager1.config.cfGameSettings == null)
        {
            obj2 = saveManager1.config;
            return;
        }
        CanvasGroup obj4;
        if (1 != 0)
        {
            ConfigSaveFile configSaveFile1 = saveManager1.config;
            obj4 = this.hudGroup;
        }
        else
        {
            CanvasGroup canvasGroup1 = this.hudGroup;
            obj4 = canvasGroup1;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if (saveManager2.config == null)
            {
                var obj7 = saveManager2.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    float real1 = saveManager2.config.cfGameSettings.show_hud != 1 ? 0f : 1.0f;
                    if (obj4 != null)
                    {
                        obj4.alpha = real1; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55E470 VA: 0x18055E470
    public void OnDestroy()
    {
        Action action1 = SpawnPlayerPortal.A_PortalOpen;
        Action action2 = new Action(this.OnPortalOpen);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalOpen = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalOpen = null;
        }
        Action action4 = SpawnPlayerPortal.A_PortalClosed;
        Action action5 = new Action(this.OnPortalClose);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalClosed = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalClosed = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate3 = Delegate.Remove(action31, action32);
        if (delegate3 != null)
        {
            Action<string, object, object> action33 = delegate3 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate3 as Action<string, object, object>;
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
    // RVA: 0x55E7C0 VA: 0x18055E7C0
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if ((settingName) == ("show_hud"))
        {
            this.RefreshHud();
        }
    }
    // RVA: 0x55E790 VA: 0x18055E790
    public void OnPortalOpen()
    {
        if (this.hud == null)
        {
            throw new NullReferenceException();
        }
        this.hud.SetActive(false); return;
    }
    // RVA: 0x491D30 VA: 0x180491D30
    public void OnPortalClose()
    {
        if (this.hud == null)
        {
            throw new NullReferenceException();
        }
        this.hud.SetActive(true); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UiManager() : base()
    {
        {} return;
    }
}
