// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5314

using Rewired.Glyphs;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

namespace Rewired.Glyphs.UnityUI
{

    public partial class UnityUIGlyphOrText : GlyphOrTextBase<Image, Sprite, Text>
    {
        public override string textString
        {
            // RVA: 0x3B1030 VA: 0x1803B1030
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIGlyphOrText.get_textString"); return default; }
            // RVA: 0x3B1180 VA: 0x1803B1180
            set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIGlyphOrText.set_textString"); }
        }
        public override Sprite glyphGraphic
        {
            // RVA: 0x3B0FA0 VA: 0x1803B0FA0
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIGlyphOrText.get_glyphGraphic"); return default; }
            // RVA: 0x3B10E0 VA: 0x1803B10E0
            set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIGlyphOrText.set_glyphGraphic"); }
        }
        // RVA: 0x3B0F60 VA: 0x1803B0F60
        public UnityUIGlyphOrText() : base()
        {
        }
    }
}
