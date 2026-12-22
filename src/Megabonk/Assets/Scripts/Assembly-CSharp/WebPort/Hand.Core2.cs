using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;

// Hand-ported: run progression (weapon stats, offers, random items), timers and small display helpers.
public partial class DataManager
{
}

public partial class QuickQuestsWindow
{
}

public partial class ShopItemData
{
}

public partial class CharacterDisplay
{
}

public partial class StatsUi
{
}

public partial class GameTimer
{
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class TrackStats
    {
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
    }
}

namespace Assets.Scripts.UI.InGame.Levelup
{
    public partial class EncounterWindows
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class StatInventory
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponBase
    {

        private float ComputeStat(EStat stat, StatModifier extra)
        {
            float flat = 0f, add = 0f, mul = 1f;
            foreach (List<StatModifier> u in this.upgrades)
                foreach (StatModifier m in u)
                    if (m.stat == stat) this.ApplyStatModifier(m, 1, ref flat, ref add, ref mul);
            if (this.passive != null && this.passive.statModifiers != null && this.passive.statModifiers.TryGetValue(stat, out StatModifiersContainer c))
                foreach (StatModifier m in c.GetModifiers()) this.ApplyStatModifier(m, 1, ref flat, ref add, ref mul);
            if (extra != null) this.ApplyStatModifier(extra, 1, ref flat, ref add, ref mul);
            return (this.weaponData.GetBaseStat(stat) + flat) * (add + 1f) * mul;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class EncounterUtility
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class InventoryUtility
    {
        private static Dictionary<EItemRarity, List<ItemData>> CopyItems(Func<ItemData, bool> keep)
        {
            var d = new Dictionary<EItemRarity, List<ItemData>>();
            foreach (var kv in RunUnlockables.availableItems) d.Add(kv.Key, kv.Value.Where(keep).ToList());
            return d;
        }

        private static void Draw(List<ItemData> from, List<ItemData> to)
        {
            if (from.Count <= 0) return;
            int k = MyRandom.random.Next(0, from.Count);
            to.Add(from[k]);
            from.RemoveAt(k);
        }
    }
}
