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
            // string.Equals with StringComparison.Ordinal, Unity object == for the sprite.
            public override bool Equals(object obj)
            {
                if (!(obj is UnityUITextMeshProGlyphHelper.GlyphOrText)) return false;
                UnityUITextMeshProGlyphHelper.GlyphOrText other = (UnityUITextMeshProGlyphHelper.GlyphOrText)obj;
                return string.Equals(this.glyphKey, other.glyphKey, StringComparison.Ordinal)
                    && this.sprite == other.sprite
                    && string.Equals(this.name, other.name, StringComparison.Ordinal);
            }

            // 17/29 hash combine over glyphKey, sprite, name (constant 493 = 17 * 29).
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 29 + this.glyphKey.GetHashCode();
                    hash = hash * 29 + this.sprite.GetHashCode();
                    hash = hash * 29 + this.name.GetHashCode();
                    return hash;
                }
            }
        }

        public partial struct TMProSpriteOptions
        {
            // Scale and the two scalars are exact; the Vector2s use squared distance < 1e-10f.
            public override bool Equals(object obj)
            {
                if (!(obj is UnityUITextMeshProGlyphHelper.TMProSpriteOptions)) return false;
                UnityUITextMeshProGlyphHelper.TMProSpriteOptions other = (UnityUITextMeshProGlyphHelper.TMProSpriteOptions)obj;
                float offsetDx = other._offsetSizeMultiplier.x - this._offsetSizeMultiplier.x;
                float offsetDy = other._offsetSizeMultiplier.y - this._offsetSizeMultiplier.y;
                float extraDx = other._extraOffset.x - this._extraOffset.x;
                float extraDy = other._extraOffset.y - this._extraOffset.y;
                return this._scale == other._scale
                    && offsetDx * offsetDx + offsetDy * offsetDy < 1e-10f
                    && extraDx * extraDx + extraDy * extraDy < 1e-10f
                    && this._xAdvanceWidthMultiplier == other._xAdvanceWidthMultiplier
                    && this._extraXAdvance == other._extraXAdvance;
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 29 + this._scale.GetHashCode();
                    hash = hash * 29 + (this._offsetSizeMultiplier.x.GetHashCode() ^ (this._offsetSizeMultiplier.y.GetHashCode() << 2));
                    hash = hash * 29 + (this._extraOffset.x.GetHashCode() ^ (this._extraOffset.y.GetHashCode() << 2));
                    hash = hash * 29 + this._xAdvanceWidthMultiplier.GetHashCode();
                    hash = hash * 29 + this._extraXAdvance.GetHashCode();
                    return hash;
                }
            }

            // the decompiled member is a plain method named op_Inequality, not a C# operator
            public static bool op_Inequality(UnityUITextMeshProGlyphHelper.TMProSpriteOptions a, UnityUITextMeshProGlyphHelper.TMProSpriteOptions b)
            {
                if (a._scale != b._scale) return true;
                float offsetDx = a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x;
                float offsetDy = a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y;
                if (!(offsetDx * offsetDx + offsetDy * offsetDy < 1e-10f)) return true;
                float extraDx = a._extraOffset.x - b._extraOffset.x;
                float extraDy = a._extraOffset.y - b._extraOffset.y;
                if (!(extraDx * extraDx + extraDy * extraDy < 1e-10f)) return true;
                if (a._xAdvanceWidthMultiplier != b._xAdvanceWidthMultiplier) return true;
                if (a._extraXAdvance != b._extraXAdvance) return true;
                return false;
            }
        }

        // Compares two glyph lists entry by entry with Ordinal string compares and Unity sprite ==.
        public static bool IsEqual(List<UnityUITextMeshProGlyphHelper.GlyphOrText> a, List<UnityUITextMeshProGlyphHelper.GlyphOrText> b)
        {
            if (a == null || b == null) throw new NullReferenceException();
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                UnityUITextMeshProGlyphHelper.GlyphOrText ga = a[i];
                UnityUITextMeshProGlyphHelper.GlyphOrText gb = b[i];
                if (!string.Equals(ga.glyphKey, gb.glyphKey, StringComparison.Ordinal)) return false;
                if (!(ga.sprite == gb.sprite)) return false;
                if (!string.Equals(ga.name, gb.name, StringComparison.Ordinal)) return false;
            }
            return true;
        }

        // Copies shader, keywords, _Color, render queue and GI flags between materials.
        public static void CopyMaterialProperties(Material source, Material destination)
        {
            if (source == null || destination == null) return;
            destination.shader = source.shader;
            destination.shaderKeywords = source.shaderKeywords;
            int colorId = Shader.PropertyToID("_Color");
            if (source.HasProperty(colorId) && destination.HasProperty(colorId))
                destination.color = source.color;
            destination.renderQueue = source.renderQueue;
            destination.globalIlluminationFlags = source.globalIlluminationFlags;
        }

        public partial class Asset
        {
            // new Material(base) or new Material(tmProShader); name "<HelperType> Material <id>"; HideInHierarchy.
            public static Material CreateMaterial(Material baseMaterial, uint id)
            {
                Material material;
                if (baseMaterial != null) material = new Material(baseMaterial);
                else material = new Material(UnityUITextMeshProGlyphHelper.Asset.tmProShader);
                material.name = typeof(UnityUITextMeshProGlyphHelper).Name + " Material " + id.ToString();
                material.hideFlags = HideFlags.HideInHierarchy;
                return material;
            }
        }

        public partial class TMProSprite_AssetV1_0_0
        {
            // the TMP 1.0 sprite record is a plain TMP_Sprite
            public TMProSprite_AssetV1_0_0() : base()
            {
                this.spriteInfo = new TMP_Sprite();
            }
        }

        public abstract partial class Tag
        {
            public abstract partial class Pool
            {
                // The non-generic Pool() and Pool<T>() constructors share one signature id, so a single
                // declaration replaces both; Rg_Init resolves per type (empty here, list creation below).
                public Pool() : base() { this.Rg_Init(); }

                private void Rg_Init() { }
            }

            public sealed partial class Pool<T> where T : UnityUITextMeshProGlyphHelper.Tag, new()
            {
                private void Rg_Init() { this._list = new List<T>(); }

                // pop the last pooled tag, else create one and bind it to this pool
                public T Get()
                {
                    if (this._list.Count != 0)
                    {
                        int index = this._list.Count - 1;
                        T item = this._list[index];
                        this._list.RemoveAt(index);
                        return item;
                    }
                    T created = new T();
                    created._pool = this;
                    return created;
                }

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
            // thread-affine iterator construction: remember the thread that created it
            public _IterateSetsRecursively_d__9(int __1__state) : base()
            {
                this.__1__state = __1__state;
                this.__l__initialThreadId = Environment.CurrentManagedThreadId;
            }

            // finally of the inner foreach: reset state and dispose the child enumerator
            public void __m__Finally1()
            {
                this.__1__state = -1;
                if (this.__7__wrap4 != null) ((IDisposable)this.__7__wrap4).Dispose();
            }

            // Generated iterator Dispose: only live states (-3 running / 2 suspended) do the finally work.
            void IDisposable.Dispose()
            {
                int state = this.__1__state;
                if (state != -3 && state != 2) return;
                this.__1__state = -1;
                if (this.__7__wrap4 != null) ((IDisposable)this.__7__wrap4).Dispose();
            }

            // State machine of IterateSetsRecursively(List): yields the non-null _sets, then walks _collections
            // (skipping circular ones) and yields each child collection's sets.
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    if (this.processedCollections == null) throw new ArgumentNullException("processedCollections");
                    if (this.__4__this == null) throw new NullReferenceException();
                    if (this.__4__this._sets != null)
                    {
                        this._setCount_5__2 = this.__4__this._sets.Count;
                        this._i_5__4 = 0;
                    }
                }
                else if (state == 1)
                {
                    this.__1__state = -1;
                    this._i_5__4++;
                }
                else if (state != 2) return false;

                if (state != 2 && this.__4__this._sets != null)
                {
                    while (this._i_5__4 < this._setCount_5__2)
                    {
                        if (this.__4__this._sets[this._i_5__4] == null) { this._i_5__4++; continue; }
                        this.__2__current = this.__4__this._sets[this._i_5__4];
                        this.__1__state = 1;
                        return true;
                    }
                }

                if (state != 2)
                {
                    if (this.__4__this == null) throw new NullReferenceException();
                    if (this.__4__this._collections == null) return false;
                    this._collectionCount_5__3 = this.__4__this._collections.Count;
                    this._i_5__4 = 0;
                }

                while (true)
                {
                    if (state != 2)
                    {
                        if (this._i_5__4 >= this._collectionCount_5__3) return false;
                        GlyphSetCollection collection = this.__4__this._collections[this._i_5__4];
                        if (collection == null) { this._i_5__4++; continue; }
                        if (this.processedCollections.Contains(collection)) { GlyphSetCollection.LogCircularDependency(); this._i_5__4++; continue; }
                        this.processedCollections.Add(collection);
                        this.__7__wrap4 = collection.IterateSetsRecursively(this.processedCollections).GetEnumerator();
                        this.__1__state = -3;
                    }
                    else
                    {
                        this.__1__state = -3;
                    }
                    state = 0;
                    if (this.__7__wrap4 == null) throw new NullReferenceException();
                    if (this.__7__wrap4.MoveNext())
                    {
                        this.__2__current = this.__7__wrap4.Current;
                        this.__1__state = 2;
                        return true;
                    }
                    this.__1__state = -1;
                    this.__7__wrap4.Dispose();
                    this.__7__wrap4 = null;
                    this._i_5__4++;
                }
            }
        }
    }
}

namespace Rewired.Utils
{
    public partial class ExternalTools
    {
        // Graphic graphic = graphic as Graphic; if (graphic == null) return false; return graphic.raycastTarget;
        public bool UnityUI_Graphic_GetRaycastTarget(object graphic)
        {
            UnityEngine.UI.Graphic g = graphic as UnityEngine.UI.Graphic;
            if (g == null) return false;
            return g.raycastTarget;
        }

        // Graphic graphic = graphic as Graphic; if (graphic == null) return; graphic.raycastTarget = value;
        public void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value)
        {
            UnityEngine.UI.Graphic g = graphic as UnityEngine.UI.Graphic;
            if (g == null) return;
            g.raycastTarget = value;
        }
    }
}
