// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5475

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    public partial class SettingHeader
    {
        public int index; // 0x10
        public string header; // 0x18
        // RVA: 0x411FC0 VA: 0x180411FC0
        public SettingHeader(int index, string header) : base()
        {
            this.index = index;
            this.header = header;
        }
    }
}
