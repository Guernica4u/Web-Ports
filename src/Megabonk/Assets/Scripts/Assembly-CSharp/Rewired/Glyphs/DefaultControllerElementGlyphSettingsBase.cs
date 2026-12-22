// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5297

using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Glyphs
{

    public abstract partial class DefaultControllerElementGlyphSettingsBase : MonoBehaviour
    {
        public ControllerElementGlyphSelectorOptions _options; // 0x20
        public GameObject _glyphOrTextPrefab; // 0x28
        public ControllerElementGlyphSelectorOptions options
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this._options;
            }
            // RVA: 0x3A1DF0 VA: 0x1803A1DF0
            set
            {
                this._options = value;
                this.SetDefaults();
            }
        }
        public GameObject glyphOrTextPrefab
        {
            // RVA: 0x375D50 VA: 0x180375D50
            get
            {
                return this._glyphOrTextPrefab;
            }
            // RVA: 0x3A1DC0 VA: 0x1803A1DC0
            set
            {
                this._glyphOrTextPrefab = value;
                this.SetDefaults();
            }
        }
        // RVA: 0x38A760 VA: 0x18038A760 Slot: 4
        public virtual void OnEnable()
        {
            this.SetDefaults();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public virtual void OnDisable()
        {
        }
        // RVA: 0x3A1D80 VA: 0x1803A1D80 Slot: 6
        public virtual void SetDefaults()
        {
            this.SetDefaultOptions();
            this.SetDefaultGlyphOrTextPrefab();
        }
        // RVA: 0x3A1D20 VA: 0x1803A1D20 Slot: 7
        public virtual void SetDefaultOptions()
        {
            ControllerElementGlyphSelectorOptions.s_defaultOptions = this._options;
        }
        public abstract void SetDefaultGlyphOrTextPrefab();
        // RVA: 0x3321F0 VA: 0x1803321F0
        public DefaultControllerElementGlyphSettingsBase() : base()
        {
            {} return;
        }
    }
}
