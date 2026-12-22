using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hand-ported Rewired glyph / TMP helper members (recovered from native disassembly).
// Rewired_Core is an empty shell in this port and ReInput is never ready; these are the
// data-manipulation members that do not need the input runtime.
// GlyphSet.EntryBase<TValue>.GetValue is skipped: its signature id collides with the abstract
// EntryBase.GetValue (generic arity is dropped when members are matched), and the concrete
// SpriteGlyphSet.Entry.GetValue is already hand-ported in MenuGlyphs.cs.

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {
        public partial struct GlyphOrText
        {
        }

        public partial struct TMProSpriteOptions
        {
        }

        public partial class Asset
        {
        }

        public partial class TMProSprite_AssetV1_0_0
        {
        }

        public abstract partial class Tag
        {
            public abstract partial class Pool
            {

                private void Rg_Init() { }
            }

            public sealed partial class Pool<T> where T : UnityUITextMeshProGlyphHelper.Tag, new()
            {
                private void Rg_Init() { this._list = new List<T>(); }

                // Return(Tag) is skipped: it shares its signature id with the abstract Pool.Return,
                // so one hand body would replace the abstract contract as well.
            }
        }
    }
}

namespace Rewired.Glyphs
{
    public partial class GlyphSetCollection
    {
        public sealed partial class _IterateSetsRecursively_d__9
        {
        }
    }
}

namespace Rewired.Utils
{
    public partial class ExternalTools
    {
    }
}
