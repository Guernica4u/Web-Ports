// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5039

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonSettingRes : MyButton
{
    public MaskableGraphic background; // 0x58
    public Color defaultColor; // 0x60
    public Color hoverColor; // 0x70
    public static Action A_Clicked; // static @0x0
    // RVA: 0x5545B0 VA: 0x1805545B0 Slot: 5
    public override void StartHover()
    {
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.hoverColor;
        this.background.color = color1;
        this.isHovering = true;
    }
    // RVA: 0x5545F0 VA: 0x1805545F0 Slot: 6
    public override void StopHover()
    {
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.defaultColor;
        this.background.color = color1;
        this.isHovering = false;
    }
    // RVA: 0x554560 VA: 0x180554560 Slot: 7
    public override void OnClick()
    {
        unsafe
        {
            Action action1 = MyButtonSettingRes.A_Clicked;
            if (action1 == null)
            {
                return;
            }
            action1.Invoke();
            return;
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonSettingRes() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
