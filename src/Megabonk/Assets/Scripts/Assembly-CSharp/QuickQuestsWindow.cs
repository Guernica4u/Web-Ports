using System.Collections;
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
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using Rewired;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5103

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class QuickQuestsWindow : MonoBehaviour
{
    public GameObject prefab; // 0x20
    public GameObject allQuestsCompletedText; // 0x28
    [global::System.NonSerialized] public int numMaxQuests; // 0x30
    [global::System.NonSerialized] public List<QuickQuestContainer> containers; // 0x38
    [global::System.NonSerialized] public List<MyAchievement> quests; // 0x40
    [global::System.NonSerialized] public Dictionary<MyAchievement, int> randomTieBreaker; // 0x48
    // RVA: 0x5777C0 VA: 0x1805777C0
    public void Start()
    {
        this.Refresh();
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.Refresh);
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
        this.Invoke("Refresh", 2.0f); return;
    }
    // RVA: 0x576F90 VA: 0x180576F90
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.Refresh);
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
    }
    // RVA: 0x5770D0 VA: 0x1805770D0
    public void OnEnable()
    {
        this.Refresh(); return;
    }
    // RVA: 0x5770E0 VA: 0x1805770E0
    public void Refresh()
    {
        if (DataManager.Instance == null) return;
        this.TryInit();
        this.quests.RemoveAll(q => q.IsCompleted());
        if (this.quests.Count < this.numMaxQuests) this.quests.AddRange(this.GetAllAchievements().Take(this.numMaxQuests - this.quests.Count));
        foreach (QuickQuestContainer c in this.containers) c.gameObject.SetActive(false);
        for (int i = 0; i < this.quests.Count; i++)
        {
            this.containers[i].gameObject.SetActive(true);
            this.containers[i].SetQuest(this.quests[i]);
        }
        this.allQuestsCompletedText.SetActive(this.quests.Count <= 0 && MyAchievements.AreAllQuestsCompleted());
        UiUtility.RebuildUi(this.transform);
    }
    // RVA: 0x576EE0 VA: 0x180576EE0
    public int GetTie(MyAchievement a)
    {
        int tie;
        if (!this.randomTieBreaker.TryGetValue(a, out tie)) this.randomTieBreaker[a] = tie = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        return tie;
    }
    // RVA: 0x576DA0 VA: 0x180576DA0
    public List<MyAchievement> GetAllAchievements()
    {
        if (DataManager.Instance == null)
        {
            var obj5 = DataManager.Instance;
        }
        else
        {
            List<MyAchievement> list11 = DataManager.Instance.unsortedAchievements;
            Func<MyAchievement, bool> func21 = new Func<MyAchievement, bool>(this._GetAllAchievements_b__11_0);
            IEnumerable<MyAchievement> enumerable11 = Enumerable.Where<MyAchievement>(list11, func21);
            List<MyAchievement> list12 = Enumerable.ToList(enumerable11);
            Comparison<MyAchievement> comparison11 = new Comparison<MyAchievement>(this._GetAllAchievements_b__11_1);
            if (list12 != null)
            {
                list12.Sort(comparison11);
                return list12;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x577930 VA: 0x180577930
    public void TryInit()
    {
        if (this.quests != null) return;
        this.quests = new List<MyAchievement>();
        this.quests.AddRange(this.GetAllAchievements().Take(this.numMaxQuests));
    }
    // RVA: 0x577EB0 VA: 0x180577EB0
    public QuickQuestsWindow() : base()
    {
        this.numMaxQuests = 4;
        Dictionary<MyAchievement, int> dictionary21 = new Dictionary<MyAchievement, int>();
        this.randomTieBreaker = dictionary21;
        {} return;
    }
    // RVA: 0x577C70 VA: 0x180577C70
    public bool _GetAllAchievements_b__11_0(MyAchievement a)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(a != null))
        {
            return false;
        }
        if (a != null)
        {
            if (!(a.IsVisible()))
            {
                return false;
            }
            if (a.IsCompleted())
            {
                return false;
            }
            if (this.quests == null)
            {
                List<MyAchievement> list11 = this.quests;
            }
            else
            {
                bool flag4 = this.quests.Contains(a);
                return !(flag4);
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x577D30 VA: 0x180577D30
    public int _GetAllAchievements_b__11_1(MyAchievement a, MyAchievement b)
    {
        if (a == null || b == null) return 0;
        int c = b.GetProgress().CompareTo(a.GetProgress());
        if (c == 0) c = a.difficulty.CompareTo(b.difficulty);
        return c != 0 ? c : this.GetTie(a).CompareTo(this.GetTie(b));
    }
}
