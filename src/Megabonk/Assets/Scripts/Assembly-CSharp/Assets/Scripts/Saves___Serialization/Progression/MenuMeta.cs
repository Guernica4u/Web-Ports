using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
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
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Utility;
using Assets.Scripts._Data.ShopItems;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5490

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    [Serializable]
    public partial class MenuMeta
    {
        public EMap lastSelectedMap; // 0x10
        public Dictionary<EMap, MapProgress> mapsProgress; // 0x18
        [global::System.NonSerialized] public int numRunsForUnlocks; // 0x20
        [global::System.NonSerialized] public int numRunsForLeaderboards; // 0x24
        [global::System.NonSerialized] public int numRunsForQuests; // 0x28
        [global::System.NonSerialized] public int numRunsForQuickQuests; // 0x2c
        [global::System.NonSerialized] public int numRunsForShop; // 0x30
        public bool hasVisitedUnlocks; // 0x34
        public bool hasVisitedQuests; // 0x35
        public bool hasVisitedShop; // 0x36
        // RVA: 0x403310 VA: 0x180403310
        public bool HasMenuUnlocks()
        {
            Type type1 = typeof(EMyStat);
            string text1 = (EMyStat.runs).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            float real1 = MyStats.GetStat(text1);
            return (real1 >= (float)(this.numRunsForUnlocks)) == true;
        }
        // RVA: 0x4031D0 VA: 0x1804031D0
        public bool HasMenuQuests()
        {
            Type type1 = typeof(EMyStat);
            string text1 = (EMyStat.runs).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            float real1 = MyStats.GetStat(text1);
            return (real1 >= (float)(this.numRunsForQuests)) == true;
        }
        // RVA: 0x403270 VA: 0x180403270
        public bool HasMenuShop()
        {
            Type type1 = typeof(EMyStat);
            string text1 = (EMyStat.runs).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            float real1 = MyStats.GetStat(text1);
            return (real1 >= (float)(this.numRunsForShop)) == true;
        }
        // RVA: 0x4033B0 VA: 0x1804033B0
        public bool HasQuickQuests()
        {
            Type type1 = typeof(EMyStat);
            string text1 = (EMyStat.runs).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            float real1 = MyStats.GetStat(text1);
            return (real1 >= (float)(this.numRunsForQuickQuests)) == true;
        }
        // RVA: 0x403090 VA: 0x180403090
        public bool HasLeaderboards()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.config == null)
                {
                    var obj2 = saveManager1.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 != null)
                    {
                        if (saveManager1.config.cfGameSettings.hide_leaderboards == 1)
                        {
                            return false;
                        }
                        Type type1 = typeof(EMyStat);
                        string text1 = (EMyStat.runs).ToString();
                        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                        float real1 = MyStats.GetStat(text1);
                        return (real1 >= (float)(this.numRunsForLeaderboards)) == true;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x403030 VA: 0x180403030
        public MapProgress GetMapProgress(EMap map)
        {
            this.VerifyMap(map);
            if (this.mapsProgress == null)
            {
                throw new NullReferenceException();
            }
            return this.mapsProgress[map];
        }
        // RVA: 0x403660 VA: 0x180403660
        public void VerifyMap(EMap map)
        {
            if (this.mapsProgress == null)
            {
                Dictionary<EMap, MapProgress> dictionary21 = this.mapsProgress;
            }
            else
            {
                if (this.mapsProgress.ContainsKey(map))
                {
                    return;
                }
                Dictionary<EMap, MapProgress> dictionary22 = this.mapsProgress;
                MapProgress mapProgress1 = new MapProgress();
                if (dictionary22 != null)
                {
                    dictionary22.Add(map, mapProgress1);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4035E0 VA: 0x1804035E0
        public void SetTier(EMap map, int tier) { this.VerifyMap(map); this.mapsProgress[map].lastSelectTier = tier; }
        // RVA: 0x403510 VA: 0x180403510
        public void SetTierCompletion(EMap map, int tier)
        {
            this.VerifyMap(map);
            if (!this.mapsProgress[map].completedTiers.Contains(tier)) this.mapsProgress[map].CompleteTier(tier);
        }
        // RVA: 0x402FC0 VA: 0x180402FC0
        public int GetLastSelectedTier(EMap map) { this.VerifyMap(map); return this.mapsProgress[map].lastSelectTier; }
        // RVA: 0x403450 VA: 0x180403450
        public bool IsTierCompleted(EMap map, int tier)
        {
            this.VerifyMap(map);
            return this.mapsProgress[map].completedTiers.Contains(tier);
        }
        // RVA: 0x402E40 VA: 0x180402E40
        public int GetHighestCompletedTier(EMap map)
        {
            this.VerifyMap(map);
            int best = -1;
            foreach (int tier in this.mapsProgress[map].completedTiers) if (tier > best) best = tier;
            return best;
        }
        // RVA: 0x403710 VA: 0x180403710
        public MenuMeta() : base()
        {
            this.lastSelectedMap = EMap.Forest;
            Dictionary<EMap, MapProgress> dictionary21 = new Dictionary<EMap, MapProgress>();
            this.mapsProgress = dictionary21;
            this.numRunsForUnlocks = 1;
            this.numRunsForLeaderboards = 2;
            this.numRunsForQuests = 4;
            this.numRunsForQuickQuests = 5;
            this.numRunsForShop = 6;
        }
    }
}
