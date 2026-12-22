using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5107

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class SelectionGroupToggleSingleButton : MyButton
{
    public GameObject[] enableOnSelect; // 0x58
    public GameObject unselectableOverlay; // 0x60
    [global::System.NonSerialized] public bool __field_canSelect = true; // 0x68
    [global::System.NonSerialized] public bool __field_isSelected = true; // 0x69
    public bool canSelect
    {
        // RVA: 0x36FC00 VA: 0x18036FC00
        get
        {
            return this.__field_canSelect;
        }
        // RVA: 0x36FC10 VA: 0x18036FC10
        set
        {
            this.__field_canSelect = value;
        }
    }
    public bool isSelected
    {
        // RVA: 0x372C20 VA: 0x180372C20
        get
        {
            return this.__field_isSelected;
        }
        // RVA: 0x372C30 VA: 0x180372C30
        set
        {
            this.__field_isSelected = value;
        }
    }
    // RVA: 0x372BB0 VA: 0x180372BB0
    public void Select()
    {
        this.__field_isSelected = true;
        if (this.enableOnSelect == null) return;
        foreach (GameObject go in this.enableOnSelect)
            if (go != null) go.SetActive(true);
    }
    // RVA: 0x372B50 VA: 0x180372B50
    public void Deselect()
    {
        this.__field_isSelected = false;
        if (this.enableOnSelect == null) return;
        foreach (GameObject go in this.enableOnSelect)
            if (go != null) go.SetActive(false);
    }
    // RVA: 0x372C10 VA: 0x180372C10 Slot: 5
    public override void StartHover()
    {
        this.isHovering = true;
    }
    // RVA: 0x372690 VA: 0x180372690 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x372AC0 VA: 0x180372AC0
    public void CanSelect(bool b)
    {
        this.__field_canSelect = b;
        if (this.unselectableOverlay == null) return;
        this.unselectableOverlay.SetActive(!b);
    }
    // RVA: 0x3726A0 VA: 0x1803726A0
    public SelectionGroupToggleSingleButton() : base()
    {
    }
}
