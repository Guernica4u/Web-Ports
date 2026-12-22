using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;

// Hand-ported: enemy scaling, spawning cards, gold, items, targeting and status effects.
namespace Assets.Scripts.Game.Combat
{
    public static partial class CombatScaling
    {
        private static float Base(float perMinute) => PlayerStats.GetStat(EStat.EnemyScalingMultiplier) * (perMinute * (MyTime.difficultyTimer / 60f));
    }
}

namespace Assets.Scripts.Game.Spawning.New
{
    public partial class BaseSummoner
    {
    }

    public partial class SummonerController
    {
    }
}

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
    public partial class StageSummoner
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney
{
    public partial class MoneyUtility
    {

        private static void DropSilver(Vector3 pos)
        {
            GameObject o = PoolManager.Instance.silverPool.Get();
            if (o == null) return;
            o.transform.position = pos;
            o.SetActive(true);
            o.GetComponent<SilverFlying>().Set(pos);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
    public partial class ItemGoldenGlove
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public partial class ItemInventory
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Progression
{
    public partial class UnlockUtility
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public static partial class RunUnlockables
    {
    }

    public partial class TomeInventory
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
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public static partial class EnemyTargeting
    {

        private static bool Usable(Collider c, GameObject except, out Enemy e)
        {
            e = null;
            return c && c.gameObject != except && EnemyManager.Instance.GetEnemy(c, out e) && !e.IsDeadOrDyingNextFrame();
        }

        private static bool Blocked(Vector3 pos, Vector3 d, float dist)
            => Physics.RaycastNonAlloc(pos, d / dist, raycastBuffer, dist, GameManager.Instance.whatIsProjectileObstruction, QueryTriggerInteraction.Ignore) > 0;
    }

    public partial class WeaponInventory
    {
    }

    public static partial class WeaponUtility
    {
    }
}

namespace Utility
{
    public partial class RaycastUtility
    {
    }
}
