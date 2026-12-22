// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4663

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MenuCamera : MonoBehaviour
{
    public Transform defaultTransform; // 0x20
    public Transform characterSelectionTransform; // 0x28
    [global::System.NonSerialized] public Transform currentTransform; // 0x30
    public Camera camera; // 0x38
    // RVA: 0x357DB0 VA: 0x180357DB0
    public void Start()
    {
        if (this.camera == null)
        {
            throw new NullReferenceException();
        }
        this.camera.useOcclusionCulling = false;
        this.currentTransform = this.defaultTransform;
    }
    // RVA: 0x357D70 VA: 0x180357D70
    public void GoToCharacters()
    {
        Transform transform1 = this.characterSelectionTransform;
        this.currentTransform = transform1;
    }
    // RVA: 0x357D90 VA: 0x180357D90
    public void GoToMain()
    {
        this.currentTransform = this.defaultTransform;
    }
    // RVA: 0x357DF0 VA: 0x180357DF0
    public void Update()
    {
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            Transform transform3;
            Vector3 vector31 = transform2.position;
            if (this.currentTransform == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                transform3 = this.currentTransform;
            }
            else
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                vector31 = this.currentTransform.position;
                float real7 = vector31.x;
                float real8 = vector31.y;
                float real9 = vector31.z;
                float real10 = Time.deltaTime;
                float real11 = (0f > real10 * 1.5f) == true ? 0f : ((real10 * 1.5f) > (1.0f)) == false ? real10 * 1.5f : 1.0f;
                if (transform1 != null)
                {
                    transform1.position = new Vector3 { x = (real7 - real6) * real11 + real6, y = (real8 - real5) * real11 + real5, z = (real9 - real4) * real11 + real4 };
                    Transform transform4 = this.transform;
                    Transform transform5 = this.transform;
                    if (transform5 != null)
                    {
                        Quaternion quaternion1 = transform5.rotation;
                        if (this.currentTransform == null)
                        {
                            float real15 = quaternion1.w;
                            float real16 = quaternion1.z;
                            float real17 = quaternion1.y;
                            float real18 = quaternion1.x;
                            transform3 = this.currentTransform;
                        }
                        else
                        {
                            float real19 = quaternion1.w;
                            float real20 = quaternion1.z;
                            float real21 = quaternion1.y;
                            float real22 = quaternion1.x;
                            float real23 = quaternion1.x;
                            float real24 = quaternion1.y;
                            float real25 = quaternion1.z;
                            float real26 = quaternion1.w;
                            quaternion1 = this.currentTransform.rotation;
                            float real27 = quaternion1.x;
                            float real28 = quaternion1.y;
                            float real29 = quaternion1.z;
                            float real30 = quaternion1.w;
                            float real31 = quaternion1.x;
                            float real32 = quaternion1.y;
                            float real33 = quaternion1.z;
                            float real34 = quaternion1.w;
                            float real35 = Time.deltaTime;
                            Quaternion quaternion2 = Quaternion.Lerp(new Quaternion { x = real23, y = real24, z = real25, w = real26 }, new Quaternion { x = real27, y = real28, z = real29, w = real30 }, real35 * 1.5f);
                            if (transform4 == null)
                            {
                                float real36 = quaternion2.w;
                                float real37 = quaternion2.z;
                                float real38 = quaternion2.y;
                                float real39 = quaternion2.x;
                            }
                            else
                            {
                                float real40 = quaternion2.w;
                                float real41 = quaternion2.z;
                                float real42 = quaternion2.y;
                                float real43 = quaternion2.x;
                                float real44 = quaternion2.x;
                                float real45 = quaternion2.y;
                                float real46 = quaternion2.z;
                                float real47 = quaternion2.w;
                                transform4.rotation = new Quaternion { x = real43, y = real42, z = real41, w = real40 };
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MenuCamera() : base()
    {
        {} return;
    }
}
