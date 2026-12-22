// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5408

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Utility
{

    public partial class MyStringUtil
    {
        // RVA: 0x3E5160 VA: 0x1803E5160
        public static string ShowOnlyDecimals(float number)
        {
            string text2;
            float real1 = (float)(UnityEngine.Mathf.Round(number * 100.0f));
            float real2 = real1 / 100.0f;
            float real3 = Mathf.Floor(real1 / 100.0f);
            float real4;
            if (true)
            {
                real4 = real1 / 100.0f;
            }
            else
            {

                real4 = real1 / 100.0f;
            }
            float real5 = global::WebPort.Raw.Abs(real1 / 100.0f);
            float real6 = global::WebPort.Raw.Abs(real3);
            float real7 = (real5 > real6 ? real5 : real6) * 1e-06f;
            float real8 = Mathf.Epsilon * 8.0f;
            float real9 = global::WebPort.Raw.Abs(real3 - real1 / 100.0f);
            if (((real7 > real8 ? real7 : real8) > (real9)) == true)
            {
                float real10 = Mathf.Floor(real4);
                float real11 = real10;
                string text1 = real11.ToString();
                text2 = text1;
            }
            else
            {
                float real19;
                float real12 = (float)(UnityEngine.Mathf.Round(real4 * 10.0f));
                float real13 = real12 / 10.0f;
                float real14 = global::WebPort.Raw.Abs(real1 / 100.0f);
                float real15 = global::WebPort.Raw.Abs(real12 / 10.0f);
                float real16 = (real14 > real15 ? real14 : real15) * 1e-06f;
                float real17 = Mathf.Epsilon * 8.0f;
                float real18 = global::WebPort.Raw.Abs(real12 / 10.0f - real1 / 100.0f);
                if (((real16 > real17 ? real16 : real17) > (real18)) == true)
                {
                    string text3 = real13.ToString("0.0");
                    real19 = real12 / 10.0f;
                    text2 = text3;
                }
                else
                {
                    string text4 = real2.ToString("0.00");
                    real19 = real12 / 10.0f;
                    text2 = text4;
                }
            }
            return text2;
        }
        // RVA: 0x3E4FA0 VA: 0x1803E4FA0
        public static void ApplyEllipsisIfTruncated(TextMeshProUGUI tmp)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (tmp == null)
            {
                return;
            }
            if (tmp != null)
            {
                string text1 = tmp.text;
                tmp.ForceMeshUpdate(false, false);
                if (!tmp.isTextTruncated)
                {
                    return;
                }
                if (text1 != null)
                {
                    string text2;
                    int num2;
                    int num1 = text1.Length;
                    if (num1 < 0)
                    {
                        text2 = text1;
                        num2 = 0;
                    }
                    else
                    {
                        int num7;
                        bool flag2;
                        int num3 = num1;
                        int num4 = 0;
                        string text3 = text1;
                        int num5 = 0;
                        while (true)
                        {
                            int num6 = unchecked((int)(num3 + num4)) >> 31;
                            num7 = num3 + num4 - (unchecked((int)(num3 + num4)) >> 31) >> 1;
                            string text4 = text3.Substring(0, num7);
                            string text5 = string.Concat(text4, "...");
                            tmp.text = text5;
                            tmp.ForceMeshUpdate(false, false);
                            flag2 = tmp.isTextTruncated;
                            int num8 = ((flag2) ? (num7 - 0x1) : num3);
                            int num9 = ((flag2) ? num4 : (num7 + 0x1));
                            if (!(num9 <= num8))
                            {
                                break;
                            }
                            num3 = num8;
                            num4 = num9;
                            num5 = ((flag2) ? num5 : num7);
                        }
                        text2 = text3;
                        num2 = ((flag2) ? num5 : num7);
                    }
                    string text6 = text2.Substring(0, num2);
                    string text7 = string.Concat(text6, "...");
                    tmp.text = text7;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public MyStringUtil() : base()
        {
        }
    }
}
