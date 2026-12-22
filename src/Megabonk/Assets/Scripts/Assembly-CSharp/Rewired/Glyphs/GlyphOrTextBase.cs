// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5299

using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Glyphs
{

    public abstract partial class GlyphOrTextBase : MonoBehaviour
    {
        public abstract string textString { get; set; }
        public abstract void ShowText(string text);
        public abstract void ShowGlyph(object glyph);
        // RVA: 0x3A2390 VA: 0x1803A2390 Slot: 8
        public virtual void Hide()
        {
            this.Hide(GlyphOrTextBase.TypeFlags.All);
        }
        public abstract void Hide(GlyphOrTextBase.TypeFlags flags);
        // RVA: 0x3321F0 VA: 0x1803321F0
        public GlyphOrTextBase() : base()
        {
            {} return;
        }

        public enum TypeFlags
        {
            None = 0,
            Glyph = 1,
            Text = 2,
            All = -1,
        }
    }
}
