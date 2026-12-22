// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5310

using Rewired.Glyphs;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{

    public partial class UnityUIControllerElementGlyph : ControllerElementGlyph
    {
        // RVA: 0x3B0690 VA: 0x1803B0690 Slot: 25
        public override GameObject GetDefaultGlyphOrTextPrefab()
        {
            return UnityUIControllerElementGlyphBase.defaultGlyphOrTextPrefab; /* tail */
        }
        // RVA: 0x3A1310 VA: 0x1803A1310
        public UnityUIControllerElementGlyph() : base()
        {
        }
    }
}
