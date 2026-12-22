// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4892

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LookTowardsPlayer : MonoBehaviour
{
    public bool onlyXZ; // 0x20
    public bool lerp; // 0x21
    // RVA: 0x51B890 VA: 0x18051B890
    public void Update()
    {
        float real4;
        float real5;
        float real6;
        float real15;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!((bool)((UnityEngine.Object)(myPlayer1))))
        {
            return;
        }
        if (!(this.onlyXZ))
        {
            Transform transform1 = this.transform;
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                Transform transform2 = myPlayer2.transform;
                if (transform1 != null)
                {
                    transform1.LookAt(transform2);
                    return;
                }
            }
        }
        else if (this.lerp)
        {
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 != null)
            {
                Transform transform3 = myPlayer3.transform;
                if (transform3 != null)
                {
                    Vector3 vector31 = transform3.position;
                    float real1 = vector31.x;
                    float real2 = vector31.y;
                    float real3 = vector31.z;
                    Transform transform4 = this.transform;
                    if (transform4 != null)
                    {
                        vector31 = transform4.position;
                        MyPlayer myPlayer4 = MyPlayer.Instance;
                        if (myPlayer4 == null)
                        {
                            real4 = vector31.z;
                            real5 = vector31.y;
                            real6 = vector31.x;
                        }
                        else
                        {
                            float real7 = vector31.z;
                            float real8 = vector31.y;
                            float real9 = vector31.x;
                            Transform transform5 = myPlayer4.transform;
                            if (transform5 != null)
                            {
                                vector31 = transform5.position;
                                float real10 = vector31.z;
                                float real11 = vector31.x;
                                float real12 = vector31.y;
                                Transform transform6 = this.transform;
                                if (transform6 != null)
                                {
                                    vector31 = transform6.position;
                                    float real13 = real1 - vector31.x;
                                    float real14 = real8 - vector31.y;
                                    real15 = real10 - vector31.z;
                                    float real16 = real8 - vector31.y;
                                    float real17 = real10 - vector31.z;
                                    float real18 = real1 - vector31.x;
                                    float real19 = vector31.x;
                                    float real20 = vector31.y;
                                    float real21 = vector31.z;
                                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real13, y = real14, z = real15 });
                                    float real22 = quaternion1.x;
                                    float real23 = quaternion1.y;
                                    float real24 = quaternion1.z;
                                    float real25 = quaternion1.w;
                                    float real26 = quaternion1.x;
                                    float real27 = quaternion1.y;
                                    float real28 = quaternion1.z;
                                    float real29 = quaternion1.w;
                                    Transform transform7 = this.transform;
                                    Transform transform8 = this.transform;
                                    if (transform8 != null)
                                    {
                                        Quaternion quaternion2 = transform8.rotation;
                                        float real30 = quaternion2.x;
                                        float real31 = quaternion2.y;
                                        float real32 = quaternion2.z;
                                        float real33 = quaternion2.w;
                                        float real34 = quaternion2.x;
                                        float real35 = quaternion2.y;
                                        float real36 = quaternion2.z;
                                        float real37 = quaternion2.w;
                                        float real38 = Time.deltaTime;
                                        Quaternion quaternion3 = Quaternion.Lerp(new Quaternion { x = real30, y = real31, z = real32, w = real33 }, new Quaternion { x = real22, y = real23, z = real24, w = real25 }, real38 + real38);
                                        if (transform7 == null)
                                        {
                                            float real39 = quaternion3.w;
                                            float real40 = quaternion3.z;
                                            float real41 = quaternion3.y;
                                            float real42 = quaternion3.x;
                                        }
                                        else
                                        {
                                            float real43 = quaternion3.w;
                                            float real44 = quaternion3.z;
                                            float real45 = quaternion3.y;
                                            float real46 = quaternion3.x;
                                            float real47 = quaternion3.x;
                                            float real48 = quaternion3.y;
                                            float real49 = quaternion3.z;
                                            float real50 = quaternion3.w;
                                            transform7.rotation = new Quaternion { x = real46, y = real45, z = real44, w = real43 };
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
        else
        {
            Transform transform9 = this.transform;
            MyPlayer myPlayer5 = MyPlayer.Instance;
            if (myPlayer5 != null)
            {
                Transform transform10 = myPlayer5.transform;
                if (transform10 != null)
                {
                    Vector3 vector32 = transform10.position;
                    float real51 = vector32.x;
                    float real52 = vector32.y;
                    float real53 = vector32.z;
                    Transform transform11 = this.transform;
                    if (transform11 != null)
                    {
                        vector32 = transform11.position;
                        MyPlayer myPlayer6 = MyPlayer.Instance;
                        if (myPlayer6 == null)
                        {
                            float real54 = vector32.y;
                            float real55 = vector32.x;
                            float real56 = vector32.z;
                        }
                        else
                        {
                            float real57 = vector32.y;
                            float real58 = vector32.x;
                            float real59 = vector32.z;
                            Transform transform12 = myPlayer6.transform;
                            if (transform12 != null)
                            {
                                Vector3 vector33 = transform12.position;
                                if (transform9 == null)
                                {
                                    real4 = vector33.z;
                                    real5 = vector33.y;
                                    real6 = vector33.x;
                                }
                                else
                                {
                                    real15 = vector33.z;
                                    float real60 = vector33.z;
                                    float real61 = vector33.y;
                                    float real62 = vector33.x;
                                    transform9.LookAt(new Vector3 { x = real51, y = real57, z = real60 });
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LookTowardsPlayer() : base()
    {
        {} return;
    }
}
