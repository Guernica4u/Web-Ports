// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5309

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Glyphs
{

    [Serializable]
    public partial class SpriteGlyphSet : GlyphSet
    {
        public List<SpriteGlyphSet.Entry> _glyphs; // 0x20
        public List<SpriteGlyphSet.Entry> glyphs
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this._glyphs;
            }
            // RVA: 0x3734A0 VA: 0x1803734A0
            set
            {
                this._glyphs = value;
            }
        }
        public override int glyphCount
        {
            // RVA: 0x3AF280 VA: 0x1803AF280
            get
            {
                if (this._glyphs == null)
                {
                    return 0;
                }
                int num1 = global::WebPort.Raw.L(this._glyphs)._size;
                return num1;
            }
        }
        // RVA: 0x3AF1C0 VA: 0x1803AF1C0 Slot: 5
        public override GlyphSet.EntryBase GetEntry(int index)
        {
            if (this._glyphs == null)
            {
                return null;
            }
            if (unchecked((uint)(index)) >= unchecked((uint)(global::WebPort.Raw.L(this._glyphs)._size)))
            {
                ArgumentOutOfRangeException argumentOutOfRangeException1 = new ArgumentOutOfRangeException("index");
                throw argumentOutOfRangeException1;
            }
            return this._glyphs[index];
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public SpriteGlyphSet() : base()
        {
        }

        [Serializable]
        public partial class Entry : GlyphSet.EntryBase<Sprite>
        {
            // RVA: 0x3A2350 VA: 0x1803A2350
            public Entry() : base()
            {
            }
        }
    }
}
