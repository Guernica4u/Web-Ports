// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5290

using Rewired;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Rewired.Glyphs
{

    public abstract partial class ControllerElementGlyph : ControllerElementGlyphBase
    {
        [global::System.NonSerialized] public ActionElementMap _actionElementMap; // 0x48
        [global::System.NonSerialized] public ControllerElementIdentifier _controllerElementIdentifier; // 0x50
        [global::System.NonSerialized] public AxisRange _axisRange; // 0x58
        public ActionElementMap actionElementMap
        {
            // RVA: 0x33D830 VA: 0x18033D830
            get
            {
                return this._actionElementMap;
            }
            // RVA: 0x3A1330 VA: 0x1803A1330
            set
            {
                this._actionElementMap = value;
            }
        }
        public ControllerElementIdentifier controllerElementIdentifier
        {
            // RVA: 0x390370 VA: 0x180390370
            get
            {
                return this._controllerElementIdentifier;
            }
            // RVA: 0x3A1350 VA: 0x1803A1350
            set
            {
                this._controllerElementIdentifier = value;
            }
        }
        public AxisRange axisRange
        {
            // RVA: 0x3A1320 VA: 0x1803A1320
            get
            {
                return this._axisRange;
            }
            // RVA: 0x3A1340 VA: 0x1803A1340
            set
            {
                this._axisRange = value;
            }
        }
        // RVA: 0x3A10F0 VA: 0x1803A10F0 Slot: 13
        public override void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (ReInput.isReady)
            {
                GameObject gameObject1 = this._lastGlyphOrTextPrefab;
                GameObject gameObject2 = this.GetGlyphOrTextPrefabOrDefault();
                RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
                if (gameObject1 != gameObject2)
                {
                    GameObject gameObject3 = this.GetGlyphOrTextPrefabOrDefault();
                    this._lastGlyphOrTextPrefab = gameObject3;
                    this.RequireRebuild();
                }
            }
            if (!ReInput.isReady)
            {
                return;
            }
            if (this._actionElementMap != null)
            {
                int num1 = this.ShowGlyphsOrText(this._actionElementMap);
            }
            else if (this._controllerElementIdentifier == null)
            {
                this.Hide();
                return;
            }
            else if (this._actionElementMap != null)
            {
                int num2 = this.ShowGlyphsOrText(this._actionElementMap);
            }
            else if (this._controllerElementIdentifier == null)
            {
            }
            else
            {
                int num3 = this.ShowGlyphsOrText(this._controllerElementIdentifier, this._axisRange);
            }
            this.EvaluateObjectVisibility();
        }
        // RVA: 0x3A1310 VA: 0x1803A1310
        public ControllerElementGlyph() : base()
        {
        }
    }
}
