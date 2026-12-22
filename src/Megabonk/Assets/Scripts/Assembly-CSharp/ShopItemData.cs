using System.Collections;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5211

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.ShopItems;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShopItemData : UnlockableBase
{
    public EShopItem eShopItem; // 0x50
    public Texture icon; // 0x58
    public int maxLevel = 5; // 0x60
    public MyAchievement unlockRequirement; // 0x68
    public bool canRefund = true; // 0x70
    public float value; // 0x74
    public int sortingOrder; // 0x78
    public int linearIncrease; // 0x7c
    public float exponentialMultiplier; // 0x80
    // RVA: 0x381660 VA: 0x180381660 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x3771D0 VA: 0x1803771D0 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.unlockRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x38EB20 VA: 0x18038EB20 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        return LocalizationUtility.GetLocalizedString("Unlockables", "SHOP_ITEM"); /* tail */
    }
    // RVA: 0x38E7F0 VA: 0x18038E7F0 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(EShopItem);
        EShopItem eShopItem1 = this.eShopItem;
        string text1 = (eShopItem1).ToString();
        return text1;
    }
    // RVA: 0x38E850 VA: 0x18038E850
    public int GetLevelPrice(int level)
    {
        if (level == 0)
        {
            int num1 = this.price;
            return num1;
        }
        float real1 = Mathf.Pow(this.exponentialMultiplier, (float)(level));
        float real2 = real1 * (float)(this.price);
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real3 = Math.Round((double)(real2));
        int num2 = this.linearIncrease;
        return (real3 >= -2147483648d && real3 < 2147483648d ? unchecked((int)real3) : int.MinValue) + level * num2;
    }
    // RVA: 0x38EAC0 VA: 0x18038EAC0 Slot: 7
    public override int GetPrice()
    {
        int num1 = this.GetLevel();
        return this.GetLevelPrice(num1); /* tail */
    }
    // RVA: 0x38EAF0 VA: 0x18038EAF0
    public int GetRefundPrice()
    {
        int num1 = this.GetLevel();
        return this.GetLevelPrice((num1 - 0x1)); /* tail */
    }
    // RVA: 0x38E8F0 VA: 0x18038E8F0
    public int GetLevel()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.progression == null)
            {
                obj2 = saveManager1.progression;
            }
            else
            {
                Dictionary<EShopItem, int> dictionary21 = saveManager1.progression.shopItems;
                if (dictionary21 == null)
                {
                    obj2 = saveManager1.progression;
                }
                else
                {
                    return dictionary21[this.eShopItem];
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x38EB70 VA: 0x18038EB70
    public bool IsMaxLevel() => SaveManager.__field_Instance.progression.shopItems[this.eShopItem] >= this.GetMaxLevel();
    // RVA: 0x38E590 VA: 0x18038E590
    public bool CanBuy()
    {
        if (this.IsMaxLevel())
        {
            return false;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.progression == null)
            {
                ProgressionSaveFile progressionSaveFile1 = saveManager1.progression;
            }
            else
            {
                int num1 = saveManager1.progression.silver;
                int num2 = this.GetPrice();
                return num1 >= num2;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x38E670 VA: 0x18038E670
    public bool CanRefund()
    {
        if (this.canRefund)
        {
            int num1 = this.GetLevel();
            return num1 > 0;
        }
        return false;
    }
    // RVA: 0x38E9B0 VA: 0x18038E9B0
    public int GetMaxLevel()
    {
        string slot;
        if (this.eShopItem == EShopItem.Weapons) slot = "a_weaponSlots";
        else if (this.eShopItem == EShopItem.Tomes) slot = "a_tomeSlots";
        else return this.maxLevel;
        return (MyAchievements.IsUnlockedInternalNameAch(slot) ? 1 : 0) + (MyAchievements.IsUnlockedInternalNameAch(slot + "2") ? 1 : 0);
    }
    // RVA: 0x38E6A0 VA: 0x18038E6A0 Slot: 13
    public override int CompareTo(UnlockableBase other)
    {
        if (other is ShopItemData o)
        {
            int c = this.sortingOrder.CompareTo(o.sortingOrder);
            if (c != 0) return c;
        }
        return this.GetPrice().CompareTo(other.GetPrice());
    }
    // RVA: 0x38ED50 VA: 0x18038ED50
    public ShopItemData() : base()
    {
        this.exponentialMultiplier = 1.0f;
    }
}
