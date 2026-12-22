using System.Collections.Generic;
using TMPro;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4962

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class LowHpUi : MonoBehaviour
{
    public RawImage vignette; // 0x20
    [global::System.NonSerialized] public Color vignetteColor; // 0x28
    [global::System.NonSerialized] public float maxOpacity; // 0x38
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Awake()
    {
    }
    // RVA: 0x53BF90 VA: 0x18053BF90
    public void Update()
    {
        Color c = this.vignette.color;
        this.vignette.color = new Color(c.r, c.g, c.b, MyPlayer.Instance.playerEffects.dangerValue * this.maxOpacity);
    }
    // RVA: 0x53C090 VA: 0x18053C090
    public LowHpUi() : base()
    {
        this.maxOpacity = 1.0f;
        {} return;
    }
}
