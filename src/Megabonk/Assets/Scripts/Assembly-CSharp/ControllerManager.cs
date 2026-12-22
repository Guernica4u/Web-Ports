using System.Text;
using System.Text.RegularExpressions;
using Rewired;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5185

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ControllerManager : MonoBehaviour
{
    public ControllerGlyphs controllerGlyphs; // 0x20
    public static ControllerManager Instance; // static @0x0
    // RVA: 0x382300 VA: 0x180382300
    public void Awake()
    {
        ControllerManager controllerManager1 = ControllerManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (controllerManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            ControllerManager.Instance = this;
            if (this.controllerGlyphs == null)
            {
                throw new NullReferenceException();
            }
            this.controllerGlyphs.Init(); return;
        }
    }
    // RVA: 0x3823F0 VA: 0x1803823F0
    public bool GetGlyph(KeyCode keycode, out Texture glyph)
    {
        glyph = this.controllerGlyphs.GetGlyph(EControllerType.Xbox, keycode);
        if (glyph == null && !this.controllerGlyphs.pcGlyphsDict.TryGetValue(keycode, out glyph)) glyph = null;
        return glyph != null;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ControllerManager() : base()
    {
        {} return;
    }
}
