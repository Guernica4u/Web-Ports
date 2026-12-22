// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4902

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class RotateObjectRandomly : MonoBehaviour
{
    public float minSpeed; // 0x20
    public float maxSpeed; // 0x24
    [global::System.NonSerialized] public float speed; // 0x28
    [global::System.NonSerialized] public Vector3 rotation; // 0x2c
    // RVA: 0x522A00 VA: 0x180522A00
    public void Start()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Quaternion quaternion1 = Quaternion.identity;
        transform1.rotation = quaternion1;
        float real1 = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
        this.speed = real1;
        float real2 = UnityEngine.Random.Range(-1.0f, 1.0f);
        float real3 = UnityEngine.Random.Range(-1.0f, 1.0f);
        float real4 = UnityEngine.Random.Range(-1.0f, 1.0f);
        this.rotation.x = real2;
        this.rotation.y = real3;
        this.rotation.z = real4;
    }
    // RVA: 0x522A00 VA: 0x180522A00
    public void FindNewRotation()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Quaternion quaternion1 = Quaternion.identity;
        transform1.rotation = quaternion1;
        float real1 = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
        this.speed = real1;
        float real2 = UnityEngine.Random.Range(-1.0f, 1.0f);
        float real3 = UnityEngine.Random.Range(-1.0f, 1.0f);
        float real4 = UnityEngine.Random.Range(-1.0f, 1.0f);
        this.rotation.x = real2;
        this.rotation.y = real3;
        this.rotation.z = real4;
    }
    // RVA: 0x522B00 VA: 0x180522B00
    public void Update()
    {
        Transform transform1 = this.transform;
        float real1 = this.speed * this.rotation.z;
        float real2 = this.speed * this.rotation.x;
        float real3 = this.speed * this.rotation.y;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real4 = MyTime.deltaTime;
        float real5 = MyTime.deltaTime * real2;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.Rotate(new Vector3 { x = real5, y = real4 * real3, z = real4 * real1 });
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public RotateObjectRandomly() : base()
    {
        {} return;
    }
}
