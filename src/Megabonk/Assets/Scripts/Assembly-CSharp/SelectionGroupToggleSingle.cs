using UnityEngine.EventSystems;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5106

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SelectionGroupToggleSingle : MonoBehaviour
{
    public Action<SelectionGroupToggleSingleButton> A_ButtonSelected; // 0x20
    public int startIndex; // 0x28
    public bool canSelectMultiple; // 0x2c
    public bool canSelectNothing; // 0x2d
    public bool selectDefaultOnAwake; // 0x2e
    [global::System.NonSerialized] public SelectionGroupToggleSingleButton lastButton; // 0x30
    [global::System.NonSerialized] public List<SelectionGroupToggleSingleButton> buttons; // 0x38
    [global::System.NonSerialized] public List<SelectionGroupToggleSingleButton> __field_selectedButtons; // 0x40
    [global::System.NonSerialized] public HashSet<SelectionGroupToggleSingleButton> registeredButtons; // 0x48
    public List<SelectionGroupToggleSingleButton> selectedButtons
    {
        // RVA: 0x53F1E0 VA: 0x18053F1E0
        get
        {
            return this.__field_selectedButtons;
        }
        // RVA: 0x53F1F0 VA: 0x18053F1F0
        set
        {
            this.__field_selectedButtons = value;
        }
    }
    // RVA: 0x578F00 VA: 0x180578F00
    public void Awake()
    {
        List<SelectionGroupToggleSingleButton> list12;
        this.FindButtons();
        List<SelectionGroupToggleSingleButton> list11 = new List<SelectionGroupToggleSingleButton>();
        this.__field_selectedButtons = list11;
        if (this.canSelectNothing)
        {
            return;
        }
        if (this.buttons == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.buttons)._size <= 0)
        {
            list12 = this.buttons;
            return;
        }
        if (!this.selectDefaultOnAwake)
        {
            list12 = this.buttons;
            return;
        }
        int num1 = this.startIndex;
        this.ForceSelect(num1);
    }
    // RVA: 0x579670 VA: 0x180579670
    public void OnTransformChildrenChanged()
    {
        this.FindButtons(); return;
    }
    // RVA: 0x579060 VA: 0x180579060
    public void FindButtons()
    {
        this.buttons = this.GetComponentsInChildren<SelectionGroupToggleSingleButton>().ToList();
        if (this.registeredButtons == null) this.registeredButtons = new HashSet<SelectionGroupToggleSingleButton>();
        foreach (SelectionGroupToggleSingleButton b in this.buttons)
        {
            if (this.registeredButtons.Contains(b)) continue;
            this.registeredButtons.Add(b);
            Button button = b.GetComponent<Button>();
            if (button != null && button.onClick != null) button.onClick.AddListener(() => this.OnButtonSelect(b));
            if (b != this.lastButton) b.Deselect();
        }
    }
    // RVA: 0x579680 VA: 0x180579680
    public void SelectButton(SelectionGroupToggleSingleButton btn)
    {
        if (btn == null) return;
        btn.Select();
        if (this.__field_selectedButtons == null) return;
        this.__field_selectedButtons.Add(btn);
        this.lastButton = btn;
    }
    // RVA: 0x578FC0 VA: 0x180578FC0
    public void DeselectButton(SelectionGroupToggleSingleButton btn)
    {
        if (btn == null) return;
        btn.Deselect();
        if (this.__field_selectedButtons != null) this.__field_selectedButtons.Remove(btn);
    }
    // RVA: 0x579750 VA: 0x180579750
    public void SetNone()
    {
        if (this.__field_selectedButtons == null) return;
        foreach (SelectionGroupToggleSingleButton b in this.__field_selectedButtons)
            if (b != null) b.Deselect();
        this.__field_selectedButtons = new List<SelectionGroupToggleSingleButton>();
    }
    // RVA: 0x5795B0 VA: 0x1805795B0
    public void OnButtonSelect(SelectionGroupToggleSingleButton newBtn)
    {
        if (newBtn == null || !newBtn.__field_canSelect) return;
        if (this.canSelectMultiple)
        {
            if (!newBtn.__field_isSelected) this.SelectButton(newBtn);
            else if (this.canSelectNothing) this.DeselectButton(newBtn);
            else if (this.__field_selectedButtons != null && this.__field_selectedButtons.Count > 1) this.DeselectButton(newBtn);
        }
        else if (!newBtn.__field_isSelected)
        {
            this.DeselectButton(this.lastButton);
            this.SelectButton(newBtn);
        }
        else if (this.canSelectNothing)
        {
            this.DeselectButton(newBtn);
        }
        if (this.A_ButtonSelected != null) this.A_ButtonSelected(newBtn);
    }
    // RVA: 0x579450 VA: 0x180579450
    public SelectionGroupToggleSingleButton GetButton(int index)
    {
        if (index < 0 || this.buttons == null) return null;
        if (index >= this.buttons.Count) return null;
        return this.buttons[index];
    }
    // RVA: 0x579350 VA: 0x180579350
    public void ForceSelect(int index)
    {
        if (this.buttons == null) return;
        if (index < 0 || index >= this.buttons.Count) return;
        SelectionGroupToggleSingleButton btn = this.buttons[index];
        if (btn == null || !btn.__field_canSelect) return;
        if (this.canSelectMultiple)
        {
            if (!btn.__field_isSelected) this.SelectButton(btn);
            else if (this.canSelectNothing) this.DeselectButton(btn);
            else if (this.__field_selectedButtons != null && this.__field_selectedButtons.Count > 1) this.DeselectButton(btn);
        }
        else if (!btn.__field_isSelected)
        {
            this.DeselectButton(this.lastButton);
            this.SelectButton(btn);
        }
        else if (this.canSelectNothing)
        {
            this.DeselectButton(btn);
        }
        if (this.A_ButtonSelected != null) this.A_ButtonSelected(btn);
    }
    // RVA: 0x5794D0 VA: 0x1805794D0
    public int GetSelectedIndex()
    {
        if (this.buttons == null) return 0;
        for (int i = 0; i < this.buttons.Count; i++)
            if (this.lastButton == this.buttons[i]) return i;
        return 0;
    }
    // RVA: 0x5798B0 VA: 0x1805798B0
    public SelectionGroupToggleSingle() : base()
    {
        this.selectDefaultOnAwake = true;
        List<SelectionGroupToggleSingleButton> list11 = new List<SelectionGroupToggleSingleButton>();
        this.buttons = list11;
        HashSet<SelectionGroupToggleSingleButton> hashSet11 = new HashSet<SelectionGroupToggleSingleButton>();
        this.registeredButtons = hashSet11;
        {} return;
    }

    public sealed partial class __c__DisplayClass14_0
    {
        public SelectionGroupToggleSingleButton b; // 0x10
        public SelectionGroupToggleSingle __4__this; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass14_0() : base()
        {
        }
        // RVA: 0x379700 VA: 0x180379700
        public void _FindButtons_b__0()
        {
            if (this.__4__this == null)
            {
                throw new NullReferenceException();
            }
            (this.__4__this).OnButtonSelect(this.b); return;
        }
    }
}
