using System.Collections;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4724

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class FinalFightController : MonoBehaviour
{
    public Transform bossSpawnPoint; // 0x20
    public Enemy boss; // 0x28
    public BossPylon[] pylons; // 0x30
    [global::System.NonSerialized] public List<BossPylon> activePylons; // 0x38
    public GameObject orbFollowing; // 0x40
    public GameObject orbShooty; // 0x48
    public GameObject orbBleed; // 0x50
    public GameObject stealWeaponWui; // 0x58
    public AudioSource audioPylonsSpawn; // 0x60
    public static Action<bool> A_BossDefeated; // static @0x0
    public static Action<float> A_BossDefeatedTime; // static @0x8
    public static bool isFightingFinalBoss; // static @0x10
    [global::System.NonSerialized] public int numWeaponsToTake; // 0x68
    [global::System.NonSerialized] public int numWeaponsTaken; // 0x6c
    [global::System.NonSerialized] public float takeWeaponAtTime; // 0x70
    [global::System.NonSerialized] public float weaponTakeInterval; // 0x74
    [global::System.NonSerialized] public float healInterval; // 0x78
    [global::System.NonSerialized] public float nextHealTime; // 0x7c
    [global::System.NonSerialized] public float bossDeadGracePeriod; // 0x80
    [global::System.NonSerialized] public int __field_currentPhase; // 0x84
    [global::System.NonSerialized] public float nextOrbsFollowingTime; // 0x88
    [global::System.NonSerialized] public float nextOrbsShootyTime; // 0x8c
    [global::System.NonSerialized] public float nextOrbsBleedTime; // 0x90
    [global::System.NonSerialized] public float lastSpecialAttackTime; // 0x94
    [global::System.NonSerialized] public float goonsDeadAtTime; // 0x98
    [global::System.NonSerialized] public float goonSpawnInterval; // 0x9c
    [global::System.NonSerialized] public List<Enemy> goons; // 0xa0
    public static Action A_PylonsStarted; // static @0x18
    public bool isBossDefeated
    {
        // RVA: 0x495810 VA: 0x180495810
        get
        {
            Enemy enemy1 = this.boss;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            return (enemy1 == null); /* tail */
        }
    }
    public int currentPhase
    {
        // RVA: 0x495800 VA: 0x180495800
        get
        {
            return this.__field_currentPhase;
        }
        // RVA: 0x495860 VA: 0x180495860
        set
        {
            this.__field_currentPhase = value;
        }
    }
    // RVA: 0x4922F0 VA: 0x1804922F0
    public void Awake()
    {
        FinalFightController.isFightingFinalBoss = true;
        Action<BossPylon> action11 = BossPylon.A_Charged;
        Action<BossPylon> action12 = new Action<BossPylon>(this.OnPylonCharged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<BossPylon> action13 = delegate1 as Action<BossPylon>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            BossPylon.A_Charged = action13;
            Action<BossPylon> action14 = delegate1 as Action<BossPylon>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossPylon.A_Charged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
        Delegate delegate2 = Delegate.Combine(action21, action22);
        if (delegate2 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
        Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<Enemy> action17 = delegate3 as Action<Enemy>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action17;
            Action<Enemy> action18 = delegate3 as Action<Enemy>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnPlayerDied);
        Delegate delegate4 = Delegate.Combine(action1, action2);
        if (delegate4 != null)
        {
            Action action = delegate4 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate4 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
    }
    // RVA: 0x492D70 VA: 0x180492D70
    public void OnDestroy()
    {
        FinalFightController.isFightingFinalBoss = false;
        Action<BossPylon> action11 = BossPylon.A_Charged;
        Action<BossPylon> action12 = new Action<BossPylon>(this.OnPylonCharged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<BossPylon> action13 = delegate1 as Action<BossPylon>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            BossPylon.A_Charged = action13;
            Action<BossPylon> action14 = delegate1 as Action<BossPylon>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BossPylon.A_Charged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
        Delegate delegate2 = Delegate.Remove(action21, action22);
        if (delegate2 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
        Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<Enemy> action17 = delegate3 as Action<Enemy>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action17;
            Action<Enemy> action18 = delegate3 as Action<Enemy>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnPlayerDied);
        Delegate delegate4 = Delegate.Remove(action1, action2);
        if (delegate4 != null)
        {
            Action action = delegate4 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate4 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
    }
    // RVA: 0x493EC0 VA: 0x180493EC0
    public void SpawnBoss()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager1 = EnemyManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        StageData stageData1 = MapController.__field_currentStage;
        if (stageData1 != null)
        {
            object obj7;
            if (stageData1.stageTimeline == null)
            {
                obj7 = stageData1.stageTimeline;
            }
            else
            {
                EnemyData enemyData1 = stageData1.stageTimeline.boss;
                if (enemyData1 == null)
                {
                    obj7 = stageData1.stageTimeline;
                }
                else if (this.bossSpawnPoint == null)
                {
                    obj7 = stageData1.stageTimeline;
                    Transform transform1 = this.bossSpawnPoint;
                }
                else
                {
                    EEnemy eEnemy1 = enemyData1.enemyName;
                    Vector3 vector31 = this.bossSpawnPoint.position;
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    float real4 = vector31.x + Vector3.up.x;
                    float real5 = vector31.y + Vector3.up.y;
                    float real6 = vector31.z + Vector3.up.z;
                    RuntimeHelpers.RunClassConstructor(typeof(RaycastUtility).TypeHandle);
                    float real7 = real6;
                    Vector3 vector32 = RaycastUtility.RayToGround(new Vector3 { x = real4, y = real5, z = real6 }, 10.0f);
                    if (enemyManager1 == null)
                    {
                        float real8 = vector32.z;
                        float real9 = vector32.y;
                        float real10 = vector32.x;
                    }
                    else
                    {
                        real7 = vector32.z;
                        float real16 = 1.0f;
                        float real11 = vector32.z;
                        float real12 = vector32.y;
                        float real13 = vector32.x;
                        float real14 = vector32.x;
                        float real15 = vector32.y;
                        Enemy enemy1 = enemyManager1.SpawnBoss(eEnemy1, 0, (EEnemyFlag)(36), new Vector3 { x = real13, y = real12, z = real11 }, real16);
                        this.boss = enemy1;
                        if (this.boss == null)
                        {
                            obj7 = this.boss;
                        }
                        else
                        {
                            this.boss.teleportTime = 3.5f;
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer1 = MyPlayer.Instance;
                            if (myPlayer1 != null)
                            {
                                if (myPlayer1.inventory == null)
                                {
                                    obj7 = myPlayer1.inventory;
                                }
                                else
                                {
                                    WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                                    if (weaponInventory1 == null)
                                    {
                                        obj7 = myPlayer1.inventory;
                                    }
                                    else
                                    {
                                        int num2 = weaponInventory1.GetNumWeapons();
                                        this.numWeaponsToTake = num2;
                                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                        this.takeWeaponAtTime = MyTime.time + 4.0f;
                                        this.nextOrbsFollowingTime = MyTime.time + 30.0f;
                                        this.nextOrbsShootyTime = MyTime.time + 15.0f;
                                        this.nextOrbsBleedTime = MyTime.time + 45.0f;
                                        this.goonsDeadAtTime = MyTime.time;
                                        FinalFightController.isFightingFinalBoss = true;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x492750 VA: 0x180492750
    public void FixedUpdate()
    {
        float real1;
        Enemy enemy1 = this.boss;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == null)
        {
            return;
        }
        if (this.boss != null)
        {
            goto L_1804929ac;
        }
        var obj4 = this.boss;
        L_1804929ab:
        throw new NullReferenceException();
        L_1804929ac:
        if ((0f >= this.boss.__field_hp) == true)
        {
            var obj5 = this.boss;
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextHealTime > MyTime.time) == true)
        {
            real1 = this.nextHealTime;
        }
        else
        {
            object obj6;
            float real2 = MyTime.time + this.healInterval;
            this.nextHealTime = real2;
            if (this.activePylons == null)
            {
                obj6 = this.activePylons;
            }
            else if (global::WebPort.Raw.L(this.activePylons)._size <= 0)
            {
                obj6 = this.activePylons;
            }
            else
            {
                Enemy enemy2 = this.boss;
                if (enemy2 != null)
                {
                    object obj8;
                    if (this.boss == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (((this.boss.maxHp) > (this.boss.__field_hp)) == false)
                    {
                        obj6 = this.boss;
                        var obj9 = this.boss;
                        real1 = this.boss.maxHp;
                    }
                    else
                    {
                        if (this.pylons == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real4 = (float)(this.pylons.Length);
                        Enemy enemy3 = this.boss;
                        int num1 = Mathf.RoundToInt(enemy3.maxHp * 0.023f / 60.0f * this.healInterval * (float)(this.pylons.Length));
                        enemy3.Heal(num1);
                    }
                }
            }
        }
        this.SpecialAttacks();
        int num2 = this.numWeaponsToTake;
        if (this.numWeaponsTaken >= num2)
        {
            return;
        }
        if ((this.takeWeaponAtTime > MyTime.time) == true)
        {
            float real5 = this.takeWeaponAtTime;
            return;
        }
        float real6 = MyTime.time + this.weaponTakeInterval;
        this.takeWeaponAtTime = real6;
        this.TakeWeapon();
        this.numWeaponsTaken += 1;
    }
    // RVA: 0x495670 VA: 0x180495670
    public void TakeWeapons()
    {
        int num1 = this.numWeaponsToTake;
        if (!(this.numWeaponsTaken >= num1))
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.takeWeaponAtTime > MyTime.time) == true)
            {
                float real1 = this.takeWeaponAtTime;
            }
            else
            {
                float real2 = MyTime.time + this.weaponTakeInterval;
                this.takeWeaponAtTime = real2;
                this.TakeWeapon();
                this.numWeaponsTaken += 1;
            }
        }
    }
    // RVA: 0x493310 VA: 0x180493310
    public void OnEnemyReleasedFromPool(Enemy enemy)
    {
        if (this.goons.Contains(enemy))
        {
            this.goons.Remove(enemy);
            if (this.goons.Count == 0) this.goonsDeadAtTime = MyTime.time;
        }
        if (enemy != this.boss) return;
        FinalFightController.isFightingFinalBoss = false;
        foreach (BossPylon pylon in this.activePylons) pylon.Despawn();
        this.activePylons.Clear();
        foreach (Enemy goon in this.goons.ToList()) goon.Kill();
        foreach (WeaponBase weapon in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapon.weaponData.eWeapon, true);
        this.boss = null;
        float stageTimer = MyTime.stageTimer;
        float stageTime = MapController.__field_currentStage.stageTimeline.GetStageTime() - this.bossDeadGracePeriod;
        if (stageTime > stageTimer) MyTime.stageTimer = stageTime;
        FinalFightController.A_BossDefeated?.Invoke(false);
        FinalFightController.A_BossDefeatedTime?.Invoke(stageTimer);
    }
    // RVA: 0x493AA0 VA: 0x180493AA0
    public void OnPlayerDied()
    {
        if (MyPlayer.Instance == null) return;
        WeaponInventory inv = MyPlayer.Instance.inventory.weaponInventory;
        foreach (WeaponBase w in inv.weapons.Values.ToList()) inv.ToggleWeapon(w.weaponData.eWeapon, true);
    }
    // RVA: 0x494F70 VA: 0x180494F70
    public void StartPhase(int phase)
    {
        this.__field_currentPhase = phase;
        this.StartPylons(); return;
    }
    // RVA: 0x495340 VA: 0x180495340
    public void TakeWeapon()
    {
        object obj14;
        object obj16;
        object obj24;
        float real1;
        float real2;
        float real3;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_180495661;
        }
        L_180495660:
        throw new NullReferenceException();
        L_180495661:
        if (myPlayer1.inventory == null)
        {
            throw new NullReferenceException();
        }
        WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
        if (weaponInventory1 == null)
        {
            throw new NullReferenceException();
        }
        if (weaponInventory1.weapons == null)
        {
            throw new NullReferenceException();
        }
        var enumerable11 = weaponInventory1.weapons.Values;
        List<WeaponBase> list11 = Enumerable.ToList(enumerable11);
        if (list11 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(list11)._size;
        if ((num1 - 1) < 0)
        {
            return;
        }
        int num2 = num1 - 1;
        List<WeaponBase> list12 = list11;
        while (true)
        {
            if (num2 == 0)
            {
                return;
            }
            WeaponBase weaponBase1 = list12[num2];
            if (weaponBase1 == null)
            {
                break;
            }
            if (weaponBase1.__field_enabled)
            {
                goto L_1804954c2;
            }
            if (!((num2 - 1) >= 0))
            {
                return;
            }
            num2 -= 1;
        }
        throw new NullReferenceException();
        L_1804954c2:
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        WeaponInventory weaponInventory2 = myPlayer2.inventory.weaponInventory;
        WeaponBase weaponBase2 = list12[num2];
        if (weaponBase2 == null)
        {
            throw new NullReferenceException();
        }
        if (weaponBase2.weaponData == null)
        {
            throw new NullReferenceException();
        }
        if (weaponInventory2 == null)
        {
            throw new NullReferenceException();
        }
        weaponInventory2.ToggleWeapon(weaponBase2.weaponData.eWeapon, false);
        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
        EffectManager effectManager1 = EffectManager.Instance;
        WeaponBase weaponBase3 = list12[num2];
        if (weaponBase3 == null)
        {
            throw new NullReferenceException();
        }
        if (this.boss == null)
        {
            throw new NullReferenceException();
        }
        WeaponData weaponData1 = weaponBase3.weaponData;
        Transform transform1 = this.boss.transform;
        if (this.boss == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.boss.GetCenterPosition();
        if (this.boss == null)
        {
            throw new NullReferenceException();
        }
        float real4 = vector31.z;
        float real5 = vector31.y;
        float real6 = vector31.x;
        Transform transform2 = this.boss.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.position;
        if (effectManager1 == null)
        {
            real1 = vector31.z;
            real2 = vector31.y;
            real3 = vector31.x;
            float real7 = real6 - vector31.x;
            float real8 = real5 - vector31.y;
            float real9 = real4 - vector31.z;
            throw new NullReferenceException();
        }
        float real16 = 1.5f;
        float real17 = 1.0f;
        float real18 = 3.0f;
        float real10 = real6 - vector31.x;
        float real11 = real5 - vector31.y;
        float real12 = real4 - vector31.z;
        float real13 = real6 - vector31.x;
        float real14 = real5 - vector31.y;
        float real15 = real4 - vector31.z;
        effectManager1.TakeItem(weaponData1, transform1, new Vector3 { x = real10, y = real11, z = real12 }, real18, real17, real16);
    }
    // RVA: 0x4929E0 VA: 0x1804929E0
    public void GiveWeaponBack()
    {
        object obj8;
        WeaponData weaponData1;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_180492bea;
        }
        L_180492be9:
        throw new NullReferenceException();
        L_180492bea:
        if (myPlayer1.inventory == null)
        {
            throw new NullReferenceException();
        }
        WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
        if (weaponInventory1 == null)
        {
            throw new NullReferenceException();
        }
        if (weaponInventory1.weapons == null)
        {
            throw new NullReferenceException();
        }
        var enumerable11 = weaponInventory1.weapons.Values;
        List<WeaponBase> list11 = Enumerable.ToList(enumerable11);
        if (list11 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        List<WeaponBase> list12 = list11;
        while (true)
        {
            if (num1 >= global::WebPort.Raw.L(list12)._size)
            {
                return;
            }
            WeaponBase weaponBase1 = list12[num1];
            if (weaponBase1 == null)
            {
                break;
            }
            if (!(weaponBase1.__field_enabled))
            {
                goto L_180492b12;
            }
            num1 += 1;
        }
        throw new NullReferenceException();
        L_180492b12:
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        WeaponInventory weaponInventory2 = myPlayer2.inventory.weaponInventory;
        WeaponBase weaponBase2 = list12[num1];
        if (weaponBase2 == null)
        {
            throw new NullReferenceException();
        }
        if (weaponBase2.weaponData == null)
        {
            throw new NullReferenceException();
        }
        if (weaponInventory2 == null)
        {
            throw new NullReferenceException();
        }
        weaponInventory2.ToggleWeapon(weaponBase2.weaponData.eWeapon, true);
        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
        EffectManager effectManager1 = EffectManager.Instance;
        WeaponBase weaponBase3 = list12[num1];
        if (weaponBase3 == null)
        {
            throw new NullReferenceException();
        }
        if (effectManager1 == null)
        {
            throw new NullReferenceException();
        }
        effectManager1.GiveItem(weaponBase3.weaponData);
    }
    // RVA: 0x494CA0 VA: 0x180494CA0
    public void SpecialAttacks()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) > (this.nextOrbsFollowingTime)) != false)
        {
            this.SpawnOrbsFollowing();
            float real2 = (float)(this.__field_currentPhase) * 6.0f;
            float real3;
            if (1 != 0)
            {
                real3 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
            }
            else
            {
                float real4 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
                real3 = real4;
            }
            float real5 = MyTime.time;
            float real6 = UnityEngine.Random.Range(real3 * 0.6f, real3 * 1.4f);
            this.nextOrbsFollowingTime = real6 + real5;
        }
        float real7 = MyTime.time;
        if (((real7) > (this.nextOrbsShootyTime)) != false)
        {
            this.SpawnOrbsShooty();
            float real8 = (float)(this.__field_currentPhase) * 6.0f;
            float real9;
            if (1 != 0)
            {
                real9 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
            }
            else
            {
                float real10 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
                real9 = real10;
            }
            float real11 = MyTime.time;
            float real12 = UnityEngine.Random.Range(real9 * 0.6f, real9 * 1.4f);
            this.nextOrbsShootyTime = real12 + real11;
        }
        float real13 = MyTime.time;
        if (((real13) > (this.nextOrbsBleedTime)) != false)
        {
            this.SpawnOrbsBleed();
            float real14 = (float)(this.__field_currentPhase) * 6.0f;
            float real15;
            if (1 != 0)
            {
                real15 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
            }
            else
            {
                float real16 = 45.0f - (float)(this.__field_currentPhase) * 6.0f;
                real15 = real16;
            }
            float real17 = MyTime.time;
            float real18 = UnityEngine.Random.Range(real15 * 0.6f, real15 * 1.4f);
            this.nextOrbsBleedTime = real18 + real17;
        }
        float real19 = MyTime.time;
        float real20 = this.goonSpawnInterval + this.goonsDeadAtTime;
        if (((real19) > (real20)) == false)
        {
            return;
        }
        if (this.goons == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.goons)._size > 0)
        {
            var obj7 = this.goons;
            return;
        }
        this.SpawnGoons(); return;
    }
    // RVA: 0x4947A0 VA: 0x1804947A0
    public void SpawnOrbsFollowing()
    {
        List<GameObject> list11 = new List<GameObject>();
        int num1 = 0;
        float real1 = 0.5f;
        while (true)
        {
            object obj14;
            float real4;
            Quaternion quaternion1;
            int num2 = this.__field_currentPhase;
            if (num1 >= ((num2 + 1 < 3) ? num2 + 1 : 3))
            {
                break;
            }
            if (this.boss == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.orbFollowing;
            Transform transform1 = this.boss.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real5;
            if (1 != 0)
            {
                float real2 = vector31.y;
                float real3 = vector31.x;
                real4 = vector31.z;
                quaternion1 = Quaternion.identity;
                real5 = vector31.x;
            }
            else
            {
                float real6 = vector31.y;
                float real7 = vector31.x;
                float real8 = vector31.z;
                Quaternion quaternion2 = Quaternion.identity;
                float real9 = vector31.x;
                float real10 = vector31.y;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                real4 = real8;
                quaternion1 = quaternion2;
                real5 = real9;
            }
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, vector31, quaternion1);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            BossOrb bossOrb1 = gameObject2.GetComponent<BossOrb>();
            if (bossOrb1 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.__field_currentPhase;
            int num4 = this.__field_currentPhase;
            int num7 = num3 + 1;
            bossOrb1.Set((float)(num1) * real1, num4, this.boss, num7, num1);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            object obj24 = null;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                throw new NullReferenceException();
            }
            int num8 = global::WebPort.Raw.L(list11)._size;
            long num9 = unchecked((long)(int)(num8));
            if (unchecked((uint)(unchecked((int)(num9)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
            {
                global::WebPort.Raw.L(list11)._size = unchecked((int)(num9)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num9)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list11)._items[num9] = gameObject2;
                num1 += 1;
            }
            else
            {
                list11.Add(gameObject2);
                num1 += 1;
            }
        }
        this.IgnoreCollisions(list11); return;
        L_180494a2f:
        throw new IndexOutOfRangeException();
        L_180494a35:
        throw new NullReferenceException();
    }
    // RVA: 0x494A40 VA: 0x180494A40
    public void SpawnOrbsShooty()
    {
        List<GameObject> list11 = new List<GameObject>();
        int num1 = 0;
        while (true)
        {
            float real1;
            Quaternion quaternion1;
            int num2 = this.__field_currentPhase;
            if (num1 >= ((num2 + 1 < 3) ? num2 + 1 : 3))
            {
                break;
            }
            if (this.boss == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.orbShooty;
            Vector3 vector31 = this.boss.GetCenterPosition();
            float real4;
            if (1 != 0)
            {
                real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                quaternion1 = Quaternion.identity;
                real4 = vector31.x;
            }
            else
            {
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                Quaternion quaternion2 = Quaternion.identity;
                float real8 = vector31.x;
                float real9 = vector31.y;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                real1 = real5;
                quaternion1 = quaternion2;
                real4 = real8;
            }
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, vector31, quaternion1);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            BossOrbShooty bossOrbShooty1 = gameObject2.GetComponent<BossOrbShooty>();
            if (bossOrbShooty1 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.__field_currentPhase;
            int num4 = this.__field_currentPhase;
            bossOrbShooty1.Set(this.boss, num4, num3 + 1, num1);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            object obj21 = null;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                throw new NullReferenceException();
            }
            int num7 = global::WebPort.Raw.L(list11)._size;
            long num8 = unchecked((long)(int)(num7));
            if (unchecked((uint)(unchecked((int)(num8)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
            {
                global::WebPort.Raw.L(list11)._size = unchecked((int)(num8)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num8)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list11)._items[num8] = gameObject2;
                num1 += 1;
            }
            else
            {
                list11.Add(gameObject2);
                num1 += 1;
            }
        }
        this.IgnoreCollisions(list11); return;
        L_180494c92:
        throw new IndexOutOfRangeException();
        L_180494c98:
        throw new NullReferenceException();
    }
    // RVA: 0x494520 VA: 0x180494520
    public void SpawnOrbsBleed()
    {
        List<GameObject> list11 = new List<GameObject>();
        int num1 = 0;
        while (true)
        {
            object obj12;
            float real1;
            Quaternion quaternion1;
            int num2 = this.__field_currentPhase;
            int num3 = ((num2 + 1 < 3) ? num2 + 1 : 3);
            if (num1 >= num3)
            {
                break;
            }
            if (this.boss == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.orbBleed;
            Transform transform1 = this.boss.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real4;
            if (1 != 0)
            {
                real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                quaternion1 = Quaternion.identity;
                real4 = vector31.x;
            }
            else
            {
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                Quaternion quaternion2 = Quaternion.identity;
                float real8 = vector31.x;
                float real9 = vector31.y;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                real1 = real5;
                quaternion1 = quaternion2;
                real4 = real8;
            }
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, vector31, quaternion1);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            BossOrbBleed bossOrbBleed1 = gameObject2.GetComponent<BossOrbBleed>();
            if (bossOrbBleed1 == null)
            {
                throw new NullReferenceException();
            }
            int num4 = this.__field_currentPhase;
            int num5 = this.__field_currentPhase;
            bossOrbBleed1.Set(this.boss, num5, num4 + 1, num1);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            object obj22 = null;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                throw new NullReferenceException();
            }
            int num8 = global::WebPort.Raw.L(list11)._size;
            long num9 = unchecked((long)(int)(num8));
            if (unchecked((uint)(unchecked((int)(num9)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
            {
                global::WebPort.Raw.L(list11)._size = unchecked((int)(num9)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num9)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list11)._items[num9] = gameObject2;
                num1 += 1;
            }
            else
            {
                list11.Add(gameObject2);
                num1 += 1;
            }
        }
        this.IgnoreCollisions(list11); return;
        L_180494785:
        throw new IndexOutOfRangeException();
        L_18049478b:
        throw new NullReferenceException();
    }
    // RVA: 0x4929C0 VA: 0x1804929C0
    public int GetNumOrbs()
    {
        int num1 = this.__field_currentPhase;
        return ((num1 + 1 < 3) ? num1 + 1 : 3);
    }
    // RVA: 0x492BF0 VA: 0x180492BF0
    public void IgnoreCollisions(List<GameObject> orbs)
    {
        if (orbs != null)
        {
            goto L_180492d6a;
        }
        L_180492d69:
        throw new NullReferenceException();
        L_180492d6a:
        int num1 = 0;
        while (true)
        {
            if (num1 >= global::WebPort.Raw.L(orbs)._size)
            {
                return;
            }
            GameObject gameObject1 = orbs[num1];
            if (gameObject1 == null)
            {
                break;
            }
            Collider collider1 = gameObject1.GetComponent<Collider>();
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(collider1 == null))
            {
                goto L_180492d6c;
            }
            int num2 = num1;
            L_180492d46:
            num1 = num2 + 1;
            goto L_180492d6d;
            L_180492d6c:
            Collider collider2 = collider1;
            int num4 = (num1 + 0x1);
            while (true)
            {
                if (num4 >= global::WebPort.Raw.L(orbs)._size)
                {
                    num2 = num1;
                    goto L_180492d46;
                }
                GameObject gameObject2 = orbs[num4];
                if (gameObject2 == null)
                {
                    break;
                }
                Collider collider3 = gameObject2.GetComponent<Collider>();
                if (!(collider3 == null))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                    Physics.IgnoreCollision(collider2, collider3);
                }
                num4 += 1;
            }
            throw new NullReferenceException();
            L_180492d6d: ;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x494260 VA: 0x180494260
    public void SpawnGoons()
    {
        List<Enemy> list11 = new List<Enemy>();
        this.goons = list11;
        int num1 = this.__field_currentPhase;
        if (num1 + 2 <= 0)
        {
            return;
        }
        int num2 = 0;
        float real1 = 0.06f;
        while (true)
        {
            object obj15;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager obj11;
            DataManager obj10;
            if (1 != 0)
            {
                obj10 = DataManager.Instance;
                obj11 = EnemyManager.Instance;
            }
            else
            {
                DataManager dataManager1 = DataManager.Instance;
                EnemyManager enemyManager1 = EnemyManager.Instance;
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                obj10 = dataManager1;
                obj11 = enemyManager1;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            if (mapData1.stages == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(mapData1.stages.Length)) <= 0)
            {
                break;
            }
            StageData stageData1 = mapData1.stages[0x0];
            if (stageData1 == null)
            {
                throw new NullReferenceException();
            }
            if (stageData1.stageTimeline == null)
            {
                throw new NullReferenceException();
            }
            EnemyData enemyData1 = stageData1.stageTimeline.boss;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            if (obj10 == null)
            {
                throw new NullReferenceException();
            }
            EnemyData enemyData2 = obj10.GetEnemyData(enemyData1.enemyName);
            if (obj11 == null)
            {
                throw new NullReferenceException();
            }
            Enemy enemy1 = obj11.SpawnEnemy(enemyData2, 0, true, EEnemyFlag.None, true);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(enemy1 == null))
            {
                if (enemy1 == null)
                {
                    throw new NullReferenceException();
                }
                enemy1.DisableSpecialAttacks();
                enemy1.speedMultiplier = 0.6f;
                if (this.boss == null)
                {
                    throw new NullReferenceException();
                }
                float real2 = this.boss.maxHp * real1;
                enemy1.maxHp = real2;
                enemy1.SetMinibossGoon(real2);
                if (this.goons == null)
                {
                    throw new NullReferenceException();
                }
                object obj21 = (global::WebPort.Raw.Add(this.goons, enemy1));
            }
            if (!(num2 + 1 < num1 + 2))
            {
                return;
            }
            num2 += 1;
        }
        throw new IndexOutOfRangeException();
        L_180494512:
        throw new NullReferenceException();
    }
    // RVA: 0x492270 VA: 0x180492270
    public bool ArePylonsActive()
    {
        if (this.activePylons == null)
        {
            return false;
        }
        if (global::WebPort.Raw.L(this.activePylons)._size <= 0)
        {
            return false;
        }
        Enemy enemy1 = this.boss;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        return (enemy1 != null); /* tail */
    }
    // RVA: 0x493C90 VA: 0x180493C90
    public void OnPylonCharged(BossPylon pylon)
    {
        object obj3;
        if (this.activePylons == null)
        {
            obj3 = this.activePylons;
        }
        else
        {
            List<BossPylon> list11;
            bool flag1 = this.activePylons.Remove(pylon);
            if (this.activePylons == null)
            {
                list11 = this.activePylons;
            }
            else
            {
                if (global::WebPort.Raw.L(this.activePylons)._size > 0)
                {
                    List<BossPylon> list12 = this.activePylons;
                    return;
                }
                if (this.boss == null)
                {
                    list11 = this.activePylons;
                    obj3 = this.boss;
                }
                else
                {
                    this.boss.MakeInvulnerable(false);
                    this.GiveWeaponBack();
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x493E80 VA: 0x180493E80
    public void PylonsDone()
    {
        if (this.boss == null)
        {
            throw new NullReferenceException();
        }
        this.boss.MakeInvulnerable(false);
        this.GiveWeaponBack(); return;
    }
    // RVA: 0x494F80 VA: 0x180494F80
    public void StartPylons()
    {
        unsafe
        {
            object obj10;
            object obj12;
            object obj15;
            FinalFightController finalFightController2;
            FinalFightController finalFightController1 = this;
            List<BossPylon>.Enumerator list11 = default;
            long num1 = 0;
            if (this.boss != null)
            {
                goto L_18049532a;
            }
            object obj7 = this.boss;
            L_180495323:
            throw new NullReferenceException();
            L_18049532a:
            this.boss.MakeInvulnerable(true);
            List<BossPylon> list12 = new List<BossPylon>();
            this.activePylons = list12;
            List<int> list13 = new List<int>();
            if (this.pylons == null)
            {
                throw new NullReferenceException();
            }
            int num2 = 0;
            while (!(num2 >= this.pylons.Length))
            {
                if (list13 == null)
                {
                    throw new NullReferenceException();
                }
                object obj11 = null;
                global::WebPort.Raw.L(list13)._version += 1;
                if (global::WebPort.Raw.L(list13)._items == null)
                {
                    throw new NullReferenceException();
                }
                int num3 = global::WebPort.Raw.L(list13)._size;
                long num4 = unchecked((long)(int)(num3));
                if (unchecked((uint)(unchecked((int)(num4)))) < unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
                {
                    int num5 = unchecked((int)(unchecked((long)(int)(num3)))) + 0x1;
                    global::WebPort.Raw.L(list13)._size = unchecked((int)(num4)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
                    {
                        obj12 = global::WebPort.Raw.L(list13)._items;
                        throw new IndexOutOfRangeException();
                    }
                    global::WebPort.Raw.L(list13)._items[num4] = num2;
                    int[] intArray1 = global::WebPort.Raw.L(list13)._items;
                }
                else
                {
                    list13.Add(num2);
                }
                if (this.pylons == null)
                {
                    throw new NullReferenceException();
                }
                num2 += 1;
            }
            if (list13 == null)
            {
                throw new NullReferenceException();
            }
            int num6 = 0;
            BossPylon[] bossPylonArray1 = this.pylons;
            while (true)
            {
                int num7 = global::WebPort.Raw.L(list13)._size;
                int num8 = UnityEngine.Random.Range(0, num7) /* shared icall */;
                int num9 = list13[num8];
                list13.RemoveAt(num8);
                if (this.pylons == null)
                {
                    obj15 = this.pylons;
                    break;
                }
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num9)))))) >= unchecked((uint)(this.pylons.Length)))
                {
                    var obj16 = this.pylons;
                    throw new IndexOutOfRangeException();
                }
                if (this.activePylons == null)
                {
                    obj7 = this.activePylons;
                    obj15 = this.pylons;
                    break;
                }
                BossPylon bossPylon1 = this.pylons[unchecked((long)(int)(num9))];
                object obj18 = null;
                global::WebPort.Raw.L(this.activePylons)._version += 1;
                BossPylon[] bossPylonArray2 = global::WebPort.Raw.L(this.activePylons)._items;
                if (bossPylonArray2 == null)
                {
                    obj7 = this.activePylons;
                    break;
                }
                int num10 = global::WebPort.Raw.L(this.activePylons)._size;
                long num11 = unchecked((long)(int)(num10));
                if (unchecked((uint)(unchecked((int)(num11)))) < unchecked((uint)(global::WebPort.Raw.L(this.activePylons)._items.Length)))
                {
                    int num12 = unchecked((int)(unchecked((long)(int)(num10)))) + 0x1;
                    global::WebPort.Raw.L(this.activePylons)._size = unchecked((int)(num11)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num11)))) >= unchecked((uint)(bossPylonArray2.Length)))
                    {
                        obj12 = this.activePylons;
                        throw new IndexOutOfRangeException();
                    }
                    bossPylonArray2[num11] = bossPylon1;
                }
                else
                {
                    this.activePylons.Add(bossPylon1);
                }
                if (!(num6 + 1 < 3))
                {
                    goto L_180495220;
                }
                num6 += 1;
            }
            throw new NullReferenceException();
            L_180495220:
            if (this.activePylons == null)
            {
                throw new NullReferenceException();
            }
            List<BossPylon>.Enumerator list14 = this.activePylons.GetEnumerator();
            list11 = list14;
            ;
            long num13 = 0;
            object obj21 = null;
            try
            {
                while (true)
                {
                    if (!(list11.MoveNext()))
                    {
                        break;
                    }
                    if (list11.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    list11.Current.Set(this.boss);
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
                finalFightController2 = finalFightController1;
            }
            list11.Dispose();
            finalFightController2 = this;
            if (finalFightController2.audioPylonsSpawn == null)
            {
                throw new NullReferenceException();
            }
            finalFightController2.audioPylonsSpawn.Play();
            Action action1 = FinalFightController.A_PylonsStarted;
            if (action1 != null)
            {
                action1.Invoke();
            }
            return;
            L_18049531d:
            throw new IndexOutOfRangeException();
            L_180495329:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x493D20 VA: 0x180493D20
    public void PylonHealing()
    {
        object obj1;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextHealTime > MyTime.time) == true)
        {
            float real1 = this.nextHealTime;
            return;
        }
        float real2 = MyTime.time + this.healInterval;
        this.nextHealTime = real2;
        if (this.activePylons == null)
        {
            obj1 = this.activePylons;
            return;
        }
        if (global::WebPort.Raw.L(this.activePylons)._size <= 0)
        {
            obj1 = this.activePylons;
            return;
        }
        Enemy enemy1 = this.boss;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 != null)
        {
            object obj5;
            if (this.boss == null)
            {
                throw new NullReferenceException();
            }
            if (((this.boss.maxHp) > (this.boss.__field_hp)) == false)
            {
                var obj6 = this.boss;
                float real3 = this.boss.maxHp;
            }
            else
            {
                if (this.pylons == null)
                {
                    throw new NullReferenceException();
                }
                float real5 = (float)(this.pylons.Length);
                Enemy enemy2 = this.boss;
                int num1 = Mathf.RoundToInt(enemy2.maxHp * 0.023f / 60.0f * this.healInterval * (float)(this.pylons.Length));
                enemy2.Heal(num1);
            }
        }
    }
    // RVA: 0x4931D0 VA: 0x1804931D0
    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        object obj7;
        Enemy enemy1 = this.boss;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy != enemy1)
        {
            return;
        }
        Enemy enemy2 = this.boss;
        if (enemy2 == null)
        {
            return;
        }
        if (this.boss == null)
        {
            throw new NullReferenceException();
        }
        if ((0f >= this.boss.__field_hp) == true)
        {
            obj7 = this.boss;
            return;
        }
        int num1 = this.__field_currentPhase;
        float real1 = this.boss.__field_hp / this.boss.maxHp;
        if (!(num1 > 2))
        {
            goto L_1804932ba;
        }
        L_1804932b9:
        int num2 = this.__field_currentPhase;
        if (num2 > 1)
        {
            int num3 = this.__field_currentPhase;
            if (num3 > 0)
            {
                obj7 = this.boss;
                return;
            }
            if (((0.75f) >= (real1)) == false)
            {
                obj7 = this.boss;
                return;
            }
            this.__field_currentPhase = 1;
        }
        else if (((0.5f) >= (real1)) == false)
        {
            int num4 = this.__field_currentPhase;
            if (num4 > 0)
            {
                obj7 = this.boss;
                return;
            }
            if (((0.75f) >= (real1)) == false)
            {
                obj7 = this.boss;
                return;
            }
            this.__field_currentPhase = 1;
        }
        else
        {
            this.__field_currentPhase = 2;
        }
        goto L_1804932bb;
        L_1804932ba:
        if (((0.25f) >= (real1)) == false)
        {
            goto L_1804932b9;
        }
        this.__field_currentPhase = 3;
        L_1804932bb:
        this.StartPylons();
    }
    // RVA: 0x495710 VA: 0x180495710
    public FinalFightController() : base()
    {
        List<BossPylon> list11 = new List<BossPylon>();
        this.activePylons = list11;
        this.weaponTakeInterval = 3.0f;
        this.healInterval = 0.5f;
        this.bossDeadGracePeriod = 10.0f;
        this.goonSpawnInterval = 60.0f;
        List<Enemy> list12 = new List<Enemy>();
        this.goons = list12;
        {} return;
    }
}
