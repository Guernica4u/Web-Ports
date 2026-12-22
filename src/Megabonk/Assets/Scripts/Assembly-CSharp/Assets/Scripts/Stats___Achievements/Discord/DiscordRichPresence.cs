using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5787

using Assets.Scripts.Steam;
using Discord;
using Inventory__Items__Pickups.Xp_and_Levels;
using Steamworks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Stats___Achievements.Discord
{

    public static partial class DiscordRichPresence
    {
        public static Activity activity; // static @0x0
        public static long startTime; // static @0x90
        public static bool queuedUpdate; // static @0x98
        // RVA: 0x4A8700 VA: 0x1804A8700
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(DiscordRichPresence.RunStarted);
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
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(DiscordRichPresence.UpdateInGame);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(DiscordRichPresence.OnLevelUp);
            Delegate delegate3 = Delegate.Combine(action11, action12);
            if (delegate3 != null)
            {
                Action<int> action13 = delegate3 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate3 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            Action action8 = MainMenu.A_MenuOpened;
            Action action9 = new Action(DiscordRichPresence.UpdateMainMenu);
            Delegate delegate4 = Delegate.Combine(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action10;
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
        }
        // RVA: 0x4A8B00 VA: 0x1804A8B00
        public static void OnDestroy()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(DiscordRichPresence.RunStarted);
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
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(DiscordRichPresence.UpdateInGame);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(DiscordRichPresence.OnLevelUp);
            Delegate delegate3 = Delegate.Remove(action11, action12);
            if (delegate3 != null)
            {
                Action<int> action13 = delegate3 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate3 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            Action action8 = MainMenu.A_MenuOpened;
            Action action9 = new Action(DiscordRichPresence.UpdateMainMenu);
            Delegate delegate4 = Delegate.Remove(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action10;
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
        }
        // RVA: 0x4A8F60 VA: 0x1804A8F60
        public static void RunStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            if (!SteamManager.initialized)
            {
                return;
            }
            uint num1 = SteamUtils.GetServerRealTime();
            RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
            DiscordRichPresence.startTime = unchecked((long)(uint)(num1));
            DiscordRichPresence.UpdateInGame(); return;
        }
        // RVA: 0x4A8F00 VA: 0x1804A8F00
        public static void OnLevelUp(int level)
        {
            RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
            DiscordRichPresence.queuedUpdate = true;
        }
        // RVA: 0x4A9940 VA: 0x1804A9940
        public static void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DiscordManager).TypeHandle);
            DiscordManager discordManager1 = DiscordManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (discordManager1 == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
            if (!DiscordRichPresence.queuedUpdate)
            {
                return;
            }
            DiscordRichPresence.queuedUpdate = false;
            DiscordRichPresence.UpdateInGame(); return;
        }
        // RVA: 0x4A9250 VA: 0x1804A9250
        public static void UpdateInGame() { }
        // RVA: 0x4A9040 VA: 0x1804A9040
        public static void TryUpdateCharacter(ECharacter character)
        {
            Type type1 = typeof(ECharacter);
            string text1 = (character).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(DiscordRichPresence).TypeHandle);
            if (text1 == DiscordRichPresence.activity.Assets.SmallText)
            {
                return;
            }
            type1 = typeof(ECharacter);
            string text2 = (character).ToString();
            if (text2 != null)
            {
                string text3 = text2.ToLower();
                DiscordRichPresence.activity.Assets.SmallImage = text3;
                string text4 = SteamRichPresenceManager.GetCharacter();
                DiscordRichPresence.activity.Assets.SmallText = text4;
                RuntimeHelpers.RunClassConstructor(typeof(DiscordManager).TypeHandle);
                if (DiscordManager.Instance == null)
                {
                    DiscordManager discordManager1 = DiscordManager.Instance;
                }
                else
                {
                    Activity activity1 = DiscordRichPresence.activity;
                    var obj11 = activity1.Name;
                    var obj12 = activity1.Details;
                    var obj13 = activity1.Timestamps.End;
                    var obj14 = activity1.Assets.LargeText;
                    var obj15 = activity1.Assets.SmallText;
                    ActivitySecrets activitySecrets1 = activity1.Secrets;
                    var obj17 = activity1.Party.Size;
                    string text5 = activitySecrets1.Spectate;
                    ActivityType activityType1 = DiscordRichPresence.activity.Type;
                    long num2 = DiscordRichPresence.activity.ApplicationId;
                    int num3 = DiscordRichPresence.activity.Party.Size.CurrentSize;
                    int num4 = DiscordRichPresence.activity.Party.Size.MaxSize;
                    string text6 = DiscordRichPresence.activity.Secrets.Match;
                    string text7 = DiscordRichPresence.activity.Secrets.Join;
                    Activity activity2 = DiscordRichPresence.activity;
                    string text8 = activity2.Name;
                    string text9 = activity2.Details;
                    long num5 = activity2.Timestamps.End;
                    string text10 = activity2.Assets.LargeText;
                    string text11 = activity2.Assets.SmallText;
                    PartySize partySize1 = activity2.Party.Size;
                    ActivitySecrets activitySecrets2 = activity2.Secrets;
                    string text12 = activitySecrets2.Spectate;
                    DiscordManager.Instance.UpdateActivity(activity1);
                    long num6 = DiscordRichPresence.activity.Timestamps.End;
                    string text13 = DiscordRichPresence.activity.Details;
                    string text14 = DiscordRichPresence.activity.Name;
                    string text15 = DiscordRichPresence.activity.Secrets.Spectate;
                    string text16 = DiscordRichPresence.activity.Assets.SmallText;
                    string text17 = DiscordRichPresence.activity.Assets.LargeText;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A9750 VA: 0x1804A9750
        public static void UpdateMainMenu() { }
        // RVA: 0x4A9A30 VA: 0x1804A9A30
        static DiscordRichPresence() { }
    }
}
