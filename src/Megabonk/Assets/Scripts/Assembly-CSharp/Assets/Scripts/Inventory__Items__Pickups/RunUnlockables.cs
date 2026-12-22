using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data.ShopItems;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5546

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public static partial class RunUnlockables
    {
        public static HashSet<ItemData> banishedItems; // static @0x0
        public static HashSet<UnlockableBase> banishedUpgradables; // static @0x8
        public static Dictionary<EItemRarity, List<ItemData>> availableItems; // static @0x10
        public static Dictionary<EItem, int> numItemsPickedupThisRun; // static @0x18
        public static Action A_Inited; // static @0x20
        public static int maxOverpoweredLamps; // static @0x28
        public static int maxAnvils; // static @0x2c
        // RVA: 0x42E3A0 VA: 0x18042E3A0
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(RunUnlockables.OnNewRunStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action11 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action12 = new Action<MyAchievement>(RunUnlockables.OnAchievementUnlocked);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<MyAchievement> action13 = delegate2 as Action<MyAchievement>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action13;
                Action<MyAchievement> action14 = delegate2 as Action<MyAchievement>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(RunUnlockables.OnItemAdded);
            Delegate delegate3 = Delegate.Combine(action15, action16);
            if (delegate3 != null)
            {
                Action<EItem> action17 = delegate3 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate3 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            Action<EItem, bool> action21 = ItemInventory.A_ItemRemoved;
            Action<EItem, bool> action22 = new Action<EItem, bool>(RunUnlockables.OnItemRemoved);
            Delegate delegate4 = Delegate.Combine(action21, action22);
            if (delegate4 != null)
            {
                Action<EItem, bool> action23 = delegate4 as Action<EItem, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemRemoved = action23;
                Action<EItem, bool> action24 = delegate4 as Action<EItem, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemRemoved = null;
            }
        }
        // RVA: 0x42DF70 VA: 0x18042DF70
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(RunUnlockables.OnNewRunStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action11 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action12 = new Action<MyAchievement>(RunUnlockables.OnAchievementUnlocked);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<MyAchievement> action13 = delegate2 as Action<MyAchievement>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action13;
                Action<MyAchievement> action14 = delegate2 as Action<MyAchievement>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(RunUnlockables.OnItemAdded);
            Delegate delegate3 = Delegate.Remove(action15, action16);
            if (delegate3 != null)
            {
                Action<EItem> action17 = delegate3 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate3 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            Action<EItem, bool> action21 = ItemInventory.A_ItemRemoved;
            Action<EItem, bool> action22 = new Action<EItem, bool>(RunUnlockables.OnItemRemoved);
            Delegate delegate4 = Delegate.Remove(action21, action22);
            if (delegate4 != null)
            {
                Action<EItem, bool> action23 = delegate4 as Action<EItem, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemRemoved = action23;
                Action<EItem, bool> action24 = delegate4 as Action<EItem, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemRemoved = null;
            }
        }
        // RVA: 0x42F000 VA: 0x18042F000
        public static void OnNewRunStarted()
        {
            banishedItems = new HashSet<ItemData>();
            banishedUpgradables = new HashSet<UnlockableBase>();
            numItemsPickedupThisRun = new Dictionary<EItem, int>();
            availableItems = new Dictionary<EItemRarity, List<ItemData>>();
            foreach (EItemRarity r in Enum.GetValues(typeof(EItemRarity))) availableItems[r] = new List<ItemData>();
            foreach (ItemData i in DataManager.Instance.unsortedItems) if (MyAchievements.IsAvailable(i) && i.inItemPool) AddItemToPool(i);
            A_Inited?.Invoke();
        }
        // RVA: 0x42F620 VA: 0x18042F620
        public static void Testing()
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            RunUnlockables.OnNewRunStarted(); return;
        }
        // RVA: 0x42DBA0 VA: 0x18042DBA0
        public static void AddItemToPool(ItemData item)
        {
            if (!availableItems.ContainsKey(item.rarity)) availableItems.Add(item.rarity, new List<ItemData>());
            availableItems[item.rarity].Add(item);
        }
        // RVA: 0x42E7D0 VA: 0x18042E7D0
        public static void OnItemAdded(EItem eItem)
        {
            if (!numItemsPickedupThisRun.ContainsKey(eItem)) numItemsPickedupThisRun[eItem] = 0;
            numItemsPickedupThisRun[eItem]++;
            int maxAmount = DataManager.Instance.GetItem(eItem).maxAmount;
            int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(eItem);
            // a full stack takes the item out of the pool
            if (maxAmount > 0 && amount >= maxAmount)
            {
                ItemData item = DataManager.Instance.GetItem(eItem);
                if (availableItems[item.rarity].Contains(item)) availableItems[item.rarity].Remove(item);
            }
            int maxAmountPerRun = DataManager.Instance.GetItem(eItem).maxAmountPerRun;
            if (maxAmountPerRun <= 0) return;
            if (numItemsPickedupThisRun[eItem] < maxAmountPerRun) return;
            ItemData picked = DataManager.Instance.GetItem(eItem);
            if (availableItems[picked.rarity].Contains(picked)) availableItems[picked.rarity].Remove(picked);
            MyLogger.Log("Removed from pool: " + picked.eItem.ToString() + ", amount: " + numItemsPickedupThisRun[eItem].ToString() + "/" + maxAmountPerRun.ToString());
        }
        // RVA: 0x42EE00 VA: 0x18042EE00
        public static void OnItemRemoved(EItem eItem, bool whatever)
        {
            int maxAmount = DataManager.Instance.GetItem(eItem).maxAmount;
            int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(eItem);
            if (maxAmount <= 0) return;
            // only when the last copy is gone does the item return to the pool
            if (amount != maxAmount - 1) return;
            ItemData item = DataManager.Instance.GetItem(eItem);
            if (availableItems[item.rarity].Contains(item)) return;
            availableItems[item.rarity].Add(item);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnAchievementUnlocked(MyAchievement ach)
        {
        }
        // RVA: 0x42DDA0 VA: 0x18042DDA0
        public static void BanishItem(ItemData unlockable)
        {
            RunUnlockables.banishedItems.Add(unlockable);
            if (unlockable == null) return;
            List<ItemData> list = RunUnlockables.availableItems[unlockable.rarity];
            if (list.Contains(unlockable)) RunUnlockables.availableItems[unlockable.rarity].Remove(unlockable);
        }
        // RVA: 0x42DEF0 VA: 0x18042DEF0
        public static void BanishUpgradable(UnlockableBase upgradable)
        {
            RunUnlockables.banishedUpgradables.Add(upgradable);
        }
        // RVA: 0x42F660 VA: 0x18042F660
        static RunUnlockables()
        {
            Dictionary<EItemRarity, List<ItemData>> dictionary21 = new Dictionary<EItemRarity, List<ItemData>>();
            RunUnlockables.availableItems = dictionary21;
            Dictionary<EItem, int> dictionary22 = new Dictionary<EItem, int>();
            RunUnlockables.numItemsPickedupThisRun = dictionary22;
            RunUnlockables.maxOverpoweredLamps = 2;
            RunUnlockables.maxAnvils = 1;
        }
    }
}
