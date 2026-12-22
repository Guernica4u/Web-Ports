// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4901

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RotateObject : MonoBehaviour
{
    public bool useMeTime; // 0x20
    public float speed; // 0x24
    public Vector3 axis; // 0x28
    // RVA: 0x522BF0 VA: 0x180522BF0
    public void Update()
    {
        unsafe
        {
            object obj10;
            object obj11;
            object obj12;
            if (this.useMeTime)
            {
                Transform transform1 = this.transform;
                float real1 = this.axis.z;
                float real2 = this.speed;
                float real3 = this.axis.x;
                float real4 = this.axis.y;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (transform1 == null)
                {
                    obj10 = this.axis.x;
                }
                else
                {
                    obj11 = this.axis.x;
                    float real6 = real2 * MyTime.deltaTime;
                    transform1.Rotate(new Vector3 { x = real3, y = real4, z = real1 }, real2 * MyTime.deltaTime);
                    obj12 = this.axis.x;
                    return;
                }
            }
            else
            {
                Transform transform2 = this.transform;
                float real7 = this.axis.z;
                float real8 = this.speed;
                float real9 = this.axis.x;
                float real10 = this.axis.y;
                float real11 = Time.deltaTime;
                if (transform2 == null)
                {
                    obj10 = this.axis.x;
                }
                else
                {
                    obj11 = this.axis.x;
                    transform2.Rotate(new Vector3 { x = real9, y = real10, z = real7 }, real8 * real11, Space.World);
                    obj12 = this.axis.x;
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x522D10 VA: 0x180522D10
    public RotateObject() : base()
    {
        unsafe
        {
            this.useMeTime = true;
            this.axis.x = 0.0f;
            { this.axis.y = 1f; this.axis.z = default; }
            {} return;
        }
    }
}
