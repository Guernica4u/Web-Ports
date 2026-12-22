using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5460

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Steam
{

    public static partial class SteamAchievementsManager
    {
        public static bool ENABLED; // static @0x0
        public static bool hasQueuedUpload; // static @0x1
        public static float uploadAtTime; // static @0x4
        // RVA: 0x3EB8C0 VA: 0x1803EB8C0
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<string> action11 = MyAchievements.A_TryUnlock;
            Action<string> action12 = new Action<string>(SteamAchievementsManager.TryUnlockAchievement);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<string> action13 = delegate1 as Action<string>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_TryUnlock = action13;
                Action<string> action14 = delegate1 as Action<string>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_TryUnlock = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            Action action1 = SteamManager.A_UpdateComponents;
            Action action2 = new Action(SteamAchievementsManager.Update);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
        }
        // RVA: 0x3EBB10 VA: 0x1803EBB10
        public static void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<string> action11 = MyAchievements.A_TryUnlock;
            Action<string> action12 = new Action<string>(SteamAchievementsManager.TryUnlockAchievement);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<string> action13 = delegate1 as Action<string>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_TryUnlock = action13;
                Action<string> action14 = delegate1 as Action<string>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_TryUnlock = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            Action action1 = SteamManager.A_UpdateComponents;
            Action action2 = new Action(SteamAchievementsManager.Update);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
        }
        // RVA: 0x3EBF20 VA: 0x1803EBF20
        public static void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamAchievementsManager).TypeHandle);
            if (!SteamAchievementsManager.ENABLED)
            {
                return;
            }
            if (!SteamAchievementsManager.hasQueuedUpload)
            {
                return;
            }
            float real1 = Time.time;
            if ((real1 > SteamAchievementsManager.uploadAtTime) == false)
            {
                return;
            }
            SteamAchievementsManager.hasQueuedUpload = false;
            SteamUserStats.StoreStats(); return;
        }
        // RVA: 0x3EBDE0 VA: 0x1803EBDE0
        public static void TryUnlockAchievement(string achievementKey) { }
        // RVA: 0x3EBD60 VA: 0x1803EBD60
        public static void QueueUpload()
        {
            float real1 = Time.time;
            RuntimeHelpers.RunClassConstructor(typeof(SteamAchievementsManager).TypeHandle);
            SteamAchievementsManager.uploadAtTime = real1 + 5.0f;
            SteamAchievementsManager.hasQueuedUpload = true;
        }
        // RVA: 0x3EBF10 VA: 0x1803EBF10
        public static void TryUploadAchievements()
        {
            SteamUserStats.StoreStats(); return;
        }
        // RVA: 0x3EB740 VA: 0x1803EB740
        public static void CheckAchievements() { }
        // RVA: 0x3EC000 VA: 0x1803EC000
        static SteamAchievementsManager()
        {
            SteamAchievementsManager.ENABLED = true;
        }
    }
}
