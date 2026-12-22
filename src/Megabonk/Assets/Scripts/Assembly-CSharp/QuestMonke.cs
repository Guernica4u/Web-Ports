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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4741

using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class QuestMonke : MonoBehaviour
{
    public Animator animator; // 0x20
    public Rigidbody rb; // 0x28
    [global::System.NonSerialized] public Vector3 runDir; // 0x30
    [global::System.NonSerialized] public float speed; // 0x3c
    public GameObject dissapearFx; // 0x40
    [global::System.NonSerialized] public float aliveTime; // 0x48
    [global::System.NonSerialized] public float deadTime; // 0x4c
    [global::System.NonSerialized] public bool isWalking; // 0x50
    [global::System.NonSerialized] public Vector3 savedVelocity; // 0x54
    [global::System.NonSerialized] public float stopMusicAtTime; // 0x60
    [global::System.NonSerialized] public bool isClimbingWall; // 0x64
    [global::System.NonSerialized] public float climbSpeed; // 0x68
    // RVA: 0x49B4A0 VA: 0x18049B4A0
    public void Start()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.forward;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.runDir.x = real2;
            this.runDir.y = real4;
            float real5 = vector31.z;
            this.runDir.z = real5;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.deadTime = MyTime.time + this.aliveTime;
            float real6 = MyTime.time + 10.0f;
            this.stopMusicAtTime = real6;
            MusicController musicController1 = MusicController.Instance;
            if (musicController1 != null)
            {
                musicController1.RefreshFilter(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x49B450 VA: 0x18049B450
    public void OnDestroy()
    {
        MusicController musicController1 = MusicController.Instance;
        if (musicController1 == null)
        {
            throw new NullReferenceException();
        }
        musicController1.RefreshFilter(); return;
    }
    // RVA: 0x49B7B0 VA: 0x18049B7B0
    public void Update()
    {
        AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
        bool flag = currentAnimatorStateInfo.IsName("Walking");
        if (!flag)
        {
            this.isWalking = flag;
            return;
        }
        if (this.isWalking)
        {
            return;
        }
        this.isWalking = true;
        this.rb.isKinematic = true;
    }
    // RVA: 0x49AD10 VA: 0x18049AD10
    public void FixedUpdate()
    {
        if (!this.isWalking)
        {
            return;
        }
        if (MsTime.paused)
        {
            if (this.rb.isKinematic)
            {
                return;
            }
            this.rb.isKinematic = true;
            this.savedVelocity = this.rb.velocity;
            return;
        }
        if (this.rb.isKinematic)
        {
            this.rb.isKinematic = false;
            this.rb.velocity = this.savedVelocity;
        }
        this.TryClimb();
        this.rb.velocity = new Vector3(this.speed * this.runDir.x, this.rb.velocity.y, this.speed * this.runDir.z);
        if (this.isClimbingWall)
        {
            Vector3 normalized = (-this.runDir.normalized + Vector3.up).normalized;
            this.rb.MoveRotation(Quaternion.Slerp(this.rb.rotation, Quaternion.FromToRotation(this.transform.up, normalized) * this.transform.rotation, Time.fixedDeltaTime * 10f));
        }
        else if (Physics.Raycast(this.transform.position, Vector3.down, out RaycastHit raycastHit, 2f))
        {
            Vector3 normalized2 = Vector3.Cross(this.runDir, raycastHit.normal).normalized;
            if (normalized2.sqrMagnitude > 0.001f)
            {
                this.rb.MoveRotation(Quaternion.Slerp(this.rb.rotation, Quaternion.LookRotation(normalized2, raycastHit.normal), Time.fixedDeltaTime * 10f));
            }
        }
        if (MsMapInfo.DespawnEnemyHeight() > this.transform.position.y)
        {
            this.Die();
        }
        if (MsTime.time > this.deadTime)
        {
            this.Die();
        }
        this.isClimbingWall = false;
    }
    // RVA: 0x49B580 VA: 0x18049B580
    public void TryClimb()
    {
        Vector3 position = this.transform.position;
        Ray ray = new Ray(position + Vector3.up * 0.5f, this.runDir.normalized);
        if (!Physics.SphereCast(ray, 0.3f, 2.5f, GameManager.Instance.whatIsGroundAndObjects))
        {
            return;
        }
        Vector3 velocity = this.rb.velocity;
        this.rb.velocity = new Vector3(velocity.x, this.climbSpeed, velocity.z);
        this.isClimbingWall = true;
    }
    // RVA: 0x49AB90 VA: 0x18049AB90
    public void CheckDead()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
        float real4 = MapInfo.DespawnEnemyHeight();
        if ((real4 > real2) != false)
        {
            this.Die();
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real5 = MyTime.time;
        if (((real5) > (this.deadTime)) == false)
        {
            return;
        }
        this.Die(); return;
    }
    // RVA: 0x49AC70 VA: 0x18049AC70
    public void Die()
    {
        GameObject gameObject1;
        if (this.dissapearFx == null)
        {
            gameObject1 = this.dissapearFx;
        }
        else
        {
            this.dissapearFx.SetActive(true);
            if (this.dissapearFx == null)
            {
                gameObject1 = this.dissapearFx;
            }
            else
            {
                Transform transform1 = this.dissapearFx.transform;
                if (transform1 != null)
                {
                    global::WebPort.Raw.SetParent(transform1, null);
                    GameObject gameObject2 = this.gameObject;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject2); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x49B870 VA: 0x18049B870
    public QuestMonke() : base()
    {
        this.speed = 12.0f;
        this.aliveTime = 120.0f;
        this.climbSpeed = 8.0f;
        {} return;
    }
}
