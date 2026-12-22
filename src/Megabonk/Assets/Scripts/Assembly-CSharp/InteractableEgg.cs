using System.Collections;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4786

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableEgg : BaseInteractable
{
    public EnemyData frogEnemyData; // 0x58
    public MyAchievement unlockAchievement; // 0x60
    public LocalizedString localizationEgg; // 0x68
    public MeshRenderer renderer; // 0x70
    public Collider collider; // 0x78
    public Material frogMinimapMaterial; // 0x80
    [global::System.NonSerialized] public List<Enemy> frogEnemies; // 0x88
    [global::System.NonSerialized] public Dictionary<Enemy, InteractableEgg.FrogContainer> frogTargets; // 0x90
    public GameObject breakFx; // 0x98
    [global::System.NonSerialized] public bool done; // 0xa0
    [global::System.NonSerialized] public float playerDistanceThreshold; // 0xa4
    [global::System.NonSerialized] public float edgeDistanceThreshold; // 0xa8
    [global::System.NonSerialized] public float lockDirectionTime; // 0xac
    [global::System.NonSerialized] public float newRandomDirectionInterval; // 0xb0
    // RVA: 0x4C9EE0 VA: 0x1804C9EE0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
    }
    // RVA: 0x4CA600 VA: 0x1804CA600
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
    }
    // RVA: 0x4CA040 VA: 0x1804CA040 Slot: 4
    public override bool Interact()
    {
        object obj27;
        int num1 = 0;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.breakFx == null)
        {
            obj27 = this.breakFx;
        }
        else
        {
            this.breakFx.SetActive(true);
            if (this.renderer == null)
            {
                obj27 = this.renderer;
            }
            else
            {
                this.renderer.enabled = false;
                if (this.collider == null)
                {
                    obj27 = this.collider;
                }
                else
                {
                    this.collider.enabled = false;
                    List<Enemy> list11 = new List<Enemy>();
                    this.frogEnemies = list11;
                    Dictionary<Enemy, InteractableEgg.FrogContainer> dictionary21 = new Dictionary<Enemy, InteractableEgg.FrogContainer>();
                    this.frogTargets = dictionary21;
                    int num2 = 0;
                    float real1 = 0.8f;
                    float real2 = 1.0f;
                    while (true)
                    {
                        float real9;
                        float real10;
                        Transform transform1 = this.transform;
                        if (transform1 == null)
                        {
                            break;
                        }
                        Vector3 vector31 = transform1.position;
                        float real3 = vector31.x;
                        float real4 = vector31.y;
                        float real5 = vector31.z;
                        Vector3 vector32 = UnityEngine.Random.insideUnitSphere;
                        float real11;
                        if (1 != 0)
                        {
                            float real6 = vector32.z;
                            float real7 = vector32.y;
                            float real8 = vector32.x;
                            real9 = vector32.y + vector32.y + real4;
                            real10 = vector32.z + vector32.z + real5;
                            real11 = vector32.x + vector32.x + real3;
                        }
                        else
                        {
                            float real12 = vector32.z;
                            float real13 = vector32.y;
                            float real14 = vector32.x;
                            float real15 = vector32.y + vector32.y + real4;
                            float real16 = vector32.z + vector32.z + real5;
                            float real17 = vector32.x + vector32.x + real3;
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                            real9 = real15;
                            real10 = real16;
                            real11 = real17;
                        }
                        EnemyManager enemyManager1 = EnemyManager.Instance;
                        if (enemyManager1 == null)
                        {
                            break;
                        }
                        Enemy enemy1 = (enemyManager1).SpawnEnemy(this.frogEnemyData, new Vector3 { x = real11, y = real9, z = real10 }, 0, true, EEnemyFlag.None, false, real2);
                        if (enemy1 == null)
                        {
                            break;
                        }
                        enemy1.teleportTime = 0.05f;
                        if (this.frogEnemies == null)
                        {
                            obj27 = this.frogEnemies;
                            break;
                        }
                        object obj37 = null;
                        global::WebPort.Raw.L(this.frogEnemies)._version += 1;
                        if (global::WebPort.Raw.L(this.frogEnemies)._items == null)
                        {
                            obj27 = this.frogEnemies;
                            object[] objectArray1 = global::WebPort.Raw.L(this.frogEnemies)._items;
                            break;
                        }
                        int num6 = global::WebPort.Raw.L(this.frogEnemies)._size;
                        long num7 = unchecked((long)(int)(num6));
                        if (unchecked((uint)(unchecked((int)(num7)))) < unchecked((uint)(global::WebPort.Raw.L(this.frogEnemies)._items.Length)))
                        {
                            global::WebPort.Raw.L(this.frogEnemies)._size = unchecked((int)(num7)) + 0x1;
                            if (unchecked((uint)(unchecked((int)(num7)))) >= unchecked((uint)(global::WebPort.Raw.L(this.frogEnemies)._items.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            global::WebPort.Raw.L(this.frogEnemies)._items[num7] = enemy1;
                        }
                        else
                        {
                            this.frogEnemies.Add(enemy1);
                        }
                        num1 = num2 + 0x1;
                        string text1 = num1.ToString();
                        string text2 = string.Concat("FrogTarget", text1);
                        GameObject gameObject1 = new GameObject(text2);
                        if (gameObject1 == null)
                        {
                            break;
                        }
                        Transform transform2 = gameObject1.transform;
                        Dictionary<Enemy, InteractableEgg.FrogContainer> dictionary22 = this.frogTargets;
                        InteractableEgg.FrogContainer frogContainer1 = (global::InteractableEgg.FrogContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractableEgg.FrogContainer));
                        frogContainer1.target = transform2;
                        if (dictionary22 == null)
                        {
                            break;
                        }
                        dictionary22.Add(enemy1, frogContainer1);
                        enemy1.FollowTarget(transform2);
                        Transform transform3 = enemy1.transform;
                        if (transform3 == null)
                        {
                            break;
                        }
                        Vector3 vector33 = transform3.position;
                        if (transform2 == null)
                        {
                            float real21 = vector33.z;
                            float real22 = vector33.y;
                            float real23 = vector33.x;
                            break;
                        }
                        float real24 = vector33.z;
                        float real25 = vector33.z;
                        float real26 = vector33.y;
                        float real27 = vector33.x;
                        float real28 = vector33.x;
                        float real29 = vector33.y;
                        transform2.position = new Vector3 { x = real27, y = real26, z = real25 };
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 == null)
                        {
                            break;
                        }
                        MinimapCamera minimapCamera1 = myPlayer1.minimapCameraScript;
                        if (minimapCamera1 == null)
                        {
                            break;
                        }
                        minimapCamera1.AddEnemyMinimapIcon(enemy1, this.frogMinimapMaterial, real1);
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        if (EffectManager.Instance == null)
                        {
                            obj27 = EffectManager.Instance;
                            break;
                        }
                        EffectManager.Instance.AttachEnemyHpBar(enemy1);
                        if (!(num2 + 1 < 3))
                        {
                            return true;
                        }
                        num2 += 1;
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_1804ca5e8:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4CA9D0 VA: 0x1804CA9D0
    public void Update()
    {
        if (this.frogEnemies == null || this.frogEnemies.Count <= 0)
        {
            return;
        }
        foreach (MsEnemy enemy in this.frogEnemies)
        {
            if (enemy.state == MsEnemyState.Default)
            {
                enemy.state = MsEnemyState.FollowTarget;
            }
            float num = Vector3.Distance(enemy.transform.position, MsPlayer.Instance.transform.position);
            if (num > this.playerDistanceThreshold)
            {
                float num2 = Vector3.Distance(VectorExtensions.XZVector(enemy.transform.position), VectorExtensions.XZVector(this.frogTargets[enemy].target.position));
                if (2f > num2 || MsTime.time >= this.frogTargets[enemy].lastFoundRandomPositionTime + this.newRandomDirectionInterval)
                {
                    this.frogTargets[enemy].target.position = MsSpawnPositions.GetRandomSpawnPositionOnMap(0f);
                    this.frogTargets[enemy].lastFoundRandomPositionTime = MsTime.time;
                }
                continue;
            }
            Vector3 normalized = (enemy.transform.position - MsPlayer.Instance.transform.position).normalized;
            Vector3 vector = enemy.transform.position + normalized * 20f;
            if (MsTime.time < this.frogTargets[enemy].lockDirectionUntilTime)
            {
                Vector3 normalized2 = VectorExtensions.XZVector(MsMapInfo.mapCenter - enemy.transform.position).normalized;
                vector = enemy.transform.position + normalized2 * 20f;
            }
            else if (enemy.transform.position.x > MsMapInfo.mapBoundsUpper.x - 10f
                || enemy.transform.position.z > MsMapInfo.mapBoundsUpper.z - 10f
                || enemy.transform.position.x < MsMapInfo.mapBoundsLower.x + 10f
                || enemy.transform.position.z < MsMapInfo.mapBoundsLower.z + 10f)
            {
                this.frogTargets[enemy].lockDirectionUntilTime = MsTime.time + this.lockDirectionTime;
            }
            this.frogTargets[enemy].target.position = vector;
        }
    }
    // RVA: 0x4CA750 VA: 0x1804CA750
    public void OnEnemyReleasedFromPool(Enemy enemy)
    {
        if (this.frogEnemies == null)
        {
            return;
        }
        if (!(this.frogEnemies.Contains(enemy)))
        {
            return;
        }
        if (this.frogEnemies == null)
        {
            var obj5 = this.frogEnemies;
        }
        else
        {
            object obj6;
            bool flag2 = this.frogEnemies.Remove(enemy);
            if (this.frogEnemies == null)
            {
                obj6 = this.frogEnemies;
            }
            else
            {
                if (global::WebPort.Raw.L(this.frogEnemies)._size != 0)
                {
                    List<Enemy> list11 = this.frogEnemies;
                    return;
                }
                object obj8 = null;
                MyAchievement myAchievement1 = this.unlockAchievement;
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (!(MyAchievements.IsUnlocked(myAchievement1)))
                {
                    object obj10 = null;
                    if (this.unlockAchievement == null)
                    {
                        obj6 = this.unlockAchievement;
                    }
                    else
                    {
                        string text1 = this.unlockAchievement.internalName;
                        MyAchievements.TryUnlock(text1); return;
                    }
                }
                else
                {
                    EffectManager effectManager1;
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        effectManager1 = EffectManager.Instance;
                    }
                    else if (enemy == null)
                    {
                        effectManager1 = EffectManager.Instance;
                    }
                    else
                    {
                        EffectManager effectManager2 = EffectManager.Instance;
                        GameObject gameObject1 = effectManager2.openChestNormal;
                        Vector3 vector31 = enemy.GetHeadPosition();
                        float real1 = Vector3.up.x + Vector3.up.x + vector31.x;
                        float real2 = Vector3.up.y + Vector3.up.y + vector31.y;
                        float real3 = Vector3.up.z + Vector3.up.z + vector31.z;
                        float real7 = vector31.x;
                        float real8 = vector31.y;
                        float real9 = vector31.z;
                        float real10 = Vector3.up.x + Vector3.up.x + vector31.x;
                        float real11 = Vector3.up.x + Vector3.up.x + vector31.x;
                        float real12 = Vector3.up.x + Vector3.up.y;
                        float real13 = Vector3.up.x + Vector3.up.z;
                        effectManager2.SpawnChest(gameObject1, new Vector3 { x = real10, y = real2, z = real3 });
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C7340 VA: 0x1804C7340 Slot: 5
    public override string GetInteractString()
    {
        if (this.localizationEgg == null)
        {
            throw new NullReferenceException();
        }
        return this.localizationEgg.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4CA030 VA: 0x1804CA030 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x4CB410 VA: 0x1804CB410
    public InteractableEgg() : base()
    {
        this.playerDistanceThreshold = 40.0f;
        this.edgeDistanceThreshold = 10.0f;
        this.lockDirectionTime = 10.0f;
        this.newRandomDirectionInterval = 8.0f;
        this.showOutline = true;
        {} return;
    }

    public partial class FrogContainer
    {
        public Transform target; // 0x10
        public float lastFoundRandomPositionTime; // 0x18
        public float lockDirectionUntilTime; // 0x1c
        // RVA: 0x3A2670 VA: 0x1803A2670
        public FrogContainer(Transform t) : base()
        {
            this.target = t;
        }
    }
}
