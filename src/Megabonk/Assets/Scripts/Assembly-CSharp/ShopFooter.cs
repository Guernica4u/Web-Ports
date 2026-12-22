using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5139

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ShopFooter : MonoBehaviour
{
    public TextMeshProUGUI t_title; // 0x20
    public TextMeshProUGUI t_description; // 0x28
    public ShopContainer shopContainer; // 0x30
    public RequirementsContainer requirementsContainer; // 0x38
    public GameObject buy; // 0x40
    public GameObject refund; // 0x48
    // RVA: 0x375E30 VA: 0x180375E30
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
    // RVA: 0x375D70 VA: 0x180375D70
    public void SetLocked(ShopItemData shopItem)
    {
        this.shopContainer.Set(shopItem);
        this.requirementsContainer.Set(shopItem);
    }
    // RVA: 0x375DC0 VA: 0x180375DC0
    public void SetUnlocked(ShopItemData shopItem)
    {
        this.shopContainer.Set(shopItem);
        this.t_description.text = shopItem.GetDescription();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopFooter() : base()
    {
        {} return;
    }
}
