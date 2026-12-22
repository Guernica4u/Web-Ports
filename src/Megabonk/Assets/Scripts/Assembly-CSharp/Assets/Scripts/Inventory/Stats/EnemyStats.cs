// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5540

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory.Stats
{

    public static partial class EnemyStats
    {
        public static float overrideMaxSpeedAtTime; // static @0x0
        public static float maxSpeedMultiplier; // static @0x4
        public static float maxSpeedMultiplierOverride; // static @0x8
        public static int maxStunsAndFreezes; // static @0xc
        public static float startStunImmunityAtTime; // static @0x10
        public static float decreaseCcImmunityOverTime; // static @0x14
        public static int lastFoundCcCap; // static @0x18
        public static float lastFoundCcCapTime; // static @0x1c
        public static float startPenetrationAtTime; // static @0x20
        public static float penetrationPerMinute; // static @0x24
        // RVA: 0x41B5E0 VA: 0x18041B5E0
        public static float GetHp(Enemy enemy)
        {
            float num1 = default;
            float num2 = default;
            float num3 = default;
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    float real1;
                    if ((enemy.__field_enemyData).enemyName != EEnemy.GoldenSkeleton)
                    {
                        goto L_18041b732;
                    }
                    L_18041b6f0:
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        goto L_18041b734;
                    }
                    goto L_18041b735;
                    L_18041b734:
                    if (myPlayer1.inventory != null)
                    {
                        goto L_18041b736;
                    }
                    object obj7 = myPlayer1.inventory;
                    goto L_18041b737;
                    L_18041b736:
                    int num4 = myPlayer1.inventory.GetCharacterLevel();
                    int num5 = num4 + 30;
                    L_18041b72d:
                    int num6 = num5;
                    L_18041b731:
                    EnemyData enemyData2 = enemy.__field_enemyData;
                    if (enemyData2 == null)
                    {
                        real1 = (float)(num6);
                    }
                    else
                    {
                        if ((enemy.__field_enemyData).enemyName == EEnemy.GhostInvincible)
                        {
                            return 3.4028235e+38f;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        RunConfig runConfig1 = MapController.runConfig;
                        if (runConfig1 == null)
                        {
                            real1 = (float)(num6);
                        }
                        else
                        {
                            float real8;
                            float real2 = runConfig1.GetEnemyHp((float)(num6));
                            float real3 = PlayerStats.GetStat(EStat.EnemyHpMultiplier);
                            RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
                            float real4 = CombatScaling.GetHpMultiplierAddition(out num1, out num2, out num3);
                            float real5 = PlayerStats.GetStat(EStat.Difficulty);
                            bool flag1 = enemy.IsEliteChallenge();
                            float real6 = real5 * 1.1f + (real4 + 1.0f);
                            float real7 = flag1 ? real6 * 15.0f : enemy.IsElite() ? real6 * 10.0f : !(enemy.IsChallenge()) ? real6 : (real5 * 1.1f + (real4 + 1.0f)) * 7.0f;
                            if (!(enemy.IsBoss()))
                            {
                                real8 = real7;
                            }
                            else
                            {
                                int num7 = MapController.index;
                                real8 = num7 != 1 ? num7 != 2 ? real7 : real7 * 5.0f : real7 * 2.5f;
                            }
                            float real9 = unchecked((uint)(((BitConverter.SingleToInt32Bits(real2 * real8 * real3)) & ~(1 << 31)))) >= 2139095040 ? 3.4028235e+38f : (0f > real2 * real8 * real3 ? 0f : real2 * real8 * real3);
                            return real9;
                        }
                    }
                    L_18041b737:
                    L_18041b735:
                    goto L_18041b733;
                    L_18041b732:
                    if ((enemy.__field_enemyData).enemyName == EEnemy.XpSkeleton)
                    {
                        goto L_18041b6f0;
                    }
                    if ((enemy.__field_enemyData).enemyName != EEnemy.FrogGreen)
                    {
                        if ((enemy.__field_enemyData).enemyName != EEnemy.FrogBlue)
                        {
                            if ((enemy.__field_enemyData).enemyName != EEnemy.FrogRed)
                            {
                                num6 = enemyData1.hp;
                                goto L_18041b731;
                            }
                        }
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        if (myPlayer2.inventory == null)
                        {
                            obj7 = myPlayer2.inventory;
                        }
                        else
                        {
                            int num8 = myPlayer2.inventory.GetCharacterLevel();
                            num5 = (num8 + 25) * 5 << 2;
                            goto L_18041b72d;
                        }
                    }
                    L_18041b733: ;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41BC50 VA: 0x18041BC50
        public static float GetSpeed(EnemyData enemyData)
        {
            float real1;
            float real8;
            float num1 = default;
            float num2 = default;
            float num3 = default;
            if (enemyData != null)
            {
                goto L_18041bfd2;
            }
            L_18041bfd1:
            throw new NullReferenceException();
            L_18041bfd2:
            if (enemyData.enemyName == EEnemy.GhostKing)
            {
                real1 = enemyData.speed;
                return real1;
            }
            float real2 = enemyData.speed;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 == null)
            {
                throw new NullReferenceException();
            }
            float real3 = runConfig1.GetEnemySpeed(real2);
            float real4 = PlayerStats.GetStat(EStat.EnemySpeedMultiplier);
            RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
            float real5 = CombatScaling.GetSpeedMultiplierAddition(out num1, out num2, out num3);
            float real6 = PlayerStats.GetStat(EStat.Difficulty);
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = GameManager.Instance.__field_isCrypt;
            float real7 = real5 + 1.0f + real6 * 0.5f;
            if (!flag1)
            {
                var obj11 = GameManager.Instance;
                real8 = real7;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                float real9 = MyTime.cryptTimer - GameManager.Instance.__field_dungeonTimeToComplete;
                float real10 = (0f >= real9) == true ? 0f : real9 * 0.2f;
                GameManager gameManager2 = GameManager.Instance;
                real8 = real5 + 1.0f + real6 * 0.5f + real10;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real11 = MyTime.finalSwarmTimer;
            float real12;
            if ((EnemyStats.overrideMaxSpeedAtTime > real11) == true)
            {
                real12 = EnemyStats.maxSpeedMultiplier;
            }
            else
            {
                float real13 = EnemyStats.maxSpeedMultiplier;
                float real14 = (MyTime.finalSwarmTimer - EnemyStats.overrideMaxSpeedAtTime) / 60.0f * 6.0f + real13;
                float real15 = EnemyStats.maxSpeedMultiplierOverride;
                real12 = (real14 < real15 ? real14 : real15);
            }
            if ((0f > real3 * real8 * real4) == true)
            {
                real1 = 0f;
                return real1;
            }
            if (((real3 * real8 * real4) > (real12)) == false)
            {
                real1 = real3 * real8 * real4;
                return real1;
            }
            return real12;
        }
        // RVA: 0x41BA70 VA: 0x18041BA70
        public static float GetMaxSpeed()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.finalSwarmTimer;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            if ((EnemyStats.overrideMaxSpeedAtTime > real1) == true)
            {
                return EnemyStats.maxSpeedMultiplier;
            }
            float real2;
            if (1 != 0)
            {
                real2 = EnemyStats.maxSpeedMultiplier;
            }
            else
            {
                float real3 = EnemyStats.maxSpeedMultiplier;
                real2 = real3;
            }
            float real4 = (MyTime.finalSwarmTimer - EnemyStats.overrideMaxSpeedAtTime) / 60.0f * 6.0f + real2;
            float real5 = EnemyStats.maxSpeedMultiplierOverride;
            return (real4 < real5 ? real4 : real5);
        }
        // RVA: 0x41B290 VA: 0x18041B290
        public static float GetDamage(Enemy enemy)
        {
            float num1 = default;
            float num2 = default;
            float num3 = default;
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    int num4 = enemyData1.damage;
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    RunConfig runConfig1 = MapController.runConfig;
                    if (runConfig1 != null)
                    {
                        float real1 = runConfig1.GetEnemyDamage((float)(num4));
                        float real2 = PlayerStats.GetStat(EStat.EnemyDamageMultiplier);
                        RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
                        float real3 = CombatScaling.GetDamageMultiplierAddition(out num1, out num2, out num3);
                        float real4 = PlayerStats.GetStat(EStat.Difficulty);
                        bool flag1 = enemy.IsElite();
                        float real5 = real4 + (real3 + 1.0f);
                        float real6 = !flag1 ? real5 : (real4 + (real3 + 1.0f)) * 1.5f;
                        float real7 = (0f > real1 * real6 * real2) == true ? 0f : ((real1 * real6 * real2) > (3.4028235e+38f)) == false ? real1 * real6 * real2 : 3.4028235e+38f;
                        return real7;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41B440 VA: 0x18041B440
        public static float GetEliteChance(EnemyData enemyData)
        {
            if (enemyData == null)
            {
                throw new NullReferenceException();
            }
            if (!enemyData.canBeElite)
            {
                return 0f;
            }
            float real1 = PlayerStats.GetStat(EStat.EliteSpawnIncrease);
            return real1 * 0.006f;
        }
        // RVA: 0x41B940 VA: 0x18041B940
        public static float GetKnockbackResistance(Enemy enemy)
        {
            float num1 = default;
            float num2 = default;
            float num3 = default;
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    float real1 = enemyData1.knockbackResistance;
                    float real2 = (float)(enemy.GetExtraKnockback());
                    RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
                    float real3 = CombatScaling.GetKnockbackResistanceMultiplierAddition(out num1, out num2, out num3);
                    float real4 = PlayerStats.GetStat(EStat.Difficulty);
                    bool flag1 = enemy.IsElite();
                    float real5 = real4 + (real3 + 1.0f);
                    float real6 = !flag1 ? real5 : (real4 + (real3 + 1.0f)) * 1.5f;
                    return (real1 + 1.0f + real2) * real6;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x41B060 VA: 0x18041B060
        public static int GetCapCC()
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
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                real1 = real2;
            }
            float real3 = EnemyStats.lastFoundCcCapTime;
            if ((real3 >= real1) == true)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                return EnemyStats.lastFoundCcCap;
            }
            float real4;
            if (1 != 0)
            {
                real4 = MyTime.time;
            }
            else
            {
                float real5 = MyTime.time;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                real4 = real5;
            }
            EnemyStats.lastFoundCcCapTime = real4;
            float real6 = EnemyStats.startStunImmunityAtTime;
            if ((real6 > MyTime.finalSwarmTimer) == true)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                return EnemyStats.maxStunsAndFreezes;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            int num1;
            if (1 != 0)
            {
                num1 = EnemyStats.maxStunsAndFreezes;
            }
            else
            {
                int num2 = EnemyStats.maxStunsAndFreezes;
                num1 = num2;
            }
            float real7 = (float)(EnemyStats.maxStunsAndFreezes);
            float real8 = (MyTime.finalSwarmTimer - EnemyStats.startStunImmunityAtTime) / EnemyStats.decreaseCcImmunityOverTime * real7;
            int num3 = (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue);
            int num4;
            if (1 != 0)
            {
                num4 = ((((num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue))) >= 0) ? num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue) : 0);
            }
            else
            {
                int num5 = ((((num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue))) >= 0) ? num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue) : 0);
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                num4 = num5;
            }
            EnemyStats.lastFoundCcCap = num4;
            return num4;
        }
        // RVA: 0x41B480 VA: 0x18041B480
        public static float GetEvasionAndArmorPenetration()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1;
            if (1 != 0)
            {
                real1 = MyTime.finalSwarmTimer;
            }
            else
            {
                float real2 = MyTime.finalSwarmTimer;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
                real1 = real2;
            }
            float real3 = EnemyStats.startPenetrationAtTime;
            if ((real3 > real1) == true)
            {
                return 0f;
            }
            float real4 = MyTime.finalSwarmTimer;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            float real5 = (real4 - EnemyStats.startPenetrationAtTime) / 60.0f;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real6 = Math.Floor(real5);
            return (float)((real6 >= -2147483648d && real6 < 2147483648d ? unchecked((int)real6) : int.MinValue)) * EnemyStats.penetrationPerMinute;
        }
        // RVA: 0x41BBB0 VA: 0x18041BBB0
        public static float GetParkourMultiplier()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            float real1 = MyTime.cryptTimer - GameManager.Instance.__field_dungeonTimeToComplete;
            if ((0f >= real1) == true)
            {
                return 0f;
            }
            return real1 * 0.2f;
        }
        // RVA: 0x41BFE0 VA: 0x18041BFE0
        static EnemyStats()
        {
            EnemyStats.overrideMaxSpeedAtTime = 720.0f;
            EnemyStats.maxSpeedMultiplier = 90.0f;
            EnemyStats.maxSpeedMultiplierOverride = 250.0f;
            EnemyStats.maxStunsAndFreezes = 15;
            EnemyStats.startStunImmunityAtTime = 1200.0f;
            EnemyStats.decreaseCcImmunityOverTime = 1800.0f;
            EnemyStats.lastFoundCcCap = EnemyStats.maxStunsAndFreezes;
            EnemyStats.startPenetrationAtTime = 3600.0f;
            EnemyStats.penetrationPerMinute = 0.0002f;
        }
    }
}
