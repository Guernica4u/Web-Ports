// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5556

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    [Serializable]
    public partial class WeaponUpgrade
    {
        public List<StatModifier> statModifiers; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public WeaponUpgrade() : base()
        {
        }
    }
}
