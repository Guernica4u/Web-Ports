using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Utility;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5022

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class StatsUi : MonoBehaviour
{
    public Transform rootTransformToRefresh; // 0x20
    public GameObject entryPrefab; // 0x28
    public GameObject spacerPrefab; // 0x30
    [global::System.NonSerialized] public List<StatEntry> entries; // 0x38
    [global::System.NonSerialized] public int[] spacers; // 0x40
    [global::System.NonSerialized] public List<EStat> statsToShow; // 0x48
    // RVA: 0x55B6B0 VA: 0x18055B6B0
    public void Awake()
    {
        Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action12 = new Action<EStat>(this.OnStatUpdate);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<EStat> action13 = delegate1 as Action<EStat>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action13;
            Action<EStat> action14 = delegate1 as Action<EStat>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
    }
    // RVA: 0x55B9C0 VA: 0x18055B9C0
    public void OnDestroy()
    {
        Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action12 = new Action<EStat>(this.OnStatUpdate);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EStat> action13 = delegate1 as Action<EStat>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action13;
            Action<EStat> action14 = delegate1 as Action<EStat>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
    }
    // RVA: 0x55BAF0 VA: 0x18055BAF0
    public void OnEnable()
    {
        this.Refresh(); return;
    }
    // RVA: 0x55BB00 VA: 0x18055BB00
    public void OnStatUpdate(EStat stat)
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(gameObject1.activeInHierarchy))
        {
            return;
        }
        this.Refresh(); return;
    }
    // RVA: 0x55BC80 VA: 0x18055BC80
    public void TryInit()
    {
        StatsUi statsUi1 = this;
        if (this.entries != null)
        {
            return;
        }
        List<StatEntry> list11 = new List<StatEntry>();
        this.entries = list11;
        if (this.statsToShow == null)
        {
            List<EStat> list12 = this.statsToShow;
        }
        else
        {
            long num1;
            StatsUi statsUi2;
            GameObject gameObject5;
            var __e5199_0 = this.statsToShow.GetEnumerator();
            ;
            num1 = 0;
            object obj8 = null;
            int num2 = 0;
            int num3 = 0;
            try
            {
                while (true)
                {
                    int num7;
                    if (!((bool)__e5199_0.MoveNext()))
                    {
                        break;
                    }
                    if (this.entryPrefab == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject1 = this.entryPrefab;
                    Transform transform1 = this.entryPrefab.transform;
                    if (transform1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform2);
                    if (gameObject2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    StatEntry statEntry1 = gameObject2.GetComponent<StatEntry>();
                    if (this.entries == null)
                    {
                        throw new NullReferenceException();
                    }
                    global::WebPort.Raw.L(this.entries)._version += 1;
                    if (global::WebPort.Raw.L(this.entries)._items == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num4 = global::WebPort.Raw.L(this.entries)._size;
                    long num5 = unchecked((long)(int)(num4));
                    if (unchecked((uint)(unchecked((int)(num5)))) < unchecked((uint)(global::WebPort.Raw.L(this.entries)._items.Length)))
                    {
                        global::WebPort.Raw.L(this.entries)._size = unchecked((int)(num5)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num5)))) >= unchecked((uint)(global::WebPort.Raw.L(this.entries)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(this.entries)._items[num5] = statEntry1;
                    }
                    else
                    {
                        this.entries.Add(statEntry1);
                    }
                    if (this.spacers == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num6 = this.spacers.Length;
                    if (num3 >= num6)
                    {
                        var obj14 = this.spacers;
                        num7 = num3;
                        num2 += 1;
                        num3 = num7;
                    }
                    else
                    {
                        if (unchecked((uint)(num3)) >= unchecked((uint)(num6)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (num2 < this.spacers[unchecked((long)(int)(num3))])
                        {
                            int[] intArray1 = this.spacers;
                            num7 = num3;
                            num2 += 1;
                            num3 = num7;
                        }
                        else
                        {
                            if (this.entryPrefab == null)
                            {
                                throw new NullReferenceException();
                            }
                            GameObject gameObject3 = this.spacerPrefab;
                            Transform transform3 = this.entryPrefab.transform;
                            if (transform3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Transform transform4 = (Transform)(((Transform)(object)(transform3)).parent);
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, transform4);
                            num7 = num3 + 1;
                            num2 += 1;
                            num3 = num7;
                        }
                    }
                }
            }
            catch (System.Exception __ex)
            {
                object obj20 = null;
                throw;
                statsUi2 = statsUi1;
            }
            object obj22 = null;
            statsUi2 = this;
            if (statsUi2.entryPrefab == null)
            {
                gameObject5 = statsUi2.entryPrefab;
            }
            else
            {
                statsUi2.entryPrefab.SetActive(false);
                if (statsUi2.spacerPrefab == null)
                {
                    gameObject5 = statsUi2.spacerPrefab;
                }
                else
                {
                    statsUi2.spacerPrefab.SetActive(false);
                    return;
                }
            }
        }
        throw new NullReferenceException();
        L_18055bf87:
        throw new IndexOutOfRangeException();
        L_18055bf8d:
        throw new IndexOutOfRangeException();
        L_18055bf92:
        throw new NullReferenceException();
        L_18055bf97:
        throw new NullReferenceException();
        L_18055bf9c:
        throw new NullReferenceException();
        L_18055bfa1:
        throw new NullReferenceException();
        L_18055bfa6:
        throw new NullReferenceException();
        L_18055bfab:
        throw new NullReferenceException();
        L_18055bfb0:
        throw new NullReferenceException();
        L_18055bfb5:
        throw new NullReferenceException();
    }
    // RVA: 0x55BB40 VA: 0x18055BB40
    public void Refresh()
    {
        this.TryInit();
        if (this.statsToShow != null)
        {
            goto L_18055bc6e;
        }
        var obj5 = this.statsToShow;
        L_18055bc6d:
        throw new NullReferenceException();
        L_18055bc6e:
        List<EStat> list11 = this.statsToShow;
        int num1 = 0;
        while (!(num1 >= global::WebPort.Raw.L(list11)._size))
        {
            object obj7;
            if (this.entries == null)
            {
                throw new NullReferenceException();
            }
            StatEntry statEntry1 = this.entries[num1];
            if (this.statsToShow == null)
            {
                throw new NullReferenceException();
            }
            EStat eStat1 = (EStat)(this.statsToShow[num1]);
            if (statEntry1 == null)
            {
                throw new NullReferenceException();
            }
            statEntry1.Set(eStat1);
            if (this.statsToShow == null)
            {
                throw new NullReferenceException();
            }
            list11 = this.statsToShow;
            num1 += 1;
        }
        StatsUi._DelayedRebuild_d__10 obj10 = (global::StatsUi._DelayedRebuild_d__10)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::StatsUi._DelayedRebuild_d__10));
        obj10.__1__state = 0;
        obj10.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj10)); return;
    }
    // RVA: 0x55B7E0 VA: 0x18055B7E0
    public IEnumerator DelayedRebuild()
    {
        yield return null;
        if (this.rootTransformToRefresh != null) UiUtility.RebuildUi(this.rootTransformToRefresh);
    }
    // RVA: 0x55B850 VA: 0x18055B850
    public static string FormatStat(EStat stat, float value)
    {
        int i = (int)stat - 4;
        int kind = i >= 0 && i < StatFormat.Length ? StatFormat[i] : stat == EStat.SilverIncreaseMultiplier ? 2 : 1;
        switch (kind)
        {
            case 0: return string.Format("{0:N0}%", value * 100f);
            case 2: return string.Format("{0:N1}x", value);
            case 3: return string.Format("{0:N1}x", value + value);
            case 4: return string.Format("{0:N2}x", value);
            case 5: return string.Format("{0:N1}x", Mathf.Min(value, 10f));
            default: return string.Format("{0:N0}", value);
        }
    }
    // RVA: 0x55BFD0 VA: 0x18055BFD0
    public StatsUi() : base()
    {
        this.spacers = new int[] { 7, 13, 19, 23 };
        this.statsToShow = new List<EStat>();
        foreach (int s in new[] { 0, 1, 47, 2, 4, 5, 17, 3, 12, 18, 19, 15, 16, 45, 9, 11, 10, 23, 24, 25, 46, 26, 30, 38, 29, 32, 31, 49, 39, 40, 41 }) this.statsToShow.Add((EStat)s);
    }

    // iterator state machine for DelayedRebuild (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DelayedRebuild_d__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public StatsUi __4__this; // 0x20
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DelayedRebuild_d__10(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x55DD20 VA: 0x18055DD20 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.DelayedRebuild();
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
        // RVA: 0x55DDE0 VA: 0x18055DDE0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
