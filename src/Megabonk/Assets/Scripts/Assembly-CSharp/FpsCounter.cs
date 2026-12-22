// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4945

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class FpsCounter : MonoBehaviour
{
    public TextMeshProUGUI text; // 0x20
    [global::System.NonSerialized] public List<float> samples; // 0x28
    // RVA: 0x518D30 VA: 0x180518D30
    public void Awake()
    {
        List<float> list11 = new List<float>();
        this.samples = list11;
        this.InvokeRepeating("UpdateFps", 0.5f, 0.5f);
    }
    // RVA: 0x518DD0 VA: 0x180518DD0
    public void UpdateFps()
    {
        float real1 = Enumerable.Average(this.samples);
        int num1 = Mathf.RoundToInt(real1);
        float real2 = (float)(num1);
        TextMeshProUGUI textMeshProUgui1 = this.text;
        string text1 = real2.ToString();
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        List<float> list11 = new List<float>();
        this.samples = list11;
    }
    // RVA: 0x518E90 VA: 0x180518E90
    public void Update()
    {
        float real1 = Time.smoothDeltaTime;
        int num1 = Mathf.RoundToInt(1.0f / real1);
        if (this.samples != null)
        {
            object obj1 = null;
            global::WebPort.Raw.L(this.samples)._version += 1;
            if (global::WebPort.Raw.L(this.samples)._items == null)
            {
                float[] floatArray1 = global::WebPort.Raw.L(this.samples)._items;
                float real2 = (float)(num1);
            }
            else
            {
                int num2 = global::WebPort.Raw.L(this.samples)._size;
                long num3 = unchecked((long)(int)(num2));
                if (unchecked((uint)(unchecked((int)(num3)))) < unchecked((uint)(global::WebPort.Raw.L(this.samples)._items.Length)))
                {
                    global::WebPort.Raw.L(this.samples)._size = unchecked((int)(num3)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(global::WebPort.Raw.L(this.samples)._items.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    global::WebPort.Raw.L(this.samples)._items[num3] = (float)(num1);
                    return;
                }
                this.samples.Add((float)(num1)); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public FpsCounter() : base()
    {
        {} return;
    }
}
