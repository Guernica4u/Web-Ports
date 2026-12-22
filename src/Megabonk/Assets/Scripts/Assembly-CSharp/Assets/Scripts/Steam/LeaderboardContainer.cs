// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5457

using Steamworks;
using System.Collections.Generic;

namespace Assets.Scripts.Steam
{

    public partial class LeaderboardContainer
    {
        public int numEntries; // 0x10
        public SteamLeaderboard_t leaderboardHandle; // 0x18
        public List<LeaderboardEntry> globalEntries; // 0x20
        public LeaderboardEntry localEntry; // 0x28
        // RVA: 0x3E0F70 VA: 0x1803E0F70
        public LeaderboardContainer(SteamLeaderboard_t handle) : base()
        {
            this.leaderboardHandle = handle;
        }
    }
}
