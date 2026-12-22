// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4721

using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class BossMeteor : MonoBehaviour
{
    public Transform destination; // 0x20
    public float speed; // 0x28
    public GameObject explosionFx; // 0x30
    public FianlBossCinematic cinematic; // 0x38
    // RVA: 0x48AFF0 VA: 0x18048AFF0
    public void Update()
    {
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            float real1;
            float real2;
            float real3;
            object obj14;
            Vector3 vector31 = transform2.position;
            if (this.destination == null)
            {
                real1 = vector31.z;
                real2 = vector31.y;
                real3 = vector31.x;
                obj14 = this.destination;
            }
            else
            {
                float real16;
                float real17;
                float real18;
                float real19;
                float real4 = vector31.z;
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                vector31 = this.destination.position;
                float real8 = vector31.z;
                float real9 = this.speed;
                float real10 = vector31.x;
                float real11 = vector31.y;
                float real12 = Time.deltaTime;
                float real13 = (real11 - real6) * (real11 - real6) + (real10 - real7) * (real10 - real7) + (real8 - real5) * (real8 - real5);
                if (!(float.IsNaN(real13)))
                {
                    goto L_18048b15a;
                }
                L_18048b159:
                if (((real12 * real9) >= (0f)) == false)
                {
                    double real14;
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    if ((0f > (double)(real13)) == true)
                    {
                        real14 = Math.Sqrt((double)(real13));
                    }
                    else
                    {
                        real14 = Math.Sqrt((double)(real13));
                        double real15 = (double)(real13);
                    }
                    real16 = (float)(real14);
                    real17 = (real8 - real5) / (float)(real14) * (real12 * real9) + real5;
                    real18 = (real10 - real7) / (float)(real14) * (real12 * real9) + real7;
                    real19 = (real11 - real6) / (float)(real14) * (real12 * real9) + real6;
                }
                else
                {
                    float real20 = real12 * real9 * (real12 * real9);
                    if ((real20 >= real13) == true)
                    {
                        real17 = real8;
                        real18 = real10;
                        real19 = real11;
                    }
                    else
                    {
                        double real21;
                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                        if ((0f > (double)(real13)) == true)
                        {
                            real21 = Math.Sqrt((double)(real13));
                        }
                        else
                        {
                            real21 = Math.Sqrt((double)(real13));
                            double real22 = (double)(real13);
                        }
                        real16 = (float)(real21);
                        real17 = (real8 - real5) / (float)(real21) * (real12 * real9) + real5;
                        real18 = (real10 - real7) / (float)(real21) * (real12 * real9) + real7;
                        real19 = (real11 - real6) / (float)(real21) * (real12 * real9) + real6;
                    }
                }
                goto L_18048b15b;
                L_18048b15a:
                if ((real11 - real6) * (real11 - real6) + (real10 - real7) * (real10 - real7) + (real8 - real5) * (real8 - real5) == 0f || float.IsNaN((real11 - real6) * (real11 - real6) + (real10 - real7) * (real10 - real7) + (real8 - real5) * (real8 - real5)))
                {
                    real17 = real8;
                    real18 = real10;
                    real19 = real11;
                }
                else
                {
                    goto L_18048b159;
                }
                L_18048b15b:
                if (transform1 != null)
                {
                    transform1.position = new Vector3 { x = real18, y = real19, z = real17 };
                    Transform transform3 = this.transform;
                    if (transform3 != null)
                    {
                        object obj28;
                        vector31 = transform3.position;
                        if (this.destination == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                            obj28 = this.destination;
                        }
                        else
                        {
                            float real26 = vector31.z;
                            float real27 = vector31.y;
                            float real28 = vector31.x;
                            Transform transform4 = this.destination.transform;
                            if (transform4 != null)
                            {
                                vector31 = transform4.position;
                                if ((vector31.y >= real27) == false)
                                {
                                    float real29 = vector31.z;
                                    float real30 = vector31.y;
                                    float real31 = vector31.x;
                                    float real32 = vector31.y;
                                    return;
                                }
                                if (this.explosionFx == null)
                                {
                                    real1 = vector31.z;
                                    real2 = vector31.y;
                                    real3 = vector31.x;
                                    obj28 = this.explosionFx;
                                    float real33 = vector31.y;
                                }
                                else
                                {
                                    float real34 = vector31.z;
                                    float real35 = vector31.y;
                                    float real36 = vector31.x;
                                    this.explosionFx.SetActive(true);
                                    if (this.explosionFx == null)
                                    {
                                        obj28 = this.explosionFx;
                                    }
                                    else
                                    {
                                        Transform transform5 = this.explosionFx.transform;
                                        if (transform5 != null)
                                        {
                                            global::WebPort.Raw.SetParent(transform5, null);
                                            GameObject gameObject1 = this.gameObject;
                                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                            UnityEngine.Object.Destroy(gameObject1);
                                            if (this.cinematic == null)
                                            {
                                                obj14 = this.cinematic;
                                            }
                                            else if (this.cinematic.shaker == null)
                                            {
                                                obj28 = this.cinematic.shaker;
                                                obj14 = this.cinematic;
                                            }
                                            else
                                            {
                                                ShakeInstance shakeInstance1 = this.cinematic.shaker.Shake(this.cinematic.impactShake, 0);
                                                ControllerShaker.Shake(0, 0.8f, 1.0f);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48B380 VA: 0x18048B380
    public BossMeteor() : base()
    {
        this.speed = 200.0f;
        {} return;
    }
}
