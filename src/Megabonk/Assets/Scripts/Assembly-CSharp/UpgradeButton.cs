using System.Linq;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts._Data.ShopItems;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5000

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UpgradeButton : MyButton
{
    public RawImage icon; // 0x58
    public TextMeshProUGUI t_name; // 0x60
    public TextMeshProUGUI t_description; // 0x68
    public TextMeshProUGUI t_level; // 0x70
    public TextMeshProUGUI t_rarity; // 0x78
    public RawImage iconBorder; // 0x80
    public RawImage iconBackground; // 0x88
    public Image background; // 0x90
    public Image backgroundOverlay; // 0x98
    public GameObject banishOverlay; // 0xa0
    [global::System.NonSerialized] public IUpgradable upgradable; // 0xa8
    [global::System.NonSerialized] public List<StatModifier> upgradeOffer; // 0xb0
    public UpgradePicker upgradePicker; // 0xb8
    public TomeSynergiesUi tomeSynergiesUi; // 0xc0
    [global::System.NonSerialized] public bool isItem; // 0xc8
    [global::System.NonSerialized] public ItemData itemData; // 0xd0
    [global::System.NonSerialized] public ERarity rarity; // 0xd8
    [global::System.NonSerialized] public int price; // 0xdc
    [global::System.NonSerialized] public bool canAfford; // 0xe0
    public GameObject overlayCantAfford; // 0xe8
    // RVA: 0x55F890 VA: 0x18055F890
    public void SetUpgrade(IUpgradable upgradable)
    {
        this.isItem = false;
        this.StopHover();
        this.upgradable = upgradable;
        int level = upgradable.GetLevel();
        this.rarity = level > 0 ? (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck)) : ERarity.New;
        this.upgradeOffer = upgradable.GetUpgradeOffer(level > 0 ? this.rarity : ERarity.Common);
        Color c = MyColorUtility.RarityToColor(this.rarity);
        this.t_rarity.color = c;
        this.iconBorder.color = c;
        this.iconBackground.color = c;
        this.background.color = MyColorUtility.GetRarityColorBackground(this.rarity);
        this.t_rarity.text = this.rarity.ToString();
        this.t_name.text = upgradable.GetName();
        this.t_description.text = upgradable.GetUpgradeDescription(level, this.upgradeOffer, this.rarity);
        this.t_level.text = level > 0 ? "LVL " + level : "NEW";
        if (upgradable.GetIcon() != null) this.icon.texture = upgradable.GetIcon();
        this.GetComponent<Button>().interactable = false;
        this.Invoke("EnableButton", 0.5f);
    }
    // RVA: 0x55F590 VA: 0x18055F590
    public void SetItem(ItemData itemData)
    {
        this.price = 0;
        this.canAfford = true;
        this.itemData = itemData;
        this.isItem = true;
        this.StopHover();
        Color color = itemData.GetColor();
        this.t_rarity.color = color;
        this.iconBorder.color = color;
        this.iconBackground.color = color;
        this.background.color = MyColorUtility.GetRarityColorBackground(itemData.rarity);
        this.t_rarity.text = itemData.rarity.ToString();
        this.t_name.text = itemData.GetName();
        this.t_description.text = itemData.GetShortDescription();
        this.t_level.text = "";
        this.icon.texture = itemData.GetIcon();
        this.GetComponent<Button>().interactable = false;
        this.Invoke("EnableButton", 0.5f);
    }
    // RVA: 0x55F460 VA: 0x18055F460
    public void SetItemPriced(ItemData itemData, int price)
    {
        this.canAfford = true;
        this.SetItem(itemData);
        this.price = price;
        bool canAfford = MyPlayer.Instance.inventory.__field_gold >= (float)price;
        this.canAfford = canAfford;
        this.overlayCantAfford.SetActive(!canAfford);
        this.t_level.text = string.Format("<color=white><sprite name=gold> {0:N0}", price);
    }
    // RVA: 0x55F040 VA: 0x18055F040
    public void EnableButton()
    {
        Button button1 = (((Component)this)).GetComponent<Button>();
        if (button1 == null)
        {
            throw new NullReferenceException();
        }
        button1.interactable = true; return;
    }
    // RVA: 0x55F0A0 VA: 0x18055F0A0
    public void SelectUpgrade()
    {
        if (this.upgradePicker.banishCooldownOverAtTime > Time.time) return;
        if (!this.isItem) { this.upgradePicker.SelectUpgrade(this.upgradable, this.upgradeOffer, this, this.rarity); return; }
        if (!this.canAfford)
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), this.transform.position, Color.red, 1f);
            return;
        }
        if (this.upgradePicker.__field_banishMode)
        {
            RunUnlockables.BanishItem(this.itemData);
            this.upgradePicker.levelupScreen.Banish();
            EffectManager.Instance.BanishItem(this.itemData);
            return;
        }
        MyPlayer.Instance.inventory.itemInventory.AddItem(this.itemData.eItem);
        if (this.upgradePicker.encounterType == EEncounter.ShadyGuy) UpgradePicker.A_ShadyGuyDone?.Invoke();
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
        if (this.price > 0) MyPlayer.Instance.inventory.ChangeGold(-this.price);
    }
    // RVA: 0x55FD90 VA: 0x18055FD90 Slot: 5
    public override void StartHover()
    {
        this.banishOverlay.SetActive(this.upgradePicker.__field_banishMode);
        this.isHovering = true;
        this.backgroundOverlay.enabled = true;
    }
    // RVA: 0x55FDF0 VA: 0x18055FDF0 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
        this.backgroundOverlay.enabled = false;
        this.banishOverlay.SetActive(false);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public UpgradeButton() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
