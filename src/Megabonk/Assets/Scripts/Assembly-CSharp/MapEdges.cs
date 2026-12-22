// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4730

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MapEdges : MonoBehaviour
{
    public MeshRenderer edgeBot; // 0x20
    public MeshRenderer edgeTop; // 0x28
    // RVA: 0x499B80 VA: 0x180499B80
    public void Set(Vector3 worldCenter, Vector3 worldSize, StageData stageData)
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            object obj12;
            gameObject1.SetActive(true);
            if (this.edgeBot == null)
            {
                obj12 = this.edgeBot;
            }
            else
            {
                GameObject gameObject2 = this.edgeBot.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(true);
                    if (this.edgeTop == null)
                    {
                        obj12 = this.edgeTop;
                    }
                    else
                    {
                        GameObject gameObject3 = this.edgeTop.gameObject;
                        if (gameObject3 != null)
                        {
                            gameObject3.SetActive(true);
                            if (this.edgeBot == null)
                            {
                                obj12 = this.edgeBot;
                            }
                            else
                            {
                                Transform transform1 = this.edgeBot.transform;
                                float real1 = (worldSize.y * 0.5f * Vector3.up).x;
                                float real2 = worldSize.y * 0.5f * Vector3.up.y;
                                float real3 = worldSize.y * 0.5f * Vector3.up.z;
                                float real4 = worldCenter.z - real3;
                                float real5 = worldCenter.x - (worldSize.y * 0.5f * Vector3.up).x;
                                float real6 = worldCenter.y - worldSize.y * 0.5f * Vector3.up.y;
                                if (transform1 != null)
                                {
                                    float real7 = real5;
                                    float real8 = real6;
                                    float real9 = real4;
                                    float real10 = worldCenter.z - worldSize.y * 0.5f * Vector3.up.z;
                                    float real11 = worldSize.y * 0.5f * Vector3.up.z;
                                    float real12 = worldCenter.x - (worldSize.y * 0.5f * Vector3.up).x;
                                    float real13 = worldCenter.y - worldSize.y * 0.5f * Vector3.up.y;
                                    transform1.position = new Vector3 { x = real5, y = real6, z = real4 };
                                    if (this.edgeTop == null)
                                    {
                                        obj12 = this.edgeTop;
                                    }
                                    else
                                    {
                                        Transform transform2 = this.edgeTop.transform;
                                        float real14 = (worldSize.y * 0.5f * Vector3.up).x + worldCenter.x;
                                        float real15 = worldSize.y * 0.5f * Vector3.up.y + worldCenter.y;
                                        float real16 = worldSize.y * 0.5f * Vector3.up.z + worldCenter.z;
                                        if (transform2 != null)
                                        {
                                            real7 = real14;
                                            real8 = real15;
                                            real9 = real16;
                                            float real17 = worldSize.y * 0.5f * Vector3.up.z + worldCenter.z;
                                            transform2.position = new Vector3 { x = real14, y = real15, z = real16 };
                                            if (this.edgeBot == null)
                                            {
                                                obj12 = this.edgeBot;
                                            }
                                            else
                                            {
                                                Transform transform3 = this.edgeBot.transform;
                                                if (transform3 == null)
                                                {
                                                    float real18 = worldSize.x * 0.5f;
                                                    float real19 = worldSize.y * 0.5f;
                                                    float real20 = worldSize.z * 0.5f;
                                                }
                                                else
                                                {
                                                    real7 = worldSize.x * 0.5f;
                                                    real8 = worldSize.y * 0.5f;
                                                    real9 = worldSize.z * 0.5f;
                                                    transform3.localScale = new Vector3 { x = real7, y = real8, z = real9 };
                                                    if (this.edgeTop == null)
                                                    {
                                                        obj12 = this.edgeTop;
                                                    }
                                                    else
                                                    {
                                                        Transform transform4 = this.edgeTop.transform;
                                                        if (transform4 != null)
                                                        {
                                                            float real21 = worldSize.x * 0.5f;
                                                            Vector3 vector31 = transform4.localScale;
                                                            if (this.edgeTop == null)
                                                            {
                                                                float real22 = vector31.z;
                                                                float real23 = vector31.y;
                                                                float real24 = vector31.x;
                                                                obj12 = this.edgeTop;
                                                                float real25 = worldSize.z * 0.5f;
                                                            }
                                                            else
                                                            {
                                                                float real26 = vector31.z;
                                                                float real27 = vector31.y;
                                                                float real28 = vector31.x;
                                                                float real29 = worldSize.z * 0.5f;
                                                                Transform transform5 = this.edgeTop.transform;
                                                                if (transform5 != null)
                                                                {
                                                                    transform5.localScale = new Vector3 { x = real21, y = real27, z = real29 };
                                                                    if (stageData != null)
                                                                    {
                                                                        if (this.edgeBot == null)
                                                                        {
                                                                            obj12 = this.edgeBot;
                                                                        }
                                                                        else
                                                                        {
                                                                            ((Renderer)(object)(this.edgeBot)).material = (Material)(object)(stageData.triplanarMaterial);
                                                                            if (this.edgeTop == null)
                                                                            {
                                                                                obj12 = this.edgeTop;
                                                                            }
                                                                            else
                                                                            {
                                                                                ((Renderer)(object)(this.edgeTop)).material = (Material)(object)(stageData.triplanarMaterial); return;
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
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapEdges() : base()
    {
        {} return;
    }
}
