using System.Text;
using System.Text.RegularExpressions;
using Rewired;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5184

using Assets.Scripts.Utility.Controllers;
using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ControllerGlyphs : MonoBehaviour
{
    public List<InputGlyph> xboxGlyphs; // 0x20
    public List<InputGlyph> playstationGlyphs; // 0x28
    public List<InputGlyph> pcGlyphs; // 0x30
    public Dictionary<KeyCode, Texture> xboxGlyphsDict; // 0x38
    public Dictionary<KeyCode, Texture> playstationGlyphsDict; // 0x40
    public Dictionary<KeyCode, Texture> pcGlyphsDict; // 0x48
    // RVA: 0x381F20 VA: 0x180381F20
    public void Init()
    {
        foreach (InputGlyph g in this.xboxGlyphs) this.xboxGlyphsDict[g.keycode] = g.glyph;
        foreach (InputGlyph g in this.playstationGlyphs) this.playstationGlyphsDict[g.keycode] = g.glyph;
        foreach (InputGlyph g in this.pcGlyphs) this.pcGlyphsDict[g.keycode] = g.glyph;
    }
    // RVA: 0x381E10 VA: 0x180381E10
    public Texture GetGlyph(EControllerType controller, KeyCode keycode)
    {
        if (unchecked((int)(controller)) != 0)
        {
            goto L_180381e89;
        }
        L_180381e88:
        Dictionary<KeyCode, Texture> dictionary21 = this.xboxGlyphsDict;
        if (dictionary21 != null)
        {
            if (!(dictionary21.ContainsKey(keycode)))
            {
                return null;
            }
            return dictionary21[keycode];
        }
        goto L_180381e8a;
        L_180381e89:
        int num1 = unchecked((int)(controller)) - 1;
        if (num1 == 0)
        {
            goto L_180381e88;
        }
        if (num1 == 1)
        {
            dictionary21 = this.playstationGlyphsDict;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(keycode)))
                {
                    return null;
                }
                return dictionary21[keycode];
            }
        }
        else if (num1 != 2)
        {
        }
        else
        {
            dictionary21 = this.pcGlyphsDict;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(keycode)))
                {
                    return null;
                }
                return dictionary21[keycode];
            }
        }
        L_180381e8a:
        Type type1 = typeof(EControllerType);
        string text1 = (controller).ToString();
        string text2 = string.Concat("No controller glyph mapping found for ", text1);
        object obj10 = null;
        return null;
    }
    // RVA: 0x382220 VA: 0x180382220
    public ControllerGlyphs() : base()
    {
        Dictionary<KeyCode, Texture> dictionary21 = new Dictionary<KeyCode, Texture>();
        this.xboxGlyphsDict = dictionary21;
        Dictionary<KeyCode, Texture> dictionary22 = new Dictionary<KeyCode, Texture>();
        this.playstationGlyphsDict = dictionary22;
        Dictionary<KeyCode, Texture> dictionary23 = new Dictionary<KeyCode, Texture>();
        this.pcGlyphsDict = dictionary23;
        {} return;
    }
}
