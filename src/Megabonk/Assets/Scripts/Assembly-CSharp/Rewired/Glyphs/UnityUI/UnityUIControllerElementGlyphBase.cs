// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5311

using Rewired.Glyphs;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

namespace Rewired.Glyphs.UnityUI
{

    public abstract partial class UnityUIControllerElementGlyphBase : ControllerElementGlyphBase
    {
        public static GameObject s_defaultGlyphOrTextPrefab; // static @0x0
        public static Func<GameObject> s_defaultGlyphOrTextPrefabProvider; // static @0x8
        public static GameObject defaultGlyphOrTextPrefab
        {
            // RVA: 0x3B06E0 VA: 0x1803B06E0
            get
            {
                GameObject gameObject1 = UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(gameObject1 != null))
                {
                    GameObject gameObject2 = UnityUIControllerElementGlyphBase.CreateDefaultGlyphOrTextPrefab();
                    UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab = gameObject2;
                    return gameObject2;
                }
                return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab;
            }
            // RVA: 0x3B0800 VA: 0x1803B0800
            set
            {
                UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab = value;
            }
        }
        public static Func<GameObject> defaultGlyphOrTextPrefabProvider
        {
            // RVA: 0x3B06A0 VA: 0x1803B06A0
            get
            {
                return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider;
            }
            // RVA: 0x3B07A0 VA: 0x1803B07A0
            set
            {
                UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider = value;
            }
        }
        // RVA: 0x3B0690 VA: 0x1803B0690 Slot: 25
        public override GameObject GetDefaultGlyphOrTextPrefab()
        {
            return UnityUIControllerElementGlyphBase.defaultGlyphOrTextPrefab; /* tail */
        }
        // RVA: 0x3B02E0 VA: 0x1803B02E0
        public static GameObject CreateDefaultGlyphOrTextPrefab()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIControllerElementGlyphBase.CreateDefaultGlyphOrTextPrefab()"); return default; }
        // RVA: 0x3A1310 VA: 0x1803A1310
        public UnityUIControllerElementGlyphBase() : base()
        {
        }
    }
}
