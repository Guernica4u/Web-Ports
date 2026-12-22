using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using UnityEngine;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5466

using Assets.Scripts.Steam;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Steam.LeaderboardsNew
{

    public partial class SteamLeaderboardNew
    {
        public string lbName; // 0x10
        public string lbNameFriends; // 0x18
        public SteamLeaderboard_t lbHandle; // 0x20
        public SteamLeaderboard_t lbHandleFriends; // 0x28
        public List<LeaderboardEntry> globalEntries; // 0x30
        public List<LeaderboardEntry> friendsEntries; // 0x38
        public LeaderboardEntry localEntry; // 0x40
        public int localEntryRankFriends; // 0x48
        public static Action<SteamLeaderboardNew> A_LeaderboardReady; // static @0x0
        [global::System.NonSerialized] public bool isSingleBoard; // 0x4c
        public bool scanForLegit; // 0x4d
        [global::System.NonSerialized] public int leaderboardEntriesPerRequest; // 0x50
        [global::System.NonSerialized] public int currentIndex; // 0x54
        [global::System.NonSerialized] public int numEntriesGlobal; // 0x58
        [global::System.NonSerialized] public int numEntriesFriends; // 0x5c
        [global::System.NonSerialized] public int numDesiredGlobalEntries; // 0x60
        [global::System.NonSerialized] public bool hasFriends; // 0x64
        [global::System.NonSerialized] public bool hasGlobal; // 0x65
        // RVA: 0x3ECC70 VA: 0x1803ECC70
        public SteamLeaderboardNew(string name, bool singleBoard = false, int entriesPerRequest = 200, int desiredNumEntries = 150, bool scanForLegit = true) : base()
        {
            this.globalEntries = new List<LeaderboardEntry>();
            this.friendsEntries = new List<LeaderboardEntry>();
            this.numDesiredGlobalEntries = desiredNumEntries;
            this.scanForLegit = scanForLegit;
            this.isSingleBoard = singleBoard;
            this.leaderboardEntriesPerRequest = entriesPerRequest;
            this.lbName = singleBoard ? name : "v2_" + name;
            if (!singleBoard) this.lbNameFriends = "v2_" + name + "_friends";
        }
        // RVA: 0x3ECBF0 VA: 0x1803ECBF0
        public void SetHandle(SteamLeaderboard_t handle, string lb)
        {
            if (lb == null)
            {
                throw new NullReferenceException();
            }
            if (lb.Contains("friends"))
            {
                this.lbHandleFriends = handle;
                return;
            }
            this.lbHandle = handle;
        }
        // RVA: 0x3EC120 VA: 0x1803EC120
        public bool IsFriendsLb(string lb)
        {
            if (lb == null)
            {
                throw new NullReferenceException();
            }
            return lb.Contains("friends"); /* tail */
        }
        // RVA: 0x3EC180 VA: 0x1803EC180
        public bool IsReadyToDownloadEntries() => false;
        // RVA: 0x3EC170 VA: 0x1803EC170
        public bool IsReadyToDisplay()
        {
            if (this.hasGlobal)
            {
                return this.hasFriends;
            }
            return false;
        }
        // RVA: 0x3EC0B0 VA: 0x1803EC0B0
        public int GetTotalEntries(string lb)
        {
            if (lb == null)
            {
                throw new NullReferenceException();
            }
            if (lb.Contains("friends"))
            {
                int num1 = this.numEntriesFriends;
                return num1;
            }
            int num2 = this.numEntriesGlobal;
            return num2;
        }
        // RVA: 0x3ECA30 VA: 0x1803ECA30
        public void Refresh()
        {
            List<LeaderboardEntry> list11 = new List<LeaderboardEntry>();
            this.friendsEntries = list11;
            List<LeaderboardEntry> list12 = new List<LeaderboardEntry>();
            this.globalEntries = list12;
            this.currentIndex = 0;
            this.hasFriends = false;
            this.hasGlobal = false;
            this.localEntry = null;
            this.localEntryRankFriends = 0;
            this.numEntriesGlobal = 0;
            this.numEntriesFriends = 0;
            this.RequestGlobalEntries();
            if (!(this.isSingleBoard))
            {
                SteamLeaderboard_t steamLeaderboardT1 = this.lbHandleFriends;
                string text1 = this.lbNameFriends;
                RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                SteamLeaderboardsManagerNew.DownloadLeaderboardEntries(text1, steamLeaderboardT1, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 0, 500);
            }
        }
        // RVA: 0x3ECB60 VA: 0x1803ECB60
        public void RequestGlobalEntries()
        {
            int num1 = this.currentIndex;
            int num2 = this.leaderboardEntriesPerRequest;
            SteamLeaderboard_t steamLeaderboardT1 = this.lbHandle;
            string text1 = this.lbName;
            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
            int num4 = num2 + num1;
            SteamLeaderboardsManagerNew.DownloadLeaderboardEntries(text1, steamLeaderboardT1, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, num1, num4);
            int num5 = this.currentIndex;
            int num6 = this.leaderboardEntriesPerRequest;
            this.currentIndex = num5 + 1 + num6;
        }
        // RVA: 0x3EC950 VA: 0x1803EC950
        public void OnDownloadResults(string lbNameDownloaded, LeaderboardScoresDownloaded_t param)
        {
            LeaderboardScoresDownloaded_t leaderboardScoresDownloadedT1;
            object obj6;
            if (lbNameDownloaded == this.lbName)
            {
                leaderboardScoresDownloadedT1 = param;
                obj6 = param.m_cEntryCount;
                ulong num1 = param.m_hSteamLeaderboard.m_SteamLeaderboard;
                ulong num2 = param.m_hSteamLeaderboardEntries.m_SteamLeaderboardEntries;
                int num3 = param.m_cEntryCount;
                this.OnDownloadResultsGlobal(leaderboardScoresDownloadedT1);
                return;
            }
            if (lbNameDownloaded == this.lbNameFriends)
            {
                leaderboardScoresDownloadedT1 = param;
                obj6 = param.m_cEntryCount;
                ulong num4 = param.m_hSteamLeaderboard.m_SteamLeaderboard;
                ulong num5 = param.m_hSteamLeaderboardEntries.m_SteamLeaderboardEntries;
                int num6 = param.m_cEntryCount;
                this.OnDownloadResultsFriends(leaderboardScoresDownloadedT1);
                return;
            }
            string.Concat("OnDownloadResults called with unknown lbName: ", lbNameDownloaded); return;
        }
        // RVA: 0x3EC460 VA: 0x1803EC460
        public void OnDownloadResultsGlobal(LeaderboardScoresDownloaded_t param) { }
        // RVA: 0x3EC1B0 VA: 0x1803EC1B0
        public void OnDownloadResultsFriends(LeaderboardScoresDownloaded_t param) { }
        // RVA: 0x3EC040 VA: 0x1803EC040
        public void CheckIfLeaderboardsAreReady()
        {
            unsafe
            {
                if (!this.isSingleBoard)
                {
                    if (!this.hasFriends)
                    {
                        return;
                    }
                    if (!this.hasGlobal)
                    {
                        return;
                    }
                }
                else if (this.hasGlobal)
                {
                }
                else
                {
                    if (!this.hasFriends)
                    {
                        return;
                    }
                    if (!this.hasGlobal)
                    {
                        return;
                    }
                }
                Action<SteamLeaderboardNew> action11 = SteamLeaderboardNew.A_LeaderboardReady;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(this);
                return;
            }
        }
        // RVA: 0x3EC7C0 VA: 0x1803EC7C0
        public void OnDownloadResultsLocal(string lbNameDownloaded, LeaderboardScoresDownloaded_t param) { }
    }
}
