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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4779

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableTumbleWeed : BaseInteractable
{
    public const int maxTumbleWeeds = 25;
    [global::System.NonSerialized] public bool broken; // 0x58
    public Rigidbody rb; // 0x60
    [global::System.NonSerialized] public Vector3 desiredVelocity; // 0x68
    [global::System.NonSerialized] public float speed; // 0x74
    [global::System.NonSerialized] public float actualSpeed; // 0x78
    [global::System.NonSerialized] public Vector3 lastPos; // 0x7c
    public AudioSource audio; // 0x88
    [global::System.NonSerialized] public float defaultVolume; // 0x90
    [global::System.NonSerialized] public float startTime; // 0x94
    [global::System.NonSerialized] public float stopTime; // 0x98
    [global::System.NonSerialized] public float scaleMultiplier; // 0x9c
    // RVA: 0x4D0020 VA: 0x1804D0020 Slot: 4
    public override bool Interact()
    {
        if (this.broken)
        {
            return false;
        }
        this.broken = true;
        if (0.75f >= (float)MsRandom.random.NextDouble())
        {
            int xp = MsPlayer.Instance.inventory.playerXp.xp;
            int num = MsXp.XpToNextLevelTotal(xp);
            float num2 = (float)num * 0.1f;
            int num3 = Math.Max((int)Math.Ceiling((double)num2), 5);
            this.SpawnXp(MsPickup.Xp, num3, 0.25f);
        }
        else
        {
            MsMoney.SpawnSilver(this.transform.position);
        }
        this.Despawn();
        return true;
    }
    // RVA: 0x4CF8D0 VA: 0x1804CF8D0
    public void Despawn()
    {
        if ((this.transform.position - MsPlayer.Instance.transform.position).magnitude < 40f)
        {
            GameObject gameObject = MsPool.Instance.tumbleweedBreakPool.Get();
            if (gameObject != null)
            {
                gameObject.transform.position = this.transform.position;
            }
        }
        this.gameObject.SetActive(false);
        MsPool.Instance.tumbleweedPool.Release(this.gameObject);
    }
    // RVA: 0x4D0240 VA: 0x1804D0240
    public void OnEnable()
    {
        this.broken = false;
        RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
        Vector3 vector31 = SpawnPositions.GetRandomSpawnPositionOnMap(999.0f);
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = vector31.x + Vector3.up.x;
        float real5 = vector31.y + Vector3.up.y;
        float real6 = vector31.z + Vector3.up.z;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            transform1.position = new Vector3 { x = real4, y = real5, z = real6 };
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                this.rb.MovePosition(new Vector3 { x = real4, y = real5, z = real6 });
                float real10 = UnityEngine.Random.Range(4.0f, 10.0f);
                this.speed = real10;
                this.FindNewDir();
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                this.startTime = MyTime.time;
                float real11 = MyTime.time;
                float real12 = UnityEngine.Random.Range(45.0f, 60.0f);
                this.stopTime = real12 + real11;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D0400 VA: 0x1804D0400
    public void SpawnXp(EPickup ePickup, int value, float pickupDelay)
    {
        if (value <= 0)
        {
            return;
        }
        int num1 = 0;
        int num2 = value;
        while (true)
        {
            int num3 = ((unchecked((uint)(num1)) >= 10) ? num2 : 1);
            RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
            PickupManager pickupManager1 = PickupManager.Instance;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                break;
            }
            Vector3 vector31 = transform1.position;
            float real1 = vector31.x + Vector3.up.x;
            float real2 = vector31.y + Vector3.up.y;
            float real3 = vector31.z + Vector3.up.z;
            if (pickupManager1 == null)
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                break;
            }
            float real11 = vector31.z;
            float real12 = vector31.y;
            float real13 = vector31.x;
            float real14 = vector31.x + Vector3.up.x;
            float real15 = vector31.y + Vector3.up.y;
            float real16 = vector31.z + Vector3.up.z;
            Pickup pickup1 = pickupManager1.SpawnPickup(ePickup, new Vector3 { x = real1, y = real2, z = real3 }, ((unchecked((uint)(num1)) >= 10) ? num2 : 1), true, pickupDelay);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (pickup1 != null)
            {
                if (GameManager.Instance == null)
                {
                    var obj19 = GameManager.Instance;
                    break;
                }
                MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
                if (myPlayer1 == null)
                {
                    break;
                }
                Transform transform2 = myPlayer1.transform;
                if (pickup1 == null)
                {
                    break;
                }
                pickup1.StartFollowingPlayer(transform2);
            }
            if (num2 - num3 <= 0)
            {
                return;
            }
            if (!(num1 + 1 < value))
            {
                return;
            }
            num1 += 1;
            num2 = num2 - num3;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CFFD0 VA: 0x1804CFFD0 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "BREAK_TUMBLEWEED"); /* tail */
    }
    // RVA: 0x4D0640 VA: 0x1804D0640
    public void Spawn()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
        Vector3 vector31 = SpawnPositions.GetRandomSpawnPositionOnMap(999.0f);
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = vector31.x + Vector3.up.x;
        float real5 = vector31.y + Vector3.up.y;
        float real6 = vector31.z + Vector3.up.z;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            transform1.position = new Vector3 { x = real4, y = real5, z = real6 };
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                this.rb.MovePosition(new Vector3 { x = real4, y = real5, z = real6 });
                float real10 = UnityEngine.Random.Range(4.0f, 10.0f);
                this.speed = real10;
                this.FindNewDir();
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                this.startTime = MyTime.time;
                float real11 = MyTime.time;
                float real12 = UnityEngine.Random.Range(45.0f, 60.0f);
                this.stopTime = real12 + real11;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CFCE0 VA: 0x1804CFCE0
    public void FindNewDir()
    {
        Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        vector31 = VectorExtensions.XZVector(new Vector3 { x = real2, y = real3, z = real4 });
        real1 = vector31.z;
        float real7 = vector31.x;
        float real8 = vector31.y;
        float real9 = vector31.z;
        float real10 = vector31.x;
        float real11 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real7, y = real8, z = real9 };
        vector31 = vector32.normalized;
        this.actualSpeed = 5.0f;
        float real12 = vector31.x;
        float real13 = this.speed * vector31.x;
        float real14 = vector31.y;
        float real15 = this.speed * vector31.y;
        this.desiredVelocity.x = real13;
        this.desiredVelocity.y = real15;
        float real16 = vector31.z;
        float real17 = this.speed * vector31.z;
        this.desiredVelocity.z = real17;
    }
    // RVA: 0x4CFD70 VA: 0x1804CFD70
    public void FixedUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        if ((0f >= MyTime.fixedDeltaTime) == true)
        {
            return;
        }
        if (this.rb != null)
        {
            Rigidbody rigidbody1 = this.rb;
            float real1 = this.desiredVelocity.x;
            Vector3 vector31 = this.rb.velocity;
            float real2 = vector31.y;
            float real3 = this.desiredVelocity.z;
            float real4 = real1;
            float real5 = vector31.y;
            rigidbody1.velocity = new Vector3 { x = real1, y = real5, z = real3 };
            if (this.rb != null)
            {
                float real6 = this.actualSpeed;
                Vector3 vector32 = this.rb.position;
                real4 = vector32.x;
                real3 = vector32.z;
                float real7 = vector32.x;
                float real8 = vector32.y;
                float real9 = vector32.z;
                float real10 = vector32.x;
                float real11 = vector32.y;
                vector32 = VectorExtensions.XZVector(new Vector3 { x = real7, y = real8, z = real9 });
                float real12 = vector32.y - this.lastPos.y;
                real4 = vector32.x - this.lastPos.x;
                float real13 = vector32.z - this.lastPos.z;
                real3 = real13;
                float real14 = vector32.x;
                float real15 = vector32.y;
                float real16 = vector32.z;
                Vector3 vector33 = new Vector3 { x = real4, y = real12, z = real13 };
                float real17 = vector33.magnitude;
                float real18 = (real17 / MyTime.fixedDeltaTime - real6) * 0.1f + real6;
                this.actualSpeed = real18;
                if ((3.0f > real18) != false)
                {
                    this.FindNewDir();
                }
                if (this.rb != null)
                {
                    vector32 = this.rb.position;
                    real3 = vector32.z;
                    float real19 = vector32.x;
                    float real20 = vector32.y;
                    float real21 = vector32.z;
                    float real22 = vector32.x;
                    float real23 = vector32.y;
                    vector32 = VectorExtensions.XZVector(new Vector3 { x = real19, y = real20, z = real21 });
                    float real24 = vector32.x;
                    float real25 = vector32.x;
                    float real26 = vector32.y;
                    float real27 = vector32.y;
                    this.lastPos.x = real25;
                    this.lastPos.y = real27;
                    float real28 = vector32.z;
                    this.lastPos.z = real28;
                    float real29 = MyTime.time;
                    if (((real29) > (this.stopTime)) == false)
                    {
                        return;
                    }
                    this.Despawn();
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D0800 VA: 0x1804D0800
    public InteractableTumbleWeed() : base()
    {
        this.speed = 5.0f;
        this.actualSpeed = 5.0f;
        this.showOutline = true;
        {} return;
    }
}
