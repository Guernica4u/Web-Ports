// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4889

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class FloatingObject : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 defaultPosition; // 0x20
    public bool useMeTime; // 0x2c
    public float heightOffset; // 0x30
    public float floatSpeed; // 0x34
    public float rotationSpeed; // 0x38
    // RVA: 0x518770 VA: 0x180518770
    public void Awake()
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
    // RVA: 0x5189E0 VA: 0x1805189E0
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        bool flag1 = this.useMeTime;
        float real1;
        if (flag1)
        {
            real1 = MyTime.deltaTime;
        }
        else
        {
            float real2 = Time.deltaTime;
            real1 = real2;
        }
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = Vector3.up;
            float real3 = vector31.x;
            float real4 = vector31.z;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            Vector3 vector32 = Vector3.up;
            transform1.Rotate(new Vector3 { x = real5, y = real6, z = real4 }, real1 * this.rotationSpeed);
            real3 = Vector3.up.x;
            float real7 = this.defaultPosition.x;
            float real8 = this.defaultPosition.y;
            float real9 = this.defaultPosition.z;
            Vector3 vector33 = Vector3.up;
            float real10 = Vector3.up.z;
            float real11 = real1 * this.floatSpeed;
            float real12 = Vector3.up.x;
            float real13 = Vector3.up.y;
            float real14 = Mathf.Sin(real1 * this.floatSpeed);
            float real15 = real14 * real13 * this.heightOffset + real8;
            float real16 = real14 * real10 * this.heightOffset + real9;
            float real17 = (real14 * vector33 * this.heightOffset).x + real7;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                transform2.position = new Vector3 { x = real17, y = real15, z = real16 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x518C00 VA: 0x180518C00
    public FloatingObject() : base()
    {
        this.useMeTime = true;
        this.heightOffset = 0.2f;
        this.floatSpeed = 1.0f;
        this.rotationSpeed = 10.0f;
        {} return;
    }
}
