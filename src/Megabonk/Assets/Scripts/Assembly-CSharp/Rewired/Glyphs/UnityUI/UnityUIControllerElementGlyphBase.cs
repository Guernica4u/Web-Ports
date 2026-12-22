using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine.TextCore;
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
        {
            if (UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider != null)
                return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider.Invoke();
            GameObject root = new GameObject("Glyph or text prefab");
            root.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(root);
            UnityUIGlyphOrText glyphOrText = root.AddComponent<UnityUIGlyphOrText>();
            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            if (layout != null)
            {
                layout.childControlHeight = true;
                layout.childControlWidth = true;
                layout.childForceExpandHeight = true;
                layout.childForceExpandWidth = true;
            }
            GameObject glyphGo = new GameObject("Glyph");
            glyphGo.hideFlags = HideFlags.HideAndDontSave;
            glyphGo.transform.SetParent(root.transform, false);
            Image image = glyphGo.AddComponent<Image>();
            if (image != null)
            {
                image.preserveAspect = true;
                if (glyphOrText != null) glyphOrText._glyphComponent = image;
            }
            GameObject textGo = new GameObject("Text");
            textGo.hideFlags = HideFlags.HideAndDontSave;
            textGo.transform.SetParent(root.transform, false);
            Text text = textGo.AddComponent<Text>();
            if (text != null)
            {
                text.alignment = TextAnchor.MiddleCenter;
                text.fontSize = 32;
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = 10;
                text.resizeTextMaxSize = 32;
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.raycastTarget = false;
                if (glyphOrText != null) glyphOrText._textComponent = text;
            }
            return root;
        }
        // RVA: 0x3A1310 VA: 0x1803A1310
        public UnityUIControllerElementGlyphBase() : base()
        {
        }
    }
}
