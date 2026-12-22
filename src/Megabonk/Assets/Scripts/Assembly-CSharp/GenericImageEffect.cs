// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5218

using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;
[ExecuteInEditMode] 
public partial class GenericImageEffect : MonoBehaviour
{
    public Material material; // 0x20
    // RVA: 0x386750 VA: 0x180386750
    public void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        Material material1 = this.material;
        RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
        if (material1 != null)
        {
            Material material2;
            if (1 != 0)
            {
                material2 = this.material;
            }
            else
            {
                Material material3 = this.material;
                RuntimeHelpers.RunClassConstructor(typeof(Graphics).TypeHandle);
                material2 = material3;
            }
            Graphics.Blit(src, dest, material2); return;
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(Graphics).TypeHandle);
            Graphics.Blit(src, dest); return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GenericImageEffect() : base()
    {
        {} return;
    }
}
