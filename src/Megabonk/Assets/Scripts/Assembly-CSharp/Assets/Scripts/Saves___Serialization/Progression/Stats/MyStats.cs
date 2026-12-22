using System.Collections;
using System.IO;
using Newtonsoft.Json;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5496

using Assets.Scripts.Utility;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    public static partial class MyStats
    {
        public static bool hasUnsavedChanges; // static @0x0
        public static Action<string, MyStat> A_StatUpdated; // static @0x8
        public static float nextSaveTimeReady; // static @0x10
        public static float saveCooldown; // static @0x14
        // RVA: 0x4084D0 VA: 0x1804084D0
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            if (SaveManager.loaded)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                MyStats.hasUnsavedChanges = false;
            }
            Action action1 = SaveManager.A_SavesLoaded;
            Action action2 = new Action(MyStats.OnProgressionLoaded);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SaveManager.A_SavesLoaded = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SaveManager.A_SavesLoaded = null;
            }
            Action action4 = SaveManager.A_ProgressionSaved;
            Action action5 = new Action(MyStats.OnProgressionSaved);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                SaveManager.A_ProgressionSaved = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SaveManager.A_ProgressionSaved = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action<bool> action11 = MyTime.A_Pause;
            Action<bool> action12 = new Action<bool>(MyStats.OnPause);
            Delegate delegate3 = Delegate.Combine(action11, action12);
            if (delegate3 != null)
            {
                Action<bool> action13 = delegate3 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Pause = action13;
                Action<bool> action14 = delegate3 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Pause = null;
            }
        }
        // RVA: 0x407F70 VA: 0x180407F70
        public static void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            Action action1 = SaveManager.A_SavesLoaded;
            Action action2 = new Action(MyStats.OnProgressionLoaded);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SaveManager.A_SavesLoaded = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SaveManager.A_SavesLoaded = null;
            }
            Action action4 = SaveManager.A_ProgressionSaved;
            Action action5 = new Action(MyStats.OnProgressionSaved);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                SaveManager.A_ProgressionSaved = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SaveManager.A_ProgressionSaved = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action<bool> action11 = MyTime.A_Pause;
            Action<bool> action12 = new Action<bool>(MyStats.OnPause);
            Delegate delegate3 = Delegate.Remove(action11, action12);
            if (delegate3 != null)
            {
                Action<bool> action13 = delegate3 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Pause = action13;
                Action<bool> action14 = delegate3 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Pause = null;
            }
        }
        // RVA: 0x407EE0 VA: 0x180407EE0
        public static void AddValue(EMyStat statName, float value)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            string text1 = TrackStats.GetStatString(statName);
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.AddValue(text1, value); return;
        }
        // RVA: 0x407C10 VA: 0x180407C10
        public static void AddValue(string statName, float value)
        {
            var stats = SaveManager.__field_Instance.stats.stats;
            if (!stats.TryGetValue(statName, out MyStat stat)) { stat = new MyStat(statName, 0f); stats.Add(statName, stat); }
            if (stat.value > stat.value + value) throw new Exception(string.Format("Stats should only increment: tried to set '{0}' to {1}, but current is {2}", statName, stat.value + value, stat.value));
            stat.value += value;
            MyStats.hasUnsavedChanges = true;
            MyStats.A_StatUpdated?.Invoke(statName, stat);
        }
        // RVA: 0x408DC0 VA: 0x180408DC0
        public static void SetValueInternal(string statName, MyStat stat, float value)
        {
            if (stat.value > value) throw new Exception(string.Format("Stats should only increment: tried to set '{0}' to {1}, but current is {2}", statName, value, stat.value));
            stat.value = value;
            MyStats.hasUnsavedChanges = true;
            MyStats.A_StatUpdated?.Invoke(statName, stat);
        }
        // RVA: 0x408A70 VA: 0x180408A70
        public static void SetValueForce(string statName, float value)
        {
            if (!SaveManager.__field_Instance.stats.stats.ContainsKey(statName))
                SaveManager.__field_Instance.stats.stats.Add(statName, new global::Assets.Scripts.Saves___Serialization.Progression.Stats.MyStat(statName, 0f));
            global::Assets.Scripts.Saves___Serialization.Progression.Stats.MyStat stat = SaveManager.__field_Instance.stats.stats[statName];
            stat.value = value;
            MyStats.hasUnsavedChanges = true;
            if (MyStats.A_StatUpdated == null) return;
            MyStats.A_StatUpdated(statName, SaveManager.__field_Instance.stats.stats[statName]);
        }
        // RVA: 0x408410 VA: 0x180408410
        public static bool HasStat(string statName)
        {
            return SaveManager.__field_Instance.stats.stats.ContainsKey(statName);
        }
        // RVA: 0x4082A0 VA: 0x1804082A0
        public static float GetStat(string statName)
        {
            if (!SaveManager.__field_Instance.stats.stats.ContainsKey(statName)) return 0f;
            return SaveManager.__field_Instance.stats.stats[statName].value;
        }
        // RVA: 0x4089D0 VA: 0x1804089D0
        public static void OnProgressionLoaded()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.hasUnsavedChanges = false;
        }
        // RVA: 0x408A20 VA: 0x180408A20
        public static void OnProgressionSaved()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.hasUnsavedChanges = false;
        }
        // RVA: 0x408890 VA: 0x180408890
        public static void OnPause(bool paused)
        {
            float real1 = Time.time;
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            float real2 = MyStats.nextSaveTimeReady;
            if ((real2 > real1) == true)
            {
                MyStats.hasUnsavedChanges = true;
                return;
            }
            if (!(paused))
            {
                return;
            }
            if (!MyStats.hasUnsavedChanges)
            {
                return;
            }
            float real3 = Time.time;
            MyStats.nextSaveTimeReady = real3 + MyStats.saveCooldown;
            float real4 = real3 + MyStats.saveCooldown;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = (SaveManager)SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            saveManager1.SaveStats(); return;
        }
        // RVA: 0x408F20 VA: 0x180408F20
        public static void SynToSteamStats()
        {
        }
        // RVA: 0x409140 VA: 0x180409140
        static MyStats()
        {
            MyStats.saveCooldown = 5.0f;
        }
    }
}
