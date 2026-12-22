using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5690

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public partial class ChestUtility
    {
        // RVA: 0x451740 VA: 0x180451740
        public static EEncounter ChestTypeToEncounter(EChest chestType)
        {
            switch (chestType)
            {
                case EChest.Normal: return (EEncounter)3;
                case EChest.Corrupt: return (EEncounter)5;
                case EChest.Free: return (EEncounter)4;
                case EChest.FreeCrypt: return (EEncounter)10;
                case EChest.Ghost: return (EEncounter)11;
                default: throw new Exception("Chest type not implemented: " + chestType.ToString());
            }
        }
        // RVA: 0x451830 VA: 0x180451830
        public static EChest EncounterToChestType(EEncounter encounter)
        {
            int n = (int)encounter - 3;
            if (n > 8) throw new Exception("Chest type not implemented: " + encounter.ToString());
            switch (n)
            {
                case 0: return (EChest)0;
                case 1: return (EChest)2;
                case 2: return (EChest)1;
                case 3:
                case 4:
                case 5:
                case 6:
                    throw new Exception("Chest type not implemented: " + encounter.ToString());
                case 7: return (EChest)3;
                default: return (EChest)4;
            }
        }
        // RVA: 0x451950 VA: 0x180451950
        public static void OpenChestNoAnimation(EChest chestType)
        {
            ItemData item;
            try
            {
                item = ItemUtility.GetRandomChestItem(chestType, PlayerStats.GetStat(EStat.Luck));
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
                item = DataManager.Instance.unsortedItems[0];
            }
            if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null
                && MyPlayer.Instance.inventory.itemInventory != null && item != null)
            {
                MyPlayer.Instance.inventory.itemInventory.AddItem(item.eItem);
            }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ChestUtility() : base()
        {
        }
    }
}
