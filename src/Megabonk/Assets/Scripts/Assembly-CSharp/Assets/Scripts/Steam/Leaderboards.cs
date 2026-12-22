using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5459

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Steam
{

    public partial class Leaderboards
    {
        public static int numMaxDeatils; // static @0x0
        // RVA: 0x3E2820 VA: 0x1803E2820
        public static void UploadScore(int score) { }
        // RVA: 0x3E2530 VA: 0x1803E2530
        public static int[] GetWeapons() => new int[0];
        // RVA: 0x3E2320 VA: 0x1803E2320
        public static int[] GetTomes() => new int[0];
        // RVA: 0x3E2200 VA: 0x1803E2200
        public static ECharacter GetCharacter(int[] details)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Leaderboards).TypeHandle);
            if (!(Leaderboards.IsLegitCharacter(details)))
            {
                return 0;
            }
            if (details == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(details.Length)) <= 1)
            {
                throw new IndexOutOfRangeException();
            }
            int num1 = details[0x1];
            return unchecked((ECharacter)(num1));
        }
        // RVA: 0x3E2750 VA: 0x1803E2750
        public static bool IsLegitCharacter(int[] details)
        {
            if (details != null)
            {
                if (unchecked((uint)(details.Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                int num1 = details[0x1];
                if (num1 >= 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(ECharacter).TypeHandle);
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    Array array1 = Enum.GetValues(type1);
                    if (array1 != null)
                    {
                        int num2 = (int)(array1.Length);
                        return num1 < num2;
                    }
                }
                else
                {
                    return false;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E1A90 VA: 0x1803E1A90
        public static bool CanShowScore(ulong steamid, int score, int[] leaderboardDetails, out string s)
        {
            ulong num1 = steamid;
            s = "";
            RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
            if (SteamLeaderboardsManagerNew.IsCheater(steamid))
            {
                return false;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Leaderboards).TypeHandle);
            if (!(Leaderboards.IsLegitCharacter(leaderboardDetails)))
            {
                return false;
            }
            int[] intArray1 = new int[8];
            Array.Copy(leaderboardDetails, 12, intArray1, 0, 8);
            int[] intArray2 = Leaderboards.GenerateScoreHashNew(score, steamid);
            if (!(Enumerable.SequenceEqual<int>(intArray1, intArray2)))
            {
                int[] intArray3 = Leaderboards.GenerateScoreHash(score);
                if (!(Enumerable.SequenceEqual<int>(intArray1, intArray3)))
                {
                    string text1 = num1.ToString();
                    string text2 = string.Concat("No acceptable hash for: ", text1);
                    return false;
                }
            }
            if (leaderboardDetails == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(leaderboardDetails.Length)) <= 2))
            {
                int num4 = leaderboardDetails[0x2];
                long num5 = unchecked((long)(int)(num4));
                if (unchecked((int)(num5)) <= 0)
                {
                    return false;
                }
                if (!(unchecked((uint)(leaderboardDetails.Length)) <= 7))
                {
                    if (!(unchecked((uint)(leaderboardDetails.Length)) <= 8))
                    {
                        if (!(unchecked((uint)(leaderboardDetails.Length)) <= 10))
                        {
                            if (!(unchecked((uint)(leaderboardDetails.Length)) <= 11))
                            {
                                float real3;
                                float real4;
                                int num6 = leaderboardDetails[0xa];
                                int num7 = leaderboardDetails[0xb];
                                int num8 = leaderboardDetails[0x8];
                                RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
                                float real1 = ((float)(num7) * 10.0f + (float)(num6)) * PlayerXp.maxXpMultiplier * 3.0f;
                                float real2 = ((float)(num7) * 10.0f + (float)(num6)) * PlayerXp.maxXpMultiplier * 3.0f;
                                int num9 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                                if (num8 > num9)
                                {
                                    real3 = (float)(num6);
                                    return false;
                                }
                                if (unchecked((uint)(leaderboardDetails.Length)) <= 9)
                                {
                                    real4 = (float)(num6);
                                }
                                else
                                {
                                    int num10 = leaderboardDetails[0x9];
                                    if (num10 != num6)
                                    {
                                        real3 = (float)(num6);
                                        return false;
                                    }
                                    if (num10 != score)
                                    {
                                        real3 = (float)(num6);
                                        return false;
                                    }
                                    if (unchecked((uint)(leaderboardDetails.Length)) <= 40)
                                    {
                                        real4 = (float)(num6);
                                    }
                                    else
                                    {
                                        if (leaderboardDetails[0x28] != 0)
                                        {
                                            real3 = (float)(num6);
                                            return false;
                                        }
                                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                                        long num11 = (long)(System.Math.Min(num5 * 500, 2147483647));
                                        int num12 = ((unchecked((int)(num11)) > 10000) ? unchecked((int)(num11)) : 10000);
                                        if (num6 > num12)
                                        {
                                            return false;
                                        }
                                        int num13 = unchecked((int)(((long)(int)(-2004318071) * (int)(unchecked((int)(num5)))) >> 32)) + unchecked((int)(num5)) >> 5;
                                        int num14 = ((num13 + unchecked((int)((uint)(unchecked((int)(((long)(int)(-2004318071) * (int)(unchecked((int)(num5)))) >> 32)) + unchecked((int)(num5)) >> 5) >> (int)(31))) > 1500) ? 1500 : num13 + unchecked((int)((uint)(unchecked((int)(((long)(int)(-2004318071) * (int)(unchecked((int)(num5)))) >> 32)) + unchecked((int)(num5)) >> 5) >> (int)(31))));
                                        if (!(unchecked((uint)(leaderboardDetails.Length)) <= 6))
                                        {
                                            if (leaderboardDetails[0x6] > (num14 + 0x1a4))
                                            {
                                                return false;
                                            }
                                            s = "All checks passed";
                                            return true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3E2270 VA: 0x1803E2270
        public static string GetSecretKey()
        {
            byte[] byteArray1 = new byte[16] { 146, 83, 32, 195, 186, 238, 46, 81, 165, 163, 48, 229, 105, 162, 228, 15 };
            if (byteArray1 != null)
            {
                int num1 = 0;
                while (!(num1 >= byteArray1.Length))
                {
                    if (unchecked((uint)(num1)) >= unchecked((uint)(byteArray1.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    byteArray1[unchecked((long)(int)(num1))] = unchecked((byte)(byteArray1[unchecked((long)(int)(num1))] ^ 85));
                    num1 += 1;
                }
                Encoding encoding1 = Encoding.UTF8;
                if (encoding1 != null)
                {
                    string text1 = encoding1.GetString(byteArray1);
                    return text1;
                }
            }
            throw new NullReferenceException();
            L_1803e2316:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3E2030 VA: 0x1803E2030
        public static int[] GenerateScoreHash(int score) => new int[0];
        // RVA: 0x3E1E10 VA: 0x1803E1E10
        public static int[] GenerateScoreHashNew(int score, ulong steamid) => new int[0];
        // RVA: 0x34A570 VA: 0x18034A570
        public Leaderboards() : base()
        {
        }
        // RVA: 0x3E3950 VA: 0x1803E3950
        static Leaderboards()
        {
            Leaderboards.numMaxDeatils = 64;
        }
    }
}
