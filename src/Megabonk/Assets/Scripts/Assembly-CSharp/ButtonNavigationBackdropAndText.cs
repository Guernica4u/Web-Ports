using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5110

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ButtonNavigationBackdropAndText : MonoBehaviour, IButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    public MaskableGraphic overlay; // 0x20
    public MaskableGraphic overlay_disabled; // 0x28
    public MaskableGraphic text; // 0x30
    public GameObject associatedContent; // 0x38
    public bool isTabSelectable; // 0x40
    public float overlayMultiplier; // 0x44
    [global::System.NonSerialized] public Vector3 desiredScale; // 0x48
    [global::System.NonSerialized] public Color textDefaultColor; // 0x54
    [global::System.NonSerialized] public Color textSelectedColor; // 0x64
    [global::System.NonSerialized] public Color c_overlayDefault; // 0x74
    [global::System.NonSerialized] public Color c_overlayHover; // 0x84
    [global::System.NonSerialized] public Color c_overlaySelected; // 0x94
    [global::System.NonSerialized] public bool selected; // 0xa4
    [global::System.NonSerialized] public Button button; // 0xa8
    // RVA: 0x365560 VA: 0x180365560 Slot: 4
    public void Select()
    {
        if (this.associatedContent != null) this.associatedContent.SetActive(true);
        if (!this.isTabSelectable) return;
        this.selected = true;
        this.text.color = this.textSelectedColor * this.overlayMultiplier;
        this.overlay.color = this.c_overlaySelected;
    }
    // RVA: 0x365020 VA: 0x180365020 Slot: 5
    public void Deselect(IButton newButton)
    {
        unsafe
        {
            object obj6;
            Color color1;
            GameObject gameObject1 = this.associatedContent;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 != null))
            {
                this.selected = false;
                if (this.text == null)
                {
                    obj6 = this.text;
                }
                else
                {
                    color1 = this.textDefaultColor;
                    this.text.color = color1;
                    if (this.overlay == null)
                    {
                        obj6 = this.overlay;
                    }
                    else
                    {
                        color1 = this.c_overlayDefault;
                        this.overlay.color = color1;
                        return;
                    }
                }
            }
            else if (newButton == null)
            {
            }
            else
            {
                Type type1 = newButton.GetType();
                UnityEngine.Object object1 = newButton.GetAssociatedContent();
                if (!(object1 != null))
                {
                    this.selected = false;
                    if (this.text == null)
                    {
                        obj6 = this.text;
                    }
                    else
                    {
                        color1 = this.textDefaultColor;
                        this.text.color = color1;
                        if (this.overlay == null)
                        {
                            obj6 = this.overlay;
                        }
                        else
                        {
                            color1 = this.c_overlayDefault;
                            this.overlay.color = color1;
                            return;
                        }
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
                    if (this.text == null)
                    {
                        obj6 = this.text;
                    }
                    else
                    {
                        color1 = this.textDefaultColor;
                        this.text.color = color1;
                        if (this.overlay == null)
                        {
                            obj6 = this.overlay;
                        }
                        else
                        {
                            color1 = this.c_overlayDefault;
                            this.overlay.color = color1;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x365310 VA: 0x180365310 Slot: 6
    public Button GetButton()
    {
        Button button1 = this.button;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (button1 == null)
        {
            Button button2 = (((Component)this)).GetComponent<Button>();
            this.button = button2;
        }
        return this.button;
    }
    // RVA: 0x365300 VA: 0x180365300 Slot: 7
    public GameObject GetAssociatedContent()
    {
        return this.associatedContent;
    }
    // RVA: 0x3653E0 VA: 0x1803653E0 Slot: 8
    public bool IsTabSelectable()
    {
        return this.isTabSelectable;
    }
    // RVA: 0x3653F0 VA: 0x1803653F0 Slot: 11
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (this.selected)
        {
            return;
        }
        float real1 = this.overlayMultiplier * this.c_overlayHover.a;
        float real2 = this.overlayMultiplier * this.c_overlayHover.r;
        float real3 = this.overlayMultiplier * this.c_overlayHover.g;
        float real4 = this.overlayMultiplier * this.c_overlayHover.b;
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        this.overlay.color = new Color { r = real2, g = real3, b = real4, a = real1 };
        float real9 = (Vector3.one * 1.05f).x;
        float real10 = Vector3.one.y * 1.05f;
        float real11 = (Vector3.one * 1.05f).y;
        this.desiredScale.x = real9;
        this.desiredScale.y = real10;
        float real12 = Vector3.one.z * 1.05f;
        this.desiredScale.z = real12;
    }
    // RVA: 0x3654E0 VA: 0x1803654E0 Slot: 12
    public void OnPointerExit(PointerEventData eventData)
    {
        if (this.selected)
        {
            return;
        }
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.c_overlayDefault;
        this.overlay.color = color1;
        this.desiredScale.x = Vector3.one.x;
        this.desiredScale.y = Vector3.one.y;
        float real1 = Vector3.one.z;
        this.desiredScale.z = real1;
        Vector3 vector31 = Vector3.one;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 13
    public void OnPointerClick(PointerEventData eventData)
    {
    }
    // RVA: 0x365670 VA: 0x180365670
    public void Update()
    {
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            Vector3 vector31 = transform2.localScale;
            float real1 = vector31.y;
            float real2 = vector31.z;
            float real3 = this.desiredScale.x;
            float real4 = this.desiredScale.y;
            float real5 = this.desiredScale.z;
            float real6 = vector31.x;
            float real7 = Time.deltaTime;
            float real8 = (0f > real7 * 18.0f) == true ? 0f : ((real7 * 18.0f) > (1.0f)) == false ? real7 * 18.0f : 1.0f;
            if (transform1 != null)
            {
                transform1.localScale = new Vector3 { x = (real3 - real6) * real8 + real6, y = (real4 - real1) * real8 + real1, z = (real5 - real2) * real8 + real2 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x365260 VA: 0x180365260 Slot: 9
    public void Enable()
    {
        Button button1 = this.GetButton();
        if (button1 != null)
        {
            button1.interactable = true;
            MaskableGraphic maskableGraphic1 = this.overlay_disabled;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!((bool)((UnityEngine.Object)(maskableGraphic1))))
            {
                return;
            }
            if (this.overlay_disabled == null)
            {
                MaskableGraphic maskableGraphic2 = this.overlay_disabled;
            }
            else
            {
                this.overlay_disabled.enabled = false; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3651C0 VA: 0x1803651C0 Slot: 10
    public void Disable()
    {
        Button button1 = this.GetButton();
        if (button1 != null)
        {
            button1.interactable = false;
            MaskableGraphic maskableGraphic1 = this.overlay_disabled;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!((bool)((UnityEngine.Object)(maskableGraphic1))))
            {
                return;
            }
            if (this.overlay_disabled == null)
            {
                MaskableGraphic maskableGraphic2 = this.overlay_disabled;
            }
            else
            {
                this.overlay_disabled.enabled = true; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3653B0 VA: 0x1803653B0
    public bool IsEnabled()
    {
        Button button1 = this.GetButton();
        if (button1 == null)
        {
            throw new NullReferenceException();
        }
        bool flag1 = button1.interactable;
        return flag1;
    }
    // RVA: 0x3657B0 VA: 0x1803657B0
    public ButtonNavigationBackdropAndText() : base()
    {
        unsafe
        {
            this.isTabSelectable = true;
            this.overlayMultiplier = 1.0f;
            this.desiredScale.x = Vector3.one.x;
            this.desiredScale.y = Vector3.one.y;
            float real1 = Vector3.one.z;
            this.desiredScale.z = real1;
            this.textDefaultColor.r = 1.0f;
            this.textDefaultColor.g = 1.0f;
            this.textDefaultColor.b = 1.0f;
            { this.textDefaultColor.a = 1f; this.textSelectedColor.r = default; }
            this.textSelectedColor.g = 1.0f;
            this.textSelectedColor.b = 1.0f;
            { this.textSelectedColor.a = 1f; this.c_overlayDefault.r = default; }
            this.c_overlayDefault.g = default;
            this.c_overlayDefault.b = default;
            { this.c_overlayDefault.a = default; this.c_overlayHover.r = default; }
            this.c_overlayHover.g = default;
            this.c_overlayHover.b = default;
            { this.c_overlayHover.a = 0.25f; this.c_overlaySelected.r = default; }
            this.c_overlaySelected.g = default;
            this.c_overlaySelected.b = default;
            this.c_overlaySelected.a = 0.6f;
            {} return;
        }
    }
}
