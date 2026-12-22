// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5781

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Camera
{

    public partial class MinimapArrow : MonoBehaviour
    {
        public Transform target; // 0x20
        public MeshRenderer arrowRenderer; // 0x28
        [global::System.NonSerialized] public Material material; // 0x30
        // RVA: 0x4B1650 VA: 0x1804B1650
        public void Set(Transform target, Color color)
        {
            object obj5;
            this.target = target;
            if (this.arrowRenderer == null)
            {
                obj5 = this.arrowRenderer;
            }
            else
            {
                Material material1 = (Material)(((Renderer)(object)(this.arrowRenderer)).material);
                this.material = material1;
                if (this.material == null)
                {
                    obj5 = this.material;
                }
                else
                {
                    Color color1 = color;
                    this.material.SetColor("_Color", color1);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B15C0 VA: 0x1804B15C0
        public void OnDestroy()
        {
            Material material1 = this.material;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (material1 != null)
            {
                Material material2 = this.material;
                UnityEngine.Object.Destroy(material2);
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public MinimapArrow() : base()
        {
            {} return;
        }
    }
}
