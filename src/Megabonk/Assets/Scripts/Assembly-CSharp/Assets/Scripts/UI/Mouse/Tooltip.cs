// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5419

using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Assets.Scripts.UI.Mouse
{

    public static partial class Tooltip
    {
        public const string tooltipColor = "#ffe88a";
        public const string tooltipColorOther = "#42b9f5";
        // RVA: 0x3F33D0 VA: 0x1803F33D0
        public static string GetTooltipString(EStat stat, string color = "#ffe88a")
        {
            Type type1 = typeof(EStat);
            string text1 = (stat).ToString();
            string[] textArray1 = new string[7];
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(textArray1.Length)) <= 0))
            {
                textArray1[0x0] = "<link=\"";
                if (!(unchecked((uint)(textArray1.Length)) <= 1))
                {
                    textArray1[0x1] = text1;
                    if (!(unchecked((uint)(textArray1.Length)) <= 2))
                    {
                        textArray1[0x2] = "\"><color=";
                        if (!(unchecked((uint)(textArray1.Length)) <= 3))
                        {
                            textArray1[0x3] = color;
                            if (!(unchecked((uint)(textArray1.Length)) <= 4))
                            {
                                textArray1[0x4] = ">";
                                string text2 = EnumUtility.EnumToReadable(stat);
                                if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                {
                                    textArray1[0x5] = text2;
                                    if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                    {
                                        textArray1[0x6] = "</color></link>";
                                        string text3 = string.Concat(textArray1);
                                        return text3;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3F3240 VA: 0x1803F3240
        public static string GetTooltipString(string s, string forceColor = "")
        {
            bool flag1 = forceColor == "";
            string[] textArray1 = new string[7];
            string text1 = ((flag1) ? "#42b9f5" : forceColor);
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(textArray1.Length)) <= 0))
            {
                textArray1[0x0] = "<link=\"";
                if (!(unchecked((uint)(textArray1.Length)) <= 1))
                {
                    textArray1[0x1] = s;
                    if (!(unchecked((uint)(textArray1.Length)) <= 2))
                    {
                        textArray1[0x2] = "\"><color=";
                        if (!(unchecked((uint)(textArray1.Length)) <= 3))
                        {
                            textArray1[0x3] = text1;
                            if (!(unchecked((uint)(textArray1.Length)) <= 4))
                            {
                                textArray1[0x4] = ">";
                                if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                {
                                    textArray1[0x5] = s;
                                    if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                    {
                                        textArray1[0x6] = "</color></link>";
                                        return string.Concat(textArray1); /* tail */
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3F3130 VA: 0x1803F3130
        public static string GetIdInfo(string keyword)
        {
            unsafe
            {
                object num1 = default;
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(EStat).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                if (Enum.TryParse(type1, keyword, out num1))
                {
                    if (num1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(num1 is EStat))
                    {
                        throw new InvalidCastException();
                    }
                    EStat obj4 = (EStat)num1;
                    string text1 = LocalizationUtility.GetStatDesc((EStat)(((int)obj4)));
                    return text1;
                }
                string text2 = string.Concat("???: ", keyword);
                return text2;
            }
        }
    }
}
