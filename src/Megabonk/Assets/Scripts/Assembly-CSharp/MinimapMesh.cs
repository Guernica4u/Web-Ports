// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4879

using Assets.Scripts.MapGeneration;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MinimapMesh : MonoBehaviour
{
    public MeshRenderer meshRenderer; // 0x20
    public MeshFilter meshFilter; // 0x28
    // RVA: 0x51CDC0 VA: 0x18051CDC0
    public void Set(Mesh mesh, Color fogColor)
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            object obj4;
            gameObject1.SetActive(true);
            if (this.meshFilter == null)
            {
                obj4 = this.meshFilter;
            }
            else
            {
                this.meshFilter.sharedMesh = mesh;
                if (this.meshRenderer == null)
                {
                    obj4 = this.meshRenderer;
                }
                else
                {
                    Material material1 = (Material)(((Renderer)(object)(this.meshRenderer)).sharedMaterial);
                    RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
                    if (material1 != null)
                    {
                        material1.SetFloat("_MinDistance", MapInfo.mapBoundsLower.y);
                        material1.SetFloat("_MaxDistance", MapInfo.mapBoundsUpper.y); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51CD30 VA: 0x18051CD30
    public Color GetSaturatedColor(Color color)
    {
        float num1 = default;
        float num2 = default;
        Color color1 = color;
        float num3 = default;
        long num4 = 0;
        Color.RGBToHSV(color1, out num1, out num2, out num3);
        num2 = (1f);
        num4 = unchecked((long)(((ulong)num4 & 0xffffffffffffff00) | (ulong)(byte)(1)));
        Color color2 = Color.HSVToRGB(num1, 1.0f, num3, true);
        return color2;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MinimapMesh() : base()
    {
        {} return;
    }
}
