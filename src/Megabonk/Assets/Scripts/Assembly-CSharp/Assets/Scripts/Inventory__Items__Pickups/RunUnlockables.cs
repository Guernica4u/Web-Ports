using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Utility;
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
            foreach (EItemRarity rarity in Enum.GetValues(typeof(EItemRarity)))
                availableItems[rarity] = new List<ItemData>();
            foreach (ItemData item in DataManager.Instance.unsortedItems)
                if (MyAchievements.IsAvailable(item) && item.inItemPool)
                    AddItemToPool(item);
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
            if (!availableItems.TryGetValue(item.rarity, out List<ItemData> list))
                availableItems[item.rarity] = list = new List<ItemData>();
            list.Add(item);
        }
        // RVA: 0x42E7D0 VA: 0x18042E7D0
        public static void OnItemAdded(EItem eItem)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            Dictionary<EItem, int> dictionary21 = RunUnlockables.numItemsPickedupThisRun;
            if (dictionary21 != null)
            {
                if (!((bool)(dictionary21.ContainsKey(eItem))))
                {
                    goto L_18042edf1;
                }
                L_18042e937:
                Dictionary<EItem, int> dictionary22 = RunUnlockables.numItemsPickedupThisRun;
                if (dictionary22 != null)
                {
                    object obj9;
                    var obj7 = (dictionary22[eItem]);
                    object obj8 = obj7;
                    dictionary22[eItem] = (obj7 + 0x1);
                    if (DataManager.Instance == null)
                    {
                        obj9 = DataManager.Instance;
                    }
                    else
                    {
                        ItemData itemData1 = DataManager.Instance.GetItem(eItem);
                        if (itemData1 != null)
                        {
                            int num1 = itemData1.maxAmount;
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer1 = MyPlayer.Instance;
                            if (myPlayer1 != null)
                            {
                                object obj12;
                                if (myPlayer1.inventory == null)
                                {
                                    obj12 = myPlayer1.inventory;
                                }
                                else
                                {
                                    ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                                    if (itemInventory1 == null)
                                    {
                                        obj12 = myPlayer1.inventory;
                                    }
                                    else
                                    {
                                        int num2 = itemInventory1.GetAmount(eItem);
                                        if (!(num1 <= 0))
                                        {
                                            goto L_18042edf3;
                                        }
                                        L_18042eb0b:
                                        if (DataManager.Instance == null)
                                        {
                                            obj9 = DataManager.Instance;
                                        }
                                        else
                                        {
                                            ItemData itemData2 = DataManager.Instance.GetItem(eItem);
                                            if (itemData2 != null)
                                            {
                                                int num3 = itemData2.maxAmountPerRun;
                                                int num4 = num3;
                                                if (num3 <= 0)
                                                {
                                                    return;
                                                }
                                                Dictionary<EItem, int> dictionary23 = RunUnlockables.numItemsPickedupThisRun;
                                                if (dictionary23 != null)
                                                {
                                                    var obj16 = (dictionary23[eItem]);
                                                    if (obj16 < num3)
                                                    {
                                                        return;
                                                    }
                                                    if (DataManager.Instance == null)
                                                    {
                                                        obj9 = DataManager.Instance;
                                                    }
                                                    else
                                                    {
                                                        ItemData itemData3 = DataManager.Instance.GetItem(eItem);
                                                        if (itemData3 != null)
                                                        {
                                                            Dictionary<EItemRarity, List<ItemData>> dictionary24 = RunUnlockables.availableItems;
                                                            if (dictionary24 != null)
                                                            {
                                                                var obj19 = dictionary24[itemData3.rarity];
                                                                if (obj19 != null)
                                                                {
                                                                    if (obj19.Contains(itemData3))
                                                                    {
                                                                        goto L_18042edf5;
                                                                    }
                                                                    L_18042ec7f:
                                                                    string[] textArray1 = new string[6];
                                                                    if (textArray1 != null)
                                                                    {
                                                                        goto L_18042edf7;
                                                                    }
                                                                    L_18042edf0:
                                                                    throw new NullReferenceException();
                                                                    L_18042edf7:
                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 0))
                                                                    {
                                                                        textArray1[0x0] = "Removed from pool: ";
                                                                        Type type1 = typeof(EItem);
                                                                        EItem eItem1 = itemData3.eItem;
                                                                        string text1 = (eItem).ToString();
                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 1))
                                                                        {
                                                                            textArray1[0x1] = text1;
                                                                            if (!(unchecked((uint)(textArray1.Length)) <= 2))
                                                                            {
                                                                                textArray1[0x2] = ", amount: ";
                                                                                Dictionary<EItem, int> dictionary25 = RunUnlockables.numItemsPickedupThisRun;
                                                                                if (dictionary25 == null)
                                                                                {
                                                                                    throw new NullReferenceException();
                                                                                }
                                                                                var obj25 = (dictionary25[eItem]);
                                                                                obj8 = obj25;
                                                                                string text2 = obj8.ToString();
                                                                                if (!(unchecked((uint)(textArray1.Length)) <= 3))
                                                                                {
                                                                                    textArray1[0x3] = text2;
                                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 4))
                                                                                    {
                                                                                        textArray1[0x4] = "/";
                                                                                        string text3 = num4.ToString();
                                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                                                                        {
                                                                                            textArray1[0x5] = text3;
                                                                                            string text4 = string.Concat(textArray1);
                                                                                            object obj29 = null;
                                                                                            return;
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                    throw new IndexOutOfRangeException();
                                                                    goto L_18042edf6;
                                                                    L_18042edf5:
                                                                    Dictionary<EItemRarity, List<ItemData>> dictionary26 = RunUnlockables.availableItems;
                                                                    if (dictionary26 != null)
                                                                    {
                                                                        var obj31 = dictionary26[itemData3.rarity];
                                                                        if (obj31 != null)
                                                                        {
                                                                            bool flag3 = obj31.Remove(itemData3);
                                                                            goto L_18042ec7f;
                                                                        }
                                                                    }
                                                                    L_18042edf6: ;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        goto L_18042edf4;
                                        L_18042edf3:
                                        if (num2 < num1)
                                        {
                                            goto L_18042eb0b;
                                        }
                                        if (DataManager.Instance == null)
                                        {
                                            obj9 = DataManager.Instance;
                                        }
                                        else
                                        {
                                            ItemData itemData4 = DataManager.Instance.GetItem(eItem);
                                            if (itemData4 != null)
                                            {
                                                Dictionary<EItemRarity, List<ItemData>> dictionary27 = RunUnlockables.availableItems;
                                                if (dictionary27 != null)
                                                {
                                                    var obj34 = dictionary27[itemData4.rarity];
                                                    if (obj34 != null)
                                                    {
                                                        if (!(obj34.Contains(itemData4)))
                                                        {
                                                            goto L_18042eb0b;
                                                        }
                                                        Dictionary<EItemRarity, List<ItemData>> dictionary28 = RunUnlockables.availableItems;
                                                        if (dictionary28 != null)
                                                        {
                                                            var obj36 = dictionary28[itemData4.rarity];
                                                            if (obj36 != null)
                                                            {
                                                                bool flag5 = obj36.Remove(itemData4);
                                                                goto L_18042eb0b;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        L_18042edf4: ;
                                    }
                                }
                            }
                        }
                    }
                }
                goto L_18042edf2;
                L_18042edf1:
                Dictionary<EItem, int> dictionary29 = RunUnlockables.numItemsPickedupThisRun;
                if (dictionary29 != null)
                {
                    dictionary29[eItem] = 0;
                    goto L_18042e937;
                }
                L_18042edf2: ;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x42EE00 VA: 0x18042EE00
        public static void OnItemRemoved(EItem eItem, bool whatever)
        {
            object obj3;
            if (DataManager.Instance == null)
            {
                obj3 = DataManager.Instance;
            }
            else
            {
                ItemData itemData1 = DataManager.Instance.GetItem(eItem);
                if (itemData1 != null)
                {
                    int num1 = itemData1.maxAmount;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        object obj6;
                        if (myPlayer1.inventory == null)
                        {
                            obj6 = myPlayer1.inventory;
                        }
                        else
                        {
                            ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                            if (itemInventory1 == null)
                            {
                                obj6 = myPlayer1.inventory;
                            }
                            else
                            {
                                int num2 = itemInventory1.GetAmount(eItem);
                                if (num1 <= 0)
                                {
                                    return;
                                }
                                if (num2 != (num1 - 0x1))
                                {
                                    return;
                                }
                                if (DataManager.Instance == null)
                                {
                                    obj3 = DataManager.Instance;
                                }
                                else
                                {
                                    ItemData itemData2 = DataManager.Instance.GetItem(eItem);
                                    RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                                    if (itemData2 != null)
                                    {
                                        Dictionary<EItemRarity, List<ItemData>> dictionary21 = RunUnlockables.availableItems;
                                        if (dictionary21 != null)
                                        {
                                            var obj10 = dictionary21[itemData2.rarity];
                                            if (obj10 != null)
                                            {
                                                if (obj10.Contains(itemData2))
                                                {
                                                    return;
                                                }
                                                Dictionary<EItemRarity, List<ItemData>> dictionary22 = RunUnlockables.availableItems;
                                                if (dictionary22 != null)
                                                {
                                                    var obj12 = dictionary22[itemData2.rarity];
                                                    if (obj12 != null)
                                                    {
                                                        object obj13 = (global::WebPort.Raw.Add(obj12, itemData2));
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnAchievementUnlocked(MyAchievement ach)
        {
        }
        // RVA: 0x42DDA0 VA: 0x18042DDA0
        public static void BanishItem(ItemData unlockable)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            HashSet<ItemData> hashSet11 = RunUnlockables.banishedItems;
            if (hashSet11 != null)
            {
                bool flag1 = hashSet11.Add(unlockable);
                if (unlockable != null)
                {
                    Dictionary<EItemRarity, List<ItemData>> dictionary21 = RunUnlockables.availableItems;
                    if (dictionary21 != null)
                    {
                        var obj3 = dictionary21[unlockable.rarity];
                        if (obj3 != null)
                        {
                            if (!(obj3.Contains(unlockable)))
                            {
                                return;
                            }
                            Dictionary<EItemRarity, List<ItemData>> dictionary22 = RunUnlockables.availableItems;
                            if (dictionary22 != null)
                            {
                                var obj5 = dictionary22[unlockable.rarity];
                                if (obj5 != null)
                                {
                                    obj5.Remove(unlockable); return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x42DEF0 VA: 0x18042DEF0
        public static void BanishUpgradable(UnlockableBase upgradable)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            HashSet<UnlockableBase> hashSet11 = RunUnlockables.banishedUpgradables;
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            hashSet11.Add(upgradable); return;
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
