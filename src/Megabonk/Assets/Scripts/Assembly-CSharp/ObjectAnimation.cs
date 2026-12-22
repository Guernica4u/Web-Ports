// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4895

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ObjectAnimation : MonoBehaviour
{
    public float scale; // 0x20
    public float scaleSpeed; // 0x24
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x28
    // RVA: 0x51D390 VA: 0x18051D390
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultScale.x = real2;
        this.defaultScale.y = real4;
        float real5 = vector31.z;
        this.defaultScale.z = real5;
    }
    // RVA: 0x51D3D0 VA: 0x18051D3D0
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time * this.scaleSpeed;
        float real2 = this.scale;
        float real3 = this.scale + this.scale;
        float real4 = Mathf.Floor(MyTime.time * this.scaleSpeed / (this.scale + this.scale));
        float real5 = (0f > real1 - real4 * real3) == true ? 0f : ((real1 - real4 * real3) > (real3)) == false ? real1 - real4 * real3 : real3;
        float real6 = global::WebPort.Raw.Abs(real5 - real2);
        float real7 = real2 - (global::WebPort.Raw.Abs(real5 - real2)) - this.scale * 0.5f;
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            Vector3 vector31 = transform2.localScale;
            float real8 = MyTime.deltaTime * 10.0f;
            float real9 = (0f > real8) == true ? 0f : ((real8) > (1.0f)) == false ? real8 : 1.0f;
            float real10 = ((real7 + 1.0f) * this.defaultScale.x - vector31.x) * real9 + vector31.x;
            float real11 = ((real7 + 1.0f) * this.defaultScale.y - vector31.y) * real9 + vector31.y;
            float real12 = ((real7 + 1.0f) * this.defaultScale.z - vector31.z) * real9 + vector31.z;
            if (transform1 == null)
            {
                float real13 = vector31.z;
                float real14 = vector31.y;
                float real15 = vector31.x;
            }
            else
            {
                float real19 = ((real7 + 1.0f) * this.defaultScale.z - vector31.z) * real9 + vector31.z;
                transform1.localScale = new Vector3 { x = real10, y = real11, z = real12 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51D5A0 VA: 0x18051D5A0
    public ObjectAnimation() : base()
    {
        this.scale = 0.2f;
        this.scaleSpeed = 2.0f;
        {} return;
    }
}
