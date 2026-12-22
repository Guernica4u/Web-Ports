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
        object obj7;
        if (this.vignette == null)
        {
            obj7 = this.vignette;
        }
        else
        {
            Color color1 = this.vignette.color;
            float real1 = color1.a;
            float real2 = color1.b;
            float real3 = color1.g;
            float real4 = color1.r;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.playerEffects == null)
                {
                    obj7 = myPlayer1.playerEffects;
                }
                else if (this.vignette == null)
                {
                    var obj10 = this.vignette;
                    obj7 = myPlayer1.playerEffects;
                }
                else
                {
                    float real5 = myPlayer1.playerEffects.dangerValue * this.maxOpacity;
                    this.vignette.color = new Color { r = real4, g = real3, b = real2, a = real5 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53C090 VA: 0x18053C090
    public LowHpUi() : base()
    {
        this.maxOpacity = 1.0f;
        {} return;
    }
}
