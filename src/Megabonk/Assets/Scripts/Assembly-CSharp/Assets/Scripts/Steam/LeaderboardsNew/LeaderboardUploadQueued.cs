// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5465

namespace Assets.Scripts.Steam.LeaderboardsNew
{

    public partial class LeaderboardUploadQueued
    {
        public string name; // 0x10
        public int score; // 0x18
        public int[] details; // 0x20
        public bool isFriends; // 0x28
        // RVA: 0x3E10A0 VA: 0x1803E10A0
        public LeaderboardUploadQueued(string name, int score, int[] details, bool isFriends) : base()
        {
            this.name = name;
            this.score = score;
            this.details = details;
            this.isFriends = isFriends;
        }
    }
}
