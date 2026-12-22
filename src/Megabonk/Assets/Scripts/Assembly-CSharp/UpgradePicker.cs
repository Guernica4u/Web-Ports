using System.Linq;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts._Data.Tomes;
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
        object obj13;
        UpgradeButton[] upgradeButtonArray2;
        this.banishCooldownOverAtTime = 0.0f;
        float real1 = Time.time;
        this.openedAtTime = real1;
        this.encounterType = encounterType;
        this.numUpgrades = 0;
        if (this.buttons != null)
        {
            goto L_180561d8d;
        }
        var obj7 = this.buttons;
        L_180561d80:
        throw new NullReferenceException();
        L_180561d8d:
        int num1 = 0;
        UpgradeButton[] upgradeButtonArray1 = this.buttons;
        while (!(num1 >= upgradeButtonArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(upgradeButtonArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            long num2 = unchecked((long)(int)(num1));
            UpgradeButton upgradeButton1 = upgradeButtonArray1[num2];
            if (upgradeButton1 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = upgradeButton1.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            num1 += 1;
        }
        if (unchecked((int)(encounterType)) != 0)
        {
            goto L_180561d8f;
        }
        List<IUpgradable> list11 = InventoryUtility.GetRandomUpgrades();
        if (list11 != null)
        {
            goto L_180561d91;
        }
        throw new NullReferenceException();
        L_180561d91:
        List<IUpgradable> list12 = list11;
        int num3 = 0;
        while (!(num3 >= global::WebPort.Raw.L(list12)._size))
        {
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num3)) >= unchecked((uint)(this.buttons.Length)))
            {
                upgradeButtonArray2 = this.buttons;
                throw new IndexOutOfRangeException();
            }
            long num4 = unchecked((long)(int)(num3));
            UpgradeButton upgradeButton2 = this.buttons[num4];
            if (upgradeButton2 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = upgradeButton2.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(true);
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num3)) >= unchecked((uint)(this.buttons.Length)))
            {
                upgradeButtonArray2 = this.buttons;
                throw new IndexOutOfRangeException();
            }
            UpgradeButton upgradeButton3 = this.buttons[unchecked((long)(int)(num3))];
            IUpgradable upgradable1 = list12[num3];
            if (upgradeButton3 == null)
            {
                throw new NullReferenceException();
            }
            upgradeButton3.SetUpgrade(upgradable1);
            this.numUpgrades += 1;
            num3 += 1;
        }
        L_180561d6b:
        TabsExplicitNavigation tabsExplicitNavigation1 = this.tabsExplicitNavigation;
        if (tabsExplicitNavigation1 == null)
        {
            throw new NullReferenceException();
        }
        tabsExplicitNavigation1.Refresh();
        return;
        throw new NullReferenceException();
        L_180561d8f:
        if (encounterType == EEncounter.Moai)
        {
            object obj26;
            object obj27;
            int num5 = this.moaiLuckMode;
            List<ItemData> list13 = InventoryUtility.GetRandomItemsMoai(num5);
            if (list13 != null)
            {
                if (!(global::WebPort.Raw.L(list13)._size <= 0))
                {
                    int num6 = 0;
                    List<ItemData> list14 = list13;
                    while (!(num6 >= global::WebPort.Raw.L(list14)._size))
                    {
                        if (this.buttons == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (unchecked((uint)(num6)) >= unchecked((uint)(this.buttons.Length)))
                        {
                            upgradeButtonArray2 = this.buttons;
                            throw new IndexOutOfRangeException();
                        }
                        long num7 = unchecked((long)(int)(num6));
                        UpgradeButton upgradeButton4 = this.buttons[num7];
                        if (upgradeButton4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        GameObject gameObject3 = upgradeButton4.gameObject;
                        if (gameObject3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        gameObject3.SetActive(true);
                        if (this.buttons == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (unchecked((uint)(num6)) >= unchecked((uint)(this.buttons.Length)))
                        {
                            upgradeButtonArray2 = this.buttons;
                            throw new IndexOutOfRangeException();
                        }
                        UpgradeButton upgradeButton5 = this.buttons[unchecked((long)(int)(num6))];
                        ItemData itemData1 = list14[num6];
                        if (upgradeButton5 == null)
                        {
                            throw new NullReferenceException();
                        }
                        upgradeButton5.SetItem(itemData1);
                        this.numUpgrades += 1;
                        num6 += 1;
                    }
                    goto L_180561d6b;
                }
            }
            if (this.levelupScreen == null)
            {
                throw new NullReferenceException();
            }
            if (UiManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 == null)
            {
                throw new NullReferenceException();
            }
            LevelupScreen levelupScreen1 = this.levelupScreen;
            encounterWindows1.RewardFinished();
            if (levelupScreen1.upgradePicker == null)
            {
                throw new NullReferenceException();
            }
            levelupScreen1.upgradePicker.StopBanishMode();
            return;
        }
        if (encounterType != EEncounter.ShadyGuy)
        {
            goto L_180561d6b;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
        InteractableShadyGuy interactableShadyGuy1 = InteractableShadyGuy.currentlyInteracting;
        if (interactableShadyGuy1 == null)
        {
            throw new NullReferenceException();
        }
        InteractableShadyGuy interactableShadyGuy2 = InteractableShadyGuy.currentlyInteracting;
        if (interactableShadyGuy1.items == null)
        {
            throw new NullReferenceException();
        }
        List<int> list16 = InteractableShadyGuy.currentlyInteracting.prices;
        List<ItemData> list17 = interactableShadyGuy1.items;
        int num8 = 0;
        while (!(num8 >= global::WebPort.Raw.L(list17)._size))
        {
            object obj42;
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num8)) >= unchecked((uint)(this.buttons.Length)))
            {
                upgradeButtonArray2 = this.buttons;
                throw new IndexOutOfRangeException();
            }
            long num9 = unchecked((long)(int)(num8));
            UpgradeButton upgradeButton6 = this.buttons[num9];
            if (upgradeButton6 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject4 = upgradeButton6.gameObject;
            if (gameObject4 == null)
            {
                throw new NullReferenceException();
            }
            gameObject4.SetActive(true);
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num8)) >= unchecked((uint)(this.buttons.Length)))
            {
                UpgradeButton[] upgradeButtonArray3 = this.buttons;
                throw new IndexOutOfRangeException();
            }
            UpgradeButton upgradeButton7 = this.buttons[unchecked((long)(int)(num8))];
            ItemData itemData2 = list17[num8];
            if (list16 == null)
            {
                throw new NullReferenceException();
            }
            int num10 = list16[num8];
            if (upgradeButton7 == null)
            {
                throw new NullReferenceException();
            }
            upgradeButton7.canAfford = true;
            upgradeButton7.SetItem(itemData2);
            upgradeButton7.price = num10;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            float real2 = myPlayer1.inventory.__field_gold;
            bool flag1 = (real2 >= (float)(num10)) == true;
            upgradeButton7.canAfford = (real2 >= (float)(num10)) == true;
            if (upgradeButton7.overlayCantAfford == null)
            {
                obj42 = myPlayer1.inventory;
                var obj43 = upgradeButton7.overlayCantAfford;
                float real3 = (float)(num10);
                throw new NullReferenceException();
            }
            upgradeButton7.overlayCantAfford.SetActive(!(flag1));
            object obj44 = (object)(num10);
            TextMeshProUGUI textMeshProUgui1 = upgradeButton7.t_level;
            string text1 = string.Format("<color=white><sprite name=gold> {0:N0}", obj44);
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui1.text = text1;
            this.numUpgrades += 1;
            num8 += 1;
        }
        goto L_180561d6b;
        L_180561d90:
        L_180561d86:
        throw new NullReferenceException();
        L_180561d8c:
        throw new IndexOutOfRangeException();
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
        unsafe
        {
            object obj3;
            if (this.__field_banishMode)
            {
                RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                RunUnlockables.BanishItem(itemData);
                if (this.levelupScreen == null)
                {
                    obj3 = this.levelupScreen;
                }
                else
                {
                    this.levelupScreen.Banish();
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        obj3 = EffectManager.Instance;
                    }
                    else
                    {
                        EffectManager.Instance.BanishItem(itemData); return;
                    }
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj5;
                    if (myPlayer1.inventory == null)
                    {
                        obj5 = myPlayer1.inventory;
                    }
                    else if (itemData == null)
                    {
                        obj5 = myPlayer1.inventory;
                    }
                    else
                    {
                        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            obj5 = myPlayer1.inventory;
                        }
                        else
                        {
                            object obj9;
                            itemInventory1.AddItem(itemData.eItem);
                            if (this.encounterType == EEncounter.ShadyGuy)
                            {
                                Action action1 = UpgradePicker.A_ShadyGuyDone;
                                if (action1 != null)
                                {
                                    action1.Invoke();
                                }
                            }
                            if (this.levelupScreen == null)
                            {
                                obj9 = this.levelupScreen;
                            }
                            else if (UiManager.Instance == null)
                            {
                                obj5 = UiManager.Instance;
                                obj9 = this.levelupScreen;
                            }
                            else
                            {
                                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                                if (encounterWindows1 == null)
                                {
                                    obj5 = UiManager.Instance;
                                    obj9 = this.levelupScreen;
                                }
                                else
                                {
                                    LevelupScreen levelupScreen1 = this.levelupScreen;
                                    encounterWindows1.RewardFinished();
                                    if (levelupScreen1.upgradePicker == null)
                                    {
                                        obj3 = levelupScreen1.upgradePicker;
                                    }
                                    else
                                    {
                                        levelupScreen1.upgradePicker.StopBanishMode(); return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x561130 VA: 0x180561130
    public int GetNumUpgrades()
    {
        return this.numUpgrades;
    }
    // RVA: 0x561DA0 VA: 0x180561DA0
    public void StartBanishMode()
    {
        if (this.banisModeOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.banisModeOverlay.SetActive(true);
        this.__field_banishMode = true;
    }
    // RVA: 0x561110 VA: 0x180561110
    public void Banish()
    {
        if (this.levelupScreen == null)
        {
            throw new NullReferenceException();
        }
        this.levelupScreen.Banish(); return;
    }
    // RVA: 0x561DD0 VA: 0x180561DD0
    public void StopBanishMode()
    {
        float real1 = Time.time;
        this.banishCooldownOverAtTime = real1 + 0.5f;
        if (this.banisModeOverlay != null)
        {
            goto L_180561e5a;
        }
        var obj3 = this.banisModeOverlay;
        L_180561e59:
        throw new NullReferenceException();
        L_180561e5a:
        this.banisModeOverlay.SetActive(false);
        this.__field_banishMode = false;
        if (this.buttons == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        UpgradeButton[] upgradeButtonArray1 = this.buttons;
        while (!(num1 >= upgradeButtonArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(upgradeButtonArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            UpgradeButton upgradeButton1 = upgradeButtonArray1[unchecked((long)(int)(num1))];
            if (upgradeButton1 == null)
            {
                throw new NullReferenceException();
            }
            if (upgradeButton1.banishOverlay == null)
            {
                throw new NullReferenceException();
            }
            upgradeButton1.banishOverlay.SetActive(false);
            num1 += 1;
        }
        return;
        L_180561e53:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x561E60 VA: 0x180561E60
    public void Update()
    {
        this.KeyboardInput();
        if (!(this.__field_banishMode))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
        {
            return;
        }
        this.StopBanishMode(); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UpgradePicker() : base()
    {
        {} return;
    }
}
