using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5189

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ExplorerUtility : MonoBehaviour
{
    // RVA: 0x3840D0 VA: 0x1803840D0
    public static void OpenInFileExplorer(string filePath) { }
    // RVA: 0x383DC0 VA: 0x180383DC0
    public static string NormalizeFilePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return filePath;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
        if (filePath != null)
        {
            string text1 = filePath.Replace('\u002f', unchecked((char)(unchecked((ushort)(Path.DirectorySeparatorChar)))));
            if (text1 != null)
            {
                return text1.Replace('\u005c', unchecked((char)(unchecked((ushort)(Path.DirectorySeparatorChar))))); /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x383E70 VA: 0x180383E70
    public static void OpenFileInExplorerNew(string filePath) { }
    // RVA: 0x383DB0 VA: 0x180383DB0
    public static bool IsWindows()
    {
        return true;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0
    public static bool IsOSX()
    {
        return false;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0
    public static bool IsLinux()
    {
        return false;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ExplorerUtility() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static ExplorerUtility.__c __9; // static @0x0
        public static EventHandler __9__2_0; // static @0x8
        // RVA: 0x393750 VA: 0x180393750
        static __c()
        {
            ExplorerUtility.__c obj1 = new ExplorerUtility.__c();
            ExplorerUtility.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x393560 VA: 0x180393560
        public void _OpenFileInExplorerNew_b__2_0(object sender, EventArgs args)
        {
            UnityEngine.Debug.Log("Explorer closed");
        }
    }
}
