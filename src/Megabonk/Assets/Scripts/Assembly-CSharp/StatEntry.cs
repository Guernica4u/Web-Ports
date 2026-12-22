using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5020

using Assets.Scripts.Menu.Shop;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class StatEntry : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_stat; // 0x28
    public TextMeshProUGUI t_value; // 0x30
    [global::System.NonSerialized] public EStat stat; // 0x38
    public ToolTipObject toolTipObject; // 0x40
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnEnable()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void RefreshValues()
    {
    }
    // RVA: 0x55B4C0 VA: 0x18055B4C0
    public void Set(EStat stat)
    {
        this.stat = stat;
        this.t_stat.text = EnumUtility.EnumToReadable(stat);
        this.t_value.text = StatsUi.FormatStat(stat, PlayerStats.GetStat(stat));
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public StatEntry() : base()
    {
        {} return;
    }
}
