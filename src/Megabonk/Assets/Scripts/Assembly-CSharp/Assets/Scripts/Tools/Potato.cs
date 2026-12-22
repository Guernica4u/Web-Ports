// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5455

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Tools
{

    public static partial class Potato
    {
        public static float lastCollisionTime; // static @0x0
        public static float noCollisionTimeThreshold; // static @0x4
        public static EPotatoFlags flags; // static @0x8
        public static float totalDamageDone; // static @0xc
        public static float dmgMin1; // static @0x10
        public static float dmgMin2; // static @0x14
        public static float dmgMin5; // static @0x18
        public static float dmgMin10; // static @0x1c
        public static float dmgMin1Max; // static @0x20
        public static float dmgMin2Max; // static @0x24
        public static float dmgMin5Max; // static @0x28
        public static int totalKills; // static @0x2c
        public static int killsMinute1; // static @0x30
        public static int killsMinute2; // static @0x34
        public static int killsMinute5; // static @0x38
        public static int killsMinute10; // static @0x3c
        public static int maxKillsMinute1; // static @0x40
        public static int maxKillsMinute2; // static @0x44
        public static int maxKillsMinute5; // static @0x48
        public static int maxKillsMinute10; // static @0x4c
        public static int enemyCollisionCalls; // static @0x50
        public static int playerDamageCalls; // static @0x54
        public static int damageBlocksCount; // static @0x58
        public static int damageTakenCount; // static @0x5c
        public static int totalDamageTaken; // static @0x60
        public static int lastKillCount; // static @0x64
        public static int lastGoldCount; // static @0x68
        public static bool isRunning; // static @0x6c
        public static float nextCheckTime; // static @0x70
        // RVA: 0x3E8C40 VA: 0x1803E8C40
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(Potato.OnRunStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action action4 = MyPlayer.A_Collided;
            Action action5 = new Action(Potato.OnPlayerCollided);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_Collided = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_Collided = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(Potato.OnEnemyDamaged);
            Delegate delegate3 = Delegate.Combine(action21, action22);
            if (delegate3 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate3 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate3 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action action8 = Enemy.A_HpTamper;
            Action action9 = new Action(Potato.OnHpTamper);
            Delegate delegate4 = Delegate.Combine(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_HpTamper = action10;
                Action action11 = delegate4 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_HpTamper = null;
            }
            Action action12 = MyPlayer.A_CollidedEnemy;
            Action action13 = new Action(Potato.OnEnemyCollision);
            Delegate delegate5 = Delegate.Combine(action12, action13);
            if (delegate5 != null)
            {
                Action action14 = delegate5 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_CollidedEnemy = action14;
                Action action15 = delegate5 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_CollidedEnemy = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action16 = PlayerHealth.A_DamagePlayerCalled;
            Action action17 = new Action(Potato.OnDamageCalled);
            Delegate delegate6 = Delegate.Combine(action16, action17);
            if (delegate6 != null)
            {
                Action action18 = delegate6 as Action;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action18;
                Action action19 = delegate6 as Action;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
            Action action20 = PlayerHealth.A_StoppedDamage;
            Action action25 = new Action(Potato.OnDamageStopped);
            Delegate delegate7 = Delegate.Combine(action20, action25);
            if (delegate7 != null)
            {
                Action action26 = delegate7 as Action;
                if (action26 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_StoppedDamage = action26;
                Action action27 = delegate7 as Action;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_StoppedDamage = null;
            }
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(Potato.OnDamageTaken);
            Delegate delegate8 = Delegate.Combine(action31, action32);
            if (delegate8 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate8 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate8 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            Action action28 = GameManager.A_GameOver;
            Action action29 = new Action(Potato.OnRunOver);
            Delegate delegate9 = Delegate.Combine(action28, action29);
            if (delegate9 != null)
            {
                Action action30 = delegate9 as Action;
                if (action30 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action30;
                Action action35 = delegate9 as Action;
                if (action35 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
        }
        // RVA: 0x3E8380 VA: 0x1803E8380
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(Potato.OnRunStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action action4 = MyPlayer.A_Collided;
            Action action5 = new Action(Potato.OnPlayerCollided);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_Collided = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_Collided = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(Potato.OnEnemyDamaged);
            Delegate delegate3 = Delegate.Remove(action21, action22);
            if (delegate3 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate3 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate3 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action action8 = Enemy.A_HpTamper;
            Action action9 = new Action(Potato.OnHpTamper);
            Delegate delegate4 = Delegate.Remove(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_HpTamper = action10;
                Action action11 = delegate4 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_HpTamper = null;
            }
            Action action12 = MyPlayer.A_CollidedEnemy;
            Action action13 = new Action(Potato.OnEnemyCollision);
            Delegate delegate5 = Delegate.Remove(action12, action13);
            if (delegate5 != null)
            {
                Action action14 = delegate5 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_CollidedEnemy = action14;
                Action action15 = delegate5 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_CollidedEnemy = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action16 = PlayerHealth.A_DamagePlayerCalled;
            Action action17 = new Action(Potato.OnDamageCalled);
            Delegate delegate6 = Delegate.Remove(action16, action17);
            if (delegate6 != null)
            {
                Action action18 = delegate6 as Action;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action18;
                Action action19 = delegate6 as Action;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
            Action action20 = PlayerHealth.A_StoppedDamage;
            Action action25 = new Action(Potato.OnDamageStopped);
            Delegate delegate7 = Delegate.Remove(action20, action25);
            if (delegate7 != null)
            {
                Action action26 = delegate7 as Action;
                if (action26 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_StoppedDamage = action26;
                Action action27 = delegate7 as Action;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_StoppedDamage = null;
            }
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(Potato.OnDamageTaken);
            Delegate delegate8 = Delegate.Remove(action31, action32);
            if (delegate8 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate8 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate8 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            Action action28 = GameManager.A_GameOver;
            Action action29 = new Action(Potato.OnRunOver);
            Delegate delegate9 = Delegate.Remove(action28, action29);
            if (delegate9 != null)
            {
                Action action30 = delegate9 as Action;
                if (action30 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action30;
                Action action35 = delegate9 as Action;
                if (action35 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
        }
        // RVA: 0x3E9CE0 VA: 0x1803E9CE0
        public static void OnRunStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.flags = EPotatoFlags.None;
            Potato.totalDamageDone = 0.0f;
            Potato.dmgMin1 = 0.0f;
            Potato.dmgMin2 = 0.0f;
            Potato.dmgMin5 = 0.0f;
            Potato.dmgMin10 = 0.0f;
            Potato.totalKills = 0;
            Potato.killsMinute1 = 0;
            Potato.killsMinute2 = 0;
            Potato.killsMinute5 = 0;
            Potato.killsMinute10 = 0;
            Potato.lastCollisionTime = 0.0f;
            Potato.lastKillCount = 0;
            Potato.lastGoldCount = 0;
            Potato.enemyCollisionCalls = 0;
            Potato.playerDamageCalls = 0;
            Potato.damageBlocksCount = 0;
            Potato.damageTakenCount = 0;
            Potato.totalDamageTaken = 0;
            Potato.nextCheckTime = 0.0f;
            Potato.isRunning = true;
        }
        // RVA: 0x3E9C90 VA: 0x1803E9C90
        public static void OnRunOver()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.isRunning = false;
        }
        // RVA: 0x3E9C40 VA: 0x1803E9C40
        public static void OnRunEnded()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.isRunning = false;
        }
        // RVA: 0x3E9B90 VA: 0x1803E9B90
        public static void OnPlayerCollided()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (1 != 0)
            {
                Potato.lastCollisionTime = MyTime.time;
                return;
            }
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.lastCollisionTime = real1;
        }
        // RVA: 0x3E9E90 VA: 0x1803E9E90
        public static void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if (!Potato.isRunning)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                goto L_1803ea410;
            }
            L_1803ea40f:
            throw new NullReferenceException();
            L_1803ea410:
            if (MyPlayer.Instance.inventory != null)
            {
                GameManager gameManager1 = GameManager.Instance;
                if (!(gameManager1 == null))
                {
                    object obj8;
                    if (GameManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!GameManager.Instance.isPlaying)
                    {
                        var obj9 = GameManager.Instance;
                    }
                    else
                    {
                        if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 2) == 0)
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                            int num1 = RunStats.GetStat(EMyStat.kills);
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                            float real1 = (float)(EnemyManager.maxNumEnemiesPooled) * 1.5f;
                            float real2 = (float)(EnemyManager.maxNumEnemiesPooled) * 1.5f;
                            int num2;
                            if (1 != 0)
                            {
                                num2 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                            }
                            else
                            {
                                int num3 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                                num2 = num3;
                            }
                            int num4 = num1 - Potato.lastKillCount;
                            if (!(num4 <= num2))
                            {
                                Potato.MarkPotato(EPotatoFlags.Kills, "SPIKE IN KILLS");
                            }
                            Potato.lastKillCount = num1;
                        }
                        if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 4) == 0)
                        {
                            goto L_1803ea412;
                        }
                        L_1803ea2be:
                        if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 8) == 0)
                        {
                            goto L_1803ea414;
                        }
                        L_1803ea3f9:
                        Potato.VerifyKillCountPerMinute();
                        return;
                        L_1803ea414:
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer3.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        PlayerHealth playerHealth1 = myPlayer3.inventory.playerHealth;
                        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                        float real3 = (float)(PlayerHealth.maxMaxHp);
                        if (playerHealth1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real4 = real3 * 1.2f;
                        float real5 = (float)(playerHealth1.hp);
                        if ((real5 > real4) != true)
                        {
                            float real6 = (float)(playerHealth1.maxHp);
                            if ((real6 > real4) != true)
                            {
                                if ((playerHealth1.shield > real4) == false)
                                {
                                    float real7 = playerHealth1.shield;
                                    goto L_1803ea3f9;
                                }
                                float real8 = playerHealth1.shield;
                            }
                        }
                        Potato.MarkPotato(EPotatoFlags.Hp, "INVALID MAX HP");
                        goto L_1803ea3f9;
                        goto L_1803ea413;
                        L_1803ea412:
                        MyPlayer myPlayer4 = MyPlayer.Instance;
                        if (myPlayer4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer4.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num5 = myPlayer4.inventory.__field_goldInt;
                        RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
                        float real9 = (float)(PlayerInventory.maxGoldPerFrame) * 1.1f;
                        float real10 = (float)(PlayerInventory.maxGoldPerFrame) * 1.1f;
                        int num6;
                        if (1 != 0)
                        {
                            num6 = (real10 >= -2147483648f && real10 < 2147483648f ? unchecked((int)real10) : int.MinValue);
                        }
                        else
                        {
                            int num7 = (real10 >= -2147483648f && real10 < 2147483648f ? unchecked((int)real10) : int.MinValue);
                            num6 = num7;
                        }
                        int num8 = num5 - Potato.lastGoldCount;
                        if (!(num8 <= num6))
                        {
                            Potato.MarkPotato(EPotatoFlags.Gold, "SPIKE IN GOLD");
                        }
                        Potato.lastGoldCount = num5;
                        goto L_1803ea2be;
                        L_1803ea413: ;
                    }
                }
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void TestInput()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void CheckCollision()
        {
        }
        // RVA: 0x3EAB10 VA: 0x1803EAB10
        public static void VerifyKillCount()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 2) == 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                int num1 = RunStats.GetStat(EMyStat.kills);
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                float real1 = (float)(EnemyManager.maxNumEnemiesPooled) * 1.5f;
                float real2 = (float)(EnemyManager.maxNumEnemiesPooled) * 1.5f;
                int num2;
                if (1 != 0)
                {
                    num2 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                }
                else
                {
                    int num3 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                    num2 = num3;
                }
                int num4 = num1 - Potato.lastKillCount;
                if (!(num4 <= num2))
                {
                    Potato.MarkPotato(EPotatoFlags.Kills, "SPIKE IN KILLS");
                }
                Potato.lastKillCount = num1;
            }
        }
        // RVA: 0x3EA420 VA: 0x1803EA420
        public static void VerifyGold()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 4) != 0)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj2 = myPlayer1.inventory;
                }
                else
                {
                    int num1 = myPlayer1.inventory.__field_goldInt;
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
                    float real1 = (float)(PlayerInventory.maxGoldPerFrame) * 1.1f;
                    float real2 = (float)(PlayerInventory.maxGoldPerFrame) * 1.1f;
                    int num2;
                    if (1 != 0)
                    {
                        num2 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                    }
                    else
                    {
                        int num3 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                        num2 = num3;
                    }
                    int num4 = num1 - Potato.lastGoldCount;
                    if (!(num4 <= num2))
                    {
                        Potato.MarkPotato(EPotatoFlags.Gold, "SPIKE IN GOLD");
                    }
                    Potato.lastGoldCount = num1;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3EA5C0 VA: 0x1803EA5C0
        public static void VerifyHp()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 8) != 0)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj4 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                    float real1 = (float)(PlayerHealth.maxMaxHp);
                    if (playerHealth1 != null)
                    {
                        float real2 = real1 * 1.2f;
                        float real3 = (float)(playerHealth1.hp);
                        if ((real3 > real2) != true)
                        {
                            float real4 = (float)(playerHealth1.maxHp);
                            if ((real4 > real2) != true)
                            {
                                if ((playerHealth1.shield > real2) == false)
                                {
                                    float real5 = playerHealth1.shield;
                                    return;
                                }
                                float real6 = playerHealth1.shield;
                            }
                        }
                        Potato.MarkPotato(EPotatoFlags.Hp, "INVALID MAX HP"); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E9770 VA: 0x1803E9770
        public static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 16) != 0)
            {
                return;
            }
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if ((0f > dc.damage) == true)
            {
                float real1 = dc.damage;
                return;
            }
            int num1;
            if ((dc.damage > 2.1474836e+09f) == true)
            {
                num1 = 2147483647;
            }
            else
            {
                float real2 = dc.damage;
                num1 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
            }
            if ((Potato.totalDamageDone > (float)(2147483647 - num1)) == true)
            {
                Potato.totalDamageDone = 2.1474836e+09f;
            }
            else
            {
                float real3 = (float)(num1) + Potato.totalDamageDone;
                Potato.totalDamageDone = real3;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (((60.0f) >= (MyTime.runTimer)) != false)
            {
                Potato.dmgMin1 = Potato.totalDamageDone;
                float real4 = Potato.dmgMin1;
                if (((real4) > (Potato.dmgMin1Max)) != false)
                {
                    Potato.MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 1 MINUTE");
                }
            }
            if (((120.0f) >= (MyTime.runTimer)) != false)
            {
                Potato.dmgMin2 = Potato.totalDamageDone;
                float real5 = Potato.dmgMin2;
                if (((real5) > (Potato.dmgMin2Max)) != false)
                {
                    Potato.MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 2 MINUTES");
                }
            }
            if (((300.0f) >= (MyTime.runTimer)) != false)
            {
                Potato.dmgMin5 = Potato.totalDamageDone;
                float real6 = Potato.dmgMin5;
                if (((real6) > (Potato.dmgMin5Max)) != false)
                {
                    Potato.MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 5 MINUTES");
                }
            }
            if (((600.0f) >= (MyTime.runTimer)) == false)
            {
                return;
            }
            float real7 = Potato.totalDamageDone;
            Potato.dmgMin10 = real7;
        }
        // RVA: 0x3EA720 VA: 0x1803EA720
        public static void VerifyKillCountPerMinute()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 32) == 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1;
                if (1 != 0)
                {
                    real1 = MyTime.time;
                }
                else
                {
                    float real2 = MyTime.time;
                    real1 = real2;
                }
                float real3 = Potato.nextCheckTime;
                if ((real3 > real1) != true)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real4;
                    if (1 != 0)
                    {
                        real4 = MyTime.time;
                    }
                    else
                    {
                        float real5 = MyTime.time;
                        real4 = real5;
                    }
                    Potato.nextCheckTime = real4 + 5.0f;
                    RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                    int num1 = RunStats.GetStat(EMyStat.kills);
                    if (((60.0f) >= (MyTime.runTimer)) != false)
                    {
                        Potato.killsMinute1 = num1;
                        int num2 = Potato.maxKillsMinute1;
                        if (!(Potato.killsMinute1 <= num2))
                        {
                            Potato.MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 1 MINUTE");
                        }
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    if (((120.0f) >= (MyTime.runTimer)) != false)
                    {
                        Potato.killsMinute2 = num1;
                        int num3 = Potato.maxKillsMinute2;
                        if (!(Potato.killsMinute2 <= num3))
                        {
                            Potato.MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 2 MINUTES");
                        }
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    if (((300.0f) >= (MyTime.runTimer)) != false)
                    {
                        Potato.killsMinute5 = num1;
                        int num4 = Potato.maxKillsMinute5;
                        if (!(Potato.killsMinute5 <= num4))
                        {
                            Potato.MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 5 MINUTES");
                        }
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    if (((600.0f) >= (MyTime.runTimer)) != false)
                    {
                        Potato.killsMinute10 = num1;
                        int num5 = Potato.maxKillsMinute10;
                        if (!(Potato.killsMinute10 <= num5))
                        {
                            Potato.MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 10 MINUTES");
                        }
                    }
                }
            }
        }
        // RVA: 0x3E9B10 VA: 0x1803E9B10
        public static void OnHpTamper()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if ((unchecked((sbyte)(unchecked((int)(Potato.flags)))) & 64) != 0)
            {
                return;
            }
            Potato.MarkPotato(EPotatoFlags.HpTamper, "HP TAMPERING"); return;
        }
        // RVA: 0x3E9710 VA: 0x1803E9710
        public static void OnEnemyCollision()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.enemyCollisionCalls += 1;
        }
        // RVA: 0x3E95E0 VA: 0x1803E95E0
        public static void OnDamageCalled()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.playerDamageCalls += 1;
        }
        // RVA: 0x3E9640 VA: 0x1803E9640
        public static void OnDamageStopped()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.damageBlocksCount += 1;
        }
        // RVA: 0x3E96A0 VA: 0x1803E96A0
        public static void OnDamageTaken(PlayerHealth arg1, DamageContainer arg2, bool arg3)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            if (arg2 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = arg2.damage;
            int num1 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue) + Potato.totalDamageTaken;
            Potato.totalDamageTaken = num1;
        }
        // RVA: 0x3E9500 VA: 0x1803E9500
        public static void MarkPotato(EPotatoFlags flag, string message)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 == null)
            {
                throw new NullReferenceException();
            }
            ChallengeData challengeData1 = runConfig1.challenge;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(challengeData1 != null))
            {
                RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
                int num1 = unchecked((int)(flag)) | unchecked((int)(Potato.flags));
                Potato.flags = unchecked((EPotatoFlags)(num1));
            }
        }
        // RVA: 0x3EAC80 VA: 0x1803EAC80
        static Potato()
        {
            Potato.lastCollisionTime = 0.0f;
            Potato.noCollisionTimeThreshold = 60.0f;
            Potato.dmgMin1Max = 1e+05f;
            Potato.dmgMin2Max = 5e+05f;
            Potato.dmgMin5Max = 5e+06f;
            Potato.maxKillsMinute1 = 500;
            Potato.maxKillsMinute2 = 2000;
            Potato.maxKillsMinute5 = 10000;
            Potato.maxKillsMinute10 = 50000;
        }
    }
}
