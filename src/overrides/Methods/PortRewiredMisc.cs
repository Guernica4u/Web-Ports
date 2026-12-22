using System.Collections.Generic;

// Rewired misc leftovers (helper prefix Rm_): Rewired.Utils.ExternalTools,
// Rewired.Localization.LocalizedStringProvider, Rewired.Glyphs.GlyphSetCollection,
// Rewired.Glyphs.GlyphSet.EntryBase / EntryBase<TValue> and Rewired.Glyphs.GlyphOrTextBase.
// Rewired_Core is an empty shell in this port and ReInput is never ready, so only members whose
// original body is provable are ported; everything else keeps the default/stub (NotPorted.Hit
// only logs, it does not throw) and is listed below with its reason.
//
// Ported:
//   GlyphSetCollection.IterateSetsRecursively() - the decompiler had inlined List<T>.Add; the
//       native body at 0x1803A3450 is exactly `List<GlyphSetCollection> l = new();
//       l.Add(this); return this.IterateSetsRecursively(l);` (version bump + item store then the
//       virtual Slot 5 call), so the raw WebPort.Raw.L list poking is replaced by List.Add.
//   GlyphOrTextBase..ctor() - one declaration on purpose: generic arity is dropped when members
//       are matched, so it replaces both GlyphOrTextBase() and
//       GlyphOrTextBase<TGlyphComponent,TGlyphGraphic,TTextComponent>(). The non-generic body is
//       0x1803321F0 (`jmp` base ctor, shared with LocalizedStringProviderBase()) and the generic
//       one is a shared generic body that can only be the same base call, so an empty
//       base-calling ctor is exact for the former and the only provable body for the latter.
//       MenuGlyphs.cs ports GlyphSet.EntryBase() the same way.
//
// Skipped, property accessors (the pipeline matches methods and constructors only):
//   ExternalTools.add/remove_XboxOneInput_OnGamepadStateChange,
//   GlyphSet.EntryBase<TValue>.get_value / set_value,
//   GlyphOrTextBase<T...>.get/set_textComponent, get/set_glyphComponent.
//
// Skipped, signature-id collision (see MenuGlyphs.cs / PortRewiredGlyphs.cs headers):
//   GlyphSet.EntryBase<TValue>.GetValue() - collides with the abstract EntryBase.GetValue().
//   GlyphOrTextBase<T...>.ShowText(string), ShowGlyph(object), Hide(TypeFlags) - collide with
//       the abstract contracts of the same names in the non-generic base.
//
// Skipped, shared generic body not recoverable (no metadata body, no RVA: generic-shared
// methods of generic types are absent from script.json and symmap.pkl, so there is nothing to
// disassemble):
//   GlyphOrTextBase<T...>.ShowGlyph(TGlyphGraphic) - the one non-colliding generic member; its
//       body cannot be proven, and a guessed body would be an invented feature.
//
// Skipped, one native body and one signature id for two explicit interface implementations:
//   GlyphSetCollection._IterateSetsRecursively_d__9.GetEnumerator() - the generic and the
//       non-generic IEnumerable.GetEnumerator() share 0x1803AF810. portfix keys hand-ports by
//       namespace.Type.Member(paramTypes), so one hand declaration would overwrite *both*
//       declarations with the same text and the class would lose one interface (or get a
//       duplicate member). The stubs return default, which is safe for this dead code.
//
// Nothing left to port for:
//   LocalizedStringProvider - every method is already recovered (Initialize /
//       TryGetLocalizedString here, TryLoadLocalizedStringData in PortRewiredGlyphs2.cs);
//       only get_/set_ accessors remain and those are not portable.
//   ExternalTools - GetPlatformInitializer() calls Rewired.Utils.Platforms.Windows.Main,
//       a Windows-only platform type that does not exist in this port (the shelled
//       Rewired_Core has no Main type), so the call cannot be reproduced; all other members are
//       either already recovered or accessors / platform-only.

namespace Rewired.Glyphs
{
    public partial class GlyphSetCollection
    {
        // RVA: 0x3A3450
        public virtual IEnumerable<GlyphSet> IterateSetsRecursively()
        {
            List<GlyphSetCollection> processedCollections = new List<GlyphSetCollection>();
            processedCollections.Add(this);
            return this.IterateSetsRecursively(processedCollections);
        }
    }

    public abstract partial class GlyphOrTextBase
    {
        // RVA: 0x3321F0 (shared with LocalizedStringProviderBase()):
        // xor edx,edx ; jmp 0x1822A5C00 (MonoBehaviour ctor)
        public GlyphOrTextBase() : base() { }
    }
}
