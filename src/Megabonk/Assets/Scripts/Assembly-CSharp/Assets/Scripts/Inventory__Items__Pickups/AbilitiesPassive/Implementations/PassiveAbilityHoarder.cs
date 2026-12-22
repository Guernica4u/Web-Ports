using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5706

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityHoarder : PassiveAbility
    {
        [global::System.NonSerialized] public float hoverFallSpeed; // 0x18
        [global::System.NonSerialized] public float spawnIntervalStartSeconds; // 0x1c
        [global::System.NonSerialized] public float spawnIntervalEndSeconds; // 0x20
        [global::System.NonSerialized] public float spawnIntervalIncreasePerDrop; // 0x24
        [global::System.NonSerialized] public float spawnIntervalSeconds; // 0x28
        [global::System.NonSerialized] public float currentTimer; // 0x2c
        [global::System.NonSerialized] public int accumulatedTicks; // 0x30
        [global::System.NonSerialized] public int maxAccumulatedTicks; // 0x34
        [global::System.NonSerialized] public float lastAccumulatedTime; // 0x38
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x47A040 VA: 0x18047A040 Slot: 4
        public override void Init()
        {
            float real1 = this.spawnIntervalStartSeconds;
            this.currentTimer = real1;
            this.spawnIntervalSeconds = real1;
        }
        // RVA: 0x47A420 VA: 0x18047A420 Slot: 6
        public override void Tick()
        {
            this.ChestTick();
            this.MovementTick();
            if (MyPlayer.Instance == null) return;
        }
        // RVA: 0x47A050 VA: 0x18047A050
        public void MovementTick()
        {
            object obj10;
            if (UiManager.Instance != null)
            {
                goto L_18047a40c;
            }
            var obj7 = UiManager.Instance;
            L_18047a40b:
            throw new NullReferenceException();
            L_18047a40c:
            PauseUi pauseUi1 = UiManager.Instance.pause;
            if (pauseUi1 == null)
            {
                throw new NullReferenceException();
            }
            if (pauseUi1.IsPaused())
            {
                return;
            }
            int num1 = this.maxAccumulatedTicks;
            if (this.accumulatedTicks >= num1)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.playerInput == null)
            {
                throw new NullReferenceException();
            }
            if (!(myPlayer1.playerInput.IsHoldingJump()))
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            float real1 = myPlayer2.playerMovement.fallSpeed;
            if (((real1) > (0f)) == false)
            {
                var obj12 = myPlayer2.playerMovement;
            }
            else
            {
                if (1 != 0)
                {
                    PlayerMovement playerMovement1 = myPlayer2.playerMovement;
                }
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer3.playerMovement == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer3.playerMovement.rb == null)
                {
                    throw new NullReferenceException();
                }
                Rigidbody rigidbody1 = myPlayer3.playerMovement.rb;
                Vector3 vector31 = Vector3.up;
                float real2 = Vector3.up.y;
                float real3 = Vector3.up.z;
                float real4 = myPlayer3.playerMovement.rb.mass;
                float real8 = (vector31 * real4 * 0.33f).x;
                rigidbody1.AddForce(new Vector3 { x = real8, y = real2 * real4 * 0.33f, z = real3 * real4 * 0.33f }, ForceMode.Impulse);
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (((MyTime.time) > (this.lastAccumulatedTime)) != false)
                {
                    this.accumulatedTicks = 0;
                }
                this.accumulatedTicks += 1;
                this.lastAccumulatedTime = MyTime.time;
            }
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (!(myPlayer4.playerMovement.CanFloat()))
            {
                return;
            }
            MyPlayer myPlayer5 = MyPlayer.Instance;
            if (myPlayer5 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer5.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer5.playerMovement.rb == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = myPlayer5.playerMovement.rb.velocity;
            float real9 = (((-(this.hoverFallSpeed))) > vector32.y) == false ? vector32.y : (-(this.hoverFallSpeed));
            float real10 = vector32.z;
            float real11 = vector32.y;
            float real12 = vector32.x;
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.playerMovement.rb == null)
            {
                throw new NullReferenceException();
            }
            myPlayer6.playerMovement.rb.velocity = new Vector3 { x = real12, y = real9, z = real10 };
        }
        // RVA: 0x479AB0 VA: 0x180479AB0
        public void ChestTick()
        {
            object obj12;
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                return;
            }
            if (GameManager.Instance != null)
            {
                goto L_180479e6f;
            }
            var obj11 = GameManager.Instance;
            L_180479e6e:
            throw new NullReferenceException();
            L_180479e6f:
            if (GameManager.Instance.__field_isCrypt)
            {
                obj12 = GameManager.Instance;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (!(MyTime.paused))
                {
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(myPlayer2.IsDead()))
                    {
                        if (GameManager.Instance == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!GameManager.Instance.isPlaying)
                        {
                            obj12 = GameManager.Instance;
                        }
                        else
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                            if (!(ChallengesTracker.HasChallengeModifier("no_items")))
                            {
                                float real1 = this.currentTimer;
                                float real2 = real1 - MyTime.fixedDeltaTime;
                                this.currentTimer = real2;
                                if ((0f >= real2) != false)
                                {
                                    float real3 = this.spawnIntervalEndSeconds;
                                    if (((real3) > (this.spawnIntervalSeconds)) != false)
                                    {
                                        float real4 = this.spawnIntervalSeconds + this.spawnIntervalIncreasePerDrop;
                                        this.spawnIntervalSeconds = real4;
                                    }
                                    this.currentTimer = this.spawnIntervalSeconds;
                                    RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                                    float real17 = 35.0f;
                                    Vector3 vector31 = SpawnPositions.GetEnemySpawnPositionBiased(null, 0f, 50, real17);
                                    float real5 = (vector31.x - SpawnPositions.INVALID_POS.x) * (vector31.x - SpawnPositions.INVALID_POS.x);
                                    float real6 = (vector31.y - SpawnPositions.INVALID_POS.y) * (vector31.y - SpawnPositions.INVALID_POS.y) + real5;
                                    float real7 = real6 + (vector31.z - SpawnPositions.INVALID_POS.z) * (vector31.z - SpawnPositions.INVALID_POS.z);
                                    if ((9.9999994e-11f > real7) == true)
                                    {
                                        float real8 = vector31.z;
                                        float real9 = vector31.y;
                                        float real10 = vector31.x;
                                        object obj16 = null;
                                    }
                                    else
                                    {
                                        float real11 = vector31.z;
                                        float real12 = vector31.y;
                                        float real13 = vector31.x;
                                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                                        if (EffectManager.Instance == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        EffectManager.Instance.SpawnChestForcePosition(EffectManager.Instance.openChestGhost, new Vector3 { x = real13, y = real12, z = real11 });
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        // RVA: 0x47A030 VA: 0x18047A030 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(21));
        }
        // RVA: 0x479E80 VA: 0x180479E80 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.spawnIntervalStartSeconds;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    float real3 = this.spawnIntervalEndSeconds;
                    object obj8 = (object)(real3);
                    string text2 = string.Format("{0}", obj8);
                    dictionary21.Add("value2", text2);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj11 = dictionary21;
                        if (obj11 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            string text3 = localizedString.GetLocalizedString(objectArray1);
                            return text3;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x47A4C0 VA: 0x18047A4C0
        public PassiveAbilityHoarder() : base()
        {
            this.hoverFallSpeed = 12.0f;
            this.spawnIntervalStartSeconds = 60.0f;
            this.spawnIntervalEndSeconds = 120.0f;
            this.spawnIntervalIncreasePerDrop = 2.5f;
            this.spawnIntervalSeconds = 60.0f;
            this.maxAccumulatedTicks = 1000;
        }
    }
}
