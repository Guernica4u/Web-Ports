// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5450

namespace Assets.Scripts.UI.Debug
{

    public partial class CommandUtility
    {
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void SetValue(string commandId, object value)
        {
        }
        // RVA: 0x3522C0 VA: 0x1803522C0
        public float GetValue(string commandId)
        {
            return 0f;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public CommandUtility() : base()
        {
        }
    }
}
