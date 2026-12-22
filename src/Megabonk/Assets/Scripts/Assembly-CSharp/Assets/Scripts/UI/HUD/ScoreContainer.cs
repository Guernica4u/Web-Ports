// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5443

namespace Assets.Scripts.UI.HUD
{

    public partial class ScoreContainer
    {
        public string header; // 0x10
        public string description; // 0x18
        public bool isPositive; // 0x20
        public bool useSfx; // 0x21
        public float sizeMultiplier; // 0x24
        // RVA: 0x3EAF00 VA: 0x1803EAF00
        public ScoreContainer(string header, string description, bool isPositive, bool useSfx, float sizeMultiplier) : base()
        {
            this.sizeMultiplier = 1.0f;
            this.header = header;
            this.description = description;
            this.sizeMultiplier = sizeMultiplier;
            this.useSfx = useSfx;
            this.isPositive = isPositive;
        }
    }
}
