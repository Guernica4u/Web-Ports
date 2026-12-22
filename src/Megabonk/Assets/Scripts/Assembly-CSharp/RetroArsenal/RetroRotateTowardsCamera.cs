// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5811

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroRotateTowardsCamera : MonoBehaviour
    {
        [global::System.NonSerialized] public Camera mainCamera; // 0x20
        // RVA: 0x4BBC80 VA: 0x1804BBC80
        public void Start()
        {
            Camera camera1 = Camera.main;
            this.mainCamera = camera1;
            Camera camera2 = this.mainCamera;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(camera2 == null))
            {
                return;
            }
            {} return;
        }
        // RVA: 0x4BBD10 VA: 0x1804BBD10
        public void Update()
        {
            Camera camera1 = this.mainCamera;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(camera1 != null))
            {
                return;
            }
            if (this.mainCamera != null)
            {
                goto L_1804bbecb;
            }
            Camera camera2 = this.mainCamera;
            L_1804bbeca:
            throw new NullReferenceException();
            L_1804bbecb:
            Transform transform1 = this.mainCamera.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real1 = vector31.x;
            float real2 = vector31.z;
            float real3 = vector31.y;
            Transform transform2 = this.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform2.position;
            Vector3 vector32 = Vector3.zero;
            float real4 = (real2 - vector31.z - Vector3.zero.z) * (real2 - vector31.z - Vector3.zero.z);
            float real5 = (0.0f - Vector3.zero.y) * (0.0f - Vector3.zero.y) + (real1 - vector31.x - vector32.x) * (real1 - vector31.x - vector32.x) + real4;
            if ((9.9999994e-11f > real5) == true)
            {
                float real6 = vector31.z;
                float real7 = Vector3.zero.y;
                float real8 = Vector3.zero.x;
                float real9 = real1 - vector31.x;
                float real10 = real2 - vector31.z;
            }
            else
            {
                float real11 = vector31.z;
                float real12 = Vector3.zero.y;
                float real13 = Vector3.zero.x;
                float real14 = real1 - vector31.x;
                float real15 = real2 - vector31.z;
                Vector3 vector33 = Vector3.zero;
                Transform transform3 = this.transform;
                float real16 = Mathf.Atan2(real14, real15);
                float real17 = real16 * 57.29578f * 0.017453292f;
                Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = -1.5707964f, y = real17, z = 0.0f });
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                float real23 = quaternion1.w;
                float real24 = quaternion1.z;
                float real25 = quaternion1.y;
                float real26 = quaternion1.x;
                float real27 = quaternion1.x;
                float real28 = quaternion1.y;
                float real29 = quaternion1.z;
                float real30 = quaternion1.w;
                transform3.rotation = new Quaternion { x = real26, y = real25, z = real24, w = real23 };
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public RetroRotateTowardsCamera() : base()
        {
            {} return;
        }
    }
}
