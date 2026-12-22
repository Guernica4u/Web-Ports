using System.Linq;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Utility;
using TMPro;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5512

using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Objects.Pooling
{

    public partial class PoolManager : MonoBehaviour
    {
        public Transform damageNumbersParent; // 0x20
        public static int maxCritPrefabs; // static @0x0
        [global::System.NonSerialized] public int maxBonkPrefabs; // 0x28
        [global::System.NonSerialized] public int maxBulletHitPrefabs; // 0x2c
        [global::System.NonSerialized] public int maxHitNumbers; // 0x30
        [global::System.NonSerialized] public int maxLightningStrikes; // 0x34
        [global::System.NonSerialized] public int maxFirefields; // 0x38
        public const int rocketPoolSize = 200;
        [global::System.NonSerialized] public int orbPoolSize; // 0x3c
        [global::System.NonSerialized] public int explosionPoolSize; // 0x40
        public static int maxSilver; // static @0x4
        public static int cursedHitsPoolSize; // static @0x8
        public static int charmPoolSize; // static @0xc
        public static int eatPoolSize; // static @0x10
        public static PoolManager Instance; // static @0x18
        [global::System.NonSerialized] public int maxWarningSpheres; // 0x44
        public GameObject xpPrefab; // 0x48
        public GameObject goldPrefab; // 0x50
        public GameObject silverPrefab; // 0x58
        public GameObject enemyPrefab; // 0x60
        public GameObject enemySpawnFxPrefab; // 0x68
        public GameObject damageNumbersPrefab; // 0x70
        public GameObject pickupEffectPrefab; // 0x78
        public GameObject goldBurstPrefab; // 0x80
        public GameObject critEffectPrefab; // 0x88
        public GameObject lightningStrikePrefab; // 0x90
        public GameObject footstepPrefab; // 0x98
        public GameObject enemyStatusSymbolsPrefab; // 0xa0
        public ObjectPool<GameObject> xpPool; // 0xa8
        public ObjectPool<GameObject> goldPool; // 0xb0
        public ObjectPool<GameObject> silverPool; // 0xb8
        public ObjectPool<GameObject> enemyPool; // 0xc0
        public ObjectPool<GameObject> enemySpawnFxPool; // 0xc8
        public ObjectPool<GameObject> damageNumbersPool; // 0xd0
        public ObjectPool<GameObject> pickupeffectPool; // 0xd8
        public ObjectPool<GameObject> goldBurstPool; // 0xe0
        public ObjectPool<GameObject> critEffectPool; // 0xe8
        public ObjectPool<GameObject> lightningStrikePool; // 0xf0
        public ObjectPool<GameObject> footstepPool; // 0xf8
        public ObjectPool<GameObject> enemyStatusSymbolsPool; // 0x100
        public ObjectPool<GameObject> powerupPool; // 0x108
        public ObjectPool<GameObject> warningTubePool; // 0x110
        public ObjectPool<GameObject> warningSpherePool; // 0x118
        public ObjectPool<GameObject> bullseyePool; // 0x120
        public ObjectPool<GameObject> poisonPool; // 0x128
        public GameObject defaultHitPrefab; // 0x130
        public GameObject powerupPrefab; // 0x138
        public GameObject warningTube; // 0x140
        public GameObject warningSphere; // 0x148
        public GameObject bullseye; // 0x150
        public GameObject poisonCloud; // 0x158
        public Dictionary<EWeapon, ObjectPool<GameObject>> weaponAttackPools; // 0x160
        public Dictionary<EWeapon, ObjectPool<GameObject>> projectilePools; // 0x168
        public Dictionary<string, ObjectPool<GameObject>> projectileDonePools; // 0x170
        public Dictionary<string, ObjectPool<GameObject>> projectileHitPools; // 0x178
        public Dictionary<string, ObjectPool<GameObject>> enemyAttacksPools; // 0x180
        public Dictionary<EEnemyAttack, ObjectPool<GameObject>> enemyAttacksFxPools; // 0x188
        [global::System.NonSerialized] public int itemFxPoolSizes; // 0x190
        public ObjectPool<GameObject> grandmaTonicPool; // 0x198
        public ObjectPool<GameObject> megaCritPool; // 0x1a0
        public ObjectPool<GameObject> executePool; // 0x1a8
        public ObjectPool<GameObject> spicyMeatballPool; // 0x1b0
        public ObjectPool<GameObject> chainLightningPool; // 0x1b8
        public ObjectPool<GameObject> freezeFxPool; // 0x1c0
        public ObjectPool<GameObject> firefieldPool; // 0x1c8
        public ObjectPool<GameObject> rocketPool; // 0x1d0
        public ObjectPool<GameObject> explosionPool; // 0x1d8
        public ObjectPool<GameObject> bonkPool; // 0x1e0
        public ObjectPool<GameObject> bulletHitPool; // 0x1e8
        public ObjectPool<GameObject> cursedHitPool; // 0x1f0
        public ObjectPool<GameObject> orbPool; // 0x1f8
        public ObjectPool<GameObject> ghostPool; // 0x200
        public ObjectPool<GameObject> angrySoulPool; // 0x208
        public ObjectPool<GameObject> charmPool; // 0x210
        public ObjectPool<GameObject> borgorPool; // 0x218
        public ObjectPool<GameObject> eatPool; // 0x220
        public ObjectPool<GameObject> bloodmarkPool; // 0x228
        public ObjectPool<GameObject> cactusPool; // 0x230
        public ObjectPool<GameObject> tumbleweedPool; // 0x238
        public ObjectPool<GameObject> tumbleweedBreakPool; // 0x240
        public ObjectPool<GameObject> quinMaskPool; // 0x248
        public ObjectPool<GameObject> snekPool; // 0x250
        public GameObject grandmaTonicFx; // 0x258
        public GameObject megaCritFx; // 0x260
        public GameObject spicyMeatballFx; // 0x268
        public GameObject chainLightningFx; // 0x270
        public GameObject freezeFx; // 0x278
        public GameObject firefield; // 0x280
        public GameObject rocket; // 0x288
        public GameObject explosionFx; // 0x290
        public GameObject bonkFx; // 0x298
        public GameObject executeFx; // 0x2a0
        public GameObject bulletHit; // 0x2a8
        public GameObject cursedHit; // 0x2b0
        public GameObject orb; // 0x2b8
        public GameObject ghost; // 0x2c0
        public GameObject angrySoul; // 0x2c8
        public GameObject charmFx; // 0x2d0
        public GameObject borgor; // 0x2d8
        public GameObject eat; // 0x2e0
        public GameObject bloodmark; // 0x2e8
        public GameObject cactusFx; // 0x2f0
        public GameObject tumbleweed; // 0x2f8
        public GameObject tumbleweedBreak; // 0x300
        public GameObject quinMaskFx; // 0x308
        public GameObject snekFx; // 0x310
        [global::System.NonSerialized] public Dictionary<GameObject, WeaponAttack> weaponAttacksDict; // 0x318
        [global::System.NonSerialized] public Dictionary<GameObject, ProjectileBase> projectileDict; // 0x320
        [global::System.NonSerialized] public Dictionary<GameObject, DamageNumbers> damageNumbersDict; // 0x328
        [global::System.NonSerialized] public Dictionary<GameObject, AttackHit> attackHitsDict; // 0x330
        [global::System.NonSerialized] public Dictionary<EWeapon, string> weaponStrings; // 0x338
        // RVA: 0x409180 VA: 0x180409180
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (poolManager1 != null)
            {
                GameObject gameObject1 = this.gameObject;
                UnityEngine.Object.Destroy(gameObject1); return;
            }
            else
            {
                PoolManager.Instance = this;
                return;
            }
        }
        // RVA: 0x40AF40 VA: 0x18040AF40
        public void Start()
        {
            Func<GameObject> func11 = new Func<GameObject>(this._Start_b__107_0);
            Action<GameObject> action11 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action12 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action13 = new Action<GameObject>(this.OnDestroyPoolObject);
            RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
            int num1 = PickupManager.maxXpObjects;
            int num2 = num1;
            ObjectPool<GameObject> objectPool11 = new ObjectPool<GameObject>(func11, action11, action12, action13, true, 20, num1);
            this.xpPool = objectPool11;
            Func<GameObject> func12 = new Func<GameObject>(this._Start_b__107_1);
            Action<GameObject> action14 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action15 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action16 = new Action<GameObject>(this.OnDestroyPoolObject);
            RuntimeHelpers.RunClassConstructor(typeof(MoneyFlying).TypeHandle);
            int num5 = MoneyFlying.maxMoneyObjects;
            num2 = num5;
            ObjectPool<GameObject> objectPool12 = new ObjectPool<GameObject>(func12, action14, action15, action16, true, 20, num5);
            this.goldPool = objectPool12;
            Func<GameObject> func13 = new Func<GameObject>(this._Start_b__107_2);
            Action<GameObject> action17 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action18 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action19 = new Action<GameObject>(this.OnDestroyPoolObject);
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            int num6 = PoolManager.maxSilver;
            num2 = num6;
            ObjectPool<GameObject> objectPool13 = new ObjectPool<GameObject>(func13, action17, action18, action19, true, 20, num6);
            this.silverPool = objectPool13;
            Func<GameObject> func14 = new Func<GameObject>(this._Start_b__107_3);
            Action<GameObject> action110 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action111 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action112 = new Action<GameObject>(this.OnDestroyPoolObject);
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            int num7 = EnemyManager.maxNumEnemiesPooled;
            num2 = num7;
            ObjectPool<GameObject> objectPool14 = new ObjectPool<GameObject>(func14, action110, action111, action112, true, 10, num7);
            this.enemyPool = objectPool14;
            Func<GameObject> func15 = new Func<GameObject>(this._Start_b__107_4);
            Action<GameObject> action113 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action114 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action115 = new Action<GameObject>(this.OnDestroyPoolObject);
            num2 = 20;
            ObjectPool<GameObject> objectPool15 = new ObjectPool<GameObject>(func15, action113, action114, action115, true, 10, 20);
            this.enemySpawnFxPool = objectPool15;
            Func<GameObject> func16 = new Func<GameObject>(this._Start_b__107_5);
            Action<GameObject> action116 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action117 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action118 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num8 = this.maxHitNumbers;
            num2 = num8;
            ObjectPool<GameObject> objectPool16 = new ObjectPool<GameObject>(func16, action116, action117, action118, true, 50, num8);
            this.damageNumbersPool = objectPool16;
            Func<GameObject> func17 = new Func<GameObject>(this._Start_b__107_6);
            Action<GameObject> action119 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action120 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action121 = new Action<GameObject>(this.OnDestroyPoolObject);
            num2 = 5;
            ObjectPool<GameObject> objectPool17 = new ObjectPool<GameObject>(func17, action119, action120, action121, true, 5, 5);
            this.pickupeffectPool = objectPool17;
            Func<GameObject> func18 = new Func<GameObject>(this._Start_b__107_7);
            Action<GameObject> action122 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action123 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action124 = new Action<GameObject>(this.OnDestroyPoolObject);
            num2 = 10;
            ObjectPool<GameObject> objectPool18 = new ObjectPool<GameObject>(func18, action122, action123, action124, true, 10, 10);
            this.goldBurstPool = objectPool18;
            Func<GameObject> func19 = new Func<GameObject>(this._Start_b__107_8);
            Action<GameObject> action125 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action126 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action127 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num9 = PoolManager.maxCritPrefabs;
            num2 = num9;
            ObjectPool<GameObject> objectPool19 = new ObjectPool<GameObject>(func19, action125, action126, action127, true, num9, num9);
            this.critEffectPool = objectPool19;
            Func<GameObject> func110 = new Func<GameObject>(this._Start_b__107_9);
            Action<GameObject> action128 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action129 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action130 = new Action<GameObject>(this.OnDestroyPoolObject);
            num2 = 100;
            ObjectPool<GameObject> objectPool110 = new ObjectPool<GameObject>(func110, action128, action129, action130, true, 10, 100);
            this.enemyStatusSymbolsPool = objectPool110;
            Func<GameObject> func111 = new Func<GameObject>(this._Start_b__107_10);
            Action<GameObject> action131 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action132 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action133 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num10 = PickupManager.maxPowerupsOnMap;
            num2 = num10 * 2;
            ObjectPool<GameObject> objectPool111 = new ObjectPool<GameObject>(func111, action131, action132, action133, true, 10, num2);
            this.powerupPool = objectPool111;
            Func<GameObject> func112 = new Func<GameObject>(this._Start_b__107_11);
            Action<GameObject> action134 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action135 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action136 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num11 = this.maxWarningSpheres;
            ObjectPool<GameObject> objectPool112 = new ObjectPool<GameObject>(func112, action134, action135, action136, true, 10, num11);
            this.warningTubePool = objectPool112;
            Func<GameObject> func113 = new Func<GameObject>(this._Start_b__107_12);
            Action<GameObject> action137 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action138 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action139 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num12 = this.maxWarningSpheres;
            ObjectPool<GameObject> objectPool113 = new ObjectPool<GameObject>(func113, action137, action138, action139, true, 10, num12);
            this.warningSpherePool = objectPool113;
            Func<GameObject> func114 = new Func<GameObject>(this._Start_b__107_13);
            Action<GameObject> action140 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action141 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action142 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num13 = this.maxLightningStrikes;
            ObjectPool<GameObject> objectPool114 = new ObjectPool<GameObject>(func114, action140, action141, action142, true, num13, num13);
            this.lightningStrikePool = objectPool114;
            Func<GameObject> func115 = new Func<GameObject>(this._Start_b__107_14);
            Action<GameObject> action143 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action144 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action145 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num14 = this.maxLightningStrikes;
            ObjectPool<GameObject> objectPool115 = new ObjectPool<GameObject>(func115, action143, action144, action145, true, 10, num14);
            this.chainLightningPool = objectPool115;
            Func<GameObject> func116 = new Func<GameObject>(this._Start_b__107_15);
            Action<GameObject> action146 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action147 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action148 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num15 = this.maxFirefields;
            ObjectPool<GameObject> objectPool116 = new ObjectPool<GameObject>(func116, action146, action147, action148, true, 10, num15);
            this.firefieldPool = objectPool116;
            Func<GameObject> func117 = new Func<GameObject>(this._Start_b__107_16);
            Action<GameObject> action149 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action150 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action151 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool117 = new ObjectPool<GameObject>(func117, action149, action150, action151, true, 5, 10);
            this.footstepPool = objectPool117;
            Func<GameObject> func118 = new Func<GameObject>(this._Start_b__107_17);
            Action<GameObject> action152 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action153 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action154 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool118 = new ObjectPool<GameObject>(func118, action152, action153, action154, true, 5, 20);
            this.bullseyePool = objectPool118;
            Func<GameObject> func119 = new Func<GameObject>(this._Start_b__107_18);
            Action<GameObject> action155 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action156 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action157 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool119 = new ObjectPool<GameObject>(func119, action155, action156, action157, true, 5, 20);
            this.poisonPool = objectPool119;
            Func<GameObject> func120 = new Func<GameObject>(this._Start_b__107_19);
            Action<GameObject> action158 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action159 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action160 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num16 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool120 = new ObjectPool<GameObject>(func120, action158, action159, action160, true, num16, num16);
            this.grandmaTonicPool = objectPool120;
            Func<GameObject> func121 = new Func<GameObject>(this._Start_b__107_20);
            Action<GameObject> action161 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action162 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action163 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num17 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool121 = new ObjectPool<GameObject>(func121, action161, action162, action163, true, num17, num17);
            this.megaCritPool = objectPool121;
            Func<GameObject> func122 = new Func<GameObject>(this._Start_b__107_21);
            Action<GameObject> action164 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action165 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action166 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num18 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool122 = new ObjectPool<GameObject>(func122, action164, action165, action166, true, num18, num18);
            this.executePool = objectPool122;
            Func<GameObject> func123 = new Func<GameObject>(this._Start_b__107_22);
            Action<GameObject> action167 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action168 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action169 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num19 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool123 = new ObjectPool<GameObject>(func123, action167, action168, action169, true, num19, num19);
            this.spicyMeatballPool = objectPool123;
            Func<GameObject> func124 = new Func<GameObject>(this._Start_b__107_23);
            Action<GameObject> action170 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action171 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action172 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num20 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool124 = new ObjectPool<GameObject>(func124, action170, action171, action172, true, num20, num20);
            this.freezeFxPool = objectPool124;
            Func<GameObject> func125 = new Func<GameObject>(this._Start_b__107_24);
            Action<GameObject> action173 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action174 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action175 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool125 = new ObjectPool<GameObject>(func125, action173, action174, action175, true, 10, 200);
            this.rocketPool = objectPool125;
            Func<GameObject> func126 = new Func<GameObject>(this._Start_b__107_25);
            Action<GameObject> action176 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action177 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action178 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num21 = this.orbPoolSize;
            ObjectPool<GameObject> objectPool126 = new ObjectPool<GameObject>(func126, action176, action177, action178, true, 10, num21);
            this.orbPool = objectPool126;
            Func<GameObject> func127 = new Func<GameObject>(this._Start_b__107_26);
            Action<GameObject> action179 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action180 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action181 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num22 = this.explosionPoolSize;
            ObjectPool<GameObject> objectPool127 = new ObjectPool<GameObject>(func127, action179, action180, action181, true, 10, num22);
            this.explosionPool = objectPool127;
            Func<GameObject> func128 = new Func<GameObject>(this._Start_b__107_27);
            Action<GameObject> action182 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action183 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action184 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num23 = this.maxBonkPrefabs;
            ObjectPool<GameObject> objectPool128 = new ObjectPool<GameObject>(func128, action182, action183, action184, true, 10, num23);
            this.bonkPool = objectPool128;
            Func<GameObject> func129 = new Func<GameObject>(this._Start_b__107_28);
            Action<GameObject> action185 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action186 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action187 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num24 = this.maxBulletHitPrefabs;
            ObjectPool<GameObject> objectPool129 = new ObjectPool<GameObject>(func129, action185, action186, action187, true, 10, num24);
            this.bulletHitPool = objectPool129;
            Func<GameObject> func130 = new Func<GameObject>(this._Start_b__107_29);
            Action<GameObject> action188 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action189 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action190 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num25 = PoolManager.cursedHitsPoolSize;
            ObjectPool<GameObject> objectPool130 = new ObjectPool<GameObject>(func130, action188, action189, action190, true, 10, num25);
            this.cursedHitPool = objectPool130;
            Func<GameObject> func131 = new Func<GameObject>(this._Start_b__107_30);
            Action<GameObject> action191 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action192 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action193 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool131 = new ObjectPool<GameObject>(func131, action191, action192, action193, true, 10, 180);
            this.ghostPool = objectPool131;
            Func<GameObject> func132 = new Func<GameObject>(this._Start_b__107_31);
            Action<GameObject> action194 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action195 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action196 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool132 = new ObjectPool<GameObject>(func132, action194, action195, action196, true, 10, 100);
            this.angrySoulPool = objectPool132;
            Func<GameObject> func133 = new Func<GameObject>(this._Start_b__107_32);
            Action<GameObject> action197 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action198 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action199 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num26 = PoolManager.charmPoolSize;
            ObjectPool<GameObject> objectPool133 = new ObjectPool<GameObject>(func133, action197, action198, action199, true, 10, num26);
            this.charmPool = objectPool133;
            Func<GameObject> func134 = new Func<GameObject>(this._Start_b__107_33);
            Action<GameObject> action1100 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1101 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1102 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num27 = (int)(20);
            ObjectPool<GameObject> objectPool134 = new ObjectPool<GameObject>(func134, action1100, action1101, action1102, true, 10, num27);
            this.borgorPool = objectPool134;
            Func<GameObject> func135 = new Func<GameObject>(this._Start_b__107_34);
            Action<GameObject> action1103 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1104 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1105 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num28 = PoolManager.eatPoolSize;
            ObjectPool<GameObject> objectPool135 = new ObjectPool<GameObject>(func135, action1103, action1104, action1105, true, num28, num28);
            this.eatPool = objectPool135;
            Func<GameObject> func136 = new Func<GameObject>(this._Start_b__107_35);
            Action<GameObject> action1106 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1107 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1108 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num29 = this.maxBonkPrefabs;
            ObjectPool<GameObject> objectPool136 = new ObjectPool<GameObject>(func136, action1106, action1107, action1108, true, num29, num29);
            this.bloodmarkPool = objectPool136;
            Func<GameObject> func137 = new Func<GameObject>(this._Start_b__107_36);
            Action<GameObject> action1109 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1110 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1111 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num30 = this.maxBonkPrefabs;
            ObjectPool<GameObject> objectPool137 = new ObjectPool<GameObject>(func137, action1109, action1110, action1111, true, num30, num30);
            this.cactusPool = objectPool137;
            Func<GameObject> func138 = new Func<GameObject>(this._Start_b__107_37);
            Action<GameObject> action1112 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1113 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1114 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num31 = this.maxBonkPrefabs;
            ObjectPool<GameObject> objectPool138 = new ObjectPool<GameObject>(func138, action1112, action1113, action1114, true, num31, num31);
            this.tumbleweedBreakPool = objectPool138;
            Func<GameObject> func139 = new Func<GameObject>(this._Start_b__107_38);
            Action<GameObject> action1115 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1116 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1117 = new Action<GameObject>(this.OnDestroyPoolObject);
            ObjectPool<GameObject> objectPool139 = new ObjectPool<GameObject>(func139, action1115, action1116, action1117, true, 10, 25);
            this.tumbleweedPool = objectPool139;
            Func<GameObject> func140 = new Func<GameObject>(this._Start_b__107_39);
            Action<GameObject> action1118 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1119 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1120 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num32 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool140 = new ObjectPool<GameObject>(func140, action1118, action1119, action1120, true, num32, num32);
            this.quinMaskPool = objectPool140;
            Func<GameObject> func141 = new Func<GameObject>(this._Start_b__107_40);
            Action<GameObject> action1121 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action1122 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action1123 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num33 = this.itemFxPoolSizes;
            ObjectPool<GameObject> objectPool141 = new ObjectPool<GameObject>(func141, action1121, action1122, action1123, true, num33, num33);
            this.snekPool = objectPool141;
        }
        // RVA: 0x409B00 VA: 0x180409B00
        public DamageNumbers GetDamageNumber()
        {
            GameObject go = this.damageNumbersPool.Get();
            if (go == null) return null;
            if (go.transform.parent == null) go.transform.SetParent(this.damageNumbersParent);
            return Cached(this.damageNumbersDict, go);
        }
        // RVA: 0x4098B0 VA: 0x1804098B0
        public WeaponAttack GetAttack(WeaponBase weaponBase)
        {
            EWeapon w = weaponBase.weaponData.eWeapon;
            if (!this.weaponAttackPools.ContainsKey(w))
                this.weaponAttackPools.Add(w, this.CreateObjectPool(weaponBase.weaponData.attack, WeaponUtility.GetMaxAttacksPoolSize(w)));
            GameObject go = this.weaponAttackPools[w].Get();
            return go == null ? null : Cached(this.weaponAttacksDict, go);
        }
        // RVA: 0x40AC60 VA: 0x18040AC60
        public void ReturnAttack(WeaponAttack weaponAttack)
        {
            if (weaponAttack != null)
            {
                GameObject gameObject1 = weaponAttack.gameObject;
                if (gameObject1 != null)
                {
                    object obj4;
                    gameObject1.SetActive(false);
                    if (weaponAttack.weaponBase == null)
                    {
                        obj4 = weaponAttack.weaponBase;
                    }
                    else
                    {
                        WeaponData weaponData1 = weaponAttack.weaponBase.weaponData;
                        if (weaponData1 == null)
                        {
                            obj4 = weaponAttack.weaponBase;
                        }
                        else if (this.weaponAttackPools == null)
                        {
                            obj4 = weaponAttack.weaponBase;
                            var obj6 = this.weaponAttackPools;
                        }
                        else
                        {
                            var obj7 = this.weaponAttackPools[weaponData1.eWeapon];
                            GameObject gameObject2 = weaponAttack.gameObject;
                            if (obj7 != null)
                            {
                                obj7.Release(gameObject2); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x40A920 VA: 0x18040A920
        public ProjectileBase GetProjectile(WeaponAttack weaponAttack)
        {
            EWeapon w = weaponAttack.weaponBase.weaponData.eWeapon;
            if (!this.projectilePools.ContainsKey(w))
                this.projectilePools.Add(w, this.CreateObjectPool(weaponAttack.prefabProjectile, WeaponUtility.GetMaxProjectilesPoolSize(w)));
            GameObject go = this.projectilePools[w].Get();
            return go == null ? null : Cached(this.projectileDict, go);
        }
        // RVA: 0x40AE90 VA: 0x18040AE90
        public void ReturnProjectile(WeaponAttack weaponAttack, GameObject projectile)
        {
            if (projectile != null)
            {
                projectile.SetActive(false);
                if (weaponAttack != null)
                {
                    object obj5;
                    if (weaponAttack.weaponBase == null)
                    {
                        obj5 = weaponAttack.weaponBase;
                    }
                    else
                    {
                        WeaponData weaponData1 = weaponAttack.weaponBase.weaponData;
                        if (weaponData1 == null)
                        {
                            obj5 = weaponAttack.weaponBase;
                        }
                        else if (this.projectilePools == null)
                        {
                            obj5 = weaponAttack.weaponBase;
                            var obj7 = this.projectilePools;
                        }
                        else
                        {
                            var obj8 = this.projectilePools[weaponData1.eWeapon];
                            if (obj8 != null)
                            {
                                obj8.Release(projectile); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x40A700 VA: 0x18040A700
        public AttackHit GetProjectileHit(string source, GameObject hitPrefab)
        {
            if (!this.projectileHitPools.ContainsKey(source))
                this.projectileHitPools.Add(source, this.CreateObjectPool(hitPrefab != null ? hitPrefab : this.defaultHitPrefab, 20));
            GameObject go = this.projectileHitPools[source].Get();
            return go == null ? null : Cached(this.attackHitsDict, go);
        }
        // RVA: 0x40A390 VA: 0x18040A390
        public GameObject GetProjectileDoneFx(EWeapon eWeapon, GameObject hitPrefab)
        {
            if (!this.weaponStrings.TryGetValue(eWeapon, out string name))
                this.weaponStrings.Add(eWeapon, name = eWeapon.ToString());
            return this.GetProjectileDoneFx(name, hitPrefab);
        }
        // RVA: 0x40A5B0 VA: 0x18040A5B0
        public GameObject GetProjectileDoneFx(string source, GameObject hitPrefab)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (hitPrefab == null)
            {
                return null;
            }
            Dictionary<string, ObjectPool<GameObject>> dictionary21 = this.projectileDonePools;
            if (dictionary21 != null)
            {
                goto L_18040a6f2;
            }
            L_18040a6f1:
            throw new NullReferenceException();
            L_18040a6f2:
            if (!(dictionary21.ContainsKey(source)))
            {
                ObjectPool<GameObject> objectPool11 = this.CreateObjectPoolTimeout(hitPrefab, 10, 0.5f);
                Dictionary<string, ObjectPool<GameObject>> dictionary22 = this.projectileDonePools;
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary22.Add(source, objectPool11);
            }
            Dictionary<string, ObjectPool<GameObject>> dictionary23 = this.projectileDonePools;
            if (dictionary23 == null)
            {
                throw new NullReferenceException();
            }
            ObjectPool<GameObject> objectPool12 = dictionary23[source];
            if (objectPool12 == null)
            {
                throw new NullReferenceException();
            }
            return (GameObject)objectPool12.Get();
        }
        // RVA: 0x4094C0 VA: 0x1804094C0
        public ObjectPool<GameObject> CreateObjectPool(GameObject hitPrefabToUse, int maxObjects)
        {
            PoolManager.__c__DisplayClass121_0 obj1 = new PoolManager.__c__DisplayClass121_0();
            if (obj1 == null)
            {
                throw new NullReferenceException();
            }
            obj1.__4__this = this;
            obj1.hitPrefabToUse = hitPrefabToUse;
            obj1.maxObjects = maxObjects;
            obj1.newPool = null;
            Func<GameObject> func11 = new Func<GameObject>(obj1._CreateObjectPool_b__0);
            Action<GameObject> action11 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action12 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action13 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num1 = obj1.maxObjects;
            ObjectPool<GameObject> objectPool11 = new ObjectPool<GameObject>(func11, action11, action12, action13, true, num1, num1);
            obj1.newPool = objectPool11;
            return obj1.newPool;
        }
        // RVA: 0x409290 VA: 0x180409290
        public ObjectPool<GameObject> CreateObjectPoolTimeout(GameObject hitPrefabToUse, int maxObjects, float timeoutTime)
        {
            PoolManager.__c__DisplayClass122_0 obj3 = new PoolManager.__c__DisplayClass122_0();
            if (obj3 == null)
            {
                throw new NullReferenceException();
            }
            obj3.__4__this = this;
            obj3.hitPrefabToUse = hitPrefabToUse;
            obj3.timeoutTime = timeoutTime;
            obj3.maxObjects = maxObjects;
            obj3.newPool = null;
            Func<GameObject> func11 = new Func<GameObject>(obj3._CreateObjectPoolTimeout_b__0);
            Action<GameObject> action11 = new Action<GameObject>(this.OnTakeFromPool);
            Action<GameObject> action12 = new Action<GameObject>(this.OnReturnedToPool);
            Action<GameObject> action13 = new Action<GameObject>(this.OnDestroyPoolObject);
            int num1 = obj3.maxObjects;
            ObjectPool<GameObject> objectPool11 = new ObjectPool<GameObject>(func11, action11, action12, action13, true, num1, num1);
            obj3.newPool = objectPool11;
            return obj3.newPool;
        }
        // RVA: 0x40A000 VA: 0x18040A000
        public GameObject GetEnemyAttack(EnemySpecialAttack specialAttack)
        {
            string key = specialAttack.attackName;
            if (!this.enemyAttacksPools.ContainsKey(key))
                this.enemyAttacksPools.Add(key, this.CreateObjectPool(specialAttack.attackPrefab, 1024));
            GameObject go = this.enemyAttacksPools[key].Get();
            if (go == null) return null;
            go.SetActive(true);
            return go;
        }
        // RVA: 0x409CC0 VA: 0x180409CC0
        public GameObject GetEnemyAttackFx(EnemySpecialAttackPrefab enemyAttackPrefab)
        {
            EEnemyAttack key = enemyAttackPrefab.eAttack;
            if (!this.enemyAttacksFxPools.ContainsKey(key))
                this.enemyAttacksFxPools.Add(key, this.CreateObjectPool(enemyAttackPrefab.attackEffectPrefab, 256));
            GameObject go = this.enemyAttacksFxPools[key].Get();
            if (go == null) return null;
            go.SetActive(true);
            return go;
        }
        // RVA: 0x40AD20 VA: 0x18040AD20
        public void ReturnEnemyAttackFx(EnemyAttackEffectPrefab attackPrefab)
        {
            if (attackPrefab != null)
            {
                GameObject gameObject1 = attackPrefab.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    Dictionary<EEnemyAttack, ObjectPool<GameObject>> dictionary21 = this.enemyAttacksFxPools;
                    if (dictionary21 != null)
                    {
                        var obj5 = dictionary21[attackPrefab.eAttack];
                        GameObject gameObject2 = attackPrefab.gameObject;
                        if (obj5 != null)
                        {
                            obj5.Release(gameObject2); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x40ADD0 VA: 0x18040ADD0
        public void ReturnEnemyAttack(EnemySpecialAttackPrefab specialAttackPrefab)
        {
            if (specialAttackPrefab != null)
            {
                GameObject gameObject1 = specialAttackPrefab.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    EnemySpecialAttack enemySpecialAttack1 = specialAttackPrefab.__field_specialAttack;
                    if (enemySpecialAttack1 != null)
                    {
                        if (this.enemyAttacksPools == null)
                        {
                            var obj5 = this.enemyAttacksPools;
                        }
                        else
                        {
                            ObjectPool<GameObject> objectPool11 = this.enemyAttacksPools[enemySpecialAttack1.attackName];
                            GameObject gameObject2 = specialAttackPrefab.gameObject;
                            if (objectPool11 != null)
                            {
                                objectPool11.Release(gameObject2); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x409800 VA: 0x180409800
        public GameObject CreatePooledItem(GameObject prefab, ObjectPool<GameObject> pool, int maxSize)
        {
            unsafe
            {
                if (pool == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = pool.CountAll;
                if (num1 >= maxSize)
                {
                    return null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(prefab);
            }
        }
        // RVA: 0x4096E0 VA: 0x1804096E0
        public GameObject CreatePooledItemTimeout(GameObject prefab, ObjectPool<GameObject> pool, int maxSize, float time)
        {
            unsafe
            {
                if (pool != null)
                {
                    int num1 = pool.CountAll;
                    if (num1 >= maxSize)
                    {
                        return null;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(prefab);
                    if (gameObject1 != null)
                    {
                        ReturnToPool returnToPool1 = gameObject1.GetComponent<ReturnToPool>();
                        bool flag1 = (returnToPool1 == null);
                        ReturnToPool obj7;
                        if (!flag1)
                        {
                            obj7 = returnToPool1;
                        }
                        else
                        {
                            ReturnToPool returnToPool2 = gameObject1.AddComponent<ReturnToPool>();
                            obj7 = returnToPool2;
                        }
                        if (obj7 != null)
                        {
                            obj7.SetTime(time, pool);
                            return gameObject1;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x40ABC0 VA: 0x18040ABC0
        public void OnReturnedToPool(GameObject obj)
        {
            if (obj == null)
            {
                throw new NullReferenceException();
            }
            obj.SetActive(false); return;
        }
        // RVA: 0x40ABF0 VA: 0x18040ABF0
        public void OnTakeFromPool(GameObject obj)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (obj == null)
            {
                return;
            }
            if (obj == null)
            {
                throw new NullReferenceException();
            }
            obj.SetActive(true); return;
        }
        // RVA: 0x40AB70 VA: 0x18040AB70
        public void OnDestroyPoolObject(GameObject obj)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(obj); return;
        }
        // RVA: 0x40EE00 VA: 0x18040EE00
        public PoolManager() : base()
        {
            this.maxBonkPrefabs = 10;
            this.maxBulletHitPrefabs = 20;
            this.maxHitNumbers = 100;
            this.maxLightningStrikes = 70;
            this.maxFirefields = 50;
            this.orbPoolSize = 200;
            this.explosionPoolSize = 100;
            this.maxWarningSpheres = 5000;
            Dictionary<EWeapon, ObjectPool<GameObject>> dictionary21 = new Dictionary<EWeapon, ObjectPool<GameObject>>();
            this.weaponAttackPools = dictionary21;
            Dictionary<EWeapon, ObjectPool<GameObject>> dictionary22 = new Dictionary<EWeapon, ObjectPool<GameObject>>();
            this.projectilePools = dictionary22;
            Dictionary<string, ObjectPool<GameObject>> dictionary23 = new Dictionary<string, ObjectPool<GameObject>>();
            this.projectileDonePools = dictionary23;
            Dictionary<string, ObjectPool<GameObject>> dictionary24 = new Dictionary<string, ObjectPool<GameObject>>();
            this.projectileHitPools = dictionary24;
            Dictionary<string, ObjectPool<GameObject>> dictionary25 = new Dictionary<string, ObjectPool<GameObject>>();
            this.enemyAttacksPools = dictionary25;
            Dictionary<EEnemyAttack, ObjectPool<GameObject>> dictionary26 = new Dictionary<EEnemyAttack, ObjectPool<GameObject>>();
            this.enemyAttacksFxPools = dictionary26;
            this.itemFxPoolSizes = 20;
            Dictionary<GameObject, WeaponAttack> dictionary27 = new Dictionary<GameObject, WeaponAttack>();
            this.weaponAttacksDict = dictionary27;
            Dictionary<GameObject, ProjectileBase> dictionary28 = new Dictionary<GameObject, ProjectileBase>();
            this.projectileDict = dictionary28;
            Dictionary<GameObject, DamageNumbers> dictionary29 = new Dictionary<GameObject, DamageNumbers>();
            this.damageNumbersDict = dictionary29;
            Dictionary<GameObject, AttackHit> dictionary210 = new Dictionary<GameObject, AttackHit>();
            this.attackHitsDict = dictionary210;
            Dictionary<EWeapon, string> dictionary211 = new Dictionary<EWeapon, string>();
            this.weaponStrings = dictionary211;
            {} return;
        }
        // RVA: 0x40ED70 VA: 0x18040ED70
        static PoolManager()
        {
            PoolManager.maxCritPrefabs = 20;
            PoolManager.maxSilver = 30;
            PoolManager.cursedHitsPoolSize = 20;
            PoolManager.charmPoolSize = 20;
            PoolManager.eatPoolSize = 10;
        }
        // RVA: 0x40D890 VA: 0x18040D890
        public GameObject _Start_b__107_0()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.xpPool;
                GameObject gameObject1 = this.xpPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                if (num1 >= PickupManager.maxXpObjects)
                {
                    return null;
                }
                int num2 = PickupManager.maxXpObjects;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40DE70 VA: 0x18040DE70
        public GameObject _Start_b__107_1()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.goldPool;
                GameObject gameObject1 = this.goldPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(MoneyFlying).TypeHandle);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                if (num1 >= MoneyFlying.maxMoneyObjects)
                {
                    return null;
                }
                int num2 = MoneyFlying.maxMoneyObjects;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40E310 VA: 0x18040E310
        public GameObject _Start_b__107_2()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.silverPool;
                GameObject gameObject1 = this.silverPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(MoneyFlying).TypeHandle);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                if (num1 >= MoneyFlying.maxMoneyObjects)
                {
                    return null;
                }
                int num2 = MoneyFlying.maxMoneyObjects;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40E8D0 VA: 0x18040E8D0
        public GameObject _Start_b__107_3()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.enemyPool;
                GameObject gameObject1 = this.enemyPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                if (num1 >= EnemyManager.maxNumEnemiesPooled)
                {
                    return null;
                }
                int num2 = EnemyManager.maxNumEnemiesPooled;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40EA00 VA: 0x18040EA00
        public GameObject _Start_b__107_4()
        {
            if (this.enemySpawnFxPool == null) throw new NullReferenceException();
            if (this.enemySpawnFxPool.CountAll >= 20) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.enemySpawnFxPrefab);
        }
        // RVA: 0x40EAA0 VA: 0x18040EAA0
        public GameObject _Start_b__107_5()
        {
            int max = this.maxHitNumbers;
            if (this.damageNumbersPool == null) throw new NullReferenceException();
            if (this.damageNumbersPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.damageNumbersPrefab);
        }
        // RVA: 0x40EB50 VA: 0x18040EB50
        public GameObject _Start_b__107_6()
        {
            if (this.pickupeffectPool == null) throw new NullReferenceException();
            if (this.pickupeffectPool.CountAll >= 5) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.pickupEffectPrefab);
        }
        // RVA: 0x40EBF0 VA: 0x18040EBF0
        public GameObject _Start_b__107_7()
        {
            float real1 = 1.0f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.goldBurstPrefab, this.goldBurstPool, 10, real1);
            return gameObject1;
        }
        // RVA: 0x40EC30 VA: 0x18040EC30
        public GameObject _Start_b__107_8()
        {
            GameObject gameObject1 = this.critEffectPrefab;
            ObjectPool<GameObject> objectPool11 = this.critEffectPool;
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            float real1 = 0.5f;
            GameObject gameObject2 = this.CreatePooledItemTimeout(gameObject1, objectPool11, PoolManager.maxCritPrefabs, real1);
            return gameObject2;
        }
        // RVA: 0x40ECD0 VA: 0x18040ECD0
        public GameObject _Start_b__107_9()
        {
            if (this.enemyStatusSymbolsPool == null) throw new NullReferenceException();
            if (this.enemyStatusSymbolsPool.CountAll >= 100) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.enemyStatusSymbolsPrefab);
        }
        // RVA: 0x40D980 VA: 0x18040D980
        public GameObject _Start_b__107_10()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.powerupPool;
                GameObject gameObject1 = this.powerupPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                int num2 = PickupManager.maxPowerupsOnMap * 2;
                if (num1 >= num2)
                {
                    return null;
                }
                int num3 = PickupManager.maxPowerupsOnMap;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40DA80 VA: 0x18040DA80
        public GameObject _Start_b__107_11()
        {
            int max = this.maxWarningSpheres;
            if (this.warningTubePool == null) throw new NullReferenceException();
            if (this.warningTubePool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.warningTube);
        }
        // RVA: 0x40DB30 VA: 0x18040DB30
        public GameObject _Start_b__107_12()
        {
            int max = this.maxWarningSpheres;
            if (this.warningSpherePool == null) throw new NullReferenceException();
            if (this.warningSpherePool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.warningSphere);
        }
        // RVA: 0x40DBE0 VA: 0x18040DBE0
        public GameObject _Start_b__107_13()
        {
            int num1 = this.maxLightningStrikes;
            float real1 = 0.4f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.lightningStrikePrefab, this.lightningStrikePool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40DC20 VA: 0x18040DC20
        public GameObject _Start_b__107_14()
        {
            int num1 = this.maxLightningStrikes;
            float real1 = 0.18f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.chainLightningFx, this.chainLightningPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40DC60 VA: 0x18040DC60
        public GameObject _Start_b__107_15()
        {
            int max = this.maxFirefields;
            if (this.firefieldPool == null) throw new NullReferenceException();
            if (this.firefieldPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.firefield);
        }
        // RVA: 0x40DD10 VA: 0x18040DD10
        public GameObject _Start_b__107_16()
        {
            float real1 = 0.6f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.footstepPrefab, this.footstepPool, 10, real1);
            return gameObject1;
        }
        // RVA: 0x40DD50 VA: 0x18040DD50
        public GameObject _Start_b__107_17()
        {
            if (this.bullseyePool == null) throw new NullReferenceException();
            if (this.bullseyePool.CountAll >= 20) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.bullseye);
        }
        // RVA: 0x40DDF0 VA: 0x18040DDF0
        public GameObject _Start_b__107_18()
        {
            float real1 = 1.0f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.poisonCloud, this.poisonPool, 20, real1);
            return gameObject1;
        }
        // RVA: 0x40DE30 VA: 0x18040DE30
        public GameObject _Start_b__107_19()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.grandmaTonicFx, this.grandmaTonicPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40DF60 VA: 0x18040DF60
        public GameObject _Start_b__107_20()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.megaCritFx, this.megaCritPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40DFA0 VA: 0x18040DFA0
        public GameObject _Start_b__107_21()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.executeFx, this.executePool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40DFE0 VA: 0x18040DFE0
        public GameObject _Start_b__107_22()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.spicyMeatballFx, this.spicyMeatballPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E020 VA: 0x18040E020
        public GameObject _Start_b__107_23()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 1.0f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.freezeFx, this.freezeFxPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E060 VA: 0x18040E060
        public GameObject _Start_b__107_24()
        {
            if (this.rocketPool == null) throw new NullReferenceException();
            if (this.rocketPool.CountAll >= 200) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.rocket);
        }
        // RVA: 0x40E100 VA: 0x18040E100
        public GameObject _Start_b__107_25()
        {
            int max = this.orbPoolSize;
            if (this.orbPool == null) throw new NullReferenceException();
            if (this.orbPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.orb);
        }
        // RVA: 0x40E1B0 VA: 0x18040E1B0
        public GameObject _Start_b__107_26()
        {
            int num1 = this.explosionPoolSize;
            float real1 = 1.0f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.explosionFx, this.explosionPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E1F0 VA: 0x18040E1F0
        public GameObject _Start_b__107_27()
        {
            int num1 = this.maxBonkPrefabs;
            float real1 = 1.0f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.bonkFx, this.bonkPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E230 VA: 0x18040E230
        public GameObject _Start_b__107_28()
        {
            int num1 = this.maxBulletHitPrefabs;
            float real1 = 1.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.bulletHit, this.bulletHitPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E270 VA: 0x18040E270
        public GameObject _Start_b__107_29()
        {
            GameObject gameObject1 = this.cursedHit;
            ObjectPool<GameObject> objectPool11 = this.cursedHitPool;
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            float real1 = 0.5f;
            GameObject gameObject2 = this.CreatePooledItemTimeout(gameObject1, objectPool11, PoolManager.cursedHitsPoolSize, real1);
            return gameObject2;
        }
        // RVA: 0x40E400 VA: 0x18040E400
        public GameObject _Start_b__107_30()
        {
            if (this.ghostPool == null) throw new NullReferenceException();
            if (this.ghostPool.CountAll >= 180) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.ghost);
        }
        // RVA: 0x40E4A0 VA: 0x18040E4A0
        public GameObject _Start_b__107_31()
        {
            if (this.angrySoulPool == null) throw new NullReferenceException();
            if (this.angrySoulPool.CountAll >= 100) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.angrySoul);
        }
        // RVA: 0x40E540 VA: 0x18040E540
        public GameObject _Start_b__107_32()
        {
            GameObject gameObject1 = this.charmFx;
            ObjectPool<GameObject> objectPool11 = this.charmPool;
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            float real1 = 0.5f;
            GameObject gameObject2 = this.CreatePooledItemTimeout(gameObject1, objectPool11, PoolManager.charmPoolSize, real1);
            return gameObject2;
        }
        // RVA: 0x40E5E0 VA: 0x18040E5E0
        public GameObject _Start_b__107_33()
        {
            unsafe
            {
                ObjectPool<GameObject> objectPool11 = this.borgorPool;
                GameObject gameObject1 = this.borgor;
                var obj7 = (20);
                if (objectPool11 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = objectPool11.CountAll;
                if (num1 >= obj7)
                {
                    return null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            }
        }
        // RVA: 0x40E690 VA: 0x18040E690
        public GameObject _Start_b__107_34()
        {
            GameObject gameObject1 = this.eat;
            ObjectPool<GameObject> objectPool11 = this.eatPool;
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            float real1 = 0.7f;
            GameObject gameObject2 = this.CreatePooledItemTimeout(gameObject1, objectPool11, PoolManager.eatPoolSize, real1);
            return gameObject2;
        }
        // RVA: 0x40E730 VA: 0x18040E730
        public GameObject _Start_b__107_35()
        {
            int num1 = this.maxBonkPrefabs;
            float real1 = 0.7f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.bloodmark, this.bloodmarkPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E770 VA: 0x18040E770
        public GameObject _Start_b__107_36()
        {
            int num1 = this.maxBonkPrefabs;
            float real1 = 0.35f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.cactusFx, this.cactusPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E7B0 VA: 0x18040E7B0
        public GameObject _Start_b__107_37()
        {
            int num1 = this.maxBonkPrefabs;
            float real1 = 0.6f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.tumbleweedBreak, this.tumbleweedBreakPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E7F0 VA: 0x18040E7F0
        public GameObject _Start_b__107_38()
        {
            if (this.tumbleweedPool == null) throw new NullReferenceException();
            if (this.tumbleweedPool.CountAll >= 25) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.tumbleweed);
        }
        // RVA: 0x40E890 VA: 0x18040E890
        public GameObject _Start_b__107_39()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.5f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.quinMaskFx, this.quinMaskPool, num1, real1);
            return gameObject1;
        }
        // RVA: 0x40E9C0 VA: 0x18040E9C0
        public GameObject _Start_b__107_40()
        {
            int num1 = this.itemFxPoolSizes;
            float real1 = 0.8f;
            GameObject gameObject1 = this.CreatePooledItemTimeout(this.snekFx, this.snekPool, num1, real1);
            return gameObject1;
        }

        public sealed partial class __c__DisplayClass121_0
        {
            public PoolManager __4__this; // 0x10
            public GameObject hitPrefabToUse; // 0x18
            public ObjectPool<GameObject> newPool; // 0x20
            public int maxObjects; // 0x28
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass121_0() : base()
            {
            }
            // RVA: 0x430C10 VA: 0x180430C10
            public GameObject _CreateObjectPool_b__0()
            {
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = this.maxObjects;
                GameObject gameObject1 = (this.__4__this).CreatePooledItem(this.hitPrefabToUse, this.newPool, num1);
                return gameObject1;
            }
        }

        public sealed partial class __c__DisplayClass122_0
        {
            public PoolManager __4__this; // 0x10
            public GameObject hitPrefabToUse; // 0x18
            public ObjectPool<GameObject> newPool; // 0x20
            public int maxObjects; // 0x28
            public float timeoutTime; // 0x2c
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass122_0() : base()
            {
            }
            // RVA: 0x430C50 VA: 0x180430C50
            public GameObject _CreateObjectPoolTimeout_b__0()
            {
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = this.maxObjects;
                float real1 = this.timeoutTime;
                GameObject gameObject1 = (this.__4__this).CreatePooledItemTimeout(this.hitPrefabToUse, this.newPool, num1, real1);
                return gameObject1;
            }
        }

        public sealed partial class __c__DisplayClass123_0
        {
            public PoolManager __4__this; // 0x10
            public EnemySpecialAttack specialAttack; // 0x18
            public ObjectPool<GameObject> newPool; // 0x20
            public int maxObjects; // 0x28
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass123_0() : base()
            {
            }
            // RVA: 0x430C90 VA: 0x180430C90
            public GameObject _GetEnemyAttack_b__0()
            {
                if (this.specialAttack != null)
                {
                    if (this.__4__this == null)
                    {
                        PoolManager poolManager1 = this.__4__this;
                    }
                    else
                    {
                        int num1 = this.maxObjects;
                        GameObject gameObject1 = (this.__4__this).CreatePooledItem(this.specialAttack.attackPrefab, this.newPool, num1);
                        return gameObject1;
                    }
                }
                throw new NullReferenceException();
            }
        }

        public sealed partial class __c__DisplayClass124_0
        {
            public PoolManager __4__this; // 0x10
            public EnemySpecialAttackPrefab enemyAttackPrefab; // 0x18
            public ObjectPool<GameObject> newPool; // 0x20
            public int maxObjects; // 0x28
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass124_0() : base()
            {
            }
            // RVA: 0x430C90 VA: 0x180430C90
            public GameObject _GetEnemyAttackFx_b__0()
            {
                if (this.enemyAttackPrefab != null)
                {
                    if (this.__4__this == null)
                    {
                        PoolManager poolManager1 = this.__4__this;
                    }
                    else
                    {
                        int num1 = this.maxObjects;
                        GameObject gameObject1 = (this.__4__this).CreatePooledItem(this.enemyAttackPrefab.attackEffectPrefab, this.newPool, num1);
                        return gameObject1;
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
