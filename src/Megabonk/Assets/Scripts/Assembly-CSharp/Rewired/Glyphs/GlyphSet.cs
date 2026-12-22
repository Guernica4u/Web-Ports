using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Rewired;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5304

using System;
using UnityEngine;

namespace Rewired.Glyphs
{

    [Serializable]
    public abstract partial class GlyphSet : ScriptableObject
    {
        public string[] _baseKeys; // 0x18
        public string[] baseKeys
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this._baseKeys;
            }
            // RVA: 0x39F390 VA: 0x18039F390
            set
            {
                this._baseKeys = value;
            }
        }
        public abstract int glyphCount { get; }
        public abstract GlyphSet.EntryBase GetEntry(int index);
        // RVA: 0x3804B0 VA: 0x1803804B0
        public GlyphSet() : base()
        {
        }

        [Serializable]
        public abstract partial class EntryBase
        {
            public string _key; // 0x10
            public string key
            {
                // RVA: 0x3A1E20 VA: 0x1803A1E20
                get
                {
                    return this._key;
                }
                // RVA: 0x3A1E30 VA: 0x1803A1E30
                set
                {
                    this._key = value;
                }
            }
            public abstract object GetValue();
            // RVA: 0x34A570 VA: 0x18034A570
            public EntryBase() : base() { }         }

        [Serializable]
        public abstract partial class EntryBase<TValue> : GlyphSet.EntryBase
        {
            public TValue _value;
            public TValue value
            {
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphSet.EntryBase.get_value"); return default; }
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphSet.EntryBase.set_value"); }
            }
            public override object GetValue()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphSet.EntryBase.GetValue()"); return default; }
            public EntryBase() : base() { }         }
    }
}
