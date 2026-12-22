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
        if (this.enableOnSelect != null)
        {
            goto L_180372c09;
        }
        GameObject[] gameObjectArray1 = this.enableOnSelect;
        L_180372c08:
        throw new NullReferenceException();
        L_180372c09:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.enableOnSelect;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            num1 += 1;
        }
        return;
        L_180372c02:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x372B50 VA: 0x180372B50
    public void Deselect()
    {
        this.__field_isSelected = false;
        if (this.enableOnSelect != null)
        {
            goto L_180372ba9;
        }
        GameObject[] gameObjectArray1 = this.enableOnSelect;
        L_180372ba8:
        throw new NullReferenceException();
        L_180372ba9:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.enableOnSelect;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            num1 += 1;
        }
        return;
        L_180372ba2:
        throw new IndexOutOfRangeException();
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
        GameObject gameObject1 = this.unselectableOverlay;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            return;
        }
        GameObject gameObject2 = this.unselectableOverlay;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(!(b));
    }
    // RVA: 0x3726A0 VA: 0x1803726A0
    public SelectionGroupToggleSingleButton() : base()
    {
    }
}
