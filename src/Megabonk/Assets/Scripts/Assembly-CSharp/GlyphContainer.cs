using System.Text;
using System.Text.RegularExpressions;
using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5186

using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class GlyphContainer : MonoBehaviour
{
    public RawImage glyph; // 0x20
    public TextMeshProUGUI manualText; // 0x28
    public GameObject manualParent; // 0x30
    public TextSizer textSizer; // 0x38
    // RVA: 0x386930 VA: 0x180386930
    public void Set(KeyCode keycode)
    {
        Texture texture;
        bool has = ControllerManager.Instance.GetGlyph(keycode, out texture);
        this.manualParent.SetActive(!has);
        this.glyph.gameObject.SetActive(has);
        if (has) this.glyph.texture = texture;
        else this.manualText.text = KeyDisplay.GetKeyName(keycode);
        if (this.textSizer == null) return;
        this.textSizer.Refresh();
        this.textSizer.Recalculate();
        UiUtility.RebuildUi(this.transform);
    }
    // RVA: 0x386810 VA: 0x180386810
    public void SetGlyph(Texture texture)
    {
        object obj3;
        if (this.manualParent == null)
        {
            obj3 = this.manualParent;
        }
        else
        {
            this.manualParent.SetActive(false);
            if (this.glyph == null)
            {
                obj3 = this.glyph;
            }
            else
            {
                GameObject gameObject1 = this.glyph.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    if (this.glyph == null)
                    {
                        obj3 = this.glyph;
                    }
                    else
                    {
                        this.glyph.texture = texture; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x386880 VA: 0x180386880
    public void SetNonGlyph(KeyCode keycode)
    {
        object obj3;
        if (this.manualParent == null)
        {
            obj3 = this.manualParent;
        }
        else
        {
            this.manualParent.SetActive(true);
            if (this.glyph == null)
            {
                obj3 = this.glyph;
            }
            else
            {
                GameObject gameObject1 = this.glyph.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(KeyDisplay).TypeHandle);
                    string text1 = KeyDisplay.GetKeyName(keycode);
                    if (this.manualText == null)
                    {
                        obj3 = this.manualText;
                    }
                    else
                    {
                        this.manualText.text = text1;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GlyphContainer() : base()
    {
        {} return;
    }
}
