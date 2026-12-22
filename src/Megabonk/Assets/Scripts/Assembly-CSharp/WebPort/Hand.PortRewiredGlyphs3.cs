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
    }
}
