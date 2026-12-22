// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5038

using System;

using static __SharedBodyStubs;

public partial class MyButtonSettingLanguage : MyButton
{
    // RVA: 0x5544E0 VA: 0x1805544E0 Slot: 5
    public override void StartHover()
    {
        NotImplementedException notImplementedException1 = new NotImplementedException();
        throw notImplementedException1;
    }
    // RVA: 0x554520 VA: 0x180554520 Slot: 6
    public override void StopHover()
    {
        NotImplementedException notImplementedException1 = new NotImplementedException();
        throw notImplementedException1;
    }
    // RVA: 0x5544A0 VA: 0x1805544A0 Slot: 7
    public override void OnClick()
    {
        NotImplementedException notImplementedException1 = new NotImplementedException();
        throw notImplementedException1;
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonSettingLanguage() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
