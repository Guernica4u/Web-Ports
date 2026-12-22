using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
using UnityEngine;

// Coroutines whose callers start the compiler's state machine directly: it forwards to the hand-ported iterator method.
public partial class AchievementPopup
{
    public sealed partial class _ShowAchievements_d__14
    {
        private IEnumerator web;
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.ShowAchievements();
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
    }
}

public partial class QuestsCompletedUi
{
    public sealed partial class _AnimateQuests_d__6
    {
        private IEnumerator web;
        void IDisposable.Dispose() { }
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.AnimateQuests(this.achievements);
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
    }
}

public partial class StatsUi
{
    public sealed partial class _DelayedRebuild_d__10
    {
        private IEnumerator web;
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.DelayedRebuild();
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
    }
}

public partial class LanguageStartup
{
    public sealed partial class _SetLanguageCoroutine_d__3
    {
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state == 0)
            {
                this.__2__current = UnityEngine.Localization.Settings.LocalizationSettings.InitializationOperation;
                this.__1__state = 1;
                return true;
            }
            if (this.__1__state == 1) LanguageStartup.SetSystemLanguage();
            this.__1__state = -1;
            return false;
        }
    }
}

public partial class ConfigWarning
{
    public sealed partial class _ShowWarningCoroutine_d__12
    {
        private IEnumerator web;
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.ShowWarningCoroutine(this.e, this.filepath);
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
    }
}

// Steam, Discord, file explorer and overlay windows do not exist in a browser: these members do nothing.
public partial class SteamManager
{
    public virtual void Load()
    {
        if (Instance != null && Instance != this) { UnityEngine.Object.Destroy(this.gameObject); return; }
        Instance = this; // initialized stays false, which switches the other Steam code off
    }
}

public partial class DiscordManager { public void Update() { } }

public static partial class WindowManager { public static void OnGUI() { } }

public partial class ExplorerUtility
{
    public static void OpenInFileExplorer(string filePath) { }
    public static void OpenFileInExplorerNew(string filePath) { }
}

public static partial class SteamLeaderboardsManagerNew
{
    public static void CheckUploadQueue() { }
    public static void UploadLeaderboardScore(string leaderboardName, int score, int[] details, bool isFriendsLb) { }
    public static void OnLeaderboardReady(SteamLeaderboardNew leaderboard) { }
    public static void OnLeaderboardFindResult(LeaderboardFindResult_t param, bool bioFailure) { }
    public static void LeaderboardScoresDownloadedLocal(LeaderboardScoresDownloaded_t param, bool biofailure) { }
    public static void LeaderboardScoreUploaded(LeaderboardScoreUploaded_t param, bool biofailure) { }
}

public partial class LeaderboardUiNew
{
    // no online scores: an empty board instead of an endless loading spinner
    public void Refresh()
    {
        this.TryInit();
        foreach (LeaderboardEntryUi e in this.leaderboardEntries) e.Clear();
        this.buffering.SetActive(false);
    }
}

public partial class LeaderboardEntryUi
{
    public void Set(LeaderboardEntry entry, int rankIndex, ELeaderboardCategory category = (ELeaderboardCategory)0) { this.Clear(); }
    public void OnPlayerInformationArrived(ulong steamid) { }
    public void LoadAvatar() { }
}

namespace Assets.Scripts.Menu.Shop.Leaderboards
{
    public static partial class LeaderboardUtility
    {
        public static List<LeaderboardEntry> GetEntriesKills(bool isGlobal, bool isWeekly, int numToShow) => new List<LeaderboardEntry>();
        public static List<LeaderboardEntry> GetEntriesKills(List<LeaderboardEntry> globalEntries, List<LeaderboardEntry> friendsEntries, int numToShow) => new List<LeaderboardEntry>();
    }
}

namespace Assets.Scripts.Steam.LeaderboardsNew
{
    public partial class SteamLeaderboardNew
    {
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
        public bool IsReadyToDownloadEntries() => false;
        public void OnDownloadResultsGlobal(LeaderboardScoresDownloaded_t param) { }
        public void OnDownloadResultsFriends(LeaderboardScoresDownloaded_t param) { }
        public void OnDownloadResultsLocal(string lbNameDownloaded, LeaderboardScoresDownloaded_t param) { }
    }
    public static partial class Sus
    {
        // looks for desktop mod loaders on disk before a score upload; nothing is uploaded here
        public static bool CheckMods(out string reason) { reason = null; return false; }
    }
}

namespace Assets.Scripts.Steam
{
    public partial class Leaderboards
    {
        public static void UploadScore(int score) { }
        public static int[] GetWeapons() => new int[0];
        public static int[] GetTomes() => new int[0];
        public static int[] GenerateScoreHash(int score) => new int[0];
        public static int[] GenerateScoreHashNew(int score, ulong steamid) => new int[0];
    }
    public static partial class SteamAchievementsManager
    {
        public static void TryUnlockAchievement(string achievementKey) { }
        public static void CheckAchievements() { }
    }
    public static partial class SteamStatsManager
    {
        public static void OnStatUpdated(string arg1, MyStat arg2) { }
        public static void OnUserStatsReceived(UserStatsReceived_t param) { }
    }
    public static partial class SteamRichPresenceManager
    {
        public static void UpdateDisplayInGame() { }
        public static string GetCharacter() => "";
        public static string GetTime() => "";
    }
    public partial class SteamUtility
    {
        public static Texture2D LoadAvatar(ulong steamId, int quality = 0) => null;
    }
}

namespace Assets.Scripts.Stats___Achievements.Discord
{
    public static partial class DiscordRichPresence
    {
        static DiscordRichPresence() { }
        public static void UpdateInGame() { }
        public static void UpdateMainMenu() { }
    }
}
