// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5295

using System;
using UnityEngine;

namespace Rewired.Glyphs
{

    [Serializable]
    public partial class ControllerElementGlyphSelectorOptionsSO : ControllerElementGlyphSelectorOptionsSOBase
    {
        public ControllerElementGlyphSelectorOptions _options; // 0x18
        public override ControllerElementGlyphSelectorOptions options
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this._options;
            }
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public ControllerElementGlyphSelectorOptionsSO() : base()
        {
        }
    }
}
