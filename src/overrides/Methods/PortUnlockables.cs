using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; branch directions and the pool bookkeeping were read
// from the machine code (tools/disasm.py). The decompiler had turned the normal return paths of
// these two into `throw new NullReferenceException()` and duplicated the dictionary blocks.
namespace Assets.Scripts.Inventory__Items__Pickups
{
    public static partial class RunUnlockables
    {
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
    }
}
