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
        public void Release()
        {
            this.gameObject.SetActive(false);
            Assets.Scripts.Objects.Pooling.PoolManager.Instance.enemySpawnFxPool.Release(this.gameObject);
        }
    }
}

namespace Assets.Scripts.Game.Combat
{
    public static partial class CombatScaling
    {
        public static float GetStageSpeedMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 0.18f : i == 2 ? 0.46f : Mathf.Pow(5f, i) - 1f;
        }

        public static float GetStageHpMultiplier()
        {
            int i = MapController.index;
            if (i == 0) return 0f;
            if (i == 1 || i == 2)
                return (PlayerStats.GetStat(EStat.Difficulty) * 0.45f + 1f) * (i == 1 ? 27f : 145f);
            return Mathf.Pow(20f, i) - 1f;
        }

        public static float GetStageDamageMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 2f : i == 2 ? 4f : Mathf.Pow(20f, i) - 1f;
        }

        private static float BaseAddition(float perMinute)
            => PlayerStats.GetStat(EStat.EnemyScalingMultiplier) * (perMinute * (MyTime.difficultyTimer / 60f));

        public static float GetSpeedMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(speedMultiplicationPerMinute);
            swarmAddition = Mathf.Clamp(GetFinalSwarmMultiplier() * 0.5f, 0f, 20f);
            stageAddition = GetStageSpeedMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }

        public static float GetHpMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(hpMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(4f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageHpMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }

        public static float GetDamageMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(damageMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(2f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageDamageMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }
    }
}

namespace Assets.Scripts.Game.Spawning.New
{
    public abstract partial class BaseSummoner
    {
        public virtual List<EnemyCard> GenerateCards(List<EEnemy> enemies)
        {
            var list = new List<EnemyCard>();
            foreach (EEnemy e in enemies)
            {
                EnemyData data = DataManager.Instance.GetEnemyData(e);
                list.Add(new EnemyCard(data, false));
                list.Add(new EnemyCard(data, true));
            }
            list.Sort(__c.__9._GenerateCards_b__21_0);
            return list;
        }

        public EnemyCard GetRandomCard(bool useWeights)
        {
            var candidates = new List<EnemyCard>();
            foreach (EnemyCard card in this.isWaveMode ? this.waveModeCards : this.cards)
                if (this.credits >= card.cost) candidates.Add(card);
            if (candidates.Count == 0) return null;
            if (!useWeights)
                return candidates.OrderByDescending(__c.__9._GetRandomCard_b__27_0).FirstOrDefault();

            float total = 0f;
            foreach (EnemyCard card in candidates) total += card.weight;
            float roll = (float)MyRandom.random.NextDouble() * total;
            foreach (EnemyCard card in candidates)
            {
                roll -= card.weight;
                if (roll <= 0f) return card;
            }
            return candidates[candidates.Count - 1];
        }
    }

    public partial class SummonerController
    {
        public void Cleanup()
        {
            InteractableBossSpawner.A_BossDefeated -= this.OnBossDied;
            foreach (BaseSummoner summoner in this.summoners.ToArray())
            {
                this.summoners.Remove(summoner);
                summoner.Cleanup();
            }
        }

        public void TryAddNewEnemyCard()
        {
            this.lastAddedNewEnemyTime = Mathf.RoundToInt(MyTime.stageTimer);
            if (this.hadEventThisTick || this.isFinalSwarmStarted || this.swarmSummoner != null) return;
            if (!this.stageSummoner.AddEnemyToPoolAndPickNewCard(null, out EEnemy enemy)) return;
            BaseSummoner s = this.stageSummoner;
            s.isWaveMode = true;
            s.waveModeOverAtTime = this.timeline.checkNewEnemyInterval * 0.5f + MyTime.time;
            s.waveModeCards = s.GenerateCards(new List<EEnemy> { enemy });
        }
    }
}

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
    public partial class ChallengeSummoner
    {
        public override void Init()
        {
            this.enemyPool = new List<EEnemy>();
            float budget = this.GetInitialCredits() * 0.5f;
            int map = (int)MapController.__field_currentMap.eMap;
            var candidates = new List<EEnemy>();
            foreach (EnemyData e in DataManager.Instance.unsortedEnemies)
                if (((int)e.maps & map) == map && e.minStage <= MapController.index && e.creditCost <= budget)
                    candidates.Add(e.enemyName);
            if (candidates.Count > 0)
                this.enemyPool.Add(candidates[MyRandom.random.Next(0, candidates.Count)]);
        }

        public override List<Enemy> SpendCredits(bool useWeights = true)
        {
            var spawned = new List<Enemy>();
            while (this.credits > 0f)
            {
                EnemyCard card = this.GetRandomCard(useWeights);
                if (card == null) break;
                this.credits -= card.cost;
                Vector3 p = SpawnPositions.GetEnemySpawnPositionAroundPoint(this.pos, 0f, 8f, 50, false, 999f);
                if (p == SpawnPositions.INVALID_POS) p = this.pos;
                EEnemyFlag flag = card.isElite ? EEnemyFlag.Challenge | EEnemyFlag.Elite : EEnemyFlag.Challenge;
                spawned.Add(EnemyManager.Instance.SpawnEnemy(card.enemy, p, this.id, true, flag, true, 1f));
            }
            return spawned;
        }
    }

    public partial class StageSummoner
    {
        // Init runs inside the base constructor: the original's field initializers run before it.
        public override void Init()
        {
            this.enemyPool = new List<EEnemy>();
            this.capReduction = 0.25f;
        }

        public StageSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
            int map = (int)MapController.__field_currentMap.eMap;
            foreach (EnemyData e in DataManager.Instance.unsortedEnemies)
                if (((int)e.maps & map) == map && e.minStage <= MapController.index)
                    this.enemyPool.Add(e.enemyName);
            foreach (EEnemy e in defaultEnemies) this.enemyPool.Remove(e);
        }

        public bool AddEnemyToPoolAndPickNewCard(List<EEnemy> eEnemy, out EEnemy selectedEnemy)
        {
            selectedEnemy = EEnemy.Skeleton;
            if (this.enemyPool.Count == 0) return false;
            float budget = this.GetBaseCreditsPerSecond() * this.GetMultiplier() * this.GetSummonInterval();
            var candidates = new List<EEnemy>();
            foreach (EEnemy e in this.enemyPool)
            {
                EnemyData data = DataManager.Instance.GetEnemyData(e);
                if (budget >= data.creditCost && MyTime.stageTimer > data.canSpawnAfterTime) candidates.Add(e);
            }
            if (candidates.Count == 0) return false;
            selectedEnemy = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            this.enemyPool.Remove(selectedEnemy);
            this.currentEnemies.Add(selectedEnemy);
            this.cards = this.GenerateCards(this.GetEnemies());
            return true;
        }
    }

    public partial class SwarmSummoner
    {
        // Field initializers of the original; Init is the first call of the base constructor.
        public override void Init()
        {
            this.finalSwarmEnemies = new List<EEnemy> { (EEnemy)16 };
            this.spawnedEnemies = new List<Enemy>();
            this.swarmHpMultiplier = 1.3f;
            this.swarmSpeedMultiplier = 1.2f;
        }

        public SwarmSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies) { }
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

        public static float GetStat(EStat stat) => Live(stat, "Failed to get stat: ").GetStat(stat);
        public static float GetStatRaw(EStat stat) => Live(stat, "Failed to get raw stat: ").GetRawStat(stat);
        public static StatComponents GetStatComponents(EStat stat) => Live(stat, "Failed to get stat: ").statValuesMap[stat];
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyTime
    {
        public static void OnNewStageStarted()
        {
            if (MapController.IsFirstStage()) { runTimer = 0f; difficultyTimer = 0f; }
            else runTimer = Mathf.Floor(runTimer);
            Unpause();
            stageTimer = 0f;
            finalSwarmTimer = 0f;
            tick = 0;
            unpauseTick = 0;
            __field_timeScale = 1f;
            timescaleTimeRemaining = 0f;
        }
    }
}
