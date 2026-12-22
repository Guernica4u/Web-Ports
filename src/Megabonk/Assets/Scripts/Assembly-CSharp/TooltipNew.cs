// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5160

using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class TooltipNew : MonoBehaviour
{
    public Transform tooltipTransform; // 0x20
    public TextMeshProUGUI t_tip; // 0x28
    public TextSizer textSizer; // 0x30
    // RVA: 0x392940 VA: 0x180392940
    public void Set(string text, RectTransform uiElement)
    {
        object obj7;
        if (this.tooltipTransform == null)
        {
            obj7 = this.tooltipTransform;
        }
        else
        {
            GameObject gameObject1 = this.tooltipTransform.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                Vector3[] vector3Array1 = new Vector3[4];
                if (uiElement != null)
                {
                    uiElement.GetWorldCorners(vector3Array1);
                    if (vector3Array1 != null)
                    {
                        if (unchecked((uint)(vector3Array1.Length)) <= 1)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (unchecked((uint)(vector3Array1.Length)) <= 2)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        float real1 = (vector3Array1[0x1].x + vector3Array1[0x2].x) * 0.5f;
                        float real2 = (vector3Array1[0x2].y + vector3Array1[0x1].y) * 0.5f;
                        float real3 = (vector3Array1[0x2].z + vector3Array1[0x1].z) * 0.5f;
                        if (this.tooltipTransform == null)
                        {
                            obj7 = this.tooltipTransform;
                        }
                        else
                        {
                            this.tooltipTransform.position = new Vector3 { x = real1, y = real2, z = real3 };
                            if (this.t_tip == null)
                            {
                                obj7 = this.t_tip;
                            }
                            else
                            {
                                this.t_tip.text = text;
                                if (this.textSizer == null)
                                {
                                    obj7 = this.textSizer;
                                }
                                else
                                {
                                    this.textSizer.Refresh();
                                    if (this.textSizer == null)
                                    {
                                        obj7 = this.textSizer;
                                    }
                                    else
                                    {
                                        this.textSizer.Recalculate(); return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x392910 VA: 0x180392910
    public void Hide()
    {
        if (this.tooltipTransform == null)
        {
            Transform transform1 = this.tooltipTransform;
        }
        else
        {
            GameObject gameObject1 = this.tooltipTransform.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TooltipNew() : base()
    {
        {} return;
    }
}
