using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5488

using Actors.Enemies;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    public static partial class LogUtility
    {
        public static int numMaxChallenges; // static @0x0
        // RVA: 0x4018C0 VA: 0x1804018C0
        public static int GetNumMaxEntries()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            Type type1 = Type.GetTypeFromHandle(typeof(EEnemy).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
            Array array1 = Enum.GetValues(type1);
            if (array1 == null)
            {
                throw new NullReferenceException();
            }
            return (int)(array1.Length);
        }
        // RVA: 0x401950 VA: 0x180401950
        public static int GetNumUnlockedEntries()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(EEnemy).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                Array array1 = Enum.GetValues(type1);
                if (array1 == null)
                {
                    throw new NullReferenceException();
                }
                IEnumerator enumerator1 = array1.GetEnumerator();
                IEnumerator enumerator2 = enumerator1;
                long num3 = 0;
                object obj7 = null;
                IEnumerator enumerator3 = enumerator1;
                int num4 = 0;
                try
                {
                    while (enumerator3 != null)
                    {
                        if (!(enumerator3.MoveNext()))
                        {
                            goto L_180401bf5;
                        }
                        if (enumerator3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        IEnumerator enumerator4 = enumerator3;
                        IEnumerator enumerator5 = enumerator3;
                        int num5 = num4;
                        IEnumerator enumerator6 = enumerator4;
                        IEnumerator enumerator7 = enumerator5;
                        int num7 = num5;
                        object obj24 = enumerator7.Current;
                        RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
                        if (obj24 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!(obj24 is EEnemy))
                        {
                            throw new InvalidCastException();
                        }
                        EEnemy obj25 = (EEnemy)obj24;
                        int num15 = ((int)obj25);
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        SaveManager saveManager1 = SaveManager.__field_Instance;
                        if (saveManager1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (saveManager1.stats == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (saveManager1.stats.enemyLogs == null)
                        {
                            throw new NullReferenceException();
                        }
                        var obj27 = saveManager1.stats.enemyLogs[((global::Actors.Enemies.EEnemy)((int)(num15)))];
                        if (obj27 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num16 = obj27.kills;
                        if (num16 <= 0)
                        {
                            enumerator3 = enumerator6;
                            num4 = num7;
                        }
                        else
                        {
                            enumerator3 = enumerator6;
                            num4 = num7 + 1;
                        }
                    }
                    throw new NullReferenceException();
                }
                catch (System.Exception __ex)
                {
                    (enumerator2 as System.IDisposable)?.Dispose();
                    throw;
                }
                L_180401bf5:
                IDisposable disposable = enumerator3 as IDisposable;
                disposable?.Dispose();
                return num4;
                L_180401c4e:
                throw new NullReferenceException();
                L_180401c54:
                throw new NullReferenceException();
                L_180401c59:
                throw new NullReferenceException();
                L_180401c5e:
                throw new NullReferenceException();
                L_180401c63:
                throw new InvalidCastException();
                L_180401c68:
                throw new NullReferenceException();
                L_180401c6d:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4021F0 VA: 0x1804021F0
        public static bool IsEntryUnlocked(EEnemy enemy)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj2;
                    if (saveManager1.stats == null)
                    {
                        obj2 = saveManager1.stats;
                    }
                    else if (saveManager1.stats.enemyLogs == null)
                    {
                        obj2 = saveManager1.stats;
                        var obj3 = saveManager1.stats.enemyLogs;
                    }
                    else
                    {
                        var obj4 = saveManager1.stats.enemyLogs[enemy];
                        if (obj4 != null)
                        {
                            int num1 = obj4.kills;
                            return num1 > 0;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4014F0 VA: 0x1804014F0
        public static void GetChallengeProgress(EEnemy eEnemy, out float currentChallengeProgress, out int numChallengesClaimed, out int numKills, out int numKillsForNextChallengeTier)
        {
            unsafe
            {
                object obj10;
                object obj11;
                int num4;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    goto L_18040176c;
                }
                L_18040176b:
                throw new NullReferenceException();
                L_18040176c:
                if (saveManager1.stats == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.stats.enemyLogs == null)
                {
                    throw new NullReferenceException();
                }
                var obj12 = saveManager1.stats.enemyLogs[eEnemy];
                if (obj12 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = obj12.kills;
                numKills = num1;
                int num2 = obj12.currentChallengeTier;
                RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
                int num3;
                if (num2 <= 0)
                {
                    num3 = 1;
                }
                else
                {
                    float real1 = Mathf.Pow(10.0f, (float)((num2 + 0x1)));
                    num3 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                }
                if (DataManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                EnemyData enemyData1 = DataManager.Instance.GetEnemyData(eEnemy);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                bool flag1 = (enemyData1 == null);
                if (flag1)
                {
                    num4 = 0;
                }
                else
                {
                    if (enemyData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (true != flag1)
                    {
                        float real2 = (float)(num3);
                    }
                    else
                    {

                    }
                    float real3 = 1.0f / enemyData1.creditCost * (float)(num3);
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    double real4 = Math.Ceiling(real3);
                    num4 = (real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue);
                }
                numKillsForNextChallengeTier = num4;
                int num5 = obj12.currentChallengeTier;
                numChallengesClaimed = num5;
                float real5 = (float)(numKills) / (float)(numKillsForNextChallengeTier);
                float real6 = (0f > real5) == true ? 0f : (real5 > 1.0f) == false ? real5 : 1.0f;
                float real7 = (float)(numKillsForNextChallengeTier);
                currentChallengeProgress = real6;
                return;
            }
        }
        // RVA: 0x402120 VA: 0x180402120
        public static bool HasUnclaimedReward(EEnemy eEnemy)
        {
            int num2;
            int num3;
            int num4;
            float num1 = default;
            num2 = 0;
            num3 = 0;
            num4 = 0;
            RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
            LogUtility.GetChallengeProgress(eEnemy, out num1, out num2, out num3, out num4);
            if ((num1 >= 1.0f) == true)
            {
                return num2 < LogUtility.numMaxChallenges;
            }
            return false;
        }
        // RVA: 0x401D50 VA: 0x180401D50
        public static bool HasAnyUnclaimedReward()
        {
            foreach (EEnemy e in Enum.GetValues(typeof(EEnemy)))
            {
                GetChallengeProgress(e, out float progress, out int claimed, out int kills, out int target);
                if (progress >= 1f && claimed < numMaxChallenges) return true;
            }
            return false;
        }
        // RVA: 0x402020 VA: 0x180402020
        public static bool HasClaimedAllRewards(EEnemy eEnemy)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj2;
                    if (saveManager1.stats == null)
                    {
                        obj2 = saveManager1.stats;
                    }
                    else if (saveManager1.stats.enemyLogs == null)
                    {
                        obj2 = saveManager1.stats;
                        var obj3 = saveManager1.stats.enemyLogs;
                    }
                    else
                    {
                        var obj4 = saveManager1.stats.enemyLogs[eEnemy];
                        if (obj4 != null)
                        {
                            int num1 = obj4.currentChallengeTier;
                            RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
                            return num1 >= LogUtility.numMaxChallenges;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x401780 VA: 0x180401780
        public static int GetNumChallengeKills(EEnemy eEnemy, int tier)
        {
            int num1;
            if (tier <= 0)
            {
                num1 = 1;
            }
            else
            {
                float real1 = Mathf.Pow(10.0f, (float)((tier + 0x1)));
                num1 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
            }
            if (DataManager.Instance == null)
            {
                DataManager dataManager1 = DataManager.Instance;
            }
            else
            {
                EnemyData enemyData1 = DataManager.Instance.GetEnemyData(eEnemy);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                bool flag1 = (enemyData1 == null);
                if (flag1)
                {
                    return 0;
                }
                if (enemyData1 != null)
                {
                    if (true != flag1)
                    {
                        float real2 = (float)(num1);
                    }
                    else
                    {

                    }
                    float real3 = 1.0f / enemyData1.creditCost * (float)(num1);
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    double real4 = Math.Ceiling(real3);
                    return (real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue);
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x401C80 VA: 0x180401C80
        public static int GetReward(EEnemy eEnemy)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj2;
                    if (saveManager1.stats == null)
                    {
                        obj2 = saveManager1.stats;
                    }
                    else if (saveManager1.stats.enemyLogs == null)
                    {
                        obj2 = saveManager1.stats;
                        var obj3 = saveManager1.stats.enemyLogs;
                    }
                    else
                    {
                        var obj4 = saveManager1.stats.enemyLogs[eEnemy];
                        if (obj4 != null)
                        {
                            return (obj4.currentChallengeTier + 1) * 100;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4022C0 VA: 0x1804022C0
        static LogUtility()
        {
            LogUtility.numMaxChallenges = 6;
        }
    }
}
