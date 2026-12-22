using System.Collections.Generic;
using Rewired;
using Rewired.Utils;
using UnityEngine;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5278

using Rewired.UI;
using System;
using System.Text;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{

    public partial class PlayerPointerEventData : PointerEventData
    {
        [global::System.NonSerialized] public int __field_playerId; // 0x180
        [global::System.NonSerialized] public int __field_inputSourceIndex; // 0x184
        [global::System.NonSerialized] public IMouseInputSource __field_mouseSource; // 0x188
        [global::System.NonSerialized] public ITouchInputSource __field_touchSource; // 0x190
        [global::System.NonSerialized] public PointerEventType __field_sourceType; // 0x198
        [global::System.NonSerialized] public int __field_buttonIndex; // 0x19c
        public int playerId
        {
            // RVA: 0x3A5880 VA: 0x1803A5880
            get
            {
                return this.__field_playerId;
            }
            // RVA: 0x3A58F0 VA: 0x1803A58F0
            set
            {
                this.__field_playerId = value;
            }
        }
        public int inputSourceIndex
        {
            // RVA: 0x3A5860 VA: 0x1803A5860
            get
            {
                return this.__field_inputSourceIndex;
            }
            // RVA: 0x3A58C0 VA: 0x1803A58C0
            set
            {
                this.__field_inputSourceIndex = value;
            }
        }
        public IMouseInputSource mouseSource
        {
            // RVA: 0x3A5870 VA: 0x1803A5870
            get
            {
                return this.__field_mouseSource;
            }
            // RVA: 0x3A58D0 VA: 0x1803A58D0
            set
            {
                this.__field_mouseSource = value;
            }
        }
        public ITouchInputSource touchSource
        {
            // RVA: 0x3A58A0 VA: 0x1803A58A0
            get
            {
                return this.__field_touchSource;
            }
            // RVA: 0x3A5910 VA: 0x1803A5910
            set
            {
                this.__field_touchSource = value;
            }
        }
        public PointerEventType sourceType
        {
            // RVA: 0x3A5890 VA: 0x1803A5890
            get
            {
                return this.__field_sourceType;
            }
            // RVA: 0x3A5900 VA: 0x1803A5900
            set
            {
                this.__field_sourceType = value;
            }
        }
        public int buttonIndex
        {
            // RVA: 0x3A5850 VA: 0x1803A5850
            get
            {
                return this.__field_buttonIndex;
            }
            // RVA: 0x3A58B0 VA: 0x1803A58B0
            set
            {
                this.__field_buttonIndex = value;
            }
        }
        // RVA: 0x3A5820 VA: 0x1803A5820
        public PlayerPointerEventData(EventSystem eventSystem) : base(eventSystem)
        {
            this.__field_playerId = -1;
            this.__field_inputSourceIndex = -1;
            this.__field_buttonIndex = -1;
        }
        // RVA: 0x3A55C0 VA: 0x1803A55C0 Slot: 3
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Player Id</b>: " + this.__field_playerId);
            sb.AppendLine("<b>Mouse Source</b>: " + this.__field_mouseSource);
            sb.AppendLine("<b>Input Source Index</b>: " + this.__field_inputSourceIndex);
            sb.AppendLine("<b>Touch Source/b>: " + this.__field_touchSource);
            sb.AppendLine("<b>Source Type</b>: " + this.__field_sourceType);
            sb.AppendLine("<b>Button Index</b>: " + this.__field_buttonIndex);
            sb.Append(base.ToString());
            return sb.ToString();
        }
    }
}
