// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5745

using System;
using UnityEngine;

namespace Assets.Scripts.Game.MapGeneration
{

    [Serializable]
    public partial class StageTilePrefabs
    {
        public GameObject[] flatTilePrefabs; // 0x10
        public float populateTilesRatio; // 0x18
        public GameObject[] mapSpecificTilesPrefabs; // 0x20
        public int numSpecificTiles; // 0x28
        // RVA: 0x486C70 VA: 0x180486C70
        public StageTilePrefabs() : base()
        {
            this.populateTilesRatio = 0.25f;
        }
    }
}
