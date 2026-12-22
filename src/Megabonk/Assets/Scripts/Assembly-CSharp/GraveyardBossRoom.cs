using System.Collections;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4852

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GraveyardBossRoom : MonoBehaviour
{
    public Transform playerTeleportTransform; // 0x20
    public Transform bossSpawnTransform; // 0x28
    public InteractableGhostBossLeave interactableGhostBossLeave; // 0x30
    [global::System.NonSerialized] public bool __field_isFightingBoss; // 0x38
    [global::System.NonSerialized] public Enemy bossEnemy; // 0x40
    [global::System.NonSerialized] public float spawnBossAtTime; // 0x48
    [global::System.NonSerialized] public bool __field_hasSpawnedBoss; // 0x4c
    public Light directionalLight; // 0x50
    public AegisRenderer bossShields; // 0x58
    public MusicTrack musicTrackBoss; // 0x60
    [global::System.NonSerialized] public float timer; // 0x68
    public static float darknessLightIntensityMultiplier; // static @0x0
    public static bool isPlayerInsideLight; // static @0x4
    public static Action A_BossDied; // static @0x8
    public BossLamp[] lamps; // 0x70
    [global::System.NonSerialized] public int lampCount; // 0x78
    [global::System.NonSerialized] public float lightDropFromLamps; // 0x7c
    [global::System.NonSerialized] public float currentLightIntensity; // 0x80
    [global::System.NonSerialized] public float defaultLightIntensity; // 0x84
    [global::System.NonSerialized] public Color defaultAmbientLight; // 0x88
    [global::System.NonSerialized] public float bossDeadGracePeriod; // 0x98
    [global::System.NonSerialized] public float bossDeadAtTime; // 0x9c
    public bool isBossDefeated; // 0xa0
    [global::System.NonSerialized] public float bdLightFadeDuration; // 0xa4
    [global::System.NonSerialized] public float bdLightStartFadeDelay; // 0xa8
    [global::System.NonSerialized] public float bdLightStartIntensity; // 0xac
    [global::System.NonSerialized] public float bdLightIntensity; // 0xb0
    [global::System.NonSerialized] public float openGateDelay; // 0xb4
    [global::System.NonSerialized] public bool hasOpenedGate; // 0xb8
    public GraveyardBossMetalGate metalGate; // 0xc0
    [global::System.NonSerialized] public bool hasUsedDamageOtherThanLamps; // 0xc8
    public Transform lava; // 0xd0
    public Transform risingObjects; // 0xd8
    public Transform pillars; // 0xe0
    public AudioSource sfxRumble; // 0xe8
    public ShakePreset rumbleShake; // 0xf0
    [global::System.NonSerialized] public float lavaInterval; // 0xf8
    [global::System.NonSerialized] public float lavaDuration; // 0xfc
    [global::System.NonSerialized] public float lavaRiseTime; // 0x100
    [global::System.NonSerialized] public float lavaStartTime; // 0x104
    [global::System.NonSerialized] public float lavaEndTime; // 0x108
    [global::System.NonSerialized] public float lavaRiseTimer; // 0x10c
    [global::System.NonSerialized] public Vector3 risingObjectsPositionDefault; // 0x110
    [global::System.NonSerialized] public Vector3 risingObjectsPositionUp; // 0x11c
    [global::System.NonSerialized] public Vector3 lavaPosDefault; // 0x128
    [global::System.NonSerialized] public Vector3 lavaPosUp; // 0x134
    [global::System.NonSerialized] public Vector3 pillarsPosDefault; // 0x140
    [global::System.NonSerialized] public Vector3 pillarsPosUp; // 0x14c
    [global::System.NonSerialized] public GraveyardBossRoom.ELavaState lavaState; // 0x158
    public bool isFightingBoss
    {
        // RVA: 0x3A5060 VA: 0x1803A5060
        get
        {
            return this.__field_isFightingBoss;
        }
        // RVA: 0x508350 VA: 0x180508350
        set
        {
            this.__field_isFightingBoss = value;
        }
    }
    public bool hasSpawnedBoss
    {
        // RVA: 0x508330 VA: 0x180508330
        get
        {
            return this.__field_hasSpawnedBoss;
        }
        // RVA: 0x508340 VA: 0x180508340
        set
        {
            this.__field_hasSpawnedBoss = value;
        }
    }
    // RVA: 0x5054A0 VA: 0x1805054A0
    public void Awake()
    {
        Action action1 = BossLamp.A_Activate;
        Action action2 = new Action(this.LampActivate);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            BossLamp.A_Activate = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossLamp.A_Activate = null;
        }
        Action action4 = BossLamp.A_Deactivate;
        Action action5 = new Action(this.LampDeactivate);
        Delegate delegate2 = Delegate.Combine(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            BossLamp.A_Deactivate = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossLamp.A_Deactivate = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleased);
        Delegate delegate3 = Delegate.Combine(action11, action12);
        if (delegate3 != null)
        {
            Action<Enemy> action13 = delegate3 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action13;
            Action<Enemy> action14 = delegate3 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate4 = Delegate.Combine(action21, action22);
        if (delegate4 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate4 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate4 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
        Action<float> action15 = GhostKingAttackDarkness.A_LightIntensity;
        Action<float> action16 = new Action<float>(this.OnLightIntensityChangeFromDarknessAttack);
        Delegate delegate5 = Delegate.Combine(action15, action16);
        if (delegate5 != null)
        {
            Action<float> action17 = delegate5 as Action<float>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_LightIntensity = action17;
            Action<float> action18 = delegate5 as Action<float>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_LightIntensity = null;
        }
        Action action8 = GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget;
        Action action9 = new Action(this.DarknessAttackStarted);
        Delegate delegate6 = Delegate.Combine(action8, action9);
        if (delegate6 != null)
        {
            Action action10 = delegate6 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = action10;
            Action action19 = delegate6 as Action;
            if (action19 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = null;
        }
        Action action20 = GhostKingAttackDarkness.A_Explode;
        Action action25 = new Action(this.DarknessExplosion);
        Delegate delegate7 = Delegate.Combine(action20, action25);
        if (delegate7 != null)
        {
            Action action26 = delegate7 as Action;
            if (action26 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_Explode = action26;
            Action action27 = delegate7 as Action;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_Explode = null;
        }
        Action<Enemy, DamageContainer> action28 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action29 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
        Delegate delegate8 = Delegate.Combine(action28, action29);
        if (delegate8 != null)
        {
            Action<Enemy, DamageContainer> action210 = delegate8 as Action<Enemy, DamageContainer>;
            if (action210 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action210;
            Action<Enemy, DamageContainer> action211 = delegate8 as Action<Enemy, DamageContainer>;
            if (action211 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
    }
    // RVA: 0x506590 VA: 0x180506590
    public void OnDestroy()
    {
        Action action1 = BossLamp.A_Activate;
        Action action2 = new Action(this.LampActivate);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            BossLamp.A_Activate = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossLamp.A_Activate = null;
        }
        Action action4 = BossLamp.A_Deactivate;
        Action action5 = new Action(this.LampDeactivate);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            BossLamp.A_Deactivate = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossLamp.A_Deactivate = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleased);
        Delegate delegate3 = Delegate.Remove(action11, action12);
        if (delegate3 != null)
        {
            Action<Enemy> action13 = delegate3 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action13;
            Action<Enemy> action14 = delegate3 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate4 = Delegate.Remove(action21, action22);
        if (delegate4 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate4 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate4 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
        Action<float> action15 = GhostKingAttackDarkness.A_LightIntensity;
        Action<float> action16 = new Action<float>(this.OnLightIntensityChangeFromDarknessAttack);
        Delegate delegate5 = Delegate.Remove(action15, action16);
        if (delegate5 != null)
        {
            Action<float> action17 = delegate5 as Action<float>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_LightIntensity = action17;
            Action<float> action18 = delegate5 as Action<float>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_LightIntensity = null;
        }
        Action action8 = GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget;
        Action action9 = new Action(this.DarknessAttackStarted);
        Delegate delegate6 = Delegate.Remove(action8, action9);
        if (delegate6 != null)
        {
            Action action10 = delegate6 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = action10;
            Action action19 = delegate6 as Action;
            if (action19 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = null;
        }
        Action action20 = GhostKingAttackDarkness.A_Explode;
        Action action25 = new Action(this.DarknessExplosion);
        Delegate delegate7 = Delegate.Remove(action20, action25);
        if (delegate7 != null)
        {
            Action action26 = delegate7 as Action;
            if (action26 == null)
            {
                throw new InvalidCastException();
            }
            GhostKingAttackDarkness.A_Explode = action26;
            Action action27 = delegate7 as Action;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GhostKingAttackDarkness.A_Explode = null;
        }
        Action<Enemy, DamageContainer> action28 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action29 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
        Delegate delegate8 = Delegate.Remove(action28, action29);
        if (delegate8 != null)
        {
            Action<Enemy, DamageContainer> action210 = delegate8 as Action<Enemy, DamageContainer>;
            if (action210 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action210;
            Action<Enemy, DamageContainer> action211 = delegate8 as Action<Enemy, DamageContainer>;
            if (action211 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Start()
    {
    }
    // RVA: 0x506530 VA: 0x180506530
    public void LampActivate()
    {
        this.lampCount += 1;
        this.RefreshLighting();
        this.RefreshBossArmor(); return;
    }
    // RVA: 0x506560 VA: 0x180506560
    public void LampDeactivate()
    {
        this.lampCount -= 1;
        this.RefreshLighting();
        this.RefreshBossArmor(); return;
    }
    // RVA: 0x507220 VA: 0x180507220
    public void RefreshBossArmor()
    {
        object obj4;
        object obj5;
        Enemy enemy1 = this.bossEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            return;
        }
        int num1 = this.lampCount;
        float real1 = num1 == 0 ? 0.99f : num1 - 1 == 0 ? 0.95f : num1 - 1 - 1 == 0 ? 0.8f : num1 - 1 - 1 - 1 == 0 ? 0.6f : num1 - 1 - 1 - 1 == 1 ? 0f : 0.98f;
        if (this.lamps == null)
        {
            obj4 = this.lamps;
        }
        else if (this.bossEnemy == null)
        {
            obj5 = this.bossEnemy;
            obj4 = this.lamps;
        }
        else
        {
            int num2 = this.lamps.Length;
            int num3 = this.lampCount;
            this.bossEnemy.SetArmor(real1, num2 - num3, num2);
            if (this.bossShields == null)
            {
                obj5 = this.bossShields;
            }
            else
            {
                int num5 = this.lampCount;
                this.bossShields.SetAmount(num2 - num5);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x507320 VA: 0x180507320
    public void RefreshLighting()
    {
        float num = (float)this.lampCount / (float)this.lamps.Length;
        this.currentLightIntensity = (num * this.lightDropFromLamps + (1f - this.lightDropFromLamps)) * GraveyardBossRoom.darknessLightIntensityMultiplier;
        if (this.isBossDefeated)
        {
            this.currentLightIntensity = this.bdLightIntensity * GraveyardBossRoom.darknessLightIntensityMultiplier;
        }
        this.directionalLight.intensity = this.defaultLightIntensity * this.currentLightIntensity;
        float t = Mathf.Clamp01(this.currentLightIntensity);
        RenderSettings.ambientLight = Color.Lerp(Color.black, this.defaultAmbientLight, t);
        StageData stageData = MapController.__field_currentStage;
        if (stageData != null)
        {
            RenderSettings.fogColor = Color.Lerp(Color.black, stageData.fogColor, t);
        }
    }
    // RVA: 0x505180 VA: 0x180505180
    public void Activate()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            gameObject1.SetActive(true);
            this.__field_isFightingBoss = true;
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            GraveyardBossRoom.isPlayerInsideLight = false;
            GraveyardBossRoom.darknessLightIntensityMultiplier = 1.0f;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            StageData stageData1 = MapController.__field_currentStage;
            if (stageData1 != null)
            {
                this.defaultLightIntensity = stageData1.lightIntensity;
                StageData stageData2 = MapController.__field_currentStage;
                if (stageData2 != null)
                {
                    object obj6;
                    this.defaultAmbientLight = stageData2.ambienceColor;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    MyTime.StartCryptBoss();
                    this.FindNextLavaRise();
                    this.RefreshLighting();
                    if (this.risingObjects == null)
                    {
                        obj6 = this.risingObjects;
                    }
                    else
                    {
                        Vector3 vector31 = this.risingObjects.position;
                        float real1 = vector31.x;
                        float real2 = vector31.x;
                        float real3 = vector31.y;
                        float real4 = vector31.y;
                        this.risingObjectsPositionDefault.x = real2;
                        this.risingObjectsPositionDefault.y = real4;
                        float real5 = vector31.z;
                        this.risingObjectsPositionDefault.z = real5;
                        float real6 = this.risingObjectsPositionDefault.x + 0.0f;
                        float real7 = this.risingObjectsPositionDefault.y + 13.0f;
                        this.risingObjectsPositionUp.x = real6;
                        this.risingObjectsPositionUp.y = real7;
                        float real8 = this.risingObjectsPositionDefault.z + 0.0f;
                        this.risingObjectsPositionUp.z = real8;
                        if (this.lava == null)
                        {
                            obj6 = this.lava;
                        }
                        else
                        {
                            vector31 = this.lava.position;
                            float real9 = vector31.x;
                            float real10 = vector31.x;
                            float real11 = vector31.y;
                            float real12 = vector31.y;
                            this.lavaPosDefault.x = real10;
                            this.lavaPosDefault.y = real12;
                            float real13 = vector31.z;
                            this.lavaPosDefault.z = real13;
                            float real14 = this.lavaPosDefault.x + 0.0f;
                            float real15 = this.lavaPosDefault.y + 13.0f;
                            this.lavaPosUp.x = real14;
                            this.lavaPosUp.y = real15;
                            float real16 = this.lavaPosDefault.z + 0.0f;
                            this.lavaPosUp.z = real16;
                            if (this.pillars == null)
                            {
                                obj6 = this.pillars;
                            }
                            else
                            {
                                vector31 = this.pillars.position;
                                float real17 = vector31.x;
                                float real18 = vector31.x;
                                float real19 = vector31.y;
                                float real20 = vector31.y;
                                this.pillarsPosDefault.x = real18;
                                this.pillarsPosDefault.y = real20;
                                float real21 = vector31.z;
                                this.pillarsPosDefault.z = real21;
                                float real22 = this.pillarsPosDefault.x + 0.0f;
                                float real23 = this.pillarsPosDefault.y + 13.0f;
                                this.pillarsPosUp.x = real22;
                                this.pillarsPosUp.y = real23;
                                float real24 = this.pillarsPosDefault.z + 0.0f;
                                this.pillarsPosUp.z = real24;
                                this.spawnBossAtTime = MyTime.time + 3.0f;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x505C70 VA: 0x180505C70
    public void BossFightOver()
    {
        unsafe
        {
            GraveyardBossRoom graveyardBossRoom1 = this;
            if (this.isBossDefeated)
            {
                return;
            }
            this.__field_isFightingBoss = false;
            this.bossEnemy = null;
            this.isBossDefeated = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            this.bossDeadAtTime = real1;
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
                    GraveyardBossRoom graveyardBossRoom2;
                    Dictionary<uint, Enemy>.Enumerator dictionary22 = enemyManager1.enemies.GetEnumerator();
                    Dictionary<uint, Enemy>.Enumerator dictionary23 = dictionary22;
                    long num1 = 0;
                    object obj10 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(dictionary23.MoveNext()))
                            {
                                break;
                            }
                            if (dictionary23.Current.Value == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary23.Current.Value.Kill("Unkown");
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                        graveyardBossRoom2 = graveyardBossRoom1;
                    }
                    dictionary23.Dispose();
                    graveyardBossRoom2 = this;
                    graveyardBossRoom2.bdLightStartIntensity = graveyardBossRoom2.currentLightIntensity;
                    RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
                    GraveyardBossRoom.darknessLightIntensityMultiplier = 1.0f;
                    InteractableGhostBossLeave interactableGhostBossLeave1 = graveyardBossRoom2.interactableGhostBossLeave;
                    if (interactableGhostBossLeave1 != null)
                    {
                        interactableGhostBossLeave1.OpenDoor();
                        Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
                        if (action11 == null)
                        {
                            return;
                        }
                        action11.Invoke(false);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
            L_180505edf:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x5070C0 VA: 0x1805070C0
    public void PostBossDeadUpdate()
    {
        if (!this.isBossDefeated)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time - this.bossDeadAtTime;
        if (((real1) >= (this.bdLightStartFadeDelay)) != false)
        {
            if (((1.0f) > (this.bdLightIntensity)) != false)
            {
                float real2 = (real1 - this.bdLightStartFadeDelay) / this.bdLightFadeDuration;
                float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
                float real4 = this.bdLightStartIntensity;
                float real5 = Easing.InOutQuad(real3);
                float real6 = (0f > real5) == true ? 0f : ((real5) > (1.0f)) == false ? real5 : 1.0f;
                this.bdLightIntensity = (1.0f - real4) * real6 + real4;
                this.RefreshLighting();
            }
        }
        if ((real1 >= this.openGateDelay) == false)
        {
            return;
        }
        if (this.hasOpenedGate)
        {
            return;
        }
        this.hasOpenedGate = true;
        if (this.metalGate == null)
        {
            throw new NullReferenceException();
        }
        this.metalGate.Open(); return;
    }
    // RVA: 0x5080C0 VA: 0x1805080C0
    public void Update()
    {
        float real1 = this.timer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.timer = real1 + MyTime.deltaTime;
        float real2 = real1 + MyTime.deltaTime;
        this.CheckSpawnBoss();
        this.UpdateLava();
        this.UpdateShields();
        if (!this.isBossDefeated)
        {
            return;
        }
        float real3 = MyTime.time - this.bossDeadAtTime;
        if (((real3) >= (this.bdLightStartFadeDelay)) != false)
        {
            if (((1.0f) > (this.bdLightIntensity)) != false)
            {
                float real4 = (real3 - this.bdLightStartFadeDelay) / this.bdLightFadeDuration;
                float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
                float real6 = this.bdLightStartIntensity;
                float real7 = Easing.InOutQuad(real5);
                float real8 = (0f > real7) == true ? 0f : ((real7) > (1.0f)) == false ? real7 : 1.0f;
                this.bdLightIntensity = (1.0f - real6) * real8 + real6;
                this.RefreshLighting();
            }
        }
        if ((real3 >= this.openGateDelay) == false)
        {
            return;
        }
        if (this.hasOpenedGate)
        {
            return;
        }
        this.hasOpenedGate = true;
        if (this.metalGate == null)
        {
            throw new NullReferenceException();
        }
        this.metalGate.Open();
    }
    // RVA: 0x506330 VA: 0x180506330
    public void FixedUpdate()
    {
        if (!(this.isBossDefeated))
        {
            goto L_18050646c;
        }
        L_1805063e1:
        RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
        GraveyardBossRoom.isPlayerInsideLight = false;
        if (this.lamps != null)
        {
            goto L_18050646e;
        }
        var obj3 = this.lamps;
        L_180506465:
        throw new NullReferenceException();
        L_18050646e:
        int num1 = 0;
        BossLamp[] bossLampArray1 = this.lamps;
        while (!(num1 >= bossLampArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(bossLampArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            BossLamp bossLamp1 = bossLampArray1[unchecked((long)(int)(num1))];
            if (bossLamp1 == null)
            {
                throw new NullReferenceException();
            }
            if (bossLamp1.HasPlayer())
            {
                goto L_180506440;
            }
            num1 += 1;
        }
        return;
        goto L_18050646d;
        L_18050646c:
        if (!(this.__field_hasSpawnedBoss))
        {
            goto L_1805063e1;
        }
        Enemy enemy1 = this.bossEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy1 != null))
        {
            goto L_1805063e1;
        }
        if (this.bossEnemy == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.bossEnemy.IsDead()))
        {
            goto L_1805063e1;
        }
        this.BossFightOver();
        goto L_1805063e1;
        L_18050646d:
        L_180506440:
        GraveyardBossRoom.isPlayerInsideLight = true;
        return;
        L_18050646b:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x505EF0 VA: 0x180505EF0
    public void CheckIfBossDead()
    {
        if (this.isBossDefeated)
        {
            return;
        }
        if (!(this.__field_hasSpawnedBoss))
        {
            return;
        }
        Enemy enemy1 = this.bossEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy1 != null))
        {
            return;
        }
        if (this.bossEnemy == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.bossEnemy.IsDead()))
        {
            return;
        }
        this.BossFightOver(); return;
    }
    // RVA: 0x507E30 VA: 0x180507E30
    public void UpdateShields()
    {
        Enemy enemy1 = this.bossEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (enemy1 != null);
        if (this.bossShields != null)
        {
            goto L_1805080ba;
        }
        AegisRenderer aegisRenderer1 = this.bossShields;
        L_1805080b9:
        throw new NullReferenceException();
        L_1805080ba:
        if (flag1)
        {
            Transform transform1 = this.bossShields.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = transform2.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(gameObject1.activeSelf))
            {
                if (this.bossShields == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform3 = this.bossShields.transform;
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform4 = (Transform)(((Transform)(object)(transform3)).parent);
                if (transform4 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = transform4.gameObject;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject2.SetActive(true);
            }
            if (this.bossShields == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.bossShields.transform;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform6 = (Transform)(((Transform)(object)(transform5)).parent);
            if (this.bossEnemy == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = this.bossEnemy.GetFeetPosition();
            if (transform6 == null)
            {
                throw new NullReferenceException();
            }
            float real4 = vector31.z;
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            float real8 = vector31.x;
            float real9 = vector31.y;
            transform6.position = new Vector3 { x = real7, y = real6, z = real5 };
            if (this.bossShields == null)
            {
                throw new NullReferenceException();
            }
            Transform transform7 = this.bossShields.transform;
            if (transform7 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform8 = (Transform)(((Transform)(object)(transform7)).parent);
            if (transform8 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = Vector3.up;
            real4 = vector32.z;
            float real10 = Vector3.up.x;
            float real11 = Vector3.up.y;
            Vector3 vector33 = Vector3.up;
            transform8.Rotate(new Vector3 { x = real10, y = real11, z = real4 }, 2.0f);
            return;
        }
        Transform transform9 = this.bossShields.transform;
        if (transform9 == null)
        {
            throw new NullReferenceException();
        }
        Transform transform10 = (Transform)(((Transform)(object)(transform9)).parent);
        if (transform10 == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject3 = transform10.gameObject;
        if (gameObject3 == null)
        {
            throw new NullReferenceException();
        }
        if (!(gameObject3.activeSelf))
        {
            return;
        }
        if (this.bossShields == null)
        {
            throw new NullReferenceException();
        }
        Transform transform11 = this.bossShields.transform;
        if (transform11 == null)
        {
            throw new NullReferenceException();
        }
        Transform transform12 = (Transform)(((Transform)(object)(transform11)).parent);
        if (transform12 == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject4 = transform12.gameObject;
        if (gameObject4 == null)
        {
            throw new NullReferenceException();
        }
        gameObject4.SetActive(false);
    }
    // RVA: 0x505F90 VA: 0x180505F90
    public void CheckSpawnBoss()
    {
        if (this.__field_hasSpawnedBoss)
        {
            return;
        }
        if (!(this.__field_isFightingBoss))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) >= (this.spawnBossAtTime)) == false)
        {
            return;
        }
        this.__field_hasSpawnedBoss = true;
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        if (this.bossSpawnTransform != null)
        {
            goto L_1805061f1;
        }
        var obj9 = this.bossSpawnTransform;
        L_1805061ea:
        throw new NullReferenceException();
        L_1805061f1:
        EnemyManager enemyManager1 = EnemyManager.Instance;
        Vector3 vector31 = this.bossSpawnTransform.position;
        if (enemyManager1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = vector31.z;
        float real11 = 1.0f;
        float real6 = vector31.z;
        float real7 = vector31.y;
        float real8 = vector31.x;
        float real9 = vector31.x;
        float real10 = vector31.y;
        Enemy enemy1 = (enemyManager1).SpawnBoss(EEnemy.GhostKing, 0, EEnemyFlag.StageBoss, new Vector3 { x = real8, y = real7, z = real6 }, real11);
        this.bossEnemy = enemy1;
        this.RefreshBossArmor();
        if (this.lamps == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        BossLamp[] bossLampArray2 = this.lamps;
        while (!(num2 >= bossLampArray2.Length))
        {
            if (unchecked((uint)(num2)) >= unchecked((uint)(bossLampArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            if (this.bossEnemy == null)
            {
                throw new NullReferenceException();
            }
            BossLamp bossLamp1 = bossLampArray2[unchecked((long)(int)(num2))];
            if (bossLamp1 == null)
            {
                throw new NullReferenceException();
            }
            CapsuleCollider capsuleCollider1 = this.bossEnemy.collider;
            Collider collider1 = bossLamp1.GetComponent<Collider>();
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreCollision(capsuleCollider1, collider1, true);
            num2 += 1;
        }
        MusicController musicController1 = MusicController.Instance;
        if (musicController1 == null)
        {
            throw new NullReferenceException();
        }
        musicController1.PlayMusicTrack(this.musicTrackBoss);
        if (UiManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        ObjectiveUi objectiveUi1 = UiManager.Instance.objective;
        if (objectiveUi1 == null)
        {
            throw new NullReferenceException();
        }
        objectiveUi1.OnBossSpawned();
        return;
        L_1805061f0:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x506FC0 VA: 0x180506FC0
    public void OnEnemyReleased(Enemy enemy)
    {
        Enemy enemy1 = this.bossEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy != enemy1))
        {
            this.BossFightOver();
        }
    }
    // RVA: 0x506EF0 VA: 0x180506EF0
    public void OnEnemyDied(Enemy enemy, DamageContainer dc)
    {
        unsafe
        {
            Enemy enemy1 = this.bossEnemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemy != enemy1)
            {
                return;
            }
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    if ((enemy.__field_enemyData).enemyName != EEnemy.GhostKing)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
                    Action action1 = GraveyardBossRoom.A_BossDied;
                    if (action1 == null)
                    {
                        return;
                    }
                    action1.Invoke();
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x507040 VA: 0x180507040
    public void OnLightIntensityChangeFromDarknessAttack(float i)
    {
        if (!(this.isBossDefeated))
        {
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            GraveyardBossRoom.darknessLightIntensityMultiplier = i;
            this.RefreshLighting();
        }
    }
    // RVA: 0x506200 VA: 0x180506200
    public void DarknessAttackStarted()
    {
        if (this.bossEnemy == null)
        {
            throw new NullReferenceException();
        }
        this.bossEnemy.FollowTarget(this.bossSpawnTransform); return;
    }
    // RVA: 0x506230 VA: 0x180506230
    public void DarknessExplosion()
    {
        if (this.lamps != null)
        {
            goto L_18050629c;
        }
        BossLamp[] bossLampArray1 = this.lamps;
        L_18050629b:
        throw new NullReferenceException();
        L_18050629c:
        int num1 = 0;
        BossLamp[] bossLampArray2 = this.lamps;
        while (!(num1 >= bossLampArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(bossLampArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            BossLamp bossLamp1 = bossLampArray2[unchecked((long)(int)(num1))];
            if (bossLamp1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(bossLamp1.HasPlayer()))
            {
                bossLamp1.Deactivate();
            }
            num1 += 1;
        }
        return;
        L_180506295:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x5064D0 VA: 0x1805064D0
    public static bool IsDarknessAttack()
    {
        RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
        return (1.0f > GraveyardBossRoom.darknessLightIntensityMultiplier) == true;
    }
    // RVA: 0x506480 VA: 0x180506480
    public static float GetDarknessIntensityMultiplier()
    {
        RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
        return GraveyardBossRoom.darknessLightIntensityMultiplier;
    }
    // RVA: 0x506E90 VA: 0x180506E90
    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        if (dc == null)
        {
            throw new NullReferenceException();
        }
        if ((dc.damageSource) != ("Unkown"))
        {
            this.hasUsedDamageOtherThanLamps = true;
        }
    }
    // RVA: 0x506D60 VA: 0x180506D60
    public void OnDisable()
    {
        if (!this.isBossDefeated)
        {
            return;
        }
        Light light1 = this.directionalLight;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (light1 == null)
        {
            return;
        }
        if (this.directionalLight == null)
        {
            var obj4 = this.directionalLight;
        }
        else
        {
            this.directionalLight.intensity = this.defaultLightIntensity;
            Color color1 = this.defaultAmbientLight;
            Color color2 = color1;
            RenderSettings.ambientLight = color1;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            StageData stageData1 = MapController.__field_currentStage;
            if (stageData1 != null)
            {
                color2 = stageData1.fogColor;
                float real1 = color2.r;
                float real2 = color2.g;
                float real3 = color2.b;
                float real4 = color2.a;
                RenderSettings.fogColor = new Color { r = real1, g = real2, b = real3, a = real4 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5062B0 VA: 0x1805062B0
    public void FindNextLavaRise()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time + this.lavaInterval;
        this.lavaStartTime = real1;
        this.lavaEndTime = real1 + this.lavaDuration;
    }
    // RVA: 0x5075F0 VA: 0x1805075F0
    public void UpdateLava()
    {
        object obj15;
        float real26;
        float real27;
        float real28;
        object obj28;
        if (this.isBossDefeated)
        {
            goto L_180507806;
        }
        L_1805076cc:
        if (unchecked((int)(this.lavaState)) == 0)
        {
            goto L_180507808;
        }
        L_180507768:
        if (this.lavaState == GraveyardBossRoom.ELavaState.UpIdle)
        {
            goto L_18050780a;
        }
        L_180507805:
        if (this.lavaState != GraveyardBossRoom.ELavaState.Rising)
        {
            if (this.lavaState != GraveyardBossRoom.ELavaState.Lowering)
            {
                return;
            }
            float real1;
            if (1 != 0)
            {
                real1 = this.lavaRiseTimer;
            }
            else
            {
                float real2 = this.lavaRiseTimer;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                real1 = real2;
            }
            float real3 = real1 + MyTime.deltaTime;
            this.lavaRiseTimer = real3;
            float real4 = real3 / this.lavaRiseTime;
            float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
            float real6 = Easing.InOutQuad(real5);
            float real7 = (this.lavaRiseTimer - 2.0f) / this.lavaRiseTime;
            float real8 = (0f > real7) == true ? 0f : ((real7) > (1.0f)) == false ? real7 : 1.0f;
            float real9 = Easing.InOutQuad(real8);
            float real10 = (this.lavaRiseTimer - 3.5f) / this.lavaRiseTime;
            float real11 = (0f > real10) == true ? 0f : ((real10) > (1.0f)) == false ? real10 : 1.0f;
            float real12 = Easing.InOutQuad(real11);
            if (this.risingObjects == null)
            {
                obj15 = this.risingObjects;
            }
            else
            {
                Transform transform1 = this.risingObjects.transform;
                float real13 = this.risingObjectsPositionUp.x;
                float real14 = this.risingObjectsPositionUp.y;
                float real15 = (0f > real12) == true ? 0f : (real12 > 1.0f) == true ? 1.0f : real12;
                float real16 = (this.risingObjectsPositionDefault.x - this.risingObjectsPositionUp.x) * real15 + real13;
                float real17 = (this.risingObjectsPositionDefault.y - this.risingObjectsPositionUp.y) * real15 + this.risingObjectsPositionUp.y;
                float real18 = (this.risingObjectsPositionDefault.z - this.risingObjectsPositionUp.z) * real15 + this.risingObjectsPositionUp.z;
                if (transform1 != null)
                {
                    transform1.position = new Vector3 { x = real16, y = real17, z = real18 };
                    if (this.lava == null)
                    {
                        obj15 = this.lava;
                    }
                    else
                    {
                        Transform transform2 = this.lava.transform;
                        float real22 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
                        float real23 = (this.lavaPosDefault.x - this.lavaPosUp.x) * real22 + this.lavaPosUp.x;
                        float real24 = (this.lavaPosDefault.y - this.lavaPosUp.y) * real22 + this.lavaPosUp.y;
                        float real25 = (this.lavaPosDefault.z - this.lavaPosUp.z) * real22 + this.lavaPosUp.z;
                        if (transform2 == null)
                        {
                            real26 = this.lavaPosUp.x;
                            real27 = this.lavaPosUp.y;
                            real28 = this.lavaPosUp.z;
                        }
                        else
                        {
                            transform2.position = new Vector3 { x = real23, y = real24, z = real25 };
                            if (this.pillars == null)
                            {
                                obj15 = this.pillars;
                            }
                            else
                            {
                                Transform transform3 = this.pillars.transform;
                                float real29 = (0f > real9) == true ? 0f : ((real9) > (1.0f)) == false ? real9 : 1.0f;
                                float real30 = (this.pillarsPosDefault.x - this.pillarsPosUp.x) * real29 + this.pillarsPosUp.x;
                                float real31 = (this.pillarsPosDefault.y - this.pillarsPosUp.y) * real29 + this.pillarsPosUp.y;
                                float real32 = (this.pillarsPosDefault.z - this.pillarsPosUp.z) * real29 + this.pillarsPosUp.z;
                                if (transform3 == null)
                                {
                                    real26 = this.pillarsPosUp.x;
                                    real27 = this.pillarsPosUp.y;
                                    real28 = this.pillarsPosUp.z;
                                }
                                else
                                {
                                    transform3.position = new Vector3 { x = real30, y = real31, z = real32 };
                                    if (((real12) >= (1.0f)) == false)
                                    {
                                        return;
                                    }
                                    this.lavaState = GraveyardBossRoom.ELavaState.Idle;
                                    this.FindNextLavaRise();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        else
        {
            float real33;
            if (1 != 0)
            {
                real33 = this.lavaRiseTimer;
            }
            else
            {
                float real34 = this.lavaRiseTimer;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                real33 = real34;
            }
            float real35 = real33 + MyTime.deltaTime;
            this.lavaRiseTimer = real35;
            float real36 = real35 / this.lavaRiseTime;
            float real37 = (0f > real36) == true ? 0f : ((real36) > (1.0f)) == false ? real36 : 1.0f;
            float real38 = Easing.InOutQuad(real37);
            float real39 = (this.lavaRiseTimer - 3.0f) / this.lavaRiseTime;
            float real40 = (0f > real39) == true ? 0f : ((real39) > (1.0f)) == false ? real39 : 1.0f;
            float real41 = Easing.InOutQuad(real40);
            float real42 = (this.lavaRiseTimer - 4.5f) / this.lavaRiseTime;
            float real43 = (0f > real42) == true ? 0f : ((real42) > (1.0f)) == false ? real42 : 1.0f;
            float real44 = Easing.InOutQuad(real43);
            if (this.risingObjects == null)
            {
                obj15 = this.risingObjects;
            }
            else
            {
                Transform transform4 = this.risingObjects.transform;
                float real45 = this.risingObjectsPositionDefault.x;
                float real46 = this.risingObjectsPositionDefault.y;
                float real47 = this.risingObjectsPositionDefault.z;
                float real48 = (0f > real38) == true ? 0f : ((real38) > (1.0f)) == false ? real38 : 1.0f;
                float real49 = (this.risingObjectsPositionUp.x - this.risingObjectsPositionDefault.x) * real48 + real45;
                float real50 = (this.risingObjectsPositionUp.y - this.risingObjectsPositionDefault.y) * real48 + this.risingObjectsPositionDefault.y;
                float real51 = (this.risingObjectsPositionUp.z - this.risingObjectsPositionDefault.z) * real48 + this.risingObjectsPositionDefault.z;
                if (transform4 != null)
                {
                    transform4.position = new Vector3 { x = real49, y = real50, z = real51 };
                    if (this.lava == null)
                    {
                        obj15 = this.lava;
                    }
                    else
                    {
                        Transform transform5 = this.lava.transform;
                        float real52 = (0f > real41) == true ? 0f : ((real41) > (1.0f)) == false ? real41 : 1.0f;
                        float real53 = (this.lavaPosUp.x - this.lavaPosDefault.x) * real52 + this.lavaPosDefault.x;
                        float real54 = (this.lavaPosUp.y - this.lavaPosDefault.y) * real52 + this.lavaPosDefault.y;
                        float real55 = (this.lavaPosUp.z - this.lavaPosDefault.z) * real52 + this.lavaPosDefault.z;
                        if (transform5 == null)
                        {
                            real26 = this.lavaPosDefault.x;
                            real27 = this.lavaPosDefault.y;
                            real28 = this.lavaPosDefault.z;
                        }
                        else
                        {
                            transform5.position = new Vector3 { x = real53, y = real54, z = real55 };
                            if (this.pillars == null)
                            {
                                obj15 = this.pillars;
                            }
                            else
                            {
                                Transform transform6 = this.pillars.transform;
                                float real56 = this.pillarsPosDefault.x;
                                float real57 = this.pillarsPosDefault.y;
                                float real58 = this.pillarsPosDefault.z;
                                float real59 = (0f > real44) == true ? 0f : (real44 > 1.0f) == true ? 1.0f : real44;
                                float real60 = (this.pillarsPosUp.x - this.pillarsPosDefault.x) * real59 + real56;
                                float real61 = (this.pillarsPosUp.y - this.pillarsPosDefault.y) * real59 + this.pillarsPosDefault.y;
                                float real62 = (this.pillarsPosUp.z - this.pillarsPosDefault.z) * real59 + this.pillarsPosDefault.z;
                                if (transform6 != null)
                                {
                                    transform6.position = new Vector3 { x = real60, y = real61, z = real62 };
                                    if (((real44) >= (1.0f)) == false)
                                    {
                                        if (this.lavaState != GraveyardBossRoom.ELavaState.Lowering)
                                        {
                                            return;
                                        }
                                        float real63;
                                        if (1 != 0)
                                        {
                                            real63 = this.lavaRiseTimer;
                                        }
                                        else
                                        {
                                            float real64 = this.lavaRiseTimer;
                                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                            real63 = real64;
                                        }
                                        float real65 = real63 + MyTime.deltaTime;
                                        this.lavaRiseTimer = real65;
                                        float real66 = real65 / this.lavaRiseTime;
                                        float real67 = (0f > real66) == true ? 0f : ((real66) > (1.0f)) == false ? real66 : 1.0f;
                                        float real68 = Easing.InOutQuad(real67);
                                        float real69 = (this.lavaRiseTimer - 2.0f) / this.lavaRiseTime;
                                        float real70 = (0f > real69) == true ? 0f : ((real69) > (1.0f)) == false ? real69 : 1.0f;
                                        float real71 = Easing.InOutQuad(real70);
                                        float real72 = (this.lavaRiseTimer - 3.5f) / this.lavaRiseTime;
                                        float real73 = (0f > real72) == true ? 0f : ((real72) > (1.0f)) == false ? real72 : 1.0f;
                                        float real74 = Easing.InOutQuad(real73);
                                        if (this.risingObjects == null)
                                        {
                                            obj15 = this.risingObjects;
                                        }
                                        else
                                        {
                                            Transform transform7 = this.risingObjects.transform;
                                            float real75 = this.risingObjectsPositionUp.x;
                                            float real76 = this.risingObjectsPositionUp.y;
                                            float real77 = (0f > real74) == true ? 0f : (real74 > 1.0f) == true ? 1.0f : real74;
                                            float real78 = (this.risingObjectsPositionDefault.x - this.risingObjectsPositionUp.x) * real77 + real75;
                                            float real79 = (this.risingObjectsPositionDefault.y - this.risingObjectsPositionUp.y) * real77 + this.risingObjectsPositionUp.y;
                                            float real80 = (this.risingObjectsPositionDefault.z - this.risingObjectsPositionUp.z) * real77 + this.risingObjectsPositionUp.z;
                                            if (transform7 != null)
                                            {
                                                transform7.position = new Vector3 { x = real78, y = real79, z = real80 };
                                                if (this.lava == null)
                                                {
                                                    obj15 = this.lava;
                                                }
                                                else
                                                {
                                                    Transform transform8 = this.lava.transform;
                                                    float real81 = (0f > real68) == true ? 0f : ((real68) > (1.0f)) == false ? real68 : 1.0f;
                                                    float real82 = (this.lavaPosDefault.x - this.lavaPosUp.x) * real81 + this.lavaPosUp.x;
                                                    float real83 = (this.lavaPosDefault.y - this.lavaPosUp.y) * real81 + this.lavaPosUp.y;
                                                    float real84 = (this.lavaPosDefault.z - this.lavaPosUp.z) * real81 + this.lavaPosUp.z;
                                                    if (transform8 == null)
                                                    {
                                                        real26 = this.lavaPosUp.x;
                                                        real27 = this.lavaPosUp.y;
                                                        real28 = this.lavaPosUp.z;
                                                    }
                                                    else
                                                    {
                                                        transform8.position = new Vector3 { x = real82, y = real83, z = real84 };
                                                        if (this.pillars == null)
                                                        {
                                                            obj15 = this.pillars;
                                                        }
                                                        else
                                                        {
                                                            Transform transform9 = this.pillars.transform;
                                                            float real85 = (0f > real71) == true ? 0f : ((real71) > (1.0f)) == false ? real71 : 1.0f;
                                                            float real86 = (this.pillarsPosDefault.x - this.pillarsPosUp.x) * real85 + this.pillarsPosUp.x;
                                                            float real87 = (this.pillarsPosDefault.y - this.pillarsPosUp.y) * real85 + this.pillarsPosUp.y;
                                                            float real88 = (this.pillarsPosDefault.z - this.pillarsPosUp.z) * real85 + this.pillarsPosUp.z;
                                                            if (transform9 == null)
                                                            {
                                                                real26 = this.pillarsPosUp.x;
                                                                real27 = this.pillarsPosUp.y;
                                                                real28 = this.pillarsPosUp.z;
                                                            }
                                                            else
                                                            {
                                                                transform9.position = new Vector3 { x = real86, y = real87, z = real88 };
                                                                if (((real74) >= (1.0f)) == false)
                                                                {
                                                                    return;
                                                                }
                                                                this.lavaState = GraveyardBossRoom.ELavaState.Idle;
                                                                this.FindNextLavaRise();
                                                                return;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        this.lavaState = GraveyardBossRoom.ELavaState.UpIdle;
                                        if (this.lavaState != GraveyardBossRoom.ELavaState.Lowering)
                                        {
                                            return;
                                        }
                                        float real89;
                                        if (1 != 0)
                                        {
                                            real89 = this.lavaRiseTimer;
                                        }
                                        else
                                        {
                                            float real90 = this.lavaRiseTimer;
                                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                            real89 = real90;
                                        }
                                        float real91 = real89 + MyTime.deltaTime;
                                        this.lavaRiseTimer = real91;
                                        float real92 = real91 / this.lavaRiseTime;
                                        float real93 = (0f > real92) == true ? 0f : ((real92) > (1.0f)) == false ? real92 : 1.0f;
                                        float real94 = Easing.InOutQuad(real93);
                                        float real95 = (this.lavaRiseTimer - 2.0f) / this.lavaRiseTime;
                                        float real96 = (0f > real95) == true ? 0f : ((real95) > (1.0f)) == false ? real95 : 1.0f;
                                        float real97 = Easing.InOutQuad(real96);
                                        float real98 = (this.lavaRiseTimer - 3.5f) / this.lavaRiseTime;
                                        float real99 = (0f > real98) == true ? 0f : ((real98) > (1.0f)) == false ? real98 : 1.0f;
                                        float real100 = Easing.InOutQuad(real99);
                                        if (this.risingObjects == null)
                                        {
                                            obj15 = this.risingObjects;
                                        }
                                        else
                                        {
                                            Transform transform10 = this.risingObjects.transform;
                                            float real101 = this.risingObjectsPositionUp.x;
                                            float real102 = this.risingObjectsPositionUp.y;
                                            float real103 = (0f > real100) == true ? 0f : (real100 > 1.0f) == true ? 1.0f : real100;
                                            float real104 = (this.risingObjectsPositionDefault.x - this.risingObjectsPositionUp.x) * real103 + real101;
                                            float real105 = (this.risingObjectsPositionDefault.y - this.risingObjectsPositionUp.y) * real103 + this.risingObjectsPositionUp.y;
                                            float real106 = (this.risingObjectsPositionDefault.z - this.risingObjectsPositionUp.z) * real103 + this.risingObjectsPositionUp.z;
                                            if (transform10 != null)
                                            {
                                                transform10.position = new Vector3 { x = real104, y = real105, z = real106 };
                                                if (this.lava == null)
                                                {
                                                    obj15 = this.lava;
                                                }
                                                else
                                                {
                                                    Transform transform11 = this.lava.transform;
                                                    float real107 = (0f > real94) == true ? 0f : ((real94) > (1.0f)) == false ? real94 : 1.0f;
                                                    float real108 = (this.lavaPosDefault.x - this.lavaPosUp.x) * real107 + this.lavaPosUp.x;
                                                    float real109 = (this.lavaPosDefault.y - this.lavaPosUp.y) * real107 + this.lavaPosUp.y;
                                                    float real110 = (this.lavaPosDefault.z - this.lavaPosUp.z) * real107 + this.lavaPosUp.z;
                                                    if (transform11 == null)
                                                    {
                                                        real26 = this.lavaPosUp.x;
                                                        real27 = this.lavaPosUp.y;
                                                        real28 = this.lavaPosUp.z;
                                                    }
                                                    else
                                                    {
                                                        transform11.position = new Vector3 { x = real108, y = real109, z = real110 };
                                                        if (this.pillars == null)
                                                        {
                                                            obj15 = this.pillars;
                                                        }
                                                        else
                                                        {
                                                            Transform transform12 = this.pillars.transform;
                                                            float real111 = (0f > real97) == true ? 0f : ((real97) > (1.0f)) == false ? real97 : 1.0f;
                                                            float real112 = (this.pillarsPosDefault.x - this.pillarsPosUp.x) * real111 + this.pillarsPosUp.x;
                                                            float real113 = (this.pillarsPosDefault.y - this.pillarsPosUp.y) * real111 + this.pillarsPosUp.y;
                                                            float real114 = (this.pillarsPosDefault.z - this.pillarsPosUp.z) * real111 + this.pillarsPosUp.z;
                                                            if (transform12 == null)
                                                            {
                                                                real26 = this.pillarsPosUp.x;
                                                                real27 = this.pillarsPosUp.y;
                                                                real28 = this.pillarsPosUp.z;
                                                            }
                                                            else
                                                            {
                                                                transform12.position = new Vector3 { x = real112, y = real113, z = real114 };
                                                                if (((real100) >= (1.0f)) == false)
                                                                {
                                                                    return;
                                                                }
                                                                this.lavaState = GraveyardBossRoom.ELavaState.Idle;
                                                                this.FindNextLavaRise();
                                                                return;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        goto L_18050780b;
        L_18050780a:
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real115 = MyTime.time;
        if (((real115) >= (this.lavaEndTime)) == false)
        {
            goto L_180507805;
        }
        this.lavaState = GraveyardBossRoom.ELavaState.Lowering;
        this.lavaRiseTimer = 0.0f;
        if (PlayerCamera.Instance == null)
        {
            obj28 = PlayerCamera.Instance;
        }
        else
        {
            Shaker shaker1 = PlayerCamera.Instance.shaker;
            if (shaker1 == null)
            {
                obj28 = PlayerCamera.Instance;
            }
            else
            {
                ShakeInstance shakeInstance1 = shaker1.Shake(this.rumbleShake, 0);
                if (this.sfxRumble == null)
                {
                    obj15 = this.sfxRumble;
                }
                else
                {
                    this.sfxRumble.Play();
                    goto L_180507805;
                }
            }
        }
        L_18050780b:
        goto L_180507809;
        L_180507808:
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real116 = MyTime.time;
        if (((real116) >= (this.lavaStartTime)) == false)
        {
            goto L_180507768;
        }
        this.lavaState = GraveyardBossRoom.ELavaState.Rising;
        this.lavaRiseTimer = 0.0f;
        if (PlayerCamera.Instance == null)
        {
            obj28 = PlayerCamera.Instance;
        }
        else
        {
            Shaker shaker2 = PlayerCamera.Instance.shaker;
            if (shaker2 == null)
            {
                obj28 = PlayerCamera.Instance;
            }
            else
            {
                ShakeInstance shakeInstance2 = shaker2.Shake(this.rumbleShake, 0);
                if (this.sfxRumble == null)
                {
                    obj15 = this.sfxRumble;
                }
                else
                {
                    this.sfxRumble.Play();
                    goto L_180507768;
                }
            }
        }
        L_180507809:
        throw new NullReferenceException();
        L_180507806:
        if (unchecked((int)(this.lavaState)) == 0)
        {
            return;
        }
        if (this.lavaState != GraveyardBossRoom.ELavaState.UpIdle)
        {
            goto L_1805076cc;
        }
        this.lavaState = GraveyardBossRoom.ELavaState.Lowering;
        this.lavaRiseTimer = 0.0f;
        if (PlayerCamera.Instance == null)
        {
            obj28 = PlayerCamera.Instance;
        }
        else
        {
            Shaker shaker3 = PlayerCamera.Instance.shaker;
            if (shaker3 == null)
            {
                obj28 = PlayerCamera.Instance;
            }
            else
            {
                ShakeInstance shakeInstance3 = shaker3.Shake(this.rumbleShake, 0);
                if (this.sfxRumble == null)
                {
                    obj15 = this.sfxRumble;
                }
                else
                {
                    this.sfxRumble.Play();
                    goto L_1805076cc;
                }
            }
        }
        L_180507807:
        throw new NullReferenceException();
    }
    // RVA: 0x5082D0 VA: 0x1805082D0
    public GraveyardBossRoom() : base()
    {
        this.lightDropFromLamps = 0.4f;
        this.bossDeadGracePeriod = 10.0f;
        this.bdLightFadeDuration = 4.0f;
        this.bdLightStartFadeDelay = 0.25f;
        this.openGateDelay = 3.0f;
        this.lavaInterval = 30.0f;
        this.lavaDuration = 25.0f;
        this.lavaRiseTime = 4.0f;
        {} return;
    }
    // RVA: 0x508290 VA: 0x180508290
    static GraveyardBossRoom()
    {
        GraveyardBossRoom.darknessLightIntensityMultiplier = 1.0f;
    }

    public enum ELavaState
    {
        Idle = 0,
        Rising = 1,
        UpIdle = 2,
        Lowering = 3,
    }
}
