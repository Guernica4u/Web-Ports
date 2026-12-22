using System.Linq;
using TMPro;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5542

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Progression;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public partial class InventoryUtility
    {
        public const int MAX_WEAPON_LEVEL_BASE = 40;
        public const int MAX_TOME_LEVEL_BASE = 99;
        // RVA: 0x420EF0 VA: 0x180420EF0
        public static List<IUpgradable> GetRandomUpgrades()
        {
            var all = new List<IUpgradable>();
            all.AddRange(UnlockUtility.GetAvailableWeapons());
            all.AddRange(UnlockUtility.GetAvailableTomes());
            var owned = new List<IUpgradable>();
            var fresh = new List<IUpgradable>();
            foreach (IUpgradable u in all)
            {
                int level = u.GetLevel();
                if (level >= u.GetMaxLevel()) continue;
                if (level > 0) owned.Add(u);
                else if (InventoryUtility.CanUnlockItem(u)) fresh.Add(u);
            }
            var res = new List<IUpgradable>();
            int n = Mathf.Min(3, owned.Count + fresh.Count);
            for (int i = 0; i < n; i++)
            {
                List<IUpgradable> from = fresh.Count <= 0 ? owned : owned.Count <= 0 ? fresh : MyRandom.random.NextDouble() < 1f / n ? owned : fresh;
                IUpgradable u = from[MyRandom.random.Next(0, from.Count)];
                from.Remove(u);
                res.Add(u);
            }
            return res;
        }
        // RVA: 0x4203E0 VA: 0x1804203E0
        public static List<ItemData> GetRandomItemsMoai(int moaiLuckMode)
        {
            var items = CopyItems(i => true);
            var res = new List<ItemData>();
            int n = moaiLuckMode != 0 ? 3 : 2;
            for (int i = 0; i < n; i++)
            {
                float luck = PlayerStats.GetStat(EStat.Luck);
                EItemRarity r = Rarity.GetItemRarity(moaiLuckMode == 0 ? luck * 0.5f : moaiLuckMode == 2 ? luck * 1.5f : luck);
                Draw(items[moaiLuckMode == 3 ? (EItemRarity)3 : r], res);
            }
            return res;
        }
        // RVA: 0x420960 VA: 0x180420960
        public static List<ItemData> GetRandomItemsShadyGuy(EItemRarity itemRarity)
        {
            // item 79 is only offered once in 400
            var items = CopyItems(i => (int)i.eItem != 79 || UnityEngine.Random.Range(0f, 1f) <= 0.0025f);
            var res = new List<ItemData>();
            for (int i = 0; i < 3; i++)
            {
                EItemRarity r = Rarity.GetItemRarity(PlayerStats.GetStat(EStat.Luck) * 0.5f);
                Draw(items[r < itemRarity ? itemRarity : r], res);
            }
            return res;
        }
        // RVA: 0x4203D0 VA: 0x1804203D0
        public static int GetNumUpgrades()
        {
            return 3;
        }
        // RVA: 0x41FC50 VA: 0x18041FC50
        public static bool CanUnlockItem(IUpgradable upgradable)
        {
            if (upgradable != null)
            {
                object obj8;
                object obj9;
                object obj11;
                Type type1 = upgradable.GetType();
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type2 = Type.GetTypeFromHandle(typeof(TomeData).TypeHandle);
                if (object.ReferenceEquals(type1, type2))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 == null)
                    {
                        obj8 = typeof(TomeData).TypeHandle;
                    }
                    else if (myPlayer1.inventory == null)
                    {
                        obj9 = myPlayer1.inventory;
                        obj8 = typeof(TomeData).TypeHandle;
                    }
                    else
                    {
                        TomeInventory tomeInventory1 = myPlayer1.inventory.tomeInventory;
                        if (tomeInventory1 == null)
                        {
                            obj9 = myPlayer1.inventory;
                        }
                        else if (tomeInventory1.tomeLevels == null)
                        {
                            obj9 = myPlayer1.inventory;
                            obj11 = tomeInventory1.tomeLevels;
                        }
                        else
                        {
                            int num1 = (int)(tomeInventory1.tomeLevels.Count);
                            int num2 = InventoryUtility.GetNumAvailableTomeSlots();
                            return num1 < num2;
                        }
                    }
                }
                else
                {
                    Type type3 = upgradable.GetType();
                    Type type4 = Type.GetTypeFromHandle(typeof(WeaponData).TypeHandle);
                    if (object.ReferenceEquals(type3, type4))
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            obj8 = typeof(WeaponData).TypeHandle;
                        }
                        else if (myPlayer2.inventory == null)
                        {
                            obj9 = myPlayer2.inventory;
                            obj8 = typeof(WeaponData).TypeHandle;
                        }
                        else
                        {
                            WeaponInventory weaponInventory1 = myPlayer2.inventory.weaponInventory;
                            if (weaponInventory1 == null)
                            {
                                obj9 = myPlayer2.inventory;
                            }
                            else if (weaponInventory1.weapons == null)
                            {
                                obj9 = myPlayer2.inventory;
                                obj11 = weaponInventory1.weapons;
                            }
                            else
                            {
                                int num3 = (int)(weaponInventory1.weapons.Count);
                                int num4 = InventoryUtility.GetNumAvailableWeaponSlots();
                                return num3 < num4;
                            }
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41FF60 VA: 0x18041FF60
        public static bool CanUnlockWeapons()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj4;
                if (myPlayer1.inventory == null)
                {
                    obj4 = myPlayer1.inventory;
                }
                else
                {
                    WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                    if (weaponInventory1 == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else if (weaponInventory1.weapons == null)
                    {
                        obj4 = myPlayer1.inventory;
                        Dictionary<EWeapon, WeaponBase> dictionary21 = weaponInventory1.weapons;
                    }
                    else
                    {
                        int num1 = (int)(weaponInventory1.weapons.Count);
                        int num2 = InventoryUtility.GetNumAvailableWeaponSlots();
                        return num1 < num2;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41FEA0 VA: 0x18041FEA0
        public static bool CanUnlockTomes()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj4;
                if (myPlayer1.inventory == null)
                {
                    obj4 = myPlayer1.inventory;
                }
                else
                {
                    TomeInventory tomeInventory1 = myPlayer1.inventory.tomeInventory;
                    if (tomeInventory1 == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else if (tomeInventory1.tomeLevels == null)
                    {
                        obj4 = myPlayer1.inventory;
                        Dictionary<ETome, int> dictionary21 = tomeInventory1.tomeLevels;
                    }
                    else
                    {
                        int num1 = (int)(tomeInventory1.tomeLevels.Count);
                        int num2 = InventoryUtility.GetNumAvailableTomeSlots();
                        return num1 < num2;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4200D0 VA: 0x1804200D0
        public static int GetNumAvailableWeaponSlots()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("minimalist"))
            {
                return 1;
            }
            if (DataManager.Instance == null)
            {
                DataManager dataManager1 = DataManager.Instance;
            }
            else
            {
                ShopItemData shopItemData1 = DataManager.Instance.GetShopItemData(EShopItem.Weapons);
                if (shopItemData1 != null)
                {
                    int num1 = shopItemData1.GetLevel();
                    return num1 + 2;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x420020 VA: 0x180420020
        public static int GetNumAvailableTomeSlots()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("minimalist"))
            {
                return 1;
            }
            if (DataManager.Instance == null)
            {
                DataManager dataManager1 = DataManager.Instance;
            }
            else
            {
                ShopItemData shopItemData1 = DataManager.Instance.GetShopItemData(EShopItem.Tomes);
                if (shopItemData1 != null)
                {
                    int num1 = shopItemData1.GetLevel();
                    return num1 + 2;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4203C0 VA: 0x1804203C0
        public static int GetNumMaxWeaponSlots()
        {
            return 4;
        }
        // RVA: 0x4203C0 VA: 0x1804203C0
        public static int GetNumMaxTomeSlots()
        {
            return 4;
        }
        // RVA: 0x421580 VA: 0x180421580
        public static int GetWeaponMaxLevel() => 40 + GetNumExtraWeaponLevels();
        // RVA: 0x421450 VA: 0x180421450
        public static int GetTomeMaxLevel() => 99 + GetNumExtraTomeLevels();
        // RVA: 0x4202A0 VA: 0x1804202A0
        public static int GetNumExtraWeaponLevels() => PlayerItem(EItem.Pot) is ItemPotSteel pot ? pot.weaponLevels : 0;
        // RVA: 0x420180 VA: 0x180420180
        public static int GetNumExtraTomeLevels() => PlayerItem(EItem.WizardsHat) is ItemWizardsHat hat ? hat.tomeLevels : 0;
        // RVA: 0x34A570 VA: 0x18034A570
        public InventoryUtility() : base()
        {
        }
    }
}
