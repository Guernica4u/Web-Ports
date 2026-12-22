using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5732

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning.New
{

    public partial class SummonerController
    {
        public StageSummoner stageSummoner; // 0x10
        [global::System.NonSerialized] public SpecialSkeletonSummoner specialSkeletonSummoner; // 0x18
        [global::System.NonSerialized] public BaseSummoner swarmSummoner; // 0x20
        [global::System.NonSerialized] public BaseSummoner finalSwarmSummoner; // 0x28
        [global::System.NonSerialized] public List<BaseSummoner> summoners; // 0x30
        [global::System.NonSerialized] public int id; // 0x38
        [global::System.NonSerialized] public int currentTimelineEvent = -1; // 0x3c
        [global::System.NonSerialized] public StageTimeline timeline; // 0x40
        public static Action A_SwarmStarted; // static @0x0
        public static Action A_FinalSwarmStarted; // static @0x8
        public static Action A_MiniBoss; // static @0x10
        public static Action A_FinalSwarmStopped; // static @0x18
        [global::System.NonSerialized] public float lastAddedNewEnemyTime; // 0x48
        [global::System.NonSerialized] public bool hadEventThisTick; // 0x4c
        [global::System.NonSerialized] public float swarmOverAtTime; // 0x50
        [global::System.NonSerialized] public int __field_minibossCount; // 0x54
        [global::System.NonSerialized] public List<EEnemy> minibossPool; // 0x58
        [global::System.NonSerialized] public bool isFinalSwarmStarted; // 0x60
        [global::System.NonSerialized] public float bossDeadGracePeriod; // 0x64
        [global::System.NonSerialized] public bool isFinalBossDead; // 0x68
        [global::System.NonSerialized] public bool areSummonersDestroyed; // 0x69
        public int minibossCount
        {
            // RVA: 0x4891E0 VA: 0x1804891E0
            get
            {
                return this.__field_minibossCount;
            }
            // RVA: 0x4891F0 VA: 0x1804891F0
            set
            {
                this.__field_minibossCount = value;
            }
        }
        // RVA: 0x488E60 VA: 0x180488E60
        public SummonerController() : base()
        {
            List<EEnemy> list11 = new List<EEnemy>();
            this.minibossPool = list11;
            this.bossDeadGracePeriod = 10.0f;
            List<BaseSummoner> list12 = new List<BaseSummoner>();
            this.summoners = list12;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            StageData stageData1 = MapController.__field_currentStage;
            if (stageData1 != null)
            {
                goto L_1804891c2;
            }
            L_1804891c1:
            throw new NullReferenceException();
            L_1804891c2:
            this.timeline = stageData1.stageTimeline;
            if (!(MapController.isFinalBossStage))
            {
                int num1 = this.id;
                this.id = num1 + 0x1;
                if (this.timeline == null)
                {
                    throw new NullReferenceException();
                }
                List<EEnemy> list13 = this.timeline.startEnemies;
                StageSummoner stageSummoner1 = new StageSummoner(num1, list13);
                this.stageSummoner = stageSummoner1;
                int num2 = this.id;
                this.id = num2 + 0x1;
                List<EEnemy> list14 = new List<EEnemy>();
                SpecialSkeletonSummoner specialSkeletonSummoner1 = new SpecialSkeletonSummoner(num2, list14);
                this.specialSkeletonSummoner = specialSkeletonSummoner1;
                this.AddSummoner(this.stageSummoner);
                this.AddSummoner(this.specialSkeletonSummoner);
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnBossDied);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
        }
        // RVA: 0x488920 VA: 0x180488920
        public void Tick()
        {
            if (GameManager.Instance == null)
            {
                GameManager gameManager1 = GameManager.Instance;
            }
            else
            {
                if (!GameManager.Instance.isPlaying)
                {
                    GameManager gameManager2 = GameManager.Instance;
                    return;
                }
                this.TickTimeline();
                if (this.summoners == null)
                {
                    List<BaseSummoner> list11 = this.summoners;
                }
                else
                {
                    List<BaseSummoner>.Enumerator list12 = this.summoners.GetEnumerator();
                    List<BaseSummoner>.Enumerator list13 = list12;
                    long num1 = 0;
                    object obj7 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(list13.MoveNext()))
                            {
                                break;
                            }
                            if (list13.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            list13.Current.Tick();
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    list13.Dispose();
                    return;
                }
            }
            throw new NullReferenceException();
            L_180488a4a:
            throw new NullReferenceException();
        }
        // RVA: 0x487A60 VA: 0x180487A60
        public float GetMaxTimeLength()
        {
            if (this.timeline == null)
            {
                throw new NullReferenceException();
            }
            return this.timeline.GetStageTime(); /* tail */
        }
        // RVA: 0x4883F0 VA: 0x1804883F0
        public void TickTimeline()
        {
            this.hadEventThisTick = false;
            float end = GameManager.Instance.HasEnteredBossRoom() ? 600f : this.timeline.GetStageTime();
            if (MyTime.stageTimer >= end && !this.isFinalSwarmStarted) this.StartFinalSwarm();
            if (MapController.isFinalBossStage || GameManager.Instance.HasEnteredBossRoom() || this.isFinalSwarmStarted || this.isFinalBossDead) return;
            if (this.swarmSummoner != null && MyTime.stageTimer >= this.swarmOverAtTime)
            {
                BaseSummoner s = this.swarmSummoner;
                this.summoners.Remove(s);
                s.Cleanup();
                this.swarmSummoner = null;
            }
            int next = this.currentTimelineEvent + 1;
            if (next < this.timeline.events.Count && MyTime.stageTimer >= Mathf.RoundToInt(this.timeline.events[next].timeMinutes * 60f))
            {
                this.StartEvent(next);
                this.hadEventThisTick = true;
            }
            if (MyTime.stageTimer >= this.timeline.checkNewEnemyInterval + this.lastAddedNewEnemyTime) this.TryAddNewEnemyCard();
        }
        // RVA: 0x487A80 VA: 0x180487A80
        public float GetStageTimeMax()
        {
            object obj1;
            if (GameManager.Instance == null)
            {
                obj1 = GameManager.Instance;
            }
            else
            {
                if (GameManager.Instance.HasEnteredBossRoom())
                {
                    return 600.0f;
                }
                if (this.timeline == null)
                {
                    obj1 = this.timeline;
                }
                else
                {
                    return this.timeline.GetStageTime(); /* tail */
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x486F10 VA: 0x180486F10
        public bool AreEventsDisabled()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!MapController.isFinalBossStage)
            {
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                return GameManager.Instance.HasEnteredBossRoom(); /* tail */
            }
            return true;
        }
        // RVA: 0x488A60 VA: 0x180488A60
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
        // RVA: 0x487F50 VA: 0x180487F50
        public void StartEvent(int eventIndex)
        {
            unsafe
            {
                object obj5;
                this.currentTimelineEvent = eventIndex;
                if (this.timeline == null)
                {
                    obj5 = this.timeline;
                }
                else if (this.timeline.events == null)
                {
                    obj5 = this.timeline;
                    var obj6 = this.timeline.events;
                }
                else
                {
                    TimelineEvent timelineEvent1 = this.timeline.events[eventIndex];
                    if (timelineEvent1 != null)
                    {
                        if (unchecked((int)(timelineEvent1.eTimelineEvent)) == 0)
                        {
                            Exception exception1 = new Exception("Not added yet");
                            throw exception1;
                        }
                        int num1 = unchecked((int)(timelineEvent1.eTimelineEvent)) - 1;
                        if (num1 == 0)
                        {
                            this.EventMiniboss(timelineEvent1); return;
                        }
                        else
                        {
                            if (num1 != 1)
                            {
                                return;
                            }
                            int num2 = this.id;
                            this.id = num2 + 0x1;
                            List<EEnemy> list11 = timelineEvent1.enemies;
                            SwarmSummoner swarmSummoner1 = new SwarmSummoner(num2, list11);
                            this.swarmSummoner = swarmSummoner1;
                            this.AddSummoner(this.swarmSummoner);
                            if (this.stageSummoner == null)
                            {
                                var obj15 = this.stageSummoner;
                            }
                            else
                            {
                                this.stageSummoner.slowmodeMultiplier = 0.0f;
                                this.stageSummoner.slowmode = true;
                                StageSummoner stageSummoner1 = this.stageSummoner;
                                float real1 = timelineEvent1.duration;
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                stageSummoner1.slowmodeOverAtTime = real1 + MyTime.time;
                                float real2 = real1 + MyTime.time;
                                int num3 = Mathf.RoundToInt(timelineEvent1.timeMinutes * 60.0f);
                                float real3 = (float)(num3) + timelineEvent1.duration - 1.0f;
                                this.swarmOverAtTime = real3;
                                Action action1 = SummonerController.A_SwarmStarted;
                                if (action1 == null)
                                {
                                    return;
                                }
                                action1.Invoke();
                                return;
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4878D0 VA: 0x1804878D0
        public void EventSwarm(TimelineEvent timelineEvent)
        {
            unsafe
            {
                int num1 = this.id;
                this.id = num1 + 0x1;
                if (timelineEvent != null)
                {
                    List<EEnemy> list11 = timelineEvent.enemies;
                    SwarmSummoner swarmSummoner1 = new SwarmSummoner(num1, list11);
                    this.swarmSummoner = swarmSummoner1;
                    this.AddSummoner(this.swarmSummoner);
                    if (this.stageSummoner == null)
                    {
                        StageSummoner stageSummoner1 = this.stageSummoner;
                    }
                    else
                    {
                        this.stageSummoner.slowmodeMultiplier = 0.0f;
                        this.stageSummoner.slowmode = true;
                        StageSummoner stageSummoner2 = this.stageSummoner;
                        float real1 = timelineEvent.duration;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        stageSummoner2.slowmodeOverAtTime = real1 + MyTime.time;
                        float real2 = real1 + MyTime.time;
                        int num2 = Mathf.RoundToInt(timelineEvent.timeMinutes * 60.0f);
                        float real3 = (float)(num2) + timelineEvent.duration - 1.0f;
                        this.swarmOverAtTime = real3;
                        Action action1 = SummonerController.A_SwarmStarted;
                        if (action1 != null)
                        {
                            action1.Invoke();
                        }
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x487240 VA: 0x180487240
        public void EventMiniboss(TimelineEvent timelineEvent)
        {
            if (this.minibossPool.Count <= 0) this.minibossPool.AddRange(this.timeline.minibosses);
            int k = MyRandom.random.Next(0, this.minibossPool.Count);
            EnemyData data = DataManager.Instance.GetEnemyData(this.minibossPool[k]);
            this.minibossPool.RemoveAt(k);
            for (int i = 0; i < GameManager.Instance.bossCurses + 1; i++)
            {
                Vector3 pos = SpawnPositions.GetEnemySpawnPositionBiased(null, MyPlayer.Instance.GetSpawnDirectionBias(), 50, 15f);
                if (pos == SpawnPositions.INVALID_POS) pos = MyPlayer.Instance.transform.position;
                if (EnemyManager.Instance.SpawnBoss(data.enemyName, this.id, EEnemyFlag.SummonerMiniboss, pos, 1f) == null)
                    Debug.LogError("Boss is null, failed to spawn mini boss");
            }
            this.stageSummoner.slowmodeMultiplier = 0.25f;
            this.stageSummoner.slowmode = true;
            this.stageSummoner.slowmodeOverAtTime = MyTime.time + 20f;
            this.__field_minibossCount++;
            SummonerController.A_MiniBoss?.Invoke();
        }
        // RVA: 0x486FD0 VA: 0x180486FD0
        public bool CanAddNewEnemyCard()
        {
            if (this.hadEventThisTick)
            {
                return false;
            }
            if (this.isFinalSwarmStarted)
            {
                return false;
            }
            if (this.swarmSummoner != null)
            {
                return false;
            }
            return true;
        }
        // RVA: 0x3A5DE0 VA: 0x1803A5DE0
        public bool IsFinalSwarm()
        {
            return this.isFinalSwarmStarted;
        }
        // RVA: 0x4881A0 VA: 0x1804881A0
        public void StartFinalSwarm()
        {
            if (this.isFinalSwarmStarted) return;
            this.isFinalSwarmStarted = true;
            this.TryStopSummoners();
            this.finalSwarmSummoner = new SwarmSummoner(this.id++, new List<EEnemy> { (EEnemy)16 });
            this.AddSummoner(this.finalSwarmSummoner);
            SummonerController.A_FinalSwarmStarted?.Invoke();
        }
        // RVA: 0x488330 VA: 0x180488330
        public void StopFinalSwarm()
        {
            this.isFinalSwarmStarted = false;
            this.areSummonersDestroyed = false;
            this.TryStopSummoners();
            int num1 = this.id;
            this.id = num1 + 0x1;
            if (this.timeline == null)
            {
                throw new NullReferenceException();
            }
            List<EEnemy> list11 = this.timeline.startEnemies;
            StageSummoner stageSummoner1 = new StageSummoner(num1, list11);
            this.stageSummoner = stageSummoner1;
            this.AddSummoner(this.stageSummoner);
            this.areSummonersDestroyed = false;
        }
        // RVA: 0x486E60 VA: 0x180486E60
        public void AddSummoner(BaseSummoner summoner)
        {
            if (this.summoners != null)
            {
                object obj3 = null;
                global::WebPort.Raw.L(this.summoners)._version += 1;
                if (global::WebPort.Raw.L(this.summoners)._items == null)
                {
                    object obj4 = global::WebPort.Raw.L(this.summoners)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(this.summoners)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(this.summoners)._items.Length)))
                    {
                        global::WebPort.Raw.L(this.summoners)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(this.summoners)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(this.summoners)._items[num2] = summoner;
                        return;
                    }
                    this.summoners.Add(summoner); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4871D0 VA: 0x1804871D0
        public void DestroySummoner(BaseSummoner summoner)
        {
            if (this.summoners == null)
            {
                List<BaseSummoner> list11 = this.summoners;
            }
            else
            {
                bool flag1 = this.summoners.Remove(summoner);
                if (summoner != null)
                {
                    summoner.Cleanup(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x487C20 VA: 0x180487C20
        public List<Enemy> SpawnStageBoss(Vector3 pos)
        {
            if (this.stageSummoner != null)
            {
                this.stageSummoner.slowmodeMultiplier = 0.5f;
                this.stageSummoner.slowmode = true;
                StageSummoner stageSummoner1 = this.stageSummoner;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time + 30.0f;
                stageSummoner1.slowmodeOverAtTime = real1;
            }
            List<Enemy> list11 = new List<Enemy>();
            if (GameManager.Instance != null)
            {
                goto L_180487f42;
            }
            var obj19 = GameManager.Instance;
            L_180487f41:
            throw new NullReferenceException();
            L_180487f42:
            int num1 = GameManager.Instance.bossCurses;
            if (num1 + 1 <= 0)
            {
                return list11;
            }
            int num2 = 0;
            float real2 = 7.0f;
            float real3 = pos.x;
            float real4 = pos.y;
            float real5 = pos.z;
            float real6 = 1.0f;
            while (true)
            {
                float real18;
                float real19;
                object obj24;
                object obj25;
                Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
                float real7 = vector31.z;
                float real8 = vector31.x;
                float real9 = vector31.y;
                float real10 = vector31.z;
                float real11 = vector31.x;
                float real12 = vector31.y;
                Vector3 vector32 = VectorExtensions.XZVector(new Vector3 { x = real8, y = real9, z = real10 });
                float real20;
                if (1 != 0)
                {
                    float real13 = vector32.z;
                    float real14 = vector32.y;
                    float real15 = vector32.x;
                    float real16 = vector32.z * real2 + real5;
                    float real17 = vector32.y * real2 + real4;
                    real18 = vector32.x * real2 + real3;
                    real19 = vector32.y * real2 + real4;
                    real20 = vector32.z * real2 + real5;
                }
                else
                {
                    float real21 = vector32.z;
                    float real22 = vector32.y;
                    float real23 = vector32.x;
                    float real24 = vector32.x * real2 + real3;
                    float real25 = vector32.y * real2 + real4;
                    float real26 = vector32.z * real2 + real5;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    real18 = real24;
                    real19 = real25;
                    real20 = real26;
                }
                if (this.timeline == null)
                {
                    throw new NullReferenceException();
                }
                if (this.timeline.boss == null)
                {
                    throw new NullReferenceException();
                }
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 == null)
                {
                    throw new NullReferenceException();
                }
                Enemy enemy1 = (enemyManager1).SpawnBoss(this.timeline.boss.enemyName, -1, EEnemyFlag.StageBoss, new Vector3 { x = real18, y = real19, z = real20 }, real6);
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                object obj30 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    throw new NullReferenceException();
                }
                int num4 = global::WebPort.Raw.L(list11)._size;
                long num5 = unchecked((long)(int)(num4));
                if (unchecked((uint)(unchecked((int)(num5)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    global::WebPort.Raw.L(list11)._size = unchecked((int)(num5)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num5)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        break;
                    }
                    global::WebPort.Raw.L(list11)._items[num5] = enemy1;
                }
                else
                {
                    list11.Add(enemy1);
                }
                if (!(num2 + 1 < num1 + 1))
                {
                    return list11;
                }
                num2 += 1;
                real3 = real18;
                real4 = real19;
                real5 = real20;
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x487AF0 VA: 0x180487AF0
        public void OnBossDied(bool isLastStage)
        {
            float real3;
            this.TryStopSummoners();
            this.isFinalBossDead = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (GameManager.Instance != null)
            {
                goto L_180487c0f;
            }
            var obj3 = GameManager.Instance;
            float real1 = MyTime.stageTimer;
            L_180487c0e:
            throw new NullReferenceException();
            L_180487c0f:
            float real2 = MyTime.stageTimer;
            if (GameManager.Instance.HasEnteredBossRoom())
            {
                real3 = 600.0f;
            }
            else
            {
                if (this.timeline == null)
                {
                    throw new NullReferenceException();
                }
                float real4 = this.timeline.GetStageTime();
                real3 = real4;
            }
            float real5 = real3 - this.bossDeadGracePeriod;
            if (((real5) > (real2)) != false)
            {
                float real6 = this.GetStageTimeMax();
                float real7 = this.bossDeadGracePeriod;
                MyTime.stageTimer = real6 - real7;
            }
        }
        // RVA: 0x488C80 VA: 0x180488C80
        public void TryStopSummoners()
        {
            SummonerController summonerController2;
            SummonerController summonerController1 = this;
            if (this.areSummonersDestroyed)
            {
                return;
            }
            this.areSummonersDestroyed = true;
            List<BaseSummoner> list11 = Enumerable.ToList<BaseSummoner>(this.summoners);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            List<BaseSummoner>.Enumerator list12 = list11.GetEnumerator();
            List<BaseSummoner>.Enumerator list13 = list12;
            ;
            long num1 = 0;
            object obj10 = null;
            try
            {
                while (true)
                {
                    if (!(list13.MoveNext()))
                    {
                        break;
                    }
                    if (this.summoners == null)
                    {
                        throw new NullReferenceException();
                    }
                    bool flag2 = this.summoners.Remove(list13.Current);
                    if (list13.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    list13.Current.Cleanup();
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
                summonerController2 = summonerController1;
            }
            list13.Dispose();
            summonerController2 = this;
            List<BaseSummoner> list14 = new List<BaseSummoner>();
            summonerController2.summoners = list14;
            return;
            L_180488e3f:
            throw new NullReferenceException();
            L_180488e45:
            throw new NullReferenceException();
        }
        // RVA: 0x486FF0 VA: 0x180486FF0
        public void Cleanup()
        {
            InteractableBossSpawner.A_BossDefeated -= this.OnBossDied;
            foreach (BaseSummoner summoner in this.summoners.ToArray())
            {
                this.summoners.Remove(summoner);
                summoner.Cleanup();
            }
        }
    }
}
