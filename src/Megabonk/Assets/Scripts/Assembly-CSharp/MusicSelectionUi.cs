using System.Collections;
using System.Linq;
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
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5091

using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MusicSelectionUi : MonoBehaviour
{
    public static int index; // static @0x0
    public TextMeshProUGUI t_trackName; // 0x20
    [global::System.NonSerialized] public List<MusicTrack> tracks; // 0x28
    public MapSelectionUi mapSelection; // 0x30
    // RVA: 0x573B40 VA: 0x180573B40
    public void Awake()
    {
        Action<SelectionGroupToggleSingleButton, MapData> action21 = MapSelectionUi.A_MapSelected;
        Action<SelectionGroupToggleSingleButton, MapData> action22 = new Action<SelectionGroupToggleSingleButton, MapData>(this.OnMapSelected);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton, MapData> action23 = delegate1 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelected = action23;
            Action<SelectionGroupToggleSingleButton, MapData> action24 = delegate1 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_MapSelected = null;
        }
    }
    // RVA: 0x573DF0 VA: 0x180573DF0
    public void OnDestroy()
    {
        Action<SelectionGroupToggleSingleButton, MapData> action21 = MapSelectionUi.A_MapSelected;
        Action<SelectionGroupToggleSingleButton, MapData> action22 = new Action<SelectionGroupToggleSingleButton, MapData>(this.OnMapSelected);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton, MapData> action23 = delegate1 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelected = action23;
            Action<SelectionGroupToggleSingleButton, MapData> action24 = delegate1 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_MapSelected = null;
        }
    }
    // RVA: 0x573F20 VA: 0x180573F20
    public void Start()
    {
        this.UpdateTrack(false); return;
    }
    // RVA: 0x573C70 VA: 0x180573C70
    public void Flip(int dir)
    {
        int next = index + dir;
        if (next < -1 || next >= Assets.Scripts.Audio.Music.MusicUtility.GetTracks().Count) return;
        index = next;
        this.UpdateTrack(true);
    }
    // RVA: 0x573F30 VA: 0x180573F30
    public void UpdateTrack(bool playTrack)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MusicSelectionUi).TypeHandle);
        if (!(MusicSelectionUi.index >= 0))
        {
            goto L_1805741b0;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_trackName;
        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
        List<MusicTrack> list11 = MusicUtility.GetTracks();
        if (list11 != null)
        {
            goto L_1805741b2;
        }
        L_1805741af:
        throw new NullReferenceException();
        L_1805741b2:
        MusicTrack musicTrack1 = list11[MusicSelectionUi.index];
        if (musicTrack1 != null)
        {
            goto L_1805741b4;
        }
        throw new NullReferenceException();
        L_1805741b4:
        if (textMeshProUgui1 != null)
        {
            goto L_1805741b6;
        }
        var obj10 = musicTrack1.trackName;
        var obj11 = ((musicTrack1.trackName != null) ? musicTrack1.trackName : "");
        throw new NullReferenceException();
        L_1805741b6:
        var obj12 = musicTrack1.trackName;
        TextMeshProUGUI textMeshProUgui2 = textMeshProUgui1;
        string text1 = ((musicTrack1.trackName != null) ? musicTrack1.trackName : "");
        L_180574069:
        textMeshProUgui2.text = text1;
        if (playTrack)
        {
            goto L_1805741b8;
        }
        L_18057413d:
        MusicController musicController1 = MusicController.Instance;
        if (musicController1 == null)
        {
            throw new NullReferenceException();
        }
        musicController1.PlayMenuTrack();
        goto L_1805741b9;
        L_1805741b8:
        if (MusicSelectionUi.index < 0)
        {
            goto L_18057413d;
        }
        MusicController musicController2 = MusicController.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
        List<MusicTrack> list12 = MusicUtility.GetTracks();
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        MusicTrack musicTrack2 = list12[MusicSelectionUi.index];
        if (musicController2 == null)
        {
            throw new NullReferenceException();
        }
        musicController2.PlayMusicTrack(musicTrack2);
        L_1805741b9:
        if (this.mapSelection == null)
        {
            throw new NullReferenceException();
        }
        RunConfig runConfig1 = this.mapSelection.runConfig;
        if (runConfig1 == null)
        {
            throw new NullReferenceException();
        }
        runConfig1.musicTrackIndex = MusicSelectionUi.index;
        return;
        goto L_1805741b1;
        L_1805741b0:
        if (this.t_trackName == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui2 = this.t_trackName;
        text1 = "Random";
        goto L_180574069;
        L_1805741b1: ;
    }
    // RVA: 0x573F20 VA: 0x180573F20
    public void OnMapSelected(SelectionGroupToggleSingleButton btn, MapData mapData)
    {
        this.UpdateTrack(false); return;
    }
    // RVA: 0x573D90 VA: 0x180573D90
    public int NumSongs()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
        List<MusicTrack> list11 = MusicUtility.GetTracks();
        if (list11 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(list11)._size;
        return num1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MusicSelectionUi() : base()
    {
        {} return;
    }
    // RVA: 0x5741C0 VA: 0x1805741C0
    static MusicSelectionUi()
    {
        MusicSelectionUi.index = -1;
    }
}
