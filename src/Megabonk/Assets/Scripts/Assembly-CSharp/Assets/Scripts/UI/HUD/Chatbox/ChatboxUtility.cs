// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5444

using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.UI.HUD.Chatbox
{

    public partial class ChatboxUtility
    {
        public static Regex rich; // static @0x0
        public static int maxNameLength; // static @0x8
        public static string[] censoredWords; // static @0x10
        // RVA: 0x3D7CD0 VA: 0x1803D7CD0
        public static string ColorPlayerName(ulong steamId)
        {
            ulong num1 = steamId;
            string text1 = num1.ToString();
            return text1;
        }
        // RVA: 0x3D7DB0 VA: 0x1803D7DB0
        public static string SanitizePlayerName(string name)
        {
            string text1;
            RuntimeHelpers.RunClassConstructor(typeof(ChatboxUtility).TypeHandle);
            Regex regex1 = ChatboxUtility.rich;
            if (regex1 != null)
            {
                goto L_1803d7f90;
            }
            L_1803d7f8f:
            throw new NullReferenceException();
            L_1803d7f90:
            if (!(regex1.IsMatch(name)))
            {
                text1 = name;
            }
            else
            {
                Regex regex2 = ChatboxUtility.rich;
                if (regex2 == null)
                {
                    throw new NullReferenceException();
                }
                string text2 = regex2.Replace(name, string.Empty);
                text1 = text2;
            }
            bool flag2 = string.IsNullOrWhiteSpace(text1);
            string obj5;
            if (!flag2)
            {
                obj5 = text1;
            }
            else
            {
                int num1 = UnityEngine.Random.Range(0, 9999) /* shared icall */;
                object obj6 = (object)(num1);
                string text3 = string.Format("Gamer#{0}", obj6);
                obj5 = text3;
            }
            if (obj5 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = obj5.Length;
            if (!(num3 <= ChatboxUtility.maxNameLength))
            {
                int num4 = ChatboxUtility.maxNameLength;
                RuntimeHelpers.RunClassConstructor(typeof(StringUtility).TypeHandle);
                string text4 = StringUtility.Truncate(obj5, num4, "");
            }
            return obj5;
        }
        // RVA: 0x3D7FA0 VA: 0x1803D7FA0
        public static string SanitizeString(string input)
        {
            return input;
        }
        // RVA: 0x3D7CF0 VA: 0x1803D7CF0
        public static string RemoveRichEmbedding(string text)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChatboxUtility).TypeHandle);
            Regex regex1 = ChatboxUtility.rich;
            if (regex1 != null)
            {
                if (regex1.IsMatch(text))
                {
                    Regex regex2 = ChatboxUtility.rich;
                    if (regex2 != null)
                    {
                        return regex2.Replace(text, string.Empty); /* tail */
                    }
                }
                else
                {
                    return text;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ChatboxUtility() : base()
        {
        }
        // RVA: 0x3D7FB0 VA: 0x1803D7FB0
        static ChatboxUtility()
        {
            Regex regex1 = new Regex("<[^>]*>");
            ChatboxUtility.rich = regex1;
            ChatboxUtility.maxNameLength = 20;
            string[] textArray1 = new string[17];
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(textArray1.Length)) <= 0))
            {
                textArray1[0x0] = "cock";
                if (!(unchecked((uint)(textArray1.Length)) <= 1))
                {
                    textArray1[0x1] = "cunt";
                    if (!(unchecked((uint)(textArray1.Length)) <= 2))
                    {
                        textArray1[0x2] = "dick";
                        if (!(unchecked((uint)(textArray1.Length)) <= 3))
                        {
                            textArray1[0x3] = "dyke";
                            if (!(unchecked((uint)(textArray1.Length)) <= 4))
                            {
                                textArray1[0x4] = "fag";
                                if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                {
                                    textArray1[0x5] = "faggot";
                                    if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                    {
                                        textArray1[0x6] = "fagg";
                                        if (!(unchecked((uint)(textArray1.Length)) <= 7))
                                        {
                                            textArray1[0x7] = "fuck";
                                            if (!(unchecked((uint)(textArray1.Length)) <= 8))
                                            {
                                                textArray1[0x8] = "homo";
                                                if (!(unchecked((uint)(textArray1.Length)) <= 9))
                                                {
                                                    textArray1[0x9] = "jizz";
                                                    if (!(unchecked((uint)(textArray1.Length)) <= 10))
                                                    {
                                                        textArray1[0xa] = "nigger";
                                                        if (!(unchecked((uint)(textArray1.Length)) <= 11))
                                                        {
                                                            textArray1[0xb] = "n1gger";
                                                            if (!(unchecked((uint)(textArray1.Length)) <= 12))
                                                            {
                                                                textArray1[0xc] = "nlgger";
                                                                if (!(unchecked((uint)(textArray1.Length)) <= 13))
                                                                {
                                                                    textArray1[0xd] = "nigg3r";
                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 14))
                                                                    {
                                                                        textArray1[0xe] = "nigga";
                                                                        if (!(unchecked((uint)(textArray1.Length)) <= 15))
                                                                        {
                                                                            textArray1[0xf] = "n1gga";
                                                                            if (!(unchecked((uint)(textArray1.Length)) <= 16))
                                                                            {
                                                                                textArray1[0x10] = "queer";
                                                                                ChatboxUtility.censoredWords = textArray1;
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
}
