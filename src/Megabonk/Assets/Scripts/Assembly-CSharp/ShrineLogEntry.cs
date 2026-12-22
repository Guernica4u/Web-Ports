// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5007

using Assets.Scripts.UI;
using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ShrineLogEntry : MonoBehaviour
{
    public TextMeshProUGUI text; // 0x20
    public TextSizer textSizer; // 0x28
    // RVA: 0x558460 VA: 0x180558460
    public void Set(string s)
    {
        object obj1;
        if (this.text == null)
        {
            obj1 = this.text;
        }
        else
        {
            this.text.text = s;
            if (this.textSizer == null)
            {
                obj1 = this.textSizer;
            }
            else
            {
                this.textSizer.Refresh();
                if (this.textSizer == null)
                {
                    obj1 = this.textSizer;
                }
                else
                {
                    this.textSizer.Recalculate();
                    Transform transform1 = this.transform;
                    UiUtility.RebuildUi(transform1); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShrineLogEntry() : base()
    {
        {} return;
    }
}
