using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5294

using Rewired;
using System;
using System.Runtime.CompilerServices;

namespace Rewired.Glyphs
{

    [Serializable]
    public partial class ControllerElementGlyphSelectorOptions
    {
        public bool _useLastActiveController = true; // 0x10
        public ControllerType[] _controllerTypeOrder; // 0x18
        public static ControllerElementGlyphSelectorOptions s_defaultOptions; // static @0x0
        public bool useLastActiveController
        {
            // RVA: 0x3848E0 VA: 0x1803848E0
            get
            {
                return this._useLastActiveController;
            }
            // RVA: 0x3A10E0 VA: 0x1803A10E0
            set
            {
                this._useLastActiveController = value;
            }
        }
        public ControllerType[] controllerTypeOrder
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this._controllerTypeOrder;
            }
            // RVA: 0x39F390 VA: 0x18039F390
            set
            {
                this._controllerTypeOrder = value;
            }
        }
        public static ControllerElementGlyphSelectorOptions defaultOptions
        {
            // RVA: 0x3A0F80 VA: 0x1803A0F80
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.ControllerElementGlyphSelectorOptions.get_defaultOptions"); return default; }
            // RVA: 0x3A1080 VA: 0x1803A1080
            set
            {
                ControllerElementGlyphSelectorOptions.s_defaultOptions = value;
            }
        }
        // RVA: 0x3A0EB0 VA: 0x1803A0EB0 Slot: 4
        public virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
        {
            ControllerType[] controllerTypeArray1 = this._controllerTypeOrder;
            if (controllerTypeArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(index)) >= unchecked((uint)(this._controllerTypeOrder.Length)))
            {
                controllerType = ControllerType.Keyboard;
                return false;
            }
            ControllerType controllerType1 = controllerTypeArray1[unchecked((long)(int)(index))];
            controllerType = controllerType1;
            return true;
        }
        // RVA: 0x3A0EF0 VA: 0x1803A0EF0
        public ControllerElementGlyphSelectorOptions() : base()
        {
            this._controllerTypeOrder = new ControllerType[] { ControllerType.Joystick, ControllerType.Custom, ControllerType.Mouse, ControllerType.Keyboard };
        }
    }
}
