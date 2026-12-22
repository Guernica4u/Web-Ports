// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5300

using System;
using UnityEngine;

namespace Rewired.Glyphs
{

    public abstract partial class GlyphOrTextBase<TGlyphComponent, TGlyphGraphic, TTextComponent> : GlyphOrTextBase where TGlyphComponent : Behaviour where TGlyphGraphic : class where TTextComponent : Behaviour
    {
        public TTextComponent _textComponent;
        public TGlyphComponent _glyphComponent;
        public TTextComponent textComponent
        {
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.get_textComponent"); return default; }
            set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.set_textComponent"); }
        }
        public TGlyphComponent glyphComponent
        {
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.get_glyphComponent"); return default; }
            set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.set_glyphComponent"); }
        }
        public abstract TGlyphGraphic glyphGraphic { get; set; }
        public override void ShowText(string text)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.ShowText(string)"); }
        public override void ShowGlyph(object glyph)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.ShowGlyph(object)"); }
        public virtual void ShowGlyph(TGlyphGraphic glyph)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.ShowGlyph(TGlyphGraphic)"); }
        public override void Hide(GlyphOrTextBase.TypeFlags flags)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase.Hide(GlyphOrTextBase.TypeFlags)"); }
        public GlyphOrTextBase() : base()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphOrTextBase..ctor()"); }
    }
}
