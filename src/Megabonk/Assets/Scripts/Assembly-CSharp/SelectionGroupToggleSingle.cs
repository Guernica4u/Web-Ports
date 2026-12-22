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
        SelectionGroupToggleSingleButton[] valueArray1 = this.GetComponentsInChildren<SelectionGroupToggleSingleButton>();
        List<SelectionGroupToggleSingleButton> list11 = Enumerable.ToList<SelectionGroupToggleSingleButton>(valueArray1);
        this.buttons = list11;
        if (this.buttons == null)
        {
            throw new NullReferenceException();
        }
        List<SelectionGroupToggleSingleButton>.Enumerator list12 = this.buttons.GetEnumerator();
        List<SelectionGroupToggleSingleButton>.Enumerator list13 = list12;
        ;
        long num1 = 0;
        object obj6 = null;
        try
        {
            while (true)
            {
                if (!(list13.MoveNext()))
                {
                    break;
                }
                SelectionGroupToggleSingle.__c__DisplayClass14_0 obj7 = new SelectionGroupToggleSingle.__c__DisplayClass14_0();
                if (obj7 == null)
                {
                    throw new NullReferenceException();
                }
                obj7.__4__this = this;
                obj7.b = list13.Current;
                if (this.registeredButtons == null)
                {
                    throw new NullReferenceException();
                }
                if (!(this.registeredButtons.Contains(obj7.b)))
                {
                    if (this.registeredButtons == null)
                    {
                        throw new NullReferenceException();
                    }
                    bool flag3 = this.registeredButtons.Add(obj7.b);
                    if (obj7.b == null)
                    {
                        throw new NullReferenceException();
                    }
                    Button button1 = obj7.b.GetComponent<Button>();
                    if (button1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Button.ButtonClickedEvent buttonClickedEvent1 = button1.onClick;
                    UnityAction unityAction1 = new UnityAction(obj7._FindButtons_b__0);
                    if (buttonClickedEvent1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    buttonClickedEvent1.AddListener(unityAction1);
                    SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = obj7.b;
                    SelectionGroupToggleSingleButton selectionGroupToggleSingleButton2 = this.lastButton;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (selectionGroupToggleSingleButton1 != selectionGroupToggleSingleButton2)
                    {
                        if (obj7.b == null)
                        {
                            throw new NullReferenceException();
                        }
                        obj7.b.Deselect();
                    }
                }
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list13.Dispose();
        return;
        L_180579313:
        throw new NullReferenceException();
        L_180579319:
        throw new NullReferenceException();
        L_18057931e:
        throw new NullReferenceException();
        L_180579323:
        throw new NullReferenceException();
        L_180579328:
        throw new NullReferenceException();
        L_18057932d:
        throw new NullReferenceException();
        L_180579332:
        throw new NullReferenceException();
    }
    // RVA: 0x579680 VA: 0x180579680
    public void SelectButton(SelectionGroupToggleSingleButton btn)
    {
        if (btn != null)
        {
            btn.Select();
            List<SelectionGroupToggleSingleButton> list11 = this.__field_selectedButtons;
            if (list11 != null)
            {
                object obj4 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    object obj5 = global::WebPort.Raw.L(list11)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num2] = btn;
                    }
                    else
                    {
                        list11.Add(btn);
                    }
                    this.lastButton = btn;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x578FC0 VA: 0x180578FC0
    public void DeselectButton(SelectionGroupToggleSingleButton btn)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (btn == null)
        {
            return;
        }
        if (btn != null)
        {
            btn.Deselect();
            List<SelectionGroupToggleSingleButton> list11 = this.__field_selectedButtons;
            if (list11 != null)
            {
                bool flag2 = list11.Remove(btn);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x579750 VA: 0x180579750
    public void SetNone()
    {
        SelectionGroupToggleSingle selectionGroupToggleSingle2;
        SelectionGroupToggleSingle selectionGroupToggleSingle1 = this;
        if (this.__field_selectedButtons == null)
        {
            return;
        }
        List<SelectionGroupToggleSingleButton>.Enumerator list11 = (this.__field_selectedButtons).GetEnumerator();
        List<SelectionGroupToggleSingleButton>.Enumerator list12 = list11;
        long num1 = 0;
        object obj7 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.Deselect();
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            selectionGroupToggleSingle2 = selectionGroupToggleSingle1;
        }
        list12.Dispose();
        selectionGroupToggleSingle2 = this;
        List<SelectionGroupToggleSingleButton> list13 = new List<SelectionGroupToggleSingleButton>();
        selectionGroupToggleSingle2.__field_selectedButtons = list13;
        return;
        L_180579895:
        throw new NullReferenceException();
    }
    // RVA: 0x5795B0 VA: 0x1805795B0
    public void OnButtonSelect(SelectionGroupToggleSingleButton newBtn)
    {
        unsafe
        {
            if (newBtn != null)
            {
                goto L_18057966a;
            }
            L_180579669:
            throw new NullReferenceException();
            L_18057966a:
            if (!(newBtn.__field_canSelect))
            {
                return;
            }
            bool flag1 = this.canSelectMultiple;
            bool flag2 = newBtn.__field_isSelected;
            if (flag1)
            {
                if (!flag2)
                {
                    this.SelectButton(newBtn);
                }
                else if (this.canSelectNothing)
                {
                    this.DeselectButton(newBtn);
                }
                else
                {
                    List<SelectionGroupToggleSingleButton> list11 = this.__field_selectedButtons;
                    if (list11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(global::WebPort.Raw.L((this.__field_selectedButtons))._size <= 1))
                    {
                        this.DeselectButton(newBtn);
                    }
                }
            }
            else if (!flag2)
            {
                this.DeselectButton(this.lastButton);
                this.SelectButton(newBtn);
            }
            else if (this.canSelectNothing)
            {
                this.DeselectButton(newBtn);
            }
            if (this.A_ButtonSelected == null)
            {
                Action<SelectionGroupToggleSingleButton> action11 = this.A_ButtonSelected;
                return;
            }
            this.A_ButtonSelected.Invoke(newBtn);
            return;
        }
    }
    // RVA: 0x579450 VA: 0x180579450
    public SelectionGroupToggleSingleButton GetButton(int index)
    {
        if (index < 0)
        {
            return null;
        }
        if (this.buttons == null)
        {
            throw new NullReferenceException();
        }
        if (index >= global::WebPort.Raw.L(this.buttons)._size)
        {
            List<SelectionGroupToggleSingleButton> list11 = this.buttons;
            return null;
        }
        return this.buttons[index];
    }
    // RVA: 0x579350 VA: 0x180579350
    public void ForceSelect(int index)
    {
        unsafe
        {
            if (this.buttons != null)
            {
                goto L_180579443;
            }
            List<SelectionGroupToggleSingleButton> list11 = this.buttons;
            L_180579442:
            throw new NullReferenceException();
            L_180579443:
            SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = this.buttons[index];
            if (selectionGroupToggleSingleButton1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(selectionGroupToggleSingleButton1.__field_canSelect))
            {
                return;
            }
            bool flag1 = this.canSelectMultiple;
            bool flag2 = selectionGroupToggleSingleButton1.__field_isSelected;
            if (flag1)
            {
                if (!flag2)
                {
                    this.SelectButton(selectionGroupToggleSingleButton1);
                }
                else if (this.canSelectNothing)
                {
                    this.DeselectButton(selectionGroupToggleSingleButton1);
                }
                else
                {
                    List<SelectionGroupToggleSingleButton> list12 = this.__field_selectedButtons;
                    if (list12 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(global::WebPort.Raw.L((this.__field_selectedButtons))._size <= 1))
                    {
                        this.DeselectButton(selectionGroupToggleSingleButton1);
                    }
                }
            }
            else if (!flag2)
            {
                this.DeselectButton(this.lastButton);
                this.SelectButton(selectionGroupToggleSingleButton1);
            }
            else if (this.canSelectNothing)
            {
                this.DeselectButton(selectionGroupToggleSingleButton1);
            }
            if (this.A_ButtonSelected == null)
            {
                var obj6 = this.A_ButtonSelected;
                return;
            }
            this.A_ButtonSelected.Invoke(selectionGroupToggleSingleButton1);
            return;
        }
    }
    // RVA: 0x5794D0 VA: 0x1805794D0
    public int GetSelectedIndex()
    {
        if (this.buttons != null)
        {
            int num1 = 0;
            while (true)
            {
                int num2;
                if (num1 >= global::WebPort.Raw.L(this.buttons)._size)
                {
                    num2 = 0;
                    return num2;
                }
                if (this.buttons == null)
                {
                    var obj7 = this.buttons;
                    break;
                }
                SelectionGroupToggleSingleButton selectionGroupToggleSingleButton1 = this.lastButton;
                SelectionGroupToggleSingleButton selectionGroupToggleSingleButton2 = this.buttons[num1];
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (selectionGroupToggleSingleButton1 == selectionGroupToggleSingleButton2)
                {
                    num2 = num1;
                    return num1;
                }
                if (this.buttons == null)
                {
                    break;
                }
                num1 += 1;
            }
        }
        throw new NullReferenceException();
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
