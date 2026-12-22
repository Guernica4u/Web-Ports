using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4997

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class LevelupScreen : BaseEncounterWindow
{
    public static bool isLevelingUp; // static @0x0
    public GameObject window; // 0x20
    public GameObject effects; // 0x28
    public AudioSource audioLevel; // 0x30
    public AudioSource audioShadyGuy; // 0x38
    public GameObject button; // 0x40
    public UpgradePicker upgradePicker; // 0x48
    public UpgradeInventoryUI upgradeInventoryUi; // 0x50
    public TextMeshProUGUI t_title; // 0x58
    public TextMeshProUGUI t_description; // 0x60
    public MyButtonOffersUtility b_skip; // 0x68
    public MyButtonOffersUtility b_refresh; // 0x70
    public MyButtonOffersUtility b_banish; // 0x78
    public MyButtonNormal b_leave; // 0x80
    public static Action A_LevelupEnabled; // static @0x8
    public static Action A_LevelUpClose; // static @0x10
    [global::System.NonSerialized] public int level; // 0x88
    [global::System.NonSerialized] public int currentLevel; // 0x8c
    public Window windowScript; // 0x90
    public static bool hasBanishes; // static @0x18
    public static bool hasRefreshes; // static @0x19
    public static bool hasSkips; // static @0x1a
    [global::System.NonSerialized] public bool hasInitedThisStage; // 0x98
    [global::System.NonSerialized] public EEncounter encounterType; // 0x9c
    public float refreshTime; // 0xa0
    // RVA: 0x550210 VA: 0x180550210
    public void TryInit()
    {
        if (this.hasInitedThisStage)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (MapController.index != 0)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.banishes;
                LevelupScreen.hasBanishes = num1 > 0;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj2 = myPlayer2.inventory;
                    }
                    else
                    {
                        int num2 = myPlayer2.inventory.refreshes;
                        LevelupScreen.hasRefreshes = num2 > 0;
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            if (myPlayer3.inventory == null)
                            {
                                obj2 = myPlayer3.inventory;
                            }
                            else
                            {
                                int num3 = myPlayer3.inventory.skips;
                                LevelupScreen.hasSkips = num3 > 0;
                                this.hasInitedThisStage = true;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54F7E0 VA: 0x18054F7E0
    public void ShowLevelupScreen()
    {
        if (!this.hasInitedThisStage && MapController.index == 0)
        {
            LevelupScreen.hasBanishes = MyPlayer.Instance.inventory.banishes > 0;
            LevelupScreen.hasRefreshes = MyPlayer.Instance.inventory.refreshes > 0;
            LevelupScreen.hasSkips = MyPlayer.Instance.inventory.skips > 0;
            this.hasInitedThisStage = true;
        }
        bool levelup = this.encounterType == EEncounter.Levelup, moai = this.encounterType == EEncounter.Moai, shady = this.encounterType == EEncounter.ShadyGuy;
        this.window.SetActive(true);
        this.level++;
        (levelup || moai ? this.audioLevel : this.audioShadyGuy).Play();
        this.effects.SetActive(levelup || moai);
        this.b_refresh.gameObject.SetActive(!shady);
        this.b_skip.gameObject.SetActive(!shady);
        this.b_banish.gameObject.SetActive(levelup);
        this.b_leave.gameObject.SetActive(shady);
        if (levelup)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_LEVELUP");
            this.t_description.gameObject.SetActive(false);
        }
        else if (moai)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_MOAI");
            int luck = UnityEngine.Random.Range(0, 3);
            if (0.01f >= UnityEngine.Random.Range(0f, 1f)) luck = 3;
            this.t_description.gameObject.SetActive(true);
            this.t_description.text = LocalizationUtility.GetLocalizedString("Game_Moai", "MOAI_" + luck + "_" + UnityEngine.Random.Range(0, 3));
            this.upgradePicker.moaiLuckMode = luck;
        }
        else if (shady)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_SHADY");
            this.t_description.gameObject.SetActive(true);
            this.t_description.text = LocalizationUtility.GetLocalizedString("Game_ShadyGuy", "SHADY_GUY_" + UnityEngine.Random.Range(0, 14));
        }
        this.RefreshUtilityButtons();
        this.upgradePicker.ShuffleUpgrades(this.encounterType);
        LevelupScreen.isLevelingUp = levelup;
        if (levelup) LevelupScreen.A_LevelupEnabled?.Invoke();
        if (this.upgradePicker.numUpgrades <= 0 && !shady) this.CloseLevelupScreen();
    }
    // RVA: 0x5503A0 VA: 0x1805503A0
    public void Update()
    {
        object obj1;
        if (this.window == null)
        {
            obj1 = this.window;
        }
        else
        {
            UiManager uiManager1;
            if (!(this.window.activeInHierarchy))
            {
                return;
            }
            if (this.encounterType != EEncounter.ShadyGuy)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
            {
                return;
            }
            if (UiManager.Instance == null)
            {
                uiManager1 = UiManager.Instance;
            }
            else
            {
                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                if (encounterWindows1 == null)
                {
                    uiManager1 = UiManager.Instance;
                }
                else
                {
                    encounterWindows1.RewardFinished();
                    if (this.upgradePicker == null)
                    {
                        obj1 = this.upgradePicker;
                    }
                    else
                    {
                        this.upgradePicker.StopBanishMode(); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EA30 VA: 0x18054EA30
    public void CloseLevelupScreen()
    {
        UiManager uiManager1;
        if (UiManager.Instance == null)
        {
            uiManager1 = UiManager.Instance;
        }
        else
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 == null)
            {
                uiManager1 = UiManager.Instance;
            }
            else
            {
                encounterWindows1.RewardFinished();
                if (this.upgradePicker == null)
                {
                    var obj3 = this.upgradePicker;
                }
                else
                {
                    this.upgradePicker.StopBanishMode(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54F110 VA: 0x18054F110 Slot: 4
    public override void Open(EEncounter encounterType)
    {
        this.encounterType = encounterType;
        this.ShowLevelupScreen(); return;
    }
    // RVA: 0x54F040 VA: 0x18054F040 Slot: 5
    public override void OnClose()
    {
        unsafe
        {
            GameObject gameObject1;
            LevelupScreen.isLevelingUp = false;
            if (this.window == null)
            {
                gameObject1 = this.window;
            }
            else
            {
                this.window.SetActive(false);
                if (this.effects == null)
                {
                    gameObject1 = this.effects;
                }
                else
                {
                    this.effects.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    MyTime.Unpause();
                    if (this.encounterType != EEncounter.Levelup)
                    {
                        return;
                    }
                    Action action1 = LevelupScreen.A_LevelUpClose;
                    if (action1 == null)
                    {
                        return;
                    }
                    action1.Invoke();
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void ChooseOffer(int index)
    {
    }
    // RVA: 0x54EA30 VA: 0x18054EA30
    public void Leave()
    {
        UiManager uiManager1;
        if (UiManager.Instance == null)
        {
            uiManager1 = UiManager.Instance;
        }
        else
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 == null)
            {
                uiManager1 = UiManager.Instance;
            }
            else
            {
                encounterWindows1.RewardFinished();
                if (this.upgradePicker == null)
                {
                    var obj3 = this.upgradePicker;
                }
                else
                {
                    this.upgradePicker.StopBanishMode(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54FF20 VA: 0x18054FF20
    public void Skip()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj4;
            if (myPlayer1.inventory == null)
            {
                obj4 = myPlayer1.inventory;
            }
            else
            {
                if (myPlayer1.inventory.skips <= 0)
                {
                    var obj5 = myPlayer1.inventory;
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj4 = myPlayer2.inventory;
                    }
                    else
                    {
                        float real1 = myPlayer2.inventory.__field_gold;
                        int num1 = this.GetSkipsUsed();
                        int num2 = this.GetShopToolPrice(num1);
                        if (((float)(num2) > real1) == true)
                        {
                            float real2 = (float)(num2);
                            return;
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            PlayerInventory playerInventory1 = myPlayer3.inventory;
                            int num3 = this.GetSkipsUsed();
                            int num4 = this.GetShopToolPrice(num3);
                            if (playerInventory1 != null)
                            {
                                playerInventory1.ChangeGold(-num4);
                                MyPlayer myPlayer4 = MyPlayer.Instance;
                                if (myPlayer4 != null)
                                {
                                    object obj12;
                                    if (myPlayer4.inventory == null)
                                    {
                                        obj12 = myPlayer4.inventory;
                                    }
                                    else
                                    {
                                        myPlayer4.inventory.skips -= 1;
                                        MyPlayer myPlayer5 = MyPlayer.Instance;
                                        if (myPlayer5 != null)
                                        {
                                            if (myPlayer5.inventory == null)
                                            {
                                                obj12 = myPlayer5.inventory;
                                            }
                                            else
                                            {
                                                myPlayer5.inventory.skipsUsed += 1;
                                                this.CloseLevelupScreen();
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
    // RVA: 0x54F5F0 VA: 0x18054F5F0
    public void Refresh()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj4;
            if (myPlayer1.inventory == null)
            {
                obj4 = myPlayer1.inventory;
            }
            else
            {
                if (myPlayer1.inventory.refreshes <= 0)
                {
                    var obj5 = myPlayer1.inventory;
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj4 = myPlayer2.inventory;
                    }
                    else
                    {
                        float real1 = myPlayer2.inventory.__field_gold;
                        int num1 = this.GetRefreshesUsed();
                        int num2 = this.GetShopToolPrice(num1);
                        if (((float)(num2) > real1) == true)
                        {
                            float real2 = (float)(num2);
                            return;
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            PlayerInventory playerInventory1 = myPlayer3.inventory;
                            int num3 = this.GetRefreshesUsed();
                            int num4 = this.GetShopToolPrice(num3);
                            if (playerInventory1 != null)
                            {
                                playerInventory1.ChangeGold(-num4);
                                MyPlayer myPlayer4 = MyPlayer.Instance;
                                if (myPlayer4 != null)
                                {
                                    object obj12;
                                    if (myPlayer4.inventory == null)
                                    {
                                        obj12 = myPlayer4.inventory;
                                    }
                                    else
                                    {
                                        myPlayer4.inventory.refreshes -= 1;
                                        MyPlayer myPlayer5 = MyPlayer.Instance;
                                        if (myPlayer5 != null)
                                        {
                                            if (myPlayer5.inventory == null)
                                            {
                                                obj12 = myPlayer5.inventory;
                                            }
                                            else
                                            {
                                                myPlayer5.inventory.refreshesUsed += 1;
                                                this.RefreshUtilityButtons();
                                                if (this.upgradePicker == null)
                                                {
                                                    obj12 = this.upgradePicker;
                                                }
                                                else
                                                {
                                                    this.upgradePicker.ShuffleUpgrades(this.encounterType);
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
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5500F0 VA: 0x1805500F0
    public void StartBanish()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                if (myPlayer1.inventory.banishes <= 0)
                {
                    var obj3 = myPlayer1.inventory;
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj2 = myPlayer2.inventory;
                    }
                    else
                    {
                        object obj7;
                        float real3;
                        float real1 = myPlayer2.inventory.__field_gold;
                        int num1 = this.GetBanishesUsed();
                        int num2 = this.GetShopToolPrice(num1);
                        if (((float)(num2) > real1) == true)
                        {
                            float real2 = (float)(num2);
                            return;
                        }
                        if (this.upgradePicker == null)
                        {
                            obj7 = this.upgradePicker;
                            real3 = (float)(num2);
                        }
                        else
                        {
                            GameObject gameObject1 = this.upgradePicker.banisModeOverlay;
                            if (gameObject1 == null)
                            {
                                obj7 = this.upgradePicker;
                                real3 = (float)(num2);
                            }
                            else
                            {
                                UpgradePicker upgradePicker1 = this.upgradePicker;
                                gameObject1.SetActive(true);
                                upgradePicker1.__field_banishMode = true;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54E890 VA: 0x18054E890
    public void Banish()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj4;
            if (myPlayer1.inventory == null)
            {
                obj4 = myPlayer1.inventory;
            }
            else
            {
                if (myPlayer1.inventory.banishes <= 0)
                {
                    var obj5 = myPlayer1.inventory;
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj4 = myPlayer2.inventory;
                    }
                    else
                    {
                        float real1 = myPlayer2.inventory.__field_gold;
                        int num1 = this.GetBanishesUsed();
                        int num2 = this.GetShopToolPrice(num1);
                        if (((float)(num2) > real1) == true)
                        {
                            float real2 = (float)(num2);
                            return;
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            PlayerInventory playerInventory1 = myPlayer3.inventory;
                            int num3 = this.GetBanishesUsed();
                            int num4 = this.GetShopToolPrice(num3);
                            if (playerInventory1 != null)
                            {
                                playerInventory1.ChangeGold(-num4);
                                this.DecrementBanishes();
                                if (this.upgradePicker == null)
                                {
                                    var obj11 = this.upgradePicker;
                                }
                                else
                                {
                                    this.upgradePicker.StopBanishMode();
                                    this.CloseLevelupScreen();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EFD0 VA: 0x18054EFD0
    public int GetSkips()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.skips;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54ED30 VA: 0x18054ED30
    public int GetRefreshes()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.refreshes;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EBB0 VA: 0x18054EBB0
    public int GetBanishes()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.banishes;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EF60 VA: 0x18054EF60
    public int GetSkipsUsed()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.skipsUsed;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54ECC0 VA: 0x18054ECC0
    public int GetRefreshesUsed()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.refreshesUsed;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EB40 VA: 0x18054EB40
    public int GetBanishesUsed()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (myPlayer1.inventory == null)
            {
                var obj2 = myPlayer1.inventory;
            }
            else
            {
                int num1 = myPlayer1.inventory.banishesUsed;
                return num1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54EAA0 VA: 0x18054EAA0
    public void DecrementBanishes()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                myPlayer1.inventory.banishes -= 1;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.inventory == null)
                    {
                        obj2 = myPlayer2.inventory;
                    }
                    else
                    {
                        myPlayer2.inventory.banishesUsed += 1;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54F120 VA: 0x18054F120
    public void RefreshUtilityButtons()
    {
        object obj6;
        object obj12;
        object obj19;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_18054f5dc;
        }
        L_18054f5db:
        throw new NullReferenceException();
        L_18054f5dc:
        if (myPlayer1.inventory == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer1.inventory.banishes <= 0)
        {
            var obj7 = myPlayer1.inventory;
        }
        else
        {
            LevelupScreen.hasBanishes = true;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory.skips <= 0)
        {
            var obj9 = myPlayer2.inventory;
        }
        else
        {
            LevelupScreen.hasSkips = true;
        }
        MyPlayer myPlayer3 = MyPlayer.Instance;
        if (myPlayer3 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.inventory == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.inventory.refreshes <= 0)
        {
            var obj11 = myPlayer3.inventory;
        }
        else
        {
            LevelupScreen.hasRefreshes = true;
        }
        if (!(LevelupScreen.hasSkips))
        {
            if (this.b_skip == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.b_skip.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
        }
        if (!(LevelupScreen.hasBanishes))
        {
            if (this.b_banish == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.b_banish.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(false);
        }
        if (!(LevelupScreen.hasRefreshes))
        {
            if (this.b_refresh == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject3 = this.b_refresh.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3.SetActive(false);
        }
        MyButtonOffersUtility myButtonOffersUtility1 = this.b_skip;
        MyPlayer myPlayer4 = MyPlayer.Instance;
        if (myPlayer4 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer4.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num1 = myPlayer4.inventory.skips;
        MyPlayer myPlayer5 = MyPlayer.Instance;
        if (myPlayer5 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer5.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num2 = myPlayer5.inventory.skipsUsed;
        int num3 = this.GetShopToolPrice(num2);
        if (myButtonOffersUtility1 == null)
        {
            throw new NullReferenceException();
        }
        myButtonOffersUtility1.SetAmount(num1, num3);
        MyButtonOffersUtility myButtonOffersUtility2 = this.b_refresh;
        MyPlayer myPlayer6 = MyPlayer.Instance;
        if (myPlayer6 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer6.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num4 = myPlayer6.inventory.refreshes;
        if (1 != 0)
        {
            PlayerInventory playerInventory1 = myPlayer6.inventory;
        }
        MyPlayer myPlayer7 = MyPlayer.Instance;
        if (myPlayer7 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer7.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num5 = myPlayer7.inventory.refreshesUsed;
        int num6 = this.GetShopToolPrice(num5);
        if (myButtonOffersUtility2 == null)
        {
            throw new NullReferenceException();
        }
        myButtonOffersUtility2.SetAmount(num4, num6);
        MyButtonOffersUtility myButtonOffersUtility3 = this.b_banish;
        MyPlayer myPlayer8 = MyPlayer.Instance;
        if (myPlayer8 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer8.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num7 = myPlayer8.inventory.banishes;
        if (1 != 0)
        {
            PlayerInventory playerInventory2 = myPlayer8.inventory;
        }
        MyPlayer myPlayer9 = MyPlayer.Instance;
        if (myPlayer9 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer9.inventory == null)
        {
            throw new NullReferenceException();
        }
        int num8 = myPlayer9.inventory.banishesUsed;
        int num9 = this.GetShopToolPrice(num8);
        if (myButtonOffersUtility3 == null)
        {
            throw new NullReferenceException();
        }
        myButtonOffersUtility3.SetAmount(num7, num9); return;
    }
    // RVA: 0x54EE20 VA: 0x18054EE20
    public int GetShopToolPrice(int numUses) => numUses == 0 ? 0 : (int)Math.Round(Mathf.Pow(2f, numUses - 1) * 5f + (numUses - 1) * 15);
    // RVA: 0x54EC20 VA: 0x18054EC20
    public string GetMoaiText(int level)
    {
        int num1 = level;
        object obj1 = (object)(num1);
        int num2 = UnityEngine.Random.Range(0, 3) /* shared icall */;
        object obj2 = (object)(num2);
        string text1 = string.Format("MOAI_{0}_{1}", obj1, obj2);
        string text2 = LocalizationUtility.GetLocalizedString("Game_Moai", text1);
        return text2;
    }
    // RVA: 0x54EDA0 VA: 0x18054EDA0
    public string GetShadyGuyText()
    {
        int num1 = UnityEngine.Random.Range(0, 14) /* shared icall */;
        object obj1 = (object)(num1);
        string text1 = string.Format("SHADY_GUY_{0}", obj1);
        string text2 = LocalizationUtility.GetLocalizedString("Game_ShadyGuy", text1);
        return text2;
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public LevelupScreen() : base()
    {
    }
}
