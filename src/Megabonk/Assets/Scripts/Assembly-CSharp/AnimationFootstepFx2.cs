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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4670

using Assets.Scripts.Objects.Pooling;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class AnimationFootstepFx2 : MonoBehaviour
{
    public Transform leftFoot; // 0x20
    public Transform rightFoot; // 0x28
    // RVA: 0x34B770 VA: 0x18034B770
    public void RightFoot2()
    {
        if (this.rightFoot == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.rightFoot.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        this.Spawn(new Vector3 { x = real2, y = real3, z = real4 });
    }
    // RVA: 0x34B720 VA: 0x18034B720
    public void LeftFoot2()
    {
        if (this.leftFoot == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.leftFoot.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        this.Spawn(new Vector3 { x = real2, y = real3, z = real4 });
    }
    // RVA: 0x34B7C0 VA: 0x18034B7C0
    public void Spawn(Vector3 position)
    {
        GameObject gameObject = MsPool.Instance.footstepPool.Get();
        if (gameObject == null)
        {
            return;
        }
        gameObject.transform.position = position;
        gameObject.transform.rotation = Quaternion.LookRotation(-this.transform.forward);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AnimationFootstepFx2() : base()
    {
        {} return;
    }
}
