// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5062

using Assets.Scripts.UI.Localization;
using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class Funfact : MonoBehaviour
{
    public TextMeshProUGUI t_text; // 0x20
    [global::System.NonSerialized] public string[] facts; // 0x28
    // RVA: 0x566470 VA: 0x180566470
    public void Start()
    {
        if (this.facts == null)
        {
            string[] textArray1 = this.facts;
        }
        else
        {
            int num1 = this.facts.Length;
            TextMeshProUGUI textMeshProUgui1 = this.t_text;
            string[] textArray2 = this.facts;
            int num2 = UnityEngine.Random.Range(0, num1) /* shared icall */;
            if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num2)))))) >= unchecked((uint)(textArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            if (textMeshProUgui1 != null)
            {
                string text1 = textArray2[unchecked((long)(int)(num2))];
                textMeshProUgui1.text = text1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x566420 VA: 0x180566420
    public string GetRandomFact()
    {
        if (this.facts == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.facts.Length;
        string[] textArray1 = this.facts;
        int num2 = UnityEngine.Random.Range(0, num1) /* shared icall */;
        if (unchecked((uint)(num2)) >= unchecked((uint)(textArray1.Length)))
        {
            throw new IndexOutOfRangeException();
        }
        string text1 = textArray1[unchecked((long)(int)(num2))];
        return text1;
    }
    // RVA: 0x5664E0 VA: 0x1805664E0
    public void Update()
    {
        if (this.t_text != null)
        {
            goto L_1805666a0;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_text;
        L_18056669f:
        throw new NullReferenceException();
        L_1805666a0:
        if (this.t_text.enabled)
        {
            goto L_1805666a2;
        }
        L_180566531:
        if (this.t_text != null)
        {
            goto L_1805666a4;
        }
        textMeshProUgui1 = this.t_text;
        throw new NullReferenceException();
        L_1805666a4:
        if (this.t_text.enabled)
        {
            goto L_1805666a6;
        }
        if (LocalizationUtility.IsEnglish())
        {
            goto L_1805666a7;
        }
        goto L_1805666a8;
        L_1805666a7:
        if (this.t_text != null)
        {
            goto L_1805666a9;
        }
        textMeshProUgui1 = this.t_text;
        throw new NullReferenceException();
        L_1805666a9:
        int num1 = 1;
        L_180566563:
        this.t_text.enabled = ((num1) != 0);
        L_1805666a8:
        L_1805666a6:
        Transform transform1 = this.transform;
        Vector3 vector31 = Vector3.one;
        float real1 = Vector3.one.y;
        float real2 = Vector3.one.z;
        float real3 = Time.time;
        float real4 = Mathf.Sin(real3 * 2.5f);
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real7 = (vector31 * (real4 * 0.04f + 1.0f)).x;
        transform1.localScale = new Vector3 { x = real7, y = real1 * (real4 * 0.04f + 1.0f), z = real2 * (real4 * 0.04f + 1.0f) };
        Transform transform2 = this.transform;
        float real8 = Time.time;
        float real9 = Mathf.Sin(real8 + real8);
        float real10 = real9 * 10.0f * 0.017453292f;
        Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = real10, z = 0.0f });
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        float real15 = quaternion1.w;
        float real16 = quaternion1.z;
        float real17 = quaternion1.y;
        float real18 = quaternion1.x;
        float real19 = quaternion1.x;
        float real20 = quaternion1.y;
        float real21 = quaternion1.z;
        float real22 = quaternion1.w;
        transform2.localRotation = new Quaternion { x = real18, y = real17, z = real16, w = real15 };
        return;
        goto L_1805666a3;
        L_1805666a2:
        if (LocalizationUtility.IsEnglish())
        {
            goto L_180566531;
        }
        if (this.t_text == null)
        {
            throw new NullReferenceException();
        }
        num1 = 0;
        goto L_180566563;
        L_1805666a3: ;
    }
    // RVA: 0x5666B0 VA: 0x1805666B0
    public Funfact() : base()
    {
        string[] textArray1 = new string[27];
        if (textArray1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(unchecked((uint)(textArray1.Length)) <= 0))
        {
            textArray1[0x0] = "i hate this game";
            if (!(unchecked((uint)(textArray1.Length)) <= 1))
            {
                textArray1[0x1] = "bonking at the speed of light is highly discouraged";
                if (!(unchecked((uint)(textArray1.Length)) <= 2))
                {
                    textArray1[0x2] = "shh they're not bugs, they're features";
                    if (!(unchecked((uint)(textArray1.Length)) <= 3))
                    {
                        textArray1[0x3] = "to bonk or not to bonk";
                        if (!(unchecked((uint)(textArray1.Length)) <= 4))
                        {
                            textArray1[0x4] = "scientists agree: bonking is 74% effective.";
                            if (!(unchecked((uint)(textArray1.Length)) <= 5))
                            {
                                textArray1[0x5] = "the local skeletons are on a union break.";
                                if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                {
                                    textArray1[0x6] = "im in your walls";
                                    if (!(unchecked((uint)(textArray1.Length)) <= 7))
                                    {
                                        textArray1[0x7] = "no, you cant speedrun this game";
                                        if (!(unchecked((uint)(textArray1.Length)) <= 8))
                                        {
                                            textArray1[0x8] = "bonking is a lifestyle, not a choice.";
                                            if (!(unchecked((uint)(textArray1.Length)) <= 9))
                                            {
                                                textArray1[0x9] = "just one more run";
                                                if (!(unchecked((uint)(textArray1.Length)) <= 10))
                                                {
                                                    textArray1[0xa] = "bonk or be bonked";
                                                    if (!(unchecked((uint)(textArray1.Length)) <= 11))
                                                    {
                                                        textArray1[0xb] = "now with 10% more bonk!";
                                                        if (!(unchecked((uint)(textArray1.Length)) <= 12))
                                                        {
                                                            textArray1[0xc] = "100% organically sourced bonks!";
                                                            if (!(unchecked((uint)(textArray1.Length)) <= 13))
                                                            {
                                                                textArray1[0xd] = "bonk responsibly";
                                                                if (!(unchecked((uint)(textArray1.Length)) <= 14))
                                                                {
                                                                    textArray1[0xe] = "bonk with friends";
                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 15))
                                                                    {
                                                                        textArray1[0xf] = "hello :)";
                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 16))
                                                                        {
                                                                            textArray1[0x10] = "i think im gonna bonk";
                                                                            if (!(unchecked((uint)(textArray1.Length)) <= 17))
                                                                            {
                                                                                textArray1[0x11] = "bonk bonk bonk";
                                                                                if (!(unchecked((uint)(textArray1.Length)) <= 18))
                                                                                {
                                                                                    textArray1[0x12] = "a severe case of skill issue";
                                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 19))
                                                                                    {
                                                                                        textArray1[0x13] = "no refunds";
                                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 20))
                                                                                        {
                                                                                            textArray1[0x14] = "beep boop, I am human";
                                                                                            if (!(unchecked((uint)(textArray1.Length)) <= 21))
                                                                                            {
                                                                                                textArray1[0x15] = "do not eat yellow snow";
                                                                                                if (!(unchecked((uint)(textArray1.Length)) <= 22))
                                                                                                {
                                                                                                    textArray1[0x16] = "do not eat the enemies";
                                                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 23))
                                                                                                    {
                                                                                                        textArray1[0x17] = "(real)";
                                                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 24))
                                                                                                        {
                                                                                                            textArray1[0x18] = "megaing my bonk";
                                                                                                            if (!(unchecked((uint)(textArray1.Length)) <= 25))
                                                                                                            {
                                                                                                                textArray1[0x19] = "moldy cheese my beloved";
                                                                                                                if (!(unchecked((uint)(textArray1.Length)) <= 26))
                                                                                                                {
                                                                                                                    textArray1[0x1a] = "there might be bonk";
                                                                                                                    this.facts = textArray1;
                                                                                                                    {} return;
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
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new IndexOutOfRangeException();
    }
}
