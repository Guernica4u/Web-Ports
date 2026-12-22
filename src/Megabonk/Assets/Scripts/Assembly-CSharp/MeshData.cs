// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4876

using System;
using UnityEngine;

public partial class MeshData
{
    public Vector3[] vertices; // 0x10
    public int[] triangles; // 0x18
    public Vector2[] uvs; // 0x20
    [global::System.NonSerialized] public int triangleIndex; // 0x28
    // RVA: 0x51C840 VA: 0x18051C840
    public MeshData(int meshWidth, int meshHeight) : base()
    {
        Vector3[] vector3Array1 = new Vector3[meshWidth * meshHeight];
        this.vertices = vector3Array1;
        Vector2[] vector2Array1 = new Vector2[meshWidth * meshHeight];
        this.uvs = vector2Array1;
        int[] intArray1 = new int[(meshHeight * 3 * 2 - 0x6) * (meshWidth - 0x1)];
        this.triangles = intArray1;
    }
    // RVA: 0x51C730 VA: 0x18051C730
    public void AddTriangle(int a, int b, int c)
    {
        if (this.triangles != null)
        {
            object obj1;
            int num1 = this.triangleIndex;
            long num2 = unchecked((long)(int)(num1));
            if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(this.triangles.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            this.triangles[num2] = a;
            if (this.triangles == null)
            {
                obj1 = this.triangles;
            }
            else
            {
                object obj2;
                int num3 = this.triangleIndex;
                long num4 = unchecked((long)(int)(num3)) + 1;
                if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(this.triangles.Length)))
                {
                    obj2 = this.triangles;
                    throw new IndexOutOfRangeException();
                }
                this.triangles[num4] = b;
                if (this.triangles == null)
                {
                    obj1 = this.triangles;
                }
                else
                {
                    int num5 = this.triangleIndex;
                    long num6 = unchecked((long)(int)(num5)) + 2;
                    if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(this.triangles.Length)))
                    {
                        obj2 = this.triangles;
                        throw new IndexOutOfRangeException();
                    }
                    this.triangles[num6] = c;
                    this.triangleIndex += 3;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51C7A0 VA: 0x18051C7A0
    public Mesh CreateMesh()
    {
        Mesh mesh1 = new Mesh();
        if (mesh1 == null)
        {
            throw new NullReferenceException();
        }
        mesh1.vertices = this.vertices;
        mesh1.triangles = this.triangles;
        mesh1.uv = this.uvs;
        mesh1.RecalculateNormals();
        return mesh1;
    }
}
