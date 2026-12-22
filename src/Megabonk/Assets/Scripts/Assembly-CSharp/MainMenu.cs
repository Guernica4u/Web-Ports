using UnityEngine.UI;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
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
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5084

using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MainMenu : MonoBehaviour
{
    public static Action A_MenuOpened; // static @0x0
    public MenuCamera menuCamera; // 0x20
    public GameObject btnUnlocks; // 0x28
    public GameObject btnQuests; // 0x30
    public GameObject btnShop; // 0x38
    public GameObject leaderboards; // 0x40
    public GameObject quickQuests; // 0x48
    public MyButton btnPlay; // 0x50
    [global::System.NonSerialized] public bool isAnimating; // 0x58
    public GameObject blockRaycastOverlay; // 0x60
    public GameObject newButtonParticles; // 0x68
    public MapSelectionUi mapSelectionUi; // 0x70
    public GameObject tabMenu; // 0x78
    public GameObject tabCharacters; // 0x80
    public GameObject tabMaps; // 0x88
    public GameObject tabShop; // 0x90
    public GameObject tabUnlocks; // 0x98
    public GameObject tabLogs; // 0xa0
    public GameObject settings; // 0xa8
    public GameObject credits; // 0xb0
    public GameObject quests; // 0xb8
    public GameObject leaderboardsFull; // 0xc0
    [global::System.NonSerialized] public GameObject currentTab; // 0xc8
    // RVA: 0x56E210 VA: 0x18056E210
    public void Awake()
    {
        this.currentTab = this.tabMenu;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        MyTime.Unpause();
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.RefreshButtons);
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
    }
    // RVA: 0x56E9D0 VA: 0x18056E9D0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.RefreshButtons);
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
    }
    // RVA: 0x56F390 VA: 0x18056F390
    public void Start()
    {
        unsafe
        {
            object obj1;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            if (!SaveManager.loaded)
            {
                this.RefreshButtons();
                if (this.mapSelectionUi == null)
                {
                    obj1 = this.mapSelectionUi;
                }
                else
                {
                    this.mapSelectionUi.Init();
                    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                    SteamLeaderboardsManagerNew.MenuOpened();
                    RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                    MyInputManager.RefreshHorizontalNavigationForChests(false);
                    if (MainMenu.A_MenuOpened == null)
                    {
                        return;
                    }
                    MainMenu.A_MenuOpened.Invoke();
                    return;
                }
            }
            else
            {
                if (false)
                {

                }
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    saveManager1.SaveProgression();
                    SaveManager saveManager2 = SaveManager.__field_Instance;
                    if (saveManager2 != null)
                    {
                        saveManager2.SaveStats();
                        this.RefreshButtons();
                        if (this.mapSelectionUi == null)
                        {
                            obj1 = this.mapSelectionUi;
                        }
                        else
                        {
                            this.mapSelectionUi.Init();
                            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                            SteamLeaderboardsManagerNew.MenuOpened();
                            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                            MyInputManager.RefreshHorizontalNavigationForChests(false);
                            if (MainMenu.A_MenuOpened == null)
                            {
                                return;
                            }
                            MainMenu.A_MenuOpened.Invoke();
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x56EB10 VA: 0x18056EB10
    public void RefreshButtons()
    {
        if (!SaveManager.loaded || SaveManager.__field_Instance == null) return;
        var save = SaveManager.__field_Instance;
        if (save.progression == null || save.config == null) return;
        var fresh = new List<GameObject>();
        var meta = save.progression.menuMeta; var prefs = save.config.preferences;
        if (ShowButton(this.btnUnlocks, meta.HasMenuUnlocks()) && !(prefs.hasShownUnlocks)) { prefs.hasShownUnlocks = true; fresh.Add(this.btnUnlocks); }
        if (ShowButton(this.btnQuests, meta.HasMenuQuests()) && !(prefs.hasShownQuests)) { prefs.hasShownQuests = true; fresh.Add(this.btnQuests); }
        if (ShowButton(this.btnShop, meta.HasMenuShop()) && !(prefs.hasShownShop)) { prefs.hasShownShop = true; fresh.Add(this.btnShop); }
        if (ShowButton(this.leaderboards, meta.HasLeaderboards()) && !(prefs.hasShownLeaderboards)) { prefs.hasShownLeaderboards = true; fresh.Add(this.leaderboards); }
        if (ShowButton(this.quickQuests, meta.HasQuickQuests()) && !(prefs.hasShownQuickQuests)) { prefs.hasShownQuickQuests = true; fresh.Add(this.quickQuests); }
        if (fresh.Count > 0 && !this.isAnimating) this.StartCoroutine(this.AnimateNewButtons(fresh));
    }
    // RVA: 0x56E180 VA: 0x18056E180
    public IEnumerator AnimateNewButtons(List<GameObject> objects)
    {
        ButtonManager.enabled = false;
        this.blockRaycastOverlay.SetActive(true);
        this.isAnimating = true;
        foreach (GameObject o in objects) { o.SetActive(true); o.transform.localScale = Vector3.zero; }
        UiUtility.RebuildUi(this.transform);
        yield return new WaitForSecondsRealtime(1f);
        foreach (GameObject o in objects)
        {
            o.SetActive(true);
            GameObject particles = UnityEngine.Object.Instantiate<GameObject>(this.newButtonParticles, this.newButtonParticles.transform.parent);
            particles.transform.position = o.transform.position;
            particles.SetActive(true);
            particles.AddComponent<DestroyObject>().time = 0.8f;
            AudioManager.Instance.PlayNewMenuButton();
            const float scaleTime = 0.25f;
            for (float timer = 0f; timer < scaleTime;)
            {
                timer += Time.deltaTime;
                o.transform.localScale = Vector3.one * Easing.InOutQuad(Mathf.Clamp01(timer / scaleTime));
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.6f);
        }
        ButtonManager.enabled = true;
        this.blockRaycastOverlay.SetActive(false);
        this.isAnimating = false;
        ButtonManager.ForceHoverButton(this.btnPlay);
    }
    // RVA: 0x56E790 VA: 0x18056E790
    public void GoToMenu()
    {
        if (this.tabMenu == null)
        {
            GameObject gameObject1 = this.tabMenu;
        }
        else
        {
            GameObject gameObject2 = this.tabMenu;
            this.tabMenu.SetActive(true);
            if (this.currentTab == null)
            {
                GameObject gameObject3 = this.currentTab;
            }
            else
            {
                this.currentTab.SetActive(false);
            }
            this.currentTab = gameObject2;
            if (this.menuCamera == null)
            {
                var obj6 = this.menuCamera;
            }
            else
            {
                this.menuCamera.GoToMain();
                this.RefreshButtons(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56E550 VA: 0x18056E550
    public void GoToCharacterSelection()
    {
        if (this.tabCharacters == null)
        {
            GameObject gameObject1 = this.tabCharacters;
        }
        else
        {
            GameObject gameObject2 = this.tabCharacters;
            this.tabCharacters.SetActive(true);
            if (this.currentTab == null)
            {
                GameObject gameObject3 = this.currentTab;
            }
            else
            {
                this.currentTab.SetActive(false);
            }
            this.currentTab = gameObject2;
            if (this.menuCamera == null)
            {
                var obj6 = this.menuCamera;
            }
            else
            {
                this.menuCamera.GoToCharacters(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56E720 VA: 0x18056E720
    public void GoToMapSelection()
    {
        if (this.tabMaps == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.tabMaps;
        this.tabMaps.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E8F0 VA: 0x18056E8F0
    public void GoToShop()
    {
        if (this.tabShop == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.tabShop;
        this.tabShop.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E5D0 VA: 0x18056E5D0
    public void GoToCredits()
    {
        if (this.credits == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.credits;
        this.credits.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E960 VA: 0x18056E960
    public void GoToUnlocks()
    {
        if (this.tabUnlocks == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.tabUnlocks;
        this.tabUnlocks.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E810 VA: 0x18056E810
    public void GoToQuests()
    {
        if (this.quests == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.quests;
        this.quests.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E6B0 VA: 0x18056E6B0
    public void GoToLogs()
    {
        if (this.tabLogs == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.tabLogs;
        this.tabLogs.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E880 VA: 0x18056E880
    public void GoToSettings()
    {
        if (this.settings == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.settings;
        this.settings.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56E640 VA: 0x18056E640
    public void GoToLeaderboards()
    {
        if (this.leaderboardsFull == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.leaderboardsFull;
        this.leaderboardsFull.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject2 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = gameObject1;
    }
    // RVA: 0x56F330 VA: 0x18056F330
    public void SetWindow(GameObject tabWindow)
    {
        if (tabWindow == null)
        {
            throw new NullReferenceException();
        }
        tabWindow.SetActive(true);
        if (this.currentTab == null)
        {
            GameObject gameObject1 = this.currentTab;
        }
        else
        {
            this.currentTab.SetActive(false);
        }
        this.currentTab = tabWindow;
    }
    // RVA: 0x56E390 VA: 0x18056E390
    public void ExitGame()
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
            string text2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "EXIT_GAME");
            RuntimeHelpers.RunClassConstructor(typeof(MainMenu.__c).TypeHandle);
            if (MainMenu.__c.__9__39_0 != null)
            {
                action1 = MainMenu.__c.__9__39_0;
            }
            else
            {
                MainMenu.__c obj16 = MainMenu.__c.__9;
                Action action2 = new Action(obj16._ExitGame_b__39_0);
                MainMenu.__c.__9__39_0 = action2;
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
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MainMenu() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static MainMenu.__c __9; // static @0x0
        public static Action __9__39_0; // static @0x8
        // RVA: 0x57B5B0 VA: 0x18057B5B0
        static __c()
        {
            MainMenu.__c obj1 = new MainMenu.__c();
            MainMenu.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x57B450 VA: 0x18057B450
        public void _ExitGame_b__39_0()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
            Application.Quit(0); return;
        }
    }

    // iterator state machine for AnimateNewButtons (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateNewButtons_d__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public MainMenu __4__this; // 0x20
        public List<GameObject> objects; // 0x28
        public List<GameObject>.Enumerator __7__wrap1; // 0x30
        public GameObject _o_5__3; // 0x48
        public float _scaleTime_5__4; // 0x50
        public float _timer_5__5; // 0x54
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _AnimateNewButtons_d__15(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x57A250 VA: 0x18057A250 Slot: 5
        void IDisposable.Dispose()
        {
            int state = this.__1__state;
            if (state == -3 || state == 2 || state == 3)
            {
                this.__1__state = -1;
                this.__7__wrap1.Dispose();
            }
        }
        // RVA: 0x579980 VA: 0x180579980 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state == 0)
            {
                this.__1__state = -1;
                ButtonManager.enabled = false;
                this.__4__this.blockRaycastOverlay.SetActive(true);
                this.__4__this.isAnimating = true;
                foreach (GameObject o in this.objects)
                {
                    o.SetActive(true);
                    o.transform.localScale = Vector3.zero;
                }
                UiUtility.RebuildUi(this.__4__this.transform);
                this.__2__current = new WaitForSecondsRealtime(1f);
                this.__1__state = 1;
                return true;
            }
            if (this.__1__state == 2)
            {
                goto InnerNext;
            }
            if (this.__1__state == 1 || this.__1__state == 3)
            {
                if (this.__1__state == 3) this._o_5__3 = null;
                this.__7__wrap1 = this.objects.GetEnumerator();
                goto OuterNext;
            }
            return false;

            OuterNext:
            if (!this.__7__wrap1.MoveNext())
            {
                this.__1__state = -1;
                this.__7__wrap1.Dispose();
                ButtonManager.enabled = true;
                this.__4__this.blockRaycastOverlay.SetActive(false);
                this.__4__this.isAnimating = false;
                ButtonManager.ForceHoverButton(this.__4__this.btnPlay);
                return false;
            }
            this._o_5__3 = this.__7__wrap1.Current;
            this._o_5__3.SetActive(true);
            this._scaleTime_5__4 = 0.25f;
            this._timer_5__5 = 0f;
            GameObject particles = UnityEngine.Object.Instantiate<GameObject>(this.__4__this.newButtonParticles, this.__4__this.newButtonParticles.transform.parent);
            particles.transform.position = this._o_5__3.transform.position;
            particles.SetActive(true);
            particles.AddComponent<DestroyObject>().time = 0.8f;
            AudioManager.Instance.PlayNewMenuButton();

            InnerNext:
            if (this._scaleTime_5__4 > this._timer_5__5)
            {
                this._timer_5__5 += Time.deltaTime;
                this._o_5__3.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, Easing.InOutQuad(Mathf.Clamp01(this._timer_5__5 / this._scaleTime_5__4)));
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            this.__2__current = new WaitForSecondsRealtime(0.6f);
            this.__1__state = 3;
            return true;
        }
        // RVA: 0x57A2E0 VA: 0x18057A2E0
        public void __m__Finally1()
        {
            this.__1__state = -1;
            (this.__7__wrap1).Dispose(); return;
        }
        // RVA: 0x57A210 VA: 0x18057A210 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
