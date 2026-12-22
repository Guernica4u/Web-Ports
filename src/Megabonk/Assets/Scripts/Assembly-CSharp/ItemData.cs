using System.Collections;
using System.Collections.Generic;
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
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5197

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class ItemData : UnlockableBase
{
    public bool inItemPool = true; // 0x50
    public EItem eItem; // 0x54
    public Texture icon; // 0x58
    public EItemRarity rarity; // 0x60
    public MyAchievement unlockRequirement; // 0x68
    public int maxAmount; // 0x70
    public int maxAmountPerRun; // 0x74
    public int itemTickPriority; // 0x78
    [global::System.NonSerialized] public ItemBase dummyItem; // 0x80
    // RVA: 0x38A740 VA: 0x18038A740 Slot: 5
    public override string GetName()
    {
        if (this.localizedName == null)
        {
            throw new NullReferenceException();
        }
        return this.localizedName.GetLocalizedString(); /* tail */
    }
    // RVA: 0x38A650 VA: 0x18038A650 Slot: 6
    public override string GetDescription()
    {
        if (this.dummyItem == null)
        {
            throw new NullReferenceException();
        }
        string text1 = this.dummyItem.GetDescription(this.localizedDescription);
        return text1;
    }
    // RVA: 0x38A760 VA: 0x18038A760
    public string GetShortDescription()
    {
        string text1 = this.GetDescription();
        return text1;
    }
    // RVA: 0x38A690 VA: 0x18038A690
    public ItemBase GetDummyItem()
    {
        if (this.dummyItem != null)
        {
            return this.dummyItem;
        }
        ItemBase itemBase1 = ItemFactory.CreateItem(this.eItem, null);
        this.dummyItem = itemBase1;
        return this.dummyItem;
    }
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
    // RVA: 0x38A780 VA: 0x18038A780 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "ITEM", "Item", true);
        return text1;
    }
    // RVA: 0x38A6E0 VA: 0x18038A6E0 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(EItem);
        EItem eItem1 = this.eItem;
        string text1 = (eItem1).ToString();
        return text1;
    }
    // RVA: 0x38A5E0 VA: 0x18038A5E0
    public Color GetColor()
    {
        Color __ret = default;
        EItemRarity eItemRarity1 = this.rarity;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = MyColorUtility.GetItemRarityColor(eItemRarity1);
        __ret = color1;
        return __ret;
    }
    // RVA: 0x38A4B0 VA: 0x18038A4B0 Slot: 13
    public override int CompareTo(UnlockableBase other)
    {
        int c = this.rarity.CompareTo(((ItemData)other).rarity);
        return c != 0 ? c : this.GetPrice().CompareTo(other.GetPrice());
    }
    // RVA: 0x38A7F0 VA: 0x18038A7F0
    public ItemData() : base()
    {
    }
}
