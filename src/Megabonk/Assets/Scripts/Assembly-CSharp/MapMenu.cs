using System.Collections;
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
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using UnityEngine.Rendering.PostProcessing;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5050

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MapMenu : MonoBehaviour
{
    public Transform mapGridParent; // 0x20
    public GameObject mapPrefabUi; // 0x28
    public MyButton b_confirm; // 0x30
    public BackEscape windowBackEscape; // 0x38
    [global::System.NonSerialized] public List<MyButtonMap> mapButtons; // 0x40
    public TextMeshProUGUI t_buttonDisabledText; // 0x48
    [global::System.NonSerialized] public MyButton selectedButton; // 0x50
    public MapData selectedMap; // 0x58
    // RVA: 0x550940 VA: 0x180550940
    public void Start()
    {
        this.mapButtons = new List<MyButtonMap> { this.mapPrefabUi.GetComponent<MyButtonMap>() };
        List<MapData> maps = DataManager.Instance.maps.ToList();
        for (int i = 0; i < MyAchievements.fakeMaps; i++) maps.Add(null);
        for (int i = 0; i < maps.Count; i++)
        {
            if (i >= this.mapButtons.Count)
                this.mapButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.mapPrefabUi, this.mapGridParent).GetComponent<MyButtonMap>());
            this.mapButtons[i].SetMap(maps[i]);
        }
        MyButtonMap first = this.mapButtons[0];
        Button confirm = this.b_confirm.GetButton();
        Navigation nav = confirm.navigation;
        nav.selectOnUp = first.GetButton();
        confirm.navigation = nav;
        this.selectedMap = first.mapData;
        this.windowBackEscape.enabled = true;
        this.selectedButton = first;
        bool missing = first.mapData == null;
        this.b_confirm.state = missing ? MyButton.EButtonState.Inactive : MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        if (missing) this.t_buttonDisabledText.text = "Unavailable\nin demo :(";
        MyButtonMap.A_Select += this.OnSelectMap;
        MyButtonMap.A_Confirm += this.OnConfirmMap;
        this.Invoke("RefreshArrow", 0.1f);
    }
    // RVA: 0x5508F0 VA: 0x1805508F0
    public void RefreshArrow()
    {
        if (AlwaysUi.Instance == null)
        {
            var obj1 = AlwaysUi.Instance;
        }
        else
        {
            SelectionArrow selectionArrow1 = AlwaysUi.Instance.selectionArrow;
            if (selectionArrow1 != null)
            {
                selectionArrow1.Refresh(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x550740 VA: 0x180550740
    public void OnSelectMap(MyButtonMap mapButton)
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.selectOnUp = mapButton.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.selectedMap = mapButton.mapData;
        this.windowBackEscape.enabled = true;
        this.selectedButton = mapButton;
        bool none = mapButton.mapData == null;
        this.b_confirm.state = none ? MyButton.EButtonState.Inactive : MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        if (none) this.t_buttonDisabledText.text = "Unavailable\nin demo :(";
    }
    // RVA: 0x550490 VA: 0x180550490
    public void OnConfirmMap(MyButtonMap mapButton)
    {
        MyButton myButton1 = this.b_confirm;
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.ForceHoverButton(myButton1);
        if (mapButton != null)
        {
            mapButton.StartHover();
            if (this.windowBackEscape == null)
            {
                BackEscape backEscape1 = this.windowBackEscape;
            }
            else
            {
                this.windowBackEscape.enabled = false;
                this.selectedButton = mapButton;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x551120 VA: 0x180551120
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
        {
            return;
        }
        if (this.windowBackEscape == null)
        {
            throw new NullReferenceException();
        }
        if (this.windowBackEscape.enabled)
        {
            var obj1 = this.windowBackEscape;
            return;
        }
        MyButton myButton1 = this.selectedButton;
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.ForceHoverButton(myButton1); return;
    }
    // RVA: 0x550530 VA: 0x180550530
    public void OnDestroy()
    {
        Action<MyButtonMap> action11 = MyButtonMap.A_Select;
        Action<MyButtonMap> action12 = new Action<MyButtonMap>(this.OnSelectMap);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonMap> action13 = delegate1 as Action<MyButtonMap>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonMap.A_Select = action13;
            Action<MyButtonMap> action14 = delegate1 as Action<MyButtonMap>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonMap.A_Select = null;
        }
        Action<MyButtonMap> action15 = MyButtonMap.A_Confirm;
        Action<MyButtonMap> action16 = new Action<MyButtonMap>(this.OnConfirmMap);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<MyButtonMap> action17 = delegate2 as Action<MyButtonMap>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonMap.A_Confirm = action17;
            Action<MyButtonMap> action18 = delegate2 as Action<MyButtonMap>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonMap.A_Confirm = null;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void StartMap()
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapMenu() : base()
    {
        {} return;
    }
}
