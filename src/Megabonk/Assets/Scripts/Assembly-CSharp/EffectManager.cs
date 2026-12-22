
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4839

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EffectManager : MonoBehaviour
{
    public GameObject nukePickup; // 0x20
    public GameObject magnetPickup; // 0x28
    public GameObject hastePickup; // 0x30
    public GameObject ragePickup; // 0x38
    public GameObject shieldPickup; // 0x40
    public GameObject stonksPickup; // 0x48
    public GameObject healthPickup; // 0x50
    public GameObject playerDamage; // 0x58
    public GameObject playerLandHard; // 0x60
    public GameObject smokeHit; // 0x68
    public GameObject goldSkeletonBreakEffect; // 0x70
    public GameObject xpSkeletonBreakEffect; // 0x78
    public GameObject pickupOrbFx; // 0x80
    public GameObject chestPickup; // 0x88
    public GameObject chestDiscard; // 0x90
    public GameObject openChestNormal; // 0x98
    public GameObject openChestGhost; // 0xa0
    public GameObject wuiFreeChest; // 0xa8
    public GameObject magnetFx; // 0xb0
    public GameObject electricPlugFx; // 0xb8
    public GameObject bananaQuest; // 0xc0
    public GameObject luckTomeQuest; // 0xc8
    public GameObject shotgunQuest; // 0xd0
    public GameObject katanaQuest; // 0xd8
    public GameObject campfire; // 0xe0
    public GameObject banishFx; // 0xe8
    public GameObject stealItemWui; // 0xf0
    public GameObject giveItemWui; // 0xf8
    public GameObject mirrorFx; // 0x100
    public GameObject zapEffect; // 0x108
    public GameObject desertStormFx; // 0x110
    public GameObject tornado; // 0x118
    public GameObject tumbleweed; // 0x120
    public GameObject monkeCage; // 0x128
    public GameObject monkeCageKey; // 0x130
    public GameObject bushQuest; // 0x138
    public GameObject banditQuest; // 0x140
    public GameObject boomboxQuest; // 0x148
    public GameObject presentQuest; // 0x150
    public GameObject frogQuest1; // 0x158
    public GameObject frogQuest2; // 0x160
    public GameObject frogQuest3; // 0x168
    public GameObject blindSphere; // 0x170
    public GameObject floorIsLava; // 0x178
    public GameObject gloveLightning; // 0x180
    public GameObject glovePoison; // 0x188
    public GameObject gloveBlood; // 0x190
    public GameObject gloveCurse; // 0x198
    public GameObject glovePower; // 0x1a0
    public GameObject[] desertGraves; // 0x1a8
    public GameObject lanternExplosion; // 0x1b0
    public GameObject enemyHpBar; // 0x1b8
    [global::System.NonSerialized] public List<EffectStat> effectStatsQueue; // 0x1c0
    public static EffectManager Instance; // static @0x0
    [global::System.NonSerialized] public EffectPlayer playerDamageFx; // 0x1c8
    [global::System.NonSerialized] public float nextBloodTimeReady; // 0x1d0
    [global::System.NonSerialized] public float bloodCooldown; // 0x1d4
    [global::System.NonSerialized] public string critText; // 0x1d8
    [global::System.NonSerialized] public string megaCritText; // 0x1e0
    public HashSet<Enemy> currentlyExplodingEnemy; // 0x1e8
    [global::System.NonSerialized] public AttackHit attackHit; // 0x1f0
    public static Dictionary<EWeapon, string> weaponNamesCache; // static @0x8
    public GameObject americanExplosionEffect; // 0x1f8
    public GameObject americanExplosionEffectStart; // 0x200
    [global::System.NonSerialized] public float baseChestDropChance; // 0x208
    [global::System.NonSerialized] public float lastChestAtTime; // 0x20c
    [global::System.NonSerialized] public EffectPlayer electricPlugEffect; // 0x210
    [global::System.NonSerialized] public EffectPlayer activeMirrorFx; // 0x218
    [global::System.NonSerialized] public EffectPlayer activeZapFx; // 0x220
    [global::System.NonSerialized] public DesertStorm desertStorm; // 0x228
    public GameObject spawnedLuckTomeObject; // 0x230
    public GameObject spawnedShotgunObject; // 0x238
    public GameObject spawnedKatanaObject; // 0x240
    [global::System.NonSerialized] public Dictionary<GameObject, ItemProjectile> activeGhostProjectiles; // 0x248
    [global::System.NonSerialized] public bool hasSpawnedFirstEliteChest; // 0x250
    // RVA: 0x4FAB30 VA: 0x1804FAB30
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
        EffectManager effectManager1 = EffectManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (effectManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            EffectManager.Instance = this;
            Action<Pickup> action11 = Pickup.A_PickupTriggered;
            Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<Pickup> action13 = delegate1 as Action<Pickup>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action13;
                Action<Pickup> action14 = delegate1 as Action<Pickup>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
            Delegate delegate2 = Delegate.Combine(action31, action32);
            if (delegate2 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
            Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
            Delegate delegate3 = Delegate.Combine(action35, action36);
            if (delegate3 != null)
            {
                Action<PlayerHealth, float, bool> action37 = delegate3 as Action<PlayerHealth, float, bool>;
                if (action37 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Heal = action37;
                Action<PlayerHealth, float, bool> action38 = delegate3 as Action<PlayerHealth, float, bool>;
                if (action38 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Heal = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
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
            Action<Enemy, DamageContainer> action25 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
            Delegate delegate5 = Delegate.Combine(action25, action26);
            if (delegate5 != null)
            {
                Action<Enemy, DamageContainer> action27 = delegate5 as Action<Enemy, DamageContainer>;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action27;
                Action<Enemy, DamageContainer> action28 = delegate5 as Action<Enemy, DamageContainer>;
                if (action28 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action<EItem, bool> action29 = ItemInventory.A_ItemRemoved;
            Action<EItem, bool> action210 = new Action<EItem, bool>(this.OnItemRemoved);
            Delegate delegate6 = Delegate.Combine(action29, action210);
            if (delegate6 != null)
            {
                Action<EItem, bool> action211 = delegate6 as Action<EItem, bool>;
                if (action211 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemRemoved = action211;
                Action<EItem, bool> action212 = delegate6 as Action<EItem, bool>;
                if (action212 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemRemoved = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(this.OnItemAdded);
            Delegate delegate7 = Delegate.Combine(action15, action16);
            if (delegate7 != null)
            {
                Action<EItem> action17 = delegate7 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate7 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            Action action1 = MapGenerationController.A_GenerationComplete;
            Action action2 = new Action(this.OnMapGenerationComplete);
            Delegate delegate8 = Delegate.Combine(action1, action2);
            if (delegate8 != null)
            {
                Action action = delegate8 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MapGenerationController.A_GenerationComplete = action;
                Action action3 = delegate8 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MapGenerationController.A_GenerationComplete = null;
            }
            List<EffectStat> list11 = new List<EffectStat>();
            this.effectStatsQueue = list11;
            return;
        }
    }
    // RVA: 0x500C20 VA: 0x180500C20
    public void PlayerLandHard()
    {
        if (GameManager.Instance != null)
        {
            PlayerMovement playerMovement1 = PlayerMovement.Instance;
            GameObject gameObject1 = this.playerLandHard;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(playerMovement1 == null))
            {
                if (PlayerMovement.Instance == null)
                {
                    var obj5 = PlayerMovement.Instance;
                }
                else
                {
                    Vector3 vector31 = PlayerMovement.Instance.GetRbFeetPosition();
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    Quaternion quaternion1 = Quaternion.identity;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real4, y = real5, z = real1 }, quaternion1);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4FCDC0 VA: 0x1804FCDC0
    public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
    {
        Color color = shieldDamage ? new Color(0f, 1f, 1f, 1f) : new Color(1f, 0f, 0f, 1f);
        if (dc.element == EElement.Bleed) color = MyColorUtility.bleedColor;
        if (dc.damageEffect == EDamageEffect.Poison) color = MyColorUtility.poisonColor;

        Vector3 lookDir = -dc.direction;
        if (lookDir.sqrMagnitude < 1e-10f) lookDir = Vector3.forward;

        if (this.playerDamageFx == null)
        {
            this.playerDamageFx = UnityEngine.Object.Instantiate(this.playerDamage, GameManager.Instance.GetPlayer().transform.position, Quaternion.LookRotation(lookDir)).GetComponent<EffectPlayer>();
        }
        if (MyTime.time >= this.nextBloodTimeReady)
        {
            this.nextBloodTimeReady = MyTime.time + this.bloodCooldown;
            this.playerDamageFx.transform.position = MyPlayer.Instance.transform.position;
            this.playerDamageFx.transform.rotation = Quaternion.LookRotation(lookDir);
            this.playerDamageFx.Play();
        }
        if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_numbers != 1) return;
        this.PopupText("-" + ((int)dc.damage).ToString(), color, MyPlayer.Instance.transform.position + Vector3.up, 20);
    }
    // RVA: 0x4FC970 VA: 0x1804FC970
    public void NewDamageNumbers(DamageContainer dc, Enemy enemy)
    {
        if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_numbers == 0) return;
        float damage = dc.damage;
        Color color = dc.GetColor();
        DamageNumbers damageNumbers = PoolManager.Instance.GetDamageNumber();
        if (damageNumbers != null)
        {
            damageNumbers.SetDamage(damage, color, enemy.transform.position + Vector3.up, 24);
        }
        if (dc.damageEffect == EDamageEffect.Megacrit)
        {
            this.PopupText(this.megaCritText, MyColorUtility.critMegaColor, enemy.transform.position + Vector3.up * 2f, 20);
            return;
        }
        if (!dc.crit) return;
        this.PopupText(this.critText, new Color(1f, 0.921569f, 0.0156863f, 1f), enemy.transform.position + Vector3.up * 2f, 16);
    }
    // RVA: 0x500DB0 VA: 0x180500DB0
    public void PopupText(string text, Color color, Vector3 position, int textSize = 24)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 != null)
            {
                DamageNumbers damageNumbers1 = poolManager1.GetDamageNumber();
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (damageNumbers1 == null)
                {
                    return;
                }
                if (damageNumbers1 != null)
                {
                    var obj9 = position.x;
                    float real1 = position.z;
                    Color color1 = color;
                    float real2 = position.x;
                    float real3 = position.y;
                    float real4 = position.x;
                    float real5 = position.y;
                    damageNumbers1.SetDamage(text, color1, new Vector3 { x = real2, y = real3, z = real1 }, textSize);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x500EC0 VA: 0x180500EC0
    public void PopupText(float damage, Color color, Vector3 position, int textSize = 24)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 != null)
            {
                DamageNumbers damageNumbers1 = poolManager1.GetDamageNumber();
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (damageNumbers1 == null)
                {
                    return;
                }
                if (damageNumbers1 != null)
                {
                    var obj9 = position.x;
                    float real1 = position.z;
                    Color color1 = color;
                    float real2 = position.x;
                    float real3 = position.y;
                    float real4 = position.x;
                    float real5 = position.y;
                    damageNumbers1.SetDamage(damage, color1, new Vector3 { x = real2, y = real3, z = real1 }, textSize);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x500AB0 VA: 0x180500AB0
    public void PickupEffect()
    {
        GameObject go = PoolManager.Instance.pickupeffectPool.Get();
        if (go == null) return;
        MyPlayer player = GameManager.Instance.GetPlayer();
        go.SetActive(true);
        go.transform.position = player.transform.position;
    }
    // RVA: 0x4FC6E0 VA: 0x1804FC6E0
    public void GoldBurstEffect(Vector3 position)
    {
        GameObject go = PoolManager.Instance.goldBurstPool.Get();
        if (go == null) return;
        go.SetActive(true);
        go.transform.position = position;
    }
    // RVA: 0x4FE280 VA: 0x1804FE280
    public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
    {
        this.CheckChestSpawn(enemy);

        MyPlayer player = GameManager.Instance.GetPlayer();
        if (player.inventory.statusEffects.HasStatusEffect(EStatusEffect.Stonks))
        {
            GameObject burst = PoolManager.Instance.goldBurstPool.Get();
            if (burst != null)
            {
                burst.SetActive(true);
                burst.transform.position = enemy.transform.position;
            }
        }

        if (enemy.__field_enemyData.enemyName == EEnemy.GoldenSkeleton)
        {
            int chestPrice = MoneyUtility.GetChestPrice();
            UnityEngine.Object.Instantiate(this.goldSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
            MoneyUtility.SpawnMoney(chestPrice / 2, enemy.transform.position);
            return;
        }
        if (enemy.__field_enemyData.enemyName != EEnemy.XpSkeleton) return;

        int xp = MyPlayer.Instance.inventory.playerXp.xp;
        int nextTotal = XpUtility.XpToNextLevelTotal(xp);
        int count = Math.Min(nextTotal, 10);
        float perPickupFloat = nextTotal / (float)count;
        UnityEngine.Object.Instantiate(this.xpSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
        int perPickup = (int)Math.Ceiling((double)perPickupFloat);
        if (count <= 0) return;
        for (int i = 0; i < count; i++)
        {
            Pickup pickup = PickupManager.Instance.SpawnPickup(EPickup.Xp, enemy.transform.position + Vector3.up, perPickup, true, 0.25f);
            if (pickup != null)
            {
                pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
            }
        }
    }
    // RVA: 0x4FDCC0 VA: 0x1804FDCC0
    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        if (dc.damageEffect == EDamageEffect.Execute)
        {
            GameObject execute = PoolManager.Instance.executePool.Get();
            if (execute == null) return;
            execute.SetActive(true);
            execute.transform.position = enemy.transform.position + Vector3.up * 3f;
            return;
        }
        if (dc.damageEffect == EDamageEffect.Bloodmark)
        {
            GameObject bloodmark = PoolManager.Instance.bloodmarkPool.Get();
            if (bloodmark == null) return;
            bloodmark.SetActive(true);
            bloodmark.transform.position = enemy.GetCenterPosition();
            return;
        }
        UnityEngine.Pool.ObjectPool<GameObject> pool;
        if (dc.damageEffect == EDamageEffect.Megacrit)
        {
            pool = PoolManager.Instance.megaCritPool;
        }
        else
        {
            if (!dc.crit) return;
            pool = PoolManager.Instance.critEffectPool;
        }
        GameObject go = pool.Get();
        if (go == null) return;
        go.SetActive(true);
        go.transform.position = enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position);
        go.transform.position = go.transform.position + (enemy.transform.position - go.transform.position) * 0.5f;
    }
    // RVA: 0x4FC2D0 VA: 0x1804FC2D0
    public void ExploderEnemy(Enemy enemy)
    {
        EffectManager._ExploderDeath_d__71 obj5 = (global::EffectManager._ExploderDeath_d__71)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EffectManager._ExploderDeath_d__71));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.enemy = enemy;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)); return;
    }
    // RVA: 0x4FC240 VA: 0x1804FC240
    public IEnumerator ExploderDeath(Enemy enemy)
    {
        EffectManager._ExploderDeath_d__71 obj5 = (global::EffectManager._ExploderDeath_d__71)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EffectManager._ExploderDeath_d__71));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.enemy = enemy;
        return obj5;
    }
    // RVA: 0x4FE950 VA: 0x1804FE950
    public void OnHeal(PlayerHealth ph, float value, bool isShield)
    {
        if (isShield)
        {
            return;
        }
        int num1 = (value >= -2147483648f && value < 2147483648f ? unchecked((int)value) : int.MinValue);
        string text1 = num1.ToString();
        string text2 = string.Concat("+", text1);
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.x + Vector3.up.x;
                float real2 = vector31.y + Vector3.up.y;
                float real3 = vector31.z + Vector3.up.z;
                Color color1 = Color.green;
                float real4 = vector31.x + Vector3.up.x;
                float real5 = vector31.y + Vector3.up.y;
                float real6 = vector31.z + Vector3.up.z;
                this.PopupText(text2, color1, new Vector3 { x = real1, y = real2, z = real3 }, 18);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4FBE40 VA: 0x1804FBE40
    public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, string source, GameObject weaponHitEffect, bool useSfx)
    {
        this.attackHit = PoolManager.Instance.GetProjectileHit(source, weaponHitEffect);
        if (this.attackHit == null) return;
        this.attackHit.transform.position = hitPos;
        this.attackHit.transform.rotation = moveDir.sqrMagnitude < 1e-10f ? Quaternion.identity : Quaternion.LookRotation(-moveDir);
        this.attackHit.pool = PoolManager.Instance.projectileHitPools[source];
        this.attackHit.Play(hitEnemy, useSfx);
    }
    // RVA: 0x4FC150 VA: 0x1804FC150
    public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, EWeapon eWeapon, GameObject weaponHitEffect, bool useSfx)
    {
        this.EnemyHitEffect(hitPos, moveDir, hitEnemy, EffectManager.weaponNamesCache[eWeapon], weaponHitEffect, useSfx);
    }
    // RVA: 0x5019A0 VA: 0x1805019A0
    public void SpawnPickupOrb(EPickup ePickup, Vector3 position)
    {
        unsafe
        {
            GameObject gameObject1 = this.pickupOrbFx;
            Quaternion quaternion1 = Quaternion.identity;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            var obj9 = position.x;
            float real1 = position.z;
            float real2 = position.x;
            float real3 = position.y;
            float real4 = position.x;
            float real5 = position.y;
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real2, y = real3, z = real1 }, quaternion1);
            if (gameObject2 != null)
            {
                PickupOrb pickupOrb1 = gameObject2.GetComponent<PickupOrb>();
                if (pickupOrb1 != null)
                {
                    pickupOrb1.Set(ePickup);
                    RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                    if (PickupManager.Instance == null)
                    {
                        PickupManager pickupManager1 = PickupManager.Instance;
                    }
                    else
                    {
                        PickupManager.Instance.CountAdd(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x502260 VA: 0x180502260
    public CircleWarning WarningSphere(Vector3 position, float radius, float time, Action completeAction)
    {
        UnityEngine.Pool.ObjectPool<GameObject> pool = PoolManager.Instance.warningSpherePool;
        if (pool == null) return null;
        GameObject go = pool.Get();
        if (go == null) return null;
        go.SetActive(true);
        CircleWarning warning = go.GetComponent<CircleWarning>();
        if (warning != null)
        {
            warning.Set(radius, time, completeAction);
            go.transform.position = position;
            return warning;
        }
        return warning;
    }
    // RVA: 0x5023F0 VA: 0x1805023F0
    public bool WarningTube(Vector3 position, Vector3 dir, float radius, float distance, float time, Action completeAction)
    {
        UnityEngine.Pool.ObjectPool<GameObject> pool = PoolManager.Instance.warningTubePool;
        if (pool == null) return false;
        GameObject go = pool.Get();
        if (go == null) return false;
        go.SetActive(true);
        TubeWarning warning = go.GetComponent<TubeWarning>();
        if (warning != null)
        {
            warning.Set(radius, distance, time, completeAction);
            go.transform.position = position;
            go.transform.rotation = Quaternion.LookRotation(dir);
            return true;
        }
        return false;
    }
    // RVA: 0x4FB6A0 VA: 0x1804FB6A0
    public void CheckChestSpawn(Enemy enemy)
    {
        GameObject chest = null;
        if (enemy.IsBoss() && !MapController.isFinalBossStage) chest = this.openChestNormal;

        if (chest == null)
        {
            if (!this.hasSpawnedFirstEliteChest && enemy.IsElite() && !enemy.IsChallenge() && MapController.IsFirstStage())
            {
                this.hasSpawnedFirstEliteChest = true;
                chest = this.openChestNormal;
            }
        }

        if (chest == null)
        {
            float timeFactor = Mathf.Clamp01(Mathf.Clamp01((MyTime.time - this.lastChestAtTime) / 420f));
            float eliteMultiplier = enemy.IsElite() ? 2f : 1f;
            double chance = PlayerStats.GetStat(EStat.PowerupChance) * this.baseChestDropChance * (timeFactor + timeFactor + 0f) * eliteMultiplier;
            if (chance > MyRandom.random.NextDouble())
            {
                this.lastChestAtTime = MyTime.time;
                chest = this.openChestNormal;
            }
        }
        if (chest == null) return;

        Vector3 pos = enemy.GetHeadPosition() + Vector3.up * 2f;
        if (ChallengesTracker.HasChallengeModifier("no_items")) return;
        Vector3 groundPos = RaycastUtility.RayToGround(pos, 9999f);
        Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(MyPlayer.Instance.transform.position - pos));
        UnityEngine.Object.Instantiate(chest, groundPos, rotation);
    }
    // RVA: 0x501170 VA: 0x180501170
    public void SpawnChest(GameObject chestPrefab, Vector3 pos)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x - pos.x;
                    float real2 = vector31.y - pos.y;
                    float real3 = vector31.z - pos.z;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    float real6 = vector31.z;
                    vector31 = VectorExtensions.XZVector(new Vector3 { x = real1, y = real2, z = real3 });
                    real1 = vector31.x;
                    real3 = vector31.z;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    float real9 = vector31.z;
                    float real10 = vector31.x;
                    float real11 = vector31.y;
                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real7, y = real8, z = real9 });
                    float real12 = quaternion1.w;
                    float real13 = quaternion1.z;
                    float real14 = quaternion1.y;
                    float real15 = quaternion1.x;
                    float real16 = quaternion1.x;
                    float real17 = quaternion1.y;
                    float real18 = quaternion1.z;
                    float real19 = quaternion1.w;
                    RuntimeHelpers.RunClassConstructor(typeof(RaycastUtility).TypeHandle);
                    real1 = pos.x;
                    real3 = pos.z;
                    float real20 = pos.x;
                    float real21 = pos.y;
                    float real22 = pos.x;
                    float real23 = pos.y;
                    Vector3 vector32 = RaycastUtility.RayToGround(new Vector3 { x = real20, y = real21, z = real3 }, 9999.0f);
                    float real24 = vector32.z;
                    float real25 = vector32.y;
                    float real26 = vector32.x;
                    float real27 = vector32.x;
                    float real28 = vector32.y;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(chestPrefab, new Vector3 { x = real27, y = real28, z = real24 }, new Quaternion { x = real16, y = real17, z = real18, w = real19 });
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x500FD0 VA: 0x180500FD0
    public void SpawnChestForcePosition(GameObject chestPrefab, Vector3 pos)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x - pos.x;
                    float real2 = vector31.y - pos.y;
                    float real3 = vector31.z - pos.z;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    float real6 = vector31.z;
                    vector31 = VectorExtensions.XZVector(new Vector3 { x = real1, y = real2, z = real3 });
                    real1 = vector31.x;
                    real3 = vector31.z;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    float real9 = vector31.z;
                    float real10 = vector31.x;
                    float real11 = vector31.y;
                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real7, y = real8, z = real9 });
                    float real12 = quaternion1.w;
                    float real13 = quaternion1.z;
                    float real14 = quaternion1.y;
                    float real15 = quaternion1.x;
                    float real16 = quaternion1.x;
                    float real17 = quaternion1.y;
                    float real18 = quaternion1.z;
                    float real19 = quaternion1.w;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    real1 = pos.x;
                    real3 = pos.z;
                    float real20 = pos.x;
                    float real21 = pos.y;
                    float real22 = pos.x;
                    float real23 = pos.y;
                    GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(chestPrefab, new Vector3 { x = real20, y = real21, z = real3 }, new Quaternion { x = real16, y = real17, z = real18, w = real19 });
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4FC360 VA: 0x1804FC360
    public float GetChestDropChance(Enemy enemy)
    {
        float real1 = this.baseChestDropChance;
        float real2 = PlayerStats.GetStat(EStat.PowerupChance);
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = (MyTime.time - this.lastChestAtTime) / 420.0f;
        float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
        float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
        if (enemy == null)
        {
            throw new NullReferenceException();
        }
        float real6 = !(enemy.IsElite()) ? 1.0f : 2.0f;
        return real2 * real1 * (real5 + real5 + 0f) * real6;
    }
    // RVA: 0x4FC490 VA: 0x1804FC490
    public float GetChestDropTimeMultiplier()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = (MyTime.time - this.lastChestAtTime) / 420.0f;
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
    // RVA: 0x4FED60 VA: 0x1804FED60
    public void OnItemRemoved(EItem item, bool showEffect)
    {
        if (!(showEffect))
        {
            return;
        }
        GameObject gameObject1 = this.chestPickup;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    float real1 = vector31.y;
                    float real2 = vector31.x;
                    float real3 = vector31.z;
                }
                else
                {
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = vector31.z;
                    Transform transform2 = myPlayer2.transform;
                    if (transform2 != null)
                    {
                        vector31 = transform2.up;
                        float real7 = vector31.y;
                        float real8 = vector31.x;
                        float real9 = vector31.z;
                        float real10 = vector31.x * 1.5f + real5;
                        float real11 = vector31.y * 1.5f + real4;
                        float real12 = vector31.z * 1.5f + real6;
                        Quaternion quaternion1 = Quaternion.identity;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real10, y = real11, z = real12 }, quaternion1);
                        if (gameObject2 != null)
                        {
                            object obj24;
                            ChestItem chestItem1 = gameObject2.GetComponent<ChestItem>();
                            if (DataManager.Instance == null)
                            {
                                obj24 = DataManager.Instance;
                            }
                            else
                            {
                                Dictionary<EItem, ItemData> dictionary21 = DataManager.Instance.itemData;
                                if (dictionary21 == null)
                                {
                                    obj24 = DataManager.Instance;
                                }
                                else
                                {
                                    DataManager dataManager1 = DataManager.Instance;
                                    var obj27 = dictionary21[item];
                                    if (chestItem1 != null)
                                    {
                                        chestItem1.Set(obj27, -1);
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
    // RVA: 0x4FEAE0 VA: 0x1804FEAE0
    public void OnItemAdded(EItem item)
    {
        GameObject gameObject1 = this.chestPickup;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    float real1 = vector31.y;
                    float real2 = vector31.x;
                    float real3 = vector31.z;
                }
                else
                {
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = vector31.z;
                    Transform transform2 = myPlayer2.transform;
                    if (transform2 != null)
                    {
                        vector31 = transform2.up;
                        float real7 = vector31.y;
                        float real8 = vector31.x;
                        float real9 = vector31.z;
                        float real10 = vector31.x * 1.5f + real5;
                        float real11 = vector31.y * 1.5f + real4;
                        float real12 = vector31.z * 1.5f + real6;
                        Quaternion quaternion1 = Quaternion.identity;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real10, y = real11, z = real12 }, quaternion1);
                        if (gameObject2 != null)
                        {
                            object obj24;
                            ChestItem chestItem1 = gameObject2.GetComponent<ChestItem>();
                            if (DataManager.Instance == null)
                            {
                                obj24 = DataManager.Instance;
                            }
                            else
                            {
                                Dictionary<EItem, ItemData> dictionary21 = DataManager.Instance.itemData;
                                if (dictionary21 == null)
                                {
                                    obj24 = DataManager.Instance;
                                }
                                else
                                {
                                    DataManager dataManager1 = DataManager.Instance;
                                    var obj27 = dictionary21[item];
                                    if (chestItem1 != null)
                                    {
                                        chestItem1.Set(obj27, 1); return;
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
    // RVA: 0x4FB490 VA: 0x1804FB490
    public void BanishItem(UnlockableBase unlockable)
    {
        GameObject gameObject1 = this.banishFx;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    float real1 = vector31.y;
                    float real2 = vector31.x;
                    float real3 = vector31.z;
                }
                else
                {
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = vector31.z;
                    Transform transform2 = myPlayer2.transform;
                    if (transform2 != null)
                    {
                        vector31 = transform2.up;
                        float real7 = vector31.y;
                        float real8 = vector31.x;
                        float real9 = vector31.z;
                        float real10 = vector31.x * 1.5f + real5;
                        float real11 = vector31.y * 1.5f + real4;
                        float real12 = vector31.z * 1.5f + real6;
                        Quaternion quaternion1 = Quaternion.identity;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real10, y = real11, z = real12 }, quaternion1);
                        if (gameObject2 != null)
                        {
                            BanishItem banishItem1 = gameObject2.GetComponent<BanishItem>();
                            if (banishItem1 != null)
                            {
                                banishItem1.Set(unlockable); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x501AF0 VA: 0x180501AF0
    public void SpawnRockets(int num, float damage, float procCoefficient, string damageSource)
    {
        EffectManager._DoSpawnRockets_d__93 obj9 = (global::EffectManager._DoSpawnRockets_d__93)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EffectManager._DoSpawnRockets_d__93));
        obj9.damageSource = damageSource;
        obj9.damage = damage;
        obj9.procCoefficient = procCoefficient;
        obj9.__1__state = 0;
        obj9.num = num;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj9)); return;
    }
    // RVA: 0x4FBBF0 VA: 0x1804FBBF0
    public IEnumerator DoSpawnRockets(int num, float damage, float procCoefficient, string damageSource)
    {
        EffectManager._DoSpawnRockets_d__93 obj7 = (global::EffectManager._DoSpawnRockets_d__93)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EffectManager._DoSpawnRockets_d__93));
        obj7.damageSource = damageSource;
        obj7.damage = damage;
        obj7.procCoefficient = procCoefficient;
        obj7.__1__state = 0;
        obj7.num = num;
        return obj7;
    }
    // RVA: 0x4FC7F0 VA: 0x1804FC7F0
    public void MagnetEffect()
    {
        GameObject gameObject1 = this.magnetFx;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                Quaternion quaternion1 = Quaternion.identity;
                float real4 = vector31.x;
                float real5 = vector31.y;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real4, y = real5, z = real1 }, quaternion1);
                if (gameObject2 != null)
                {
                    Transform transform2 = gameObject2.transform;
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        Transform transform3 = myPlayer2.transform;
                        if (transform2 != null)
                        {
                            global::WebPort.Raw.SetParent(transform2, transform3); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4FBC80 VA: 0x1804FBC80
    public void ElectricalPlugEffect()
    {
        object obj11;
        EffectPlayer effectPlayer1 = this.electricPlugEffect;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (effectPlayer1 == null)
        {
            GameObject gameObject1 = this.electricPlugFx;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
                if (gameObject2 != null)
                {
                    EffectPlayer effectPlayer2 = gameObject2.GetComponent<EffectPlayer>();
                    this.electricPlugEffect = effectPlayer2;
                    if (this.electricPlugEffect == null)
                    {
                        obj11 = this.electricPlugEffect;
                    }
                    else
                    {
                        Transform transform2 = this.electricPlugEffect.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector31 = Vector3.zero;
                            float real1 = vector31.z;
                            float real2 = Vector3.zero.x;
                            float real3 = Vector3.zero.y;
                            Vector3 vector32 = Vector3.zero;
                            transform2.localPosition = new Vector3 { x = real2, y = real3, z = real1 };
                            return;
                        }
                    }
                }
            }
        }
        else if (this.electricPlugEffect == null)
        {
            obj11 = this.electricPlugEffect;
        }
        else
        {
            this.electricPlugEffect.Play(); return;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x501720 VA: 0x180501720
    public void SpawnMirrorFx(Vector3 pos, Vector3 dir, float size)
    {
        unsafe
        {
            float real1;
            float real2;
            object obj11;
            float real27;
            float real28;
            float real29;
            float real30;
            EffectPlayer effectPlayer1 = this.activeMirrorFx;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (effectPlayer1 == null)
            {
                real1 = dir.x;
                real2 = dir.z;
                GameObject gameObject1 = this.mirrorFx;
                float real3 = dir.x;
                float real4 = dir.y;
                float real5 = dir.x;
                float real6 = dir.y;
                Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real3, y = real4, z = real2 });
                float real7 = quaternion1.w;
                float real8 = quaternion1.z;
                float real9 = quaternion1.y;
                float real10 = quaternion1.x;
                float real11 = quaternion1.x;
                float real12 = quaternion1.y;
                float real13 = quaternion1.z;
                float real14 = quaternion1.w;
                real1 = pos.x;
                real2 = pos.z;
                float real15 = pos.x;
                float real16 = pos.y;
                float real17 = pos.x;
                float real18 = pos.y;
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real15, y = real16, z = real2 }, new Quaternion { x = real11, y = real12, z = real13, w = real14 });
                if (gameObject2 != null)
                {
                    EffectPlayer effectPlayer2 = gameObject2.GetComponent<EffectPlayer>();
                    this.activeMirrorFx = effectPlayer2;
                    if (this.activeMirrorFx == null)
                    {
                        obj11 = this.activeMirrorFx;
                    }
                    else
                    {
                        Transform transform1 = this.activeMirrorFx.transform;
                        if (transform1 != null)
                        {
                            real2 = pos.z;
                            real1 = pos.x;
                            float real19 = pos.x;
                            float real20 = pos.y;
                            float real21 = pos.x;
                            float real22 = pos.y;
                            transform1.position = new Vector3 { x = real19, y = real20, z = real2 };
                            if (this.activeMirrorFx == null)
                            {
                                obj11 = this.activeMirrorFx;
                            }
                            else
                            {
                                Transform transform2 = this.activeMirrorFx.transform;
                                real2 = dir.z;
                                real1 = dir.x;
                                float real23 = dir.x;
                                float real24 = dir.y;
                                float real25 = dir.x;
                                float real26 = dir.y;
                                Quaternion quaternion2 = Quaternion.LookRotation(new Vector3 { x = real23, y = real24, z = real2 });
                                if (transform2 == null)
                                {
                                    real27 = quaternion2.w;
                                    real28 = quaternion2.z;
                                    real29 = quaternion2.y;
                                    real30 = quaternion2.x;
                                }
                                else
                                {
                                    float real31 = quaternion2.x;
                                    float real32 = quaternion2.y;
                                    float real33 = quaternion2.z;
                                    float real34 = quaternion2.w;
                                    float real35 = quaternion2.x;
                                    float real36 = quaternion2.y;
                                    float real37 = quaternion2.z;
                                    float real38 = quaternion2.w;
                                    transform2.rotation = new Quaternion { x = real31, y = real32, z = real33, w = real34 };
                                    if (this.activeMirrorFx == null)
                                    {
                                        obj11 = this.activeMirrorFx;
                                    }
                                    else
                                    {
                                        Transform transform3 = this.activeMirrorFx.transform;
                                        float real39 = (size * Vector3.one).x;
                                        float real40 = size * Vector3.one.y;
                                        float real41 = size * Vector3.one.z;
                                        if (transform3 != null)
                                        {
                                            real1 = real39;
                                            real2 = real41;
                                            float real43 = size * Vector3.one.z;
                                            transform3.localScale = new Vector3 { x = real39, y = real40, z = real41 };
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else if (this.activeMirrorFx == null)
            {
                obj11 = this.activeMirrorFx;
            }
            else
            {
                this.activeMirrorFx.Play();
                if (this.activeMirrorFx == null)
                {
                    obj11 = this.activeMirrorFx;
                }
                else
                {
                    Transform transform4 = this.activeMirrorFx.transform;
                    if (transform4 != null)
                    {
                        real2 = pos.z;
                        real1 = pos.x;
                        float real44 = pos.x;
                        float real45 = pos.y;
                        float real46 = pos.x;
                        float real47 = pos.y;
                        transform4.position = new Vector3 { x = real44, y = real45, z = real2 };
                        if (this.activeMirrorFx == null)
                        {
                            obj11 = this.activeMirrorFx;
                        }
                        else
                        {
                            Transform transform5 = this.activeMirrorFx.transform;
                            real2 = dir.z;
                            real1 = dir.x;
                            float real48 = dir.x;
                            float real49 = dir.y;
                            float real50 = dir.x;
                            float real51 = dir.y;
                            Quaternion quaternion3 = Quaternion.LookRotation(new Vector3 { x = real48, y = real49, z = real2 });
                            if (transform5 == null)
                            {
                                real27 = quaternion3.w;
                                real28 = quaternion3.z;
                                real29 = quaternion3.y;
                                real30 = quaternion3.x;
                            }
                            else
                            {
                                float real52 = quaternion3.x;
                                float real53 = quaternion3.y;
                                float real54 = quaternion3.z;
                                float real55 = quaternion3.w;
                                float real56 = quaternion3.x;
                                float real57 = quaternion3.y;
                                float real58 = quaternion3.z;
                                float real59 = quaternion3.w;
                                transform5.rotation = new Quaternion { x = real52, y = real53, z = real54, w = real55 };
                                if (this.activeMirrorFx == null)
                                {
                                    obj11 = this.activeMirrorFx;
                                }
                                else
                                {
                                    Transform transform6 = this.activeMirrorFx.transform;
                                    float real60 = (size * Vector3.one).x;
                                    float real61 = size * Vector3.one.y;
                                    float real62 = size * Vector3.one.z;
                                    if (transform6 != null)
                                    {
                                        float real63 = size * Vector3.one.z;
                                        transform6.localScale = new Vector3 { x = real60, y = real61, z = real62 };
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x5025D0 VA: 0x1805025D0
    public void ZapEffect(Vector3 pos)
    {
        if (this.activeZapFx == null)
        {
            GameObject go = UnityEngine.Object.Instantiate(this.zapEffect, pos, Quaternion.identity);
            if (go != null) this.activeZapFx = go.GetComponent<EffectPlayer>();
        }
        else
        {
            this.activeZapFx.Play();
        }
        if (this.activeZapFx != null) this.activeZapFx.transform.position = pos;
    }
    // RVA: 0x4FC540 VA: 0x1804FC540
    public DesertStorm GetDesertStorm()
    {
        DesertStorm desertStorm1 = this.desertStorm;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(desertStorm1 == null))
        {
            return this.desertStorm;
        }
        GameObject gameObject1 = this.desertStormFx;
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(false);
        DesertStorm desertStorm2 = gameObject2.GetComponent<DesertStorm>();
        this.desertStorm = desertStorm2;
        return this.desertStorm;
    }
    // RVA: 0x501BA0 VA: 0x180501BA0
    public void SpawnTornadoes(int amount)
    {
        if (!(amount <= 0))
        {
            int num1 = 0;
            do
            {
                GameObject gameObject1 = this.tornado;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
                if (!(num1 + 1 < amount))
                {
                    break;
                }
                num1 += 1;
            }
            while (true);
        }
    }
    // RVA: 0x501C40 VA: 0x180501C40
    public void SpawnTumbleWeeds(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject go = PoolManager.Instance.tumbleweedPool.Get();
            if (go != null) go.SetActive(true);
        }
    }
    // RVA: 0x502020 VA: 0x180502020
    public void TrySpawnLuckQuest(Vector3 pos)
    {
        unsafe
        {
            GameObject gameObject1 = this.spawnedLuckTomeObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 != null)
            {
                return;
            }
            if (this.luckTomeQuest == null)
            {
                GameObject gameObject2 = this.luckTomeQuest;
            }
            else
            {
                GameObject gameObject3 = this.luckTomeQuest;
                Transform transform1 = this.luckTomeQuest.transform;
                if (transform1 != null)
                {
                    Quaternion quaternion1 = transform1.rotation;
                    float real1 = quaternion1.w;
                    float real2 = quaternion1.z;
                    float real3 = quaternion1.y;
                    float real4 = quaternion1.x;
                    float real5 = quaternion1.x;
                    float real6 = quaternion1.y;
                    float real7 = quaternion1.z;
                    float real8 = quaternion1.w;
                    var obj12 = pos.x;
                    float real9 = pos.z;
                    float real10 = pos.x;
                    float real11 = pos.y;
                    float real12 = pos.x;
                    float real13 = pos.y;
                    GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, new Vector3 { x = real10, y = real11, z = real9 }, new Quaternion { x = real5, y = real6, z = real7, w = real8 });
                    this.spawnedLuckTomeObject = gameObject4;
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x502140 VA: 0x180502140
    public void TrySpawnShotgunQuest(Vector3 pos)
    {
        unsafe
        {
            GameObject gameObject1 = this.spawnedShotgunObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 != null)
            {
                return;
            }
            if (this.shotgunQuest == null)
            {
                GameObject gameObject2 = this.shotgunQuest;
            }
            else
            {
                GameObject gameObject3 = this.shotgunQuest;
                Transform transform1 = this.shotgunQuest.transform;
                if (transform1 != null)
                {
                    Quaternion quaternion1 = transform1.rotation;
                    float real1 = quaternion1.w;
                    float real2 = quaternion1.z;
                    float real3 = quaternion1.y;
                    float real4 = quaternion1.x;
                    float real5 = quaternion1.x;
                    float real6 = quaternion1.y;
                    float real7 = quaternion1.z;
                    float real8 = quaternion1.w;
                    var obj12 = pos.x;
                    float real9 = pos.z;
                    float real10 = pos.x;
                    float real11 = pos.y;
                    float real12 = pos.x;
                    float real13 = pos.y;
                    GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, new Vector3 { x = real10, y = real11, z = real9 }, new Quaternion { x = real5, y = real6, z = real7, w = real8 });
                    this.spawnedShotgunObject = gameObject4;
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x501F00 VA: 0x180501F00
    public void TrySpawnKatanaQuest(Vector3 pos)
    {
        unsafe
        {
            GameObject gameObject1 = this.spawnedKatanaObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 != null)
            {
                return;
            }
            if (this.katanaQuest == null)
            {
                GameObject gameObject2 = this.katanaQuest;
            }
            else
            {
                GameObject gameObject3 = this.katanaQuest;
                Transform transform1 = this.katanaQuest.transform;
                if (transform1 != null)
                {
                    Quaternion quaternion1 = transform1.rotation;
                    float real1 = quaternion1.w;
                    float real2 = quaternion1.z;
                    float real3 = quaternion1.y;
                    float real4 = quaternion1.x;
                    float real5 = quaternion1.x;
                    float real6 = quaternion1.y;
                    float real7 = quaternion1.z;
                    float real8 = quaternion1.w;
                    var obj12 = pos.x;
                    float real9 = pos.z;
                    float real10 = pos.x;
                    float real11 = pos.y;
                    float real12 = pos.x;
                    float real13 = pos.y;
                    GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, new Vector3 { x = real10, y = real11, z = real9 }, new Quaternion { x = real5, y = real6, z = real7, w = real8 });
                    this.spawnedKatanaObject = gameObject4;
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x501E00 VA: 0x180501E00
    public void TakeItem(UnlockableBase data, Transform target, Vector3 targetOffset, float hoverTime = 1.0f, float moveTime = 1.0f, float scale = 1.0f)
    {
        unsafe
        {
            GameObject gameObject1 = this.stealItemWui;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            if (gameObject2 != null)
            {
                StealWeaponWui stealWeaponWui1 = gameObject2.GetComponent<StealWeaponWui>();
                if (stealWeaponWui1 != null)
                {
                    var obj4 = targetOffset.x;
                    float real2 = targetOffset.z;
                    float real5 = targetOffset.x;
                    float real6 = targetOffset.y;
                    float real7 = targetOffset.x;
                    float real8 = targetOffset.y;
                    stealWeaponWui1.Set(data, target, new Vector3 { x = real5, y = real6, z = real2 }, hoverTime, moveTime, scale, false);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4FC630 VA: 0x1804FC630
    public void GiveItem(UnlockableBase data)
    {
        GameObject gameObject1 = this.giveItemWui;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
        if (gameObject2 != null)
        {
            ReturnWeaponWui returnWeaponWui1 = gameObject2.GetComponent<ReturnWeaponWui>();
            if (returnWeaponWui1 != null)
            {
                returnWeaponWui1.Set(data); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4FEFF0 VA: 0x1804FEFF0
    public void OnMapGenerationComplete()
    {
        if (!MyAchievements.IsAchievementDone("a_monke") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 keyPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 0.5f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 keyNormal, 100, false, false, false, 44f, 0f);
            Vector3 cagePos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 4f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 cageNormal, 100, false, false, false, 1f, 0f);
            UnityEngine.Object.Instantiate(this.monkeCageKey, keyPos + Vector3.up * 2f, this.monkeCageKey.transform.rotation);
            GameObject cage = UnityEngine.Object.Instantiate(this.monkeCage, cagePos, this.monkeCage.transform.rotation);
            cage.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
            Vector3 toCenter = new Vector3(MapInfo.mapCenter.x - cagePos.x, 0f, MapInfo.mapCenter.z - cagePos.z);
            cage.transform.rotation = Quaternion.LookRotation(toCenter.normalized, Vector3.up) * WebPort.Raw.FromEulerRad(new Vector3(-Mathf.PI / 2f, 0f, 0f));
        }

        if (MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 bushPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 bushNormal, 100, false, false, false, 1f, 0f);
            GameObject bush = UnityEngine.Object.Instantiate(this.bushQuest, bushPos, this.bushQuest.transform.rotation);
            bush.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
        }

        if (MapController.__field_currentMap.eMap == EMap.Desert)
        {
            Vector3 banditPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 banditNormal, 100, false, false, false, 15f, 0f);
            GameObject bandit = UnityEngine.Object.Instantiate(this.banditQuest, banditPos, this.banditQuest.transform.rotation);
            bandit.transform.rotation = Quaternion.LookRotation(banditNormal, Vector3.up);
        }

        if (!MyAchievements.IsAchievementDone("a_boombox") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            int boomboxTarget = MyAchievements.GetAchievementTargetValue("a_boombox");
            for (int i = 0; i < boomboxTarget; i++)
            {
                Vector3 boomboxPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 boomboxNormal, 100, false, false, false, 40f, 0f);
                GameObject boombox = UnityEngine.Object.Instantiate(this.boomboxQuest, boomboxPos, this.boomboxQuest.transform.rotation);
                if (boombox == null) break;
                boombox.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
            }
        }

        if (CharacterMenu.selectedCharacter == ECharacter.Calcium && MapController.__field_currentMap.eMap == EMap.Desert && MapController.runConfig.mapTierIndex >= 1)
        {
            List<GameObject> graves = new List<GameObject>();
            for (int i = 0; i < this.desertGraves.Length; i++)
            {
                Vector3 gravePos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 graveNormal, 200, true, false, false, 40f, 0f);
                GameObject grave = UnityEngine.Object.Instantiate(this.desertGraves[i], gravePos, this.desertGraves[i].transform.rotation);
                grave.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
                graves.Add(grave);
                if (i != 0) grave.SetActive(false);
            }
            for (int j = 0; j < graves.Count; j++)
            {
                if (j >= this.desertGraves.Length - 1) continue;
                InteractableDesertGrave grave = graves[j].GetComponent<InteractableDesertGrave>();
                ShrineSpawnAnimation nextShrine = graves[j + 1].GetComponent<ShrineSpawnAnimation>();
                grave.nextShrine = nextShrine;
            }
        }

        if (!MyAchievements.IsAchievementDone("a_santaHat") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 presentPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 presentNormal, 100, false, false, false, 15f, 0f);
            GameObject present = UnityEngine.Object.Instantiate(this.presentQuest, presentPos, this.banditQuest.transform.rotation);
            present.transform.rotation = Quaternion.LookRotation(presentNormal, Vector3.up);
        }

        if (MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 frogPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 frogNormal, 100, false, false, false, 1f, 0f);
            GameObject frog = MapController.index == 0 ? this.frogQuest1 : MapController.index == 1 ? this.frogQuest2 : MapController.index == 2 ? this.frogQuest3 : null;
            if (frog != null)
            {
                UnityEngine.Object.Instantiate(frog, frogPos, frog.transform.rotation);
            }
        }
    }
    // RVA: 0x501370 VA: 0x180501370
    public void SpawnGhostProjectile(float damage, float duration, string damageSource)
    {
        GameObject go = PoolManager.Instance.ghostPool.Get();
        if (go == null)
        {
            int count = this.activeGhostProjectiles.Count;
            if (count <= 0) return;
            int index = MyRandom.random.Next(0, count);
            ItemProjectile existing = Enumerable.ElementAt(this.activeGhostProjectiles, index).Value;
            existing.AddDamage(damage);
            return;
        }
        if (!this.activeGhostProjectiles.ContainsKey(go))
        {
            this.activeGhostProjectiles[go] = go.GetComponent<ItemProjectile>();
        }
        go.SetActive(true);
        ItemProjectile projectile = this.activeGhostProjectiles[go];
        projectile.Set(MyPlayer.Instance.transform.position, damage, 1f, damageSource, PoolManager.Instance.ghostPool, 0, 1, duration, 30f);
    }
    // RVA: 0x4FAA80 VA: 0x1804FAA80
    public void AttachEnemyHpBar(Enemy enemy)
    {
        GameObject gameObject1 = this.enemyHpBar;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
        if (gameObject2 != null)
        {
            EnemyHpBar enemyHpBar1 = gameObject2.GetComponent<EnemyHpBar>();
            if (enemyHpBar1 != null)
            {
                enemyHpBar1.enemy = enemy;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4FD420 VA: 0x1804FD420
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
        EffectManager effectManager1 = EffectManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (effectManager1 != this)
        {
            return;
        }
        Action<Pickup> action11 = Pickup.A_PickupTriggered;
        Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Pickup> action13 = delegate1 as Action<Pickup>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Pickup.A_PickupTriggered = action13;
            Action<Pickup> action14 = delegate1 as Action<Pickup>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Pickup.A_PickupTriggered = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
        Delegate delegate2 = Delegate.Remove(action31, action32);
        if (delegate2 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate3 = Delegate.Remove(action35, action36);
        if (delegate3 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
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
        Action<Enemy, DamageContainer> action25 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
        Delegate delegate5 = Delegate.Remove(action25, action26);
        if (delegate5 != null)
        {
            Action<Enemy, DamageContainer> action27 = delegate5 as Action<Enemy, DamageContainer>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action27;
            Action<Enemy, DamageContainer> action28 = delegate5 as Action<Enemy, DamageContainer>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
        Action<EItem, bool> action29 = ItemInventory.A_ItemRemoved;
        Action<EItem, bool> action210 = new Action<EItem, bool>(this.OnItemRemoved);
        Delegate delegate6 = Delegate.Remove(action29, action210);
        if (delegate6 != null)
        {
            Action<EItem, bool> action211 = delegate6 as Action<EItem, bool>;
            if (action211 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemRemoved = action211;
            Action<EItem, bool> action212 = delegate6 as Action<EItem, bool>;
            if (action212 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemRemoved = null;
        }
        Action<EItem> action15 = ItemInventory.A_ItemAdded;
        Action<EItem> action16 = new Action<EItem>(this.OnItemAdded);
        Delegate delegate7 = Delegate.Remove(action15, action16);
        if (delegate7 != null)
        {
            Action<EItem> action17 = delegate7 as Action<EItem>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemAdded = action17;
            Action<EItem> action18 = delegate7 as Action<EItem>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemAdded = null;
        }
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnMapGenerationComplete);
        Delegate delegate8 = Delegate.Remove(action1, action2);
        if (delegate8 != null)
        {
            Action action = delegate8 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate8 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
    }
    // RVA: 0x500870 VA: 0x180500870
    public void OnPickup(Pickup pickup)
    {
        if (pickup != null)
        {
            goto L_180500a83;
        }
        L_180500a82:
        throw new NullReferenceException();
        L_180500a83:
        int num1 = unchecked((int)(pickup.ePickup)) - 2;
        if (!(unchecked((uint)(num1)) > 7))
        {
            goto L_180500a85;
        }
        L_180500986:
        return;
        L_180500a85:
        switch (unchecked((long)(int)(num1)))
        {
            case 0:
            {
                goto L_1805008f3;
            }
            case 1:
            {
                goto L_1805009a0;
            }
            case 2:
            {
                goto L_180500986;
            }
            case 3:
            {
                goto L_1805009a9;
            }
            case 4:
            {
                goto L_1805009af;
            }
            case 5:
            {
                goto L_1805009b5;
            }
            case 6:
            {
                goto L_180500a70;
            }
            case 7:
            default:
            {
                goto L_180500a79;
            }
        }
        L_1805008f3:
        GameObject gameObject1 = this.healthPickup;
        L_1805008f7:
        Transform transform1 = pickup.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        Quaternion quaternion1 = Quaternion.identity;
        float real4 = vector31.x;
        float real5 = vector31.y;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real4, y = real5, z = real1 }, quaternion1);
        return;
        L_1805009a0:
        gameObject1 = this.nukePickup;
        goto L_1805008f7;
        L_1805009a9:
        GameObject gameObject3 = this.shieldPickup;
        L_1805009b9:
        Transform transform2 = pickup.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector32 = transform2.position;
        float real7 = vector32.z;
        float real8 = vector32.y;
        float real9 = vector32.x;
        Quaternion quaternion2 = Quaternion.identity;
        float real10 = vector32.x;
        float real11 = vector32.y;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, new Vector3 { x = real10, y = real11, z = real7 }, quaternion2);
        if (gameObject4 == null)
        {
            throw new NullReferenceException();
        }
        StatusEffectPickup statusEffectPickup1 = gameObject4.GetComponent<StatusEffectPickup>();
        if (statusEffectPickup1 == null)
        {
            throw new NullReferenceException();
        }
        statusEffectPickup1.Set();
        return;
        L_1805009af:
        gameObject3 = this.ragePickup;
        goto L_1805009b9;
        L_1805009b5:
        gameObject3 = this.hastePickup;
        goto L_1805009b9;
        L_180500a70:
        gameObject1 = this.stonksPickup;
        goto L_1805008f7;
        L_180500a79:
        gameObject1 = this.magnetPickup;
        goto L_1805008f7;
    }
    // RVA: 0x502920 VA: 0x180502920
    public EffectManager() : base()
    {
        this.bloodCooldown = 0.1f;
        this.critText = "CRIT!";
        this.megaCritText = "MEGACRIT!";
        HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
        this.currentlyExplodingEnemy = hashSet11;
        this.baseChestDropChance = 0.0005f;
        Dictionary<GameObject, ItemProjectile> dictionary21 = new Dictionary<GameObject, ItemProjectile>();
        this.activeGhostProjectiles = dictionary21;
        {} return;
    }
    // RVA: 0x502770 VA: 0x180502770
    static EffectManager()
    {
        EffectManager.weaponNamesCache = Enum.GetValues(typeof(EWeapon)).Cast<EWeapon>().ToDictionary(w => w, w => w.ToString());
    }

    [Serializable]
    public sealed partial class __c
    {
        public static EffectManager.__c __9; // static @0x0
        // RVA: 0x5140A0 VA: 0x1805140A0
        static __c()
        {
            EffectManager.__c obj1 = new EffectManager.__c();
            EffectManager.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x513F30 VA: 0x180513F30
        EWeapon __cctor_b__121_0(EWeapon w)
        {
            return w;
        }
        // RVA: 0x513F40 VA: 0x180513F40
        string __cctor_b__121_1(EWeapon w)
        {
            Type type1 = typeof(EWeapon);
            string text1 = (w).ToString();
            return text1;
        }
    }

    // iterator state machine for DoSpawnRockets (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoSpawnRockets_d__93 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public float damage; // 0x20
        public float procCoefficient; // 0x24
        public string damageSource; // 0x28
        public int num; // 0x30
        public int _i_5__2; // 0x34
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoSpawnRockets_d__93(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x511670 VA: 0x180511670 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this._i_5__2 = 0;
                int num2 = this.num;
                this.__1__state = -1;
                if (this._i_5__2 >= num2) return false;
            }
            else if (num1 == 1)
            {
                this.__1__state = -1;
            }
            else
            {
                if (num1 != 2) return false;
                this._i_5__2 = this._i_5__2 + 1;
                int num4 = this.num;
                this.__1__state = -1;
                if (this._i_5__2 >= num4) return false;
            }

            if (!MyTime.paused)
            {
                GameObject go = PoolManager.Instance.rocketPool.Get();
                if (go != null)
                {
                    Rocket rocket = go.GetComponent<Rocket>();
                    MyPlayer player = MyPlayer.Instance;
                    if (player != null && player.transform != null)
                    {
                        Vector3 pos = player.transform.position + Vector3.up * 2f;
                        if (rocket != null)
                        {
                            rocket.Set(pos, this.damage, this.procCoefficient, null, true, this.damageSource);
                            this.__2__current = new WaitForSeconds((float)MyRandom.random.NextDouble() * 0.07f + 0.07f);
                            this.__1__state = 2;
                            return true;
                        }
                    }
                }
            }
            this.__2__current = null;
            this.__1__state = 1;
            return true;
        }
        // RVA: 0x5119C0 VA: 0x1805119C0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for ExploderDeath (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ExploderDeath_d__71 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public EffectManager __4__this; // 0x20
        public Enemy enemy; // 0x28
        public float _explosionRadius_5__2; // 0x30
        public float _inflationTime_5__3; // 0x34
        public float _timer_5__4; // 0x38
        public float _rotationSpeed_5__5; // 0x3c
        public Vector3 _defaultScale_5__6; // 0x40
        public Vector3 _desiredScale_5__7; // 0x4c
        public float _rotationTimer_5__8; // 0x58
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _ExploderDeath_d__71(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x511A00 VA: 0x180511A00 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this.__1__state = -1;
                this.__4__this.currentlyExplodingEnemy.Add(this.enemy);
                this.enemy.MakeWhite();
                UnityEngine.Object.Instantiate(this.__4__this.americanExplosionEffectStart, this.enemy.GetFeetPosition(), Quaternion.identity);
                this._explosionRadius_5__2 = 8f;
                this._inflationTime_5__3 = 0.75f;
                this._timer_5__4 = default;
                this._rotationSpeed_5__5 = 400f;
                this._rotationSpeed_5__5 = (UnityEngine.Random.Range(0, 2) != 0 ? -1f : 1f) * 400f;

                GameObject warning = PoolManager.Instance.warningSpherePool.Get();
                if (warning != null)
                {
                    warning.SetActive(true);
                    warning.GetComponent<CircleWarning>().Set(this._explosionRadius_5__2, this._inflationTime_5__3, null);
                    warning.transform.position = this.enemy.GetFeetPosition();
                }

                this._defaultScale_5__6 = this.enemy.transform.localScale;
                this._rotationTimer_5__8 = 0f;
                this._desiredScale_5__7 = this._defaultScale_5__6 * 1.5f;
                return this.FxHC_Step();
            }
            if (num1 == 1)
            {
                this.__1__state = -1;
                return this.FxHC_Advance();
            }
            if (num1 != 2) return false;
            this.__1__state = -1;
            if (this._timer_5__4 >= 1f) return this.FxHC_Explode();
            return this.FxHC_Step();
        }
        // RVA: 0x5121B0 VA: 0x1805121B0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
