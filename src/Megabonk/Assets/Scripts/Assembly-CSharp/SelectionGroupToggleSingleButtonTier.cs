using System.Collections;
using System.Collections.Generic;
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
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts.Actors.Player;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5109

using Assets.Scripts.Game.Other;
using Assets.Scripts.Saves___Serialization.Progression;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class SelectionGroupToggleSingleButtonTier : SelectionGroupToggleSingleButton
{
    public GameObject completedIcon; // 0x70
    public GameObject alert; // 0x78
    [global::System.NonSerialized] public RunConfig runConfig; // 0x80
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Start()
    {
    }
    // RVA: 0x372870 VA: 0x180372870
    public void SetCompleted(bool completed, RunConfig runConfig)
    {
        this.runConfig = runConfig;
        this.completedIcon.SetActive(completed);
        MapProgress progress;
        this.alert.SetActive(SaveManager.__field_Instance.progression.menuMeta.mapsProgress.TryGetValue(runConfig.mapData.eMap, out progress)
            && progress.tierNotifications.Contains(this.transform.GetSiblingIndex()));
    }
    // RVA: 0x372700 VA: 0x180372700 Slot: 7
    public override void OnClick()
    {
        if (this.alert == null || !this.alert.activeSelf) return;
        MapProgress progress;
        SaveManager save = SaveManager.__field_Instance;
        if (save != null && save.progression != null && save.progression.menuMeta != null && this.runConfig != null && this.runConfig.mapData != null
            && save.progression.menuMeta.mapsProgress.TryGetValue(this.runConfig.mapData.eMap, out progress)
            && progress != null && progress.tierNotifications != null)
        {
            progress.tierNotifications.Remove(this.transform.GetSiblingIndex());
        }
        this.alert.SetActive(false);
    }
    // RVA: 0x3726A0 VA: 0x1803726A0
    public SelectionGroupToggleSingleButtonTier() : base()
    {
    }
}
