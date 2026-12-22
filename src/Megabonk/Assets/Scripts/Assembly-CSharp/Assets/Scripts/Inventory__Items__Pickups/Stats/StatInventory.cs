using System.Collections;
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
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5580

using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class StatInventory
    {
        public Dictionary<EStat, List<StatModifier>> permanentChanges; // 0x10
        public Dictionary<EStat, List<TemporaryStat>> temporaryChanges; // 0x18
        public Dictionary<string, StatModifier> movingStats; // 0x20
        public static Action<EStat> A_StatsChanged; // static @0x0
        [global::System.NonSerialized] public HashSet<EStat> refreshStats; // 0x28
        // RVA: 0x44CA80 VA: 0x18044CA80
        public void ChangeStat(StatModifier stat, bool permanent, float timeout, bool addToShrineLog)
        {
            if (permanent)
            {
                if (!this.permanentChanges.ContainsKey(stat.stat)) this.permanentChanges.Add(stat.stat, new List<StatModifier>());
                this.permanentChanges[stat.stat].Add(stat);
                if (addToShrineLog && UiManager.Instance != null) UiManager.Instance.shrineLogs.AddLog(stat, true);
            }
            else
            {
                if (!this.temporaryChanges.ContainsKey(stat.stat)) this.temporaryChanges.Add(stat.stat, new List<TemporaryStat>());
                var t = (TemporaryStat)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(TemporaryStat));
                t.modifier = stat;
                t.expirationTime = MyTime.time + timeout;
                this.temporaryChanges[stat.stat].Add(t);
            }
            this.refreshStats.Add(stat.stat);
        }
        // RVA: 0x44C9F0 VA: 0x18044C9F0
        public void ChangeMovingStat(string name, StatModifier statModifier)
        {
            object obj5;
            if (this.movingStats == null)
            {
                obj5 = this.movingStats;
            }
            else
            {
                this.movingStats[name] = statModifier;
                if (statModifier != null)
                {
                    if (this.refreshStats == null)
                    {
                        obj5 = this.refreshStats;
                    }
                    else
                    {
                        this.refreshStats.Add(statModifier.stat); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x44CE50 VA: 0x18044CE50
        public void RemoveMovingStat(string name)
        {
            object obj5;
            if (this.movingStats == null)
            {
                obj5 = this.movingStats;
            }
            else
            {
                if (!(this.movingStats.ContainsKey(name)))
                {
                    return;
                }
                if (this.movingStats == null)
                {
                    obj5 = this.movingStats;
                }
                else
                {
                    StatModifier statModifier1 = this.movingStats[name];
                    if (statModifier1 != null)
                    {
                        if (this.movingStats == null)
                        {
                            obj5 = this.movingStats;
                        }
                        else
                        {
                            EStat eStat1 = statModifier1.stat;
                            bool flag2 = this.movingStats.Remove(name);
                            if (this.refreshStats == null)
                            {
                                obj5 = this.refreshStats;
                            }
                            else
                            {
                                var obj8 = (this.refreshStats.Add(eStat1));
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x44CF30 VA: 0x18044CF30
        public void Tick()
        {
            if (this.temporaryChanges.Count > 0)
            {
                var empty = new List<EStat>();
                foreach (var kv in this.temporaryChanges)
                {
                    for (int i = kv.Value.Count - 1; i >= 0; i--)
                        if (MyTime.time >= kv.Value[i].expirationTime) { kv.Value.RemoveAt(i); this.refreshStats.Add(kv.Key); }
                    if (kv.Value.Count <= 0) empty.Add(kv.Key);
                }
                foreach (EStat s in empty) this.temporaryChanges.Remove(s);
            }
            if (this.refreshStats.Count <= 0) return;
            HashSet<EStat> changed = this.refreshStats;
            this.refreshStats = new HashSet<EStat>(); // swapped first so a listener may change stats
            foreach (EStat s in changed) StatInventory.A_StatsChanged?.Invoke(s);
        }
        // RVA: 0x44D4C0 VA: 0x18044D4C0
        public StatInventory() : base()
        {
            Dictionary<EStat, List<StatModifier>> dictionary21 = new Dictionary<EStat, List<StatModifier>>();
            this.permanentChanges = dictionary21;
            Dictionary<EStat, List<TemporaryStat>> dictionary22 = new Dictionary<EStat, List<TemporaryStat>>();
            this.temporaryChanges = dictionary22;
            Dictionary<string, StatModifier> dictionary23 = new Dictionary<string, StatModifier>();
            this.movingStats = dictionary23;
            HashSet<EStat> hashSet11 = new HashSet<EStat>();
            this.refreshStats = hashSet11;
        }
    }
}
