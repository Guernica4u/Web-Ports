using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;

namespace Actors.Enemies
{
    public partial class EnemySpawnParticles
    {
    }
}

namespace Assets.Scripts.Game.Combat
{
    public static partial class CombatScaling
    {

        private static float BaseAddition(float perMinute)
            => PlayerStats.GetStat(EStat.EnemyScalingMultiplier) * (perMinute * (MyTime.difficultyTimer / 60f));
    }
}

namespace Assets.Scripts.Game.Spawning.New
{
    public abstract partial class BaseSummoner
    {
    }

    public partial class SummonerController
    {
    }
}

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
    public partial class ChallengeSummoner
    {
    }

    public partial class StageSummoner
    {
    }

    public partial class SwarmSummoner
    {
    }
}

namespace Assets.Scripts.Inventory.Stats
{
    public static partial class PlayerStats
    {
        private static PlayerStatsNew Live(EStat stat, string error)
        {
            if (GameManager.Instance.GetPlayerInventory() == null) throw new Exception(error + stat);
            return MyPlayer.Instance.inventory.playerStats;
        }
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyTime
    {
    }
}
