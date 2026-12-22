// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4872

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MapDisplay : MonoBehaviour
{
    public Renderer textureRender; // 0x20
    public MeshFilter meshFilter; // 0x28
    public MeshRenderer meshRenderer; // 0x30
    public MeshCollider meshCollider; // 0x38
    // RVA: 0x509800 VA: 0x180509800
    public void DrawTexture(Texture2D texture)
    {
        Renderer renderer1;
        if (this.textureRender == null)
        {
            renderer1 = this.textureRender;
        }
        else
        {
            Material material1 = (Material)(((Renderer)(object)(this.textureRender)).sharedMaterial);
            if (material1 != null)
            {
                material1.mainTexture = texture;
                if (this.textureRender == null)
                {
                    renderer1 = this.textureRender;
                }
                else
                {
                    Transform transform1 = this.textureRender.transform;
                    if (texture != null)
                    {
                        int num1 = texture.width;
                        int num2 = texture.height;
                        if (transform1 == null)
                        {
                            float real1 = (float)(num2);
                            float real2 = (float)(num1);
                        }
                        else
                        {
                            float real3 = (float)(num1);
                            float real4 = (float)(num2);
                            transform1.localScale = new Vector3 { x = (float)(num1), y = 1.0f, z = (float)(num2) };
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x509790 VA: 0x180509790
    public void DrawMesh(MeshData meshData)
    {
        if (meshData != null)
        {
            MeshFilter meshFilter1 = this.meshFilter;
            Mesh mesh1 = meshData.CreateMesh();
            if (meshFilter1 != null)
            {
                meshFilter1.sharedMesh = mesh1;
                if (this.meshFilter == null)
                {
                    var obj5 = this.meshFilter;
                }
                else
                {
                    MeshCollider meshCollider1 = this.meshCollider;
                    Mesh mesh2 = this.meshFilter.sharedMesh;
                    if (meshCollider1 != null)
                    {
                        meshCollider1.sharedMesh = mesh2; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapDisplay() : base()
    {
        {} return;
    }
}
