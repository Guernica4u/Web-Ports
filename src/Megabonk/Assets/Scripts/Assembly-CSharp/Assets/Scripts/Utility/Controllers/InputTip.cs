// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5412

namespace Assets.Scripts.Utility.Controllers
{

    public partial class InputTip
    {
        public string tip; // 0x10
        public string action; // 0x18
        public float extraDelay; // 0x20
        // RVA: 0x3E0F00 VA: 0x1803E0F00
        public InputTip(string tip, string action, float extraDelay) : base()
        {
            this.tip = tip;
            this.action = action;
            this.extraDelay = extraDelay;
        }
    }
}
