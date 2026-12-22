// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5410

using System;
using UnityEngine;

namespace Assets.Scripts.Utility.Controllers
{

    [Serializable]
    public partial class InputGlyph
    {
        public KeyCode keycode; // 0x10
        public Texture glyph; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public InputGlyph() : base()
        {
        }
    }
}
