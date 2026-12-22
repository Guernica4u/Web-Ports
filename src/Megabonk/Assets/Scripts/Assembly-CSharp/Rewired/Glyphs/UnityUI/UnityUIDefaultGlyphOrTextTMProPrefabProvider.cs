using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine.TextCore;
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
        {
            GameObject root = new GameObject("Glyph or text prefab");
            root.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(root);
            UnityUIGlyphOrTextTMPro glyphOrText = root.AddComponent<UnityUIGlyphOrTextTMPro>();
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
            TextMeshProUGUI text = textGo.AddComponent<TextMeshProUGUI>();
            if (text != null)
            {
                text.alignment = TextAlignmentOptions.Center;
                text.fontSize = 32f;
                text.enableAutoSizing = true;
                text.fontSizeMin = 10f;
                text.fontSizeMax = 32f;
                text.raycastTarget = false;
                if (glyphOrText != null) glyphOrText._textComponent = text;
            }
            return root;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public UnityUIDefaultGlyphOrTextTMProPrefabProvider() : base()
        {
        }
    }
}
