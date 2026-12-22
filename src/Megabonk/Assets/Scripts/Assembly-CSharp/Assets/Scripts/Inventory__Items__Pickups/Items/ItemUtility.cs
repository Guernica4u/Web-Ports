using System.Collections;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5599

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public static partial class ItemUtility
    {
        // RVA: 0x444CC0 VA: 0x180444CC0
        public static ItemData GetRandomChestItem(EChest chestType, float luck)
        {
            // Early-run chest rarity follows the number of runs played (1, 3 and 6 runs unlock higher rarities).
            SaveManager save = SaveManager.__field_Instance;
            if (save != null && save.stats != null && save.stats.stats != null &&
                save.stats.stats.ContainsKey(EMyStat.runs.ToString()))
            {
                int runs = (int)save.stats.stats[EMyStat.runs.ToString()].value;
                if (runs <= 6)
                {
                    EItemRarity early = runs == 1 ? EItemRarity.Rare : runs == 3 ? EItemRarity.Epic : runs == 6 ? EItemRarity.Legendary : EItemRarity.Common;
                    return ItemUtility.GetRandomItemFromRarity(early);
                }
            }

            EItemRarity rarity;
            if (chestType == EChest.Corrupt) rarity = EItemRarity.Corrupted;
            else if (chestType == EChest.Ghost || chestType == EChest.Normal || chestType == EChest.Free || chestType == EChest.FreeCrypt)
                rarity = Rarity.GetItemRarity(luck);
            else
                throw new Exception("Chest not implemented: " + chestType.ToString());
            return ItemUtility.GetRandomItemFromRarity(rarity);
        }
        // RVA: 0x445210 VA: 0x180445210
        public static ItemData GetRandomItem(float luck)
        {
            EItemRarity eItemRarity1 = Rarity.GetItemRarity(luck);
            return ItemUtility.GetRandomItemFromRarity(eItemRarity1); /* tail */
        }
        // RVA: 0x444FF0 VA: 0x180444FF0
        public static ItemData GetRandomItemFromRarity(EItemRarity rarity)
        {
            unsafe
            {
                if (rarity != EItemRarity.Legendary)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                    Dictionary<EItemRarity, List<ItemData>> dictionary21 = RunUnlockables.availableItems;
                    if (dictionary21 != null)
                    {
                        var obj6 = dictionary21[rarity];
                        RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                        Dictionary<EItemRarity, List<ItemData>> dictionary22 = RunUnlockables.availableItems;
                        if (dictionary22 != null)
                        {
                            System.Random random1 = MyRandom.random;
                            var obj9 = dictionary22[rarity];
                            if (obj9 != null)
                            {
                                if (random1 != null)
                                {
                                    int num1 = random1.Next(0, global::WebPort.Raw.L(obj9)._size);
                                    if (obj6 != null)
                                    {
                                        return obj6[num1];
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    float real1 = UnityEngine.Random.Range(0f, 1.0f);
                    if (((0.0025f) > (real1)) == false)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                        Dictionary<EItemRarity, List<ItemData>> dictionary23 = RunUnlockables.availableItems;
                        if (dictionary23 != null)
                        {
                            var obj11 = dictionary23[rarity];
                            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                            Dictionary<EItemRarity, List<ItemData>> dictionary24 = RunUnlockables.availableItems;
                            if (dictionary24 != null)
                            {
                                System.Random random2 = MyRandom.random;
                                var obj14 = dictionary24[rarity];
                                if (obj14 != null)
                                {
                                    if (random2 != null)
                                    {
                                        int num2 = random2.Next(0, global::WebPort.Raw.L(obj14)._size);
                                        if (obj11 != null)
                                        {
                                            return obj11[num2];
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Type type1 = typeof(EMyStat);
                        string text1 = (EMyStat.runs).ToString();
                        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                        float real2 = MyStats.GetStat(text1);
                        if (((real2) >= (6.0f)) == false)
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                            Dictionary<EItemRarity, List<ItemData>> dictionary25 = RunUnlockables.availableItems;
                            if (dictionary25 != null)
                            {
                                var obj18 = dictionary25[rarity];
                                RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                                Dictionary<EItemRarity, List<ItemData>> dictionary26 = RunUnlockables.availableItems;
                                if (dictionary26 != null)
                                {
                                    System.Random random3 = MyRandom.random;
                                    var obj21 = dictionary26[rarity];
                                    if (obj21 != null)
                                    {
                                        if (random3 != null)
                                        {
                                            int num5 = random3.Next(0, global::WebPort.Raw.L(obj21)._size);
                                            if (obj18 != null)
                                            {
                                                return obj18[num5];
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (DataManager.Instance == null)
                        {
                            var obj22 = DataManager.Instance;
                        }
                        else
                        {
                            return DataManager.Instance.GetItem(EItem.GoldenRing); /* tail */
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x445230 VA: 0x180445230
        public static bool TryProc(float procCoefficient, float baseProcChance)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
            if (MyRandom.random == null)
            {
                throw new NullReferenceException();
            }
            double real1 = MyRandom.random.NextDouble();
            return ((double)(procCoefficient * baseProcChance) > real1) == true;
        }
    }
}
