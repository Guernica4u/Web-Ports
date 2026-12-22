// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5495

using System;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    [Serializable]
    public partial class MyStat
    {
        public string name; // 0x10
        public float value; // 0x18
        // RVA: 0x401450 VA: 0x180401450
        public MyStat(string name, float value) : base()
        {
            this.name = name;
            this.value = value;
        }
    }
}
