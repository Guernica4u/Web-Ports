// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5407

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Utility
{

    public static partial class MyLogger
    {
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void Log(string s, GameObject context = default)
        {
        }
        // RVA: 0x3E4EF0 VA: 0x1803E4EF0
        public static void LogInBuild(string s, GameObject context = default)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
            if (context == null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.Log(s); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.Log(s, context); return;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void LogError(string s, GameObject context = default)
        {
        }
        // RVA: 0x3E4E40 VA: 0x1803E4E40
        public static void LogErrorInBuild(string s, GameObject context = default)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
            if (context == null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogError(s); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogError(s, context); return;
            }
        }
    }
}
