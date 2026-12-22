// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5584

using Assets.Scripts.Utility;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class StatusEffect
    {
        public EStatusEffect eStatusEffect; // 0x10
        public StatModifier[] modifiers; // 0x18
        public float expirationTime; // 0x20
        public float addedTime; // 0x24
        // RVA: 0x44EAC0 VA: 0x18044EAC0
        public StatusEffect(EStatusEffect eStatusEffect, float expirationTime, StatModifier[] modifiers) : base()
        {
            this.eStatusEffect = eStatusEffect;
            this.modifiers = modifiers;
            this.expirationTime = expirationTime;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.addedTime = MyTime.time;
        }
    }
}
