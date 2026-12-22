using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4641

using Assets.Scripts.Stats___Achievements.Discord;
using Discord;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DiscordManager : MonoBehaviour
{
    public static bool ENABLED; // static @0x0
    [global::System.NonSerialized] public bool isRunning; // 0x20
    [global::System.NonSerialized] public Discord.Discord discord; // 0x28
    public static DiscordManager Instance; // static @0x8
    [global::System.NonSerialized] public float checkReconnectTimer; // 0x30
    [global::System.NonSerialized] public long appid; // 0x38
    // RVA: 0x354E40 VA: 0x180354E40
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(DiscordManager).TypeHandle);
        DiscordManager discordManager1 = DiscordManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (discordManager1 != null)
        {
            UnityEngine.Object.Destroy(this); return;
        }
        else
        {
            DiscordManager.Instance = this;
            if (!DiscordManager.ENABLED)
            {
                this.enabled = false; return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
                DiscordRichPresence.Init();
                DiscordRichPresence.UpdateMainMenu();
                this.TryReconnect(); return;
            }
        }
    }
    // RVA: 0x354FB0 VA: 0x180354FB0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(DiscordManager).TypeHandle);
        DiscordManager discordManager1 = DiscordManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(discordManager1 != this))
        {
            RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
            DiscordRichPresence.OnDestroy();
            if (this.discord == null)
            {
                Discord.Discord discord1 = this.discord;
            }
            else
            {
                this.discord.Dispose();
            }
        }
    }
    // RVA: 0x355120 VA: 0x180355120
    public void UpdateActivity(Activity activity)
    {
        RuntimeHelpers.RunClassConstructor(typeof(DiscordManager).TypeHandle);
        if (!DiscordManager.ENABLED)
        {
            return;
        }
        if (!this.isRunning)
        {
            return;
        }
        if (this.discord == null)
        {
            var obj7 = this.discord;
        }
        else
        {
            ActivityManager.UpdateActivityHandler updateActivityHandler2;
            ActivityManager activityManager1 = this.discord.GetActivityManager();
            RuntimeHelpers.RunClassConstructor(typeof(DiscordManager.__c).TypeHandle);
            ActivityManager.UpdateActivityHandler updateActivityHandler1 = DiscordManager.__c.__9__8_0;
            if (updateActivityHandler1 != null)
            {
                updateActivityHandler2 = updateActivityHandler1;
            }
            else
            {
                DiscordManager.__c obj11 = DiscordManager.__c.__9;
                ActivityManager.UpdateActivityHandler updateActivityHandler3 = new ActivityManager.UpdateActivityHandler(obj11._UpdateActivity_b__8_0);
                DiscordManager.__c.__9__8_0 = updateActivityHandler3;
                updateActivityHandler2 = updateActivityHandler3;
            }
            if (activityManager1 != null)
            {
                Activity activity1 = activity;
                activityManager1.UpdateActivity(activity1, updateActivityHandler2);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x355320 VA: 0x180355320
    public void Update() { }     // RVA: 0x355080 VA: 0x180355080
    public void TryReconnect()
    {
        long num1 = this.appid;
        Discord.Discord discord1 = new Discord.Discord(num1, 1);
        this.discord = discord1;
        this.isRunning = true;
        object obj6 = null;
    }
    // RVA: 0x3554C0 VA: 0x1803554C0
    public DiscordManager() : base()
    {
        this.checkReconnectTimer = 5.0f;
        this.appid = 1336699900590690314;
        {} return;
    }
    // RVA: 0x355480 VA: 0x180355480
    static DiscordManager()
    {
        DiscordManager.ENABLED = true;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static DiscordManager.__c __9; // static @0x0
        public static ActivityManager.UpdateActivityHandler __9__8_0; // static @0x8
        // RVA: 0x363480 VA: 0x180363480
        static __c()
        {
            DiscordManager.__c obj1 = new DiscordManager.__c();
            DiscordManager.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void _UpdateActivity_b__8_0(Result res)
        {
        }
    }
}
