using System.Collections;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4958

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InventoryHud : MonoBehaviour
{
    public GameObject itemContainerPrefab; // 0x20
    public Transform weaponParent; // 0x28
    public Transform tomeParent; // 0x30
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> weaponContainers; // 0x38
    [global::System.NonSerialized] public List<InventoryItemPrefabUI> tomeContainers; // 0x40
    // RVA: 0x538AF0 VA: 0x180538AF0
    public void Start()
    {
        this.Refresh();
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<ETome, EStat> action21 = TomeInventory.A_TomeUpgrade;
        Action<ETome, EStat> action22 = new Action<ETome, EStat>(this.OnTomeAdded);
        Delegate delegate2 = Delegate.Combine(action21, action22);
        if (delegate2 != null)
        {
            Action<ETome, EStat> action23 = delegate2 as Action<ETome, EStat>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            TomeInventory.A_TomeUpgrade = action23;
            Action<ETome, EStat> action24 = delegate2 as Action<ETome, EStat>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            TomeInventory.A_TomeUpgrade = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInit);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action17 = delegate3 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate3 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x538170 VA: 0x180538170
    public void OnDestroy()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<ETome, EStat> action21 = TomeInventory.A_TomeUpgrade;
        Action<ETome, EStat> action22 = new Action<ETome, EStat>(this.OnTomeAdded);
        Delegate delegate2 = Delegate.Remove(action21, action22);
        if (delegate2 != null)
        {
            Action<ETome, EStat> action23 = delegate2 as Action<ETome, EStat>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            TomeInventory.A_TomeUpgrade = action23;
            Action<ETome, EStat> action24 = delegate2 as Action<ETome, EStat>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            TomeInventory.A_TomeUpgrade = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInit);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action17 = delegate3 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate3 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x5384A0 VA: 0x1805384A0
    public void OnInventoryInit(PlayerInventory obj)
    {
        this.Refresh(); return;
    }
    // RVA: 0x5384B0 VA: 0x1805384B0
    public void Refresh()
    {
        if (MyPlayer.Instance == null) return;
        if (MyPlayer.Instance.inventory == null) return;
        List<ETome> tomeList = MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys.ToList();
        List<WeaponBase> weaponList = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        int availableWeaponSlots = InventoryUtility.GetNumAvailableWeaponSlots();
        int availableTomeSlots = InventoryUtility.GetNumAvailableTomeSlots();
        int maxWeaponSlots = InventoryUtility.GetNumMaxWeaponSlots();
        int maxTomeSlots = InventoryUtility.GetNumMaxTomeSlots();
        int shownWeaponSlots = Math.Max(weaponList.Count, availableWeaponSlots);
        int shownTomeSlots = Math.Max(tomeList.Count, availableTomeSlots);
        int weaponCount = Math.Max(weaponList.Count, maxWeaponSlots);
        int tomeCount = Math.Max(tomeList.Count, maxTomeSlots);

        for (int i = 0; i < weaponCount; i++)
        {
            if (i >= this.weaponContainers.Count)
            {
                this.weaponContainers.Add(UnityEngine.Object
                    .Instantiate(this.itemContainerPrefab, this.weaponParent)
                    .GetComponent<InventoryItemPrefabUI>());
            }
            InventoryItemPrefabUI container = this.weaponContainers[i];
            container.gameObject.SetActive(true);
            if (i >= shownWeaponSlots)
            {
                container.gameObject.SetActive(false);
            }
            else if (i < weaponList.Count)
            {
                container.SetItem(weaponList[i].weaponData);
            }
            else
            {
                container.SetItem(null);
            }
        }

        for (int j = 0; j < tomeCount; j++)
        {
            if (j >= this.tomeContainers.Count)
            {
                this.tomeContainers.Add(UnityEngine.Object
                    .Instantiate(this.itemContainerPrefab, this.tomeParent)
                    .GetComponent<InventoryItemPrefabUI>());
            }
            InventoryItemPrefabUI container = this.tomeContainers[j];
            container.gameObject.SetActive(true);
            if (j >= shownTomeSlots)
            {
                container.gameObject.SetActive(false);
            }
            else if (j < tomeList.Count)
            {
                container.SetItem(DataManager.Instance.GetTome(tomeList[j]));
            }
            else
            {
                container.SetItem(null);
            }
        }
        UiUtility.RebuildUi(this.transform);
    }
    // RVA: 0x5384A0 VA: 0x1805384A0
    public void OnTomeAdded(ETome eTome, EStat obj)
    {
        this.Refresh(); return;
    }
    // RVA: 0x5384A0 VA: 0x1805384A0
    public void OnWeaponAdded(WeaponBase obj)
    {
        this.Refresh(); return;
    }
    // RVA: 0x538E30 VA: 0x180538E30
    public InventoryHud() : base()
    {
        List<InventoryItemPrefabUI> list11 = new List<InventoryItemPrefabUI>();
        this.weaponContainers = list11;
        List<InventoryItemPrefabUI> list12 = new List<InventoryItemPrefabUI>();
        this.tomeContainers = list12;
        {} return;
    }
}
