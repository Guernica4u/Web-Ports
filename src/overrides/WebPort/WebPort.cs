using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace WebPort
{
    /// <summary>Called by every method whose recovered body did not compile. Logs each name once.</summary>
    public static class NotPorted
    {
        public static readonly Dictionary<string, int> Hits = new Dictionary<string, int>();
        public static void Hit(string member)
        {
            Hits.TryGetValue(member, out int n);
            Hits[member] = n + 1;
            if (n == 0) Debug.LogWarning("[NotPorted] " + member);
        }
    }

    /// <summary>Same field order as List&lt;T&gt;, so code with an inlined List.Add keeps working.</summary>
    public sealed class ListRaw<T> { public T[] _items; public int _size; public int _version; public object _syncRoot; }

    /// <summary>Managed equivalents of the IL2CPP runtime operations the decompiler leaves behind.</summary>
    public static class Raw
    {
        public static ListRaw<T> L<T>(List<T> l) => l == null ? throw new NullReferenceException() : UnsafeUtility.As<List<T>, ListRaw<T>>(ref l);
        public static Type HierAt(Type have, Type want) => have != null && want.IsAssignableFrom(have) ? want : null;
        public static int Depth(Type t) { int n = 0; for (; t != null; t = t.BaseType) n++; return n; }
        public static Type ElemClass(object o) { var t = o.GetType(); return t.IsEnum ? Enum.GetUnderlyingType(t) : t; }
        public static Type ElemClass(Type t) => t.IsEnum ? Enum.GetUnderlyingType(t) : t;
        public static T Unbox<T>(object o) => o is T t ? t : (T)Convert.ChangeType(o.GetType().IsEnum ? Convert.ChangeType(o, Enum.GetUnderlyingType(o.GetType())) : o, typeof(T));
        public static float Abs(float v) => Mathf.Abs(v);
        public static double Abs(double v) => Math.Abs(v);
        public static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        public static float Magnitude(Vector3 v) => v.magnitude;
        public static float Angle(Vector3 a, Vector3 b) => Vector3.Angle(a, b);
        public static float Distance(Vector3 a, Vector3 b) => Vector3.Distance(a, b);
        public static Vector3 Normalized(Vector3 v) => v.normalized;
        /// <summary>IL2CPP's `klass->hierarchy[depth(T) - 1]`: T itself when the class derives from T.</summary>
        public static Type IsA(object o, Type t) => o != null && t.IsAssignableFrom(o as Type ?? o.GetType()) ? t : null;
        public static object Do(Action a) { a(); return null; }
        public static object Add<T>(List<T> l, T item) { l.Add(item); return null; }
        public static object SetParent(object t, object parent) { ((Transform)t).SetParent((Transform)parent); return null; }
        public static Quaternion FromEulerRad(Vector3 v) => Quaternion.Euler(v * Mathf.Rad2Deg);
        public static Vector3 ToEulerRad(Quaternion q) => q.eulerAngles * Mathf.Deg2Rad;
    }
}
