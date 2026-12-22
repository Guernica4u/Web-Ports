// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5098

using System;
using UnityEngine;

using static __RawAddr;

public partial class MyButtonToggle : MyButton
{
    public Action<bool> A_Toggled; // 0x58
    public GameObject toggleIcon; // 0x60
    // RVA: 0x5746E0 VA: 0x1805746E0
    public void Set(bool on)
    {
        if (this.toggleIcon == null)
        {
            throw new NullReferenceException();
        }
        this.toggleIcon.SetActive(on); return;
    }
    // RVA: 0x558BC0 VA: 0x180558BC0
    public bool IsOn()
    {
        if (this.toggleIcon == null)
        {
            throw new NullReferenceException();
        }
        return this.toggleIcon.activeInHierarchy; /* tail */
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void StartHover()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void StopHover()
    {
    }
    // RVA: 0x574670 VA: 0x180574670 Slot: 7
    public override void OnClick()
    {
        unsafe
        {
            if (this.toggleIcon != null)
            {
                GameObject gameObject1 = this.toggleIcon;
                bool flag1 = this.toggleIcon.activeInHierarchy;
                gameObject1.SetActive(!(flag1));
                if (this.A_Toggled == null)
                {
                    Action<bool> action11 = this.A_Toggled;
                    return;
                }
                if (this.toggleIcon == null)
                {
                    Action<bool> action12 = this.A_Toggled;
                }
                else
                {
                    Action<bool> action13 = this.A_Toggled;
                    bool flag2 = this.toggleIcon.activeInHierarchy;
                    action13.Invoke(flag2);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x56B6E0 VA: 0x18056B6E0
    public MyButtonToggle() : base()
    {
    }
}
