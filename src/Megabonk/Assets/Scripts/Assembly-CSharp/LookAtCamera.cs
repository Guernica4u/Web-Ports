// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4661

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LookAtCamera : MonoBehaviour
{
    public bool invert; // 0x20
    public bool xzOnly; // 0x21
    [global::System.NonSerialized] public Transform target; // 0x28
    // RVA: 0x3566E0 VA: 0x1803566E0
    public void Update()
    {
        Transform transform4;
        float real4;
        float real5;
        float real6;
        float real10;
        float real11;
        float real12;
        Transform transform1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (transform1 == null);
        if (flag1)
        {
            PlayerCamera playerCamera1 = PlayerCamera.Instance;
            if (!(playerCamera1 != null))
            {
                return;
            }
            if (PlayerCamera.Instance == null)
            {
                PlayerCamera playerCamera2 = PlayerCamera.Instance;
            }
            else
            {
                Transform transform2 = PlayerCamera.Instance.transform;
                this.target = transform2;
                return;
            }
        }
        else if (this.xzOnly != flag1)
        {
            Transform transform3 = this.transform;
            if (this.target == null)
            {
                transform4 = this.target;
            }
            else
            {
                Vector3 vector31 = this.target.position;
                float real1 = vector31.x;
                float real2 = vector31.y;
                float real3 = vector31.z;
                Transform transform5 = this.transform;
                if (transform5 != null)
                {
                    vector31 = transform5.position;
                    if (this.target == null)
                    {
                        real4 = vector31.z;
                        real5 = vector31.y;
                        real6 = vector31.x;
                        transform4 = this.target;
                    }
                    else
                    {
                        float real7 = vector31.z;
                        float real8 = vector31.y;
                        float real9 = vector31.x;
                        vector31 = this.target.position;
                        if (transform3 == null)
                        {
                            real4 = vector31.z;
                            real5 = vector31.y;
                            real6 = vector31.x;
                        }
                        else
                        {
                            real10 = vector31.z;
                            real11 = real1;
                            real12 = real8;
                            float real13 = vector31.z;
                            float real14 = vector31.y;
                            float real15 = vector31.x;
                            transform3.LookAt(new Vector3 { x = real1, y = real8, z = real13 });
                            return;
                        }
                    }
                }
            }
        }
        else
        {
            float real16 = this.invert == flag1 ? 1.0f : -1.0f;
            Transform transform6 = this.transform;
            if (this.target == null)
            {
                transform4 = this.target;
            }
            else
            {
                Vector3 vector32 = this.target.position;
                float real17 = vector32.x;
                float real18 = vector32.y;
                float real19 = vector32.z;
                Transform transform7 = this.transform;
                if (transform7 != null)
                {
                    Vector3 vector33 = transform7.position;
                    real11 = (real17 - vector33.x) * real16;
                    real12 = (real18 - vector33.y) * real16;
                    real10 = (real19 - vector33.z) * real16;
                    float real20 = (real17 - vector33.x) * real16;
                    float real21 = (real18 - vector33.y) * real16;
                    float real22 = (real19 - vector33.z) * real16;
                    float real23 = vector33.x;
                    float real24 = vector33.y;
                    float real25 = vector33.z;
                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real11, y = real12, z = real10 });
                    if (transform6 == null)
                    {
                        float real26 = quaternion1.w;
                        real4 = quaternion1.z;
                        real5 = quaternion1.y;
                        real6 = quaternion1.x;
                    }
                    else
                    {
                        float real27 = quaternion1.x;
                        float real28 = quaternion1.y;
                        float real29 = quaternion1.z;
                        float real30 = quaternion1.w;
                        float real31 = quaternion1.x;
                        float real32 = quaternion1.y;
                        float real33 = quaternion1.z;
                        float real34 = quaternion1.w;
                        transform6.rotation = new Quaternion { x = real27, y = real28, z = real29, w = real30 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LookAtCamera() : base()
    {
        {} return;
    }
}
