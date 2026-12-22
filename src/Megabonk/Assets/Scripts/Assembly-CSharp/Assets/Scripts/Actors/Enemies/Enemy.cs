using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5798

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements.Experimental;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Actors.Enemies
{

    public partial class Enemy : MonoBehaviour
    {
        [global::System.NonSerialized] public EnemyData __field_enemyData; // 0x20
        public AnimatedMesh animatedMesh; // 0x28
        public Renderer renderer; // 0x30
        public EnemyRenderer enemyRenderer; // 0x38
        [global::System.NonSerialized] public float __field_meshHeight; // 0x40
        [global::System.NonSerialized] public float __field_meshRadius; // 0x44
        public Rigidbody rb; // 0x48
        public CapsuleCollider collider; // 0x50
        public EnemyMovementRb enemyMovement; // 0x58
        public Material whiteMaterial; // 0x60
        public EnemyDissolve dissolve; // 0x68
        [global::System.NonSerialized] public float flashTime; // 0x70
        [global::System.NonSerialized] public Vector3 __field_feetOffset; // 0x74
        [global::System.NonSerialized] public float __field_hp; // 0x80
        public float maxHp; // 0x84
        [global::System.NonSerialized] public uint __field_id; // 0x88
        [global::System.NonSerialized] public int __field_waveNumber; // 0x8c
        [global::System.NonSerialized] public Rigidbody __field_target; // 0x90
        [global::System.NonSerialized] public float despawnAtTime; // 0x98
        [global::System.NonSerialized] public float __field_spawnedAtTime; // 0x9c
        public EEnemyState state; // 0xa0
        [global::System.NonSerialized] public float eliteScaleMultiplier; // 0xa4
        [global::System.NonSerialized] public SpecialAttackController specialAttackController; // 0xa8
        public static int deaths; // static @0x0
        public static Action<Enemy, DamageContainer> A_EnemyDied; // static @0x8
        public static Action<Enemy> A_EnemyDiedPre; // static @0x10
        public static Action<Enemy> A_EnemySpawned; // static @0x18
        public static Action<Enemy> A_EnemyReleasedFromPool; // static @0x20
        public static Action<Enemy> A_TargetOfInterestSpawn; // static @0x28
        public static Action<Enemy, DamageContainer> A_Damage; // static @0x30
        public Action<Enemy, DamageContainer> A_DamageNonStatic; // 0xb0
        public static Action<Enemy> A_HealthChange; // static @0x38
        [global::System.NonSerialized] public float controlHp; // 0xb8
        [global::System.NonSerialized] public EEnemyFlag enemyFlag; // 0xbc
        [global::System.NonSerialized] public float __field_extraKnockbackRes; // 0xc0
        [global::System.NonSerialized] public float maxDespawnTime; // 0xc4
        [global::System.NonSerialized] public float speedMultiplier; // 0xc8
        [global::System.NonSerialized] public EnemyStatusSymbols statusSymbols; // 0xd0
        [global::System.NonSerialized] public float armor; // 0xd8
        [global::System.NonSerialized] public int __field_armorCurrent; // 0xdc
        [global::System.NonSerialized] public int __field_armorMax; // 0xe0
        public static Action<Enemy, int, int> A_ArmorChanged; // static @0x40
        [global::System.NonSerialized] public EEnemyFlag eliteChallengeFlags; // 0xe4
        [global::System.NonSerialized] public Vector3 defaultScale; // 0xe8
        [global::System.NonSerialized] public Outline outline; // 0xf8
        public float teleportTime; // 0x100
        public static float bossTeleportTime; // static @0x48
        public static float defaultTeleportTime; // static @0x4c
        public static Action A_HpTamper; // static @0x50
        [global::System.NonSerialized] public float echoDamage; // 0x104
        [global::System.NonSerialized] public float stopFlashTime; // 0x108
        [global::System.NonSerialized] public float readyToFlashTime; // 0x10c
        public float flashInterval; // 0x110
        [global::System.NonSerialized] public bool flashing; // 0x114
        [global::System.NonSerialized] public bool isInvulnerable; // 0x115
        public static Action<Enemy, bool> A_InvulnerableChanged; // static @0x58
        [global::System.NonSerialized] public bool isDyingNextFrame; // 0x116
        [global::System.NonSerialized] public bool deathFunctionCalled; // 0x117
        [global::System.NonSerialized] public float startTeleportThresholdDistance; // 0x118
        [global::System.NonSerialized] public float lastTeleportTime; // 0x11c
        [global::System.NonSerialized] public List<AddDebuffContainer> _toAddBuffer; // 0x120
        public Dictionary<EDebuff, EnemyDebuff> debuffs; // 0x128
        public HashSet<EDebuff> debuffsToRemove; // 0x130
        public Dictionary<EDebuff, AddDebuffContainer> debuffsToAdd; // 0x138
        public Action<EDebuff> A_DebuffAdded; // 0x140
        public Action<EDebuff> A_DebuffRemoved; // 0x148
        [global::System.NonSerialized] public Dictionary<EDebuff, int> debuffCounts; // 0x150
        [global::System.NonSerialized] public float nextVerifyTime; // 0x158
        [global::System.NonSerialized] public float nextTeleportTimeCheck; // 0x15c
        [global::System.NonSerialized] public float teleportCheckInterval; // 0x160
        [global::System.NonSerialized] public Transform __field_followTarget; // 0x168
        [global::System.NonSerialized] public float minStayAtDistance; // 0x170
        [global::System.NonSerialized] public float maxStayAtDistance; // 0x174
        [global::System.NonSerialized] public bool allowSpecialAttacks; // 0x178
        [global::System.NonSerialized] public float basePowerupDropChance; // 0x17c
        public EnemyData enemyData
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this.__field_enemyData;
            }
            // RVA: 0x3734A0 VA: 0x1803734A0
            set
            {
                this.__field_enemyData = value;
            }
        }
        public float meshHeight
        {
            // RVA: 0x4AD730 VA: 0x1804AD730
            get
            {
                return this.__field_meshHeight;
            }
            // RVA: 0x4B1530 VA: 0x1804B1530
            set
            {
                this.__field_meshHeight = value;
            }
        }
        public float meshRadius
        {
            // RVA: 0x4B1490 VA: 0x1804B1490
            get
            {
                return this.__field_meshRadius;
            }
            // RVA: 0x4B1540 VA: 0x1804B1540
            set
            {
                this.__field_meshRadius = value;
            }
        }
        public Vector3 feetOffset
        {
            // RVA: 0x4B1450 VA: 0x1804B1450
            get
            {
                Vector3 __ret = default;
                float real1 = this.__field_feetOffset.x;
                float real2 = this.__field_feetOffset.y;
                __ret.x = real1;
                __ret.y = real2;
                float real3 = this.__field_feetOffset.z;
                __ret.z = real3;
                return __ret;
            }
            // RVA: 0x4B14F0 VA: 0x1804B14F0
            set
            {
                float real1 = value.x;
                float real2 = value.y;
                this.__field_feetOffset.x = real1;
                this.__field_feetOffset.y = real2;
                float real3 = value.z;
                this.__field_feetOffset.z = real3;
            }
        }
        public float hp
        {
            // RVA: 0x4B1480 VA: 0x1804B1480
            get
            {
                return this.__field_hp;
            }
            // RVA: 0x4B1520 VA: 0x1804B1520
            set
            {
                this.__field_hp = value;
            }
        }
        public uint id
        {
            // RVA: 0x3CD8A0 VA: 0x1803CD8A0
            get
            {
                return this.__field_id;
            }
            // RVA: 0x3CDA30 VA: 0x1803CDA30
            set
            {
                this.__field_id = value;
            }
        }
        public int waveNumber
        {
            // RVA: 0x4B14B0 VA: 0x1804B14B0
            get
            {
                return this.__field_waveNumber;
            }
            // RVA: 0x4B1570 VA: 0x1804B1570
            set
            {
                this.__field_waveNumber = value;
            }
        }
        public Rigidbody target
        {
            // RVA: 0x3CD890 VA: 0x1803CD890
            get
            {
                return this.__field_target;
            }
            // RVA: 0x4B1550 VA: 0x1804B1550
            set
            {
                this.__field_target = value;
            }
        }
        public float spawnedAtTime
        {
            // RVA: 0x4B14A0 VA: 0x1804B14A0
            get
            {
                return this.__field_spawnedAtTime;
            }
            // RVA: 0x35F260 VA: 0x18035F260
            set
            {
                this.__field_spawnedAtTime = value;
            }
        }
        public float extraKnockbackRes
        {
            // RVA: 0x4AD470 VA: 0x1804AD470
            get
            {
                return this.__field_extraKnockbackRes;
            }
            // RVA: 0x4B14E0 VA: 0x1804B14E0
            set
            {
                this.__field_extraKnockbackRes = value;
            }
        }
        public int armorCurrent
        {
            // RVA: 0x4B1430 VA: 0x1804B1430
            get
            {
                return this.__field_armorCurrent;
            }
            // RVA: 0x4B14C0 VA: 0x1804B14C0
            set
            {
                this.__field_armorCurrent = value;
            }
        }
        public int armorMax
        {
            // RVA: 0x4B1440 VA: 0x1804B1440
            get
            {
                return this.__field_armorMax;
            }
            // RVA: 0x4B14D0 VA: 0x1804B14D0
            set
            {
                this.__field_armorMax = value;
            }
        }
        public Transform followTarget
        {
            // RVA: 0x4B1470 VA: 0x1804B1470
            get
            {
                return this.__field_followTarget;
            }
            // RVA: 0x4B1500 VA: 0x1804B1500
            set
            {
                this.__field_followTarget = value;
            }
        }
        // RVA: 0x4ADB20 VA: 0x1804ADB20
        public void InitEnemy(uint id, EnemyData enemyData, Vector3 pos, int waveNumber, EEnemyFlag flag = (EEnemyFlag)0, bool canBeElite = true, float extraSizeMultiplier = 1f)
        {
            this.deathFunctionCalled = false;
            this.gameObject.SetActive(true);
            this.gameObject.layer = LayerMask.NameToLayer("Enemy");
            this.__field_enemyData = enemyData;
            this.__field_waveNumber = waveNumber;
            this.__field_id = id;
            this.__field_spawnedAtTime = MyTime.time;
            this.isInvulnerable = false;
            this.isDyingNextFrame = false;
            this.speedMultiplier = 1f;
            this.echoDamage = 0f;
            this.enemyFlag = flag;
            this.__field_armorCurrent = 0;
            this.__field_armorMax = 0;
            this.armor = 0f;
            Enemy.A_ArmorChanged?.Invoke(this, 0, 0);
            this.__field_extraKnockbackRes = 0f;
            if (canBeElite && (this.enemyFlag & EEnemyFlag.Elite) == 0 && EnemyStats.GetEliteChance(enemyData) > MyRandom.random.NextDouble()) this.enemyFlag |= EEnemyFlag.Elite;

            float scale = PlayerStats.GetStat(EStat.EnemySizeMultiplier) * enemyData.rendererScale;
            if ((this.enemyFlag & EEnemyFlag.Elite) != 0) scale *= this.eliteScaleMultiplier;
            scale *= extraSizeMultiplier;
            this.animatedMesh.SetAnimation(enemyData.animation);
            Transform r = this.renderer.transform;
            r.localScale = Vector3.one;
            r.localRotation = Quaternion.Euler(enemyData.rendererRotationOffset);
            this.enemyRenderer.Set(enemyData);
            this.dissolve.enabled = false;
            r.localPosition = Vector3.down * (enemyData.rendererOffset.y + this.renderer.bounds.size.y * 0.5f) * scale;
            r.localPosition += new Vector3(enemyData.rendererOffset.x, 0f, enemyData.rendererOffset.z) * scale;
            r.localScale = Vector3.one * scale;
            this.__field_meshHeight = enemyData.overrideHeight > 0f ? scale * enemyData.overrideHeight : this.renderer.bounds.size.y;
            Vector3 size = this.renderer.bounds.size;
            this.__field_meshRadius = Mathf.Max(size.x, size.z);
            this.dissolve.Reset();
            this.rb.mass = enemyData.mass;
            Vector3 center = pos + Vector3.up * this.__field_meshHeight * 0.5f;
            this.transform.position = center;
            this.rb.position = center;
            this.enemyMovement.Init();
            this.collider.radius = scale * enemyData.colliderRadius;
            this.collider.height = this.__field_meshHeight;
            this.collider.center = enemyData.colliderCenter * scale;

            this.__field_hp = this.controlHp = this.maxHp = EnemyStats.GetHp(this);
            this.__field_target = GameManager.Instance.GetPlayerMovement().rb;
            this.despawnAtTime = 0f;
            this.state = EEnemyState.Default;
            this.teleportTime = Enemy.defaultTeleportTime;
            this.ClearAllDebuffs();
            this.allowSpecialAttacks = true;
            if (flag == EEnemyFlag.Boss) this.SetBoss();
            else if (flag == EEnemyFlag.StageBoss)
            {
                this.CheckStatusSymbols();
                this.teleportTime = Enemy.bossTeleportTime;
                this.enemyMovement.Init();
            }
            else if (flag == EEnemyFlag.SummonerMiniboss)
            {
                this.SetBoss();
                int n = EnemyManager.Instance.summonerController.__field_minibossCount;
                float hpMultiplier = n == 0 ? 3f : n == 1 ? 9f : n == 2 ? 20f : n == 3 ? 40f : 1f;
                this.__field_hp = this.controlHp = this.maxHp = EnemyStats.GetHp(this) * hpMultiplier;
                this.enemyMovement.Init();
                Enemy.A_HealthChange?.Invoke(this);
            }
            this.specialAttackController = enemyData.specialAttacks.Length != 0 ? new SpecialAttackController(this) : null;
            this.startTeleportThresholdDistance = UnityEngine.Random.Range(1f, 2f) * GameManager.GetEnemyTeleportDistance();
            this.teleportCheckInterval = UnityEngine.Random.Range(1, 3) * 5f;
            this.nextTeleportTimeCheck = MyTime.time + this.teleportCheckInterval;
            this.StartCoroutine(this.StartTeleporting(this.transform.position, true));
            if (enemyData.minStayAtDistance > 0f)
            {
                float k = UnityEngine.Random.Range(0.75f, 1.5f);
                this.minStayAtDistance = k * enemyData.minStayAtDistance;
                this.maxStayAtDistance = k * enemyData.maxStayAtDistance;
                this.startTeleportThresholdDistance = this.maxStayAtDistance * 1.5f;
            }
            if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
            {
                this.animatedMesh.Pause();
                this.enemyMovement.StopMovement();
            }
            this.debuffCounts = new Dictionary<EDebuff, int> { { EDebuff.Stun, 0 }, { EDebuff.Freeze, 0 } };
            this.CheckStatusSymbols();
            Enemy.A_EnemySpawned?.Invoke(this);
            if (((int)this.enemyFlag & 54) != 0) Enemy.A_TargetOfInterestSpawn?.Invoke(this);
        }
        // RVA: 0x4B02A0 VA: 0x1804B02A0
        public void SetSpeedMultiplier(float f)
        {
            this.speedMultiplier = f;
        }
        // RVA: 0x4B0440 VA: 0x1804B0440
        public void SetSwarmMultiplierHp(float f)
        {
            float real1 = unchecked((uint)(((BitConverter.SingleToInt32Bits(f * this.__field_hp)) & ~(1 << 31)))) >= 2139095040 ? 3.4028235e+38f : (0f > f * this.__field_hp ? 0f : f * this.__field_hp);
            int num1 = (BitConverter.SingleToInt32Bits(f * this.__field_hp)) & ~(1 << 31);
            float real2 = f * this.__field_hp;
            this.__field_hp = real1;
            this.maxHp = real1;
            this.controlHp = real1;
        }
        // RVA: 0x4AD770 VA: 0x1804AD770
        public float GetSpeed()
        {
            float real2;
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 != null)
            {
                goto L_1804ad850;
            }
            L_1804ad84f:
            throw new NullReferenceException();
            L_1804ad850:
            if ((0f >= (this.__field_enemyData).minStayAtDistance) != true)
            {
                object obj3;
                if (this.enemyMovement == null)
                {
                    throw new NullReferenceException();
                }
                float real1 = this.enemyMovement.distanceToTarget;
                if (((real1) > (this.minStayAtDistance)) == false)
                {
                    obj3 = this.enemyMovement;
                }
                else
                {
                    if ((this.maxStayAtDistance > this.enemyMovement.distanceToTarget) == true)
                    {
                        EnemyMovementRb enemyMovementRb1 = this.enemyMovement;
                        real2 = 0f;
                        float real3 = this.maxStayAtDistance;
                        return real2;
                    }
                    obj3 = this.enemyMovement;
                    float real4 = this.maxStayAtDistance;
                }
            }
            float real5 = !((bool)(((int)(this.enemyFlag) & (int)(8)) != 0)) ? 1.0f : 1.1f;
            EnemyData enemyData2 = this.__field_enemyData;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            float real6 = EnemyStats.GetSpeed(enemyData2);
            real2 = real6 * real5 * this.speedMultiplier;
            return real2;
        }
        // RVA: 0x4AD470 VA: 0x1804AD470
        public float GetExtraKnockback()
        {
            return this.__field_extraKnockbackRes;
        }
        // RVA: 0x383BD0 VA: 0x180383BD0
        public int GetMoney()
        {
            return 1;
        }
        // RVA: 0x4AD2F0 VA: 0x1804AD2F0
        public void Freeze()
        {
            object obj1;
            if (this.animatedMesh == null)
            {
                obj1 = this.animatedMesh;
            }
            else
            {
                this.animatedMesh.Pause();
                if (this.enemyMovement == null)
                {
                    obj1 = this.enemyMovement;
                }
                else
                {
                    this.enemyMovement.StopMovement(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B0EC0 VA: 0x1804B0EC0
        public void UnFreeze()
        {
            object obj1;
            if (this.animatedMesh == null)
            {
                obj1 = this.animatedMesh;
            }
            else
            {
                this.animatedMesh.UnPause();
                if (this.enemyMovement == null)
                {
                    obj1 = this.enemyMovement;
                }
                else
                {
                    this.enemyMovement.StartMovement(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AC0E0 VA: 0x1804AC0E0
        public void CheckScale()
        {
            if (this.renderer == null)
            {
                Renderer renderer1 = this.renderer;
            }
            else
            {
                Transform transform1 = this.renderer.transform;
                if (transform1 == null)
                {
                    float real1 = this.defaultScale.x;
                    float real2 = this.defaultScale.y;
                    float real3 = this.defaultScale.z;
                }
                else
                {
                    float real4 = this.defaultScale.x;
                    float real5 = this.defaultScale.y;
                    float real6 = this.defaultScale.z;
                    transform1.localScale = new Vector3 { x = real4, y = real5, z = real6 };
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AED70 VA: 0x1804AED70
        public void MakeChallenge()
        {
            this.CheckStatusSymbols(); return;
        }
        // RVA: 0x4AC150 VA: 0x1804AC150
        public void CheckStatusSymbols()
        {
            if ((bool)(((int)(this.enemyFlag) & (int)(54)) != 0))
            {
                EnemyStatusSymbols enemyStatusSymbols1 = this.statusSymbols;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (enemyStatusSymbols1 == null)
                {
                    this.AddStatusSymbols();
                }
                EnemyStatusSymbols enemyStatusSymbols2 = this.statusSymbols;
                if (!(enemyStatusSymbols2 != null))
                {
                    return;
                }
                EnemyStatusSymbols enemyStatusSymbols3 = this.statusSymbols;
                bool flag4 = (bool)(((int)(this.enemyFlag) & (int)(1)) != 0);
                bool flag5 = (bool)(((int)(this.enemyFlag) & (int)(54)) != 0);
                bool flag6 = (bool)(((int)(this.enemyFlag) & (int)(8)) != 0);
                if (enemyStatusSymbols3 != null)
                {
                    enemyStatusSymbols3.Set(flag4, flag5, flag6);
                    return;
                }
            }
            else if ((bool)(((int)(this.enemyFlag) & (int)(1)) != 0))
            {
                var obj10 = this.statusSymbols;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (obj10 == null)
                {
                    this.AddStatusSymbols();
                }
                var obj11 = this.statusSymbols;
                if (!(obj11 != null))
                {
                    return;
                }
                EnemyStatusSymbols enemyStatusSymbols4 = this.statusSymbols;
                bool flag10 = (bool)(((int)(this.enemyFlag) & (int)(1)) != 0);
                bool flag11 = (bool)(((int)(this.enemyFlag) & (int)(54)) != 0);
                bool flag12 = (bool)(((int)(this.enemyFlag) & (int)(8)) != 0);
                if (enemyStatusSymbols4 != null)
                {
                    enemyStatusSymbols4.Set(flag10, flag11, flag12);
                    return;
                }
            }
            else
            {
                bool flag13 = (bool)(((int)(this.enemyFlag) & (int)(8)) != 0);
                if (flag13)
                {
                    var obj13 = this.statusSymbols;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (obj13 == null)
                    {
                        this.AddStatusSymbols();
                    }
                    var obj14 = this.statusSymbols;
                    if (!(obj14 != null))
                    {
                        return;
                    }
                    EnemyStatusSymbols enemyStatusSymbols5 = this.statusSymbols;
                    bool flag16 = (bool)(((int)(this.enemyFlag) & (int)(1)) != 0);
                    bool flag17 = (bool)(((int)(this.enemyFlag) & (int)(54)) != 0);
                    bool flag18 = (bool)(((int)(this.enemyFlag) & (int)(8)) != 0);
                    if (enemyStatusSymbols5 != null)
                    {
                        enemyStatusSymbols5.Set(flag16, flag17, flag18);
                        return;
                    }
                }
                else
                {
                    EnemyStatusSymbols enemyStatusSymbols7;
                    if (true == flag13)
                    {

                    }
                    EnemyStatusSymbols enemyStatusSymbols6 = this.statusSymbols;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (enemyStatusSymbols6 == null)
                    {
                        return;
                    }
                    if (this.statusSymbols == null)
                    {
                        enemyStatusSymbols7 = this.statusSymbols;
                    }
                    else
                    {
                        Transform transform1 = this.statusSymbols.transform;
                        if (transform1 != null)
                        {
                            global::WebPort.Raw.SetParent(transform1, null);
                            if (this.statusSymbols == null)
                            {
                                enemyStatusSymbols7 = this.statusSymbols;
                            }
                            else
                            {
                                Transform transform2 = this.statusSymbols.transform;
                                if (transform2 != null)
                                {
                                    Vector3 vector31 = Vector3.one;
                                    float real1 = vector31.z;
                                    float real2 = Vector3.one.x;
                                    float real3 = Vector3.one.y;
                                    Vector3 vector32 = Vector3.one;
                                    transform2.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                                    if (this.statusSymbols == null)
                                    {
                                        enemyStatusSymbols7 = this.statusSymbols;
                                    }
                                    else
                                    {
                                        GameObject gameObject1 = this.statusSymbols.gameObject;
                                        if (gameObject1 != null)
                                        {
                                            gameObject1.SetActive(false);
                                            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                                            PoolManager poolManager1 = PoolManager.Instance;
                                            if (poolManager1 != null)
                                            {
                                                if (this.statusSymbols == null)
                                                {
                                                    enemyStatusSymbols7 = this.statusSymbols;
                                                }
                                                else
                                                {
                                                    ObjectPool<GameObject> objectPool11 = poolManager1.enemyStatusSymbolsPool;
                                                    GameObject gameObject2 = this.statusSymbols.gameObject;
                                                    if (objectPool11 != null)
                                                    {
                                                        object obj27 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject2));
                                                        this.statusSymbols = null;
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
            throw new NullReferenceException();
        }
        // RVA: 0x4AD910 VA: 0x1804AD910
        public void Heal(int amount)
        {
            unsafe
            {
                float real1 = (float)(amount) + this.__field_hp;
                this.__field_hp = real1;
                if ((real1 > this.maxHp) != false)
                {
                    this.__field_hp = this.maxHp;
                    float real2 = this.maxHp;
                }
                this.controlHp = this.__field_hp;
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                int num1 = amount;
                EffectManager effectManager1 = EffectManager.Instance;
                string text1 = num1.ToString();
                string text2 = string.Concat("+", text1);
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real3 = vector31.x + Vector3.up.x;
                    float real4 = vector31.y + Vector3.up.y;
                    float real5 = vector31.z + Vector3.up.z;
                    if (effectManager1 == null)
                    {
                        float real6 = vector31.z;
                        float real7 = vector31.y;
                        float real8 = vector31.x;
                    }
                    else
                    {
                        Color color1 = Color.green;
                        float real12 = vector31.x + Vector3.up.x;
                        float real13 = vector31.y + Vector3.up.y;
                        float real14 = vector31.z + Vector3.up.z;
                        effectManager1.PopupText(text2, color1, new Vector3 { x = real3, y = real4, z = real5 }, 18);
                        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                        Action<Enemy> action11 = Enemy.A_HealthChange;
                        if (action11 != null)
                        {
                            action11.Invoke(this);
                        }
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4B0200 VA: 0x1804B0200
        public void SetBoss()
        {
            this.CheckStatusSymbols();
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            this.teleportTime = Enemy.bossTeleportTime;
            if (this.enemyMovement == null)
            {
                throw new NullReferenceException();
            }
            this.enemyMovement.Init(); return;
        }
        // RVA: 0x4B0150 VA: 0x1804B0150
        public void SetArmor(float newArmor, int current, int max)
        {
            unsafe
            {
                this.armor = newArmor;
                this.__field_armorCurrent = current;
                this.__field_armorMax = max;
                RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                Action<Enemy, int, int> action31 = Enemy.A_ArmorChanged;
                if (action31 != null)
                {
                    IntPtr num1 = default;
                    action31.Invoke(this, current, max);
                }
                return;
            }
        }
        // RVA: 0x4B02B0 VA: 0x1804B02B0
        public void SetSummonerMiniboss()
        {
            unsafe
            {
                this.SetBoss();
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                EnemyManager enemyManager1 = EnemyManager.Instance;
                if (enemyManager1 != null)
                {
                    SummonerController summonerController1 = enemyManager1.summonerController;
                    if (summonerController1 != null)
                    {
                        float real4;
                        int num1 = summonerController1.__field_minibossCount;
                        float real1;
                        if (num1 == 0)
                        {
                            real4 = 3.0f;
                            real1 = num1 != 2 ? num1 != 3 ? real4 : 40.0f : 20.0f;
                        }
                        else if (num1 != 1)
                        {
                            real4 = 1.0f;
                            real1 = num1 != 2 ? num1 != 3 ? real4 : 40.0f : 20.0f;
                        }
                        else
                        {
                            real1 = 9.0f;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                        float real2 = EnemyStats.GetHp(this);
                        this.controlHp = real2 * real1;
                        float real3 = EnemyStats.GetHp(this);
                        this.__field_hp = real3 * real1;
                        this.controlHp = real3 * real1;
                        this.maxHp = real3 * real1;
                        if (this.enemyMovement == null)
                        {
                            EnemyMovementRb enemyMovementRb1 = this.enemyMovement;
                        }
                        else
                        {
                            this.enemyMovement.Init();
                            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                            Action<Enemy> action11 = Enemy.A_HealthChange;
                            if (action11 == null)
                            {
                                return;
                            }
                            action11.Invoke(this);
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4AEBD0 VA: 0x1804AEBD0
        public bool IsStageBoss()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(4)) != 0);
        }
        // RVA: 0x4AEA50 VA: 0x1804AEA50
        public bool IsBoss()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(54)) != 0);
        }
        // RVA: 0x4AEAE0 VA: 0x1804AEAE0
        public bool IsElite()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(1)) != 0);
        }
        // RVA: 0x4AEA70 VA: 0x1804AEA70
        public bool IsChallenge()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(8)) != 0);
        }
        // RVA: 0x4AEAC0 VA: 0x1804AEAC0
        public bool IsEliteChallenge()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(this.eliteChallengeFlags)) == (int)(this.eliteChallengeFlags));
        }
        // RVA: 0x4AEB00 VA: 0x1804AEB00
        public bool IsFinalBoss()
        {
            return (bool)(((int)(this.enemyFlag) & (int)(32)) != 0);
        }
        // RVA: 0x4B0280 VA: 0x1804B0280
        public void SetMinibossGoon(float hp)
        {
            this.__field_hp = hp;
            this.maxHp = hp;
            this.controlHp = hp;
        }
        // RVA: 0x4AB360 VA: 0x1804AB360
        public void AddStatusSymbols()
        {
            EnemyStatusSymbols enemyStatusSymbols1 = this.statusSymbols;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemyStatusSymbols1 != null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 != null)
            {
                ObjectPool<GameObject> objectPool11 = poolManager1.enemyStatusSymbolsPool;
                if (objectPool11 != null)
                {
                    GameObject gameObject1 = objectPool11.Get();
                    if (gameObject1 == null)
                    {
                        return;
                    }
                    if (gameObject1 != null)
                    {
                        object obj8;
                        EnemyStatusSymbols enemyStatusSymbols2 = gameObject1.GetComponent<EnemyStatusSymbols>();
                        this.statusSymbols = enemyStatusSymbols2;
                        if (this.statusSymbols == null)
                        {
                            obj8 = this.statusSymbols;
                        }
                        else
                        {
                            GameObject gameObject2 = this.statusSymbols.gameObject;
                            if (gameObject2 != null)
                            {
                                gameObject2.SetActive(true);
                                if (this.statusSymbols == null)
                                {
                                    obj8 = this.statusSymbols;
                                }
                                else
                                {
                                    Transform transform1 = this.statusSymbols.transform;
                                    if (transform1 != null)
                                    {
                                        global::WebPort.Raw.SetParent(transform1, null);
                                        if (this.statusSymbols == null)
                                        {
                                            obj8 = this.statusSymbols;
                                        }
                                        else
                                        {
                                            Transform transform2 = this.statusSymbols.transform;
                                            if (transform2 != null)
                                            {
                                                Vector3 vector31 = Vector3.one;
                                                float real2 = vector31.z;
                                                float real3 = Vector3.one.x;
                                                float real4 = Vector3.one.y;
                                                Vector3 vector32 = Vector3.one;
                                                transform2.localScale = new Vector3 { x = real3, y = real4, z = real2 };
                                                if (this.statusSymbols == null)
                                                {
                                                    obj8 = this.statusSymbols;
                                                }
                                                else
                                                {
                                                    Transform transform3 = this.statusSymbols.transform;
                                                    if (this.renderer == null)
                                                    {
                                                        obj8 = this.renderer;
                                                    }
                                                    else
                                                    {
                                                        Transform transform4 = this.renderer.transform;
                                                        if (transform4 != null)
                                                        {
                                                            Vector3 vector33 = transform4.position;
                                                            float real5 = this.__field_meshHeight + 0.5f;
                                                            float real6 = real5 * Vector3.up.z + vector33.z;
                                                            float real7 = ((this.__field_meshHeight + 0.5f) * Vector3.up).x + vector33.x;
                                                            float real8 = real5 * Vector3.up.y + vector33.y;
                                                            if (transform3 == null)
                                                            {
                                                                float real9 = vector33.z;
                                                                float real10 = vector33.y;
                                                                float real11 = vector33.x;
                                                            }
                                                            else
                                                            {
                                                                transform3.position = new Vector3 { x = real7, y = real8, z = real6 };
                                                                if (this.statusSymbols == null)
                                                                {
                                                                    obj8 = this.statusSymbols;
                                                                }
                                                                else
                                                                {
                                                                    Transform transform5 = this.statusSymbols.transform;
                                                                    if (this.renderer == null)
                                                                    {
                                                                        obj8 = this.renderer;
                                                                    }
                                                                    else
                                                                    {
                                                                        Transform transform6 = this.renderer.transform;
                                                                        if (transform5 != null)
                                                                        {
                                                                            global::WebPort.Raw.SetParent(transform5, transform6);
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
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AFF30 VA: 0x1804AFF30
        public void RemoveStatusSymbols()
        {
            EnemyStatusSymbols enemyStatusSymbols2;
            EnemyStatusSymbols enemyStatusSymbols1 = this.statusSymbols;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemyStatusSymbols1 == null)
            {
                return;
            }
            if (this.statusSymbols == null)
            {
                enemyStatusSymbols2 = this.statusSymbols;
            }
            else
            {
                Transform transform1 = this.statusSymbols.transform;
                if (transform1 != null)
                {
                    global::WebPort.Raw.SetParent(transform1, null);
                    if (this.statusSymbols == null)
                    {
                        enemyStatusSymbols2 = this.statusSymbols;
                    }
                    else
                    {
                        Transform transform2 = this.statusSymbols.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector31 = Vector3.one;
                            float real1 = vector31.z;
                            float real2 = Vector3.one.x;
                            float real3 = Vector3.one.y;
                            Vector3 vector32 = Vector3.one;
                            transform2.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                            if (this.statusSymbols == null)
                            {
                                enemyStatusSymbols2 = this.statusSymbols;
                            }
                            else
                            {
                                GameObject gameObject1 = this.statusSymbols.gameObject;
                                if (gameObject1 != null)
                                {
                                    gameObject1.SetActive(false);
                                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                                    PoolManager poolManager1 = PoolManager.Instance;
                                    if (poolManager1 != null)
                                    {
                                        if (this.statusSymbols == null)
                                        {
                                            enemyStatusSymbols2 = this.statusSymbols;
                                        }
                                        else
                                        {
                                            ObjectPool<GameObject> objectPool11 = poolManager1.enemyStatusSymbolsPool;
                                            GameObject gameObject2 = this.statusSymbols.gameObject;
                                            if (objectPool11 != null)
                                            {
                                                object obj14 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject2));
                                                this.statusSymbols = null;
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
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void ResetUi()
        {
        }
        // RVA: 0x4AB6A0 VA: 0x1804AB6A0
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action<bool> action11 = MyTime.A_Pause;
            Action<bool> action12 = new Action<bool>(this.OnPaused);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Pause = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Pause = null;
            }
            if (this.dissolve == null)
            {
                EnemyDissolve enemyDissolve1 = this.dissolve;
            }
            else
            {
                Action action1 = this.dissolve.A_DissolveFinished;
                EnemyDissolve enemyDissolve2 = this.dissolve;
                Action action2 = new Action(this.OnDissolveFinished);
                Delegate delegate2 = Delegate.Combine(action1, action2);
                if (delegate2 != null)
                {
                    Action action = delegate2 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    enemyDissolve2.A_DissolveFinished = action;
                    Action action3 = delegate2 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    enemyDissolve2.A_DissolveFinished = null;
                }
                Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
                Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
                Delegate delegate3 = Delegate.Combine(action21, action22);
                if (delegate3 != null)
                {
                    Action<EStatusEffect, bool> action23 = delegate3 as Action<EStatusEffect, bool>;
                    if (action23 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerStatusEffects.A_StatusEffectAdded = action23;
                    Action<EStatusEffect, bool> action24 = delegate3 as Action<EStatusEffect, bool>;
                    if (action24 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerStatusEffects.A_StatusEffectAdded = null;
                }
                Action<EStatusEffect> action15 = PlayerStatusEffects.A_StatusEffectRemoved;
                Action<EStatusEffect> action16 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
                Delegate delegate4 = Delegate.Combine(action15, action16);
                if (delegate4 != null)
                {
                    Action<EStatusEffect> action17 = delegate4 as Action<EStatusEffect>;
                    if (action17 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerStatusEffects.A_StatusEffectRemoved = action17;
                    Action<EStatusEffect> action18 = delegate4 as Action<EStatusEffect>;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerStatusEffects.A_StatusEffectRemoved = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                if (MyRandom.random == null)
                {
                    System.Random random1 = MyRandom.random;
                }
                else
                {
                    double real1 = MyRandom.random.NextDouble();
                    this.teleportCheckInterval = (float)(real1) + (float)(real1) + 4.0f;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AF460 VA: 0x1804AF460
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action<bool> action11 = MyTime.A_Pause;
            Action<bool> action12 = new Action<bool>(this.OnPaused);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Pause = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Pause = null;
            }
            if (this.dissolve == null)
            {
                throw new NullReferenceException();
            }
            Action action1 = this.dissolve.A_DissolveFinished;
            EnemyDissolve enemyDissolve1 = this.dissolve;
            Action action2 = new Action(this.OnDissolveFinished);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                enemyDissolve1.A_DissolveFinished = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                enemyDissolve1.A_DissolveFinished = null;
            }
            Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
            Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
            Delegate delegate3 = Delegate.Remove(action21, action22);
            if (delegate3 != null)
            {
                Action<EStatusEffect, bool> action23 = delegate3 as Action<EStatusEffect, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatusEffects.A_StatusEffectAdded = action23;
                Action<EStatusEffect, bool> action24 = delegate3 as Action<EStatusEffect, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatusEffects.A_StatusEffectAdded = null;
            }
            Action<EStatusEffect> action15 = PlayerStatusEffects.A_StatusEffectRemoved;
            Action<EStatusEffect> action16 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
            Delegate delegate4 = Delegate.Remove(action15, action16);
            if (delegate4 != null)
            {
                Action<EStatusEffect> action17 = delegate4 as Action<EStatusEffect>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatusEffects.A_StatusEffectRemoved = action17;
                Action<EStatusEffect> action18 = delegate4 as Action<EStatusEffect>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatusEffects.A_StatusEffectRemoved = null;
            }
        }
        // RVA: 0x4AF890 VA: 0x1804AF890
        public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
        {
            object obj1;
            if (eStatusEffect != EStatusEffect.TimeFreeze)
            {
                return;
            }
            if (this.animatedMesh == null)
            {
                obj1 = this.animatedMesh;
            }
            else
            {
                this.animatedMesh.Pause();
                if (this.enemyMovement == null)
                {
                    obj1 = this.enemyMovement;
                }
                else
                {
                    this.enemyMovement.StopMovement();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AF8D0 VA: 0x1804AF8D0
        public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
        {
            object obj1;
            if (eStatusEffect != EStatusEffect.TimeFreeze)
            {
                return;
            }
            if (this.animatedMesh == null)
            {
                obj1 = this.animatedMesh;
            }
            else
            {
                this.animatedMesh.UnPause();
                if (this.enemyMovement == null)
                {
                    obj1 = this.enemyMovement;
                }
                else
                {
                    this.enemyMovement.StartMovement();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B04C0 VA: 0x1804B04C0
        public IEnumerator StartTeleporting(Vector3 toPosition, bool skipStart = false)
        {
            Enemy._StartTeleporting_d__110 obj1 = (global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110));
            obj1.__1__state = 0;
            obj1.__4__this = this;
            float real1 = toPosition.x;
            float real2 = toPosition.y;
            obj1.toPosition.x = real1;
            obj1.toPosition.y = real2;
            float real3 = toPosition.z;
            obj1.toPosition.z = real3;
            obj1.skipStart = skipStart;
            return obj1;
        }
        // RVA: 0x4ACF60 VA: 0x1804ACF60
        public IEnumerator Despawn()
        {
            Enemy._Despawn_d__111 obj3 = (global::Assets.Scripts.Actors.Enemies.Enemy._Despawn_d__111)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.Enemies.Enemy._Despawn_d__111));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4AC700 VA: 0x1804AC700
        public void DamageFromPlayerWeapon(DamageContainer dc)
        {
            this.Damage(dc);
            if (dc != null)
            {
                if (((dc.procCoefficient) > (0f)) == false)
                {
                    float real1 = dc.procCoefficient;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj4;
                    if (myPlayer1.inventory == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else
                    {
                        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            obj4 = myPlayer1.inventory;
                        }
                        else
                        {
                            itemInventory1.PostDamage(dc);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AC650 VA: 0x1804AC650
        public void DamageFromPlayerOther(DamageContainer dc)
        {
            this.Damage(dc);
            if (dc != null)
            {
                if (((dc.procCoefficient) > (0f)) == false)
                {
                    float real1 = dc.procCoefficient;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj4;
                    if (myPlayer1.inventory == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else
                    {
                        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            obj4 = myPlayer1.inventory;
                        }
                        else
                        {
                            itemInventory1.PostDamage(dc);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AC640 VA: 0x1804AC640
        public void DamageExternal(DamageContainer dc)
        {
            this.Damage(dc); return;
        }
        // RVA: 0x4AD8B0 VA: 0x1804AD8B0
        public bool HasDebuff(EDebuff debuff)
        {
            if (this.debuffs == null)
            {
                throw new NullReferenceException();
            }
            return this.debuffs.ContainsKey(debuff);
        }
        // RVA: 0x4AFAE0 VA: 0x1804AFAE0
        public void ReleaseEcho()
        {
            unsafe
            {
                if ((0f >= this.echoDamage) != true)
                {
                    Type type1 = typeof(EDebuff);
                    string text1 = (EDebuff.Echo).ToString();
                    DamageContainer damageContainer1 = (global::Assets.Scripts.Actors.DamageContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.DamageContainer));
                    damageContainer1.damageSource = text1;
                    damageContainer1.procCoefficient = 0.0f;
                    damageContainer1.direction.x = default;
                    damageContainer1.direction.y = default;
                    { damageContainer1.direction.z = default; damageContainer1.damage = default; }
                    damageContainer1.crit = false;
                    damageContainer1.knockback = 0.0f;
                    damageContainer1.enemy = null;
                    damageContainer1.damageEffect = EDamageEffect.None;
                    damageContainer1.element = EElement.Neutral;
                    damageContainer1.damageBlockedByArmor = 0;
                    damageContainer1.isExecute = false;
                    damageContainer1.canProcJoe = false;
                    damageContainer1.damage = this.echoDamage;
                    damageContainer1.damageEffect = EDamageEffect.Echo;
                    damageContainer1.enemy = this;
                    this.DamageFromPlayerWeapon(damageContainer1);
                    this.echoDamage = 0.0f;
                }
                return;
            }
        }
        // RVA: 0x4AC7B0 VA: 0x1804AC7B0
        public void Damage(DamageContainer dc)
        {
            if (this.__field_hp <= 0f || this.state == EEnemyState.Teleporting || this.isInvulnerable) return;
            if (Mathf.Abs(this.controlHp - this.__field_hp) > 2f) Enemy.A_HpTamper?.Invoke();
            if (((int)this.enemyFlag & 1) != 0) dc.damage *= PlayerStats.GetStat(EStat.EliteDamageMultiplier);
            if (this.debuffs.ContainsKey(EDebuff.Echo)) this.echoDamage += dc.damage;
            if (this.armor > 0f && ((int)dc.flags & 5) != 5) dc.damage *= 1f - this.armor;
            float hp = Mathf.Max(0f, this.__field_hp - dc.damage);
            this.__field_hp = hp;
            this.controlHp = hp;
            if (hp <= 0f) this.EnemyDied(dc);
            else
            {
                if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_flash == 1 && MyTime.time > this.readyToFlashTime)
                {
                    if (this.renderer != null) this.renderer.material = this.whiteMaterial;
                    this.flashing = true;
                    this.stopFlashTime = MyTime.time + this.flashTime;
                    this.readyToFlashTime = this.stopFlashTime + this.flashInterval;
                }
                if (this.__field_enemyData.despawnTime > 0f && this.despawnAtTime <= 0f) this.despawnAtTime = MyTime.time + this.__field_enemyData.despawnTime;
            }
            EffectManager.Instance.NewDamageNumbers(dc, this);
            if (dc.knockback > 0f) this.enemyMovement.Knockback(dc);
            Enemy.A_Damage?.Invoke(this, dc);
            this.A_DamageNonStatic?.Invoke(this, dc);
        }
        // RVA: 0x4AEE30 VA: 0x1804AEE30
        public void MakeWhite()
        {
            if (this.renderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.renderer)).material = (Material)(object)(this.whiteMaterial);
            this.CancelInvoke("ResetMaterial"); return;
        }
        // RVA: 0x4AEC60 VA: 0x1804AEC60
        public void Kill(string damageSource = "Unkown")
        {
            unsafe
            {
                DamageContainer damageContainer1 = (global::Assets.Scripts.Actors.DamageContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.DamageContainer));
                damageContainer1.damageSource = damageSource;
                damageContainer1.procCoefficient = 0.0f;
                damageContainer1.direction.x = default;
                damageContainer1.direction.y = default;
                { damageContainer1.direction.z = default; damageContainer1.damage = default; }
                damageContainer1.crit = false;
                damageContainer1.knockback = 0.0f;
                damageContainer1.enemy = null;
                damageContainer1.damageEffect = EDamageEffect.None;
                damageContainer1.element = EElement.Neutral;
                damageContainer1.damageBlockedByArmor = 0;
                damageContainer1.crit = false;
                damageContainer1.isExecute = false;
                damageContainer1.canProcJoe = false;
                damageContainer1.damage = this.__field_hp + 1.0f;
                damageContainer1.direction.x = Vector3.zero.x;
                damageContainer1.direction.y = Vector3.zero.y;
                float real1 = Vector3.zero.z;
                Vector3 vector31 = Vector3.zero;
                damageContainer1.direction.z = real1;
                damageContainer1.knockback = 0.0f;
                float real2 = this.__field_hp;
                if (((real2) > (damageContainer1.damage)) != false)
                {
                    damageContainer1.damage = real2 + 1.0f;
                }
                this.Damage(damageContainer1); return;
            }
        }
        // RVA: 0x4ABC00 VA: 0x1804ABC00
        public bool CanTakeDamage()
        {
            bool flag1 = (0f >= this.__field_hp) == false;
            if ((0f >= this.__field_hp) != false)
            {
                return false;
            }
            if (this.state == EEnemyState.Teleporting)
            {
                return false;
            }
            return !this.isInvulnerable;
        }
        // RVA: 0x4AED80 VA: 0x1804AED80
        public void MakeInvulnerable(bool invulnerable)
        {
            unsafe
            {
                this.isInvulnerable = invulnerable;
                if (this.enemyRenderer == null)
                {
                    throw new NullReferenceException();
                }
                this.enemyRenderer.SetInvulnerable(invulnerable);
                this.QueueClearAllDebuffs();
                RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                Action<Enemy, bool> action21 = Enemy.A_InvulnerableChanged;
                if (action21 != null)
                {
                    action21.Invoke(this, invulnerable);
                }
                return;
            }
        }
        // RVA: 0x4ACFD0 VA: 0x1804ACFD0
        public void DiedNextFrame()
        {
            this.isDyingNextFrame = true;
            this.Invoke("EnemyDied", 0f); return;
        }
        // RVA: 0x4AD180 VA: 0x1804AD180
        public void EnemyDied()
        {
            unsafe
            {
                DamageContainer damageContainer1 = (global::Assets.Scripts.Actors.DamageContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.DamageContainer));
                damageContainer1.damageSource = "Unknown";
                damageContainer1.procCoefficient = 0.0f;
                damageContainer1.direction.x = default;
                damageContainer1.direction.y = default;
                { damageContainer1.direction.z = default; damageContainer1.damage = default; }
                damageContainer1.crit = false;
                damageContainer1.knockback = 0.0f;
                damageContainer1.enemy = null;
                damageContainer1.damageEffect = EDamageEffect.None;
                damageContainer1.element = EElement.Neutral;
                damageContainer1.damageBlockedByArmor = 0;
                damageContainer1.isExecute = false;
                damageContainer1.canProcJoe = false;
                this.EnemyDied(damageContainer1); return;
            }
        }
        // RVA: 0x4AD060 VA: 0x1804AD060
        public void EnemyDied(DamageContainer dc)
        {
            unsafe
            {
                if (this.deathFunctionCalled)
                {
                    return;
                }
                this.deathFunctionCalled = true;
                this.__field_hp = 0.0f;
                this.controlHp = 0.0f;
                GameObject gameObject1 = this.gameObject;
                int num1 = LayerMask.NameToLayer("Default");
                if (gameObject1 != null)
                {
                    gameObject1.layer = num1;
                    if (this.enemyMovement == null)
                    {
                        EnemyMovementRb enemyMovementRb1 = this.enemyMovement;
                    }
                    else
                    {
                        this.enemyMovement.StopMovement();
                        EnemyBehaviour.DeathBehaviour(this);
                        this.StopAllCoroutines();
                        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                        Enemy.deaths += 1;
                        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
                        if (action21 == null)
                        {
                            return;
                        }
                        action21.Invoke(this, dc);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4AF870 VA: 0x1804AF870
        public void OnPaused(bool paused)
        {
            if (this.enemyMovement == null)
            {
                throw new NullReferenceException();
            }
            this.enemyMovement.Pause(paused); return;
        }
        // RVA: 0x4AF860 VA: 0x1804AF860
        public void OnDissolveFinished()
        {
            this.ReleaseToPool(); return;
        }
        // RVA: 0x4AFC10 VA: 0x1804AFC10
        public void ReleaseToPoolNextFrame()
        {
            this.Invoke("ReleaseToPool", 0f); return;
        }
        // RVA: 0x4AFC50 VA: 0x1804AFC50
        public void ReleaseToPool()
        {
            unsafe
            {
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        ObjectPool<GameObject> objectPool11 = poolManager1.enemyPool;
                        GameObject gameObject2 = this.gameObject;
                        if (objectPool11 != null)
                        {
                            object obj7 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject2));
                            this.ClearAllDebuffs();
                            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                            Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
                            if (action11 != null)
                            {
                                action11.Invoke(this);
                            }
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4AEE90 VA: 0x1804AEE90
        public void MyFixedUpdate()
        {
            if (!this.gameObject.activeInHierarchy) return;
            if (this.allowSpecialAttacks) this.specialAttackController?.Tick();
            this.TryTeleport();
            if (this.__field_enemyData.despawnTime > 0f && this.despawnAtTime > 0f && MyTime.time > this.despawnAtTime && this.state != EEnemyState.Teleporting)
                this.StartCoroutine(this.Despawn());
            this.enemyMovement.MyFixedUpdate();
            EnemyBehaviour.FixedUpdate(this);
            this.VerifyPosition();
            if (this.flashing && MyTime.time > this.stopFlashTime)
            {
                this.flashing = false;
                if (this.__field_hp > 0f) this.renderer.material = this.__field_enemyData.material;
            }
            this._toAddBuffer.Clear();
            foreach (AddDebuffContainer c in this.debuffsToAdd.Values) this._toAddBuffer.Add(c);
            foreach (AddDebuffContainer c in this._toAddBuffer) this.AddDebuffImplementation(c);
            this.debuffsToAdd.Clear();
        }
        // RVA: 0x4AB190 VA: 0x1804AB190
        public void AddDebuff(EDebuff eDebuff, DamageContainer dc, float duration, int stacks = 1)
        {
            Dictionary<EDebuff, AddDebuffContainer> dictionary21;
            if (this.isInvulnerable)
            {
                return;
            }
            if (this.debuffsToAdd == null)
            {
                dictionary21 = this.debuffsToAdd;
            }
            else
            {
                if (!(this.debuffsToAdd.ContainsKey(eDebuff)))
                {
                    Dictionary<EDebuff, AddDebuffContainer> dictionary22 = this.debuffsToAdd;
                    if (dictionary22 == null)
                    {
                        throw new NullReferenceException();
                    }
                    (dictionary22).Add(eDebuff, new AddDebuffContainer { eDebuff = eDebuff, dc = dc, duration = duration, stacks = stacks });
                    return;
                }
                if (this.debuffsToAdd == null)
                {
                    Dictionary<EDebuff, AddDebuffContainer> dictionary23 = this.debuffsToAdd;
                }
                else
                {
                    Dictionary<EDebuff, AddDebuffContainer> dictionary24 = this.debuffsToAdd;
                    AddDebuffContainer addDebuffContainer1 = dictionary24[eDebuff];
                    if (this.debuffsToAdd == null)
                    {
                        int num3 = addDebuffContainer1.stacks;
                        float real2 = addDebuffContainer1.duration;
                        DamageContainer damageContainer1 = addDebuffContainer1.dc;
                        EDebuff eDebuff1 = addDebuffContainer1.eDebuff;
                        var obj20 = this.debuffsToAdd;
                    }
                    else
                    {
                        int num4 = addDebuffContainer1.stacks;
                        float real3 = addDebuffContainer1.duration;
                        DamageContainer damageContainer2 = addDebuffContainer1.dc;
                        EDebuff eDebuff2 = addDebuffContainer1.eDebuff;
                        AddDebuffContainer addDebuffContainer2 = this.debuffsToAdd[eDebuff];
                        if (this.debuffsToAdd == null)
                        {
                            int num5 = addDebuffContainer2.stacks;
                            float real4 = addDebuffContainer2.duration;
                            DamageContainer damageContainer3 = addDebuffContainer2.dc;
                            EDebuff eDebuff3 = addDebuffContainer2.eDebuff;
                            dictionary21 = this.debuffsToAdd;
                        }
                        else
                        {
                            float real5 = (addDebuffContainer2.duration > duration ? addDebuffContainer2.duration : duration);
                            int num6 = addDebuffContainer2.stacks;
                            float real6 = addDebuffContainer2.duration;
                            DamageContainer damageContainer4 = addDebuffContainer2.dc;
                            EDebuff eDebuff4 = addDebuffContainer2.eDebuff;
                            this.debuffsToAdd[eDebuff] = new AddDebuffContainer { eDebuff = eDebuff2, dc = damageContainer2, duration = real5, stacks = num4 + stacks };
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AAF20 VA: 0x1804AAF20
        public void AddDebuffImplementation(AddDebuffContainer debuffContainer)
        {
            EDebuff e = debuffContainer.eDebuff;
            if (this.debuffCounts.ContainsKey(e) && (e & EDebuff.DebuffsWithCap) != 0)
            {
                this.debuffCounts[e]++;
                if (this.debuffCounts[e] > EnemyStats.GetCapCC()) return;
            }
            if (this.debuffs.TryGetValue(e, out EnemyDebuff d))
            {
                d.AddStacks(debuffContainer.stacks);
                int ticks = d.GetTicks(debuffContainer.duration);
                if (ticks > d.__field_ticksLeft) d.__field_ticksLeft = ticks;
                d.OnRefresh();
            }
            else
            {
                d = DebuffFactory.GetDebuff(e, this, debuffContainer.dc, debuffContainer.duration, debuffContainer.stacks);
                if (d != null) this.debuffs.Add(e, d);
            }
            this.A_DebuffAdded?.Invoke(e);
        }
        // RVA: 0x4AFD70 VA: 0x1804AFD70
        public void RemoveDebuff(EDebuff debuff, bool fromDeath)
        {
            if (!this.debuffs.TryGetValue(debuff, out EnemyDebuff d)) return;
            d.OnRemove(fromDeath);
            DebuffFactory.debuffPools[debuff].Release(d);
            this.debuffs.Remove(debuff);
            this.A_DebuffRemoved?.Invoke(debuff);
        }
        // RVA: 0x4ACC60 VA: 0x1804ACC60
        public void DebuffTick()
        {
            if (!this.gameObject.activeInHierarchy) return;
            foreach (EnemyDebuff d in this.debuffs.Values)
            {
                d.Tick();
                if (d.__field_ticksLeft <= 0) this.debuffsToRemove.Add(d.GetDebuffType());
            }
            if (this.debuffsToRemove.Count <= 0) return;
            foreach (EDebuff e in this.debuffsToRemove) this.RemoveDebuff(e, false);
            this.debuffsToRemove.Clear();
        }
        // RVA: 0x4AF910 VA: 0x1804AF910
        public void QueueClearAllDebuffs()
        {
            if (this.debuffs == null)
            {
                Dictionary<EDebuff, EnemyDebuff> dictionary21 = this.debuffs;
            }
            else
            {
                var obj4 = (this.debuffs.Keys);
                if (obj4 != null)
                {
                    long num1;
                    var __e80466_0 = this.debuffs.Keys.GetEnumerator();
                    ;
                    ;
                    num1 = 0;
                    object obj9 = null;
                    try
                    {
                        while (true)
                        {
                            if (!((bool)__e80466_0.MoveNext()))
                            {
                                break;
                            }
                            if (this.debuffsToRemove == null)
                            {
                                throw new NullReferenceException();
                            }
                            var obj10 = (this.debuffsToRemove.Add(__e80466_0.Current));
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        object obj11 = null;
                        throw;
                    }
                    object obj12 = null;
                    return;
                }
            }
            throw new NullReferenceException();
            L_1804afa4a:
            throw new NullReferenceException();
        }
        // RVA: 0x4AC480 VA: 0x1804AC480
        public void ClearAllDebuffs()
        {
            unsafe
            {
                object obj4;
                Enemy enemy1 = this;
                if (this.debuffs == null)
                {
                    obj4 = this.debuffs;
                }
                else
                {
                    var enumerable11 = this.debuffs.Values;
                    List<EnemyDebuff> list11 = Enumerable.ToList(enumerable11);
                    if (list11 != null)
                    {
                        Enemy enemy2;
                        List<EnemyDebuff>.Enumerator list12 = list11.GetEnumerator();
                        List<EnemyDebuff>.Enumerator list13 = list12;
                        ;
                        long num1 = 0;
                        object obj10 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(list13.MoveNext()))
                                {
                                    break;
                                }
                                if (list13.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                EDebuff eDebuff1 = list13.Current.GetDebuffType();
                                this.RemoveDebuff(eDebuff1, true);
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                            enemy2 = enemy1;
                        }
                        list13.Dispose();
                        enemy2 = this;
                        if (enemy2.debuffs == null)
                        {
                            obj4 = enemy2.debuffs;
                        }
                        else
                        {
                            enemy2.debuffs.Clear();
                            if (enemy2.debuffsToAdd == null)
                            {
                                obj4 = enemy2.debuffsToAdd;
                            }
                            else
                            {
                                enemy2.debuffsToAdd.Clear();
                                return;
                            }
                        }
                    }
                }
                throw new NullReferenceException();
                L_1804ac62a:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4ABC30 VA: 0x1804ABC30
        public void Charm(DamageContainer dc, float duration)
        {
            if (!this.isInvulnerable)
            {
                if (!this.debuffsToAdd.TryGetValue(EDebuff.Charm, out AddDebuffContainer c)) this.debuffsToAdd.Add(EDebuff.Charm, new AddDebuffContainer(EDebuff.Charm, dc, duration));
                else { c.duration = duration; c.stacks++; this.debuffsToAdd[EDebuff.Charm] = c; }
            }
            this.enemyMovement.state = EnemyMovementRb.State.Charmed;
            if (this.__field_target == MyPlayer.Instance.playerMovement.rb) this.__field_target = GameManager.Instance.GetPlayerMovement().rb;
            GameObject fx = PoolManager.Instance.charmPool.Get();
            if (fx != null) fx.transform.position = this.transform.position + Vector3.up * this.__field_meshHeight * 0.7f + Vector3.down;
        }
        // RVA: 0x4AFA60 VA: 0x1804AFA60
        public void ReleaseCharm()
        {
            if (this.enemyMovement == null)
            {
                var obj1 = this.enemyMovement;
            }
            else
            {
                this.enemyMovement.state = EnemyMovementRb.State.Normal;
                if (GameManager.Instance == null)
                {
                    var obj2 = GameManager.Instance;
                }
                else
                {
                    PlayerMovement playerMovement1 = GameManager.Instance.GetPlayerMovement();
                    if (playerMovement1 != null)
                    {
                        this.__field_target = playerMovement1.rb;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AD230 VA: 0x1804AD230
        public void FindTarget()
        {
            if (GameManager.Instance == null)
            {
                GameManager gameManager1 = GameManager.Instance;
            }
            else
            {
                PlayerMovement playerMovement1 = GameManager.Instance.GetPlayerMovement();
                if (playerMovement1 != null)
                {
                    this.__field_target = playerMovement1.rb;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B0F00 VA: 0x1804B0F00
        public void VerifyPosition()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextVerifyTime > MyTime.time) == true)
            {
                float real1 = this.nextVerifyTime;
                return;
            }
            float real2 = MyTime.time + 5.0f;
            this.nextVerifyTime = real2;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real3 = vector31.z;
            float real4 = vector31.y;
            float real5 = vector31.x;
            RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
            float real6 = MapInfo.DespawnEnemyHeight();
            if (((real6 + 1.0f) >= (real4)) != false)
            {
                if ((bool)(((int)(this.enemyFlag) & (int)(54)) != 0))
                {
                    EnemyData enemyData1 = this.__field_enemyData;
                    RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                    float real12 = 3.4028235e+38f;
                    vector31 = SpawnPositions.GetEnemySpawnPosition(enemyData1, 50, true, real12);
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    float real10 = vector31.x;
                    float real11 = vector31.y;
                    Enemy._StartTeleporting_d__110 obj11 = (global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110));
                    obj11.__1__state = 0;
                    obj11.__4__this = this;
                    obj11.toPosition.x = real10;
                    obj11.toPosition.y = real11;
                    obj11.toPosition.z = real7;
                    obj11.skipStart = true;
                    Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj11)));
                }
                this.Invoke("ReleaseToPool", 0f);
            }
        }
        // RVA: 0x4B0540 VA: 0x1804B0540
        public void TeleportToPlayer()
        {
            EnemyData enemyData1 = this.__field_enemyData;
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            float real6 = 3.4028235e+38f;
            Vector3 vector31 = SpawnPositions.GetEnemySpawnPosition(enemyData1, 50, true, real6);
            float real1 = vector31.z;
            float real2 = vector31.y;
            float real3 = vector31.x;
            float real4 = vector31.x;
            float real5 = vector31.y;
            Enemy._StartTeleporting_d__110 obj10 = (global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.Enemies.Enemy._StartTeleporting_d__110));
            obj10.__1__state = 0;
            obj10.__4__this = this;
            obj10.toPosition.x = real4;
            obj10.toPosition.y = real5;
            obj10.toPosition.z = real1;
            obj10.skipStart = true;
            ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj10)); return;
        }
        // RVA: 0x4B0640 VA: 0x1804B0640
        public void TryDespawn()
        {
            float real1;
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            if (((enemyData1.despawnTime) > (0f)) == false)
            {
                real1 = enemyData1.despawnTime;
            }
            else if (((this.despawnAtTime) > (0f)) == false)
            {
                real1 = this.despawnAtTime;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.time;
                if (((real2) > (this.despawnAtTime)) != false)
                {
                    if (this.state != EEnemyState.Teleporting)
                    {
                        Enemy._Despawn_d__111 obj4 = (global::Assets.Scripts.Actors.Enemies.Enemy._Despawn_d__111)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.Enemies.Enemy._Despawn_d__111));
                        obj4.__1__state = 0;
                        obj4.__4__this = this;
                        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj4)));
                    }
                }
            }
        }
        // RVA: 0x4AEC50 VA: 0x1804AEC50
        public bool IsTeleporting()
        {
            return this.state == EEnemyState.Teleporting;
        }
        // RVA: 0x4B0750 VA: 0x1804B0750
        public void TryTeleport()
        {
            if (this.__field_hp <= 0f || (this.state != EEnemyState.Default && this.state != EEnemyState.FollowTarget)) return;
            if (this.__field_target == null || this.rb.isKinematic || GameManager.Instance.IsTimeFreeze()) return;
            if (this.nextTeleportTimeCheck > MyTime.time || this.state == EEnemyState.Teleporting) return;
            this.nextTeleportTimeCheck = MyTime.time + this.teleportCheckInterval;
            if (GameManager.Instance.__field_isCrypt || this.__field_enemyData.teleportCooldown <= 0f || this.state != EEnemyState.Default) return;
            if (!(this.enemyMovement.distanceToTarget >= this.startTeleportThresholdDistance) || !(MyTime.time >= this.__field_enemyData.teleportCooldown + this.lastTeleportTime)) return;
            // the same distance on the other side of the player
            Vector3 p = this.__field_target.position + (this.__field_target.position - this.transform.position), lo = MapInfo.mapBoundsLower, hi = MapInfo.mapBoundsUpper;
            p.x = p.x > hi.x ? hi.x - 1f : p.x < lo.x ? lo.x + 1f : p.x;
            p.z = p.z > hi.z ? hi.z - 1f : p.z < lo.z ? lo.z + 1f : p.z;
            RaycastHit[] hits = Physics.RaycastAll(p + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGroundAndObjects);
            RaycastHit hit = SpawnPositions.FindHitClosestToPlayerY(hits, out bool found, true);
            if (!found) return;
            this.lastTeleportTime = MyTime.time;
            this.StartCoroutine(this.StartTeleporting(hit.point + Vector3.up * this.__field_meshHeight * 0.5f, false));
        }
        // RVA: 0x4B0490 VA: 0x1804B0490
        public void StartSpecialAttack()
        {
            this.state = EEnemyState.Idle;
            if (this.enemyMovement == null)
            {
                throw new NullReferenceException();
            }
            this.enemyMovement.StopMovement(); return;
        }
        // RVA: 0x4AD030 VA: 0x1804AD030
        public void EndSpecialAttack()
        {
            this.state = EEnemyState.Default;
            if (this.enemyMovement == null)
            {
                throw new NullReferenceException();
            }
            this.enemyMovement.StartMovement(); return;
        }
        // RVA: 0x4AD2A0 VA: 0x1804AD2A0
        public void FollowTarget(Transform target)
        {
            this.__field_followTarget = target;
            this.state = EEnemyState.FollowTarget;
            if (this.enemyMovement == null)
            {
                throw new NullReferenceException();
            }
            this.enemyMovement.StartMovement(); return;
        }
        // RVA: 0x4AF410 VA: 0x1804AF410
        public void MyUpdate()
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                if (this.enemyMovement == null)
                {
                    EnemyMovementRb enemyMovementRb1 = this.enemyMovement;
                }
                else
                {
                    this.enemyMovement.MyUpdate(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4ABB20 VA: 0x1804ABB20
        public bool CanMove()
        {
            object obj4;
            bool flag1 = (0f >= this.__field_hp) == false;
            if ((0f >= this.__field_hp) != false)
            {
                return false;
            }
            if (this.state != EEnemyState.Default)
            {
                if (this.state != EEnemyState.FollowTarget)
                {
                    return false;
                }
            }
            Rigidbody rigidbody1 = this.__field_target;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(rigidbody1 != null))
            {
                return false;
            }
            if (this.rb == null)
            {
                obj4 = this.rb;
            }
            else
            {
                if (this.rb.isKinematic)
                {
                    return false;
                }
                if (GameManager.Instance == null)
                {
                    obj4 = GameManager.Instance;
                }
                else
                {
                    bool flag4 = GameManager.Instance.IsTimeFreeze();
                    return !(flag4);
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AEB60 VA: 0x1804AEB60
        public bool IsRunningFromPlayer()
        {
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 != null)
            {
                if ((enemyData1.minStayAtDistance > 0f) != true)
                {
                    if (enemyData1.isRunningFromPlayer)
                    {
                        return (this.maxHp > this.__field_hp) == true;
                    }
                    return false;
                }
                else if (this.enemyMovement == null)
                {
                    var obj2 = this.enemyMovement;
                    float real1 = enemyData1.minStayAtDistance;
                }
                else
                {
                    return (this.minStayAtDistance > this.enemyMovement.distanceToTarget) == true;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AEBF0 VA: 0x1804AEBF0
        public bool IsStationary()
        {
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 != null)
            {
                if ((0f >= (this.__field_enemyData).minStayAtDistance) == true)
                {
                    return false;
                }
                if (this.enemyMovement == null)
                {
                    var obj2 = this.enemyMovement;
                }
                else
                {
                    float real1 = this.enemyMovement.distanceToTarget;
                    if (((real1) > (this.minStayAtDistance)) == false)
                    {
                        var obj3 = this.enemyMovement;
                        return false;
                    }
                    return (this.maxStayAtDistance > this.enemyMovement.distanceToTarget) == true;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AD860 VA: 0x1804AD860
        public int GetXp()
        {
            bool flag1 = (bool)(((int)(this.enemyFlag) & (int)(1)) != 0);
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(flag1))
            {
                int num1 = enemyData1.xp;
                return num1;
            }
            return enemyData1.GetEliteXp(); /* tail */
        }
        // RVA: 0x4B0100 VA: 0x1804B0100
        public void ResetMaterial()
        {
            if ((0f >= this.__field_hp) != false)
            {
                return;
            }
            EnemyData enemyData1 = this.__field_enemyData;
            if (enemyData1 != null)
            {
                if (this.renderer == null)
                {
                    var obj2 = this.renderer;
                }
                else
                {
                    ((Renderer)(object)(this.renderer)).material = (Material)(object)(enemyData1.material); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AEAB0 VA: 0x1804AEAB0
        public bool IsDead()
        {
            return (0f >= this.__field_hp) == true;
        }
        // RVA: 0x4AEA90 VA: 0x1804AEA90
        public bool IsDeadOrDyingNextFrame()
        {
            bool flag1;
            if ((0f >= this.__field_hp) != false)
            {
                flag1 = true;
            }
            else
            {
                bool flag2 = this.isDyingNextFrame;
                flag1 = flag2;
            }
            return flag1;
        }
        // RVA: 0x4AD420 VA: 0x1804AD420
        public Vector3 GetCenterPosition()
        {
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            return vector31;
        }
        // RVA: 0x4AD480 VA: 0x1804AD480
        public Vector3 GetFeetPosition()
        {
            if (this.renderer == null)
            {
                Renderer renderer1 = this.renderer;
            }
            else
            {
                Transform transform1 = this.renderer.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    return vector31;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4AD630 VA: 0x1804AD630
        public Vector3 GetHeadPosition()
        {
            Vector3 __ret = default;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real1 = this.__field_meshHeight;
            float real2 = vector31.x;
            float real3 = (this.__field_meshHeight * Vector3.up * 0.7f).x + vector31.x;
            __ret.x = real3;
            float real4 = vector31.z;
            float real5 = real1 * Vector3.up.z * 0.7f + vector31.z;
            __ret.z = real5;
            float real6 = vector31.y;
            float real7 = real1 * Vector3.up.y * 0.7f + vector31.y;
            __ret.y = real7;
            return __ret;
        }
        // RVA: 0x4AD4D0 VA: 0x1804AD4D0
        public Vector3 GetGroundCheckPosition()
        {
            return this.transform.position + Vector3.down * this.__field_meshHeight * 0.5f + Vector3.up * 0.25f;
        }
        // RVA: 0x4AEB20 VA: 0x1804AEB20
        public bool IsImportantEnemy()
        {
            if (!((bool)(((int)(this.enemyFlag) & (int)(1)) != 0)))
            {
                return (bool)(((int)(this.enemyFlag) & (int)(54)) != 0);
            }
            return true;
        }
        // RVA: 0x4AD730 VA: 0x1804AD730
        public float GetHeight()
        {
            return this.__field_meshHeight;
        }
        // RVA: 0x4AD020 VA: 0x1804AD020
        public void DisableSpecialAttacks()
        {
            this.allowSpecialAttacks = false;
        }
        // RVA: 0x4AD330 VA: 0x1804AD330
        public Vector3 GetBottomPosition()
        {
            Vector3 __ret = default;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real1 = this.__field_meshHeight * 0.5f;
            float real2 = vector31.x;
            float real3 = (this.__field_meshHeight * 0.5f * Vector3.down).x + vector31.x;
            __ret.x = real3;
            float real4 = vector31.z;
            float real5 = real1 * Vector3.down.z + vector31.z;
            __ret.z = real5;
            float real6 = vector31.y;
            float real7 = real1 * Vector3.down.y + vector31.y;
            __ret.y = real7;
            return __ret;
        }
        // RVA: 0x4AD760 VA: 0x1804AD760
        public float GetPowerupDropChance()
        {
            return this.basePowerupDropChance;
        }
        // RVA: 0x4AD740 VA: 0x1804AD740
        public float GetHpRatio()
        {
            return this.__field_hp / this.maxHp;
        }
        // RVA: 0x4B1190 VA: 0x1804B1190
        public Enemy() : base()
        {
            this.flashTime = 0.08f;
            this.eliteScaleMultiplier = 1.5f;
            this.maxDespawnTime = 30.0f;
            this.speedMultiplier = 1.0f;
            this.eliteChallengeFlags = ((global::Assets.Scripts.Actors.Enemies.EEnemyFlag)(9));
            this.defaultScale.x = Vector3.one.x;
            this.defaultScale.y = Vector3.one.y;
            float real1 = Vector3.one.z;
            this.defaultScale.z = real1;
            this.teleportTime = 0.75f;
            this.flashInterval = 0.14f;
            List<AddDebuffContainer> list11 = new List<AddDebuffContainer>();
            this._toAddBuffer = list11;
            Dictionary<EDebuff, EnemyDebuff> dictionary21 = new Dictionary<EDebuff, EnemyDebuff>();
            this.debuffs = dictionary21;
            HashSet<EDebuff> hashSet11 = new HashSet<EDebuff>();
            this.debuffsToRemove = hashSet11;
            Dictionary<EDebuff, AddDebuffContainer> dictionary22 = new Dictionary<EDebuff, AddDebuffContainer>();
            this.debuffsToAdd = dictionary22;
            Dictionary<EDebuff, int> dictionary23 = new Dictionary<EDebuff, int>();
            if (dictionary23 == null)
            {
                throw new NullReferenceException();
            }
            dictionary23.Add(((global::Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff)((int)(8))), 0);
            dictionary23.Add(((global::Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff)((int)(2))), 0);
            dictionary23.Add(((global::Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff)((int)(32))), 0);
            this.debuffCounts = dictionary23;
            this.basePowerupDropChance = 0.01f;
            {} return;
        }
        // RVA: 0x4B1140 VA: 0x1804B1140
        static Enemy()
        {
            Enemy.bossTeleportTime = 2.0f;
            Enemy.defaultTeleportTime = 0.75f;
        }

        // iterator state machine for Despawn (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _Despawn_d__111 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public Enemy __4__this; // 0x20
            public float _time_5__2; // 0x28
            public float _desiredHeight_5__3; // 0x2c
            public Vector3 _localPos_5__4; // 0x30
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
            public _Despawn_d__111(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BD2A0 VA: 0x1804BD2A0 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 1)
                {
                    this.__1__state = -1;
                    return this.StepDespawn(this.__4__this);
                }
                if (state != 0) return false;

                this.__1__state = -1;
                Enemy enemy = this.__4__this;
                if (enemy.state == EEnemyState.Teleporting || enemy.__field_hp <= 0f) return false;

                enemy.collider.enabled = false;
                enemy.enemyMovement.StopMovement();
                enemy.state = EEnemyState.Teleporting;
                this._time_5__2 = 0f;
                this._desiredHeight_5__3 = -(enemy.__field_meshHeight * 1.25f);
                Vector3 lp = enemy.renderer.transform.localPosition;
                this._localPos_5__4 = new Vector3(lp.x, lp.y, lp.z);
                GameObject fx = PoolManager.Instance.enemySpawnFxPool.Get();
                if (fx != null) fx.GetComponent<EnemySpawnParticles>().Set(enemy);

                return this.StepDespawn(enemy);
            }
            // RVA: 0x4BD6A0 VA: 0x1804BD6A0 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }

        // iterator state machine for StartTeleporting (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _StartTeleporting_d__110 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public Enemy __4__this; // 0x20
            public bool skipStart; // 0x28
            public Vector3 toPosition; // 0x2c
            public float _time_5__2; // 0x38
            public float _desiredHeight_5__3; // 0x3c
            public Vector3 _localPos_5__4; // 0x40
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
            public _StartTeleporting_d__110(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BDF40 VA: 0x1804BDF40 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    Enemy enemy = this.__4__this;
                    if (enemy.state == EEnemyState.Teleporting) return false;

                    enemy.collider.enabled = false;
                    enemy.enemyMovement.StopMovement();
                    enemy.state = EEnemyState.Teleporting;
                    this._time_5__2 = 0f;
                    this._desiredHeight_5__3 = -(enemy.__field_meshHeight * 1.25f);
                    Vector3 lp = enemy.renderer.transform.localPosition;
                    this._localPos_5__4 = new Vector3(lp.x, lp.y, lp.z);

                    if (!this.skipStart) return this.SinkStep(enemy);

                    this.Arrive(enemy);
                    return this.RiseStep(enemy);
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    return this.SinkStep(this.__4__this);
                }
                if (state == 2)
                {
                    this.__1__state = -1;
                    return this.RiseStep(this.__4__this);
                }
                return false;
            }
            // RVA: 0x4BE6F0 VA: 0x1804BE6F0 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
