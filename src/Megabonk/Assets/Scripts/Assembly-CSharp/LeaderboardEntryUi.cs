using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5074

using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using Steamworks;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

public partial class LeaderboardEntryUi : MyButton
{
    public RawImage playerIcon; // 0x58
    public RawImage characterIcon; // 0x60
    public TextMeshProUGUI playerName; // 0x68
    public TextMeshProUGUI rank; // 0x70
    public TextMeshProUGUI score; // 0x78
    public RawImage localHighlight; // 0x80
    public MaskableGraphic outlineColor; // 0x88
    public Color colorDefault; // 0x90
    public Color colorGold; // 0xa0
    public GameObject hoverOverlay; // 0xb0
    [global::System.NonSerialized] public LeaderboardEntry entry; // 0xb8
    // RVA: 0x56AE60 VA: 0x18056AE60
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        Action<ulong> action11 = SteamManager.A_PlayerInformationArrived;
        Action<ulong> action12 = new Action<ulong>(this.OnPlayerInformationArrived);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<ulong> action13 = delegate1 as Action<ulong>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SteamManager.A_PlayerInformationArrived = action13;
            Action<ulong> action14 = delegate1 as Action<ulong>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamManager.A_PlayerInformationArrived = null;
        }
    }
    // RVA: 0x56B680 VA: 0x18056B680 Slot: 5
    public override void StartHover()
    {
        if (this.hoverOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoverOverlay.SetActive(true);
        this.isHovering = true;
    }
    // RVA: 0x56B6B0 VA: 0x18056B6B0 Slot: 6
    public override void StopHover()
    {
        if (this.hoverOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoverOverlay.SetActive(false);
        this.isHovering = false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x56B000 VA: 0x18056B000
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        Action<ulong> action11 = SteamManager.A_PlayerInformationArrived;
        Action<ulong> action12 = new Action<ulong>(this.OnPlayerInformationArrived);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<ulong> action13 = delegate1 as Action<ulong>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SteamManager.A_PlayerInformationArrived = action13;
            Action<ulong> action14 = delegate1 as Action<ulong>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamManager.A_PlayerInformationArrived = null;
        }
    }
    // RVA: 0x56B1B0 VA: 0x18056B1B0
    public void Set(LeaderboardEntry entry, int rankIndex, ELeaderboardCategory category = (ELeaderboardCategory)0) { this.Clear(); }
    // RVA: 0x351150 VA: 0x180351150
    public void Clear()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x56B150 VA: 0x18056B150
    public void OnPlayerInformationArrived(ulong steamid) { }
    // RVA: 0x56AFB0 VA: 0x18056AFB0
    public void LoadAvatar() { }
    // RVA: 0x56B6E0 VA: 0x18056B6E0
    public LeaderboardEntryUi() : base()
    {
    }
}
