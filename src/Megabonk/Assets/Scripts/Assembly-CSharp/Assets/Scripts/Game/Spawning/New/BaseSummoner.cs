using UnityEngine;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5731

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning.New
{

    public abstract partial class BaseSummoner
    {
        [global::System.NonSerialized] public float credits; // 0x10
        [global::System.NonSerialized] public List<EnemyCard> cards; // 0x18
        [global::System.NonSerialized] public float giveCreditsTimer; // 0x20
        [global::System.NonSerialized] public float spendCreditsTimer; // 0x24
        public const int maxEnemiesPerSecond = 500;
        public const int maxEnemiesPerCycle = 200;
        [global::System.NonSerialized] public int enemiesThisSecond; // 0x28
        [global::System.NonSerialized] public int nextSecond; // 0x2c
        [global::System.NonSerialized] public int id; // 0x30
        public bool slowmode; // 0x34
        [global::System.NonSerialized] public float slowmodeMultiplier; // 0x38
        [global::System.NonSerialized] public float slowmodeOverAtTime; // 0x3c
        [global::System.NonSerialized] public bool isWaveMode; // 0x40
        [global::System.NonSerialized] public float waveModeOverAtTime; // 0x44
        [global::System.NonSerialized] public List<EnemyCard> waveModeCards; // 0x48
        [global::System.NonSerialized] public List<EEnemy> currentEnemies; // 0x50
        [global::System.NonSerialized] public List<Enemy> spawnedEnemies; // 0x58
        // RVA: 0x46DC50 VA: 0x18046DC50
        public BaseSummoner(int id, List<EEnemy> defaultEnemies) : base()
        {
            this.slowmodeMultiplier = 0.5f;
            List<Enemy> list11 = new List<Enemy>();
            this.spawnedEnemies = list11;
            this.Init();
            List<EEnemy> list12 = new List<EEnemy>(defaultEnemies);
            this.currentEnemies = list12;
            this.id = id;
            float real1 = this.GetInitialCredits();
            this.credits = real1;
            List<EEnemy> list13 = this.GetEnemies();
            List<EnemyCard> list14 = this.GenerateCards(list13);
            this.cards = list14;
            Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
            Action<EStat> action12 = new Action<EStat>(this.OnStatUpdated);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<EStat> action13 = delegate1 as Action<EStat>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatsNew.A_StatUpdate = action13;
                Action<EStat> action14 = delegate1 as Action<EStat>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatsNew.A_StatUpdate = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnPlayerInventoryInitialized);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<PlayerInventory> action17 = delegate2 as Action<PlayerInventory>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action17;
                Action<PlayerInventory> action18 = delegate2 as Action<PlayerInventory>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
        }
        // RVA: 0x46C560 VA: 0x18046C560
        public void Cleanup()
        {
            Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
            Action<EStat> action12 = new Action<EStat>(this.OnStatUpdated);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<EStat> action13 = delegate1 as Action<EStat>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatsNew.A_StatUpdate = action13;
                Action<EStat> action14 = delegate1 as Action<EStat>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatsNew.A_StatUpdate = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnPlayerInventoryInitialized);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<PlayerInventory> action17 = delegate2 as Action<PlayerInventory>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action17;
                Action<PlayerInventory> action18 = delegate2 as Action<PlayerInventory>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
        }
        // RVA: 0x46D990 VA: 0x18046D990
        public void Tick()
        {
            float real2;
            if (this.isWaveMode)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                if (((real1) >= (this.waveModeOverAtTime)) != false)
                {
                    this.isWaveMode = false;
                }
            }
            if (!(this.slowmode))
            {
                real2 = 1.0f;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real3 = MyTime.time;
                if ((real3 >= this.slowmodeOverAtTime) == true)
                {
                    this.slowmode = false;
                    real2 = 1.0f;
                }
                else
                {
                    real2 = this.slowmodeMultiplier;
                }
            }
            float real4 = this.giveCreditsTimer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real5 = real2 * MyTime.fixedDeltaTime + real4;
            this.giveCreditsTimer = real5;
            float real6 = real2 * MyTime.fixedDeltaTime + this.spendCreditsTimer;
            this.spendCreditsTimer = real6;
            if ((real5 >= 1.0f) != false)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(enemyManager1.HasMaxEnemies()))
                {
                    float real7 = this.credits;
                    float real8 = this.GetBaseCreditsPerSecond();
                    float real9 = this.GetMultiplier();
                    this.credits = real9 * real8 + real7;
                }
                this.giveCreditsTimer = 0.0f;
            }
            float real10 = this.spendCreditsTimer;
            float real11 = this.GetSummonInterval();
            if (((real10) >= (real11)) != false)
            {
                List<Enemy> list11 = this.SpendCredits(true);
                this.spendCreditsTimer = 0.0f;
            }
            float real12 = MyTime.time;
            float real13 = (float)(this.nextSecond);
            if ((real12 > real13) != false)
            {
                float real14 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real15 = Math.Ceiling(real14);
                this.enemiesThisSecond = 0;
                int num1 = (real15 >= -2147483648d && real15 < 2147483648d ? unchecked((int)real15) : int.MinValue) + 1;
                this.nextSecond = num1;
            }
            this.TickExtra();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public virtual void TickExtra()
        {
        }
        // RVA: 0x46C7A0 VA: 0x18046C7A0
        public void GenerateCardsForSummoner(List<EEnemy> enemies)
        {
            List<EnemyCard> list11 = this.GenerateCards(enemies);
            this.cards = list11;
        }
        // RVA: 0x46C7D0 VA: 0x18046C7D0 Slot: 5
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
        // RVA: 0x46D2D0 VA: 0x18046D2D0
        public void RefreshCardWeights()
        {
            unsafe
            {
                List<EnemyCard> list11;
                if (this.cards == null)
                {
                    list11 = this.cards;
                }
                else
                {
                    List<EnemyCard>.Enumerator list12 = this.cards.GetEnumerator();
                    List<EnemyCard>.Enumerator list13 = list12;
                    long num1 = 0;
                    object obj12 = null;
                    float real6 = 1.0f;
                    float real1 = 0.04f;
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
                        if (list13.Current.enemy == null)
                        {
                            throw new NullReferenceException();
                        }
                        var obj14 = list13.Current.enemy.creditCost;
                        list13.Current.cost = obj14;
                        if (list13.Current.enemy == null)
                        {
                            throw new NullReferenceException();
                        }
                        { list13.Current.weight = 1f; }
                        if (list13.Current.isElite != false)
                        {
                            bool flag2 = PlayerStats.HasStats();
                            float real2;
                            if (!flag2)
                            {
                                real2 = real6;
                            }
                            else
                            {
                                float real3 = PlayerStats.GetStat(EStat.EliteSpawnIncrease);
                                real2 = real3;
                            }
                            float real4 = list13.Current.cost + list13.Current.cost;
                            list13.Current.cost = real4;
                            float real5 = real2 * real1 * list13.Current.weight;
                            list13.Current.weight = real5;
                        }
                    }
                    list13.Dispose();
                    BaseSummoner baseSummoner1 = this;
                    List<EnemyCard> list14 = baseSummoner1.cards;
                    RuntimeHelpers.RunClassConstructor(typeof(BaseSummoner.__c).TypeHandle);
                    Comparison<EnemyCard> comparison11 = BaseSummoner.__c.__9__22_0;
                    Comparison<EnemyCard> obj18;
                    if (comparison11 != null)
                    {
                        obj18 = comparison11;
                    }
                    else
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(BaseSummoner.__c).TypeHandle);
                        BaseSummoner.__c obj19 = BaseSummoner.__c.__9;
                        Comparison<EnemyCard> comparison12 = new Comparison<EnemyCard>(obj19._RefreshCardWeights_b__22_0);
                        BaseSummoner.__c.__9__22_0 = comparison12;
                        obj18 = comparison12;
                    }
                    if (list14 != null)
                    {
                        list14.Sort(obj18);
                        if (baseSummoner1.cards == null)
                        {
                            list11 = baseSummoner1.cards;
                        }
                        else
                        {
                            List<EnemyCard>.Enumerator list15 = baseSummoner1.cards.GetEnumerator();
                            list13 = list15;
                            num1 = 0;
                            ;
                            try
                            {
                                L_18046d590:
                                if (list13.MoveNext())
                                {
                                    goto L_18046d590;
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
                }
                throw new NullReferenceException();
                L_18046d5f1:
                throw new NullReferenceException();
                L_18046d5f7:
                throw new NullReferenceException();
                L_18046d5fc:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x46C440 VA: 0x18046C440
        public void AddCredits()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(enemyManager1.HasMaxEnemies()))
            {
                float real1 = this.credits;
                float real2 = this.GetBaseCreditsPerSecond();
                float real3 = this.GetMultiplier();
                this.credits = real3 * real2 + real1;
            }
        }
        // RVA: 0x46CCE0 VA: 0x18046CCE0
        public float GetCreditsPerSecond()
        {
            float real1 = this.GetBaseCreditsPerSecond();
            float real2 = this.GetMultiplier();
            return real2 * real1;
        }
        // RVA: 0x46D740 VA: 0x18046D740 Slot: 6
        public virtual List<Enemy> SpendCredits(bool useWeights = true)
        {
            object obj15;
            if (this.spawnedEnemies == null)
            {
                obj15 = this.spawnedEnemies;
            }
            else
            {
                float real1;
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
                if (((this.credits) > (0f)) == false)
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
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    EnemyManager enemyManager1 = EnemyManager.Instance;
                    if (enemyManager1 == null)
                    {
                        break;
                    }
                    if (enemyManager1.HasMaxEnemies())
                    {
                        if (!(this.ForceSpawn()))
                        {
                            return this.spawnedEnemies;
                        }
                    }
                    EnemyCard enemyCard1 = this.GetRandomCard(useWeights);
                    if (enemyCard1 == null)
                    {
                        return this.spawnedEnemies;
                    }
                    float real3 = this.credits - enemyCard1.cost;
                    this.credits = real3;
                    bool flag3 = enemyCard1.isElite;
                    int num3 = this.id;
                    EnemyManager enemyManager2 = EnemyManager.Instance;
                    EnemyData enemyData1 = enemyCard1.enemy;
                    bool flag4 = this.ForceSpawn();
                    bool flag5 = this.UseDirectionBias();
                    if (enemyManager2 == null)
                    {
                        break;
                    }
                    var obj21 = (flag3 ? 1 : 0);
                    Enemy enemy1 = enemyManager2.SpawnEnemy(enemyData1, num3, flag4, ((global::Assets.Scripts.Actors.Enemies.EEnemyFlag)(obj21)), flag5);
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
            throw new NullReferenceException();
        }
        // RVA: 0x46CDD0 VA: 0x18046CDD0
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
        // RVA: 0x46D620 VA: 0x18046D620
        public void SetSlowmode(float multiplier, float duration)
        {
            this.slowmodeMultiplier = multiplier;
            this.slowmode = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.slowmodeOverAtTime = duration + MyTime.time;
        }
        // RVA: 0x46D6A0 VA: 0x18046D6A0
        public void SetWaveMode(List<EEnemy> waveEnemies, float duration)
        {
            this.isWaveMode = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.waveModeOverAtTime = duration + MyTime.time;
            float real1 = duration + MyTime.time;
            List<EnemyCard> list11 = this.GenerateCards(waveEnemies);
            this.waveModeCards = list11;
        }
        // RVA: 0x46CD20 VA: 0x18046CD20
        public float GetMultiplier()
        {
            if (!(this.UseMultiplier()))
            {
                return 1.0f;
            }
            float real1 = PlayerStats.GetStat(EStat.Difficulty);
            RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
            float real2 = CombatScaling.GetStageMultiplier();
            return real2 * 0.4f + (real1 * 0.7f + 1.0f);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 7
        public virtual bool UseMultiplier()
        {
            return true;
        }
        // RVA: 0x46C4F0 VA: 0x18046C4F0
        public bool CanEarnCredits()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = enemyManager1.HasMaxEnemies();
            return !(flag1);
        }
        // RVA: 0x46D2C0 VA: 0x18046D2C0
        public void OnStatUpdated(EStat stat)
        {
            if (stat != EStat.EliteSpawnIncrease)
            {
                return;
            }
            this.RefreshCardWeights(); return;
        }
        // RVA: 0x46D2B0 VA: 0x18046D2B0
        public void OnPlayerInventoryInitialized(PlayerInventory playerInventory)
        {
            this.RefreshCardWeights(); return;
        }
        public abstract void Init();
        public abstract List<EEnemy> GetEnemies();
        public abstract float GetSummonInterval();
        public abstract float GetBaseCreditsPerSecond();
        public abstract float GetInitialCredits();
        public abstract int GetNumTargetEnemies();
        public abstract bool UseDirectionBias();
        public abstract bool ForceSpawn();

        [Serializable]
        public sealed partial class __c
        {
            public static BaseSummoner.__c __9; // static @0x0
            public static Comparison<EnemyCard> __9__21_0; // static @0x8
            public static Comparison<EnemyCard> __9__22_0; // static @0x10
            public static Func<EnemyCard, float> __9__27_0; // static @0x18
            public static Func<EnemyCard, float> __9__27_1; // static @0x20
            // RVA: 0x48A370 VA: 0x18048A370
            static __c()
            {
                BaseSummoner.__c obj1 = new BaseSummoner.__c();
                BaseSummoner.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x48A190 VA: 0x18048A190
            public int _GenerateCards_b__21_0(EnemyCard card1, EnemyCard card2)
            {
                if (card1 != null)
                {
                    if (card2 != null)
                    {
                        return card1.cost.CompareTo(card2.cost); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x48A190 VA: 0x18048A190
            public int _RefreshCardWeights_b__22_0(EnemyCard card1, EnemyCard card2)
            {
                if (card1 != null)
                {
                    if (card2 != null)
                    {
                        return card1.cost.CompareTo(card2.cost); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x48A1C0 VA: 0x18048A1C0
            public float _GetRandomCard_b__27_0(EnemyCard c)
            {
                if (c == null)
                {
                    throw new NullReferenceException();
                }
                return c.cost;
            }
            // RVA: 0x48A1E0 VA: 0x18048A1E0
            public float _GetRandomCard_b__27_1(EnemyCard card)
            {
                if (card == null)
                {
                    throw new NullReferenceException();
                }
                return card.weight;
            }
        }
    }
}
