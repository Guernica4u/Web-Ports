using System.Collections;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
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
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5092

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MapEntry : MonoBehaviour
{
    public RawImage mapIcon; // 0x20
    public GameObject locked; // 0x28
    public GameObject notificationIcon; // 0x30
    public SelectionGroupToggleSingleButton buttonScript; // 0x38
    public TextMeshProUGUI t_description; // 0x40
    public TextMeshProUGUI t_name; // 0x48
    [global::System.NonSerialized] public MapData __field_mapData; // 0x50
    public MapData mapData
    {
        // RVA: 0x390370 VA: 0x180390370
        get
        {
            return this.__field_mapData;
        }
        // RVA: 0x3A1350 VA: 0x1803A1350
        set
        {
            this.__field_mapData = value;
        }
    }
    // RVA: 0x56F550 VA: 0x18056F550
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
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged += action11; return;
    }
    // RVA: 0x56F6D0 VA: 0x18056F6D0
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
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged -= action11; return;
    }
    // RVA: 0x56F850 VA: 0x18056F850
    public void OnLocaleChanged(Locale obj)
    {
        this.Set(this.__field_mapData); return;
    }
    // RVA: 0x56F860 VA: 0x18056F860
    public void OnMapSelected(SelectionGroupToggleSingleButton arg1, MapData arg2)
    {
        MapData mapData1 = this.__field_mapData;
        if (mapData1 != null)
        {
            if (arg2 != null)
            {
                object obj6;
                if (unchecked((int)((this.__field_mapData).eMap)) != unchecked((int)(arg2.eMap)))
                {
                    var obj4 = arg2.eMap;
                    return;
                }
                if (this.notificationIcon == null)
                {
                    var obj5 = arg2.eMap;
                    obj6 = this.notificationIcon;
                }
                else
                {
                    if (!(this.notificationIcon.activeSelf))
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                    SaveManager saveManager1 = SaveManager.__field_Instance;
                    if (saveManager1 != null)
                    {
                        object obj8;
                        if (saveManager1.progression == null)
                        {
                            obj8 = saveManager1.progression;
                        }
                        else
                        {
                            MapData mapData2 = this.__field_mapData;
                            if (mapData2 == null)
                            {
                                obj8 = saveManager1.progression;
                            }
                            else
                            {
                                HashSet<string> hashSet11 = saveManager1.progression.newMaps;
                                string text1 = mapData2.GetInternalName();
                                if (hashSet11 != null)
                                {
                                    bool flag2 = hashSet11.Remove(text1);
                                    if (this.notificationIcon == null)
                                    {
                                        obj6 = this.notificationIcon;
                                    }
                                    else
                                    {
                                        this.notificationIcon.SetActive(false);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56F9A0 VA: 0x18056F9A0
    public void Set(MapData mapData)
    {
        this.__field_mapData = mapData;
        this.mapIcon.texture = mapData.mapIconBig;
        this.t_name.text = "??";
        MyAchievement requirement = mapData.GetUnlockRequirement();
        if (requirement != null && !requirement.IsCompleted())
        {
            this.t_description.text = "Unlock requirement:<size=85%>\n" + requirement.GetUnlockRequirement();
            this.locked.SetActive(true);
        }
        else
        {
            this.t_name.text = mapData.GetName();
            this.t_description.text = mapData.GetDescription();
            this.locked.SetActive(false);
            this.notificationIcon.SetActive(SaveManager.__field_Instance.progression.newMaps.Contains(mapData.GetInternalName()));
        }
        this.buttonScript.CanSelect(!this.locked.activeSelf);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapEntry() : base()
    {
        {} return;
    }
}
