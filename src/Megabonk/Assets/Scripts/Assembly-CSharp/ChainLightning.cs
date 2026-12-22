// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4686

using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ChainLightning : MonoBehaviour
{
    public LineRenderer lineRenderer; // 0x20
    // RVA: 0x351180 VA: 0x180351180
    public void Set(List<Vector3> positions)
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            gameObject1.SetActive(true);
            if (positions != null)
            {
                if (this.lineRenderer == null)
                {
                    LineRenderer lineRenderer1 = this.lineRenderer;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(positions)._size;
                    this.lineRenderer.positionCount = num1;
                    LineRenderer lineRenderer2 = this.lineRenderer;
                    Vector3[] vector3Array1 = (Vector3[])(positions.ToArray());
                    if (lineRenderer2 != null)
                    {
                        lineRenderer2.SetPositions(vector3Array1);
                        this.Invoke("DisableSelf", 0.18f); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351150 VA: 0x180351150
    public void DisableSelf()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ChainLightning() : base()
    {
        {} return;
    }
}
