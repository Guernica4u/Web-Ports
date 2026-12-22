using System.Linq;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Utility;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5002

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UpgradePicker : MonoBehaviour
{
    public UpgradeButton[] buttons; // 0x20
    public LevelupScreen levelupScreen; // 0x28
    [global::System.NonSerialized] public int numUpgrades; // 0x30
    public TabsExplicitNavigation tabsExplicitNavigation; // 0x38
    [global::System.NonSerialized] public EEncounter encounterType; // 0x40
    public GameObject window; // 0x48
    [global::System.NonSerialized] public float openedAtTime; // 0x50
    public static Action A_ShadyGuyDone; // static @0x0
    [global::System.NonSerialized] public int moaiLuckMode; // 0x54
    public GameObject banisModeOverlay; // 0x58
    [global::System.NonSerialized] public bool __field_banishMode; // 0x60
    public float banishCooldownOverAtTime; // 0x64
    public bool banishMode
    {
        // RVA: 0x3A5DE0 VA: 0x1803A5DE0
        get
        {
            return this.__field_banishMode;
        }
        // RVA: 0x3A5DF0 VA: 0x1803A5DF0
        set
        {
            this.__field_banishMode = value;
        }
    }
    // RVA: 0x561870 VA: 0x180561870
    public void ShuffleUpgrades(EEncounter encounterType)
    {
        this.banishCooldownOverAtTime = 0f;
        this.openedAtTime = Time.time;
        this.encounterType = encounterType;
        this.numUpgrades = 0;
        foreach (UpgradeButton upgradeButton in this.buttons) upgradeButton.gameObject.SetActive(false);

        if (encounterType == EEncounter.Levelup)
        {
            List<IUpgradable> upgrades = InventoryUtility.GetRandomUpgrades();
            for (int i = 0; i < upgrades.Count; i++)
            {
                this.buttons[i].gameObject.SetActive(true);
                this.buttons[i].SetUpgrade(upgrades[i]);
                this.numUpgrades++;
            }
        }
        else if (encounterType == EEncounter.Moai)
        {
            List<ItemData> items = InventoryUtility.GetRandomItemsMoai(this.moaiLuckMode);
            if (items != null && items.Count > 0)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    this.buttons[i].gameObject.SetActive(true);
                    this.buttons[i].SetItem(items[i]);
                    this.numUpgrades++;
                }
            }
            else
            {
                UiManager.Instance.encounterWindows.RewardFinished();
                this.levelupScreen.upgradePicker.StopBanishMode();
                return;
            }
        }
        else if (encounterType == EEncounter.ShadyGuy)
        {
            InteractableShadyGuy shadyGuy = InteractableShadyGuy.currentlyInteracting;
            List<ItemData> items = shadyGuy.items;
            List<int> prices = shadyGuy.prices;
            for (int i = 0; i < items.Count; i++)
            {
                UpgradeButton upgradeButton = this.buttons[i];
                ItemData itemData = items[i];
                int price = prices[i];
                upgradeButton.canAfford = true;
                upgradeButton.SetItem(itemData);
                upgradeButton.price = price;
                bool canAfford = MyPlayer.Instance.inventory.__field_gold >= (float)price;
                upgradeButton.canAfford = canAfford;
                upgradeButton.overlayCantAfford.SetActive(!canAfford);
                upgradeButton.t_level.text = string.Format("<color=white><sprite name=gold> {0:N0}", price);
            }
        }
        this.tabsExplicitNavigation.Refresh();
    }
    // RVA: 0x4891F0 VA: 0x1804891F0
    public void SetMoaiLuck(int luckMode)
    {
        this.moaiLuckMode = luckMode;
    }
    // RVA: 0x561140 VA: 0x180561140
    public void KeyboardInput()
    {
        if (!this.window.activeInHierarchy || this.openedAtTime + 0.15f > Time.time) return;
        if (SaveManager.__field_Instance.config.cfControlSettings.select_upgrades_with_number_keys != 1) return;
        for (int i = Mathf.Min(5, this.buttons.Length) - 1; i >= 0; i--)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if (this.buttons[i] != null && this.buttons[i].gameObject.activeSelf) this.buttons[i].SelectUpgrade();
                return;
            }
    }
    // RVA: 0x561500 VA: 0x180561500
    public void SelectUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, UpgradeButton btn, ERarity rarity)
    {
        if (!this.__field_banishMode)
        {
            MyPlayer.Instance.inventory.AddUpgrade(upgradable, upgradeOffer, rarity);
            UiManager.Instance.encounterWindows.RewardFinished();
            this.levelupScreen.upgradePicker.StopBanishMode();
            return;
        }
        if (upgradable.GetLevel() > 0)
        {
            this.StopBanishMode();
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_BANISH"), btn.transform.position, Color.white, 1f);
            return;
        }
        RunUnlockables.BanishUpgradable(upgradable as UnlockableBase);
        btn.gameObject.SetActive(false);
        this.levelupScreen.Banish();
        EffectManager.Instance.BanishItem(upgradable as UnlockableBase);
    }
    // RVA: 0x560BE0 VA: 0x180560BE0
    public static void AutoSelectUpgrade()
    {
        List<IUpgradable> all = InventoryUtility.GetRandomUpgrades();
        if (all == null || all.Count <= 0) return;
        IUpgradable best = all[0];
        ERarity bestRarity = ERarity.New;
        List<StatModifier> bestOffer = best.GetUpgradeOffer(ERarity.Common);
        foreach (IUpgradable u in all)
        {
            ERarity r = u.GetLevel() > 0 ? (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck)) : ERarity.New;
            if (r <= bestRarity) continue;
            best = u;
            bestRarity = r;
            bestOffer = u.GetUpgradeOffer(r);
        }
        MyPlayer.Instance.inventory.AddUpgrade(best, bestOffer, bestRarity);
        if (UiManager.Instance.feed != null)
            UiManager.Instance.feed.SetFeed("<color=#" + MyColorUtility.ColorToHex(MyColorUtility.RarityToColor(bestRarity)) + ">" + best.GetName() + "+</color>", 3f, best.GetIcon());
    }
    // RVA: 0x561320 VA: 0x180561320
    public void SelectItem(ItemData itemData)
    {
        if (this.__field_banishMode)
        {
            RunUnlockables.BanishItem(itemData);
            this.levelupScreen.Banish();
            EffectManager.Instance.BanishItem(itemData);
            return;
        }
        MyPlayer.Instance.inventory.itemInventory.AddItem(itemData.eItem);
        if (this.encounterType == EEncounter.ShadyGuy) UpgradePicker.A_ShadyGuyDone?.Invoke();
        UiManager.Instance.encounterWindows.RewardFinished();
        this.levelupScreen.upgradePicker.StopBanishMode();
    }
    // RVA: 0x561130 VA: 0x180561130
    public int GetNumUpgrades()
    {
        return this.numUpgrades;
    }
    // RVA: 0x561DA0 VA: 0x180561DA0
    public void StartBanishMode()
    {
        this.banisModeOverlay.SetActive(true);
        this.__field_banishMode = true;
    }
    // RVA: 0x561110 VA: 0x180561110
    public void Banish()
    {
        this.levelupScreen.Banish();
    }
    // RVA: 0x561DD0 VA: 0x180561DD0
    public void StopBanishMode()
    {
        this.banishCooldownOverAtTime = Time.time + 0.5f;
        this.banisModeOverlay.SetActive(false);
        this.__field_banishMode = false;
        foreach (UpgradeButton upgradeButton in this.buttons) upgradeButton.banishOverlay.SetActive(false);
    }
    // RVA: 0x561E60 VA: 0x180561E60
    public void Update()
    {
        this.KeyboardInput();
        if (!this.__field_banishMode) return;
        if (MyInputManager.GetButtonDown(MyInputManager.UICancel)) this.StopBanishMode();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UpgradePicker() : base()
    {
        {} return;
    }
}
