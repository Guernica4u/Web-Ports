// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5370

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace UI.Debugging
{

    public partial class DebugText : MonoBehaviour
    {
        public static Dictionary<string, string> debugEntries; // static @0x0
        public static Dictionary<string, int> debugPriority; // static @0x8
        public static List<string> sortedKeys; // static @0x10
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void OnGUI()
        {
        }
        // RVA: 0x3BDDE0 VA: 0x1803BDDE0
        public static void DebugValue(string key, string value, int priority = 0)
        {
            Func<string, int> func22;
            RuntimeHelpers.RunClassConstructor(typeof(DebugText).TypeHandle);
            Dictionary<string, string> dictionary21 = DebugText.debugEntries;
            if (dictionary21 != null)
            {
                goto L_1803be13e;
            }
            L_1803be13d:
            throw new NullReferenceException();
            L_1803be13e:
            if (!(dictionary21.ContainsKey(key)))
            {
                Dictionary<string, string> dictionary22 = DebugText.debugEntries;
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary22.Add(key, value);
                Dictionary<string, int> dictionary23 = DebugText.debugPriority;
                if (dictionary23 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary23.Add(key, priority);
            }
            else
            {
                Dictionary<string, string> dictionary24 = DebugText.debugEntries;
                if (dictionary24 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary24[key] = value;
                Dictionary<string, int> dictionary25 = DebugText.debugPriority;
                if (dictionary25 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary25[key] = priority;
            }
            Dictionary<string, string> dictionary26 = DebugText.debugEntries;
            if (dictionary26 == null)
            {
                throw new NullReferenceException();
            }
            Dictionary<string, string>.KeyCollection dictionary27 = dictionary26.Keys;
            RuntimeHelpers.RunClassConstructor(typeof(DebugText.__c).TypeHandle);
            Func<string, int> func21 = DebugText.__c.__9__5_0;
            if (func21 != null)
            {
                func22 = func21;
            }
            else
            {
                DebugText.__c obj14 = DebugText.__c.__9;
                Func<string, int> func23 = new Func<string, int>(obj14._SortKeysByPriority_b__5_0);
                DebugText.__c.__9__5_0 = func23;
                func22 = func23;
            }
            IOrderedEnumerable<string> orderedEnumerable11 = Enumerable.OrderBy<string, int>(dictionary27, func22);
            List<string> list11 = Enumerable.ToList<string>(orderedEnumerable11);
            DebugText.sortedKeys = list11;
        }
        // RVA: 0x3BE150 VA: 0x1803BE150
        public static void SortKeysByPriority()
        {
            Func<string, int> func22;
            RuntimeHelpers.RunClassConstructor(typeof(DebugText).TypeHandle);
            Dictionary<string, string> dictionary21 = DebugText.debugEntries;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            Dictionary<string, string>.KeyCollection dictionary22 = dictionary21.Keys;
            RuntimeHelpers.RunClassConstructor(typeof(DebugText.__c).TypeHandle);
            Func<string, int> func21 = DebugText.__c.__9__5_0;
            if (func21 != null)
            {
                func22 = func21;
            }
            else
            {
                DebugText.__c obj11 = DebugText.__c.__9;
                Func<string, int> func23 = new Func<string, int>(obj11._SortKeysByPriority_b__5_0);
                DebugText.__c.__9__5_0 = func23;
                func22 = func23;
            }
            IOrderedEnumerable<string> orderedEnumerable11 = Enumerable.OrderBy<string, int>(dictionary22, func22);
            List<string> list11 = Enumerable.ToList<string>(orderedEnumerable11);
            DebugText.sortedKeys = list11;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public DebugText() : base()
        {
            {} return;
        }
        // RVA: 0x3BE330 VA: 0x1803BE330
        static DebugText()
        {
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            DebugText.debugEntries = dictionary21;
            Dictionary<string, int> dictionary22 = new Dictionary<string, int>();
            DebugText.debugPriority = dictionary22;
            List<string> list11 = new List<string>();
            DebugText.sortedKeys = list11;
        }

        [Serializable]
        public sealed partial class __c
        {
            public static DebugText.__c __9; // static @0x0
            public static Func<string, int> __9__5_0; // static @0x8
            // RVA: 0x3CC720 VA: 0x1803CC720
            static __c()
            {
                DebugText.__c obj1 = new DebugText.__c();
                DebugText.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x3CC340 VA: 0x1803CC340
            public int _SortKeysByPriority_b__5_0(string key)
            {
                RuntimeHelpers.RunClassConstructor(typeof(DebugText).TypeHandle);
                Dictionary<string, int> dictionary21 = DebugText.debugPriority;
                if (dictionary21 != null)
                {
                    if (!(dictionary21.ContainsKey(key)))
                    {
                        return 2147483647;
                    }
                    Dictionary<string, int> dictionary22 = DebugText.debugPriority;
                    if (dictionary22 != null)
                    {
                        return dictionary22[key];
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
