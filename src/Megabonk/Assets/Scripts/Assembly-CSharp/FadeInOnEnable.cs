// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5049

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class FadeInOnEnable : MonoBehaviour
{
    public RawImage cg; // 0x20
    public TextMeshProUGUI text; // 0x28
    // RVA: 0x54DFE0 VA: 0x18054DFE0
    public void OnEnable()
    {
        object obj1;
        if (this.cg == null)
        {
            obj1 = this.cg;
        }
        else
        {
            this.cg.CrossFadeAlpha(0f, 0f, true);
            if (this.cg == null)
            {
                obj1 = this.cg;
            }
            else
            {
                this.cg.CrossFadeAlpha(1.0f, 0.2f, true);
                if (this.text == null)
                {
                    obj1 = this.text;
                }
                else
                {
                    Transform transform1 = this.text.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = Vector3.zero;
                        float real1 = vector31.z;
                        float real2 = Vector3.zero.x;
                        float real3 = Vector3.zero.y;
                        Vector3 vector32 = Vector3.zero;
                        transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54E0C0 VA: 0x18054E0C0
    public void Update()
    {
        TextMeshProUGUI textMeshProUgui1;
        if (this.text == null)
        {
            textMeshProUgui1 = this.text;
        }
        else
        {
            Transform transform1 = this.text.transform;
            if (this.text == null)
            {
                textMeshProUgui1 = this.text;
            }
            else
            {
                Transform transform2 = this.text.transform;
                if (transform2 != null)
                {
                    Vector3 vector31 = transform2.localScale;
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    Vector3 vector32 = Vector3.one;
                    float real4 = Vector3.one.y;
                    float real5 = Vector3.one.z;
                    float real6 = Time.deltaTime;
                    float real7 = (0f > real6 * 15.0f) == true ? 0f : ((real6 * 15.0f) > (1.0f)) == false ? real6 * 15.0f : 1.0f;
                    if (transform1 != null)
                    {
                        float real10 = (vector32.x - real3) * real7 + real3;
                        transform1.localScale = new Vector3 { x = real10, y = (real4 - real2) * real7 + real2, z = (real5 - real1) * real7 + real1 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public FadeInOnEnable() : base()
    {
        {} return;
    }
}
