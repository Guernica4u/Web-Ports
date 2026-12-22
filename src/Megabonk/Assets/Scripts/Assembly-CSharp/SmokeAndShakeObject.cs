// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4904

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class SmokeAndShakeObject : MonoBehaviour
{
    public float shakeStrength; // 0x20
    [global::System.NonSerialized] public float readyAtTime; // 0x24
    [global::System.NonSerialized] public float maxDistanceToPlayer; // 0x28
    [global::System.NonSerialized] public float minSpeed; // 0x2c
    [global::System.NonSerialized] public float maxSpeed; // 0x30
    public static Action<float> A_Impact; // static @0x0
    // RVA: 0x527D30 VA: 0x180527D30
    public void OnCollisionEnter(Collision other)
    {
        if (other != null)
        {
            GameObject gameObject1 = other.gameObject;
            if (gameObject1 != null)
            {
                float real1;
                int num1 = gameObject1.layer;
                int num2 = LayerMask.NameToLayer("Player");
                if (num1 == num2)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if ((this.readyAtTime > MyTime.time) == true)
                {
                    real1 = this.readyAtTime;
                    return;
                }
                Vector3 vector31 = other.relativeVelocity;
                float real2 = vector31.z;
                float real3 = vector31.y;
                float real4 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real5 = (double)(real3 * real3 + real4 * real4 + real2 * real2);
                double real6 = (0f > real5) == true ? Math.Sqrt(real5) : Math.Sqrt(real5);
                if ((this.minSpeed > (float)(real6)) == true)
                {
                    real1 = this.minSpeed;
                    float real7 = (float)(real6);
                    return;
                }
                ContactPoint[] contactPointArray1 = other.contacts;
                if (contactPointArray1 != null)
                {
                    if (unchecked((uint)(contactPointArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    Vector3 vector32 = contactPointArray1[0x0].normal;
                    float real8 = vector32.z;
                    float real9 = vector32.x;
                    float real10 = vector32.y;
                    float real11 = vector32.z;
                    float real12 = vector32.x;
                    float real13 = vector32.y;
                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real9, y = real10, z = real11 });
                    float real14 = quaternion1.x;
                    float real15 = quaternion1.y;
                    float real16 = quaternion1.z;
                    float real17 = quaternion1.w;
                    float real18 = quaternion1.x;
                    float real19 = quaternion1.y;
                    float real20 = quaternion1.z;
                    float real21 = quaternion1.w;
                    ContactPoint[] contactPointArray2 = other.contacts;
                    if (contactPointArray2 != null)
                    {
                        if (unchecked((uint)(contactPointArray2.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        Vector3 vector33 = contactPointArray2[0x0].point;
                        float real22 = vector33.z;
                        float real23 = vector33.y;
                        float real24 = vector33.x;
                        float real25 = vector33.x;
                        float real26 = vector33.y;
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        if (EffectManager.Instance == null)
                        {
                            var obj20 = EffectManager.Instance;
                        }
                        else
                        {
                            GameObject gameObject2 = EffectManager.Instance.smokeHit;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, new Vector3 { x = real25, y = real26, z = real22 }, new Quaternion { x = real14, y = real15, z = real16, w = real17 });
                            float real27 = MyTime.time + 0.5f;
                            this.readyAtTime = real27;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x528020 VA: 0x180528020
    public SmokeAndShakeObject() : base()
    {
        this.shakeStrength = 1.0f;
        this.maxDistanceToPlayer = 6400.0f;
        this.minSpeed = 10.0f;
        this.maxSpeed = 40.0f;
        {} return;
    }
}
