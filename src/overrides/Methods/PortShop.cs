using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Utility;

// Hand-ported shop/upgrade path. Bodies follow the recovered control flow; constants and
// comparison directions were checked against the machine code (tools/disasm.py).

public partial class UpgradePicker
{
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

    public void StartBanishMode()
    {
        this.banisModeOverlay.SetActive(true);
        this.__field_banishMode = true;
    }

    public void Banish()
    {
        this.levelupScreen.Banish();
    }

    public void StopBanishMode()
    {
        this.banishCooldownOverAtTime = Time.time + 0.5f;
        this.banisModeOverlay.SetActive(false);
        this.__field_banishMode = false;
        foreach (UpgradeButton upgradeButton in this.buttons) upgradeButton.banishOverlay.SetActive(false);
    }

    public void Update()
    {
        this.KeyboardInput();
        if (!this.__field_banishMode) return;
        if (MyInputManager.GetButtonDown(MyInputManager.UICancel)) this.StopBanishMode();
    }
}

public partial class UpgradeButton
{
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

    public override void StartHover()
    {
        this.banishOverlay.SetActive(this.upgradePicker.__field_banishMode);
        this.isHovering = true;
        this.backgroundOverlay.enabled = true;
    }

    public override void StopHover()
    {
        this.isHovering = false;
        this.backgroundOverlay.enabled = false;
        this.banishOverlay.SetActive(false);
    }
}

public partial class LevelupScreen
{
    public void TryInit()
    {
        if (this.hasInitedThisStage) return;
        if (MapController.index != 0) return;
        LevelupScreen.hasBanishes = MyPlayer.Instance.inventory.banishes > 0;
        LevelupScreen.hasRefreshes = MyPlayer.Instance.inventory.refreshes > 0;
        LevelupScreen.hasSkips = MyPlayer.Instance.inventory.skips > 0;
        this.hasInitedThisStage = true;
    }

    public void Update()
    {
        if (!this.window.activeInHierarchy) return;
        if (this.encounterType != EEncounter.ShadyGuy) return;
        if (!MyInputManager.GetButtonDown(MyInputManager.UICancel)) return;
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
    }

    public void CloseLevelupScreen()
    {
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
    }

    public void Leave()
    {
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
    }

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

    public void StartBanish()
    {
        if (MyPlayer.Instance.inventory.banishes <= 0) return;
        int price = this.GetShopToolPrice(this.GetBanishesUsed());
        if ((float)price > MyPlayer.Instance.inventory.__field_gold) return;
        this.upgradePicker.banisModeOverlay.SetActive(true);
        this.upgradePicker.__field_banishMode = true;
    }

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

    public int GetSkips() => MyPlayer.Instance.inventory.skips;
    public int GetRefreshes() => MyPlayer.Instance.inventory.refreshes;
    public int GetBanishes() => MyPlayer.Instance.inventory.banishes;
    public int GetSkipsUsed() => MyPlayer.Instance.inventory.skipsUsed;
    public int GetRefreshesUsed() => MyPlayer.Instance.inventory.refreshesUsed;
    public int GetBanishesUsed() => MyPlayer.Instance.inventory.banishesUsed;

    public void DecrementBanishes()
    {
        MyPlayer.Instance.inventory.banishes -= 1;
        MyPlayer.Instance.inventory.banishesUsed += 1;
    }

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

    public string GetMoaiText(int level)
    {
        return LocalizationUtility.GetLocalizedString("Game_Moai", string.Format("MOAI_{0}_{1}", level, UnityEngine.Random.Range(0, 3)));
    }

    public string GetShadyGuyText()
    {
        return LocalizationUtility.GetLocalizedString("Game_ShadyGuy", string.Format("SHADY_GUY_{0}", UnityEngine.Random.Range(0, 14)));
    }
}

public partial class ShopWindow
{
    public void Awake()
    {
        MyButtonShop.A_Select += this.OnShopSelect;
        MyButtonShop.A_Clicked += this.OnShopClicked;
    }

    public void OnDestroy()
    {
        MyButtonShop.A_Clicked -= this.OnShopClicked;
        MyButtonShop.A_Select -= this.OnShopSelect;
    }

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

    public void OnShopClicked(ShopContainer shopContainerClicked)
    {
        if (shopContainerClicked == null) return;
        if (shopContainerClicked.__field_data == null) return;
        if (!MyAchievements.IsUnlocked(shopContainerClicked.__field_data, out string _)) return;
        if (!shopContainerClicked.__field_data.IsMaxLevel()) ButtonManager.ForceHoverButton(this.btnBuy);
        else if (shopContainerClicked.__field_data.CanRefund()) ButtonManager.ForceHoverButton(this.btnRefund);
    }

    public void OnShopSelect(ShopContainer shopContainerClicked)
    {
        this.shopFooter.Set(shopContainerClicked);
        this.__field_currentContainer = shopContainerClicked;
        this.RefreshPrices();
        this.btnRefund.gameObject.SetActive(shopContainerClicked.__field_data.canRefund);
    }
}

public partial class ShopFooter
{
    public void Set(ShopContainer shopContainerClicked)
    {
        if (shopContainerClicked == null) return;
        ShopItemData shopItem = shopContainerClicked.__field_data;
        if (shopItem == null) return;
        bool unlocked = MyAchievements.IsUnlocked(shopItem, out string _);
        this.t_description.gameObject.SetActive(unlocked);
        this.requirementsContainer.gameObject.SetActive(!unlocked);
        this.buy.SetActive(unlocked);
        this.refund.SetActive(unlocked);
        this.t_title.text = shopItem.GetName();
        this.shopContainer.Set(shopItem);
        if (!unlocked) this.requirementsContainer.Set(shopItem);
        else this.t_description.text = shopItem.GetDescription();
    }

    public void SetLocked(ShopItemData shopItem)
    {
        this.shopContainer.Set(shopItem);
        this.requirementsContainer.Set(shopItem);
    }

    public void SetUnlocked(ShopItemData shopItem)
    {
        this.shopContainer.Set(shopItem);
        this.t_description.text = shopItem.GetDescription();
    }
}

public partial class ShopContainer
{
    public void Awake()
    {
        ShopWindow.A_LevelChanged += this.OnShopItemLevelChanged;
        MyButtonShop.A_Select += this.OnButtonSelect;
    }

    public void OnDestroy()
    {
        ShopWindow.A_LevelChanged -= this.OnShopItemLevelChanged;
    }

    public void Set(ShopItemData shopItemData)
    {
        this.__field_data = shopItemData;
        this.icon.texture = shopItemData.icon;
        bool unlocked = MyAchievements.IsUnlocked(this.__field_data, out string _);
        this.icon.color = unlocked ? Color.white : Color.black;
        this.backgroundLocked.gameObject.SetActive(!unlocked);
        this.backgroundUnlocked.gameObject.SetActive(unlocked);
        if (this.alert != null)
            this.alert.SetActive(SaveManager.__field_Instance.progression.newShopItems.Contains(this.__field_data.GetInternalName()));
        this.RefreshLevel(unlocked);
    }

    public void RefreshLevel(bool isUnlocked)
    {
        if (this.levelsParent == null) return;
        for (int i = 0; i < this.levelsParent.childCount; i++)
        {
            Transform child = this.levelsParent.GetChild(i);
            child.gameObject.SetActive(i < this.__field_data.GetMaxLevel());
            child.GetChild(0).gameObject.SetActive(this.__field_data.GetLevel() > i);
            if (!isUnlocked) child.gameObject.SetActive(false);
        }
    }
}

public partial class ShopItemData
{
    public int GetLevel()
    {
        return SaveManager.__field_Instance.progression.shopItems[this.eShopItem];
    }

    public bool CanBuy()
    {
        if (this.IsMaxLevel()) return false;
        return SaveManager.__field_Instance.progression.silver >= this.GetPrice();
    }
}

public partial class MyButtonShop
{
    public override void StartHover()
    {
        if (this.shopContainer == null) return;
        if (this.shopContainer.__field_data == null) return;
        MyButtonShop.A_Select?.Invoke(this.shopContainer);
    }

    public override void OnClick()
    {
        if (this.shopContainer == null) return;
        if (this.shopContainer.__field_data == null) return;
        if (this.selectedAtTime > Time.time - 0.15f) return;
        MyButtonShop.A_Clicked?.Invoke(this.shopContainer);
    }
}

public partial class ItemPurchasedUI
{
    public void Close()
    {
        this.StopAllCoroutines();
        this.content.SetActive(false);
        this.ps.Stop();
    }
}

public partial class BanishItem
{
    public void Set(UnlockableBase unlockable)
    {
        this.icon.texture = unlockable.GetIcon();
        this.audioSource.Play();
    }
}

public partial class EffectManager
{
    public void BanishItem(UnlockableBase unlockable)
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.banishFx,
            MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f, Quaternion.identity);
        gameObject.GetComponent<BanishItem>().Set(unlockable);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class TomeInventory
    {
        public void AddMaxedTome(TomeData tomeData)
        {
            this.tomeLevels[tomeData.eTome] = tomeData.GetMaxLevel();
            if (!this.statToTomes.ContainsKey(tomeData.statModifier.stat))
                this.statToTomes.Add(tomeData.statModifier.stat, new HashSet<ETome>());
            this.statToTomes[tomeData.statModifier.stat].Add(tomeData.eTome);
            TomeInventory.A_TomeUpgrade?.Invoke(tomeData.eTome, tomeData.statModifier.stat);
        }

        public int GetTomeLevel(ETome tome)
        {
            return this.tomeLevels.ContainsKey(tome) ? this.tomeLevels[tome] : 0;
        }

        public int GetNumTomes()
        {
            return this.tomeLevels.Count;
        }

        public bool IsMaxLevel(ETome eTome)
        {
            if (!this.tomeLevels.ContainsKey(eTome)) return false;
            return this.tomeLevels[eTome] >= DataManager.Instance.GetTome(eTome).GetMaxLevel();
        }

        public bool HasTome(ETome eTome)
        {
            return this.tomeLevels.ContainsKey(eTome);
        }
    }

    public static partial class RunUnlockables
    {
        public static void BanishItem(ItemData unlockable)
        {
            RunUnlockables.banishedItems.Add(unlockable);
            if (unlockable == null) return;
            List<ItemData> list = RunUnlockables.availableItems[unlockable.rarity];
            if (list.Contains(unlockable)) RunUnlockables.availableItems[unlockable.rarity].Remove(unlockable);
        }

        public static void BanishUpgradable(UnlockableBase upgradable)
        {
            RunUnlockables.banishedUpgradables.Add(upgradable);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponInventory
    {
        public void AddWeapon(WeaponData weaponData, List<StatModifier> upgradeOffer)
        {
            if (ChallengesTracker.HasChallengeModifier("no_weapons")) return;
            if (weaponData == null) return;
            if (!this.weapons.ContainsKey(weaponData.eWeapon))
                this.weapons.Add(weaponData.eWeapon, new WeaponBase(DataManager.Instance.GetWeapon(weaponData.eWeapon)));
            else
                this.weapons[weaponData.eWeapon].Upgrade(upgradeOffer);
            this.CheckMaxed();
            if (weaponData.hasCrosshair) this.hasAimableWeapon = true;
            WeaponInventory.A_WeaponAdded?.Invoke(this.weapons[weaponData.eWeapon]);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class UpgradeData
    {
        public StatModifier GetRandomModifier(StatModifier randomModifier, float multiplier)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.stat = randomModifier.stat;
            statModifier.modification = (float)Math.Round(randomModifier.modification * multiplier, 2, MidpointRounding.ToEven);
            statModifier.modifyType = randomModifier.modifyType;
            return statModifier;
        }
    }
}
