// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5486

using System;
using UnityEngine.Localization;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    [Serializable]
    public partial class LocalizationKey
    {
        public string key; // 0x10
        public LocalizedString localizedValue; // 0x18
        // RVA: 0x4014A0 VA: 0x1804014A0
        public LocalizationKey(string key, LocalizedString localizedValue) : base()
        {
            this.key = key;
            this.localizedValue = localizedValue;
        }
    }
}
