using System.Collections;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5076

using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LeaderboardUiNew : MonoBehaviour
{
    public GameObject lbPrefab; // 0x20
    [global::System.NonSerialized] public List<LeaderboardEntryUi> leaderboardEntries; // 0x28
    public GameObject buffering; // 0x30
    public ButtonNavigationSelectionOnly leaderboardTypeButtons; // 0x38
    public static int lastSelectedTypeIndex; // static @0x0
    public TextMeshProUGUI t_reset; // 0x40
    [global::System.NonSerialized] public SteamLeaderboardNew leaderboard; // 0x48
    [global::System.NonSerialized] public int numEntriesToShow; // 0x50
    [global::System.NonSerialized] public bool isWeekly; // 0x54
    [global::System.NonSerialized] public bool isGlobal; // 0x55
    // RVA: 0x56BA90 VA: 0x18056BA90
    public void Awake()
    {
        Action<SteamLeaderboardNew> action11 = SteamLeaderboardNew.A_LeaderboardReady;
        Action<SteamLeaderboardNew> action12 = new Action<SteamLeaderboardNew>(this.OnLeaderboardReady);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<SteamLeaderboardNew> action13 = delegate1 as Action<SteamLeaderboardNew>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardNew.A_LeaderboardReady = action13;
            Action<SteamLeaderboardNew> action14 = delegate1 as Action<SteamLeaderboardNew>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardNew.A_LeaderboardReady = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        Action action1 = SteamLeaderboardsManagerNew.A_CheatersUpdated;
        Action action2 = new Action(this.Refresh);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardsManagerNew.A_CheatersUpdated = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardsManagerNew.A_CheatersUpdated = null;
        }
        ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.leaderboardTypeButtons;
        if (buttonNavigationSelectionOnly1 == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action15 = buttonNavigationSelectionOnly1.A_ButtonSelected;
        Action<int> action16 = new Action<int>(this.OnLeaderboardTypeSelected);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<int> action17 = delegate3 as Action<int>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            buttonNavigationSelectionOnly1.A_ButtonSelected = action17;
            Action<int> action18 = delegate3 as Action<int>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            buttonNavigationSelectionOnly1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x56BDA0 VA: 0x18056BDA0
    public void OnDestroy()
    {
        Action<SteamLeaderboardNew> action11 = SteamLeaderboardNew.A_LeaderboardReady;
        Action<SteamLeaderboardNew> action12 = new Action<SteamLeaderboardNew>(this.OnLeaderboardReady);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<SteamLeaderboardNew> action13 = delegate1 as Action<SteamLeaderboardNew>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardNew.A_LeaderboardReady = action13;
            Action<SteamLeaderboardNew> action14 = delegate1 as Action<SteamLeaderboardNew>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardNew.A_LeaderboardReady = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        Action action1 = SteamLeaderboardsManagerNew.A_CheatersUpdated;
        Action action2 = new Action(this.Refresh);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardsManagerNew.A_CheatersUpdated = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardsManagerNew.A_CheatersUpdated = null;
        }
        ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.leaderboardTypeButtons;
        if (buttonNavigationSelectionOnly1 == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action15 = buttonNavigationSelectionOnly1.A_ButtonSelected;
        Action<int> action16 = new Action<int>(this.OnLeaderboardTypeSelected);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<int> action17 = delegate3 as Action<int>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            buttonNavigationSelectionOnly1.A_ButtonSelected = action17;
            Action<int> action18 = delegate3 as Action<int>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            buttonNavigationSelectionOnly1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x56C500 VA: 0x18056C500
    public void TryInit()
    {
        LeaderboardUiNew leaderboardUiNew2;
        GameObject gameObject3;
        int num5;
        LeaderboardUiNew leaderboardUiNew1 = this;
        List<LeaderboardEntryUi>.Enumerator list11 = default;
        long num1 = 0;
        if (this.leaderboardEntries != null)
        {
            return;
        }
        List<LeaderboardEntryUi> list12 = new List<LeaderboardEntryUi>();
        this.leaderboardEntries = list12;
        if (this.lbPrefab != null)
        {
            goto L_18056c897;
        }
        object obj8 = this.lbPrefab;
        L_18056c884:
        throw new NullReferenceException();
        L_18056c897:
        List<LeaderboardEntryUi> list13 = this.leaderboardEntries;
        LeaderboardEntryUi leaderboardEntryUi1 = this.lbPrefab.GetComponent<LeaderboardEntryUi>();
        if (list13 == null)
        {
            throw new NullReferenceException();
        }
        object obj11 = (global::WebPort.Raw.Add(list13, leaderboardEntryUi1));
        int num2 = this.numEntriesToShow;
        if (!(num2 - 1 <= 0))
        {
            goto L_18056c899;
        }
        L_18056c72c:
        if (this.leaderboardEntries == null)
        {
            throw new NullReferenceException();
        }
        List<LeaderboardEntryUi>.Enumerator list15 = this.leaderboardEntries.GetEnumerator();
        list11 = list15;
        ;
        long num3 = 0;
        object obj14 = null;
        try
        {
            while (true)
            {
                if (!(list11.MoveNext()))
                {
                    break;
                }
                if (list11.Current == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = list11.Current.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            leaderboardUiNew2 = leaderboardUiNew1;
        }
        list11.Dispose();
        leaderboardUiNew2 = this;
        if (leaderboardUiNew2.buffering == null)
        {
            throw new NullReferenceException();
        }
        leaderboardUiNew2.buffering.SetActive(true);
        int num4 = LeaderboardUiNew.lastSelectedTypeIndex;
        if (num4 == 0)
        {
            leaderboardUiNew2.isWeekly = true;
            leaderboardUiNew2.isGlobal = true;
            if (leaderboardUiNew2.t_reset == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = leaderboardUiNew2.t_reset.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3 = gameObject2;
            num5 = 1;
            gameObject3.SetActive(((num5) != 0));
        }
        else if (num4 != 1)
        {
        }
        else
        {
            leaderboardUiNew2.isWeekly = false;
            leaderboardUiNew2.isGlobal = false;
            if (leaderboardUiNew2.t_reset == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject4 = leaderboardUiNew2.t_reset.gameObject;
            if (gameObject4 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3 = gameObject4;
            num5 = 0;
            gameObject3.SetActive(((num5) != 0));
        }
        leaderboardUiNew2.Refresh();
        return;
        throw new IndexOutOfRangeException();
        L_18056c899:
        int num6 = 0;
        while (true)
        {
            if (this.lbPrefab == null)
            {
                obj8 = this.lbPrefab;
                break;
            }
            GameObject gameObject5 = this.lbPrefab;
            List<LeaderboardEntryUi> list16 = this.leaderboardEntries;
            Transform transform1 = this.lbPrefab.transform;
            if (transform1 == null)
            {
                break;
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(gameObject5, transform2);
            if (gameObject6 == null)
            {
                break;
            }
            LeaderboardEntryUi leaderboardEntryUi2 = gameObject6.GetComponent<LeaderboardEntryUi>();
            if (list16 == null)
            {
                break;
            }
            object obj26 = null;
            global::WebPort.Raw.L(list16)._version += 1;
            if (global::WebPort.Raw.L(list16)._items == null)
            {
                obj8 = global::WebPort.Raw.L(list16)._items;
                break;
            }
            int num7 = global::WebPort.Raw.L(list16)._size;
            long num8 = unchecked((long)(int)(num7));
            if (unchecked((uint)(unchecked((int)(num8)))) < unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
            {
                global::WebPort.Raw.L(list16)._size = unchecked((int)(num8)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num8)))) >= unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list16)._items[num8] = leaderboardEntryUi2;
            }
            else
            {
                list16.Add(leaderboardEntryUi2);
            }
            int num9 = this.numEntriesToShow;
            if (!(num6 + 1 < num9 - 1))
            {
                goto L_18056c72c;
            }
            num6 += 1;
        }
        throw new NullReferenceException();
        L_18056c89a:
        L_18056c88a:
        throw new IndexOutOfRangeException();
        L_18056c890:
        throw new NullReferenceException();
        L_18056c896:
        throw new NullReferenceException();
    }
    // RVA: 0x56C4F0 VA: 0x18056C4F0
    public void Start()
    {
        this.TryInit(); return;
    }
    // RVA: 0x56C0B0 VA: 0x18056C0B0
    public void OnLeaderboardReady(SteamLeaderboardNew leaderboardReady)
    {
        if (leaderboardReady != this.leaderboard)
        {
            return;
        }
        this.Refresh(); return;
    }
    // RVA: 0x56C130 VA: 0x18056C130
    public void Refresh()
    {
        this.TryInit();
        foreach (LeaderboardEntryUi e in this.leaderboardEntries) e.Clear();
        this.buffering.SetActive(false);
    }
    // RVA: 0x56C0C0 VA: 0x18056C0C0
    public void OnLeaderboardTypeSelected(int index)
    {
        TextMeshProUGUI textMeshProUgui1;
        GameObject gameObject2;
        int num1;
        if (index == 0)
        {
            this.isWeekly = true;
            this.isGlobal = true;
            if (this.t_reset == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.t_reset.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2 = gameObject1;
            num1 = 1;
            gameObject2.SetActive(((num1) != 0));
        }
        else if (index != 1)
        {
        }
        else
        {
            this.isWeekly = false;
            this.isGlobal = false;
            if (this.t_reset == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject3 = this.t_reset.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2 = gameObject3;
            num1 = 0;
            gameObject2.SetActive(((num1) != 0));
        }
        this.Refresh(); return;
    }
    // RVA: 0x56C8B0 VA: 0x18056C8B0
    public LeaderboardUiNew() : base()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        SteamLeaderboardNew steamLeaderboardNew1 = SteamLeaderboardsManagerNew.leaderboardKillsWeekly;
        this.leaderboard = steamLeaderboardNew1;
        this.numEntriesToShow = 10;
        this.isWeekly = true;
        this.isGlobal = true;
        {} return;
    }
}
