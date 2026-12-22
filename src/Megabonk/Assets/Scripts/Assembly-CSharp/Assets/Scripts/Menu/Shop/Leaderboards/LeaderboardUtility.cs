using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5417

using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Menu.Shop.Leaderboards
{

    public static partial class LeaderboardUtility
    {
        // RVA: 0x3E1610 VA: 0x1803E1610
        public static List<LeaderboardEntry> GetEntriesKills(bool isGlobal, bool isWeekly, int numToShow) => new List<LeaderboardEntry>();
        // RVA: 0x3E10F0 VA: 0x1803E10F0
        public static List<LeaderboardEntry> GetEntriesKills(List<LeaderboardEntry> globalEntries, List<LeaderboardEntry> friendsEntries, int numToShow) => new List<LeaderboardEntry>();
        // RVA: 0x3E1890 VA: 0x1803E1890
        public static List<LeaderboardEntry> GetFriendsEntries(SteamLeaderboardNew leaderboard, int numToShow)
        {
            List<LeaderboardEntry> list11 = new List<LeaderboardEntry>();
            if (leaderboard != null)
            {
                if (numToShow <= 0)
                {
                    return list11;
                }
                List<LeaderboardEntry> list12 = leaderboard.friendsEntries;
                int num1 = 0;
                do
                {
                    RuntimeHelpers.RunClassConstructor(typeof(LeaderboardUtility.__c).TypeHandle);
                    Comparison<LeaderboardEntry> comparison11 = LeaderboardUtility.__c.__9__2_0;
                    Comparison<LeaderboardEntry> obj10;
                    if (comparison11 != null)
                    {
                        obj10 = comparison11;
                    }
                    else
                    {
                        LeaderboardUtility.__c obj11 = LeaderboardUtility.__c.__9;
                        Comparison<LeaderboardEntry> comparison12 = new Comparison<LeaderboardEntry>(obj11._GetFriendsEntries_b__2_0);
                        LeaderboardUtility.__c.__9__2_0 = comparison12;
                        obj10 = comparison12;
                    }
                    if (list12 == null)
                    {
                        break;
                    }
                    list12.Sort(obj10);
                    if (num1 >= global::WebPort.Raw.L(list12)._size)
                    {
                        return list11;
                    }
                    LeaderboardEntry leaderboardEntry1 = list12[num1];
                    if (list11 == null)
                    {
                        break;
                    }
                    object obj14 = (global::WebPort.Raw.Add(list11, leaderboardEntry1));
                    if (!(num1 + 1 < numToShow))
                    {
                        return list11;
                    }
                    num1 += 1;
                }
                while (true);
            }
            throw new NullReferenceException();
        }

        [Serializable]
        public sealed partial class __c
        {
            public static LeaderboardUtility.__c __9; // static @0x0
            public static Func<LeaderboardEntry, CSteamID> __9__1_0; // static @0x8
            public static Func<LeaderboardEntry, int> __9__1_3; // static @0x10
            public static Func<IGrouping<CSteamID, LeaderboardEntry>, LeaderboardEntry> __9__1_1; // static @0x18
            public static Comparison<LeaderboardEntry> __9__1_2; // static @0x20
            public static Comparison<LeaderboardEntry> __9__2_0; // static @0x28
            // RVA: 0x3F3930 VA: 0x1803F3930
            static __c()
            {
                LeaderboardUtility.__c obj1 = new LeaderboardUtility.__c();
                LeaderboardUtility.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x3F3790 VA: 0x1803F3790
            public CSteamID _GetEntriesKills_b__1_0(LeaderboardEntry e)
            {
                if (e == null)
                {
                    throw new NullReferenceException();
                }
                return e.leaderboardEntry.m_steamIDUser;
            }
            // RVA: 0x3F37B0 VA: 0x1803F37B0
            public LeaderboardEntry _GetEntriesKills_b__1_1(IGrouping<CSteamID, LeaderboardEntry> g)
            {
                Func<LeaderboardEntry, int> func22;
                RuntimeHelpers.RunClassConstructor(typeof(LeaderboardUtility.__c).TypeHandle);
                Func<LeaderboardEntry, int> func21 = LeaderboardUtility.__c.__9__1_3;
                if (func21 != null)
                {
                    func22 = func21;
                }
                else
                {
                    LeaderboardUtility.__c obj7 = LeaderboardUtility.__c.__9;
                    Func<LeaderboardEntry, int> func23 = new Func<LeaderboardEntry, int>(obj7._GetEntriesKills_b__1_3);
                    LeaderboardUtility.__c.__9__1_3 = func23;
                    func22 = func23;
                }
                IOrderedEnumerable<LeaderboardEntry> orderedEnumerable11 = Enumerable.OrderByDescending<LeaderboardEntry, int>(g, func22);
                return Enumerable.First<LeaderboardEntry>(orderedEnumerable11);
            }
            // RVA: 0x3F3910 VA: 0x1803F3910
            public int _GetEntriesKills_b__1_3(LeaderboardEntry e)
            {
                if (e == null)
                {
                    throw new NullReferenceException();
                }
                return e.leaderboardEntry.m_nScore;
            }
            // RVA: 0x3F38E0 VA: 0x1803F38E0
            public int _GetEntriesKills_b__1_2(LeaderboardEntry a, LeaderboardEntry b)
            {
                return b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore);
            }
            // RVA: 0x3F38E0 VA: 0x1803F38E0
            public int _GetFriendsEntries_b__2_0(LeaderboardEntry a, LeaderboardEntry b)
            {
                return b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore);
            }
        }
    }
}
