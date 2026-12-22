// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4999

using Assets.Scripts._Data.Tomes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class TomeSynergiesUi : MonoBehaviour
{
    public RawImage iconPrefab; // 0x20
    [global::System.NonSerialized] public List<RawImage> iconPrefabs; // 0x28
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Set(ETome eTome)
    {
    }
    // RVA: 0x55D660 VA: 0x18055D660
    public TomeSynergiesUi() : base()
    {
        List<RawImage> list11 = new List<RawImage>();
        this.iconPrefabs = list11;
        {} return;
    }
}
