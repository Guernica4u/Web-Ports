using System;
using System.Collections.Generic;
using System.Text;
using Rewired;
using Rewired.UI;
using Rewired.Utils;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5279

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

namespace Rewired.Integration.UnityUI
{

    public partial class RewiredEventSystem : EventSystem
    {
        public bool _alwaysUpdate; // 0x60
        public bool alwaysUpdate
        {
            // RVA: 0x3A5DE0 VA: 0x1803A5DE0
            get
            {
                return this._alwaysUpdate;
            }
            // RVA: 0x3A5DF0 VA: 0x1803A5DF0
            set
            {
                this._alwaysUpdate = value;
            }
        }
        // RVA: 0x3A5C70 VA: 0x1803A5C70 Slot: 18
        protected override void Update()
        {
            if (!this._alwaysUpdate) { base.Update(); return; }
            EventSystem current = EventSystem.current;
            if (current != this) EventSystem.current = this;
            try { base.Update(); }
            finally { if (current != this) EventSystem.current = current; }
        }
        // RVA: 0x3A5D90 VA: 0x1803A5D90
        public RewiredEventSystem() : base()
        {
        }
    }
}
