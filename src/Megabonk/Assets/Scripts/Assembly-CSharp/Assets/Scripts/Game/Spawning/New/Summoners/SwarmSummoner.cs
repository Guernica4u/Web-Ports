using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5741

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{

    public partial class SwarmSummoner : BaseSummoner
    {
        [global::System.NonSerialized] public List<EEnemy> finalSwarmEnemies; // 0x60
        public const float swarmSummonInterval = 0.5f;
        [global::System.NonSerialized] public int ghostTier; // 0x68
        [global::System.NonSerialized] public bool hasSwappedEnemy; // 0x6c
        [global::System.NonSerialized] public List<Enemy> spawnedEnemies; // 0x70
        [global::System.NonSerialized] public float swarmHpMultiplier; // 0x78
        [global::System.NonSerialized] public float swarmSpeedMultiplier; // 0x7c
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void Init()
        {
            this.finalSwarmEnemies = new List<EEnemy> { (EEnemy)16 };
            this.spawnedEnemies = new List<Enemy>();
            this.swarmHpMultiplier = 1.3f;
            this.swarmSpeedMultiplier = 1.2f;
        }
        // RVA: 0x489860 VA: 0x180489860 Slot: 4
        public override void TickExtra()
        {
            if (this.hasSwappedEnemy)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.finalSwarmTimer;
            if (((real1) > (60.0f)) != false)
            {
                goto L_180489960;
            }
            L_18048995f:
            float real2 = MyTime.finalSwarmTimer;
            if (((real2) > (360.0f)) == false)
            {
                float real3 = MyTime.finalSwarmTimer;
                if (((real3) > (720.0f)) == false)
                {
                    return;
                }
                if (this.ghostTier != 2)
                {
                    return;
                }
                List<EEnemy> list11 = new List<EEnemy>();
                if (list11 != null)
                {
                    object obj4 = global::WebPort.Raw.Do(() => list11.Add(((global::Actors.Enemies.EEnemy)(39))));
                    List<EnemyCard> list12 = this.GenerateCards(list11);
                    this.cards = list12;
                    this.ghostTier = 3;
                    return;
                }
            }
            else if (this.ghostTier != 1)
            {
                float real4 = MyTime.finalSwarmTimer;
                if (((real4) > (720.0f)) == false)
                {
                    return;
                }
                if (this.ghostTier != 2)
                {
                    return;
                }
                List<EEnemy> list13 = new List<EEnemy>();
                if (list13 != null)
                {
                    object obj7 = global::WebPort.Raw.Do(() => list13.Add(((global::Actors.Enemies.EEnemy)(39))));
                    List<EnemyCard> list14 = this.GenerateCards(list13);
                    this.cards = list14;
                    this.ghostTier = 3;
                    return;
                }
            }
            else
            {
                List<EEnemy> list15 = new List<EEnemy>();
                if (list15 != null)
                {
                    object obj10 = global::WebPort.Raw.Do(() => list15.Add(((global::Actors.Enemies.EEnemy)(40))));
                    List<EnemyCard> list16 = this.GenerateCards(list15);
                    this.cards = list16;
                    this.ghostTier = 2;
                    float real5 = MyTime.finalSwarmTimer;
                    if (((real5) > (720.0f)) == false)
                    {
                        return;
                    }
                    if (this.ghostTier != 2)
                    {
                        return;
                    }
                    List<EEnemy> list17 = new List<EEnemy>();
                    if (list17 != null)
                    {
                        object obj13 = global::WebPort.Raw.Do(() => list17.Add(((global::Actors.Enemies.EEnemy)(39))));
                        List<EnemyCard> list18 = this.GenerateCards(list17);
                        this.cards = list18;
                        this.ghostTier = 3;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
            L_180489960:
            if (this.ghostTier != 0)
            {
                goto L_18048995f;
            }
            List<EEnemy> list19 = new List<EEnemy>();
            if (list19 != null)
            {
                object obj16 = global::WebPort.Raw.Do(() => list19.Add(((global::Actors.Enemies.EEnemy)(17))));
                List<EnemyCard> list110 = this.GenerateCards(list19);
                this.cards = list110;
                this.ghostTier = 1;
                goto L_18048995f;
            }
            L_180489961:
            throw new NullReferenceException();
        }
        // RVA: 0x4893C0 VA: 0x1804893C0 Slot: 9
        public override List<EEnemy> GetEnemies()
        {
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (GameManager.Instance.IsFinalSwarm())
            {
                return this.finalSwarmEnemies;
            }
            return this.currentEnemies;
        }
        // RVA: 0x4895E0 VA: 0x1804895E0 Slot: 10
        public override float GetSummonInterval()
        {
            return 0.5f;
        }
        // RVA: 0x489200 VA: 0x180489200 Slot: 11
        public override float GetBaseCreditsPerSecond()
        {
            SwarmSummoner swarmSummoner1 = this;
            if (this.currentEnemies == null)
            {
                List<EEnemy> list11 = this.currentEnemies;
            }
            else
            {
                long num1;
                SwarmSummoner swarmSummoner2;
                float real1 = 0f;
                var __e6549_0 = this.currentEnemies.GetEnumerator();
                ;
                ;
                num1 = 0;
                object obj11 = null;
                float real2 = 0f;
                try
                {
                    while (true)
                    {
                        if (!((bool)__e6549_0.MoveNext()))
                        {
                            break;
                        }
                        if (DataManager.Instance == null)
                        {
                            throw new NullReferenceException();
                        }
                        EnemyData enemyData1 = DataManager.Instance.GetEnemyData(__e6549_0.Current);
                        if (enemyData1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        real1 = real2 + enemyData1.creditCost;
                        real2 = real2 + enemyData1.creditCost;
                    }
                }
                catch (System.Exception __ex)
                {
                    object obj13 = null;
                    throw;
                    swarmSummoner2 = swarmSummoner1;
                }
                object obj15 = null;
                swarmSummoner2 = this;
                if (swarmSummoner2.currentEnemies == null)
                {
                    List<EEnemy> list12 = swarmSummoner2.currentEnemies;
                }
                else
                {
                    float real4 = (float)(global::WebPort.Raw.L(swarmSummoner2.currentEnemies)._size);
                    float real5 = real2 / (float)(global::WebPort.Raw.L(swarmSummoner2.currentEnemies)._size);
                    int num2 = swarmSummoner2.GetNumTargetEnemies();
                    return (float)(num2) * real5 * 0.05f;
                }
            }
            throw new NullReferenceException();
            L_1804893ab:
            throw new NullReferenceException();
            L_1804893b1:
            throw new NullReferenceException();
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 12
        public override float GetInitialCredits()
        {
            return 0f;
        }
        // RVA: 0x489420 VA: 0x180489420 Slot: 13
        public override int GetNumTargetEnemies()
        {
            if (GameManager.Instance == null)
            {
                var obj3 = GameManager.Instance;
            }
            else if (GameManager.Instance.IsFinalSwarm())
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.finalSwarmTimer;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 != null)
                {
                    int num1 = enemyManager1.GetNumMaxEnemies();
                    float real2 = (0f > real1 * 2.5f) == true ? 0f : (real1 * 2.5f > (float)(num1)) == false ? real1 * 2.5f : (float)(num1);
                    float real3 = this.GetMultiplier();
                    return Mathf.RoundToInt(real3 * (real2 + 50.0f)); /* tail */
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                int num2 = MapController.index * 65;
                float real4 = PlayerStats.GetStat(EStat.Difficulty);
                float real5 = (float)((num2 + 0xf0));
                return Mathf.RoundToInt((real4 + 1.0f) * (float)((num2 + 0xf0))); /* tail */
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 14
        public override bool UseDirectionBias()
        {
            return true;
        }
        // RVA: 0x4895F0 VA: 0x1804895F0 Slot: 6
        public override List<Enemy> SpendCredits(bool useWeights = true)
        {
            object obj15;
            if (this.spawnedEnemies == null)
            {
                obj15 = this.spawnedEnemies;
            }
            else
            {
                int num1 = global::WebPort.Raw.L(this.spawnedEnemies)._size;
                global::WebPort.Raw.L(this.spawnedEnemies)._version += 1;
                global::WebPort.Raw.L(this.spawnedEnemies)._size = 0;
                if (num1 <= 0)
                {
                    List<Enemy> list11 = this.spawnedEnemies;
                }
                else
                {
                    Array.Clear(global::WebPort.Raw.L(this.spawnedEnemies)._items, 0, num1);
                }
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 != null)
                {
                    float real1;
                    if (enemyManager1.HasMaxEnemies())
                    {
                        return this.spawnedEnemies;
                    }
                    if ((this.credits > 0f) == false)
                    {
                        real1 = this.credits;
                        return this.spawnedEnemies;
                    }
                    int num2 = 0;
                    float real2 = 0f;
                    while (true)
                    {
                        if (this.enemiesThisSecond >= 500)
                        {
                            real1 = this.credits;
                            return this.spawnedEnemies;
                        }
                        if (num2 >= 200)
                        {
                            real1 = this.credits;
                            return this.spawnedEnemies;
                        }
                        EnemyCard enemyCard1 = this.GetRandomCard(useWeights);
                        if (enemyCard1 == null)
                        {
                            return this.spawnedEnemies;
                        }
                        float real3 = this.credits - enemyCard1.cost;
                        this.credits = real3;
                        bool flag2 = enemyCard1.isElite;
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                        int num3 = this.id;
                        EnemyManager enemyManager2 = EnemyManager.Instance;
                        EnemyData enemyData1 = enemyCard1.enemy;
                        bool flag3 = this.UseDirectionBias();
                        if (enemyManager2 == null)
                        {
                            break;
                        }
                        var obj21 = (flag2 ? 1 : 0);
                        Enemy enemy1 = enemyManager2.SpawnEnemy(enemyData1, num3, false, ((global::Assets.Scripts.Actors.Enemies.EEnemyFlag)(obj21)), flag3);
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (enemy1 == null)
                        {
                            return this.spawnedEnemies;
                        }
                        if (enemy1 == null)
                        {
                            break;
                        }
                        enemy1.speedMultiplier = this.swarmSpeedMultiplier;
                        enemy1.SetSwarmMultiplierHp(this.swarmHpMultiplier);
                        if (this.spawnedEnemies == null)
                        {
                            obj15 = this.spawnedEnemies;
                            break;
                        }
                        object obj23 = (global::WebPort.Raw.Add(this.spawnedEnemies, enemy1));
                        this.enemiesThisSecond += 1;
                        if ((this.credits > real2) != true)
                        {
                            real1 = this.credits;
                            return this.spawnedEnemies;
                        }
                        num2 += 1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 15
        public override bool ForceSpawn()
        {
            return false;
        }
        // RVA: 0x489AB0 VA: 0x180489AB0
        public SwarmSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies) { }
    }
}
