// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5055

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class StatContainer : MonoBehaviour
{
    public TextMeshProUGUI t_stat; // 0x20
    public RawImage bar; // 0x28
    [global::System.NonSerialized] public float value; // 0x30
    // RVA: 0x55B280 VA: 0x18055B280
    public void SetStat(EStatCategory statCategory, float value)
    {
        Type type1 = typeof(EStatCategory);
        TextMeshProUGUI textMeshProUgui1 = this.t_stat;
        string text1 = (statCategory).ToString();
        string text2 = EnumUtility.EnumToReadable(text1);
        if (textMeshProUgui1 != null)
        {
            textMeshProUgui1.text = text2;
            this.value = value;
            RawImage rawImage1 = this.bar;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            Color color1 = MyColorUtility.GetStatCategoryColor(statCategory);
            if (rawImage1 == null)
            {
                float real1 = color1.a;
                float real2 = color1.b;
                float real3 = color1.g;
                float real4 = color1.r;
            }
            else
            {
                float real5 = color1.r;
                float real6 = color1.g;
                float real7 = color1.b;
                float real8 = color1.a;
                float real9 = color1.r;
                float real10 = color1.g;
                float real11 = color1.b;
                float real12 = color1.a;
                rawImage1.color = new Color { r = real5, g = real6, b = real7, a = real8 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55B390 VA: 0x18055B390
    public void Update()
    {
        RawImage rawImage1;
        if (this.bar == null)
        {
            rawImage1 = this.bar;
        }
        else
        {
            Transform transform1 = this.bar.transform;
            if (this.bar == null)
            {
                rawImage1 = this.bar;
            }
            else
            {
                Transform transform2 = this.bar.transform;
                if (transform2 != null)
                {
                    Vector3 vector31 = transform2.localScale;
                    float real1 = this.value;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.z;
                    float real5 = Time.deltaTime;
                    float real6 = (0f > real5 * 8.0f) == true ? 0f : ((real5 * 8.0f) > (1.0f)) == false ? real5 * 8.0f : 1.0f;
                    float real7 = (1.0f - real4) * real6 + real4;
                    float real8 = (1.0f - real3) * real6 + real3;
                    if (transform1 != null)
                    {
                        transform1.localScale = new Vector3 { x = (real1 - real2) * real6 + real2, y = real8, z = real7 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public StatContainer() : base()
    {
        {} return;
    }
}
