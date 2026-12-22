// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5582

using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public static partial class StatScaling
    {
        // RVA: 0x44D880 VA: 0x18044D880
        public static float HyperbolicScaling(float input, float maxValue = 1.0f, float scaling = 0.5f)
        {
            return input / (input + scaling) * maxValue;
        }
        // RVA: 0x44D890 VA: 0x18044D890
        public static float PowerScaling(float inputValue, float maxInputValue, float maxValue, float diminishingEffect)
        {
            float real1 = (inputValue < maxInputValue ? inputValue : maxInputValue);
            float real2 = Mathf.Pow(1.0f - (0f > real1 ? 0f : real1) / maxInputValue, diminishingEffect);
            return (1.0f - real2) * maxValue;
        }
    }
}
