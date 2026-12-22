// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5371

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Inventory__Items__Pickups
{

    public partial class XpUtility
    {
        public static float eliteEnemyXpMultiplier; // static @0x0
        public static int baseXp; // static @0x4
        public static float increaseRate; // static @0x8
        public static float exponent; // static @0xc
        public const int maxLevel = 9999;
        public static int[] xpForLevelsTable; // static @0x10
        // RVA: 0x3D3920 VA: 0x1803D3920
        public static void Init()
        {
            int[] intArray1 = new int[10000];
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            XpUtility.xpForLevelsTable = intArray1;
            int num1 = 1;
            float real1 = 0f;
            float real5 = 7.0f;
            do
            {
                float real2 = Mathf.Pow((float)(num1), XpUtility.exponent);
                float real3 = (float)(XpUtility.baseXp);
                float real4 = num1 != 1 ? real2 * XpUtility.increaseRate * (float)(XpUtility.baseXp) + (float)(XpUtility.baseXp) : real5;
                int[] intArray2 = XpUtility.xpForLevelsTable;
                int num2 = Mathf.RoundToInt(real1 + real4);
                if (intArray2 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(intArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                intArray2[num1] = num2;
                if (!(num1 + 1 <= 9999))
                {
                    break;
                }
                num1 += 1;
                real1 = real1 + real4;
            }
            while (true);
            return;
            L_1803d3a99:
            throw new NullReferenceException();
            L_1803d3a9f:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3D3BA0 VA: 0x1803D3BA0
        public static int XpToLevel(int xp)
        {
            int num1 = 1;
            while (true)
            {
                RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                int[] intArray1 = XpUtility.xpForLevelsTable;
                if (intArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(XpUtility.xpForLevelsTable.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (xp < XpUtility.xpForLevelsTable[num1])
                {
                    return (num1 - 0x1);
                }
                if (!(num1 + 1 <= 9999))
                {
                    break;
                }
                num1 += 1;
            }
            return 9999;
            L_1803d3c32:
            throw new NullReferenceException();
            L_1803d3c38:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3D3CB0 VA: 0x1803D3CB0
        public static int XpToNextLevel(int currentXp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(currentXp);
            int num2 = XpUtility.LevelToXp((num1 + 0x1));
            int num3 = XpUtility.LevelToXp(num1);
            int num4 = XpUtility.XpToLevel(currentXp);
            int num5 = XpUtility.LevelToXp(num4);
            return num5 + (num2 - num3 - currentXp);
        }
        // RVA: 0x3D3B40 VA: 0x1803D3B40
        public static int XpOnCurrentLevel(int currentXp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(currentXp);
            int num2 = XpUtility.LevelToXp(num1);
            return currentXp - num2;
        }
        // RVA: 0x3D3C40 VA: 0x1803D3C40
        public static int XpToNextLevelTotal(int currentXp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(currentXp);
            int num2 = XpUtility.LevelToXp((num1 + 0x1));
            int num3 = XpUtility.LevelToXp(num1);
            return num2 - num3;
        }
        // RVA: 0x3D3810 VA: 0x1803D3810
        public static float CurrentLevelProgress(int currentXp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(currentXp);
            int num2 = XpUtility.LevelToXp(num1);
            int num3 = XpUtility.XpToLevel(currentXp);
            int num4 = XpUtility.LevelToXp((num3 + 0x1));
            int num5 = XpUtility.LevelToXp(num3);
            return (float)(currentXp - num2) / (float)(num4 - num5);
        }
        // RVA: 0x3D3AB0 VA: 0x1803D3AB0
        public static int LevelToXp(int lvl)
        {
            if (unchecked((int)(unchecked((long)(int)(lvl)))) < 0)
            {
                return 0;
            }
            if (unchecked((int)(unchecked((long)(int)(lvl)))) > 9999)
            {
                return 9999;
            }
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int[] intArray1 = XpUtility.xpForLevelsTable;
            if (intArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(lvl)))))) >= unchecked((uint)(XpUtility.xpForLevelsTable.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            int num1 = intArray1[unchecked((long)(int)(lvl))];
            return num1;
        }
        // RVA: 0x3D3DA0 VA: 0x1803D3DA0
        public static int XpTotalCurrentLevel(int xp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(xp);
            return XpUtility.LevelToXp(num1); /* tail */
        }
        // RVA: 0x3D3DF0 VA: 0x1803D3DF0
        public static int XpTotalNextLevel(int xp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num1 = XpUtility.XpToLevel(xp);
            return XpUtility.LevelToXp((num1 + 0x1)); /* tail */
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public XpUtility() : base()
        {
        }
        // RVA: 0x3D3E50 VA: 0x1803D3E50
        static XpUtility()
        {
            XpUtility.eliteEnemyXpMultiplier = 10.0f;
            XpUtility.baseXp = 5;
            XpUtility.increaseRate = 1.065f;
            XpUtility.exponent = 1.065f;
        }
    }
}
