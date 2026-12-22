// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5159

using System;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

public partial class ToolTipObject : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    public string text; // 0x20
    [global::System.NonSerialized] public float hoverTimeForShow; // 0x28
    [global::System.NonSerialized] public float startedHoveringTime; // 0x2c
    [global::System.NonSerialized] public bool hovering; // 0x30
    [global::System.NonSerialized] public bool showed; // 0x31
    // RVA: 0x392840 VA: 0x180392840 Slot: 4
    public void OnPointerEnter(PointerEventData eventData)
    {
        bool flag1 = string.IsNullOrWhiteSpace(this.text);
        if (!(flag1))
        {
            if (this.hovering == flag1)
            {
                this.hovering = true;
                this.showed = false;
                float real1 = Time.time;
                this.startedHoveringTime = real1;
            }
        }
    }
    // RVA: 0x392880 VA: 0x180392880
    public void Update()
    {
        if (!this.hovering)
        {
            return;
        }
        if (this.showed)
        {
            return;
        }
        float real1 = Time.time;
        float real2 = real1 - this.startedHoveringTime;
        if (((real2) > (this.hoverTimeForShow)) == false)
        {
            return;
        }
        this.showed = true;
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.SetTip(this.text); return;
    }
    // RVA: 0x3927D0 VA: 0x1803927D0 Slot: 5
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!(this.hovering))
        {
            if (!this.showed)
            {
                return;
            }
        }
        this.hovering = false;
        this.showed = false;
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x3927D0 VA: 0x1803927D0
    public void CloseTooltip()
    {
        if (!(this.hovering))
        {
            if (!this.showed)
            {
                return;
            }
        }
        this.hovering = false;
        this.showed = false;
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x3927D0 VA: 0x1803927D0
    public void OnDisable()
    {
        if (!(this.hovering))
        {
            if (!this.showed)
            {
                return;
            }
        }
        this.hovering = false;
        this.showed = false;
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x392900 VA: 0x180392900
    public ToolTipObject() : base()
    {
        this.hoverTimeForShow = 0.25f;
        {} return;
    }
}
