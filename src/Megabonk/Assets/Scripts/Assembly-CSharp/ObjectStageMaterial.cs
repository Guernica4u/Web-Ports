// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4736

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ObjectStageMaterial : MonoBehaviour
{
    public ObjectStageMaterial.StageMaterial[] stageMaterials; // 0x20
    public MeshRenderer meshRenderer; // 0x28
    // RVA: 0x49AAB0 VA: 0x18049AAB0
    public void Start()
    {
        ObjectStageMaterial.StageMaterial stageMaterial1;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (this.stageMaterials != null)
        {
            goto L_18049ab8a;
        }
        L_18049ab83:
        throw new NullReferenceException();
        L_18049ab8a:
        int num1 = this.stageMaterials.Length;
        int num2 = MapController.index;
        int num3 = 0;
        while (!(num3 >= num1))
        {
            if (unchecked((uint)(num3)) >= unchecked((uint)(num1)))
            {
                throw new IndexOutOfRangeException();
            }
            stageMaterial1 = this.stageMaterials[unchecked((long)(int)(num3))];
            if (stageMaterial1 == null)
            {
                throw new NullReferenceException();
            }
            if (stageMaterial1.stageIndex == num2)
            {
                goto L_18049ab63;
            }
            num3 += 1;
        }
        return;
        L_18049ab63:
        if (this.meshRenderer == null)
        {
            throw new NullReferenceException();
        }
        ((Renderer)(object)(this.meshRenderer)).material = (Material)(object)(stageMaterial1.material); return;
        L_18049ab89:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x49AA20 VA: 0x18049AA20
    public void OnValidate()
    {
        MeshRenderer meshRenderer1 = this.meshRenderer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (meshRenderer1 == null)
        {
            MeshRenderer meshRenderer2 = (((Component)this)).GetComponent<MeshRenderer>();
            this.meshRenderer = meshRenderer2;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ObjectStageMaterial() : base()
    {
        {} return;
    }

    [Serializable]
    public partial class StageMaterial
    {
        public int stageIndex; // 0x10
        public Material material; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public StageMaterial() : base()
        {
        }
    }
}
