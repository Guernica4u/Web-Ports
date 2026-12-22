// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5313

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

namespace Rewired.Glyphs.UnityUI
{

    public partial class UnityUIDefaultGlyphOrTextTMProPrefabProvider
    {
        // RVA: 0x3B0C00 VA: 0x1803B0C00
        public static void Initialize()
        {
            Func<GameObject> func11 = new Func<GameObject>(UnityUIDefaultGlyphOrTextTMProPrefabProvider.CreateDefaultGlyphOrTextPrefab);
            UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider = func11;
        }
        // RVA: 0x3B08C0 VA: 0x1803B08C0
        public static GameObject CreateDefaultGlyphOrTextPrefab()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIDefaultGlyphOrTextTMProPrefabProvider.CreateDefaultGlyphOrTextPrefab()"); return default; }
        // RVA: 0x34A570 VA: 0x18034A570
        public UnityUIDefaultGlyphOrTextTMProPrefabProvider() : base()
        {
        }
    }
}
