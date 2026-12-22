// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5031

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyButtonHat : MyButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    public HatSelectionPopupWindow hatSelectionPopupWindow; // 0x58
    public RawImage background; // 0x60
    public Color defaultColor; // 0x68
    public Color selectedColor; // 0x78
    public RawImage i_hatIcon; // 0x88
    public Texture noHatTexture; // 0x90
    public HatData hatData; // 0x98
    // RVA: 0x552A40 VA: 0x180552A40 Slot: 5
    public override void StartHover()
    {
        HatSelectionPopupWindow hatSelectionPopupWindow1 = this.hatSelectionPopupWindow;
        this.isHovering = true;
        if (hatSelectionPopupWindow1 == null)
        {
            throw new NullReferenceException();
        }
        hatSelectionPopupWindow1.HoverButton(this.hatData); return;
    }
    // RVA: 0x372690 VA: 0x180372690 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
    }
    // RVA: 0x5528F0 VA: 0x1805528F0 Slot: 7
    public override void OnClick()
    {
        HatSelectionPopupWindow hatSelectionPopupWindow1 = this.hatSelectionPopupWindow;
        if (hatSelectionPopupWindow1 == null)
        {
            throw new NullReferenceException();
        }
        hatSelectionPopupWindow1.ClickButton(this.hatData); return;
    }
    // RVA: 0x552970 VA: 0x180552970
    public void Set(HatData hatData)
    {
        RawImage rawImage1;
        RawImage rawImage2;
        Texture texture1;
        this.hatData = hatData;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (hatData == null)
        {
            if (this.i_hatIcon == null)
            {
                throw new NullReferenceException();
            }
            rawImage2 = this.i_hatIcon;
            texture1 = this.noHatTexture;
        }
        else
        {
            if (hatData == null)
            {
                throw new NullReferenceException();
            }
            RawImage rawImage3 = this.i_hatIcon;
            Texture texture2 = hatData.GetIcon();
            if (rawImage3 == null)
            {
                throw new NullReferenceException();
            }
            rawImage2 = rawImage3;
            texture1 = texture2;
        }
        rawImage2.texture = texture1; return;
    }
    // RVA: 0x552920 VA: 0x180552920
    public void SetSelected(bool selected)
    {
        Color color1 = !selected ? this.defaultColor : this.selectedColor;
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        this.background.color = color1;
    }
    // RVA: 0x390350 VA: 0x180390350 Slot: 8
    public void OnPointerEnter(PointerEventData eventData)
    {
        this.StartHover();
    }
    // RVA: 0x38A760 VA: 0x18038A760 Slot: 9
    public void OnPointerExit(PointerEventData eventData)
    {
        this.StopHover();
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonHat() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
