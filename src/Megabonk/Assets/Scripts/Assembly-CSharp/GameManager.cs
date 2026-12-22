using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Utility;
using UnityEngine.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4841

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GameManager : MonoBehaviour
{
    public LayerMask whatIsGround; // 0x20
    public LayerMask whatIsProjectileRaycast; // 0x24
    public LayerMask whatIsEnemy; // 0x28
    public LayerMask whatIsObjects; // 0x2c
    public LayerMask whatIsPlayer; // 0x30
    public LayerMask whatIsGroundAndObjects; // 0x34
    public LayerMask whatIsCameraCollision; // 0x38
    public LayerMask whatIsBlockingRails; // 0x3c
    public LayerMask whatIsProjectileObstruction; // 0x40
    [global::System.NonSerialized] public float gameTimer; // 0x44
    public static GameManager Instance; // static @0x0
    public static Action A_StageStarted; // static @0x8
    public static Action A_RunStarted; // static @0x10
    public static Action A_GameOver; // static @0x18
    public MyPlayer player; // 0x48
    public PlayerCamera playerCamera; // 0x50
    public UiManager uiManager; // 0x58
    public int bossCurses; // 0x60
    [global::System.NonSerialized] public bool inited; // 0x64
    [global::System.NonSerialized] public bool hasSetMapDifficulty; // 0x65
    [global::System.NonSerialized] public float nextGetStageTime; // 0x68
    [global::System.NonSerialized] public float getMaxStageTimeInterval; // 0x6c
    [global::System.NonSerialized] public float lastFoundStageTime; // 0x70
    [global::System.NonSerialized] public bool __field_isGameOver; // 0x74
    [global::System.NonSerialized] public bool __field_isCrypt; // 0x75
    [global::System.NonSerialized] public bool __field_isDungeonTimerStarted; // 0x76
    [global::System.NonSerialized] public float __field_dungeonTimeToComplete; // 0x78
    [global::System.NonSerialized] public bool __field_isDungeonOvertime; // 0x7c
    public static Action A_DungeonStarted; // static @0x20
    public static Action A_DungeonEnded; // static @0x28
    [global::System.NonSerialized] public int __field_cryptIndex; // 0x80
    [global::System.NonSerialized] public bool isPlaying; // 0x84
    public bool cutscene; // 0x85
    public bool isGameOver
    {
        // RVA: 0x504DB0 VA: 0x180504DB0
        get
        {
            return this.__field_isGameOver;
        }
        // RVA: 0x504E00 VA: 0x180504E00
        set
        {
            this.__field_isGameOver = value;
        }
    }
    public bool isCrypt
    {
        // RVA: 0x504D80 VA: 0x180504D80
        get
        {
            return this.__field_isCrypt;
        }
        // RVA: 0x504DD0 VA: 0x180504DD0
        set
        {
            this.__field_isCrypt = value;
        }
    }
    public bool isDungeonTimerStarted
    {
        // RVA: 0x504DA0 VA: 0x180504DA0
        get
        {
            return this.__field_isDungeonTimerStarted;
        }
        // RVA: 0x504DF0 VA: 0x180504DF0
        set
        {
            this.__field_isDungeonTimerStarted = value;
        }
    }
    public float dungeonTimeToComplete
    {
        // RVA: 0x504D70 VA: 0x180504D70
        get
        {
            return this.__field_dungeonTimeToComplete;
        }
        // RVA: 0x504DC0 VA: 0x180504DC0
        set
        {
            this.__field_dungeonTimeToComplete = value;
        }
    }
    public bool isDungeonOvertime
    {
        // RVA: 0x504D90 VA: 0x180504D90
        get
        {
            return this.__field_isDungeonOvertime;
        }
        // RVA: 0x504DE0 VA: 0x180504DE0
        set
        {
            this.__field_isDungeonOvertime = value;
        }
    }
    public int cryptIndex
    {
        // RVA: 0x4CC930 VA: 0x1804CC930
        get
        {
            return this.__field_cryptIndex;
        }
        // RVA: 0x4CC950 VA: 0x1804CC950
        set
        {
            this.__field_cryptIndex = value;
        }
    }
    // RVA: 0x502CF0 VA: 0x180502CF0
    public void Awake()
    {
        this.TryInit(); return;
    }
    // RVA: 0x5044D0 VA: 0x1805044D0
    public void TryInit()
    {
        if (this.inited)
        {
            return;
        }
        this.inited = true;
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            GameManager.Instance = this;
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action1 = PlayerHealth.A_Died;
            Action action2 = new Action(this.OnDied);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 == null)
            {
                goto L_180504841;
            }
            Action action = delegate1 as Action;
            if (action != null)
            {
                goto L_180504843;
            }
            throw new InvalidCastException();
            L_180504843:
            PlayerHealth.A_Died = action;
            Action action3 = delegate1 as Action;
            if (action3 != null)
            {
                goto L_180504845;
            }
            throw new InvalidCastException();
            L_180504845:
            L_180504697:
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Action action4 = EnemyManager.A_StageBossDied;
            Action action5 = new Action(this.OnStageBossDied);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 == null)
            {
                goto L_180504847;
            }
            Action action6 = delegate2 as Action;
            if (action6 != null)
            {
                goto L_180504849;
            }
            throw new InvalidCastException();
            L_180504849:
            EnemyManager.A_StageBossDied = action6;
            Action action7 = delegate2 as Action;
            if (action7 != null)
            {
                goto L_18050484b;
            }
            throw new InvalidCastException();
            L_18050484b:
            L_18050476a:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInit);
            Delegate delegate3 = Delegate.Combine(action11, action12);
            if (delegate3 == null)
            {
                goto L_18050484d;
            }
            Action<PlayerInventory> action13 = delegate3 as Action<PlayerInventory>;
            if (action13 != null)
            {
                goto L_18050484f;
            }
            throw new InvalidCastException();
            L_18050484f:
            MyPlayer.A_PlayerInventoryInitialized = action13;
            Action<PlayerInventory> action14 = delegate3 as Action<PlayerInventory>;
            if (action14 != null)
            {
                goto L_180504851;
            }
            throw new InvalidCastException();
            L_180504851:
            L_180504840:
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    throw new NullReferenceException();
                }
                if (MyPlayer.Instance.hasStarted)
                {
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (this.hasSetMapDifficulty)
                    {
                        var obj25 = myPlayer3.inventory;
                    }
                    else
                    {
                        this.hasSetMapDifficulty = true;
                        PlayerInventory playerInventory1 = myPlayer3.inventory;
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        MapData mapData1 = MapController.__field_currentMap;
                        if (mapData1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if ((MapController.__field_currentMap).eMap == EMap.Graveyard)
                        {
                            if (playerInventory1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            StatInventory statInventory1 = playerInventory1.statInventory;
                            StatModifier statModifier1 = new StatModifier();
                            if (statModifier1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            statModifier1.modification = 1.5f;
                            statModifier1.modifyType = EStatModifyType.Multiplication;
                            statModifier1.stat = EStat.EnemyScalingMultiplier;
                            if (statInventory1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            statInventory1.ChangeStat(statModifier1, true, 0f, true);
                        }
                    }
                }
            }
            return;
            goto L_18050484e;
            L_18050484d:
            MyPlayer.A_PlayerInventoryInitialized = null;
            goto L_180504840;
            L_18050484e:
            goto L_180504848;
            L_180504847:
            EnemyManager.A_StageBossDied = null;
            goto L_18050476a;
            L_180504848:
            goto L_180504842;
            L_180504841:
            PlayerHealth.A_Died = null;
            goto L_180504697;
            L_180504842: ;
        }
    }
    // RVA: 0x503A00 VA: 0x180503A00
    public void OnPlayerInit(PlayerInventory inventory)
    {
        if (this.hasSetMapDifficulty)
        {
            return;
        }
        this.hasSetMapDifficulty = true;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 != null)
        {
            if ((MapController.__field_currentMap).eMap != EMap.Graveyard)
            {
                return;
            }
            if (inventory != null)
            {
                StatInventory statInventory1 = inventory.statInventory;
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 != null)
                {
                    statModifier1.modification = 1.5f;
                    statModifier1.modifyType = EStatModifyType.Multiplication;
                    statModifier1.stat = EStat.EnemyScalingMultiplier;
                    if (statInventory1 != null)
                    {
                        statInventory1.ChangeStat(statModifier1, true, 0f, true);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x502D00 VA: 0x180502D00
    public void CreateInstances()
    {
        object obj1;
        this.TryInit();
        if (this.player == null)
        {
            obj1 = this.player;
        }
        else
        {
            this.player.TryInit();
            if (this.playerCamera == null)
            {
                obj1 = this.playerCamera;
            }
            else
            {
                this.playerCamera.TryInit();
                if (this.uiManager == null)
                {
                    obj1 = this.uiManager;
                }
                else
                {
                    this.uiManager.TryInit(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x502FA0 VA: 0x180502FA0
    public float GetStageTimeMax()
    {
        if (this.nextGetStageTime > MyTime.time) return this.lastFoundStageTime;
        this.nextGetStageTime = MyTime.time + this.getMaxStageTimeInterval;
        if (EnemyManager.Instance == null) return MapController.__field_currentStage.stageTimeline.GetStageTime();
        float t = EnemyManager.Instance.summonerController.GetStageTimeMax();
        if (ChallengesTracker.HasChallengeModifier("speedrun"))
            foreach (var m in ChallengesTracker.challengeModifiers)
                if (m is ChallengeModifierSpeedrun s) t = Mathf.Min(t, s.__field_timeLeftOnStage);
        this.lastFoundStageTime = t;
        return t;
    }
    // RVA: 0x504200 VA: 0x180504200
    public void Start()
    {
        unsafe
        {
            FinalFightController.isFightingFinalBoss = false;
            Action action1 = GameManager.A_StageStarted;
            if (action1 != null)
            {
                action1.Invoke();
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!(MapController.IsFirstStage()))
            {
                return;
            }
            Action action2 = GameManager.A_RunStarted;
            if (action2 == null)
            {
                return;
            }
            action2.Invoke();
            return;
        }
    }
    // RVA: 0x5035E0 VA: 0x1805035E0
    public void OnDestroy()
    {
        this.ResumeEnemyGroundCollision();
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnDied);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        Action action4 = EnemyManager.A_StageBossDied;
        Action action5 = new Action(this.OnStageBossDied);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            EnemyManager.A_StageBossDied = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            EnemyManager.A_StageBossDied = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInit);
        Delegate delegate3 = Delegate.Remove(action11, action12);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action13 = delegate3 as Action<PlayerInventory>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action13;
            Action<PlayerInventory> action14 = delegate3 as Action<PlayerInventory>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x504AA0 VA: 0x180504AA0
    public void Update()
    {
        if (!this.isPlaying)
        {
            return;
        }
        MyPlayer myPlayer1 = this.GetPlayer();
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        float real1 = this.gameTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        bool flag2 = this.__field_isCrypt;
        float real2 = real1 + MyTime.deltaTime;
        this.gameTimer = real2;
        if (flag2)
        {
            if (!(this.__field_isDungeonOvertime))
            {
                float real3 = real1 + MyTime.deltaTime;
                float real4 = MyTime.cryptTimer;
                if (((real4) > (this.__field_dungeonTimeToComplete)) != false)
                {
                    if (!(this.__field_isDungeonOvertime))
                    {
                        object obj6;
                        this.__field_isDungeonOvertime = true;
                        if (this.uiManager == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (this.uiManager.alertUi == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.uiManager.alertUi.SetAlertTimesUp();
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Transform transform1 = myPlayer2.transform;
                        if (transform1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Vector3 vector31 = transform1.position;
                        float real5 = vector31.z;
                        float real6 = vector31.y;
                        float real7 = vector31.x;
                        float real8 = vector31.x;
                        float real9 = vector31.y;
                        RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                        long num2 = ((long)(999.0f));
                        float real16 = 0;
                        Vector3 vector32 = SpawnPositions.GetEnemySpawnPositionAroundPoint(new Vector3 { x = real8, y = real9, z = real5 }, 5.0f, 10.0f, 100, false, num2);
                        float real11 = vector32.z;
                        float real12 = vector32.y;
                        float real13 = vector32.x;
                        float real14 = vector32.x;
                        float real15 = vector32.y;
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                        EnemyManager enemyManager1 = EnemyManager.Instance;
                        if (enemyManager1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        real16 = 1.0f;
                        Enemy enemy1 = (enemyManager1).SpawnBoss(EEnemy.GhostInvincible, 0, EEnemyFlag.Boss, new Vector3 { x = real14, y = real15, z = real11 }, real16);
                    }
                }
            }
        }
    }
    // RVA: 0x502E50 VA: 0x180502E50
    public PlayerMovement GetPlayerMovement()
    {
        PlayerMovement playerMovement1 = PlayerMovement.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (playerMovement1 == null)
        {
            return null;
        }
        return PlayerMovement.Instance;
    }
    // RVA: 0x502EE0 VA: 0x180502EE0
    public MyPlayer GetPlayer()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return null;
        }
        return MyPlayer.Instance;
    }
    // RVA: 0x4B1490 VA: 0x1804B1490
    public float GetAliveTime()
    {
        return this.gameTimer;
    }
    // RVA: 0x502DC0 VA: 0x180502DC0
    public PlayerInventory GetPlayerInventory()
    {
        MyPlayer myPlayer1 = this.GetPlayer();
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return null;
        }
        MyPlayer myPlayer2 = this.GetPlayer();
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        return myPlayer2.inventory;
    }
    // RVA: 0x503950 VA: 0x180503950
    public void OnDied()
    {
        unsafe
        {
            this.__field_isGameOver = true;
            if (GameManager.A_GameOver == null)
            {
                Action action1 = GameManager.A_GameOver;
            }
            else
            {
                GameManager.A_GameOver.Invoke();
            }
            GameManager._DoDeathAnimation_d__41 obj5 = (global::GameManager._DoDeathAnimation_d__41)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::GameManager._DoDeathAnimation_d__41));
            obj5.__1__state = 0;
            ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)); return;
        }
    }
    // RVA: 0x503CF0 VA: 0x180503CF0
    public void OnTeleportAway()
    {
        unsafe
        {
            this.__field_isGameOver = true;
            if (GameManager.A_GameOver == null)
            {
                return;
            }
            GameManager.A_GameOver.Invoke();
            return;
        }
    }
    // RVA: 0x502D50 VA: 0x180502D50
    public IEnumerator DoDeathAnimation()
    {
        return new GameManager._DoDeathAnimation_d__41(0);
    }
    // RVA: 0x503460 VA: 0x180503460
    public bool IsFinalSwarm()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager1 = EnemyManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemyManager1 == null)
        {
            return false;
        }
        EnemyManager enemyManager2 = EnemyManager.Instance;
        if (enemyManager2 == null)
        {
            throw new NullReferenceException();
        }
        return enemyManager2.IsFinalSwarm(); /* tail */
    }
    // RVA: 0x503FF0 VA: 0x180503FF0
    public void StartDungeon(float timeToComplete)
    {
        unsafe
        {
            this.__field_cryptIndex = this.__field_cryptIndex + 1;
            this.__field_dungeonTimeToComplete = timeToComplete;
            this.__field_isCrypt = true;
            this.__field_isDungeonOvertime = false;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            MyTime.cryptTimer = 0.0f;
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("crypt"))
            {
                ChallengeData challengeData1 = ChallengesTracker.GetCurrentChallenge();
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (challengeData1 != null)
                {
                    if (challengeData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real1 = (float)(challengeData1.targetValue);
                    this.__field_dungeonTimeToComplete = real1;
                }
            }
            int num1 = LayerMask.NameToLayer("Enemy");
            int num2 = LayerMask.NameToLayer("Ground");
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreLayerCollision(num1, num2, true);
            int num3 = LayerMask.NameToLayer("Enemy");
            int num4 = LayerMask.NameToLayer("Object");
            Physics.IgnoreLayerCollision(num3, num4, true);
            Action action1 = GameManager.A_DungeonStarted;
            if (action1 != null)
            {
                action1.Invoke();
            }
            return;
        }
    }
    // RVA: 0x5042C0 VA: 0x1805042C0
    public void StopDungeon()
    {
        unsafe
        {
            GameManager gameManager1 = this;
            this.__field_isCrypt = false;
            this.__field_isDungeonOvertime = false;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 != null)
            {
                if (enemyManager1.enemies == null)
                {
                    Dictionary<uint, Enemy> dictionary21 = enemyManager1.enemies;
                }
                else
                {
                    GameManager gameManager2;
                    Dictionary<uint, Enemy>.Enumerator dictionary22 = enemyManager1.enemies.GetEnumerator();
                    Dictionary<uint, Enemy>.Enumerator dictionary23 = dictionary22;
                    long num1 = 0;
                    object obj12 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(dictionary23.MoveNext()))
                            {
                                break;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (!(dictionary23.Current.Value == null))
                            {
                                if (dictionary23.Current.Value == null)
                                {
                                    throw new NullReferenceException();
                                }
                                if (!(dictionary23.Current.Value.IsDead()))
                                {
                                    dictionary23.Current.Value.ReleaseToPoolNextFrame();
                                }
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                        gameManager2 = gameManager1;
                    }
                    dictionary23.Dispose();
                    gameManager2 = this;
                    gameManager2.ResumeEnemyGroundCollision();
                    Action action1 = GameManager.A_DungeonEnded;
                    if (action1 != null)
                    {
                        action1.Invoke();
                    }
                    return;
                }
            }
            throw new NullReferenceException();
            L_1805044be:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x503FE0 VA: 0x180503FE0
    public void StartDungeonTimer()
    {
        if (!(this.__field_isDungeonTimerStarted))
        {
            this.__field_isDungeonTimerStarted = true;
        }
    }
    // RVA: 0x503D50 VA: 0x180503D50
    public void ResumeEnemyGroundCollision()
    {
        int num1 = LayerMask.NameToLayer("Enemy");
        int num2 = LayerMask.NameToLayer("Ground");
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        Physics.IgnoreLayerCollision(num1, num2, false);
        int num3 = LayerMask.NameToLayer("Enemy");
        int num4 = LayerMask.NameToLayer("Object");
        Physics.IgnoreLayerCollision(num3, num4, false); return;
    }
    // RVA: 0x503E20 VA: 0x180503E20
    public void StartDungeonOvertime()
    {
        object obj3;
        if (this.__field_isDungeonOvertime)
        {
            return;
        }
        this.__field_isDungeonOvertime = true;
        if (this.uiManager == null)
        {
            obj3 = this.uiManager;
        }
        else if (this.uiManager.alertUi == null)
        {
            obj3 = this.uiManager;
            var obj4 = this.uiManager.alertUi;
        }
        else
        {
            this.uiManager.alertUi.SetAlertTimesUp();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                    long num2 = ((long)(999.0f));
                    byte num3 = 0;
                    Vector3 vector32 = SpawnPositions.GetEnemySpawnPositionAroundPoint(new Vector3 { x = real4, y = real5, z = real1 }, 5.0f, 10.0f, 100, false, num2);
                    float real7 = vector32.z;
                    float real8 = vector32.y;
                    float real9 = vector32.x;
                    float real10 = vector32.x;
                    float real11 = vector32.y;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    EnemyManager enemyManager1 = EnemyManager.Instance;
                    if (enemyManager1 != null)
                    {
                        num3 = ((byte)(1.0f));
                        Enemy enemy1 = (enemyManager1).SpawnBoss(EEnemy.GhostInvincible, 0, EEnemyFlag.Boss, new Vector3 { x = real10, y = real11, z = real7 }, num3);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5032A0 VA: 0x1805032A0
    public static float GetViewDistance()
    {
        return 50.0f;
    }
    // RVA: 0x503290 VA: 0x180503290
    public static float GetViewDistanceSqr()
    {
        return 2500.0f;
    }
    // RVA: 0x502DB0 VA: 0x180502DB0
    public static float GetEnemyTeleportDistance()
    {
        return 75.0f;
    }
    // RVA: 0x502DA0 VA: 0x180502DA0
    public static float GetEnemyTeleportDistanceSqr()
    {
        return 5625.0f;
    }
    // RVA: 0x503530 VA: 0x180503530
    public bool IsTimeFreeze()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            return false;
        }
        if (MyPlayer.Instance.inventory == null)
        {
            return false;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            object obj3;
            if (myPlayer2.inventory == null)
            {
                obj3 = myPlayer2.inventory;
            }
            else
            {
                PlayerStatusEffects playerStatusEffects1 = myPlayer2.inventory.statusEffects;
                if (playerStatusEffects1 == null)
                {
                    obj3 = myPlayer2.inventory;
                }
                else
                {
                    return playerStatusEffects1.HasStatusEffect(EStatusEffect.TimeFreeze); /* tail */
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4EA190 VA: 0x1804EA190
    public bool IsPlaying()
    {
        return this.isPlaying;
    }
    // RVA: 0x503390 VA: 0x180503390
    public bool IsFinalBossDead()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (MapController.isFinalBossStage)
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = enemyManager1.__field_stageBossIsDead;
            return flag1;
        }
        return false;
    }
    // RVA: 0x5041F0 VA: 0x1805041F0
    public void StartPlaying()
    {
        this.isPlaying = true;
    }
    // RVA: 0x5032B0 VA: 0x1805032B0
    public bool HasEnteredBossRoom()
    {
        GraveyardBossRoom graveyardBossRoom1;
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        if (RsgController.Instance == null)
        {
            graveyardBossRoom1 = null;
        }
        else
        {
            graveyardBossRoom1 = RsgController.Instance.roomBoss;
            RsgController rsgController1 = RsgController.Instance;
        }
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (graveyardBossRoom1 != null);
        if (flag1)
        {
            if (RsgController.Instance == null)
            {
                var obj3 = RsgController.Instance;
            }
            else
            {
                GraveyardBossRoom graveyardBossRoom2 = RsgController.Instance.roomBoss;
                if (graveyardBossRoom2 != null)
                {
                    bool flag2 = graveyardBossRoom2.__field_hasSpawnedBoss;
                    return flag2;
                }
            }
            throw new NullReferenceException();
        }
        return flag1;
    }
    // RVA: 0x503B20 VA: 0x180503B20
    public void OnStageBossDied()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (!MapController.isFinalBossStage)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager1 = EnemyManager.Instance;
        if (enemyManager1 != null)
        {
            if (enemyManager1.enemies == null)
            {
                var obj2 = enemyManager1.enemies;
            }
            else
            {
                Dictionary<uint, Enemy>.ValueCollection dictionary21 = enemyManager1.enemies.Values;
                if (dictionary21 != null)
                {
                    Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary22 = dictionary21.GetEnumerator();
                    Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary23 = dictionary22;
                    ;
                    long num1 = 0;
                    object obj7 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(dictionary23.MoveNext()))
                            {
                                break;
                            }
                            if (dictionary23.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary23.Current.EnemyDied(null);
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    dictionary23.Dispose();
                    return;
                }
            }
        }
        throw new NullReferenceException();
        L_180503cdd:
        throw new NullReferenceException();
    }
    // RVA: 0x504D50 VA: 0x180504D50
    public GameManager() : base()
    {
        this.getMaxStageTimeInterval = 0.1f;
        this.__field_cryptIndex = -1;
        {} return;
    }

    // iterator state machine for DoDeathAnimation (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoDeathAnimation_d__41 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public float _animationTime_5__2; // 0x20
        public float _time_5__3; // 0x24
        public Transform _playerTransform_5__4; // 0x28
        public Vector3 _rotationPoint_5__5; // 0x30
        public Vector3 _rotationAxis_5__6; // 0x3c
        public Quaternion _initialRotation_5__7; // 0x48
        public Vector3 _radiusVector_5__8; // 0x58
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoDeathAnimation_d__41(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x510FE0 VA: 0x180510FE0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                GameManager.Instance.cutscene = true;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                MyPlayer.Instance.playerRenderer.ResetMaterial();
                MyTime.Pause();
                PlayerCamera.Instance.DeathCamera();
                UiManager.Instance.deathScreen.PlayAudio();
                this._animationTime_5__2 = 2f;
                this._time_5__3 = 0f;
                this._playerTransform_5__4 = MyPlayer.Instance.transform;
                this._rotationPoint_5__5 = MyPlayer.Instance.playerMovement.GetRbFeetPosition() + Vector3.up * 0.2f;
                this._rotationAxis_5__6 = MyPlayer.Instance.playerRenderer.transform.forward;
                this._initialRotation_5__7 = this._playerTransform_5__4.rotation;
                this._radiusVector_5__8 = this._playerTransform_5__4.position - this._rotationPoint_5__5;
            }
            else if (state == 2)
            {
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this._time_5__3 >= 1f)
            {
                UiManager.Instance.deathScreen.StartDeathScreen();
                return false;
            }

            this._time_5__3 = Mathf.Min(this._time_5__3 + Time.deltaTime / this._animationTime_5__2, 1f);
            float t = Mathf.Clamp01(Easing.InPower(this._time_5__3, 5));
            Quaternion q = Quaternion.AngleAxis(t * 90f, this._rotationAxis_5__6);
            this._playerTransform_5__4.position = this._rotationPoint_5__5 + q * this._radiusVector_5__8;
            this._playerTransform_5__4.rotation = q * this._initialRotation_5__7;
            this.__2__current = null;
            this.__1__state = 2;
            return true;
        }
        // RVA: 0x511630 VA: 0x180511630 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
