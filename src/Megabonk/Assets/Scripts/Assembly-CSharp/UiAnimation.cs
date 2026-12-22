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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4933

using Assets.Scripts.UI.Animation;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UiAnimation : MonoBehaviour
{
    public MaskableGraphic element; // 0x20
    [global::System.NonSerialized] public MaskableGraphic[] subElements; // 0x28
    [global::System.NonSerialized] public bool checkedChildren; // 0x30
    [global::System.NonSerialized] public float scaleTarget; // 0x34
    [global::System.NonSerialized] public float scaleTimer; // 0x38
    [global::System.NonSerialized] public float scaleTimespan; // 0x3c
    [global::System.NonSerialized] public float fromScale; // 0x40
    [global::System.NonSerialized] public EEasing scaleEasing; // 0x44
    // RVA: 0x52D1A0 VA: 0x18052D1A0
    public void Awake()
    {
        MaskableGraphic[] valueArray1 = this.GetComponentsInChildren<MaskableGraphic>();
        this.subElements = valueArray1;
    }
    // RVA: 0x52D1F0 VA: 0x18052D1F0
    public void CheckSubElements()
    {
        if (this.checkedChildren)
        {
            return;
        }
        this.checkedChildren = true;
        MaskableGraphic[] valueArray1 = this.GetComponentsInChildren<MaskableGraphic>();
        this.subElements = valueArray1;
    }
    // RVA: 0x52D250 VA: 0x18052D250
    public void CrossFadeAndScaleIn(float time, EEasing easing = (EEasing)0)
    {
        // The machine code checks/collects the children before each of the two fades.
        this.CheckSubElements();
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(0f, 0f, true);
        this.CheckSubElements();
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(1f, time, true);
        this.Scale(0f, 0f, easing);
        this.Scale(1f, time, easing);
    }
    // RVA: 0x52D550 VA: 0x18052D550
    public void ScaleIn(float time, EEasing easing = (EEasing)0)
    {
        if (!(this.checkedChildren))
        {
            this.checkedChildren = true;
            MaskableGraphic[] valueArray1 = this.GetComponentsInChildren<MaskableGraphic>();
            this.subElements = valueArray1;
        }
        this.Scale(0f, 0f, easing);
        this.Scale(1.0f, time, easing);
    }
    // RVA: 0x52D460 VA: 0x18052D460
    public void CrossFade(float alpha, float time)
    {
        if (!(this.checkedChildren))
        {
            this.checkedChildren = true;
            MaskableGraphic[] valueArray1 = this.GetComponentsInChildren<MaskableGraphic>();
            this.subElements = valueArray1;
        }
        if (this.subElements != null)
        {
            goto L_18052d527;
        }
        MaskableGraphic[] maskableGraphicArray1 = this.subElements;
        L_18052d526:
        throw new NullReferenceException();
        L_18052d527:
        int num1 = 0;
        MaskableGraphic[] maskableGraphicArray2 = this.subElements;
        while (!(num1 >= maskableGraphicArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(maskableGraphicArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            MaskableGraphic maskableGraphic1 = maskableGraphicArray2[unchecked((long)(int)(num1))];
            if (maskableGraphic1 == null)
            {
                throw new NullReferenceException();
            }
            maskableGraphic1.CrossFadeAlpha(alpha, time, true);
            num1 += 1;
        }
        return;
        L_18052d520:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x52D600 VA: 0x18052D600
    public void Scale(float scale, float time, EEasing easing = (EEasing)0)
    {
        object obj8;
        if (!(this.checkedChildren))
        {
            this.checkedChildren = true;
            MaskableGraphic[] valueArray1 = this.GetComponentsInChildren<MaskableGraphic>();
            this.subElements = valueArray1;
        }
        if (this.element == null)
        {
            obj8 = this.element;
        }
        else
        {
            Transform transform1 = this.element.transform;
            if (transform1 != null)
            {
                float real1;
                float real2;
                float real3;
                float real4;
                Vector3 vector31 = transform1.localScale;
                this.fromScale = vector31.x;
                this.scaleTimer = 0.0f;
                this.scaleEasing = easing;
                this.scaleTarget = scale;
                this.scaleTimespan = time;
                if (float.IsNaN(time))
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    real4 = vector31.x;
                    return;
                }
                if (!(time == 0f || float.IsNaN(time)))
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    real4 = vector31.x;
                    return;
                }
                this.scaleTimer = 1.0f;
                if (this.element == null)
                {
                    float real5 = vector31.z;
                    float real6 = vector31.y;
                    float real7 = vector31.x;
                    obj8 = this.element;
                }
                else
                {
                    float real8 = vector31.z;
                    float real9 = vector31.y;
                    float real10 = vector31.x;
                    Transform transform2 = this.element.transform;
                    float real11 = (scale * Vector3.one).x;
                    float real12 = scale * Vector3.one.y;
                    float real13 = scale * Vector3.one.z;
                    if (transform2 != null)
                    {
                        float real17 = scale * Vector3.one.z;
                        transform2.localScale = new Vector3 { x = real11, y = real12, z = real13 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x52D760 VA: 0x18052D760
    public void Update()
    {
        if (!(this.scaleTimer < 1f)) return;
        this.scaleTimer = Mathf.Clamp01(this.scaleTimer + Time.deltaTime / this.scaleTimespan);
        float t = this.scaleEasing == EEasing.InOutCirc ? Easing.InOutCirc(this.scaleTimer) : this.scaleEasing == EEasing.OutCirc ? Easing.OutCirc(this.scaleTimer) : this.scaleTimer;
        this.element.transform.localScale = Vector3.Lerp(Vector3.one * this.fromScale, Vector3.one * this.scaleTarget, t);
    }
    // RVA: 0x52D530 VA: 0x18052D530
    public float GetEaseValue(float value, EEasing easing)
    {
        if (easing != EEasing.InOutCirc)
        {
            if (easing != EEasing.OutCirc)
            {
                return value;
            }
            return Easing.OutCirc(value); /* tail */
        }
        return Easing.InOutCirc(value); /* tail */
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UiAnimation() : base()
    {
        {} return;
    }
}
