using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4918

using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

public static partial class SteamLeaderboardsManagerNew
{
    public const string lbVersion = "v2";
    public const string killsLb = "kills";
    public const string killsLbWeekly = "kills_weekly";
    public const string friendsLb = "friends";
    public static SteamLeaderboardNew leaderboardKillsAllTime; // static @0x0
    public static SteamLeaderboardNew leaderboardKillsWeekly; // static @0x8
    public static SteamLeaderboardNew leaderboardBannedPlayers; // static @0x10
    public static List<SteamLeaderboardNew> leaderboardNames; // static @0x18
    public static Dictionary<string, SteamLeaderboardNew> lbNameToLeaderboard; // static @0x20
    public static HashSet<ulong> cheaters; // static @0x28
    public static Dictionary<string, CallResult<LeaderboardFindResult_t>> leaderboardFindResults; // static @0x30
    public static Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> leaderboardScoresDownloadedResults; // static @0x38
    public static Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> leaderboardScoresDownloadedLocalResults; // static @0x40
    public static Dictionary<string, CallResult<LeaderboardScoreUploaded_t>> leaderboardScoreUploadResults; // static @0x48
    public static Action A_CheatersUpdated; // static @0x50
    public static bool initialized; // static @0x58
    public static Queue<LeaderboardUploadQueued> uploadQueue; // static @0x60
    public static bool isLeaderboardUploadInProgress; // static @0x68
    public static DateTime currentUploadStartTime; // static @0x70
    public static float uploadTimeoutSeconds; // static @0x78
    public static Action<string, int> A_LeaderboardScoreUploaded; // static @0x80
    // RVA: 0x5288D0 VA: 0x1805288D0
    public static void Init()
    {
    unsafe
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    SteamLeaderboardsManagerNew.initialized = true;
    SteamLeaderboardNew steamLeaderboardNew1 = SteamLeaderboardsManagerNew.leaderboardBannedPlayers;
    if (steamLeaderboardNew1 != null)
    {
        Dictionary<string, SteamLeaderboardNew> dictionary21 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
        if (dictionary21 != null)
        {
            dictionary21[steamLeaderboardNew1.lbName] = SteamLeaderboardsManagerNew.leaderboardBannedPlayers;
            SteamLeaderboardNew steamLeaderboardNew2 = SteamLeaderboardsManagerNew.leaderboardBannedPlayers;
            if (steamLeaderboardNew2 != null)
            {
                SteamLeaderboardsManagerNew.FindLeaderboard(steamLeaderboardNew2.lbName);
                List<SteamLeaderboardNew> list11 = SteamLeaderboardsManagerNew.leaderboardNames;
                if (list11 != null)
                {
                    List<SteamLeaderboardNew>.Enumerator list12 = list11.GetEnumerator();
                    List<SteamLeaderboardNew>.Enumerator list13 = list12;
                    ;
                    long num1 = 0;
                    object obj12 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(list13.MoveNext()))
                            {
                                break;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                            if (list13.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            Dictionary<string, SteamLeaderboardNew> dictionary22 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
                            if (dictionary22 == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary22[list13.Current.lbName] = list13.Current;
                            Dictionary<string, SteamLeaderboardNew> dictionary23 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
                            if (dictionary23 == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary23[list13.Current.lbNameFriends] = list13.Current;
                            SteamLeaderboardsManagerNew.FindLeaderboard(list13.Current.lbName);
                            SteamLeaderboardsManagerNew.FindLeaderboard(list13.Current.lbNameFriends);
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    list13.Dispose();
                    Action<SteamLeaderboardNew> action11 = SteamLeaderboardNew.A_LeaderboardReady;
                    Action<SteamLeaderboardNew> action12 = new Action<SteamLeaderboardNew>(SteamLeaderboardsManagerNew.OnLeaderboardReady);
                    Delegate delegate1 = Delegate.Combine(action11, action12);
                    if (delegate1 != null)
                    {
                        Action<SteamLeaderboardNew> action13 = delegate1 as Action<SteamLeaderboardNew>;
                        if (action13 == null)
                        {
                            throw new InvalidCastException();
                        }
                        SteamLeaderboardNew.A_LeaderboardReady = action13;
                        Action<SteamLeaderboardNew> action14 = delegate1 as Action<SteamLeaderboardNew>;
                        if (action14 == null)
                        {
                            throw new InvalidCastException();
                        }
                    }
                    else
                    {
                        SteamLeaderboardNew.A_LeaderboardReady = null;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
                    Action action1 = SteamManager.A_UpdateComponents;
                    Action action2 = new Action(SteamLeaderboardsManagerNew.Update);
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
                        return;
                    }
                    SteamManager.A_UpdateComponents = null;
                    return;
                }
            }
        }
    }
    throw new NullReferenceException();
    L_180528ce9:
    throw new NullReferenceException();
    L_180528cef:
    throw new NullReferenceException();
    L_180528cf4:
    throw new NullReferenceException();
    }
    }
    // RVA: 0x529360 VA: 0x180529360
    public static void OnDestroy()
    {
    Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>.ValueCollection.Enumerator dictionary21 = default;
    long num1 = 0;
    Dictionary<string, CallResult<LeaderboardScoreUploaded_t>>.ValueCollection.Enumerator dictionary22 = default;
    long num2 = 0;
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    Dictionary<string, CallResult<LeaderboardFindResult_t>> dictionary23 = SteamLeaderboardsManagerNew.leaderboardFindResults;
    if (dictionary23 != null)
    {
        Dictionary<string, CallResult<LeaderboardFindResult_t>>.ValueCollection dictionary24 = dictionary23.Values;
        if (dictionary24 != null)
        {
            Dictionary<string, CallResult<LeaderboardFindResult_t>>.ValueCollection.Enumerator dictionary25 = dictionary24.GetEnumerator();
            Dictionary<string, CallResult<LeaderboardFindResult_t>>.ValueCollection.Enumerator dictionary26 = dictionary25;
            ;
            long num3 = 0;
            object obj12 = null;
            try
            {
                while (true)
                {
                    if (!(dictionary26.MoveNext()))
                    {
                        break;
                    }
                    dictionary26.Current?.Dispose();
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
            }
            dictionary26.Dispose();
            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
            Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> dictionary27 = SteamLeaderboardsManagerNew.leaderboardScoresDownloadedResults;
            if (dictionary27 != null)
            {
                Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>.ValueCollection dictionary28 = dictionary27.Values;
                if (dictionary28 != null)
                {
                    Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>.ValueCollection.Enumerator dictionary29 = dictionary28.GetEnumerator();
                    dictionary21 = dictionary29;
                    ;
                    num3 = 0;
                    ;
                    try
                    {
                        while (true)
                        {
                            if (!(dictionary21.MoveNext()))
                            {
                                break;
                            }
                            if (dictionary21.Current != null)
                            {
                                dictionary21.Current.Dispose();
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    dictionary21.Dispose();
                    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                    Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> dictionary210 = SteamLeaderboardsManagerNew.leaderboardScoresDownloadedLocalResults;
                    if (dictionary210 != null)
                    {
                        Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>.ValueCollection dictionary211 = dictionary210.Values;
                        if (dictionary211 != null)
                        {
                            Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>.ValueCollection.Enumerator dictionary212 = dictionary211.GetEnumerator();
                            dictionary21 = dictionary212;
                            ;
                            num3 = 0;
                            ;
                            try
                            {
                                while (true)
                                {
                                    if (!(dictionary21.MoveNext()))
                                    {
                                        break;
                                    }
                                    if (dictionary21.Current != null)
                                    {
                                        dictionary21.Current.Dispose();
                                    }
                                }
                            }
                            catch (System.Exception __ex)
                            {
                                ;
                                throw;
                            }
                            dictionary21.Dispose();
                            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
                            Dictionary<string, CallResult<LeaderboardScoreUploaded_t>> dictionary213 = SteamLeaderboardsManagerNew.leaderboardScoreUploadResults;
                            if (dictionary213 != null)
                            {
                                Dictionary<string, CallResult<LeaderboardScoreUploaded_t>>.ValueCollection dictionary214 = dictionary213.Values;
                                if (dictionary214 != null)
                                {
                                    Dictionary<string, CallResult<LeaderboardScoreUploaded_t>>.ValueCollection.Enumerator dictionary215 = dictionary214.GetEnumerator();
                                    dictionary22 = dictionary215;
                                    ;
                                    num3 = 0;
                                    ;
                                    try
                                    {
                                        while (true)
                                        {
                                            if (!(dictionary22.MoveNext()))
                                            {
                                                break;
                                            }
                                            if (dictionary22.Current != null)
                                            {
                                                dictionary22.Current.Dispose();
                                            }
                                        }
                                    }
                                    catch (System.Exception __ex)
                                    {
                                        ;
                                        throw;
                                    }
                                    dictionary22.Dispose();
                                    Action<SteamLeaderboardNew> action11 = SteamLeaderboardNew.A_LeaderboardReady;
                                    Action<SteamLeaderboardNew> action12 = new Action<SteamLeaderboardNew>(SteamLeaderboardsManagerNew.OnLeaderboardReady);
                                    Delegate delegate1 = Delegate.Remove(action11, action12);
                                    if (delegate1 != null)
                                    {
                                        Action<SteamLeaderboardNew> action13 = delegate1 as Action<SteamLeaderboardNew>;
                                        if (action13 == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                        SteamLeaderboardNew.A_LeaderboardReady = action13;
                                        Action<SteamLeaderboardNew> action14 = delegate1 as Action<SteamLeaderboardNew>;
                                        if (action14 == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                    }
                                    else
                                    {
                                        SteamLeaderboardNew.A_LeaderboardReady = null;
                                    }
                                    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
                                    Action action1 = SteamManager.A_UpdateComponents;
                                    Action action2 = new Action(SteamLeaderboardsManagerNew.Update);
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
                                        return;
                                    }
                                    SteamManager.A_UpdateComponents = null;
                                    return;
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
    // RVA: 0x52A020 VA: 0x18052A020
    public static void Update()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    SteamLeaderboardsManagerNew.CheckUploadQueue(); return;
    }
    // RVA: 0x5292B0 VA: 0x1805292B0
    public static void MenuOpened()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    SteamLeaderboardNew steamLeaderboardNew1 = SteamLeaderboardsManagerNew.leaderboardKillsWeekly;
    if (steamLeaderboardNew1 != null)
    {
        SteamLeaderboardsManagerNew.TryRefreshLeaderboard(steamLeaderboardNew1.lbName);
        SteamLeaderboardNew steamLeaderboardNew2 = SteamLeaderboardsManagerNew.leaderboardKillsAllTime;
        if (steamLeaderboardNew2 != null)
        {
            SteamLeaderboardsManagerNew.TryRefreshLeaderboard(steamLeaderboardNew2.lbName);
            SteamLeaderboardNew steamLeaderboardNew3 = SteamLeaderboardsManagerNew.leaderboardBannedPlayers;
            if (steamLeaderboardNew3 != null)
            {
                SteamLeaderboardsManagerNew.TryRefreshLeaderboard(steamLeaderboardNew3.lbName); return;
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x529E40 VA: 0x180529E40
    public static void QueueLeaderboardUpload(string leaderboardName, int score, int[] details, bool isFriendsLb)
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    Queue<LeaderboardUploadQueued> queue11 = SteamLeaderboardsManagerNew.uploadQueue;
    bool flag1 = isFriendsLb;
    LeaderboardUploadQueued leaderboardUploadQueued1 = new LeaderboardUploadQueued(leaderboardName, score, details, flag1);
    if (queue11 == null)
    {
        throw new NullReferenceException();
    }
    queue11.Enqueue(leaderboardUploadQueued1); return;
    }
    // RVA: 0x528050 VA: 0x180528050
    public static void CheckUploadQueue() { }
    // RVA: 0x5286E0 VA: 0x1805286E0
    public static void FindLeaderboard(string leaderboardName)
    {
    SteamAPICall_t steamApiCallT1 = SteamUserStats.FindLeaderboard(leaderboardName);
    CallResult<LeaderboardFindResult_t>.APIDispatchDelegate callResult11 = new CallResult<LeaderboardFindResult_t>.APIDispatchDelegate(SteamLeaderboardsManagerNew.OnLeaderboardFindResult);
    CallResult<LeaderboardFindResult_t> callResult12 = CallResult<LeaderboardFindResult_t>.Create(callResult11);
    if (callResult12 != null)
    {
        callResult12.Set(steamApiCallT1, null);
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        Dictionary<string, CallResult<LeaderboardFindResult_t>> dictionary21 = SteamLeaderboardsManagerNew.leaderboardFindResults;
        if (dictionary21 != null)
        {
            dictionary21[leaderboardName] = callResult12; return;
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x5282A0 VA: 0x1805282A0
    public static void DownloadLeaderboardEntries(string lbName, SteamLeaderboard_t handle, ELeaderboardDataRequest dataRequest, int rangeStart, int rangeEnd)
    {
    SteamLeaderboardsManagerNew.__c__DisplayClass27_0 obj5 = new SteamLeaderboardsManagerNew.__c__DisplayClass27_0();
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    Dictionary<string, SteamLeaderboardNew> dictionary21 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
    if (dictionary21 == null)
    {
        throw new NullReferenceException();
    }
    if (!(dictionary21.ContainsKey(lbName)))
    {
        string text1 = string.Concat("Couldn't find lb: ", lbName);
        object obj8 = null;
        return;
    }
    SteamAPICall_t steamApiCallT1 = SteamUserStats.DownloadLeaderboardEntries(handle, dataRequest, rangeStart, rangeEnd);
    if (obj5 != null)
    {
        obj5.callResult = null;
        CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate callResult11 = new CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate(obj5._DownloadLeaderboardEntries_b__0);
        CallResult<LeaderboardScoresDownloaded_t> callResult12 = CallResult<LeaderboardScoresDownloaded_t>.Create(callResult11);
        obj5.callResult = callResult12;
        if (obj5.callResult == null)
        {
            CallResult<LeaderboardScoresDownloaded_t> callResult13 = obj5.callResult;
        }
        else
        {
            obj5.callResult.Set(steamApiCallT1, null);
            int num2 = rangeStart;
            object obj15 = (object)(num2);
            int num3 = rangeEnd;
            object obj16 = (object)(num3);
            string text2 = string.Format("Requested {0} entries from {1} to {2}", lbName, obj15, obj16);
            object obj18 = null;
            return;
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x5284E0 VA: 0x1805284E0
    public static void DownloadLeaderboardEntryLocal(string lbName, SteamLeaderboard_t handle)
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    Dictionary<string, SteamLeaderboardNew> dictionary21 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
    if (dictionary21 != null)
    {
        if (!(dictionary21.ContainsKey(lbName)))
        {
            string text1 = string.Concat("Couldn't find lb: ", lbName);
            {} return;
        }
        else
        {
            CSteamID[] cSteamIdArray1 = new CSteamID[1];
            CSteamID cSteamId1 = SteamUser.GetSteamID();
            if (cSteamIdArray1 != null)
            {
                if (unchecked((uint)(cSteamIdArray1.Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                cSteamIdArray1[0x0] = cSteamId1;
                int num1 = cSteamIdArray1.Length;
                SteamAPICall_t steamApiCallT1 = SteamUserStats.DownloadLeaderboardEntriesForUsers(handle, cSteamIdArray1, num1);
                CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate callResult11 = new CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate(SteamLeaderboardsManagerNew.LeaderboardScoresDownloadedLocal);
                CallResult<LeaderboardScoresDownloaded_t> callResult12 = CallResult<LeaderboardScoresDownloaded_t>.Create(callResult11);
                if (callResult12 != null)
                {
                    callResult12.Set(steamApiCallT1, null);
                    Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> dictionary22 = SteamLeaderboardsManagerNew.leaderboardScoresDownloadedLocalResults;
                    if (dictionary22 != null)
                    {
                        dictionary22[lbName] = callResult12; return;
                    }
                }
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x52A060 VA: 0x18052A060
    public static void UploadLeaderboardScore(string leaderboardName, int score, int[] details, bool isFriendsLb) { }
    // RVA: 0x529F10 VA: 0x180529F10
    public static void TryRefreshLeaderboard(string lbName)
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    if (!SteamLeaderboardsManagerNew.initialized)
    {
        return;
    }
    Dictionary<string, SteamLeaderboardNew> dictionary21 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
    if (dictionary21 != null)
    {
        SteamLeaderboardNew steamLeaderboardNew1 = dictionary21[lbName];
        if (steamLeaderboardNew1 != null)
        {
            if (!(steamLeaderboardNew1.IsReadyToDownloadEntries()))
            {
                return;
            }
            Dictionary<string, SteamLeaderboardNew> dictionary22 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
            if (dictionary22 != null)
            {
                SteamLeaderboardNew steamLeaderboardNew2 = dictionary22[lbName];
                if (steamLeaderboardNew2 != null)
                {
                    steamLeaderboardNew2.Refresh(); return;
                }
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x528800 VA: 0x180528800
    public static SteamLeaderboardNew GetLeaderboard(string lbName)
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    Dictionary<string, SteamLeaderboardNew> dictionary21 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
    if (dictionary21 != null)
    {
        if (dictionary21.ContainsKey(lbName))
        {
            Dictionary<string, SteamLeaderboardNew> dictionary22 = SteamLeaderboardsManagerNew.lbNameToLeaderboard;
            if (dictionary22 != null)
            {
                return dictionary22[lbName];
            }
        }
        else
        {
            return null;
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x528D30 VA: 0x180528D30
    public static bool IsCheater(ulong steamid)
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    HashSet<ulong> hashSet11 = SteamLeaderboardsManagerNew.cheaters;
    if (hashSet11 == null)
    {
        throw new NullReferenceException();
    }
    return hashSet11.Contains(steamid);
    }
    // RVA: 0x529C40 VA: 0x180529C40
    public static void OnLeaderboardReady(SteamLeaderboardNew leaderboard) { }
    // RVA: 0x529A40 VA: 0x180529A40
    public static void OnLeaderboardFindResult(LeaderboardFindResult_t param, bool bioFailure) { }
    // RVA: 0x528F80 VA: 0x180528F80
    public static void LeaderboardScoresDownloadedLocal(LeaderboardScoresDownloaded_t param, bool biofailure) { }
    // RVA: 0x528DB0 VA: 0x180528DB0
    public static void LeaderboardScoreUploaded(LeaderboardScoreUploaded_t param, bool biofailure) { }
    // RVA: 0x52A3D0 VA: 0x18052A3D0
    static SteamLeaderboardsManagerNew()
    {
        leaderboardKillsAllTime = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("kills", false, 200, 150, true);
        leaderboardKillsWeekly = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("kills_weekly", false, 200, 150, true);
        leaderboardBannedPlayers = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("banned_players", true, 1000, 1000, false);
        leaderboardNames = new() { leaderboardKillsAllTime, leaderboardKillsWeekly };
        lbNameToLeaderboard = new();
        cheaters = new();
        leaderboardFindResults = new();
        leaderboardScoresDownloadedResults = new();
        leaderboardScoresDownloadedLocalResults = new();
        leaderboardScoreUploadResults = new();
        uploadQueue = new();
        isLeaderboardUploadInProgress = false;
        uploadTimeoutSeconds = 10f;
    }

    public sealed partial class __c__DisplayClass27_0
    {
        public CallResult<LeaderboardScoresDownloaded_t> callResult; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass27_0() : base()
        {
        }
        // RVA: 0x52CF50 VA: 0x18052CF50
        public void _DownloadLeaderboardEntries_b__0(LeaderboardScoresDownloaded_t param, bool failure)
        {
            if (!failure && param.m_hSteamLeaderboard.m_SteamLeaderboard != 0)
            {
                string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
                if (SteamLeaderboardsManagerNew.lbNameToLeaderboard.ContainsKey(leaderboardName))
                {
                    SteamLeaderboardsManagerNew.lbNameToLeaderboard[leaderboardName].OnDownloadResults(leaderboardName, param);
                }
            }
            this.callResult?.Dispose();
        }
    }
}
