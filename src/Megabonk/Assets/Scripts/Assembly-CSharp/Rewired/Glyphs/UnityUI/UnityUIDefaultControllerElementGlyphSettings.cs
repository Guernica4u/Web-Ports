// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5312

using Rewired.Glyphs;

using static __SharedBodyStubs;

namespace Rewired.Glyphs.UnityUI
{

    public partial class UnityUIDefaultControllerElementGlyphSettings : DefaultControllerElementGlyphSettingsBase
    {
        // RVA: 0x3B0860 VA: 0x1803B0860 Slot: 8
        public override void SetDefaultGlyphOrTextPrefab()
        {
            UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab = this._glyphOrTextPrefab;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public UnityUIDefaultControllerElementGlyphSettings() : base()
        {
            {} return;
        }
    }
}
