using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4919

using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using Steamworks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SteamManager : MonoBehaviour
{
    public static bool initialized; // static @0x0
    public static SteamManager Instance; // static @0x8
    public static AppId_t APP_ID; // static @0x10
    public static Action A_UpdateComponents; // static @0x18
    public static Action A_Initialized; // static @0x20
    public static ulong steamId; // static @0x28
    public static Action<ulong> A_PlayerInformationArrived; // static @0x30
    // RVA: 0x52AB30 VA: 0x18052AB30
    public static void InitOnPlayMode()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
    SteamManager.initialized = false;
    SteamManager.Instance = null;
    }
    // RVA: 0x52AC00 VA: 0x18052AC00 Slot: 4
    public virtual void Load()
    {
        if (Instance != null && Instance != this) { UnityEngine.Object.Destroy(this.gameObject); return; }
        Instance = this; // initialized stays false, which switches the other Steam code off
    }
    // RVA: 0x52B110 VA: 0x18052B110 Slot: 5
    public virtual void OnDestroy()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
    SteamManager steamManager1 = SteamManager.Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (!(steamManager1 != this))
    {
        SteamManager.Instance = null;
        SteamTimelineManager.OnDestroy();
        RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
        SteamStatsManager.OnDestroy();
        RuntimeHelpers.RunClassConstructor(typeof(SteamAchievementsManager).TypeHandle);
        SteamAchievementsManager.OnDestroy();
        SteamRichPresenceManager.OnDestroy();
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        SteamLeaderboardsManagerNew.OnDestroy();
        if (SteamManager.initialized)
        {
            SteamAPI.Shutdown();
        }
    }
    }
    // RVA: 0x52AA20 VA: 0x18052AA20
    public void InitComponents()
    {
    SteamTimelineManager.Init();
    RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
    SteamStatsManager.Init();
    RuntimeHelpers.RunClassConstructor(typeof(SteamAchievementsManager).TypeHandle);
    SteamAchievementsManager.Init();
    SteamRichPresenceManager.Init();
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    SteamLeaderboardsManagerNew.Init();
    Callback<PersonaStateChange_t>.DispatchDelegate callback11 = new Callback<PersonaStateChange_t>.DispatchDelegate(this.OnPersonaStateChange);
    Callback<PersonaStateChange_t>.Create(callback11); return;
    }
    // RVA: 0x52A980 VA: 0x18052A980
    public void DestroyComponents()
    {
    SteamTimelineManager.OnDestroy();
    RuntimeHelpers.RunClassConstructor(typeof(SteamStatsManager).TypeHandle);
    SteamStatsManager.OnDestroy();
    RuntimeHelpers.RunClassConstructor(typeof(SteamAchievementsManager).TypeHandle);
    SteamAchievementsManager.OnDestroy();
    SteamRichPresenceManager.OnDestroy();
    RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
    SteamLeaderboardsManagerNew.OnDestroy(); return;
    }
    // RVA: 0x52B2A0 VA: 0x18052B2A0
    public void OnPersonaStateChange(PersonaStateChange_t param)
    {
    unsafe
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
    Action<ulong> action11 = SteamManager.A_PlayerInformationArrived;
    if (action11 == null)
    {
        return;
    }
    action11.Invoke(param.m_ulSteamID);
    return;
    }
    }
    // RVA: 0x52B310 VA: 0x18052B310 Slot: 6
    public virtual void Update()
    {
    unsafe
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
    if (!SteamManager.initialized)
    {
        return;
    }
    SteamAPI.RunCallbacks();
    Action action1 = SteamManager.A_UpdateComponents;
    if (action1 == null)
    {
        return;
    }
    action1.Invoke();
    return;
    }
    }
    // RVA: 0x52ABB0 VA: 0x18052ABB0
    public static bool IsInitialized()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
    return SteamManager.initialized;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SteamManager() : base()
    {
    {} return;
    }
    // RVA: 0x52B3B0 VA: 0x18052B3B0
    static SteamManager()
    {
    SteamManager.initialized = false;
    SteamManager.APP_ID = ((global::Steamworks.AppId_t)(3405340));
    SteamManager.steamId = 0;
    }
}
