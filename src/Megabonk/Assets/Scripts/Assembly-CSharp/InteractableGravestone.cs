using System.Collections;
using System.Collections.Generic;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4764

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableGravestone : BaseInteractable
{
    public LocalizedString localizationName; // 0x58
    [global::System.NonSerialized] public bool done; // 0x60
    public GameObject fx; // 0x68
    public EffectStat[] statEffects; // 0x70
    public static int numInteractions; // static @0x0
    public static string debugName; // static @0x8
    // RVA: 0x4CB820 VA: 0x1804CB820
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableGravestone).TypeHandle);
        InteractableGravestone.numInteractions = 0;
    }
    // RVA: 0x4CB8D0 VA: 0x1804CB8D0 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        this.gameObject.SetActive(false);
        this.fx.SetActive(true);
        this.fx.transform.SetParent(null);
        for (int i = 0; i < this.statEffects.Length; i++)
        {
            EffectStat effectStat = this.statEffects[i];
            effectStat.ApplyEffect();
            string effectName = effectStat.GetEffectName();
            string effectNumber = effectStat.GetEffectNumber();
            if (!string.IsNullOrEmpty(effectNumber) && !string.IsNullOrEmpty(effectName))
            {
                UiManager.Instance.scoreUi.AddScore(effectName, effectNumber, true, true, 1f);
            }
        }
        int num = InteractableGravestone.numInteractions == 0 ? 16 : (InteractableGravestone.numInteractions - 1 == 0 ? 17 : (InteractableGravestone.numInteractions - 1 == 1 ? 40 : 39));
        EnemyData enemyData = DataManager.Instance.GetEnemyData((MsEEnemy)num);
        MsEnemyManager.Instance.SpawnEnemy(enemyData, this.transform.position, 0, false, MsEnemyFlag.None, true, 1f);
        InteractableGravestone.numInteractions++;
        return true;
    }
    // RVA: 0x4C8270 VA: 0x1804C8270 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.localizationName == null)
        {
            throw new NullReferenceException();
        }
        return this.localizationName.GetLocalizedString(); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CB880 VA: 0x1804CB880 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableGravestone).TypeHandle);
        return InteractableGravestone.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableGravestone() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CBC20 VA: 0x1804CBC20
    static InteractableGravestone()
    {
        InteractableGravestone.numInteractions = 0;
        InteractableGravestone.debugName = "Gravestones";
    }
}
