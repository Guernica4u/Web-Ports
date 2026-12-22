// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5485

using Inventory__Items__Pickups;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    public partial class CharacterProgression
    {
        public int xp; // 0x10
        public int numRuns; // 0x14
        [global::System.NonSerialized] public float xpModifier; // 0x18
        // RVA: 0x400830 VA: 0x180400830
        public void OnRunFinished(int xp)
        {
            int num1 = this.xp;
            int num2 = Mathf.RoundToInt((float)(xp) * this.xpModifier);
            this.numRuns += 1;
            this.xp = num2 + num1;
        }
        // RVA: 0x400780 VA: 0x180400780
        public int GetRank()
        {
            int num1 = this.xp;
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num2 = XpUtility.XpToLevel(num1);
            return num2 + 1;
        }
        // RVA: 0x4007D0 VA: 0x1804007D0
        public bool HasStar()
        {
            int num1 = this.xp;
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            int num2 = XpUtility.XpToLevel(num1);
            return num2 + 1 >= 100;
        }
        // RVA: 0x400870 VA: 0x180400870
        public CharacterProgression() : base()
        {
            this.xpModifier = 0.1f;
        }
    }
}
