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
        if (itemData != null)
        {
            float real1;
            float real2;
            float real3;
            float real4;
            object obj8;
            Color color1 = itemData.GetColor();
            if (this.t_rarity == null)
            {
                real1 = color1.a;
                real2 = color1.b;
                real3 = color1.g;
                real4 = color1.r;
                obj8 = this.t_rarity;
            }
            else
            {
                float real5 = color1.r;
                float real6 = color1.g;
                float real7 = color1.b;
                float real8 = color1.a;
                float real9 = color1.r;
                float real10 = color1.g;
                float real11 = color1.b;
                float real12 = color1.a;
                this.t_rarity.color = new Color { r = real9, g = real10, b = real11, a = real12 };
                if (this.iconBorder == null)
                {
                    obj8 = this.iconBorder;
                }
                else
                {
                    this.iconBorder.color = new Color { r = real5, g = real6, b = real7, a = real8 };
                    if (this.iconBackground == null)
                    {
                        obj8 = this.iconBackground;
                    }
                    else
                    {
                        this.iconBackground.color = new Color { r = real5, g = real6, b = real7, a = real8 };
                        EItemRarity eItemRarity1 = itemData.rarity;
                        Image image1 = this.background;
                        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                        color1 = MyColorUtility.GetRarityColorBackground(eItemRarity1);
                        if (image1 == null)
                        {
                            real1 = color1.a;
                            real2 = color1.b;
                            real3 = color1.g;
                            real4 = color1.r;
                        }
                        else
                        {
                            float real13 = color1.r;
                            float real14 = color1.g;
                            float real15 = color1.b;
                            float real16 = color1.a;
                            float real17 = color1.r;
                            float real18 = color1.g;
                            float real19 = color1.b;
                            float real20 = color1.a;
                            image1.color = new Color { r = real13, g = real14, b = real15, a = real16 };
                            Type type1 = typeof(EItemRarity);
                            EItemRarity eItemRarity2 = itemData.rarity;
                            TextMeshProUGUI textMeshProUgui1 = this.t_rarity;
                            string text1 = (itemData.rarity).ToString();
                            if (textMeshProUgui1 != null)
                            {
                                textMeshProUgui1.text = text1;
                                TextMeshProUGUI textMeshProUgui2 = this.t_name;
                                string text2 = itemData.GetName();
                                if (textMeshProUgui2 != null)
                                {
                                    textMeshProUgui2.text = text2;
                                    TextMeshProUGUI textMeshProUgui3 = this.t_description;
                                    string text3 = itemData.GetShortDescription();
                                    if (textMeshProUgui3 != null)
                                    {
                                        textMeshProUgui3.text = text3;
                                        if (this.t_level == null)
                                        {
                                            obj8 = this.t_level;
                                        }
                                        else
                                        {
                                            this.t_level.text = "";
                                            RawImage rawImage1 = this.icon;
                                            Texture texture1 = itemData.GetIcon();
                                            if (rawImage1 != null)
                                            {
                                                rawImage1.texture = texture1;
                                                Button button1 = this.GetComponent<Button>();
                                                if (button1 != null)
                                                {
                                                    button1.interactable = false;
                                                    this.Invoke("EnableButton", 0.5f);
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
    // RVA: 0x55F460 VA: 0x18055F460
    public void SetItemPriced(ItemData itemData, int price)
    {
        this.canAfford = true;
        this.SetItem(itemData);
        this.price = price;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj6;
            if (myPlayer1.inventory == null)
            {
                obj6 = myPlayer1.inventory;
            }
            else
            {
                float real1 = myPlayer1.inventory.__field_gold;
                bool flag1 = (real1 >= (float)(price)) == true;
                this.canAfford = (real1 >= (float)(price)) == true;
                if (this.overlayCantAfford == null)
                {
                    obj6 = myPlayer1.inventory;
                    var obj7 = this.overlayCantAfford;
                    float real2 = (float)(price);
                }
                else
                {
                    this.overlayCantAfford.SetActive(!(flag1));
                    int num1 = price;
                    object obj8 = (object)(num1);
                    TextMeshProUGUI textMeshProUgui1 = this.t_level;
                    string text1 = string.Format("<color=white><sprite name=gold> {0:N0}", obj8);
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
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
        UpgradePicker upgradePicker1;
        object obj2;
        if (this.upgradePicker == null)
        {
            upgradePicker1 = this.upgradePicker;
        }
        else if (this.banishOverlay == null)
        {
            obj2 = this.banishOverlay;
            upgradePicker1 = this.upgradePicker;
        }
        else
        {
            bool flag1 = this.upgradePicker.__field_banishMode;
            this.banishOverlay.SetActive(flag1);
            this.isHovering = true;
            if (this.backgroundOverlay == null)
            {
                obj2 = this.backgroundOverlay;
            }
            else
            {
                this.backgroundOverlay.enabled = true; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55FDF0 VA: 0x18055FDF0 Slot: 6
    public override void StopHover()
    {
        object obj1;
        this.isHovering = false;
        if (this.backgroundOverlay == null)
        {
            obj1 = this.backgroundOverlay;
        }
        else
        {
            this.backgroundOverlay.enabled = false;
            if (this.banishOverlay == null)
            {
                obj1 = this.banishOverlay;
            }
            else
            {
                this.banishOverlay.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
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
