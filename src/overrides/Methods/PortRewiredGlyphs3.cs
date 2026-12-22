using System;
using System.Collections.Generic;
using Rewired;
using TMPro;
using UnityEngine;

// Third batch of hand-ported Rewired glyph members (helper prefix Rg3_): the rest of
// Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper and its nested types.
//
// Ported here:
//   UnityUITextMeshProGlyphHelper.TryGetControllerElementGlyphsOrText(ControllerElementTag, List<GlyphOrText>)
//   UnityUITextMeshProGlyphHelper.TryAssignSprite(Sprite, string)
//
// Skipped, all property accessors (the pipeline only matches methods and constructors, so
// get_/set_ members stay stubbed):
//   get_tagHandlers, get_spriteMaterialProperties, set_spriteMaterialProperties,
//   set_spriteOptions, SpriteMaterialProperties.get_Default, TMProSpriteOptions.get_Default,
//   TMProSprite_AssetV1_0_0.get_position, TMProSprite_AssetV1_0_0.set_pivot,
//   TMProSprite_AssetV1_1_0 get/set width, height, xOffset, yOffset, xAdvance and position,
//   TMProSprite_AssetV1_1_0.get_name, TMProSprite_AssetV1_1_0.get_sprite,
//   TMPro_SpriteCharacter.get_glyph, TMPro_SpriteCharacter.get_name,
//   TMPro_SpriteGlyph.get_sprite.
// Skipped, signature-id collision:
//   Tag.Pool.Return(Tag) - the abstract Pool.Return and the Pool<T>.Return override share one
//   signature id (generic arity is dropped when members are matched), so a single hand body
//   would replace the abstract contract and the override would stay stubbed.
//
// Known limitation: TryAssignSprite assigns through the ITMProSprite properties exactly like
// the recovered body, but the TMProSprite_AssetV1_1_0 setters for width, height, xOffset,
// yOffset, xAdvance and position are stubbed accessors (see above), so on TMP 1.1+ those
// metrics stay at their defaults while scale, pivot, name, sprite and the sprite tables update.

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {
        // RVA: 0x3D14B0
        // Returns the glyphs (or fallback text) for a controller-element tag. When both a
        // primary and a secondary element map are found it first tries the combined
        // identifier, then each map on its own; each map's glyphs win over its text.
        public bool TryGetControllerElementGlyphsOrText(UnityUITextMeshProGlyphHelper.ControllerElementTag tag, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
        {
            if (tag == null) return false;
            this._tempAems.Clear();
            ActionElementMap aem1;
            ActionElementMap aem2;
            if (!GlyphTools.TryGetActionElementMaps(tag.playerId, tag.actionId, tag.actionRange, this.GetOptionsOrDefault(), this._tempAems, out aem1, out aem2))
                return false;
            if (aem1 != null && aem2 != null)
            {
                this._tempAems.Clear();
                this._tempAems.Add(aem1);
                this._tempAems.Add(aem2);
                UnityUITextMeshProGlyphHelper.GlyphOrText glyphOrText = default;
                if (UnityUITextMeshProGlyphHelper.IsGlyphAllowed(tag.type))
                {
                    object glyph;
                    if (ActionElementMap.TryGetCombinedElementIdentifierGlyph(this._tempAems, out glyph))
                    {
                        string glyphKey;
                        if (ActionElementMap.TryGetCombinedElementIdentifierFinalGlyphKey(this._tempAems, out glyphKey))
                        {
                            glyphOrText.glyphKey = glyphKey;
                            glyphOrText.sprite = glyph as Sprite;
                            results.Add(glyphOrText);
                            return true;
                        }
                    }
                }
                if (UnityUITextMeshProGlyphHelper.IsTextAllowed(tag.type))
                {
                    string name;
                    if (ActionElementMap.TryGetCombinedElementIdentifierName(this._tempAems, out name))
                    {
                        glyphOrText.name = name;
                        results.Add(glyphOrText);
                        return true;
                    }
                }
            }
            // The native code always runs both single-map attempts and returns their OR.
            return this.Rg3_AddGlyphsOrText(aem1, tag.type, results) | this.Rg3_AddGlyphsOrText(aem2, tag.type, results);
        }

        // One single-map attempt: clears the temp glyph/key lists, adds every glyph/key pair
        // when glyphs are allowed, else the element identifier name when text is allowed.
        private bool Rg3_AddGlyphsOrText(ActionElementMap aem, UnityUITextMeshProGlyphHelper.DisplayType displayType, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
        {
            this._tempGlyphs.Clear();
            this._tempKeys.Clear();
            if (aem == null || this._tempGlyphs == null || results == null) return false;
            if (UnityUITextMeshProGlyphHelper.IsGlyphAllowed(displayType))
            {
                int glyphCount = aem.GetElementIdentifierGlyphs<Sprite>(this._tempGlyphs);
                if (glyphCount > 0)
                {
                    aem.GetElementIdentifierFinalGlyphKeys(this._tempKeys);
                    if (this._tempKeys.Count != this._tempGlyphs.Count)
                    {
                        Debug.LogError("Rewired: Glyph key count does not match glyph count.");
                    }
                    else if (this._tempGlyphs.Count > 0)
                    {
                        for (int i = 0; i < this._tempGlyphs.Count; i++)
                        {
                            results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText
                            {
                                glyphKey = this._tempKeys[i],
                                sprite = this._tempGlyphs[i]
                            });
                        }
                        return true;
                    }
                }
            }
            if (UnityUITextMeshProGlyphHelper.IsTextAllowed(displayType))
            {
                results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText { name = aem.elementIdentifierName });
                return true;
            }
            return false;
        }

        // RVA: 0x3D0AA0
        // Makes sure the sprite is registered in the asset for its texture and, when the key
        // is new, fills in a sprite record (rect-derived metrics, options-driven offsets,
        // pivot at the left-middle) before adding it to the asset.
        public bool TryAssignSprite(Sprite sprite, string key)
        {
            UnityUITextMeshProGlyphHelper.Asset asset = this.GetOrCreateAsset(sprite);
            if (asset == null) return false;
            if (!asset._spriteAsset.Contains(key))
            {
                Rect rect = sprite.rect;
                UnityUITextMeshProGlyphHelper.ITMProSprite tmProSprite = UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CreateSprite();
                tmProSprite.width = rect.width;
                tmProSprite.height = rect.height;
                tmProSprite.position = new Vector2(rect.x, rect.y);
                tmProSprite.xOffset = rect.width * this._spriteOptions._offsetSizeMultiplier.x + this._spriteOptions._extraOffset.x;
                tmProSprite.yOffset = rect.height * this._spriteOptions._offsetSizeMultiplier.y + this._spriteOptions._extraOffset.y;
                tmProSprite.xAdvance = rect.width * this._spriteOptions._xAdvanceWidthMultiplier + this._spriteOptions._extraXAdvance;
                tmProSprite.scale = this._spriteOptions._scale;
                tmProSprite.pivot = new Vector2(rect.width * -0.5f, rect.height * 0.5f);
                tmProSprite.name = key;
                tmProSprite.hashCode = TMP_TextUtilities.GetSimpleHashCode(key);
                tmProSprite.sprite = sprite;
                asset._spriteAsset.AddSprite(tmProSprite);
            }
            if (!this._dirtyAssets.Contains(asset)) this._dirtyAssets.Add(asset);
            if (!this._currentlyUsedAssets.Contains(asset)) this._currentlyUsedAssets.Add(asset);
            return true;
        }
    }
}
