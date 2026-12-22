using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5356

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace ProGrids
{

    public static partial class pg_Util
    {
        public const float EPSILON = 0.0001f;
        public static Dictionary<Transform, pg_Util.SnapEnabledOverride> m_SnapOverrideCache; // static @0x0
        public static Dictionary<Type, bool> m_NoSnapAttributeTypeCache; // static @0x8
        public static Dictionary<Type, MethodInfo> m_ConditionalSnapAttributeCache; // static @0x10
        // RVA: 0x3D4CB0 VA: 0x1803D4CB0
        public static Color ColorWithString(string value)
        {
            pg_Util.__c__DisplayClass0_0 displayClass = new pg_Util.__c__DisplayClass0_0();
            displayClass.valid = "01234567890.,";
            string text = new string(value.Where(new Func<char, bool>(displayClass._ColorWithString_b__0)).ToArray());
            string[] array = text.Split(',', StringSplitOptions.None);
            if (array.Length < 4)
            {
                return Color.white;
            }
            return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
        }
        // RVA: 0x3D6520 VA: 0x1803D6520
        public static Vector3 VectorToMask(Vector3 vec)
        {
            Vector3 __ret = default;
            float real1 = ((global::WebPort.Raw.Abs(vec.x)) > (Mathf.Epsilon)) == false ? 0f : 1.0f;
            float real2 = ((global::WebPort.Raw.Abs(vec.y)) > (Mathf.Epsilon)) == false ? 0f : 1.0f;
            float real3 = ((global::WebPort.Raw.Abs(vec.z)) > Mathf.Epsilon) == true ? 1.0f : 0f;
            __ret.x = real1;
            __ret.y = real2;
            float real4 = global::WebPort.Raw.Abs(vec.z);
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x3D53B0 VA: 0x1803D53B0
        public static Axis MaskToAxis(Vector3 vec)
        {
            int num1 = ((((global::WebPort.Raw.Abs(vec.x)) > 0f) == true) ? 1 : 0);
            int num2 = ((((global::WebPort.Raw.Abs(vec.y)) > 0f) == false) ? num1 : ((((global::WebPort.Raw.Abs(vec.x)) > 0f) == true) ? 1 : 0) | 2);
            int num3 = ((((global::WebPort.Raw.Abs(vec.z)) > 0f) == false) ? num2 : ((((global::WebPort.Raw.Abs(vec.y)) > 0f) == false) ? num1 : ((((global::WebPort.Raw.Abs(vec.x)) > 0f) == true) ? 1 : 0) | 2) | 4);
            return unchecked((Axis)(num3));
        }
        // RVA: 0x3D45E0 VA: 0x1803D45E0
        public static Axis BestAxis(Vector3 vec)
        {
            if (((global::WebPort.Raw.Abs(vec.x)) > (global::WebPort.Raw.Abs(vec.y))) != false)
            {
                if (((global::WebPort.Raw.Abs(vec.x)) > (global::WebPort.Raw.Abs(vec.z))) != false)
                {
                    return unchecked((Axis)(1));
                }
            }
            int num1 = ((global::WebPort.Raw.Abs(vec.y)) > (global::WebPort.Raw.Abs(vec.x))) == false ? 4 : ((((global::WebPort.Raw.Abs(vec.y)) > (global::WebPort.Raw.Abs(vec.z))) == true) ? 2 : 4);
            return unchecked((Axis)(num1));
        }
        // RVA: 0x3D4630 VA: 0x1803D4630
        public static Axis CalcDragAxis(Vector3 movement, Camera cam)
        {
            float real16;
            float real17;
            float real18;
            int num4;
            float real1 = movement.y;
            float real2 = movement.z;
            float real3 = movement.x;
            RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
            float real4 = ((global::WebPort.Raw.Abs(real3)) > (Mathf.Epsilon)) == false ? 0f : 1.0f;
            float real5 = ((global::WebPort.Raw.Abs(real1)) > (Mathf.Epsilon)) == false ? 0.0f : 1.0f;
            float real6 = ((global::WebPort.Raw.Abs(real2)) > Mathf.Epsilon) == true ? 1.0f : 0f;
            if (!(float.IsNaN(real5 + real4 + real6)))
            {
                goto L_1803d4bcb;
            }
            L_1803d4835:
            int num1 = ((((global::WebPort.Raw.Abs(real4)) > 0f) == true) ? 1 : 0);
            int num2 = ((((global::WebPort.Raw.Abs(real5)) > 0f) == false) ? num1 : ((((global::WebPort.Raw.Abs(real4)) > 0f) == true) ? 1 : 0) | 2);
            int num3 = ((global::WebPort.Raw.Abs(real6)) > (0f)) == false ? num2 : ((((global::WebPort.Raw.Abs(real5)) > 0f) == false) ? num1 : ((((global::WebPort.Raw.Abs(real4)) > 0f) == true) ? 1 : 0) | 2) | 4;
            if (num3 != 1)
            {
                goto L_1803d4bcd;
            }
            if (cam != null)
            {
                goto L_1803d4bcf;
            }
            L_1803d4bca:
            throw new NullReferenceException();
            L_1803d4bcf:
            Transform transform1 = cam.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.forward;
            if (false)
            {

            }
            float real7 = vector31.z;
            float real8 = vector31.y;
            float real9 = vector31.x;
            float real10 = vector31.x * Vector3.up.x;
            float real11 = global::WebPort.Raw.Abs(vector31.y * Vector3.up.y + vector31.x * Vector3.up.x + vector31.z * Vector3.up.z);
            float real12 = vector31.z * Vector3.up.z;
            Transform transform2 = cam.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform2.forward;
            if (false)
            {

            }
            float real13 = vector31.z * Vector3.forward.z;
            float real14 = vector31.x * Vector3.forward.x;
            float real15 = global::WebPort.Raw.Abs(vector31.y * Vector3.forward.y + real14 + vector31.z * Vector3.forward.z);
            real16 = vector31.z;
            real17 = vector31.y;
            real18 = vector31.x;
            num4 = ((((global::WebPort.Raw.Abs(vector31.y * Vector3.forward.y + vector31.x * Vector3.forward.x + vector31.z * Vector3.forward.z)) > real11) == false) ? 2 : 4);
            return unchecked((Axis)(num4));
            goto L_1803d4bce;
            L_1803d4bcd:
            if (num3 == 2)
            {
                if (cam == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform3 = cam.transform;
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector32 = transform3.forward;
                if (false)
                {

                }
                float real19 = vector32.z;
                float real20 = vector32.y;
                float real21 = vector32.x;
                float real22 = vector32.x * Vector3.right.x;
                float real23 = global::WebPort.Raw.Abs(vector32.y * Vector3.right.y + vector32.x * Vector3.right.x + vector32.z * Vector3.right.z);
                float real24 = vector32.z * Vector3.right.z;
                Transform transform4 = cam.transform;
                if (transform4 == null)
                {
                    throw new NullReferenceException();
                }
                vector32 = transform4.forward;
                if (false)
                {

                }
                float real25 = vector32.z * Vector3.forward.z;
                float real26 = vector32.x * Vector3.forward.x;
                float real27 = global::WebPort.Raw.Abs(vector32.y * Vector3.forward.y + real26 + vector32.z * Vector3.forward.z);
                if (((global::WebPort.Raw.Abs(vector32.y * Vector3.forward.y + real26 + real25)) > real23) == true)
                {
                    real16 = vector32.z;
                    real17 = vector32.y;
                    real18 = vector32.x;
                    num4 = 4;
                    return unchecked((Axis)(num4));
                }
                real16 = vector32.z;
                real17 = vector32.y;
                real18 = vector32.x;
                num4 = 1;
                return unchecked((Axis)(num4));
            }
            if (num3 != 3)
            {
                if (num3 == 4)
                {
                    if (cam == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform5 = cam.transform;
                    if (transform5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector33 = transform5.forward;
                    if (false)
                    {

                    }
                    float real28 = vector33.z;
                    float real29 = vector33.y;
                    float real30 = vector33.x;
                    float real31 = vector33.x * Vector3.right.x;
                    float real32 = global::WebPort.Raw.Abs(vector33.y * Vector3.right.y + vector33.x * Vector3.right.x + vector33.z * Vector3.right.z);
                    float real33 = vector33.z * Vector3.right.z;
                    Transform transform6 = cam.transform;
                    if (transform6 == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector33 = transform6.forward;
                    if (false)
                    {

                    }
                    float real34 = vector33.z * Vector3.up.z;
                    float real35 = vector33.x * Vector3.up.x;
                    bool flag1 = ((global::WebPort.Raw.Abs(vector33.y * Vector3.up.y + real35 + real34)) > real32) == true;
                    float real36 = global::WebPort.Raw.Abs(vector33.y * Vector3.up.y + real35 + vector33.z * Vector3.up.z);
                    real16 = vector33.z;
                    real17 = vector33.y;
                    real18 = vector33.x;
                    num4 = ((flag1 ? 1 : 0) + 0x1);
                    return unchecked((Axis)(num4));
                }
            }
            num4 = 0;
            return unchecked((Axis)(num4));
            L_1803d4bce:
            goto L_1803d4bcc;
            L_1803d4bcb:
            if (!(real5 + real4 + real6 == 2.0f || float.IsNaN(real5 + real4 + real6)))
            {
                goto L_1803d4835;
            }
            Vector3 vector34 = Vector3.one;
            float real37 = Vector3.one.y;
            float real38 = Vector3.one.x;
            float real39 = Vector3.one.y - real5;
            float real40 = Vector3.one.z - real6;
            Vector3 vector35 = Vector3.one;
            int num5 = ((((global::WebPort.Raw.Abs(vector34.x - real4)) > 0f) == true) ? 1 : 0);
            int num6 = ((((global::WebPort.Raw.Abs(real39)) > 0f) == false) ? num5 : ((((global::WebPort.Raw.Abs(vector34.x - real4)) > 0f) == true) ? 1 : 0) | 2);
            num4 = ((((global::WebPort.Raw.Abs(real40)) > 0f) == false) ? num6 : ((((global::WebPort.Raw.Abs(real39)) > 0f) == false) ? num5 : ((((global::WebPort.Raw.Abs(vector34.x - real4)) > 0f) == true) ? 1 : 0) | 2) | 4);
            return unchecked((Axis)(num4));
            L_1803d4bcc: ;
        }
        // RVA: 0x3D64E0 VA: 0x1803D64E0
        public static float ValueFromMask(Vector3 val, Vector3 mask)
        {
            if (((global::WebPort.Raw.Abs(mask.x)) > 0.0001f) == true)
            {
                return val.x;
            }
            if (((global::WebPort.Raw.Abs(mask.y)) > 0.0001f) == true)
            {
                return val.y;
            }
            return val.z;
        }
        // RVA: 0x3D6320 VA: 0x1803D6320
        public static Vector3 SnapValue(Vector3 val, float snapValue)
        {
            Vector3 __ret = default;
            RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
            float real1 = pg_Util.Snap(val.x, snapValue);
            float real2 = pg_Util.Snap(val.y, snapValue);
            float real3 = pg_Util.Snap(val.z, snapValue);
            __ret.x = real1;
            __ret.y = real2;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x3D4EB0 VA: 0x1803D4EB0
        public static Type GetType(string type, string assembly = default)
        {
            pg_Util.__c__DisplayClass7_0 displayClass = new pg_Util.__c__DisplayClass7_0();
            displayClass.assembly = assembly;
            Type result = Type.GetType(type);
            if (result != null)
            {
                return result;
            }
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            IEnumerable<Assembly> source = assembly == null ? (IEnumerable<Assembly>)assemblies : assemblies.Where(new Func<Assembly, bool>(displayClass._GetType_b__0));
            foreach (Assembly asm in source)
            {
                Type type2 = asm.GetType(type);
                if (type2 != null)
                {
                    return type2;
                }
            }
            return null;
        }
        // RVA: 0x3D5400 VA: 0x1803D5400
        public static void SetUnityGridEnabled(bool isEnabled)
        {
            RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
            Type type1 = pg_Util.GetType("UnityEditor.AnnotationUtility", null);
            if (type1 == null)
            {
                throw new NullReferenceException();
            }
            PropertyInfo propertyInfo1 = type1.GetProperty("showGrid", (BindingFlags)(40));
            bool flag1 = isEnabled;
            object obj5 = (object)(flag1);
            if (propertyInfo1 == null)
            {
                throw new NullReferenceException();
            }
            propertyInfo1.SetValue(0, obj5, (BindingFlags)(40), null, null, null);
        }
        // RVA: 0x3D52C0 VA: 0x1803D52C0
        public static bool GetUnityGridEnabled()
        {
            unsafe
            {
                try
                {
                    RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                    Type type1 = pg_Util.GetType("UnityEditor.AnnotationUtility", null);
                    if (type1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    PropertyInfo propertyInfo1 = type1.GetProperty("showGrid", (BindingFlags)(40));
                    if (propertyInfo1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    object obj3 = propertyInfo1.GetValue(0, null);
                    if (obj3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(obj3 is bool))
                    {
                        throw new InvalidCastException();
                    }
                    bool obj4 = (bool)obj3;
                    return obj4;
                }
                catch (System.Exception __ex)
                {
                    return false;
                }
            }
        }
        // RVA: 0x3D61C0 VA: 0x1803D61C0
        public static Vector3 SnapValue(Vector3 val, Vector3 mask, float snapValue)
        {
            Vector3 __ret = default;
            float real2;
            float real3;
            float real4;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.x))) == true)
            {
                float real1 = global::WebPort.Raw.Abs(mask.x);
                real2 = val.y;
                real3 = val.z;
                real4 = val.x;
            }
            else
            {
                float real5 = val.y;
                float real6 = val.z;
                float real7 = val.x;
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real8 = pg_Util.Snap(real7, snapValue);
                real2 = real5;
                real3 = real6;
                real4 = real8;
            }
            float real10;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.y))) == true)
            {
                float real9 = global::WebPort.Raw.Abs(mask.y);
                real10 = real2;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real11 = pg_Util.Snap(real2, snapValue);
                real10 = real11;
            }
            float real13;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.z))) == true)
            {
                float real12 = global::WebPort.Raw.Abs(mask.z);
                real13 = real3;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real14 = pg_Util.Snap(real3, snapValue);
                real13 = real14;
            }
            __ret.x = real4;
            __ret.y = real10;
            __ret.z = real13;
            return __ret;
        }
        // RVA: 0x3D5DE0 VA: 0x1803D5DE0
        public static Vector3 SnapToCeil(Vector3 val, Vector3 mask, float snapValue)
        {
            Vector3 __ret = default;
            float real2;
            float real3;
            float real4;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.x))) == true)
            {
                float real1 = global::WebPort.Raw.Abs(mask.x);
                real2 = val.z;
                real3 = val.x;
                real4 = val.y;
            }
            else
            {
                float real5 = val.z;
                float real6 = val.x;
                float real7 = val.y;
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real8 = Mathf.Ceil(real6 / snapValue);
                real2 = real5;
                real3 = real8 * snapValue;
                real4 = real7;
            }
            float real10;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.y))) == true)
            {
                float real9 = global::WebPort.Raw.Abs(mask.y);
                real10 = real4;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real11 = Mathf.Ceil(real4 / snapValue);
                real10 = real11 * snapValue;
            }
            float real13;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.z))) == true)
            {
                float real12 = global::WebPort.Raw.Abs(mask.z);
                real13 = real2;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real14 = Mathf.Ceil(real2 / snapValue);
                real13 = real14 * snapValue;
            }
            __ret.x = real3;
            __ret.y = real10;
            __ret.z = real13;
            return __ret;
        }
        // RVA: 0x3D5F80 VA: 0x1803D5F80
        public static Vector3 SnapToFloor(Vector3 val, float snapValue)
        {
            Vector3 __ret = default;
            float real1 = val.x;
            float real2 = val.y;
            float real3 = val.z;
            RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
            float real4 = Mathf.Floor(real1 / snapValue);
            __ret.x = real4 * snapValue;
            float real5 = Mathf.Floor(real2 / snapValue);
            __ret.y = real5 * snapValue;
            float real6 = Mathf.Floor(real3 / snapValue);
            __ret.z = real6 * snapValue;
            return __ret;
        }
        // RVA: 0x3D6050 VA: 0x1803D6050
        public static Vector3 SnapToFloor(Vector3 val, Vector3 mask, float snapValue)
        {
            Vector3 __ret = default;
            float real2;
            float real3;
            float real4;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.x))) == true)
            {
                float real1 = global::WebPort.Raw.Abs(mask.x);
                real2 = val.z;
                real3 = val.x;
                real4 = val.y;
            }
            else
            {
                float real5 = val.z;
                float real6 = val.x;
                float real7 = val.y;
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real8 = Mathf.Floor(real6 / snapValue);
                real2 = real5;
                real3 = real8 * snapValue;
                real4 = real7;
            }
            float real10;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.y))) == true)
            {
                float real9 = global::WebPort.Raw.Abs(mask.y);
                real10 = real4;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real11 = Mathf.Floor(real4 / snapValue);
                real10 = real11 * snapValue;
            }
            float real13;
            if ((0.0001f > (global::WebPort.Raw.Abs(mask.z))) == true)
            {
                float real12 = global::WebPort.Raw.Abs(mask.z);
                real13 = real2;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
                float real14 = Mathf.Floor(real2 / snapValue);
                real13 = real14 * snapValue;
            }
            __ret.x = real3;
            __ret.y = real10;
            __ret.z = real13;
            return __ret;
        }
        // RVA: 0x3D63E0 VA: 0x1803D63E0
        public static float Snap(float val, float round)
        {
            return Mathf.Round(val / round) * round;
        }
        // RVA: 0x3D5F50 VA: 0x1803D5F50
        public static float SnapToFloor(float val, float snapValue)
        {
            float real1 = Mathf.Floor(val / snapValue);
            return real1 * snapValue;
        }
        // RVA: 0x3D5DB0 VA: 0x1803D5DB0
        public static float SnapToCeil(float val, float snapValue)
        {
            float real1 = Mathf.Ceil(val / snapValue);
            return real1 * snapValue;
        }
        // RVA: 0x3D4BD0 VA: 0x1803D4BD0
        public static Vector3 CeilFloor(Vector3 v)
        {
            Vector3 __ret = default;
            int num1 = (((0f > v.x) == false) ? 1 : -1);
            float real1 = (float)((((0f > v.x) == false) ? 1 : -1));
            float real2 = v.x;
            v.x = real1;
            int num2 = (((0f > v.y) == false) ? 1 : -1);
            float real3 = (float)((((0f > v.y) == false) ? 1 : -1));
            float real4 = v.y;
            v.y = real3;
            int num3 = (((0f > v.z) == false) ? 1 : -1);
            float real5 = (float)((((0f > v.z) == false) ? 1 : -1));
            float real6 = v.z;
            v.z = real5;
            float real7 = v.x;
            float real8 = v.y;
            __ret.x = real7;
            __ret.y = real8;
            float real9 = v.z;
            __ret.z = real9;
            return __ret;
        }
        // RVA: 0x3D4C40 VA: 0x1803D4C40
        public static void ClearSnapEnabledCache()
        {
            RuntimeHelpers.RunClassConstructor(typeof(pg_Util).TypeHandle);
            Dictionary<Transform, pg_Util.SnapEnabledOverride> dictionary21 = pg_Util.m_SnapOverrideCache;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Clear(); return;
        }
        // RVA: 0x3D5500 VA: 0x1803D5500
        public static bool SnapIsEnabled(Transform t)
        {
            pg_Util.SnapEnabledOverride snapEnabledOverride;
            if (pg_Util.m_SnapOverrideCache.TryGetValue(t, out snapEnabledOverride))
            {
                return snapEnabledOverride.IsEnabled();
            }
            Component[] components = t.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                pg_Util.__c__DisplayClass26_0 displayClass = new pg_Util.__c__DisplayClass26_0();
                displayClass.c = components[i];
                if (displayClass.c == null) continue;
                Type type = displayClass.c.GetType();
                bool noSnap;
                if (!pg_Util.m_NoSnapAttributeTypeCache.TryGetValue(type, out noSnap))
                {
                    object[] attributes = type.GetCustomAttributes(true);
                    noSnap = attributes.Any(new Func<object, bool>(pg_Util.__c.__9._SnapIsEnabled_b__26_0));
                    pg_Util.m_NoSnapAttributeTypeCache.Add(type, noSnap);
                }
                if (noSnap)
                {
                    pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.SnapIsEnabledOverride(false));
                    return true;
                }
                MethodInfo methodInfo;
                if (!pg_Util.m_ConditionalSnapAttributeCache.TryGetValue(type, out methodInfo))
                {
                    if (type.GetCustomAttributes(true).Any(new Func<object, bool>(pg_Util.__c.__9._SnapIsEnabled_b__26_2)))
                    {
                        methodInfo = type.GetMethod("IsSnapEnabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
                        pg_Util.m_ConditionalSnapAttributeCache.Add(type, methodInfo);
                    }
                    else
                    {
                        pg_Util.m_ConditionalSnapAttributeCache.Add(type, null);
                    }
                }
                if (methodInfo != null)
                {
                    pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.ConditionalSnapOverride(new Func<bool>(displayClass._SnapIsEnabled_b__3)));
                    return (bool)methodInfo.Invoke(displayClass.c, null);
                }
            }
            pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.SnapIsEnabledOverride(true));
            return true;
        }
        // RVA: 0x3D65C0 VA: 0x1803D65C0
        static pg_Util()
        {
            Dictionary<Transform, pg_Util.SnapEnabledOverride> dictionary21 = new Dictionary<Transform, pg_Util.SnapEnabledOverride>();
            pg_Util.m_SnapOverrideCache = dictionary21;
            Dictionary<Type, bool> dictionary22 = new Dictionary<Type, bool>();
            pg_Util.m_NoSnapAttributeTypeCache = dictionary22;
            Dictionary<Type, MethodInfo> dictionary23 = new Dictionary<Type, MethodInfo>();
            pg_Util.m_ConditionalSnapAttributeCache = dictionary23;
        }

        public abstract partial class SnapEnabledOverride
        {
            public abstract bool IsEnabled();
            // RVA: 0x34A570 VA: 0x18034A570
            public SnapEnabledOverride() : base()
            {
            }
        }

        public partial class SnapIsEnabledOverride : pg_Util.SnapEnabledOverride
        {
            [global::System.NonSerialized] public bool m_SnapIsEnabled; // 0x10
            // RVA: 0x3C8470 VA: 0x1803C8470
            public SnapIsEnabledOverride(bool snapIsEnabled) : base()
            {
                this.m_SnapIsEnabled = snapIsEnabled;
            }
            // RVA: 0x3848E0 VA: 0x1803848E0 Slot: 4
            public override bool IsEnabled()
            {
                return this.m_SnapIsEnabled;
            }
        }

        public partial class ConditionalSnapOverride : pg_Util.SnapEnabledOverride
        {
            public Func<bool> m_IsEnabledDelegate; // 0x10
            // RVA: 0x3A2670 VA: 0x1803A2670
            public ConditionalSnapOverride(Func<bool> d) : base()
            {
                this.m_IsEnabledDelegate = d;
            }
            // RVA: 0x3BD170 VA: 0x1803BD170 Slot: 4
            public override bool IsEnabled()
            {
                unsafe
                {
                    Func<bool> func11 = this.m_IsEnabledDelegate;
                    if (func11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    bool flag1 = func11.Invoke();
                    return flag1;
                }
            }
        }

        [Serializable]
        public sealed partial class __c
        {
            public static pg_Util.__c __9; // static @0x0
            public static Func<object, bool> __9__26_0; // static @0x8
            public static Func<object, bool> __9__26_2; // static @0x10
            // RVA: 0x3CC6B0 VA: 0x1803CC6B0
            static __c()
            {
                pg_Util.__c obj1 = new pg_Util.__c();
                pg_Util.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x3CC260 VA: 0x1803CC260
            public bool _SnapIsEnabled_b__26_0(object x)
            {
                if (x != null)
                {
                    string text1 = x.ToString();
                    if (text1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    return text1.Contains("ProGridsNoSnap"); /* tail */
                }
                return false;
            }
            // RVA: 0x3CC2D0 VA: 0x1803CC2D0
            public bool _SnapIsEnabled_b__26_2(object x)
            {
                if (x != null)
                {
                    string text1 = x.ToString();
                    if (text1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    return text1.Contains("ProGridsConditionalSnap"); /* tail */
                }
                return false;
            }
        }

        public sealed partial class __c__DisplayClass0_0
        {
            public string valid; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass0_0() : base()
            {
            }
            // RVA: 0x3CC420 VA: 0x1803CC420
            public bool _ColorWithString_b__0(char c)
            {
                if (this.valid == null)
                {
                    throw new NullReferenceException();
                }
                return this.valid.Contains(c); /* tail */
            }
        }

        public sealed partial class __c__DisplayClass26_0
        {
            public Component c; // 0x10
            public MethodInfo mi; // 0x18
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass26_0() : base()
            {
            }
            // RVA: 0x3CC440 VA: 0x1803CC440
            public bool _SnapIsEnabled_b__1()
            {
                unsafe
                {
                    if (this.mi == null)
                    {
                        var obj1 = this.mi;
                    }
                    else
                    {
                        object obj2 = this.mi.Invoke(this.c, null);
                        if (obj2 != null)
                        {
                            if (!(obj2 is bool))
                            {
                                throw new InvalidCastException();
                            }
                            bool obj3 = (bool)obj2;
                            return obj3;
                        }
                    }
                    throw new NullReferenceException();
                }
            }
            // RVA: 0x3CC440 VA: 0x1803CC440
            public bool _SnapIsEnabled_b__3()
            {
                unsafe
                {
                    if (this.mi == null)
                    {
                        var obj1 = this.mi;
                    }
                    else
                    {
                        object obj2 = this.mi.Invoke(this.c, null);
                        if (obj2 != null)
                        {
                            if (!(obj2 is bool))
                            {
                                throw new InvalidCastException();
                            }
                            bool obj3 = (bool)obj2;
                            return obj3;
                        }
                    }
                    throw new NullReferenceException();
                }
            }
        }

        public sealed partial class __c__DisplayClass7_0
        {
            public string assembly; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass7_0() : base()
            {
            }
            // RVA: 0x3CC660 VA: 0x1803CC660
            public bool _GetType_b__0(Assembly x)
            {
                if (x != null)
                {
                    string text1 = x.FullName;
                    if (text1 != null)
                    {
                        return text1.Contains(this.assembly); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
