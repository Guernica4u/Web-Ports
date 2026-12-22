using System.Collections;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5793

using Assets.Scripts.Actors;
using Assets.Scripts.Camera;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Actors.Player
{

    public partial class MyPlayer : MonoBehaviour
    {
        public PlayerRenderer playerRenderer; // 0x20
        public PlayerMovement playerMovement; // 0x28
        public ParticleSystem levelupParticles; // 0x30
        public AudioSource levelupSfx; // 0x38
        public ECharacter character; // 0x40
        public PlayerInput playerInput; // 0x48
        public AuraAttacks playerConstantAttacks; // 0x50
        public PlayerSfxs playerSfxs; // 0x58
        public PlayerEffects playerEffects; // 0x60
        public GameObject fogOfWar; // 0x68
        public GameObject teleportEffect; // 0x70
        public UnityEngine.Camera minimapCamera; // 0x78
        public MinimapCamera minimapCameraScript; // 0x80
        [global::System.NonSerialized] public bool inited; // 0x88
        [global::System.NonSerialized] public float __field_baseMovementSpeed; // 0x8c
        public PlayerInventory inventory; // 0x90
        public static Action<PlayerInventory> A_PlayerInventoryInitialized; // static @0x0
        public static MyPlayer Instance; // static @0x8
        public static Action A_PrePlayerSpawn; // static @0x10
        public float height; // 0x98
        public Transform feet; // 0xa0
        public Transform head; // 0xa8
        public bool hasStarted; // 0xb0
        public Vector3 spawnDir; // 0xb4
        public float width; // 0xc0
        [global::System.NonSerialized] public bool started; // 0xc4
        [global::System.NonSerialized] public float nextChangeTime; // 0xc8
        [global::System.NonSerialized] public bool isInvincible; // 0xcc
        [global::System.NonSerialized] public float damageCooldownOverAtTime; // 0xd0
        [global::System.NonSerialized] public float lastCalledTime; // 0xd4
        [global::System.NonSerialized] public Dictionary<GameObject, float> enemyCooldowns; // 0xd8
        [global::System.NonSerialized] public float enemyAttackCooldown; // 0xe0
        [global::System.NonSerialized] public int enemyLayer; // 0xe4
        public static Action A_Collided; // static @0x18
        public static Action A_CollidedEnemy; // static @0x20
        [global::System.NonSerialized] public float movingDirectionBias; // 0xe8
        [global::System.NonSerialized] public float shootingDirectionBias; // 0xec
        [global::System.NonSerialized] public float biasMoveSpeed; // 0xf0
        [global::System.NonSerialized] public Vector3 averageMovingDirection; // 0xf4
        [global::System.NonSerialized] public Vector3 averageMovingDirectionShooting; // 0x100
        [global::System.NonSerialized] public float maxVectorSize; // 0x10c
        [global::System.NonSerialized] public float maxVectorSizeShooting; // 0x110
        public Transform arrow; // 0x118
        public Transform shootingArrow; // 0x120
        public bool isTeleporting; // 0x128
        public static float defaultBaseDamage; // static @0x28
        [global::System.NonSerialized] public float baseDamage; // 0x12c
        public float baseMovementSpeed
        {
            // RVA: 0x4B79D0 VA: 0x1804B79D0
            get
            {
                return this.__field_baseMovementSpeed;
            }
            // RVA: 0x4B79E0 VA: 0x1804B79E0
            set
            {
                this.__field_baseMovementSpeed = value;
            }
        }
        // RVA: 0x4B4DC0 VA: 0x1804B4DC0
        public void Awake()
        {
            this.TryInit(); return;
        }
        // RVA: 0x4B6F20 VA: 0x1804B6F20
        public void TryInit()
        {
            if (this.inited)
            {
                return;
            }
            this.inited = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 != null)
            {
                GameObject gameObject1 = this.gameObject;
                UnityEngine.Object.Destroy(gameObject1); return;
            }
            else
            {
                MyPlayer.Instance = this;
                int num1 = LayerMask.NameToLayer("Enemy");
                this.enemyLayer = num1;
                Action action1 = LevelupScreen.A_LevelUpClose;
                Action action2 = new Action(this.OnLevelUp);
                Delegate delegate1 = Delegate.Combine(action1, action2);
                if (delegate1 != null)
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    LevelupScreen.A_LevelUpClose = action;
                    Action action3 = delegate1 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    LevelupScreen.A_LevelUpClose = null;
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
                Action action4 = PlayerHealth.A_CooldownOver;
                Action action5 = new Action(this.DamageCooldownOver);
                Delegate delegate3 = Delegate.Combine(action4, action5);
                if (delegate3 != null)
                {
                    Action action6 = delegate3 as Action;
                    if (action6 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerHealth.A_CooldownOver = action6;
                    Action action7 = delegate3 as Action;
                    if (action7 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerHealth.A_CooldownOver = null;
                }
                Action action8 = PlayerHealth.A_Died;
                Action action9 = new Action(this.OnPlayerDied);
                Delegate delegate4 = Delegate.Combine(action8, action9);
                if (delegate4 != null)
                {
                    Action action10 = delegate4 as Action;
                    if (action10 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerHealth.A_Died = action10;
                    Action action11 = delegate4 as Action;
                    if (action11 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerHealth.A_Died = null;
                }
                return;
            }
        }
        // RVA: 0x4B6CB0 VA: 0x1804B6CB0
        public void Start() { }   // the original only compares Instance with this and drops the result
        // RVA: 0x4B6770 VA: 0x1804B6770
        public void Spawn(Vector3 position, Vector3 direction, bool useHeightOffset = false)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                Action action1 = MyPlayer.A_PrePlayerSpawn;
                if (action1 != null)
                {
                    action1.Invoke();
                }
                this.TryInit();
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    object obj15;
                    gameObject1.SetActive(true);
                    RuntimeHelpers.RunClassConstructor(typeof(CharacterMenu).TypeHandle);
                    float real1 = direction.x;
                    ECharacter eCharacter1 = CharacterMenu.selectedCharacter;
                    float real2 = direction.z;
                    this.character = eCharacter1;
                    float real3 = direction.x;
                    float real4 = direction.y;
                    float real5 = direction.x;
                    float real6 = direction.y;
                    this.StartPlayer(eCharacter1, new Vector3 { x = real3, y = real4, z = real2 });
                    if (this.playerInput == null)
                    {
                        obj15 = this.playerInput;
                    }
                    else
                    {
                        real1 = direction.x;
                        real2 = direction.z;
                        float real7 = direction.x;
                        float real8 = direction.y;
                        float real9 = direction.x;
                        float real10 = direction.y;
                        this.playerInput.SetSpawnDirection(new Vector3 { x = real7, y = real8, z = real2 }, 0f);
                        CapsuleCollider capsuleCollider1 = this.GetComponent<CapsuleCollider>();
                        if (capsuleCollider1 != null)
                        {
                            float real11 = capsuleCollider1.height;
                            this.height = real11;
                            Vector3 vector31 = Vector3.up;
                            float real12 = this.height * Vector3.up.z * 0.5f + position.z;
                            float real13 = (this.height * vector31 * 0.5f).x + position.x;
                            float real14 = this.height * Vector3.up.y * 0.5f + position.y;
                            float real15 = Vector3.up.x;
                            float real16 = Vector3.up.y;
                            Vector3 vector32 = Vector3.up;
                            Transform transform1 = this.transform;
                            if (transform1 != null)
                            {
                                transform1.position = new Vector3 { x = real13, y = real14, z = real12 };
                                Rigidbody rigidbody1 = this.GetComponent<Rigidbody>();
                                if (rigidbody1 != null)
                                {
                                    rigidbody1.position = new Vector3 { x = real13, y = real14, z = real12 };
                                    int num1 = LayerMask.NameToLayer("Player");
                                    int num2 = LayerMask.NameToLayer("Enemy");
                                    RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                                    Physics.IgnoreLayerCollision(num1, num2, false);
                                    if (this.fogOfWar == null)
                                    {
                                        obj15 = this.fogOfWar;
                                    }
                                    else
                                    {
                                        Transform transform2 = this.fogOfWar.transform;
                                        if (transform2 != null)
                                        {
                                            global::WebPort.Raw.SetParent(transform2, null);
                                            if (this.fogOfWar == null)
                                            {
                                                obj15 = this.fogOfWar;
                                            }
                                            else
                                            {
                                                this.fogOfWar.SetActive(true); return;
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
        }
        // RVA: 0x4B6A90 VA: 0x1804B6A90
        public void StartPlayer(ECharacter character, Vector3 direction)
        {
            CharacterData data = DataManager.Instance.GetCharacterData(character);
            this.inventory = MapController.GetPlayerInventory(data);
            this.CalculateBaseDamage();
            this.playerRenderer.SetCharacter(data, this.inventory, direction);
            this.gameObject.SetActive(true);
            this.spawnDir = direction;
            this.RefreshSize(data, direction, 1f);
            this.hasStarted = true;
            MyPlayer.A_PlayerInventoryInitialized?.Invoke(this.inventory);
        }
        // RVA: 0x4B62F0 VA: 0x1804B62F0
        public void RefreshSize(CharacterData characterData, Vector3 direction, float sizeMultiplier = 1f)
        {
            CapsuleCollider capsule = this.GetComponent<CapsuleCollider>();
            this.inventory = MapController.GetPlayerInventory(characterData);
            this.width = sizeMultiplier * characterData.colliderWidth;
            capsule.height = sizeMultiplier * characterData.colliderHeight;
            capsule.radius = sizeMultiplier * characterData.colliderWidth;
            this.feet.transform.position = this.transform.position + Vector3.down * capsule.height * 0.5f;
            this.head.transform.position = this.transform.position + Vector3.up * capsule.height * 0.5f;
            this.playerRenderer.transform.position = this.feet.transform.position;
            this.playerRenderer.transform.localScale = Vector3.one * sizeMultiplier;
            this.playerMovement.ResetState(this.character, direction);
            this.__field_baseMovementSpeed = this.playerMovement.movementValues.__field_maxRunSpeed;
        }
        // RVA: 0x4B4F20 VA: 0x1804B4F20
        public void FixedUpdate()
        {
            if (this.inventory != null)
            {
                this.inventory.PhysicsTick();
                this.UpdateSpawnDirectionBias();
                if (this.isInvincible)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real1 = MyTime.time;
                    if (((real1) >= (this.damageCooldownOverAtTime)) != false)
                    {
                        int num1 = LayerMask.NameToLayer("Player");
                        int num2 = LayerMask.NameToLayer("Enemy");
                        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                        Physics.IgnoreLayerCollision(num1, num2, false);
                        this.isInvincible = false;
                    }
                }
            }
        }
        // RVA: 0x4B7890 VA: 0x1804B7890
        public void Update()
        {
            if (this.inventory == null)
            {
                return;
            }
            this.inventory.Update(); return;
        }
        // RVA: 0x4B5260 VA: 0x1804B5260
        public void LateUpdate()
        {
            if (this.inventory == null)
            {
                return;
            }
            this.inventory.LateUpdate(); return;
        }
        // RVA: 0x4B5950 VA: 0x1804B5950
        public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            if (dc.knockback <= 0f) return;
            this.playerMovement.PushPlayer(dc.direction * dc.knockback);
            Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), true);
            this.isInvincible = true;
            this.damageCooldownOverAtTime = MyTime.time + 0.15f;
        }
        // RVA: 0x4B4E70 VA: 0x1804B4E70
        public void DamageCooldownOver()
        {
            int num1 = LayerMask.NameToLayer("Player");
            int num2 = LayerMask.NameToLayer("Enemy");
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreLayerCollision(num1, num2, false);
            this.isInvincible = false;
        }
        // RVA: 0x4B5F20 VA: 0x1804B5F20
        public void OnLevelUp()
        {
            object obj1;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.lastCalledTime >= MyTime.time) == true)
            {
                return;
            }
            this.lastCalledTime = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            if (this.inventory == null)
            {
                obj1 = this.inventory;
            }
            else
            {
                float real1 = MyPlayer.defaultBaseDamage;
                int num1 = this.inventory.GetCharacterLevel();
                float real2 = (float)(num1) + real1;
                this.baseDamage = real2;
                if (this.levelupParticles == null)
                {
                    obj1 = this.levelupParticles;
                }
                else
                {
                    GameObject gameObject1 = this.levelupParticles.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(true);
                        if (this.levelupParticles == null)
                        {
                            obj1 = this.levelupParticles;
                        }
                        else
                        {
                            this.levelupParticles.Play();
                            if (this.levelupSfx == null)
                            {
                                obj1 = this.levelupSfx;
                            }
                            else
                            {
                                this.levelupSfx.Stop();
                                if (this.levelupSfx == null)
                                {
                                    obj1 = this.levelupSfx;
                                }
                                else
                                {
                                    this.levelupSfx.Play();
                                    this.CancelInvoke("StopLevelupParticles");
                                    this.Invoke("StopLevelupParticles", 2.0f); return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B6D40 VA: 0x1804B6D40
        public void StopLevelupParticles()
        {
            ParticleSystem particleSystem1;
            if (this.levelupParticles == null)
            {
                particleSystem1 = this.levelupParticles;
            }
            else
            {
                this.levelupParticles.Stop();
                if (this.levelupParticles == null)
                {
                    particleSystem1 = this.levelupParticles;
                }
                else
                {
                    GameObject gameObject1 = this.levelupParticles.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B5280 VA: 0x1804B5280
        public void OnCollisionStay(Collision other)
        {
            MyPlayer.A_Collided?.Invoke();
            if (this.isTeleporting || MyTime.paused || other.gameObject.layer != this.enemyLayer) return;
            if (this.enemyCooldowns.TryGetValue(other.gameObject, out float until) && until > MyTime.time) return;
            if (!EnemyManager.Instance.GetEnemy(other.collider, out Enemy enemy)) return;
            this.enemyCooldowns[other.gameObject] = MyTime.time + this.enemyAttackCooldown;
            GameManager.Instance.GetPlayerInventory().playerHealth.DamagePlayer(enemy, this.transform.position - other.GetContact(0).point, DcFlags.None);
            var expired = new List<GameObject>();
            foreach (var pair in this.enemyCooldowns) if (MyTime.time >= pair.Value) expired.Add(pair.Key);
            foreach (GameObject go in expired) this.enemyCooldowns.Remove(go);
            MyPlayer.A_CollidedEnemy?.Invoke();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void OnGUI()
        {
        }
        // RVA: 0x4B4E60 VA: 0x1804B4E60
        public bool CanTakeDamage()
        {
            return !this.isTeleporting;
        }
        // RVA: 0x4B7450 VA: 0x1804B7450
        public void UpdateSpawnDirectionBias()
        {
            float change = -1f;
            Vector3 v = this.playerMovement.GetVelocity();
            if (v.magnitude < 4f)
            {
                this.averageMovingDirection = Vector3.Lerp(this.averageMovingDirection, Vector3.zero, 0.02f);
                this.averageMovingDirectionShooting = Vector3.Lerp(this.averageMovingDirectionShooting, Vector3.zero, 0.06f);
            }
            else
            {
                change = 1f;
                this.averageMovingDirection += VectorExtensions.XZVector(v.normalized * 0.04f);
                this.averageMovingDirectionShooting += VectorExtensions.XZVector(v.normalized * 0.14f);
                if (this.averageMovingDirection.magnitude > this.maxVectorSize) this.averageMovingDirection = this.averageMovingDirection.normalized * this.maxVectorSize;
                if (this.averageMovingDirectionShooting.magnitude > this.maxVectorSizeShooting) this.averageMovingDirectionShooting = this.averageMovingDirectionShooting.normalized * this.maxVectorSizeShooting;
            }
            this.movingDirectionBias = Mathf.Clamp01(this.movingDirectionBias + change * this.biasMoveSpeed);
        }
        // RVA: 0x4B51A0 VA: 0x1804B51A0
        public float GetSpawnDirectionBias()
        {
            float real1 = this.averageMovingDirection.magnitude;
            if ((1.0f >= real1) == true)
            {
                return 0f;
            }
            float real2 = this.averageMovingDirection.magnitude;
            float real3 = this.maxVectorSize - 1.0f;
            float real4 = (real2 - 1.0f) / (real3);
            if ((0f > real4) == true)
            {
                float real5 = 0f;
                return real5;
            }
            if (((real4) > (0.4f)) == false)
            {
                return real4;
            }
            return 0.4f;
        }
        // RVA: 0x4B5070 VA: 0x1804B5070
        public Vector3 GetAverageMovingDirection()
        {
            Vector3 __ret = default;
            float real1 = this.averageMovingDirection.x;
            float real2 = this.averageMovingDirection.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.averageMovingDirection.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x4B5050 VA: 0x1804B5050
        public Vector3 GetAverageMovingDirectionTarget()
        {
            Vector3 __ret = default;
            float real1 = this.averageMovingDirectionShooting.x;
            float real2 = this.averageMovingDirectionShooting.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.averageMovingDirectionShooting.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x4B5230 VA: 0x1804B5230
        public bool IsDead()
        {
            if (this.inventory == null)
            {
                var obj1 = this.inventory;
            }
            else
            {
                PlayerHealth playerHealth1 = this.inventory.playerHealth;
                if (playerHealth1 != null)
                {
                    return playerHealth1.IsDead(); /* tail */
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B60C0 VA: 0x1804B60C0
        public void OnPlayerDied()
        {
            int num1 = LayerMask.NameToLayer("Player");
            int num2 = LayerMask.NameToLayer("Enemy");
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreLayerCollision(num1, num2, false);
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            int num3 = RunStats.GetStat(EMyStat.kills);
            RuntimeHelpers.RunClassConstructor(typeof(Leaderboards).TypeHandle);
            Leaderboards.UploadScore(num3);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.progression == null)
                {
                    var obj4 = saveManager1.progression;
                }
                else
                {
                    MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData1 = MapController.__field_currentMap;
                    if (mapData1 != null)
                    {
                        if (menuMeta1 != null)
                        {
                            MapProgress mapProgress1 = menuMeta1.GetMapProgress(mapData1.eMap);
                            int num4 = RunStats.GetStat(EMyStat.kills);
                            if (mapProgress1 != null)
                            {
                                mapProgress1.SetKills(num4); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B6EB0 VA: 0x1804B6EB0
        public void TeleportPlayerNextStage()
        {
            if (this.teleportEffect == null)
            {
                throw new NullReferenceException();
            }
            this.teleportEffect.SetActive(true);
            this.isTeleporting = true;
            this.Invoke("TeleportEnd", 1.0f); return;
        }
        // RVA: 0x4B6E00 VA: 0x1804B6E00
        public void TeleportPlayerImmediate(Vector3 position, Vector3 dir, Vector3 cameraDir, float cameraPitch = 20.0f)
        {
            unsafe
            {
                object obj5;
                if (this.playerMovement == null)
                {
                    obj5 = this.playerMovement;
                }
                else
                {
                    object obj6 = position.x;
                    float real1 = position.z;
                    float real2 = position.x;
                    float real3 = position.y;
                    float real4 = position.x;
                    float real5 = position.y;
                    this.playerMovement.TeleportPlayer(new Vector3 { x = real2, y = real3, z = real1 });
                    if (this.playerRenderer == null)
                    {
                        obj5 = this.playerRenderer;
                    }
                    else
                    {
                        obj6 = dir.x;
                        real1 = dir.z;
                        float real6 = dir.x;
                        float real7 = dir.y;
                        float real8 = dir.x;
                        float real9 = dir.y;
                        this.playerRenderer.ForceRotation(new Vector3 { x = real6, y = real7, z = real1 });
                        if (this.playerInput == null)
                        {
                            obj5 = this.playerInput;
                        }
                        else
                        {
                            obj6 = cameraDir.x;
                            real1 = cameraDir.z;
                            float real10 = cameraDir.x;
                            float real11 = cameraDir.y;
                            float real12 = cameraDir.x;
                            float real13 = cameraDir.y;
                            this.playerInput.SetSpawnDirection(new Vector3 { x = real10, y = real11, z = real1 }, cameraPitch);
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4B6D90 VA: 0x1804B6D90
        public void TeleportEnd()
        {
            object obj1;
            if (this.inventory == null)
            {
                obj1 = this.inventory;
            }
            else
            {
                PlayerStatusEffects playerStatusEffects1 = this.inventory.statusEffects;
                if (playerStatusEffects1 == null)
                {
                    obj1 = this.inventory;
                }
                else
                {
                    playerStatusEffects1.RemoveAllStatusEffects();
                    if (this.teleportEffect == null)
                    {
                        var obj3 = this.teleportEffect;
                    }
                    else
                    {
                        Transform transform1 = this.teleportEffect.transform;
                        if (transform1 != null)
                        {
                            global::WebPort.Raw.SetParent(transform1, null);
                            GameObject gameObject1 = this.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(false); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B62C0 VA: 0x1804B62C0
        public void PauseInventory(bool b)
        {
            if (this.inventory == null)
            {
                throw new NullReferenceException();
            }
            this.inventory.pause = b;
        }
        // RVA: 0x4B50A0 VA: 0x1804B50A0
        public Vector3 GetFeetPosition()
        {
            Vector3 __ret = default;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real1 = vector31.x;
            float real2 = (this.height * 0.5f * Vector3.down).x + vector31.x;
            __ret.x = real2;
            float real3 = vector31.z;
            float real4 = this.height * 0.5f * Vector3.down.z + vector31.z;
            __ret.z = real4;
            float real5 = vector31.y;
            float real6 = this.height * 0.5f * Vector3.down.y + vector31.y;
            __ret.y = real6;
            return __ret;
        }
        // RVA: 0x4B4DD0 VA: 0x1804B4DD0
        public void CalculateBaseDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            if (this.inventory == null)
            {
                throw new NullReferenceException();
            }
            float real1 = MyPlayer.defaultBaseDamage;
            int num1 = this.inventory.GetCharacterLevel();
            this.baseDamage = (float)(num1) + real1;
        }
        // RVA: 0x4B5090 VA: 0x1804B5090
        public float GetBaseDamage()
        {
            return this.baseDamage;
        }
        // RVA: 0x4B5AA0 VA: 0x1804B5AA0
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 != this)
            {
                return;
            }
            Action action1 = LevelupScreen.A_LevelUpClose;
            Action action2 = new Action(this.OnLevelUp);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                LevelupScreen.A_LevelUpClose = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LevelupScreen.A_LevelUpClose = null;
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
            Action action4 = PlayerHealth.A_CooldownOver;
            Action action5 = new Action(this.DamageCooldownOver);
            Delegate delegate3 = Delegate.Remove(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_CooldownOver = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_CooldownOver = null;
            }
            Action action8 = PlayerHealth.A_Died;
            Action action9 = new Action(this.OnPlayerDied);
            Delegate delegate4 = Delegate.Remove(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Died = action10;
                Action action11 = delegate4 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Died = null;
            }
        }
        // RVA: 0x4B78F0 VA: 0x1804B78F0
        public MyPlayer() : base()
        {
            Dictionary<GameObject, float> dictionary21 = new Dictionary<GameObject, float>();
            this.enemyCooldowns = dictionary21;
            this.enemyAttackCooldown = 0.3f;
            this.biasMoveSpeed = 0.015f;
            this.maxVectorSize = 4.0f;
            this.maxVectorSizeShooting = 3.0f;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            this.baseDamage = MyPlayer.defaultBaseDamage;
            {} return;
        }
        // RVA: 0x4B78B0 VA: 0x1804B78B0
        static MyPlayer()
        {
            MyPlayer.defaultBaseDamage = 8.0f;
        }
    }
}
