// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5401

using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Utility
{

    public static partial class ChatUtility
    {
        public static Regex richRegex; // static @0x0
        public static int maxNameLength; // static @0x8
        // RVA: 0x3BCDE0 VA: 0x1803BCDE0
        public static string SanitizePlayerName(string name)
        {
            string text1;
            RuntimeHelpers.RunClassConstructor(typeof(ChatUtility).TypeHandle);
            Regex regex1 = ChatUtility.richRegex;
            if (regex1 != null)
            {
                goto L_1803bd035;
            }
            L_1803bd034:
            throw new NullReferenceException();
            L_1803bd035:
            if (!(regex1.IsMatch(name)))
            {
                text1 = name;
            }
            else
            {
                Regex regex2 = ChatUtility.richRegex;
                if (regex2 == null)
                {
                    throw new NullReferenceException();
                }
                string text2 = regex2.Replace(name, string.Empty);
                text1 = text2;
            }
            char[] characterArray1 = new char[4] { '\u0009', '\u000d', '\u000a', '\u003c' };
            if (text1 == null)
            {
                throw new NullReferenceException();
            }
            string[] textArray1 = text1.Split(characterArray1, StringSplitOptions.None);
            string text3 = string.Concat(textArray1);
            bool flag2 = string.IsNullOrWhiteSpace(text3);
            string obj10;
            if (!flag2)
            {
                obj10 = text3;
            }
            else
            {
                int num1 = UnityEngine.Random.Range(0, 9999) /* shared icall */;
                object obj11 = (object)(num1);
                string text4 = string.Format("Player#{0}", obj11);
                obj10 = text4;
            }
            if (obj10 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = obj10.Length;
            if (!(num3 <= ChatUtility.maxNameLength))
            {
                int num4 = ChatUtility.maxNameLength;
                RuntimeHelpers.RunClassConstructor(typeof(StringUtility).TypeHandle);
                string text5 = StringUtility.Truncate(obj10, num4, "");
            }
            return obj10;
        }
        // RVA: 0x3BD040 VA: 0x1803BD040
        public static string SanitizeString(string input)
        {
            char[] characterArray1 = new char[4] { '\u0009', '\u000d', '\u000a', '\u003c' };
            if (input == null)
            {
                throw new NullReferenceException();
            }
            string[] textArray1 = input.Split(characterArray1, StringSplitOptions.None);
            return string.Concat(textArray1); /* tail */
        }
        // RVA: 0x3BCD20 VA: 0x1803BCD20
        public static string RemoveRichEmbedding(string text)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChatUtility).TypeHandle);
            Regex regex1 = ChatUtility.richRegex;
            if (regex1 != null)
            {
                if (regex1.IsMatch(text))
                {
                    Regex regex2 = ChatUtility.richRegex;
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
        // RVA: 0x3BD0D0 VA: 0x1803BD0D0
        static ChatUtility()
        {
            Regex regex1 = new Regex("<[^>]*>");
            ChatUtility.richRegex = regex1;
            ChatUtility.maxNameLength = 12;
        }
    }
}
