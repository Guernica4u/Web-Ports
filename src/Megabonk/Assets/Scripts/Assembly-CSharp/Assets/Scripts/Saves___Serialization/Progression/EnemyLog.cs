// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5487

using System;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    [Serializable]
    public partial class EnemyLog
    {
        public int kills; // 0x10
        public int currentChallengeTier; // 0x14
        // RVA: 0x34A570 VA: 0x18034A570
        public EnemyLog() : base()
        {
        }
    }
}
