// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5400

using System;
using UnityEngine;

namespace Assets.Scripts._Data.Hats
{

    [Serializable]
    public partial class HatOrientation
    {
        public ECharacter character; // 0x10
        public EMeshForHat meshForHat; // 0x14
        public Vector3 pos; // 0x18
        public Vector3 rot; // 0x24
        public Vector3 scale; // 0x30
        // RVA: 0x3C2550 VA: 0x1803C2550
        public HatOrientation() : base()
        {
            this.scale.x = Vector3.one.x;
            this.scale.y = Vector3.one.y;
            float real1 = Vector3.one.z;
            this.scale.z = real1;
        }
    }
}
