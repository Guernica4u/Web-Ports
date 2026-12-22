// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5534

using System;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    [Serializable]
    public partial class TileEdge
    {
        public Vector2Int direction; // 0x10
        public int offsetHeight; // 0x18
        public ETileEdgeType type; // 0x1c
        // RVA: 0x34A570 VA: 0x18034A570
        public TileEdge() : base()
        {
        }
    }
}
