using System.Collections;
using System.Linq;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5096

using Assets.Scripts.Game.Other;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapStatsWindow : MonoBehaviour
{
    public TextMeshProUGUI t_mapSpecs; // 0x20
    public SelectionGroupToggleSingle tierSelection; // 0x28
    public SelectionGroupToggleSingle challengeSelection; // 0x30
    public SelectionGroupToggleSingleButtonTier[] tierButtons; // 0x38
    public MapSelectionUi mapSelectionUi; // 0x40
    public MyButton btnChallenges; // 0x48
    public GameObject newChallengesIndicator; // 0x50
    [global::System.NonSerialized] public Dictionary<int, float> tierSilverMultipliers; // 0x58
    // RVA: 0x5724B0 VA: 0x1805724B0
    public void Start()
    {
        this.Refresh(); return;
    }
    // RVA: 0x571ED0 VA: 0x180571ED0
    public void Awake()
    {
        if (this.tierSelection == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action11 = this.tierSelection.A_ButtonSelected;
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.tierSelection;
        Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnInfoChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action13;
            Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
        Action<RunConfig> action15 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action16 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<RunConfig> action17 = delegate2 as Action<RunConfig>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action17;
            Action<RunConfig> action18 = delegate2 as Action<RunConfig>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
        Action<SelectionGroupToggleSingleButton, MapData> action21 = MapSelectionUi.A_MapSelected;
        Action<SelectionGroupToggleSingleButton, MapData> action22 = new Action<SelectionGroupToggleSingleButton, MapData>(this.OnMapSelected);
        Delegate delegate3 = Delegate.Combine(action21, action22);
        if (delegate3 != null)
        {
            Action<SelectionGroupToggleSingleButton, MapData> action23 = delegate3 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelected = action23;
            Action<SelectionGroupToggleSingleButton, MapData> action24 = delegate3 as Action<SelectionGroupToggleSingleButton, MapData>;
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
    // RVA: 0x5721C0 VA: 0x1805721C0
    public void OnDestroy()
    {
        if (this.tierSelection == null)
        {
            throw new NullReferenceException();
        }
        Action<SelectionGroupToggleSingleButton> action11 = this.tierSelection.A_ButtonSelected;
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this.tierSelection;
        Action<SelectionGroupToggleSingleButton> action12 = new Action<SelectionGroupToggleSingleButton>(this.OnInfoChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<SelectionGroupToggleSingleButton> action13 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            selectionGroupToggleSingle1.A_ButtonSelected = action13;
            Action<SelectionGroupToggleSingleButton> action14 = delegate1 as Action<SelectionGroupToggleSingleButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            selectionGroupToggleSingle1.A_ButtonSelected = null;
        }
        Action<RunConfig> action15 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action16 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<RunConfig> action17 = delegate2 as Action<RunConfig>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action17;
            Action<RunConfig> action18 = delegate2 as Action<RunConfig>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
        Action<SelectionGroupToggleSingleButton, MapData> action21 = MapSelectionUi.A_MapSelected;
        Action<SelectionGroupToggleSingleButton, MapData> action22 = new Action<SelectionGroupToggleSingleButton, MapData>(this.OnMapSelected);
        Delegate delegate3 = Delegate.Remove(action21, action22);
        if (delegate3 != null)
        {
            Action<SelectionGroupToggleSingleButton, MapData> action23 = delegate3 as Action<SelectionGroupToggleSingleButton, MapData>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelected = action23;
            Action<SelectionGroupToggleSingleButton, MapData> action24 = delegate3 as Action<SelectionGroupToggleSingleButton, MapData>;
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
    // RVA: 0x5724B0 VA: 0x1805724B0
    public void OnInfoChanged(SelectionGroupToggleSingleButton btn)
    {
        this.Refresh(); return;
    }
    // RVA: 0x5724B0 VA: 0x1805724B0
    public void OnRunConfigChanged(RunConfig runConfig)
    {
        this.Refresh(); return;
    }
    // RVA: 0x5724C0 VA: 0x1805724C0
    public void OnMapSelected(SelectionGroupToggleSingleButton mapButton, MapData mapData)
    {
        var buttons = new List<Button>();
        foreach (var tier in this.tierButtons) buttons.Add(tier.GetButton());
        buttons.Add(this.btnChallenges.GetButton());
        foreach (Button b in buttons)
        {
            Navigation nav = b.navigation;
            nav.selectOnLeft = mapButton.GetButton();
            b.navigation = nav;
        }
    }
    // RVA: 0x572800 VA: 0x180572800
    public void RefreshTiers()
    {
        EMap map = this.mapSelectionUi.runConfig.mapData.eMap;
        int tiers = map != EMap.Graveyard ? 3 : 1;
        int highest = SaveManager.__field_Instance.progression.menuMeta.GetHighestCompletedTier(map);
        for (int i = 0; i < this.tierButtons.Length; i++)
        {
            this.tierButtons[i].CanSelect(i <= highest + 1);
            this.tierButtons[i].SetCompleted(i <= highest, this.mapSelectionUi.runConfig);
            this.tierButtons[i].gameObject.SetActive(i < tiers);
        }
        for (int i = 0; i < tiers; i++)
        {
            Navigation nav = this.tierButtons[i].GetButton().navigation;
            bool last = i == tiers - 1;
            nav.selectOnDown = last ? this.btnChallenges.GetButton() : this.tierButtons[i + 1].GetButton();
            if (last)
            {
                Navigation up = this.btnChallenges.GetButton().navigation;
                up.selectOnUp = this.tierButtons[i].GetButton();
                this.btnChallenges.GetButton().navigation = up;
            }
            this.tierButtons[i].GetButton().navigation = nav;
        }
        this.tierSelection.FindButtons();
    }
    // RVA: 0x572C90 VA: 0x180572C90
    public void Refresh()
    {
        this.RefreshTiers();
        int tier = this.tierSelection.GetSelectedIndex();
        RunConfig run = this.mapSelectionUi.runConfig;
        string stages = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "STAGES").GetLocalizedString(new object[] { new Dictionary<string, string> { { "numStages", (tier + 1).ToString() } } });
        string text = stages + "\n<sprite name=silver> " + MyStringUtil.ShowOnlyDecimals(run.GetSilverMultiplier()) + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier) + "\n";
        if (run.challenge != null) text += "<color=orange>" + run.challenge.GetDisplayName() + "</color>";
        this.t_mapSpecs.text = text;
        MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
        this.btnChallenges.SetInteractableButKeepSelectionOn(meta.IsTierCompleted(run.mapData.eMap, tier));
        this.newChallengesIndicator.SetActive(meta.mapsProgress.ContainsKey(run.mapData.eMap) && meta.mapsProgress[run.mapData.eMap].tierChallengeNotifications.Contains(tier));
    }
    // RVA: 0x573380 VA: 0x180573380
    public MapStatsWindow() : base()
    {
        Dictionary<int, float> dictionary21 = new Dictionary<int, float>();
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21.Add(0, 1.0f);
        dictionary21.Add(1, 1.1f);
        dictionary21.Add(2, 1.2f);
        this.tierSilverMultipliers = dictionary21;
        {} return;
    }
}
