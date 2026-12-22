// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5005

using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PauseUi : MonoBehaviour
{
    public GameObject main; // 0x20
    public GameObject options; // 0x28
    public GameObject map; // 0x30
    [global::System.NonSerialized] public GameObject current; // 0x38
    public Window mainWindow; // 0x40
    public Window mapWindow; // 0x48
    public UpgradeInventoryUI inventory; // 0x50
    [global::System.NonSerialized] public bool wasGamePaused; // 0x58
    // RVA: 0x556820 VA: 0x180556820
    public void Awake()
    {
        this.GoToWindow(this.main); return;
    }
    // RVA: 0x5570B0 VA: 0x1805570B0
    public void Update()
    {
        object obj2;
        object obj3;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_18055720d;
        }
        L_18055720c:
        throw new NullReferenceException();
        L_18055720d:
        if (!(gameObject1.activeInHierarchy))
        {
            return;
        }
        if (this.main == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.main.activeSelf))
        {
            if (this.map == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.map.activeSelf))
            {
                return;
            }
        }
        if (AlwaysUi.Instance == null)
        {
            throw new NullReferenceException();
        }
        DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
        if (dynamicWindows1 == null)
        {
            throw new NullReferenceException();
        }
        if (dynamicWindows1.HasWindows())
        {
            return;
        }
        if (PlayerInput.IsConsoleOpen())
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (MyInputManager.GetButtonDown(MyInputManager.MapOverlay))
        {
            this.GoToWindow(this.map);
        }
        if (!(MyInputManager.GetButtonUp(MyInputManager.MapOverlay)))
        {
            return;
        }
        this.GoToWindow(this.main); return;
    }
    // RVA: 0x556CE0 VA: 0x180556CE0
    public void Pause()
    {
        object obj4;
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameManager1 == null)
        {
            return;
        }
        if (GameManager.Instance == null)
        {
            obj4 = GameManager.Instance;
        }
        else
        {
            object obj5;
            if (GameManager.Instance.cutscene)
            {
                obj5 = GameManager.Instance;
                return;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (gameObject1.activeInHierarchy)
                {
                    return;
                }
                if (GameManager.Instance == null)
                {
                    obj4 = GameManager.Instance;
                }
                else
                {
                    if (!GameManager.Instance.isPlaying)
                    {
                        obj5 = GameManager.Instance;
                        return;
                    }
                    if (UiManager.Instance == null)
                    {
                        obj4 = UiManager.Instance;
                    }
                    else
                    {
                        EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                        if (encounterWindows1 == null)
                        {
                            obj4 = UiManager.Instance;
                        }
                        else
                        {
                            if (encounterWindows1.HasEncounter())
                            {
                                return;
                            }
                            GameObject gameObject2 = this.gameObject;
                            if (gameObject2 != null)
                            {
                                if (gameObject2.activeInHierarchy)
                                {
                                    return;
                                }
                                GameObject gameObject3 = this.gameObject;
                                if (gameObject3 != null)
                                {
                                    object obj10;
                                    gameObject3.SetActive(true);
                                    if (this.inventory == null)
                                    {
                                        obj10 = this.inventory;
                                    }
                                    else
                                    {
                                        this.inventory.Refresh();
                                        if (this.inventory == null)
                                        {
                                            obj10 = this.inventory;
                                        }
                                        else
                                        {
                                            Transform transform1 = this.inventory.transform;
                                            if (transform1 != null)
                                            {
                                                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                                                UiUtility.RebuildUi(transform2);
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
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351150 VA: 0x180351150
    public void Resume()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x556830 VA: 0x180556830
    public bool CanPause()
    {
        object obj4;
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameManager1 == null)
        {
            return false;
        }
        if (GameManager.Instance == null)
        {
            obj4 = GameManager.Instance;
        }
        else
        {
            object obj5;
            if (GameManager.Instance.cutscene)
            {
                obj5 = GameManager.Instance;
                return false;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (gameObject1.activeInHierarchy)
                {
                    return false;
                }
                if (GameManager.Instance == null)
                {
                    obj4 = GameManager.Instance;
                }
                else
                {
                    if (!GameManager.Instance.isPlaying)
                    {
                        obj5 = GameManager.Instance;
                        return false;
                    }
                    if (UiManager.Instance == null)
                    {
                        obj4 = UiManager.Instance;
                    }
                    else
                    {
                        EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                        if (encounterWindows1 == null)
                        {
                            obj4 = UiManager.Instance;
                        }
                        else
                        {
                            if (encounterWindows1.HasEncounter())
                            {
                                return false;
                            }
                            return true;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x556960 VA: 0x180556960
    public void Exit()
    {
        if (AlwaysUi.Instance == null)
        {
            var obj9 = AlwaysUi.Instance;
        }
        else
        {
            Action action1;
            DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
            string text1 = LocalizationUtility.GetLocalizedString("Main Menu", "MENU_BUTTON_EXIT_GAME");
            string text2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "EXIT_RUN");
            RuntimeHelpers.RunClassConstructor(typeof(PauseUi.__c).TypeHandle);
            if (PauseUi.__c.__9__12_0 != null)
            {
                action1 = PauseUi.__c.__9__12_0;
            }
            else
            {
                PauseUi.__c obj16 = PauseUi.__c.__9;
                Action action2 = new Action(obj16._Exit_b__12_0);
                PauseUi.__c.__9__12_0 = action2;
                action1 = action2;
            }
            if (dynamicWindows1 != null)
            {
                dynamicWindows1.NewWindowPrompt(text1, text2, action1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x556820 VA: 0x180556820
    public void GoToMain()
    {
        this.GoToWindow(this.main); return;
    }
    // RVA: 0x556B30 VA: 0x180556B30
    public void GoToOptions()
    {
        this.GoToWindow(this.options); return;
    }
    // RVA: 0x556B20 VA: 0x180556B20
    public void GoToMap()
    {
        this.GoToWindow(this.map); return;
    }
    // RVA: 0x556B40 VA: 0x180556B40
    public void GoToWindow(GameObject window)
    {
        GameObject gameObject1 = this.current;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            this.current = window;
            if (this.current != null)
            {
                this.current.SetActive(true); return;
            }
        }
        else if (this.current == null)
        {
        }
        else
        {
            this.current.SetActive(false);
            this.current = window;
            if (this.current != null)
            {
                this.current.SetActive(true); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x556E90 VA: 0x180556E90
    public void Restart()
    {
        if (AlwaysUi.Instance == null)
        {
            var obj9 = AlwaysUi.Instance;
        }
        else
        {
            Action action1;
            DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
            string text1 = LocalizationUtility.GetLocalizedString("Game_PauseUi", "RESTART");
            string text2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "RESTART");
            RuntimeHelpers.RunClassConstructor(typeof(PauseUi.__c).TypeHandle);
            if (PauseUi.__c.__9__17_0 != null)
            {
                action1 = PauseUi.__c.__9__17_0;
            }
            else
            {
                PauseUi.__c obj16 = PauseUi.__c.__9;
                Action action2 = new Action(obj16._Restart_b__17_0);
                PauseUi.__c.__9__17_0 = action2;
                action1 = action2;
            }
            if (dynamicWindows1 != null)
            {
                dynamicWindows1.NewWindowPrompt(text1, text2, action1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x557050 VA: 0x180557050
    public void Toggle()
    {
        if (this.main == null)
        {
            GameObject gameObject1 = this.main;
        }
        else
        {
            GameObject gameObject2 = this.main.gameObject;
            if (gameObject2 != null)
            {
                if (gameObject2.activeInHierarchy)
                {
                    GameObject gameObject3 = this.gameObject;
                    if (gameObject3 != null)
                    {
                        gameObject3.SetActive(false); return;
                    }
                }
                else
                {
                    this.Pause(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x556C20 VA: 0x180556C20
    public void OnDisable()
    {
        if (this.wasGamePaused)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        MyTime.Unpause(); return;
    }
    // RVA: 0x556C80 VA: 0x180556C80
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        bool flag1 = MyTime.paused;
        this.wasGamePaused = flag1;
        MyTime.Pause(); return;
    }
    // RVA: 0x556BF0 VA: 0x180556BF0
    public bool IsPaused()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        return gameObject1.activeInHierarchy; /* tail */
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PauseUi() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static PauseUi.__c __9; // static @0x0
        public static Action __9__12_0; // static @0x8
        public static Action __9__17_0; // static @0x10
        // RVA: 0x55E3F0 VA: 0x18055E3F0
        static __c()
        {
            PauseUi.__c obj1 = new PauseUi.__c();
            PauseUi.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x55E2C0 VA: 0x18055E2C0
        public void _Exit_b__12_0()
        {
            if (TransitionUI.Instance == null)
            {
                throw new NullReferenceException();
            }
            TransitionUI.Instance.LoadMenu(); return;
        }
        // RVA: 0x55E310 VA: 0x18055E310
        public void _Restart_b__17_0()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapController.RestartRun(); return;
        }
    }
}
