// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5358

using UnityEngine;

namespace MilkShake
{

    public partial interface IShakeParameters
    {
        ShakeType ShakeType { get; set; }
        float Strength { get; set; }
        float Roughness { get; set; }
        float FadeIn { get; set; }
        float FadeOut { get; set; }
        Vector3 PositionInfluence { get; set; }
        Vector3 RotationInfluence { get; set; }
    }
}
