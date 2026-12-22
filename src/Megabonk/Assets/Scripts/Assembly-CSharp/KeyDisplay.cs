// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5120

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;
[ExecuteInEditMode] 
public partial class KeyDisplay : MonoBehaviour
{
    public RawImage background; // 0x20
    public TextMeshProUGUI text; // 0x28
    public TextSizer textSizer; // 0x30
    public RawImage glyph; // 0x38
    public static Dictionary<KeyCode, string> buttonMappings; // static @0x0
    // RVA: 0x36E270 VA: 0x18036E270
    public void SetKey(KeyCode key)
    {
        UnityEngine.Texture num1 = default;
        ControllerManager controllerManager1 = ControllerManager.Instance;
        if (controllerManager1 != null)
        {
            object obj4;
            if (!(controllerManager1.GetGlyph(key, out num1)))
            {
                this.SetNonGlyph(key);
                return;
            }
            else if (this.background == null)
            {
                obj4 = this.background;
            }
            else
            {
                GameObject gameObject1 = this.background.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    if (this.glyph == null)
                    {
                        obj4 = this.glyph;
                    }
                    else
                    {
                        GameObject gameObject2 = this.glyph.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(true);
                            if (this.glyph == null)
                            {
                                obj4 = this.glyph;
                            }
                            else
                            {
                                this.glyph.texture = num1;
                                if (this.glyph == null)
                                {
                                    obj4 = this.glyph;
                                }
                                else
                                {
                                    GameObject gameObject3 = this.glyph.gameObject;
                                    if (gameObject3 != null)
                                    {
                                        gameObject3.SetActive(true);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36E1D0 VA: 0x18036E1D0
    public void SetGlyph(Texture glyphTexture)
    {
        RawImage rawImage1;
        if (this.background == null)
        {
            rawImage1 = this.background;
        }
        else
        {
            GameObject gameObject1 = this.background.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                if (this.glyph == null)
                {
                    rawImage1 = this.glyph;
                }
                else
                {
                    GameObject gameObject2 = this.glyph.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        if (this.glyph == null)
                        {
                            rawImage1 = this.glyph;
                        }
                        else
                        {
                            this.glyph.texture = glyphTexture;
                            if (this.glyph == null)
                            {
                                rawImage1 = this.glyph;
                            }
                            else
                            {
                                GameObject gameObject3 = this.glyph.gameObject;
                                if (gameObject3 != null)
                                {
                                    gameObject3.SetActive(true); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36E380 VA: 0x18036E380
    public void SetNonGlyph(KeyCode keycode)
    {
        object obj5;
        int num1;
        if (this.background == null)
        {
            obj5 = this.background;
        }
        else
        {
            GameObject gameObject1 = this.background.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.glyph == null)
                {
                    obj5 = this.glyph;
                }
                else
                {
                    GameObject gameObject2 = this.glyph.gameObject;
                    if (gameObject2 != null)
                    {
                        string text2;
                        gameObject2.SetActive(false);
                        TextMeshProUGUI textMeshProUgui1 = this.text;
                        RuntimeHelpers.RunClassConstructor(typeof(KeyDisplay).TypeHandle);
                        Type type1 = typeof(KeyCode);
                        num1 = 0;
                        string text1 = type1.ToString();
                        if (text1 == "-1")
                        {
                            text2 = "MWheel Down";
                        }
                        else if (!(text1 == "-2"))
                        {
                            string text3;
                            if (text1 != null)
                            {
                                goto L_18036e67f;
                            }
                            L_18036e67e:
                            throw new NullReferenceException();
                            L_18036e67f:
                            if (!(text1.StartsWith("Mouse")))
                            {
                                text3 = text1;
                            }
                            else
                            {
                                if ("Mouse" == null)
                                {
                                    throw new NullReferenceException();
                                }
                                string text4 = text1.Substring(("Mouse").Length);
                                if (!(int.TryParse(text4, out num1)))
                                {
                                    text3 = text1;
                                }
                                else
                                {
                                    int num3 = num1 + 1;
                                    object obj14 = (object)(num3);
                                    string text5 = string.Format("Mouse{0}", obj14);
                                    if (text5 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    text3 = text5;
                                }
                            }
                            string text6 = text3.Replace("Alpha", "");
                            text2 = text6;
                        }
                        else
                        {
                            text2 = "MWheel Up";
                        }
                        if (textMeshProUgui1 != null)
                        {
                            textMeshProUgui1.text = text2;
                            float real1 = Time.deltaTime;
                            this.Invoke("Refresh", real1);
                            if (this.textSizer == null)
                            {
                                obj5 = this.textSizer;
                            }
                            else
                            {
                                this.textSizer.Recalculate();
                                if (this.textSizer == null)
                                {
                                    obj5 = this.textSizer;
                                }
                                else
                                {
                                    this.textSizer.Refresh();
                                    if (this.text == null)
                                    {
                                        obj5 = this.text;
                                    }
                                    else
                                    {
                                        this.text.ForceMeshUpdate(false, false);
                                        if (this.textSizer == null)
                                        {
                                            obj5 = this.textSizer;
                                        }
                                        else
                                        {
                                            this.textSizer.Recalculate();
                                            if (this.textSizer == null)
                                            {
                                                obj5 = this.textSizer;
                                            }
                                            else
                                            {
                                                this.textSizer.Refresh();
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36E160 VA: 0x18036E160
    public void Refresh()
    {
        object obj3;
        if (this.background == null)
        {
            obj3 = this.background;
        }
        else
        {
            RectTransform rectTransform1 = this.background.rectTransform;
            if (this.text == null)
            {
                obj3 = this.text;
            }
            else
            {
                RectTransform rectTransform2 = this.text.rectTransform;
                if (rectTransform2 != null)
                {
                    Vector2 vector21 = rectTransform2.sizeDelta;
                    if (rectTransform1 != null)
                    {
                        rectTransform1.sizeDelta = vector21; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36DFB0 VA: 0x18036DFB0
    public static string GetKeyName(KeyCode key)
    {
        int num1;
        Type type1 = typeof(KeyCode);
        num1 = 0;
        string text1 = type1.ToString();
        if (text1 != "-1")
        {
            if (text1 != "-2")
            {
                string text2;
                if (text1 != null)
                {
                    goto L_18036e14c;
                }
                L_18036e14b:
                throw new NullReferenceException();
                L_18036e14c:
                if (!(text1.StartsWith("Mouse")))
                {
                    text2 = text1;
                }
                else
                {
                    if ("Mouse" == null)
                    {
                        throw new NullReferenceException();
                    }
                    string text3 = text1.Substring(("Mouse").Length);
                    if (!(int.TryParse(text3, out num1)))
                    {
                        text2 = text1;
                    }
                    else
                    {
                        int num3 = num1 + 1;
                        object obj6 = (object)(num3);
                        string text4 = string.Format("Mouse{0}", obj6);
                        if (text4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        text2 = text4;
                    }
                }
                string text5 = text2.Replace("Alpha", "");
                return text5;
            }
            return "MWheel Up";
        }
        return "MWheel Down";
    }
    // RVA: 0x36DEA0 VA: 0x18036DEA0
    public static string GetControllerButtonName(KeyCode keycode)
    {
        Type type1 = typeof(KeyCode);
        string num1 = default;
        string text1 = type1.ToString();
        if (text1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(text1.StartsWith("Joystick")))
        {
            return text1;
        }
        RuntimeHelpers.RunClassConstructor(typeof(KeyDisplay).TypeHandle);
        Dictionary<KeyCode, string> dictionary21 = KeyDisplay.buttonMappings;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        if (!(dictionary21.TryGetValue(keycode, out num1)))
        {
            return text1;
        }
        return num1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public KeyDisplay() : base()
    {
        {} return;
    }
    // RVA: 0x36E690 VA: 0x18036E690
    static KeyDisplay()
    {
        Dictionary<KeyCode, string> dictionary21 = new Dictionary<KeyCode, string>();
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(330))), "A");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(331))), "B");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(332))), "X");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(333))), "Y");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(334))), "LB");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(335))), "RB");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(336))), "Back");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(337))), "Start");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(338))), "L3");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(339))), "R3");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(340))), "LT");
        dictionary21.Add(((global::UnityEngine.KeyCode)((int)(341))), "RT");
        KeyDisplay.buttonMappings = dictionary21;
    }
}
