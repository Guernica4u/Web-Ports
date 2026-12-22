// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5520

using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class MapParameters : ScriptableObject
    {
        public float volatility; // 0x18
        public float centerHeightTarget; // 0x1c
        public float slopeStrength; // 0x20
        public float yOffset; // 0x24
        public float flatMapBias; // 0x28
        public int size; // 0x2c
        public int scale; // 0x30
        public int tileWidth; // 0x34
        public int tileHeight; // 0x38
        public EBiasStrategy biasStrategy; // 0x3c
        public EHeightGenerationStrategy heightGenerationStrategy; // 0x40
        public int scaledTileWidth; // 0x44
        public int scaledTileHeight; // 0x48
        public StageData testStageData; // 0x50
        // RVA: 0x422DB0 VA: 0x180422DB0
        public void OnValidate()
        {
            int num1 = this.tileHeight;
            int num2 = this.scale;
            this.scaledTileHeight = num1 * num2;
            int num3 = this.tileWidth;
            int num4 = this.scale;
            this.scaledTileWidth = num3 * num4;
        }
        // RVA: 0x422DD0 VA: 0x180422DD0
        public MapParameters() : base()
        {
            this.volatility = 1.0f;
            this.size = 15;
            this.scale = 20;
            this.tileWidth = 2;
            this.tileHeight = 1;
            this.scaledTileWidth = 2;
            this.scaledTileHeight = 1;
        }
    }
}
