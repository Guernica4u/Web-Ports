// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5458

using Steamworks;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Steam
{

    public partial class LeaderboardEntry
    {
        public LeaderboardEntry_t leaderboardEntry; // 0x10
        public int[] details; // 0x30
        // RVA: 0x3E1050 VA: 0x1803E1050
        public LeaderboardEntry(LeaderboardEntry_t leaderboardEntry, int[] details) : base()
        {
            this.details = details;
            this.leaderboardEntry = leaderboardEntry;
        }
        // RVA: 0x3E0FA0 VA: 0x1803E0FA0
        public ECharacter GetCharacter()
        {
            int[] intArray1 = this.details;
            RuntimeHelpers.RunClassConstructor(typeof(Leaderboards).TypeHandle);
            if (!(Leaderboards.IsLegitCharacter(intArray1)))
            {
                return 0;
            }
            if (intArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(intArray1.Length)) <= 1)
            {
                throw new IndexOutOfRangeException();
            }
            int num1 = intArray1[0x1];
            return unchecked((ECharacter)(num1));
        }
    }
}
