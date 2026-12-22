using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;

// The Steam leaderboard UI exists in the browser build, but Steamworks does not: the SteamManager
// platform shim never sets initialized, so the manager stays offline and the menu shows no numbers.
public static partial class SteamLeaderboardsManagerNew
{
    // Recovered from the native body (RVA 0x5288D0): register the banned-players board, then every
    // board name (global and friends) in leaderboardNames, and hook the ready/update callbacks.
    public static void Init()
    {
        if (!SteamManager.initialized) return;
        initialized = true;
        lbNameToLeaderboard[leaderboardBannedPlayers.lbName] = leaderboardBannedPlayers;
        FindLeaderboard(leaderboardBannedPlayers.lbName);
        foreach (SteamLeaderboardNew leaderboard in leaderboardNames)
        {
            lbNameToLeaderboard[leaderboard.lbName] = leaderboard;
            lbNameToLeaderboard[leaderboard.lbNameFriends] = leaderboard;
            FindLeaderboard(leaderboard.lbName);
            FindLeaderboard(leaderboard.lbNameFriends);
        }
        SteamLeaderboardNew.A_LeaderboardReady += OnLeaderboardReady;
        SteamManager.A_UpdateComponents += Update;
    }
}
