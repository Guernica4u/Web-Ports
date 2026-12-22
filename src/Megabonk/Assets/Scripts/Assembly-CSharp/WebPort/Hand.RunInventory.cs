using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public static partial class RunUnlockables
    {
    }

    public partial class TomeInventory
    {

        private bool AllMaxed()
        {
            foreach (ETome tome in this.tomeLevels.Keys)
                if (!this.IsMaxLevel(tome)) return false;
            return true;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponInventory
    {
        private bool AllMaxed()
        {
            foreach (EWeapon weapon in this.weapons.Keys)
                if (!this.IsMaxLevel(weapon)) return false;
            return true;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public abstract partial class ItemBase
    {
    }

    // The original walks live lists; index loops / copies keep that safe when an item changes the inventory.
    public partial class ItemInventory
    {
    }

    public static partial class ItemFactory
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatusEffects
    {
    }

    public static partial class StatUtility
    {
        private static bool IsPercentStat(EStat stat)
            => stat is EStat.Armor or EStat.Evasion or EStat.Lifesteal or EStat.CritChance or EStat.CritDamage
                or EStat.FallDamageReduction or EStat.Luck or EStat.Difficulty;
    }
}

namespace Assets.Scripts.Objects.Pooling
{
    public partial class PoolManager
    {
        private static T Cached<T>(Dictionary<GameObject, T> cache, GameObject go) where T : Component
        {
            if (!cache.TryGetValue(go, out T c)) cache[go] = c = go.GetComponent<T>();
            return c;
        }
    }
}
