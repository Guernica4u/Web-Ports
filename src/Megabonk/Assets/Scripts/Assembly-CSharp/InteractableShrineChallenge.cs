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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4773

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableShrineChallenge : BaseInteractable
{
    public GameObject minimapIcon; // 0x58
    public GameObject alertIcon; // 0x60
    [global::System.NonSerialized] public bool done; // 0x68
    public GameObject fx; // 0x70
    [global::System.NonSerialized] public HashSet<Enemy> enemies; // 0x78
    public static Action A_Completed; // static @0x0
    [global::System.NonSerialized] public bool hasGivenReward; // 0x80
    public static string debugName; // static @0x8
    // RVA: 0x4CDE90 VA: 0x1804CDE90
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.EnemyDied);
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
    // RVA: 0x4CE890 VA: 0x1804CE890
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.EnemyDied);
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
    // RVA: 0x4CE250 VA: 0x1804CE250 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        MsChallengeSummoner challengeSummoner = new MsChallengeSummoner(0, new List<MsEEnemy>());
        float num = UnityEngine.Random.Range(0f, 1f);
        bool flag = 0.5f > num;
        this.enemies = new HashSet<MsEnemy>();
        Vector3 position = this.transform.position;
        Vector3 normalized = VectorExtensions.XZVector(position - MsPlayer.Instance.transform.position).normalized;
        Vector3 vector = position + normalized * 10f + Vector3.up * 100f;
        Vector3 ground = MsRaycastUtility.RayToGround(vector, 9999f);
        if ((ground - vector).sqrMagnitude >= 1e-10f)
        {
            position = ground;
        }
        foreach (MsEnemy enemy in challengeSummoner.SpawnEnemies(flag, position))
        {
            this.enemies.Add(enemy);
        }
        foreach (MsEnemy enemy2 in this.enemies)
        {
            enemy2.MakeChallenge();
        }
        this.fx.SetActive(true);
        UnityEngine.Object.Destroy(this.minimapIcon);
        UnityEngine.Object.Destroy(this.alertIcon);
        this.OnDestroy();
        return true;
    }
    // RVA: 0x4C5060 VA: 0x1804C5060 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x4CDFE0 VA: 0x1804CDFE0
    public void EnemyDied(Enemy enemy)
    {
        unsafe
        {
            if (!this.done)
            {
                return;
            }
            if (this.hasGivenReward)
            {
                return;
            }
            if (this.enemies != null)
            {
                goto L_1804ce1a8;
            }
            var obj5 = this.enemies;
            L_1804ce1a7:
            throw new NullReferenceException();
            L_1804ce1a8:
            if (this.enemies.Contains(enemy))
            {
                if (this.enemies == null)
                {
                    throw new NullReferenceException();
                }
                bool flag2 = this.enemies.Remove(enemy);
            }
            if (this.enemies == null)
            {
                throw new NullReferenceException();
            }
            if (this.enemies.Count > 0)
            {
                var obj7 = this.enemies;
            }
            else
            {
                EffectManager effectManager1;
                this.hasGivenReward = true;
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                if (enemy == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = EffectManager.Instance.openChestNormal;
                EffectManager effectManager2 = EffectManager.Instance;
                Vector3 vector31 = enemy.GetCenterPosition();
                float real1 = vector31.z;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.z;
                float real5 = vector31.x;
                float real6 = vector31.y;
                effectManager2.SpawnChest(gameObject1, new Vector3 { x = real2, y = real3, z = real4 });
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(this);
                RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineChallenge).TypeHandle);
                Action action1 = InteractableShrineChallenge.A_Completed;
                if (action1 != null)
                {
                    action1.Invoke();
                }
            }
            return;
        }
    }
    // RVA: 0x4CE200 VA: 0x1804CE200 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_CHALLENGE"); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CE1B0 VA: 0x1804CE1B0 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineChallenge).TypeHandle);
        return InteractableShrineChallenge.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShrineChallenge() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CE9E0 VA: 0x1804CE9E0
    static InteractableShrineChallenge()
    {
        InteractableShrineChallenge.debugName = "Challenges";
    }
}
