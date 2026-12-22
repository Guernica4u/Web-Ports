// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5041

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyButtonTabs : MyButton
{
    public MaskableGraphic background; // 0x58
    public MaskableGraphic text; // 0x60
    public GameObject associatedContent; // 0x68
    public Color selectedColor; // 0x70
    public Color defaultColor; // 0x80
    [global::System.NonSerialized] public bool selected; // 0x90
    // RVA: 0x555450 VA: 0x180555450
    public void Start()
    {
        object obj4;
        Color color1;
        if (this.selected)
        {
            return;
        }
        GameObject gameObject1 = this.associatedContent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            this.selected = false;
            if (this.background == null)
            {
                obj4 = this.background;
            }
            else
            {
                color1 = this.defaultColor;
                this.background.color = color1;
                this.isHovering = false;
                return;
            }
        }
        else
        {
            GameObject gameObject2 = this.associatedContent;
            if (!(gameObject2 != null))
            {
                this.selected = false;
                if (this.background == null)
                {
                    obj4 = this.background;
                }
                else
                {
                    color1 = this.defaultColor;
                    this.background.color = color1;
                    this.isHovering = false;
                    return;
                }
            }
            else if (this.associatedContent == null)
            {
                obj4 = this.associatedContent;
            }
            else
            {
                this.associatedContent.SetActive(false);
                this.selected = false;
                if (this.background == null)
                {
                    obj4 = this.background;
                }
                else
                {
                    color1 = this.defaultColor;
                    this.background.color = color1;
                    this.isHovering = false;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5552D0 VA: 0x1805552D0
    public void Select()
    {
        object obj4;
        Color color1;
        GameObject gameObject1 = this.associatedContent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            this.selected = true;
            if (this.background == null)
            {
                obj4 = this.background;
            }
            else
            {
                color1 = this.selectedColor;
                this.background.color = color1;
                return;
            }
        }
        else if (this.associatedContent == null)
        {
            obj4 = this.associatedContent;
        }
        else
        {
            this.associatedContent.SetActive(true);
            this.selected = true;
            if (this.background == null)
            {
                obj4 = this.background;
            }
            else
            {
                color1 = this.selectedColor;
                this.background.color = color1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5551E0 VA: 0x1805551E0
    public void Deselect(MyButtonTabs newButton)
    {
        object obj6;
        Color color1;
        GameObject gameObject1 = this.associatedContent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            this.selected = false;
            if (this.background == null)
            {
                obj6 = this.background;
            }
            else
            {
                color1 = this.defaultColor;
                this.background.color = color1;
                this.isHovering = false;
                return;
            }
        }
        else if (newButton == null)
        {
        }
        else
        {
            GameObject gameObject2 = newButton.associatedContent;
            if (!(gameObject2 != null))
            {
                this.selected = false;
                if (this.background == null)
                {
                    obj6 = this.background;
                }
                else
                {
                    color1 = this.defaultColor;
                    this.background.color = color1;
                    this.isHovering = false;
                    return;
                }
            }
            else if (this.associatedContent == null)
            {
                obj6 = this.associatedContent;
            }
            else
            {
                this.associatedContent.SetActive(false);
                this.selected = false;
                if (this.background == null)
                {
                    obj6 = this.background;
                }
                else
                {
                    color1 = this.defaultColor;
                    this.background.color = color1;
                    this.isHovering = false;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x555380 VA: 0x180555380 Slot: 5
    public override void StartHover()
    {
        if (this.selected)
        {
            return;
        }
        float real1 = (this.selectedColor.g - this.defaultColor.g) * 0.5f + this.defaultColor.g;
        float real2 = (this.selectedColor.b - this.defaultColor.b) * 0.5f + this.defaultColor.b;
        float real3 = (this.selectedColor.a - this.defaultColor.a) * 0.5f + this.defaultColor.a;
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        float real4 = (this.selectedColor.r - this.defaultColor.r) * 0.5f + this.defaultColor.r;
        this.background.color = new Color { r = real4, g = real1, b = real2, a = real3 };
        this.isHovering = true;
    }
    // RVA: 0x555540 VA: 0x180555540 Slot: 6
    public override void StopHover()
    {
        if (!(this.selected))
        {
            if (this.background == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.defaultColor;
            this.background.color = color1;
        }
        this.isHovering = false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonTabs() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
