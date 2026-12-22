using System.Collections;
using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5033

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyButtonNormal : MyButton
{
    public MaskableGraphic background; // 0x58
    public Color defaultColor; // 0x60
    public Color hoverColor; // 0x70
    [global::System.NonSerialized] public bool colorInited; // 0x80
    // RVA: 0x552DE0 VA: 0x180552DE0 Slot: 5
    public override void StartHover()
    {
        Color color1 = this.hoverColor;
        this.SetColor(color1);
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.hoverColor;
        this.background.color = color1;
        this.isHovering = true;
    }
    // RVA: 0x552E40 VA: 0x180552E40 Slot: 6
    public override void StopHover()
    {
        Color color1 = this.defaultColor;
        this.SetColor(color1);
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.defaultColor;
        this.background.color = color1;
        this.isHovering = false;
    }
    // RVA: 0x552CE0 VA: 0x180552CE0
    public void SetColor(Color c)
    {
        if (!this.colorInited)
        {
            this.defaultColor = c;
            this.colorInited = true;
            this.hoverColor = Color.LerpUnclamped(c, Color.black, 0.2f);
        }
        this.background.color = c;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonNormal() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
