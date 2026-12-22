// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4890

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class FloatingObject2 : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 defaultPosition; // 0x20
    public float heightOffset; // 0x2c
    public float rotationSpeed; // 0x30
    public int moveSpeed; // 0x34
    // RVA: 0x518770 VA: 0x180518770
    public void Start()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultPosition.x = real2;
        this.defaultPosition.y = real4;
        float real5 = vector31.z;
        this.defaultPosition.z = real5;
    }
    // RVA: 0x5187B0 VA: 0x1805187B0
    public void Update()
    {
        float real1 = Time.deltaTime;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = Vector3.up;
            float real2 = vector31.x;
            float real3 = vector31.z;
            float real4 = real1 * this.rotationSpeed;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            Vector3 vector32 = Vector3.up;
            transform1.Rotate(new Vector3 { x = real5, y = real6, z = real3 }, real1 * this.rotationSpeed, Space.World);
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                Vector3 vector33 = transform2.eulerAngles;
                real2 = Vector3.up.x;
                float real7 = vector33.z;
                float real8 = this.defaultPosition.x;
                float real9 = this.defaultPosition.y;
                float real10 = this.defaultPosition.z;
                Vector3 vector34 = Vector3.up;
                float real11 = Vector3.up.z;
                float real12 = (float)(this.moveSpeed) * (vector33.y * 0.017453292f);
                float real13 = Vector3.up.x;
                float real14 = Vector3.up.y;
                float real15 = Mathf.Sin((float)(this.moveSpeed) * (vector33.y * 0.017453292f));
                float real16 = real15 * real14 * this.heightOffset + real9;
                float real17 = real15 * real11 * this.heightOffset + real10;
                float real18 = (real15 * vector34 * this.heightOffset).x + real8;
                Transform transform3 = this.transform;
                if (transform3 != null)
                {
                    transform3.position = new Vector3 { x = real18, y = real16, z = real17 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5189C0 VA: 0x1805189C0
    public FloatingObject2() : base()
    {
        this.heightOffset = 0.2f;
        this.rotationSpeed = 10.0f;
        this.moveSpeed = 1;
        {} return;
    }
}
