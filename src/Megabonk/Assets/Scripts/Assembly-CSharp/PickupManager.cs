using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4796

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Pickups;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PickupManager : MonoBehaviour
{
    public LayerMask whatIsPickups; // 0x20
    public GameObject hastePrefab; // 0x28
    public GameObject healthPrefab; // 0x30
    public GameObject magnetPrefab; // 0x38
    public GameObject nukePrefab; // 0x40
    public GameObject ragePrefab; // 0x48
    public GameObject shieldPrefab; // 0x50
    public GameObject stonksPrefab; // 0x58
    public GameObject timeFreezePrefab; // 0x60
    [global::System.NonSerialized] public PickupStackableList xpList; // 0x68
    [global::System.NonSerialized] public PickupStackableList goldList; // 0x70
    [global::System.NonSerialized] public float stackRadius; // 0x78
    [global::System.NonSerialized] public float stackRadiusMin; // 0x7c
    [global::System.NonSerialized] public float stackRadiusMax; // 0x80
    [global::System.NonSerialized] public float stackRadiusMaxTime; // 0x84
    public static int maxXpObjects; // static @0x0
    public static int maxGoldObjects; // static @0x4
    public static PickupManager Instance; // static @0x8
    [global::System.NonSerialized] public Vector3 hoverHeight; // 0x88
    [global::System.NonSerialized] public EPickup[] powerups; // 0x98
    [global::System.NonSerialized] public float lastPowerupAtTime; // 0xa0
    public static int maxPowerupsOnMap; // static @0x10
    [global::System.NonSerialized] public int numPowerupsOnMap; // 0xa4
    public static Collider[] overlapResults; // static @0x18
    // RVA: 0x4DD5D0 VA: 0x1804DD5D0
    public void Awake()
    {
    RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
    PickupManager pickupManager1 = PickupManager.Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (pickupManager1 != null)
    {
        GameObject gameObject1 = this.gameObject;
        UnityEngine.Object.Destroy(gameObject1); return;
    }
    else
    {
        PickupManager.Instance = this;
        int num1 = PickupManager.maxXpObjects;
        PickupStackableList pickupStackableList1 = new PickupStackableList(num1, EPickup.Xp);
        this.xpList = pickupStackableList1;
        int num2 = PickupManager.maxGoldObjects;
        PickupStackableList pickupStackableList2 = new PickupStackableList(num2, EPickup.Gold);
        this.goldList = pickupStackableList2;
        this.InvokeRepeating("SlowUpdate", 0f, 10.0f);
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
        return;
    }
    }
    // RVA: 0x4DE030 VA: 0x1804DE030
    public void OnDestroy()
    {
    RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
    PickupManager pickupManager1 = PickupManager.Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (pickupManager1 != this)
    {
        return;
    }
    RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
    Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
    Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
    Delegate delegate1 = Delegate.Remove(action21, action22);
    if (delegate1 != null)
    {
        Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
        if (action23 == null)
        {
            throw new InvalidCastException();
        }
        Enemy.A_EnemyDied = action23;
        Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
        if (action24 == null)
        {
            throw new InvalidCastException();
        }
    }
    else
    {
        Enemy.A_EnemyDied = null;
    }
    }
    // RVA: 0x4DECB0 VA: 0x1804DECB0
    public void SlowUpdate()
    {
    if (GameManager.Instance == null)
    {
        throw new NullReferenceException();
    }
    float real1 = GameManager.Instance.gameTimer / this.stackRadiusMaxTime;
    float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
    float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
    float real4 = (this.stackRadiusMax - this.stackRadiusMin) * real3 + this.stackRadiusMin;
    float real5 = this.stackRadiusMin;
    this.stackRadius = real4;
    }
    // RVA: 0x4DE1E0 VA: 0x1804DE1E0
    public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
    {
        Vector3 pos = enemy.transform.position;
        int xpCount = 1;
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
        if (itemInventory.items.TryGetValue(EItem.EchoShard, out ItemBase echoItem) && echoItem is ItemEchoShard echoShard)
            xpCount = echoShard.GetExtraShards() + 1;

        for (int i = 0; i < xpCount; i++)
        {
            if (ChallengesTracker.HasChallengeModifier("no_xp")) break;
            int xp = enemy.GetXp();
            Pickup xpPickup = this.SpawnPickup(EPickup.Xp, pos, i != 0 ? 1 : xp, true, 0f);
            if (xpPickup != null && i != 0)
            {
                XpVisuals visuals = xpPickup.GetComponent<XpVisuals>();
                if (visuals == null) break;
                visuals.SetEchoXp();
            }
        }

        if (!EnemyManager.Instance.IsFinalSwarm() && this.numPowerupsOnMap < PickupManager.maxPowerupsOnMap)
        {
            if (this.GetPowerupDropChance(enemy) > MyRandom.random.NextDouble())
            {
                EPickup ePickup = this.powerups[MyRandom.random.Next(0, this.powerups.Length)];
                EffectManager.Instance.SpawnPickupOrb(ePickup, enemy.GetCenterPosition());
                this.lastPowerupAtTime = MyTime.time;
            }
        }

        if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
            EffectManager.Instance.GoldBurstEffect(enemy.transform.position);
    }
    // RVA: 0x4DDF80 VA: 0x1804DDF80
    public EPickup GetRandomPowerup()
    {
    EPickup[] ePickupArray2;
    EPickup[] ePickupArray1 = this.powerups;
    RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
    if (this.powerups == null)
    {
        ePickupArray2 = this.powerups;
    }
    else if (MyRandom.random == null)
    {
        ePickupArray2 = this.powerups;
        System.Random random1 = MyRandom.random;
    }
    else
    {
        int num1 = this.powerups.Length;
        int num2 = MyRandom.random.Next(0, num1);
        if (ePickupArray1 != null)
        {
            if (unchecked((uint)(num2)) >= unchecked((uint)(ePickupArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            return ePickupArray1[unchecked((long)(int)(num2))];
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x4DDDF0 VA: 0x1804DDDF0
    public float GetPowerupDropChance(Enemy enemy)
    {
    if (enemy == null)
    {
        throw new NullReferenceException();
    }
    float real1 = enemy.basePowerupDropChance;
    float real2 = PlayerStats.GetStat(EStat.PowerupChance);
    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
    float real3 = (MyTime.time - this.lastPowerupAtTime) / 120.0f;
    float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
    float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
    return (real5 + real5 + 0f) * (real1 * real2);
    }
    // RVA: 0x4DDED0 VA: 0x1804DDED0
    public float GetPowerupTimeMultiplier()
    {
    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
    float real1 = (MyTime.time - this.lastPowerupAtTime) / 120.0f;
    float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
    if ((0f > real2) == true)
    {
        float real3 = 0f;
        return real3 + real3 + 0f;
    }
    if (((real2) > (1.0f)) == false)
    {
        return real2 + real2 + 0f;
    }
    return 1.0f + 1.0f + 0f;
    }
    // RVA: 0x4DED60 VA: 0x1804DED60
    public Pickup SpawnPickup(EPickup ePickup, Vector3 pos, int value, bool useRandomOffsetPosition = true, float pickupDelay = 0f)
    {
        pos = RaycastUtility.RayToGround(pos, 9999f);
        pos += this.hoverHeight;
        if (useRandomOffsetPosition)
            pos += VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere.normalized);

        Pickup pickup;
        switch (ePickup)
        {
            case EPickup.Xp:
                if (this.CheckOverlap(EPickup.Xp, pos, out Pickup overlappingXp))
                {
                    overlappingXp.AddValue(value);
                    return overlappingXp;
                }
                pickup = this.xpList != null ? this.xpList.AddPickup(pos) : null;
                break;
            case EPickup.Gold:
                if (this.CheckOverlap(EPickup.Gold, pos, out Pickup overlappingGold))
                {
                    overlappingGold.AddValue(value);
                    return null;
                }
                pickup = this.goldList != null ? this.goldList.AddPickup(pos) : null;
                break;
            default:
                GameObject go = PoolManager.Instance.powerupPool.Get();
                if (go == null)
                    throw new Exception("Pickup is null? Need to fix this, shouldn't try to spawn a new powerup if max limit is already reached");
                go.GetComponent<GenericPowerupPrefab>().Set(ePickup);
                pickup = go.GetComponent<Pickup>();
                break;
        }
        if (pickup != null) pickup.Set(pos, value, pickupDelay);
        return pickup;
    }
    // RVA: 0x4DDB50 VA: 0x1804DDB50
    public void CountAdd()
    {
    this.numPowerupsOnMap += 1;
    }
    // RVA: 0x4DECA0 VA: 0x1804DECA0
    public void PowerupCountRemove()
    {
    this.numPowerupsOnMap -= 1;
    }
    // RVA: 0x4DD8C0 VA: 0x1804DD8C0
    public bool CanSpawnPowerup()
    {
    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
    EnemyManager enemyManager1 = EnemyManager.Instance;
    if (enemyManager1 == null)
    {
        throw new NullReferenceException();
    }
    if (enemyManager1.IsFinalSwarm())
    {
        return false;
    }
    int num1 = this.numPowerupsOnMap;
    RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
    return num1 < PickupManager.maxPowerupsOnMap;
    }
    // RVA: 0x4DF190 VA: 0x1804DF190
    public Pickup SpawnPooledPickup(EPickup ePickup)
    {
        if (PoolManager.Instance != null && PoolManager.Instance.powerupPool != null)
        {
            GameObject go = PoolManager.Instance.powerupPool.Get();
            if (go == null)
                throw new Exception("Pickup is null? Need to fix this, shouldn't try to spawn a new powerup if max limit is already reached");
            GenericPowerupPrefab prefab = go.GetComponent<GenericPowerupPrefab>();
            if (prefab != null)
            {
                prefab.Set(ePickup);
                return go.GetComponent<Pickup>();
            }
        }
        return null;
    }
    // RVA: 0x4DEAB0 VA: 0x1804DEAB0
    public void PickupTriggered(Pickup pickup)
    {
    ObjectPool<GameObject> objectPool12;
    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
    if (EffectManager.Instance != null)
    {
        goto L_1804dec8e;
    }
    var obj5 = EffectManager.Instance;
    L_1804dec8d:
    throw new NullReferenceException();
    L_1804dec8e:
    EffectManager.Instance.PickupEffect();
    if (pickup == null)
    {
        throw new NullReferenceException();
    }
    if (unchecked((int)(pickup.ePickup)) == 0)
    {
        goto L_1804dec90;
    }
    if (pickup.ePickup == EPickup.Gold)
    {
        goto L_1804dec92;
    }
    EPickup ePickup1 = pickup.ePickup;
    goto L_1804dec93;
    L_1804dec92:
    PickupStackableList pickupStackableList1 = this.goldList;
    L_1804deb39:
    if (pickupStackableList1 == null)
    {
        throw new NullReferenceException();
    }
    pickupStackableList1.RemovePickup(pickup);
    L_1804dec93:
    if (unchecked((int)(pickup.ePickup)) != 0)
    {
        if (pickup.ePickup != EPickup.Gold)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 == null)
            {
                throw new NullReferenceException();
            }
            ObjectPool<GameObject> objectPool11 = poolManager1.powerupPool;
            GameObject gameObject1 = pickup.gameObject;
            if (objectPool11 == null)
            {
                throw new NullReferenceException();
            }
            object obj12 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
            this.numPowerupsOnMap -= 1;
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager2 = PoolManager.Instance;
        if (poolManager2 == null)
        {
            throw new NullReferenceException();
        }
        objectPool12 = poolManager2.goldPool;
    }
    else
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager3 = PoolManager.Instance;
        if (poolManager3 == null)
        {
            throw new NullReferenceException();
        }
        objectPool12 = poolManager3.xpPool;
    }
    GameObject gameObject2 = pickup.gameObject;
    if (objectPool12 == null)
    {
        throw new NullReferenceException();
    }
    objectPool12.Release(gameObject2); return;
    goto L_1804dec91;
    L_1804dec90:
    pickupStackableList1 = this.xpList;
    goto L_1804deb39;
    L_1804dec91: ;
    }
    // RVA: 0x4DE930 VA: 0x1804DE930
    public void PickupAllXp()
    {
    if (this.xpList != null)
    {
        if (this.xpList.pickupsList == null)
        {
            LinkedList<Pickup> linkedList11 = this.xpList.pickupsList;
        }
        else
        {
            LinkedList<Pickup>.Enumerator linkedList12 = this.xpList.pickupsList.GetEnumerator();
            LinkedList<Pickup>.Enumerator linkedList13 = linkedList12;
            long num1 = 0;
            object obj8 = null;
            try
            {
                while (true)
                {
                    if (!(linkedList13.MoveNext()))
                    {
                        break;
                    }
                    if (GameManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
                    if (myPlayer1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform1 = myPlayer1.transform;
                    if (linkedList13.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    linkedList13.Current.StartFollowingPlayer(transform1);
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
            }
            linkedList13.Dispose();
            return;
        }
    }
    throw new NullReferenceException();
    L_1804dea88:
    throw new NullReferenceException();
    L_1804dea8e:
    throw new NullReferenceException();
    L_1804dea93:
    throw new NullReferenceException();
    }
    // RVA: 0x4DD970 VA: 0x1804DD970
    public bool CheckOverlap(EPickup ePickup, Vector3 pos, out Pickup overlappingPickup)
    {
        overlappingPickup = null;
        int count = Physics.OverlapSphereNonAlloc(pos, this.stackRadius, PickupManager.overlapResults, this.whatIsPickups);
        if (count <= 0) return false;
        for (int i = 0; i < count; i++)
        {
            Collider col = PickupManager.overlapResults[i];
            if (col == null) continue;
            Pickup pickup = col.GetComponent<Pickup>();
            overlappingPickup = pickup;
            if (pickup != null && pickup.ePickup == ePickup) return true;
        }
        return false;
    }
    // RVA: 0x4DDCD0 VA: 0x1804DDCD0
    public GameObject GetNewPickup(EPickup pickup, Vector3 pos)
    {
    unsafe
    {
        ObjectPool<GameObject> objectPool11;
        float real1;
        object obj7;
    if (unchecked((int)(pickup)) == 0)
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager1 = PoolManager.Instance;
        if (poolManager1 != null)
        {
            objectPool11 = poolManager1.xpPool;
            if (objectPool11 != null)
            {
                GameObject gameObject1 = (GameObject)objectPool11.Get();
                if (gameObject1 != null)
                {
                    Transform transform1 = gameObject1.transform;
                    if (transform1 != null)
                    {
                        real1 = pos.z;
                        obj7 = pos.x;
                        float real6 = pos.x;
                        float real7 = pos.y;
                        float real8 = pos.x;
                        float real9 = pos.y;
                        transform1.position = new Vector3 { x = real6, y = real7, z = real1 };
                        return gameObject1;
                    }
                }
            }
        }
    }
    else if (pickup == EPickup.Gold)
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager2 = PoolManager.Instance;
        if (poolManager2 != null)
        {
            objectPool11 = poolManager2.goldPool;
            if (objectPool11 != null)
            {
                GameObject gameObject2 = (GameObject)objectPool11.Get();
                if (gameObject2 != null)
                {
                    Transform transform2 = gameObject2.transform;
                    if (transform2 != null)
                    {
                        real1 = pos.z;
                        obj7 = pos.x;
                        float real2 = pos.x;
                        float real3 = pos.y;
                        float real4 = pos.x;
                        float real5 = pos.y;
                        transform2.position = new Vector3 { x = real2, y = real3, z = real1 };
                        return gameObject2;
                    }
                }
            }
        }
    }
    throw new NullReferenceException();
    }
    }
    // RVA: 0x4DDB60 VA: 0x1804DDB60
    public void DespawnPickup(Pickup pickup)
    {
    ObjectPool<GameObject> objectPool12;
    if (pickup != null)
    {
        goto L_1804ddcbf;
    }
    L_1804ddcbe:
    throw new NullReferenceException();
    L_1804ddcbf:
    if (unchecked((int)(pickup.ePickup)) != 0)
    {
        if (pickup.ePickup != EPickup.Gold)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 == null)
            {
                throw new NullReferenceException();
            }
            ObjectPool<GameObject> objectPool11 = poolManager1.powerupPool;
            GameObject gameObject1 = pickup.gameObject;
            if (objectPool11 == null)
            {
                throw new NullReferenceException();
            }
            object obj8 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
            this.numPowerupsOnMap -= 1;
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager2 = PoolManager.Instance;
        if (poolManager2 == null)
        {
            throw new NullReferenceException();
        }
        objectPool12 = poolManager2.goldPool;
    }
    else
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager3 = PoolManager.Instance;
        if (poolManager3 == null)
        {
            throw new NullReferenceException();
        }
        objectPool12 = poolManager3.xpPool;
    }
    GameObject gameObject2 = pickup.gameObject;
    if (objectPool12 == null)
    {
        throw new NullReferenceException();
    }
    objectPool12.Release(gameObject2); return;
    }
    // RVA: 0x4DF3B0 VA: 0x1804DF3B0
    public PickupManager()
    {
        this.stackRadius = 0.5f;
        this.stackRadiusMin = 0.5f;
        this.stackRadiusMax = 8f;
        this.stackRadiusMaxTime = 900f;
        this.hoverHeight = Vector3.up * 2f;
        this.powerups = new EPickup[]
        {
            EPickup.Health, EPickup.Nuke, EPickup.Time, EPickup.Shield,
            EPickup.Rage, EPickup.Haste, EPickup.Stonks, EPickup.Magnet
        };
    }
    // RVA: 0x4DF2F0 VA: 0x1804DF2F0
    static PickupManager()
    {
    PickupManager.maxXpObjects = 300;
    PickupManager.maxGoldObjects = 300;
    PickupManager.maxPowerupsOnMap = 50;
    Collider[] colliderArray1 = new Collider[PickupManager.maxXpObjects + 1];
    PickupManager.overlapResults = colliderArray1;
    }
}
