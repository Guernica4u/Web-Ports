// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5073

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class HoverHighlight : MonoBehaviour
{
    public Color defaultColor; // 0x20
    public Color highlightColor; // 0x30
    [global::System.NonSerialized] public MaskableGraphic graphic; // 0x40
    [global::System.NonSerialized] public RectTransform rectTransform; // 0x48
    [global::System.NonSerialized] public bool mouseOver; // 0x50
    // RVA: 0x568820 VA: 0x180568820
    public void Awake()
    {
        MaskableGraphic maskableGraphic1 = (((Component)this)).GetComponent<MaskableGraphic>();
        this.graphic = maskableGraphic1;
        MaskableGraphic maskableGraphic2 = this.graphic;
        if (maskableGraphic2 == null)
        {
            throw new NullReferenceException();
        }
        RectTransform rectTransform1 = (((Component)maskableGraphic2)).GetComponent<RectTransform>();
        this.rectTransform = rectTransform1;
    }
    // RVA: 0x5688A0 VA: 0x1805688A0
    public void Update()
    {
        float real5;
        float real6;
        float real7;
        float real15;
        float real16;
        float real17;
        object obj17;
        Color color1;
        if (this.rectTransform != null)
        {
            goto L_1805689da;
        }
        RectTransform rectTransform1 = this.rectTransform;
        L_1805689d9:
        throw new NullReferenceException();
        L_1805689da:
        Rect rect1 = this.rectTransform.rect;
        RectTransform rectTransform2 = this.rectTransform;
        float real1 = rect1.height;
        float real2 = rect1.width;
        float real3 = rect1.yMin;
        float real4 = rect1.xMin;
        Vector3 vector31 = Input.mousePosition;
        if (rectTransform2 == null)
        {
            throw new NullReferenceException();
        }
        float real8 = vector31.z;
        float real9 = vector31.z;
        float real10 = vector31.y;
        float real11 = vector31.x;
        float real12 = vector31.x;
        float real13 = vector31.y;
        vector31 = rectTransform2.InverseTransformPoint(new Vector3 { x = real11, y = real10, z = real9 });
        if ((vector31.x >= real4) != false)
        {
            goto L_1805689dc;
        }
        float real14 = vector31.x;
        L_18056897f:
        bool flag1 = this.mouseOver;
        bool flag2 = flag1;
        L_180568983:
        if (!flag2)
        {
            real15 = vector31.z;
            real16 = vector31.y;
            real17 = vector31.x;
            return;
        }
        this.mouseOver = false;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.defaultColor;
        goto L_1805689dd;
        L_1805689dc:
        if ((real2 + real4 > vector31.x) == false)
        {
            real14 = vector31.x;
            goto L_18056897f;
        }
        if ((vector31.y >= real3) == false)
        {
            real14 = vector31.y;
            goto L_18056897f;
        }
        bool flag3 = this.mouseOver;
        bool flag4 = (real1 + real3 > vector31.y) == true;
        if ((real1 + real3 > vector31.y) != true)
        {
            flag2 = flag3;
            float real18 = vector31.y;
            goto L_180568983;
        }
        if (flag3)
        {
            real15 = vector31.z;
            real16 = vector31.y;
            real17 = vector31.x;
            float real19 = vector31.y;
            return;
        }
        this.mouseOver = true;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.highlightColor;
        L_1805689dd:
        this.graphic.color = color1;
    }
    // RVA: 0x5688A0 VA: 0x1805688A0
    public void CustomPointerHandler()
    {
        float real5;
        float real6;
        float real7;
        float real15;
        float real16;
        float real17;
        object obj17;
        Color color1;
        if (this.rectTransform != null)
        {
            goto L_1805689da;
        }
        RectTransform rectTransform1 = this.rectTransform;
        L_1805689d9:
        throw new NullReferenceException();
        L_1805689da:
        Rect rect1 = this.rectTransform.rect;
        RectTransform rectTransform2 = this.rectTransform;
        float real1 = rect1.height;
        float real2 = rect1.width;
        float real3 = rect1.yMin;
        float real4 = rect1.xMin;
        Vector3 vector31 = Input.mousePosition;
        if (rectTransform2 == null)
        {
            throw new NullReferenceException();
        }
        float real8 = vector31.z;
        float real9 = vector31.z;
        float real10 = vector31.y;
        float real11 = vector31.x;
        float real12 = vector31.x;
        float real13 = vector31.y;
        vector31 = rectTransform2.InverseTransformPoint(new Vector3 { x = real11, y = real10, z = real9 });
        if ((vector31.x >= real4) != false)
        {
            goto L_1805689dc;
        }
        float real14 = vector31.x;
        L_18056897f:
        bool flag1 = this.mouseOver;
        bool flag2 = flag1;
        L_180568983:
        if (!flag2)
        {
            real15 = vector31.z;
            real16 = vector31.y;
            real17 = vector31.x;
            return;
        }
        this.mouseOver = false;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.defaultColor;
        goto L_1805689dd;
        L_1805689dc:
        if ((real2 + real4 > vector31.x) == false)
        {
            real14 = vector31.x;
            goto L_18056897f;
        }
        if ((vector31.y >= real3) == false)
        {
            real14 = vector31.y;
            goto L_18056897f;
        }
        bool flag3 = this.mouseOver;
        bool flag4 = (real1 + real3 > vector31.y) == true;
        if ((real1 + real3 > vector31.y) != true)
        {
            flag2 = flag3;
            float real18 = vector31.y;
            goto L_180568983;
        }
        if (flag3)
        {
            real15 = vector31.z;
            real16 = vector31.y;
            real17 = vector31.x;
            float real19 = vector31.y;
            return;
        }
        this.mouseOver = true;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.highlightColor;
        L_1805689dd:
        this.graphic.color = color1;
    }
    // RVA: 0x5689E0 VA: 0x1805689E0
    public void OnPointerEnter()
    {
        this.mouseOver = true;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.highlightColor;
        this.graphic.color = color1;
    }
    // RVA: 0x568A20 VA: 0x180568A20
    public void OnPointerExit()
    {
        this.mouseOver = false;
        if (this.graphic == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.defaultColor;
        this.graphic.color = color1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public HoverHighlight() : base()
    {
        {} return;
    }
}
