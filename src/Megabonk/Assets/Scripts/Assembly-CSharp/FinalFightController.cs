using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using System.Collections;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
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
        BossPylon.A_Charged += this.OnPylonCharged;
        Enemy.A_Damage += this.OnEnemyDamage;
        Enemy.A_EnemyReleasedFromPool += this.OnEnemyReleasedFromPool;
        PlayerHealth.A_Died += this.OnPlayerDied;
    }
    // RVA: 0x492D70 VA: 0x180492D70
    public void OnDestroy()
    {
        FinalFightController.isFightingFinalBoss = false;
        BossPylon.A_Charged -= this.OnPylonCharged;
        Enemy.A_Damage -= this.OnEnemyDamage;
        Enemy.A_EnemyReleasedFromPool -= this.OnEnemyReleasedFromPool;
        PlayerHealth.A_Died -= this.OnPlayerDied;
    }
    // RVA: 0x493EC0 VA: 0x180493EC0
    public void SpawnBoss()
    {
        // boss data of the current stage, spawned on the ground below the spawn point
        EnemyData enemyData = MapController.__field_currentStage.stageTimeline.boss;
        Vector3 position = RaycastUtility.RayToGround(this.bossSpawnPoint.position + Vector3.up, 10f);
        this.boss = EnemyManager.Instance.SpawnBoss(enemyData.enemyName, 0, (EEnemyFlag)36, position, 1f);

        this.boss.teleportTime = 3.5f;
        this.numWeaponsToTake = MyPlayer.Instance.inventory.weaponInventory.GetNumWeapons();
        this.takeWeaponAtTime = MyTime.time + 4f;
        this.nextOrbsFollowingTime = MyTime.time + 30f;
        this.nextOrbsShootyTime = MyTime.time + 15f;
        this.nextOrbsBleedTime = MyTime.time + 45f;
        this.goonsDeadAtTime = MyTime.time;
        FinalFightController.isFightingFinalBoss = true;
    }
    // RVA: 0x492750 VA: 0x180492750
    public void FixedUpdate()
    {
        if (this.boss == null) return;
        if (this.boss.__field_hp <= 0f) return;
        this.PylonHealing();
        this.SpecialAttacks();
        this.TakeWeapons();
    }
    // RVA: 0x495670 VA: 0x180495670
    public void TakeWeapons()
    {
        if (this.numWeaponsTaken >= this.numWeaponsToTake) return;
        if (this.takeWeaponAtTime > MyTime.time) return;
        this.takeWeaponAtTime = MyTime.time + this.weaponTakeInterval;
        this.TakeWeapon();
        this.numWeaponsTaken += 1;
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
        // steals the last enabled weapon (index 0 is never taken, matching the binary)
        List<WeaponBase> weapons = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        for (int i = weapons.Count - 1; i > 0; i--)
        {
            if (!weapons[i].__field_enabled) continue;
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapons[i].weaponData.eWeapon, false);
            EffectManager.Instance.TakeItem(weapons[i].weaponData, this.boss.transform,
                this.boss.GetCenterPosition() - this.boss.transform.position, 3f, 1f, 1.5f);
            return;
        }
    }
    // RVA: 0x4929E0 VA: 0x1804929E0
    public void GiveWeaponBack()
    {
        List<WeaponBase> weapons = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i].__field_enabled) continue;
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapons[i].weaponData.eWeapon, true);
            EffectManager.Instance.GiveItem(weapons[i].weaponData);
            return;
        }
    }
    // RVA: 0x494CA0 VA: 0x180494CA0
    public void SpecialAttacks()
    {
        if (MyTime.time > this.nextOrbsFollowingTime)
        {
            this.SpawnOrbsFollowing();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsFollowingTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.nextOrbsShootyTime)
        {
            this.SpawnOrbsShooty();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsShootyTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.nextOrbsBleedTime)
        {
            this.SpawnOrbsBleed();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsBleedTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.goonsDeadAtTime + this.goonSpawnInterval)
        {
            if (this.goons.Count > 0) return;
            this.SpawnGoons();
        }
    }
    // RVA: 0x4947A0 VA: 0x1804947A0
    public void SpawnOrbsFollowing()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbFollowing, this.boss.transform.position, Quaternion.identity);
            orb.GetComponent<BossOrb>().Set((float)i * 0.5f, this.__field_currentPhase, this.boss, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
    }
    // RVA: 0x494A40 VA: 0x180494A40
    public void SpawnOrbsShooty()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbShooty, this.boss.GetCenterPosition(), Quaternion.identity);
            orb.GetComponent<BossOrbShooty>().Set(this.boss, this.__field_currentPhase, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
    }
    // RVA: 0x494520 VA: 0x180494520
    public void SpawnOrbsBleed()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbBleed, this.boss.transform.position, Quaternion.identity);
            orb.GetComponent<BossOrbBleed>().Set(this.boss, this.__field_currentPhase, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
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
        for (int i = 0; i < orbs.Count; i++)
        {
            Collider first = orbs[i].GetComponent<Collider>();
            if (first == null) continue;
            for (int j = i + 1; j < orbs.Count; j++)
            {
                Collider second = orbs[j].GetComponent<Collider>();
                if (second == null) continue;
                Physics.IgnoreCollision(first, second);
            }
        }
    }
    // RVA: 0x494260 VA: 0x180494260
    public void SpawnGoons()
    {
        this.goons = new List<Enemy>();
        int count = this.__field_currentPhase + 2;
        for (int i = 0; i < count; i++)
        {
            EnemyData enemyData = DataManager.Instance.GetEnemyData(MapController.__field_currentMap.stages[0].stageTimeline.boss.enemyName);
            Enemy goon = EnemyManager.Instance.SpawnEnemy(enemyData, 0, true, EEnemyFlag.None, true);
            if (goon == null) continue;
            goon.DisableSpecialAttacks();
            goon.speedMultiplier = 0.6f;
            float hp = this.boss.maxHp * 0.06f;
            goon.maxHp = hp;
            goon.SetMinibossGoon(hp);
            this.goons.Add(goon);
        }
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
        this.activePylons.Remove(pylon);
        if (this.activePylons.Count > 0) return;
        this.boss.MakeInvulnerable(false);
        this.GiveWeaponBack();
    }
    // RVA: 0x493E80 VA: 0x180493E80
    public void PylonsDone()
    {
        this.boss.MakeInvulnerable(false);
        this.GiveWeaponBack();
    }
    // RVA: 0x494F80 VA: 0x180494F80
    public void StartPylons()
    {
        this.boss.MakeInvulnerable(true);
        this.activePylons = new List<BossPylon>();
        List<int> remaining = new List<int>();
        for (int i = 0; i < this.pylons.Length; i++) remaining.Add(i);
        for (int i = 0; i < 3; i++)
        {
            int index = UnityEngine.Random.Range(0, remaining.Count);
            int pylonIndex = remaining[index];
            remaining.RemoveAt(index);
            this.activePylons.Add(this.pylons[pylonIndex]);
        }
        foreach (BossPylon pylon in this.activePylons) pylon.Set(this.boss);
        this.audioPylonsSpawn.Play();
        FinalFightController.A_PylonsStarted?.Invoke();
    }
    // RVA: 0x493D20 VA: 0x180493D20
    public void PylonHealing()
    {
        if (this.nextHealTime > MyTime.time) return;
        this.nextHealTime = MyTime.time + this.healInterval;
        if (this.activePylons == null || this.activePylons.Count <= 0) return;
        if (this.boss == null) return;
        if (this.boss.maxHp <= this.boss.__field_hp) return;
        int amount = Mathf.RoundToInt(this.boss.maxHp * 0.023f / 60f * this.healInterval * (float)this.pylons.Length);
        this.boss.Heal(amount);
    }
    // RVA: 0x4931D0 VA: 0x1804931D0
    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        if (enemy != this.boss) return;
        if (this.boss == null) return;
        if (this.boss.__field_hp <= 0f) return;
        float hpRatio = this.boss.__field_hp / this.boss.maxHp;
        if (hpRatio <= 0.25f)
        {
            if (this.__field_currentPhase > 2) return;
            this.__field_currentPhase = 3;
        }
        else if (hpRatio <= 0.5f)
        {
            if (this.__field_currentPhase > 1) return;
            this.__field_currentPhase = 2;
        }
        else if (hpRatio <= 0.75f)
        {
            if (this.__field_currentPhase > 0) return;
            this.__field_currentPhase = 1;
        }
        else
        {
            return;
        }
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
