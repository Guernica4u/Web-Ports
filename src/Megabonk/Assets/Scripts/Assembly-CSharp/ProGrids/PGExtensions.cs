// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5357

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace ProGrids
{

    public static partial class PGExtensions
    {
        // RVA: 0x3C4BB0 VA: 0x1803C4BB0
        public static bool Contains(Transform[] t_arr, Transform t)
        {
            if (t_arr == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            while (true)
            {
                int num2;
                if (num1 >= t_arr.Length)
                {
                    num2 = 0;
                    return unchecked((byte)(num2)) != 0;
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(t_arr.Length)))
                {
                    break;
                }
                Transform transform1 = t_arr[unchecked((long)(int)(num1))];
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (transform1 == t)
                {
                    num2 = 1;
                    return unchecked((byte)(num2)) != 0;
                }
                num1 += 1;
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3C4CE0 VA: 0x1803C4CE0
        public static float Sum(Vector3 v)
        {
            return v.y + v.x + v.z;
        }
        // RVA: 0x3C4C60 VA: 0x1803C4C60
        public static bool InFrustum(Camera cam, Vector3 point)
        {
            unsafe
            {
                float real6;
                if (cam == null)
                {
                    throw new NullReferenceException();
                }
                var obj1 = point.x;
                float real1 = point.z;
                float real2 = point.x;
                float real3 = point.y;
                float real4 = point.x;
                float real5 = point.y;
                Vector3 vector31 = cam.WorldToViewportPoint(new Vector3 { x = real2, y = real3, z = real1 });
                if ((vector31.x >= 0f) == false)
                {
                    real6 = vector31.x;
                    return false;
                }
                if ((1.0f >= vector31.x) == false)
                {
                    real6 = vector31.x;
                    return false;
                }
                if ((vector31.y >= 0f) == false)
                {
                    real6 = vector31.y;
                    return false;
                }
                if ((1.0f >= vector31.y) == false)
                {
                    real6 = vector31.y;
                    return false;
                }
                return (vector31.z >= 0f) == true;
            }
        }
    }
}
