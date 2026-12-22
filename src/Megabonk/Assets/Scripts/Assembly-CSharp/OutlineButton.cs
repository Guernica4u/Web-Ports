// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4998

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class OutlineButton : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
    public RawImage outline; // 0x20
    // RVA: 0x5564E0 VA: 0x1805564E0 Slot: 4
    public void OnSelect(BaseEventData eventData)
    {
        if (this.outline == null)
        {
            throw new NullReferenceException();
        }
        this.outline.enabled = true; return;
    }
    // RVA: 0x5564B0 VA: 0x1805564B0 Slot: 5
    public void OnDeselect(BaseEventData eventData)
    {
        if (this.outline == null)
        {
            throw new NullReferenceException();
        }
        this.outline.enabled = false; return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public OutlineButton() : base()
    {
        {} return;
    }
}
