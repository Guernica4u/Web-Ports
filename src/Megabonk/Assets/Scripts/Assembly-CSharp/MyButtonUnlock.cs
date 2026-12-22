// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5043

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonUnlock : MyButtonNormal
{
    public UnlockContainer unlockContainer; // 0x88
    public static Action<UnlockContainer> A_Clicked; // static @0x0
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
    // RVA: 0x555590 VA: 0x180555590 Slot: 7
    public override void OnClick()
    {
        unsafe
        {
            float real1 = Time.time;
            if ((this.selectedAtTime > real1 - 0.15f) == true)
            {
                return;
            }
            Action<UnlockContainer> action11 = MyButtonUnlock.A_Clicked;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this.unlockContainer);
            return;
        }
    }
    // RVA: 0x555610 VA: 0x180555610
    public void Update()
    {
        float real2;
        base.Update();
        float real1 = Time.time;
        if ((this.selectedAtTime > real1 - 0.05f) == true)
        {
            real2 = this.selectedAtTime;
            return;
        }
        if (!this.isHovering)
        {
            real2 = this.selectedAtTime;
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (!(MyInputManager.GetButtonDown(MyInputManager.UISubmit)))
        {
            return;
        }
        if (this.unlockContainer == null)
        {
            throw new NullReferenceException();
        }
        this.unlockContainer.ToggleActivation(); return;
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonUnlock() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
