using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5140

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.ShopItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShopWindow : MonoBehaviour
{
    public GameObject shopContainerPrefab; // 0x20
    public Transform contentParent; // 0x28
    public TabGridNavigation navigation; // 0x30
    public Button btnBack; // 0x38
    public ShopFooter shopFooter; // 0x40
    public MyButtonNormal btnBuy; // 0x48
    public MyButtonNormal btnRefund; // 0x50
    public TextMeshProUGUI t_buy; // 0x58
    public TextMeshProUGUI t_refund; // 0x60
    [global::System.NonSerialized] public ShopContainer __field_currentContainer; // 0x68
    [global::System.NonSerialized] public List<ShopContainer> shopContainers; // 0x70
    public static Action<ShopContainer> A_LevelChanged; // static @0x0
    public ShopContainer currentContainer
    {
        // RVA: 0x3771D0 VA: 0x1803771D0
        get
        {
            return this.__field_currentContainer;
        }
        // RVA: 0x3771E0 VA: 0x1803771E0
        set
        {
            this.__field_currentContainer = value;
        }
    }
    // RVA: 0x376060 VA: 0x180376060
    public void Awake()
    {
        MyButtonShop.A_Select += this.OnShopSelect;
        MyButtonShop.A_Clicked += this.OnShopClicked;
    }
    // RVA: 0x376510 VA: 0x180376510
    public void OnDestroy()
    {
        MyButtonShop.A_Clicked -= this.OnShopClicked;
        MyButtonShop.A_Select -= this.OnShopSelect;
    }
    // RVA: 0x376D60 VA: 0x180376D60
    public void Start()
    {
        List<ShopItemData> items = DataManager.Instance.__field_shopItems.Values.ToList();
        items.Sort();
        this.shopContainers = new List<ShopContainer>();
        this.shopContainers.Add(this.shopContainerPrefab.GetComponent<ShopContainer>());
        for (int i = 0; i < items.Count - 1; i++)
            this.shopContainers.Add(UnityEngine.Object.Instantiate<GameObject>(this.shopContainerPrefab, this.contentParent).GetComponent<ShopContainer>());
        int index = 0;
        foreach (ShopItemData shopItem in items)
        {
            this.shopContainers[index].Set(shopItem);
            index++;
        }
        this.navigation.Set(this.btnBack);
        SaveManager.__field_Instance.progression.menuMeta.hasVisitedShop = true;
    }
    // RVA: 0x376270 VA: 0x180376270
    public void Buy()
    {
        ShopItemData shopItem = this.__field_currentContainer.__field_data;
        if (shopItem.IsMaxLevel())
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "SHOP_ITEM_MAX_LEVEL"), this.btnBuy.transform.position, Color.red, 1f);
            return;
        }
        if (!shopItem.CanBuy())
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD_SILVER"), this.btnBuy.transform.position, Color.red, 1f);
            return;
        }
        if (SaveManager.__field_Instance.progression.PurchaseShopItem(shopItem)) AudioManager.Instance.purchaseSfx.Play(0f, 1f);
        this.RefreshPrices();
        ShopWindow.A_LevelChanged?.Invoke(this.__field_currentContainer);
    }
    // RVA: 0x376B10 VA: 0x180376B10
    public void Refund()
    {
        ShopItemData shopItem = this.__field_currentContainer.__field_data;
        if (!shopItem.CanRefund())
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "SHOP_CANT_REFUND"), this.btnRefund.transform.position, Color.red, 1f);
            return;
        }
        if (SaveManager.__field_Instance.progression.RefundShopItem(shopItem)) AudioManager.Instance.purchaseSfx.Play(0f, 1f);
        this.RefreshPrices();
        ShopWindow.A_LevelChanged?.Invoke(this.__field_currentContainer);
    }
    // RVA: 0x3768F0 VA: 0x1803768F0
    public void RefreshPrices()
    {
        ShopItemData shopItem = this.__field_currentContainer.__field_data;
        if (!shopItem.IsMaxLevel())
        {
            this.t_buy.text = string.Format("<sprite name=silver> {0}", shopItem.GetPrice());
            this.btnBuy.SetDisabledOverlayButKeepInteractable(false);
        }
        else
        {
            this.t_buy.text = "";
            this.btnBuy.SetDisabledOverlayButKeepInteractable(true);
        }
        if (shopItem.CanRefund())
        {
            this.t_refund.text = string.Format("<sprite name=silver> {0}", shopItem.GetRefundPrice());
            this.btnRefund.SetDisabledOverlayButKeepInteractable(false);
        }
        else
        {
            this.t_refund.text = "";
            this.btnRefund.SetDisabledOverlayButKeepInteractable(true);
        }
    }
    // RVA: 0x376720 VA: 0x180376720
    public void OnShopClicked(ShopContainer shopContainerClicked)
    {
        if (shopContainerClicked == null) return;
        if (shopContainerClicked.__field_data == null) return;
        if (!MyAchievements.IsUnlocked(shopContainerClicked.__field_data, out string _)) return;
        if (!shopContainerClicked.__field_data.IsMaxLevel()) ButtonManager.ForceHoverButton(this.btnBuy);
        else if (shopContainerClicked.__field_data.CanRefund()) ButtonManager.ForceHoverButton(this.btnRefund);
    }
    // RVA: 0x376870 VA: 0x180376870
    public void OnShopSelect(ShopContainer shopContainerClicked)
    {
        this.shopFooter.Set(shopContainerClicked);
        this.__field_currentContainer = shopContainerClicked;
        this.RefreshPrices();
        this.btnRefund.gameObject.SetActive(shopContainerClicked.__field_data.canRefund);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopWindow() : base()
    {
        {} return;
    }
}
