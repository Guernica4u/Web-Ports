// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5296

using System;
using UnityEngine;

namespace Rewired.Glyphs
{

    [Serializable]
    public abstract partial class ControllerElementGlyphSelectorOptionsSOBase : ScriptableObject
    {
        public abstract ControllerElementGlyphSelectorOptions options { get; }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public ControllerElementGlyphSelectorOptionsSOBase() : base()
        {
        }
    }
}
