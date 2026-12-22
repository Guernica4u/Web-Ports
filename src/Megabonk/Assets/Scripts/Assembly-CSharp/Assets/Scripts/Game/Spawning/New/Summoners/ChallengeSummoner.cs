using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5738

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{

    public partial class ChallengeSummoner : BaseSummoner
    {
        [global::System.NonSerialized] public List<EEnemy> enemyPool; // 0x60
        [global::System.NonSerialized] public Vector3 pos; // 0x68
        // RVA: 0x46F2A0 VA: 0x18046F2A0
        public ChallengeSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
            List<EEnemy> list11 = new List<EEnemy>();
            this.enemyPool = list11;
        }
        // RVA: 0x46EBC0 VA: 0x18046EBC0 Slot: 8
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
        // RVA: 0x46EF50 VA: 0x18046EF50
        public List<Enemy> SpawnEnemies(bool onlyElites, Vector3 position)
        {
            float real1 = position.x;
            float real2 = position.y;
            this.pos.x = real1;
            this.pos.y = real2;
            float real3 = position.z;
            this.pos.z = real3;
            List<Enemy> list11 = this.SpendCredits(!(onlyElites));
            return list11;
        }
        // RVA: 0x46EF80 VA: 0x18046EF80 Slot: 6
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
        // RVA: 0x388410 VA: 0x180388410 Slot: 9
        public override List<EEnemy> GetEnemies()
        {
            return this.enemyPool;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 10
        public override float GetSummonInterval()
        {
            return 0f;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 11
        public override float GetBaseCreditsPerSecond()
        {
            return 0f;
        }
        // RVA: 0x46EB10 VA: 0x18046EB10 Slot: 12
        public override float GetInitialCredits()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 != null)
            {
                SummonerController summonerController1 = enemyManager1.summonerController;
                if (summonerController1 != null)
                {
                    if (summonerController1.stageSummoner == null)
                    {
                        StageSummoner stageSummoner1 = summonerController1.stageSummoner;
                    }
                    else
                    {
                        float real1 = summonerController1.stageSummoner.GetBaseCreditsPerSecondUncapped();
                        float real2 = UnityEngine.Random.Range(3.0f, 5.0f);
                        return real2 * real1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x46EBB0 VA: 0x18046EBB0 Slot: 13
        public override int GetNumTargetEnemies()
        {
            return 999;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 14
        public override bool UseDirectionBias()
        {
            return false;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 15
        public override bool ForceSpawn()
        {
            return true;
        }
    }
}
