using System.Linq;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5740

using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{

    public partial class StageSummoner : BaseSummoner
    {
        [global::System.NonSerialized] public List<EEnemy> enemyPool; // 0x60
        [global::System.NonSerialized] public float capReduction; // 0x68
        // RVA: 0x485DB0 VA: 0x180485DB0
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void Init()
        {
            this.enemyPool = new List<EEnemy>();
            this.capReduction = 0.25f;
        }
        // RVA: 0x390370 VA: 0x180390370 Slot: 9
        public override List<EEnemy> GetEnemies()
        {
            return this.currentEnemies;
        }
        // RVA: 0x4864B0 VA: 0x1804864B0 Slot: 10
        public override float GetSummonInterval()
        {
            float real2;
            float real1 = PlayerStats.GetStat(EStat.Difficulty);
            if ((0.1f > 1.0f - real1 * 0.5f) == true)
            {
                real2 = 0.1f;
                return real2 + real2;
            }
            if (((1.0f - real1 * 0.5f) > (2.0f)) == false)
            {
                real2 = 1.0f - real1 * 0.5f;
                return real2 + real2;
            }
            return 2.0f + 2.0f;
        }
        // RVA: 0x486180 VA: 0x180486180
        public float GetBaseCreditsPerSecondUncapped()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.stageTimer / 60.0f;
            float real2 = PlayerStats.GetStat(EStat.EnemyAmountMultiplier);
            return real2 * (real1 * 0.5f + 1.0f);
        }
        // RVA: 0x486210 VA: 0x180486210 Slot: 11
        public override float GetBaseCreditsPerSecond()
        {
            if (!(this.IsGainingCredits()))
            {
                return 0f;
            }
            float real1 = this.GetBaseCreditsPerSecondUncapped();
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.id;
            int num2 = enemyManager1.GetEnemiesFromSummoner(num1);
            int num3 = this.GetNumTargetEnemies();
            float real2 = num2 < num3 ? real1 : real1 * this.capReduction;
            return real2;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 12
        public override float GetInitialCredits()
        {
            return 0f;
        }
        // RVA: 0x4862E0 VA: 0x1804862E0 Slot: 13
        public override int GetNumTargetEnemies()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.stageTimer;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            float real2 = real1 / mapData1.stageDuration;
            float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
            float real4 = PlayerStats.GetStat(EStat.EnemyAmountMultiplier);
            bool flag1 = this.UseMultiplier();
            float real5;
            if (!flag1)
            {
                real5 = 1.0f;
            }
            else
            {
                float real6 = PlayerStats.GetStat(EStat.Difficulty);
                RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
                float real7 = CombatScaling.GetStageMultiplier();
                real5 = real7 * 0.4f + (real6 * 0.7f + 1.0f);
            }
            return Mathf.RoundToInt((real3 * 200.0f + 5.0f) * real5 * real4); /* tail */
        }
        // RVA: 0x486790 VA: 0x180486790 Slot: 14
        public override bool UseDirectionBias()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameManager1 != null))
            {
                return true;
            }
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            bool flag2 = GameManager.Instance.__field_isCrypt;
            return !flag2;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 15
        public override bool ForceSpawn()
        {
            return false;
        }
        // RVA: 0x486510 VA: 0x180486510
        public bool IsGainingCredits()
        {
            object obj2;
            GameManager gameManager1;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 != null)
            {
                goto L_1804866fa;
            }
            L_1804866f9:
            throw new NullReferenceException();
            L_1804866fa:
            if ((MapController.__field_currentMap).eMap != EMap.Graveyard)
            {
                return true;
            }
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (GameManager.Instance.__field_isCrypt)
            {
                if (!(GameManager.Instance.__field_isDungeonTimerStarted))
                {
                    gameManager1 = GameManager.Instance;
                    return false;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
            RsgController rsgController1 = RsgController.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (rsgController1 != null)
            {
                if (RsgController.Instance == null)
                {
                    throw new NullReferenceException();
                }
                GraveyardBossRoom graveyardBossRoom1 = RsgController.Instance.roomBoss;
                if (graveyardBossRoom1 == null)
                {
                    throw new NullReferenceException();
                }
                if (RsgController.Instance.roomBoss.__field_isFightingBoss)
                {
                    return false;
                }
            }
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (GameManager.Instance.__field_isCrypt)
            {
                if (GameManager.Instance.__field_isDungeonOvertime)
                {
                    gameManager1 = GameManager.Instance;
                    return false;
                }
            }
            if (!(GameManager.Instance.__field_isCrypt))
            {
                var obj9 = GameManager.Instance;
                return true;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (!(ChallengesTracker.HasChallengeModifier("crypt")))
            {
                return true;
            }
            return false;
        }
        // RVA: 0x486700 VA: 0x180486700
        public bool IsTargetEnemiesReached()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.id;
            int num2 = enemyManager1.GetEnemiesFromSummoner(num1);
            int num3 = this.GetNumTargetEnemies();
            return num2 >= num3;
        }
        // RVA: 0x486830 VA: 0x180486830
        public StageSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
            int map = (int)MapController.__field_currentMap.eMap;
            foreach (EnemyData e in DataManager.Instance.unsortedEnemies)
                if (((int)e.maps & map) == map && e.minStage <= MapController.index)
                    this.enemyPool.Add(e.enemyName);
            foreach (EEnemy e in defaultEnemies) this.enemyPool.Remove(e);
        }
    }
}
