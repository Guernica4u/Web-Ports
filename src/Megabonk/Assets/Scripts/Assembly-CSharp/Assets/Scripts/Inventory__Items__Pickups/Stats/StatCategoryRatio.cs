// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5578

using System;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    [Serializable]
    public partial class StatCategoryRatio
    {
        public EStatCategory category; // 0x10
        public float value; // 0x14
        // RVA: 0x44C910 VA: 0x18044C910
        public StatCategoryRatio(EStatCategory category, float value) : base()
        {
            this.value = value;
            this.category = category;
        }
    }
}
