using System.Linq;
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
using System.Collections;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5138

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShopContainer : MonoBehaviour
{
    public RawImage icon; // 0x20
    [global::System.NonSerialized] public ShopItemData __field_data; // 0x28
    public Transform levelsParent; // 0x30
    public GameObject backgroundLocked; // 0x38
    public GameObject backgroundUnlocked; // 0x40
    public GameObject alert; // 0x48
    public ShopItemData data
    {
        // RVA: 0x375D50 VA: 0x180375D50
        get
        {
            return this.__field_data;
        }
        // RVA: 0x375D60 VA: 0x180375D60
        set
        {
            this.__field_data = value;
        }
    }
    // RVA: 0x375220 VA: 0x180375220
    public void Awake()
    {
        ShopWindow.A_LevelChanged += this.OnShopItemLevelChanged;
        MyButtonShop.A_Select += this.OnButtonSelect;
    }
    // RVA: 0x375440 VA: 0x180375440
    public void OnButtonSelect(ShopContainer shopBtn)
    {
        if (shopBtn != this || this.__field_data == null || SaveManager.__field_Instance == null) return;
        if (SaveManager.__field_Instance.progression.newShopItems.Remove(this.__field_data.GetInternalName())) this.alert.SetActive(false);
    }
    // RVA: 0x375670 VA: 0x180375670
    public void OnDestroy()
    {
        ShopWindow.A_LevelChanged -= this.OnShopItemLevelChanged;
    }
    // RVA: 0x375A90 VA: 0x180375A90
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
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x375880 VA: 0x180375880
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
    // RVA: 0x3757A0 VA: 0x1803757A0
    public void OnShopItemLevelChanged(ShopContainer shopContainer)
    {
        string num1 = default;
        if (shopContainer == null)
        {
            throw new NullReferenceException();
        }
        ShopItemData shopItemData1 = this.__field_data;
        ShopItemData shopItemData2 = shopContainer.__field_data;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (shopItemData2 == shopItemData1)
        {
            ShopItemData shopItemData3 = shopContainer.__field_data;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(shopItemData3, out num1);
            this.RefreshLevel(flag2);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopContainer() : base()
    {
        {} return;
    }
}
