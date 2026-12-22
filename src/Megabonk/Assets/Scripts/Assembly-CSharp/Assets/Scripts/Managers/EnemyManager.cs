using System.Collections;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5536

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Managers
{

    public partial class EnemyManager : MonoBehaviour
    {
        public EnemyData testEnemy; // 0x20
        public Dictionary<uint, Enemy> enemies; // 0x28
        public Dictionary<Collider, Enemy> collidersToEnemies; // 0x30
        public Dictionary<GameObject, Enemy> gameobjectsToEnemies; // 0x38
        [global::System.NonSerialized] public Dictionary<int, int> waveEnemies; // 0x40
        [global::System.NonSerialized] public uint id; // 0x48
        public static EnemyManager Instance; // static @0x0
        public bool enabledWaves; // 0x4c
        public SummonerController summonerController; // 0x50
        [global::System.NonSerialized] public List<Enemy> stageBosses; // 0x58
        public static Action A_StageBossDied; // static @0x8
        [global::System.NonSerialized] public bool __field_stageBossIsDead; // 0x60
        public static int maxNumEnemiesPooled; // static @0x10
        public int numEnemies; // 0x64
        [global::System.NonSerialized] public float nextDebuffTickTime; // 0x68
        [global::System.NonSerialized] public float zoomValue; // 0x6c
        [global::System.NonSerialized] public float currentValue; // 0x70
        [global::System.NonSerialized] public bool started; // 0x74
        public bool stageBossIsDead
        {
            // RVA: 0x3A5DE0 VA: 0x1803A5DE0
            get
            {
                return this.__field_stageBossIsDead;
            }
            // RVA: 0x3A5DF0 VA: 0x1803A5DF0
            set
            {
                this.__field_stageBossIsDead = value;
            }
        }
        // RVA: 0x4195D0 VA: 0x1804195D0
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemyManager1 != null)
            {
                GameObject gameObject1 = this.gameObject;
                UnityEngine.Object.Destroy(gameObject1); return;
            }
            else
            {
                EnemyManager.Instance = this;
                RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
                Action<Enemy> action12 = new Action<Enemy>(this.RemoveEnemy);
                Delegate delegate1 = Delegate.Combine(action11, action12);
                if (delegate1 != null)
                {
                    Action<Enemy> action13 = delegate1 as Action<Enemy>;
                    if (action13 == null)
                    {
                        throw new InvalidCastException();
                    }
                    Enemy.A_EnemyReleasedFromPool = action13;
                    Action<Enemy> action14 = delegate1 as Action<Enemy>;
                    if (action14 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    Enemy.A_EnemyReleasedFromPool = null;
                }
                return;
            }
        }
        // RVA: 0x41AAF0 VA: 0x18041AAF0
        public void Start()
        {
            SummonerController summonerController1 = new SummonerController();
            this.summonerController = summonerController1;
        }
        // RVA: 0x419E30 VA: 0x180419E30
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemyManager1 != this)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action12 = new Action<Enemy>(this.RemoveEnemy);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<Enemy> action13 = delegate1 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action13;
                Action<Enemy> action14 = delegate1 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
            if (this.summonerController == null)
            {
                throw new NullReferenceException();
            }
            this.summonerController.Cleanup();
        }
        // RVA: 0x41A8F0 VA: 0x18041A8F0
        public Enemy SpawnEnemy(EnemyData enemyData, int summonerId, bool forceSpawn, EEnemyFlag flag = (EEnemyFlag)0, bool useDirectionBias = true)
        {
            Vector3 pos = SpawnPositions.GetEnemySpawnPosition(enemyData, 50, useDirectionBias);
            return pos == SpawnPositions.INVALID_POS ? null : this.SpawnEnemy(enemyData, pos, summonerId, forceSpawn, flag, true, 1f);
        }
        // RVA: 0x41A3F0 VA: 0x18041A3F0
        public Enemy SpawnEnemy(EnemyData enemyData, Vector3 pos, int waveNumber, bool forceSpawn = false, EEnemyFlag flag = (EEnemyFlag)0, bool canBeElite = true, float extraSizeMultiplier = 1f)
        {
            if (pos == SpawnPositions.INVALID_POS) return null;
            if (!forceSpawn && this.numEnemies >= this.GetNumMaxEnemies()) return null;
            GameObject go = PoolManager.Instance.enemyPool.Get();
            if (go == null) return null;
            if (!this.gameobjectsToEnemies.TryGetValue(go, out Enemy enemy)) this.gameobjectsToEnemies.Add(go, enemy = go.GetComponent<Enemy>());
            enemy.InitEnemy(this.id++, enemyData, pos, waveNumber, flag, canBeElite, extraSizeMultiplier);
            this.enemies.Add(enemy.__field_id, enemy);
            if (!this.collidersToEnemies.ContainsKey(enemy.collider)) this.collidersToEnemies.Add(enemy.collider, enemy);
            this.waveEnemies.TryGetValue(waveNumber, out int n);
            this.waveEnemies[waveNumber] = n + 1;
            this.numEnemies++;
            return enemy;
        }
        // RVA: 0x41A200 VA: 0x18041A200
        public Enemy SpawnBoss(EEnemy eEnemy, int summonerId, EEnemyFlag enemyFlag, Vector3 pos, float extraSizeMultiplier = 1.0f)
        {
            unsafe
            {
                GameManager gameManager1;
                if (DataManager.Instance != null)
                {
                    goto L_18041a3df;
                }
                var obj1 = DataManager.Instance;
                L_18041a3de:
                throw new NullReferenceException();
                L_18041a3df:
                EnemyData enemyData1 = DataManager.Instance.GetEnemyData(eEnemy);
                var obj3 = pos.x;
                float real2 = pos.z;
                float real3 = pos.x;
                float real4 = pos.y;
                float real5 = pos.x;
                float real6 = pos.y;
                Enemy enemy1 = this.SpawnEnemy(enemyData1, new Vector3 { x = real3, y = real4, z = real2 }, summonerId, true, enemyFlag, false, extraSizeMultiplier);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (enemy1 == null)
                {
                    return null;
                }
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                if (GameManager.Instance.bossCurses <= 0)
                {
                    gameManager1 = GameManager.Instance;
                }
                else if (eEnemy == EEnemy.GhostInvincible)
                {
                    gameManager1 = GameManager.Instance;
                }
                else
                {
                    if (enemy1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    enemy1.SetSwarmMultiplierHp((float)(GameManager.Instance.bossCurses) * 0.16f + 1.0f);
                }
                if (!((bool)(((int)(enemyFlag) & (int)(4)) != 0)))
                {
                    return enemy1;
                }
                if (this.stageBosses == null)
                {
                    throw new NullReferenceException();
                }
                object obj7 = null;
                global::WebPort.Raw.L(this.stageBosses)._version += 1;
                if (global::WebPort.Raw.L(this.stageBosses)._items == null)
                {
                    throw new NullReferenceException();
                }
                int num4 = global::WebPort.Raw.L(this.stageBosses)._size;
                long num5 = unchecked((long)(int)(num4));
                if (unchecked((uint)(unchecked((int)(num5)))) < unchecked((uint)(global::WebPort.Raw.L(this.stageBosses)._items.Length)))
                {
                    global::WebPort.Raw.L(this.stageBosses)._size = unchecked((int)(num5)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num5)))) >= unchecked((uint)(global::WebPort.Raw.L(this.stageBosses)._items.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    global::WebPort.Raw.L(this.stageBosses)._items[num5] = enemy1;
                    return enemy1;
                }
                this.stageBosses.Add(enemy1);
                return enemy1;
            }
        }
        // RVA: 0x41A000 VA: 0x18041A000
        public void RemoveEnemy(Enemy enemy)
        {
            unsafe
            {
                object obj7;
                if (enemy != null)
                {
                    goto L_18041a1f5;
                }
                L_18041a1f4:
                throw new NullReferenceException();
                L_18041a1f5:
                if (this.enemies == null)
                {
                    throw new NullReferenceException();
                }
                uint num1 = enemy.__field_id;
                bool flag1 = this.enemies.Remove(num1);
                this.numEnemies -= 1;
                if (this.waveEnemies == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = enemy.__field_waveNumber;
                if (this.waveEnemies.ContainsKey(num2))
                {
                    if (this.waveEnemies == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num3 = enemy.__field_waveNumber;
                    Dictionary<int, int> dictionary22 = this.waveEnemies;
                    int num4 = this.waveEnemies[num3];
                    dictionary22[num3] = (num4 - 0x1);
                }
                if (!(enemy.IsStageBoss()))
                {
                    return;
                }
                if (this.stageBosses == null)
                {
                    throw new NullReferenceException();
                }
                bool flag4 = this.stageBosses.Remove(enemy);
                if (this.stageBosses == null)
                {
                    throw new NullReferenceException();
                }
                if (global::WebPort.Raw.L(this.stageBosses)._size > 0)
                {
                    var obj11 = this.stageBosses;
                    return;
                }
                List<Enemy> list11 = new List<Enemy>();
                this.stageBosses = list11;
                this.__field_stageBossIsDead = true;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                Action action1 = EnemyManager.A_StageBossDied;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x41AA30 VA: 0x18041AA30
        public void StageBossDied()
        {
            unsafe
            {
                List<Enemy> list11 = new List<Enemy>();
                this.stageBosses = list11;
                this.__field_stageBossIsDead = true;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                Action action1 = EnemyManager.A_StageBossDied;
                if (action1 != null)
                {
                    action1.Invoke();
                }
                return;
            }
        }
        // RVA: 0x419800 VA: 0x180419800
        public bool CanSpawnEnemy()
        {
            int num1 = this.numEnemies;
            int num2 = this.GetNumMaxEnemies();
            return num1 < num2;
        }
        // RVA: 0x419DF0 VA: 0x180419DF0
        public bool HasMaxEnemies()
        {
            int num1 = this.numEnemies;
            int num2 = this.GetNumMaxEnemies();
            return num1 >= num2;
        }
        // RVA: 0x419D60 VA: 0x180419D60
        public int GetNumMaxEnemies()
        {
            if (this.summonerController == null)
            {
                return 550;
            }
            if (!this.summonerController.isFinalSwarmStarted)
            {
                SummonerController summonerController1 = this.summonerController;
                return 550;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return (((120.0f > MyTime.finalSwarmTimer) == false) ? 300 : 400);
        }
        // RVA: 0x419D50 VA: 0x180419D50
        public int GetNumEnemies()
        {
            return this.numEnemies;
        }
        // RVA: 0x419B50 VA: 0x180419B50
        public int GetEnemiesFromSummoner(int wave)
        {
            Dictionary<int, int> dictionary21;
            if (this.waveEnemies == null)
            {
                dictionary21 = this.waveEnemies;
            }
            else
            {
                if (!(this.waveEnemies.ContainsKey(wave)))
                {
                    return 0;
                }
                if (this.waveEnemies == null)
                {
                    dictionary21 = this.waveEnemies;
                }
                else
                {
                    return this.waveEnemies[wave];
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x419E10 VA: 0x180419E10
        public bool IsFinalSwarm()
        {
            if (this.summonerController == null)
            {
                return false;
            }
            return this.summonerController.isFinalSwarmStarted;
        }
        // RVA: 0x41AB50 VA: 0x18041AB50
        public void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (MyPlayer.Instance.inventory == null)
                {
                    return;
                }
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    myPlayer3.IsDead(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x419820 VA: 0x180419820
        public void FixedUpdate()
        {
            EnemyManager enemyManager1;
            object obj10;
            Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary21 = default;
            long num1 = 0;
            if (GameManager.Instance != null)
            {
                goto L_180419b3c;
            }
            var obj7 = GameManager.Instance;
            L_180419b29:
            throw new NullReferenceException();
            L_180419b3c:
            if ((0f >= GameManager.Instance.gameTimer) == true)
            {
                var obj8 = GameManager.Instance;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.nextDebuffTickTime)) == false)
            {
                enemyManager1 = this;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(DebuffUtility).TypeHandle);
                float real3 = real2 + DebuffUtility.debuffCooldownSeconds;
                this.nextDebuffTickTime = real3;
                if (this.enemies == null)
                {
                    throw new NullReferenceException();
                }
                float real4 = real2 + DebuffUtility.debuffCooldownSeconds;
                Dictionary<uint, Enemy>.ValueCollection dictionary22 = this.enemies.Values;
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary23 = dictionary22.GetEnumerator();
                dictionary21 = dictionary23;
                ;
                while (true)
                {
                    if (!(dictionary21.MoveNext()))
                    {
                        break;
                    }
                    if (dictionary21.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary21.Current.DebuffTick();
                }
                dictionary21.Dispose();
                enemyManager1 = this;
            }
            if (enemyManager1.enemies == null)
            {
                throw new NullReferenceException();
            }
            Dictionary<uint, Enemy>.ValueCollection dictionary24 = enemyManager1.enemies.Values;
            if (dictionary24 == null)
            {
                throw new NullReferenceException();
            }
            Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary25 = dictionary24.GetEnumerator();
            dictionary21 = dictionary25;
            ;
            EnemyManager enemyManager2 = enemyManager1;
            while (true)
            {
                if (!(dictionary21.MoveNext()))
                {
                    break;
                }
                if (dictionary21.Current == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Current.MyFixedUpdate();
            }
            dictionary21.Dispose();
            EnemyManager enemyManager3 = enemyManager2;
            if (!enemyManager3.enabledWaves)
            {
                return;
            }
            if (enemyManager3.summonerController == null)
            {
                throw new NullReferenceException();
            }
            enemyManager3.summonerController.Tick();
            return;
            L_180419b2f:
            throw new NullReferenceException();
            L_180419b3b:
            throw new NullReferenceException();
        }
        // RVA: 0x419BE0 VA: 0x180419BE0
        public bool GetEnemy(Collider collider, out Enemy enemy)
        {
            bool found = this.collidersToEnemies.TryGetValue(collider, out enemy);
            if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
            return found && !(enemy != null && enemy.IsDeadOrDyingNextFrame());
        }
        // RVA: 0x419CC0 VA: 0x180419CC0
        public bool GetEnemy(GameObject enemyObject, out Enemy enemy)
        {
            Dictionary<GameObject, Enemy> dictionary21 = this.gameobjectsToEnemies;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = dictionary21.TryGetValue(enemyObject, out enemy);
            bool flag2;
            if (flag1)
            {
                flag2 = flag1;
            }
            else
            {
                object obj6 = null;
                flag2 = false;
            }
            return flag2;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void TestSpawnEnemy()
        {
        }
        // RVA: 0x41ACD0 VA: 0x18041ACD0
        public EnemyManager() : base()
        {
            Dictionary<uint, Enemy> dictionary21 = new Dictionary<uint, Enemy>();
            this.enemies = dictionary21;
            Dictionary<Collider, Enemy> dictionary22 = new Dictionary<Collider, Enemy>();
            this.collidersToEnemies = dictionary22;
            Dictionary<GameObject, Enemy> dictionary23 = new Dictionary<GameObject, Enemy>();
            this.gameobjectsToEnemies = dictionary23;
            Dictionary<int, int> dictionary24 = new Dictionary<int, int>();
            this.waveEnemies = dictionary24;
            List<Enemy> list11 = new List<Enemy>();
            this.stageBosses = list11;
            {} return;
        }
        // RVA: 0x41AC90 VA: 0x18041AC90
        static EnemyManager()
        {
            EnemyManager.maxNumEnemiesPooled = 700;
        }
    }
}
