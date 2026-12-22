using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5001

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.UI;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class UpgradeInventoryUI : MonoBehaviour
{
    public GameObject itemContainerPrefab; // 0x20
    public Transform weaponParent; // 0x28
    public Transform tomeParent; // 0x30
    public Transform itemParent; // 0x38
    public Transform banishedItemsParent; // 0x40
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> weaponContainers; // 0x48
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> tomeContainers; // 0x50
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> itemContainers; // 0x58
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> banishedItemContainers; // 0x60
    // RVA: 0x55FE40 VA: 0x18055FE40
    public void OnEnable()
    {
        this.Refresh(); return;
    }
    // RVA: 0x55FE50 VA: 0x18055FE50
    public void Refresh()
    {
        PlayerInventory inv = MyPlayer.Instance.inventory;
        List<WeaponBase> weapons = inv.weaponInventory.weapons.Values.ToList();
        List<ETome> tomes = inv.tomeInventory.tomeLevels.Keys.ToList();
        List<EItem> items = inv.itemInventory.items.Keys.ToList();
        int weaponSlots = Mathf.Max(InventoryUtility.GetNumAvailableWeaponSlots(), weapons.Count), tomeSlots = Mathf.Max(InventoryUtility.GetNumAvailableTomeSlots(), tomes.Count);
        for (int i = 0; i < 4; i++)
        {
            InventoryItemPrefabUI w = this.Slot(this.weaponContainers, i, this.weaponParent), t = this.Slot(this.tomeContainers, i, this.tomeParent);
            if (i < weaponSlots) w.SetItem(i < weapons.Count ? weapons[i].weaponData : (UnlockableBase)null); else w.SetUnavailable();
            if (i < tomeSlots) t.SetItem(i < tomes.Count ? DataManager.Instance.GetTome(tomes[i]) : (UnlockableBase)null); else t.SetUnavailable();
        }
        foreach (InventoryItemPrefabUI c in this.itemContainers) c.gameObject.SetActive(false);
        for (int i = 0; i < items.Count; i++) this.Slot(this.itemContainers, i, this.itemParent).SetItem(items[i]);
        if (this.banishedItemsParent != null)
        {
            bool any = RunUnlockables.banishedItems != null && RunUnlockables.banishedItems.Count != 0;
            this.banishedItemsParent.gameObject.SetActive(any);
            if (any)
            {
                foreach (InventoryItemPrefabUI c in this.banishedItemContainers) c.gameObject.SetActive(false);
                int n = 0;
                foreach (ItemData d in RunUnlockables.banishedItems)
                {
                    InventoryItemPrefabUI c = this.Slot(this.banishedItemContainers, n++, this.banishedItemsParent);
                    c.SetItem(d);
                    c.SetBanished();
                }
            }
        }
        UiUtility.RebuildUi(this.transform);
        this.Invoke("Rebuild", 0.01f);
    }
    // RVA: 0x374320 VA: 0x180374320
    public void Rebuild()
    {
        Transform transform1 = this.transform;
        UiUtility.RebuildUi(transform1); return;
    }
    // RVA: 0x560AD0 VA: 0x180560AD0
    public UpgradeInventoryUI() : base()
    {
        List<InventoryItemPrefabUI> list11 = new List<InventoryItemPrefabUI>();
        this.weaponContainers = list11;
        List<InventoryItemPrefabUI> list12 = new List<InventoryItemPrefabUI>();
        this.tomeContainers = list12;
        List<InventoryItemPrefabUI> list13 = new List<InventoryItemPrefabUI>();
        this.itemContainers = list13;
        List<InventoryItemPrefabUI> list14 = new List<InventoryItemPrefabUI>();
        this.banishedItemContainers = list14;
        {} return;
    }
}
