// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4885

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class TileStairs : MonoBehaviour
{
    public Renderer renderer; // 0x20
    // RVA: 0x52C340 VA: 0x18052C340
    public void Set(StageData stageData)
    {
        if (stageData != null)
        {
            if (this.renderer == null)
            {
                var obj1 = this.renderer;
            }
            else
            {
                ((Renderer)(object)(this.renderer)).material = (Material)(object)(stageData.m_stairs); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TileStairs() : base()
    {
        {} return;
    }
}
