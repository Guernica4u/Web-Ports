using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5462

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Steam
{

    public static partial class SteamStatsManager
    {
        public static bool areStatsReady; // static @0x0
        public static Callback<UserStatsReceived_t> m_UserStatsReceived; // static @0x8
        public static bool hasQueuedUpload; // static @0x10
        public static float uploadReadyAtTime; // static @0x14
        public static float uploadCooldown; // static @0x18
        public static Dictionary<string, int> cachedStatUpdates; // static @0x20
        public static float setCachedStatsInterval; // static @0x28
        public static float nextSetCachedStatsTime; // static @0x2c
        public static bool hasChanges; // static @0x30
        // RVA: 0x3EE690 VA: 0x1803EE690
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            if (SteamManager.initialized)
            {
                RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
                bool flag1 = SteamUserStats.RequestCurrentStats();
            }
            Action action1 = SteamManager.A_UpdateComponents;
            Action action2 = new Action(SteamStatsManager.Update);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
            Action action4 = SteamManager.A_Initialized;
            Action action5 = new Action(SteamStatsManager.RequestStats);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_Initialized = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_Initialized = null;
            }
            Action action8 = GameManager.A_GameOver;
            Action action9 = new Action(SteamStatsManager.QueueUpload);
            Delegate delegate3 = Delegate.Combine(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
            Action action12 = MainMenu.A_MenuOpened;
            Action action13 = new Action(SteamStatsManager.QueueUpload);
            Delegate delegate4 = Delegate.Combine(action12, action13);
            if (delegate4 != null)
            {
                Action action14 = delegate4 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action14;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            Action<string, MyStat> action21 = MyStats.A_StatUpdated;
            Action<string, MyStat> action22 = new Action<string, MyStat>(SteamStatsManager.OnStatUpdated);
            Delegate delegate5 = Delegate.Combine(action21, action22);
            if (delegate5 != null)
            {
                Action<string, MyStat> action23 = delegate5 as Action<string, MyStat>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                MyStats.A_StatUpdated = action23;
                Action<string, MyStat> action24 = delegate5 as Action<string, MyStat>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyStats.A_StatUpdated = null;
            }
            Callback<UserStatsReceived_t>.DispatchDelegate callback11 = new Callback<UserStatsReceived_t>.DispatchDelegate(SteamStatsManager.OnUserStatsReceived);
            Callback<UserStatsReceived_t> callback12 = Callback<UserStatsReceived_t>.Create(callback11);
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            SteamStatsManager.m_UserStatsReceived = callback12;
        }
        // RVA: 0x3EECB0 VA: 0x1803EECB0
        public static void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            Action action1 = SteamManager.A_UpdateComponents;
            Action action2 = new Action(SteamStatsManager.Update);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
            Action action4 = SteamManager.A_Initialized;
            Action action5 = new Action(SteamStatsManager.RequestStats);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_Initialized = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_Initialized = null;
            }
            Action action8 = GameManager.A_GameOver;
            Action action9 = new Action(SteamStatsManager.QueueUpload);
            Delegate delegate3 = Delegate.Remove(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
            Action action12 = MainMenu.A_MenuOpened;
            Action action13 = new Action(SteamStatsManager.QueueUpload);
            Delegate delegate4 = Delegate.Remove(action12, action13);
            if (delegate4 != null)
            {
                Action action14 = delegate4 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action14;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            Action<string, MyStat> action21 = MyStats.A_StatUpdated;
            Action<string, MyStat> action22 = new Action<string, MyStat>(SteamStatsManager.OnStatUpdated);
            Delegate delegate5 = Delegate.Remove(action21, action22);
            if (delegate5 != null)
            {
                Action<string, MyStat> action23 = delegate5 as Action<string, MyStat>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                MyStats.A_StatUpdated = action23;
                Action<string, MyStat> action24 = delegate5 as Action<string, MyStat>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyStats.A_StatUpdated = null;
            }
        }
        // RVA: 0x3EF510 VA: 0x1803EF510
        public static void RequestStats()
        {
            SteamUserStats.RequestCurrentStats(); return;
        }
        // RVA: 0x3EF4A0 VA: 0x1803EF4A0
        public static void QueueUpload()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            if (SteamStatsManager.hasChanges)
            {
                SteamStatsManager.hasQueuedUpload = true;
            }
        }
        // RVA: 0x3EF930 VA: 0x1803EF930
        public static void Update()
        {
            float real1 = Time.time;
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            if (((real1) > (SteamStatsManager.nextSetCachedStatsTime)) != false)
            {
                SteamStatsManager.SetCachedStats();
                float real2 = Time.time;
                float real3 = real2 + SteamStatsManager.setCachedStatsInterval;
                SteamStatsManager.nextSetCachedStatsTime = real3;
            }
            if (!SteamStatsManager.hasQueuedUpload)
            {
                return;
            }
            float real4 = Time.time;
            if (((real4) > (SteamStatsManager.uploadReadyAtTime)) == false)
            {
                return;
            }
            if (!SteamStatsManager.hasChanges)
            {
                return;
            }
            float real5 = Time.time;
            float real6 = SteamStatsManager.uploadReadyAtTime;
            if ((real6 > real5) == true)
            {
                return;
            }
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 != null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (!MyTime.paused)
                {
                    return;
                }
            }
            float real7 = Time.time;
            float real8 = real7 + SteamStatsManager.uploadCooldown;
            SteamStatsManager.uploadReadyAtTime = real8;
            if (!SteamStatsManager.areStatsReady)
            {
                if (1 == 0)
                {
                    float real9 = real7 + SteamStatsManager.uploadCooldown;
                }
                bool flag2 = SteamUserStats.RequestCurrentStats();
                return;
            }
            if (1 == 0)
            {
                float real10 = real7 + SteamStatsManager.uploadCooldown;
            }
            SteamStatsManager.hasChanges = false;
            SteamStatsManager.hasQueuedUpload = false;
            SteamUserStats.StoreStats(); return;
        }
        // RVA: 0x3EF750 VA: 0x1803EF750
        public static void TryUploadStats()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            if (!SteamStatsManager.hasChanges)
            {
                return;
            }
            float real1 = Time.time;
            float real2 = SteamStatsManager.uploadReadyAtTime;
            if ((real2 > real1) == true)
            {
                return;
            }
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 != null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (!MyTime.paused)
                {
                    return;
                }
            }
            float real3 = Time.time;
            float real4 = real3 + SteamStatsManager.uploadCooldown;
            SteamStatsManager.uploadReadyAtTime = real4;
            if (!SteamStatsManager.areStatsReady)
            {
                if (1 == 0)
                {
                    float real5 = real3 + SteamStatsManager.uploadCooldown;
                }
                bool flag2 = SteamUserStats.RequestCurrentStats();
                return;
            }
            if (1 == 0)
            {
                float real6 = real3 + SteamStatsManager.uploadCooldown;
            }
            SteamStatsManager.hasChanges = false;
            SteamStatsManager.hasQueuedUpload = false;
            SteamUserStats.StoreStats(); return;
        }
        // RVA: 0x3EF1B0 VA: 0x1803EF1B0
        public static void OnStatUpdated(string arg1, MyStat arg2) { }
        // RVA: 0x3EF520 VA: 0x1803EF520
        public static void SetCachedStats()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            if (!SteamStatsManager.areStatsReady)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
            Dictionary<string, int> dictionary21 = SteamStatsManager.cachedStatUpdates;
            if (dictionary21 != null)
            {
                int num1 = dictionary21.Count;
                if (num1 <= 0)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
                Dictionary<string, int> dictionary22 = SteamStatsManager.cachedStatUpdates;
                if (dictionary22 != null)
                {
                    Dictionary<string, int>.Enumerator dictionary23 = dictionary22.GetEnumerator();
                    Dictionary<string, int>.Enumerator dictionary24 = dictionary23;
                    ;
                    long num2 = 0;
                    object obj7 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(dictionary24.MoveNext()))
                            {
                                break;
                            }
                            bool flag2 = SteamUserStats.SetStat(dictionary24.Current.Key, dictionary24.Current.Value);
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    dictionary24.Dispose();
                    RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
                    Dictionary<string, int> dictionary25 = SteamStatsManager.cachedStatUpdates;
                    if (dictionary25 != null)
                    {
                        dictionary25.Clear();
                        SteamStatsManager.hasChanges = true;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3EF320 VA: 0x1803EF320
        public static void OnUserStatsReceived(UserStatsReceived_t param) { }
        // RVA: 0x3EFC00 VA: 0x1803EFC00
        static SteamStatsManager()
        {
            SteamStatsManager.areStatsReady = false;
            SteamStatsManager.uploadCooldown = 60.0f;
            Dictionary<string, int> dictionary21 = new Dictionary<string, int>();
            SteamStatsManager.cachedStatUpdates = dictionary21;
            SteamStatsManager.setCachedStatsInterval = 1.0f;
            SteamStatsManager.hasChanges = false;
        }
    }
}
