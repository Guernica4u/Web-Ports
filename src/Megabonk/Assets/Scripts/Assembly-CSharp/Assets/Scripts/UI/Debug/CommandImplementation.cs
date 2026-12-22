using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5449

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.UI.Debug
{

    public partial class CommandImplementation
    {
        public static int helpAttempts; // static @0x0
        // RVA: 0x3D8A20 VA: 0x1803D8A20
        public static void GetSeed()
        {
            DebugConsole debugConsole1 = DebugConsole.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
            string text1 = RsgController.seed.ToString();
            string text2 = string.Concat(text1, " (Copied to clipboard)");
            if (debugConsole1 == null)
            {
                throw new NullReferenceException();
            }
            debugConsole1.AppendMessage(text2);
            string text3 = RsgController.seed.ToString();
            RuntimeHelpers.RunClassConstructor(typeof(GUIUtility).TypeHandle);
            GUIUtility.systemCopyBuffer = text3; return;
        }
        // RVA: 0x3D8F00 VA: 0x1803D8F00
        public static void SetSeedCrypt(int seed)
        {
            int num1 = seed;
            RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
            RsgController.customSeed = seed;
            DebugConsole debugConsole1 = DebugConsole.Instance;
            string text1 = num1.ToString();
            string text2 = string.Concat("Set crypt seed to: ", text1);
            if (debugConsole1 != null)
            {
                debugConsole1.AppendMessage(text2);
                if (seed == 0)
                {
                    return;
                }
                DebugConsole debugConsole2 = DebugConsole.Instance;
                if (debugConsole2 != null)
                {
                    string text3 = "NOTE: CANNOT unlock ghost skins, crypt challenges, Pot Item or Snek Item if using this. To return to random seeds, use 'set_seed_crypt 0'";
                    debugConsole2.AppendMessage(text3);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D8E20 VA: 0x1803D8E20
        public static void SetResetTime(float time)
        {
            float real1 = (0.2f > time) == true ? 0.2f : (time > 1.0f) == true ? 1.0f : time;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.config == null)
                {
                    var obj6 = saveManager1.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 != null)
                    {
                        cfGameSettings1.quick_reset_time = real1;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D8B10 VA: 0x1803D8B10
        public static void Help() { }         // RVA: 0x34A570 VA: 0x18034A570
        public CommandImplementation() : base()
        {
        }
    }
}
