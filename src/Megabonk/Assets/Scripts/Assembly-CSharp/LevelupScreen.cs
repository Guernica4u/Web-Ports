using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Utility;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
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
        if (this.hasInitedThisStage) return;
        if (MapController.index != 0) return;
        LevelupScreen.hasBanishes = MyPlayer.Instance.inventory.banishes > 0;
        LevelupScreen.hasRefreshes = MyPlayer.Instance.inventory.refreshes > 0;
        LevelupScreen.hasSkips = MyPlayer.Instance.inventory.skips > 0;
        this.hasInitedThisStage = true;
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
        if (!this.window.activeInHierarchy) return;
        if (this.encounterType != EEncounter.ShadyGuy) return;
        if (!MyInputManager.GetButtonDown(MyInputManager.UICancel)) return;
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
    }
    // RVA: 0x54EA30 VA: 0x18054EA30
    public void CloseLevelupScreen()
    {
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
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
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
    }
    // RVA: 0x54FF20 VA: 0x18054FF20
    public void Skip()
    {
        if (MyPlayer.Instance.inventory.skips <= 0) return;
        int price = this.GetShopToolPrice(this.GetSkipsUsed());
        if ((float)price > MyPlayer.Instance.inventory.__field_gold) return;
        MyPlayer.Instance.inventory.ChangeGold(-price);
        MyPlayer.Instance.inventory.skips -= 1;
        MyPlayer.Instance.inventory.skipsUsed += 1;
        this.CloseLevelupScreen();
    }
    // RVA: 0x54F5F0 VA: 0x18054F5F0
    public void Refresh()
    {
        if (MyPlayer.Instance.inventory.refreshes <= 0) return;
        int price = this.GetShopToolPrice(this.GetRefreshesUsed());
        if ((float)price > MyPlayer.Instance.inventory.__field_gold) return;
        MyPlayer.Instance.inventory.ChangeGold(-price);
        MyPlayer.Instance.inventory.refreshes -= 1;
        MyPlayer.Instance.inventory.refreshesUsed += 1;
        this.RefreshUtilityButtons();
        this.upgradePicker.ShuffleUpgrades(this.encounterType);
    }
    // RVA: 0x5500F0 VA: 0x1805500F0
    public void StartBanish()
    {
        if (MyPlayer.Instance.inventory.banishes <= 0) return;
        int price = this.GetShopToolPrice(this.GetBanishesUsed());
        if ((float)price > MyPlayer.Instance.inventory.__field_gold) return;
        this.upgradePicker.banisModeOverlay.SetActive(true);
        this.upgradePicker.__field_banishMode = true;
    }
    // RVA: 0x54E890 VA: 0x18054E890
    public void Banish()
    {
        if (MyPlayer.Instance.inventory.banishes <= 0) return;
        int price = this.GetShopToolPrice(this.GetBanishesUsed());
        if ((float)price > MyPlayer.Instance.inventory.__field_gold) return;
        MyPlayer.Instance.inventory.ChangeGold(-price);
        this.DecrementBanishes();
        this.upgradePicker.StopBanishMode();
        this.CloseLevelupScreen();
    }
    // RVA: 0x54EFD0 VA: 0x18054EFD0
    public int GetSkips() => MyPlayer.Instance.inventory.skips;
    // RVA: 0x54ED30 VA: 0x18054ED30
    public int GetRefreshes() => MyPlayer.Instance.inventory.refreshes;
    // RVA: 0x54EBB0 VA: 0x18054EBB0
    public int GetBanishes() => MyPlayer.Instance.inventory.banishes;
    // RVA: 0x54EF60 VA: 0x18054EF60
    public int GetSkipsUsed() => MyPlayer.Instance.inventory.skipsUsed;
    // RVA: 0x54ECC0 VA: 0x18054ECC0
    public int GetRefreshesUsed() => MyPlayer.Instance.inventory.refreshesUsed;
    // RVA: 0x54EB40 VA: 0x18054EB40
    public int GetBanishesUsed() => MyPlayer.Instance.inventory.banishesUsed;
    // RVA: 0x54EAA0 VA: 0x18054EAA0
    public void DecrementBanishes()
    {
        MyPlayer.Instance.inventory.banishes -= 1;
        MyPlayer.Instance.inventory.banishesUsed += 1;
    }
    // RVA: 0x54F120 VA: 0x18054F120
    public void RefreshUtilityButtons()
    {
        // The original only ever turns these flags on; it never resets them to false.
        if (MyPlayer.Instance.inventory.banishes > 0) LevelupScreen.hasBanishes = true;
        if (MyPlayer.Instance.inventory.skips > 0) LevelupScreen.hasSkips = true;
        if (MyPlayer.Instance.inventory.refreshes > 0) LevelupScreen.hasRefreshes = true;
        if (!LevelupScreen.hasSkips) this.b_skip.gameObject.SetActive(false);
        if (!LevelupScreen.hasBanishes) this.b_banish.gameObject.SetActive(false);
        if (!LevelupScreen.hasRefreshes) this.b_refresh.gameObject.SetActive(false);
        this.b_skip.SetAmount(MyPlayer.Instance.inventory.skips, this.GetShopToolPrice(MyPlayer.Instance.inventory.skipsUsed));
        this.b_refresh.SetAmount(MyPlayer.Instance.inventory.refreshes, this.GetShopToolPrice(MyPlayer.Instance.inventory.refreshesUsed));
        this.b_banish.SetAmount(MyPlayer.Instance.inventory.banishes, this.GetShopToolPrice(MyPlayer.Instance.inventory.banishesUsed));
    }
    // RVA: 0x54EE20 VA: 0x18054EE20
    public int GetShopToolPrice(int numUses) => numUses == 0 ? 0 : (int)Math.Round(Mathf.Pow(2f, numUses - 1) * 5f + (numUses - 1) * 15);
    // RVA: 0x54EC20 VA: 0x18054EC20
    public string GetMoaiText(int level)
    {
        return LocalizationUtility.GetLocalizedString("Game_Moai", string.Format("MOAI_{0}_{1}", level, UnityEngine.Random.Range(0, 3)));
    }
    // RVA: 0x54EDA0 VA: 0x18054EDA0
    public string GetShadyGuyText()
    {
        return LocalizationUtility.GetLocalizedString("Game_ShadyGuy", string.Format("SHADY_GUY_{0}", UnityEngine.Random.Range(0, 14)));
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public LevelupScreen() : base()
    {
    }
}
