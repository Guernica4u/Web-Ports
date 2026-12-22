using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5277

using Rewired;
using System;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Rewired.Internal
{

    public static partial class ControllerTemplateFactory
    {
        public static Type[] _defaultTemplateTypes; // static @0x0
        public static Type[] _defaultTemplateInterfaceTypes; // static @0x8
        public static Type[] templateTypes
        {
            // RVA: 0x3A1CD0 VA: 0x1803A1CD0
            get
            {
                RuntimeHelpers.RunClassConstructor(typeof(ControllerTemplateFactory).TypeHandle);
                return ControllerTemplateFactory._defaultTemplateTypes;
            }
        }
        public static Type[] templateInterfaceTypes
        {
            // RVA: 0x3A1C80 VA: 0x1803A1C80
            get
            {
                RuntimeHelpers.RunClassConstructor(typeof(ControllerTemplateFactory).TypeHandle);
                return ControllerTemplateFactory._defaultTemplateInterfaceTypes;
            }
        }
        // RVA: 0x3A1360 VA: 0x1803A1360
        public static IControllerTemplate Create(Guid typeGuid, object payload)
        {
            if (typeGuid == GamepadTemplate.typeGuid) return new GamepadTemplate(payload);
            if (typeGuid == RacingWheelTemplate.typeGuid) return new RacingWheelTemplate(payload);
            if (typeGuid == HOTASTemplate.typeGuid) return new HOTASTemplate(payload);
            if (typeGuid == FlightYokeTemplate.typeGuid) return new FlightYokeTemplate(payload);
            if (typeGuid == FlightPedalsTemplate.typeGuid) return new FlightPedalsTemplate(payload);
            if (typeGuid == SixDofControllerTemplate.typeGuid) return new SixDofControllerTemplate(payload);
            return null;
        }
        // RVA: 0x3A16D0 VA: 0x1803A16D0
        static ControllerTemplateFactory()
        {
            Type[] typeArray1 = new Type[6];
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            Type type1 = Type.GetTypeFromHandle(typeof(GamepadTemplate).TypeHandle);
            if (typeArray1 != null)
            {
                if (type1 != null)
                {
                    goto L_1803a17fa;
                }
                L_1803a17f9:
                if (unchecked((uint)(typeArray1.Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x0] = type1;
                Type type2 = Type.GetTypeFromHandle(typeof(RacingWheelTemplate).TypeHandle);
                if (type2 != null)
                {
                    Type type = type2 as Type;
                    if (type == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(typeArray1.Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x1] = type2;
                Type type3 = Type.GetTypeFromHandle(typeof(HOTASTemplate).TypeHandle);
                if (type3 != null)
                {
                    Type type4 = type3 as Type;
                    if (type4 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(typeArray1.Length)) <= 2)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x2] = type3;
                Type type5 = Type.GetTypeFromHandle(typeof(FlightYokeTemplate).TypeHandle);
                if (type5 != null)
                {
                    Type type6 = type5 as Type;
                    if (type6 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(typeArray1.Length)) <= 3)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x3] = type5;
                Type type7 = Type.GetTypeFromHandle(typeof(FlightPedalsTemplate).TypeHandle);
                if (type7 != null)
                {
                    Type type8 = type7 as Type;
                    if (type8 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(typeArray1.Length)) <= 4)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x4] = type7;
                Type type9 = Type.GetTypeFromHandle(typeof(SixDofControllerTemplate).TypeHandle);
                if (type9 != null)
                {
                    Type type10 = type9 as Type;
                    if (type10 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(typeArray1.Length)) <= 5)
                {
                    throw new IndexOutOfRangeException();
                }
                typeArray1[0x5] = type9;
                ControllerTemplateFactory._defaultTemplateTypes = typeArray1;
                Type[] typeArray2 = new Type[6];
                Type type11 = Type.GetTypeFromHandle(typeof(IGamepadTemplate).TypeHandle);
                if (typeArray2 != null)
                {
                    if (type11 != null)
                    {
                        Type type12 = type11 as Type;
                        if (type12 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x0] = type11;
                    Type type13 = Type.GetTypeFromHandle(typeof(IRacingWheelTemplate).TypeHandle);
                    if (type13 != null)
                    {
                        Type type14 = type13 as Type;
                        if (type14 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 1)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x1] = type13;
                    Type type15 = Type.GetTypeFromHandle(typeof(IHOTASTemplate).TypeHandle);
                    if (type15 != null)
                    {
                        Type type16 = type15 as Type;
                        if (type16 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 2)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x2] = type15;
                    Type type17 = Type.GetTypeFromHandle(typeof(IFlightYokeTemplate).TypeHandle);
                    if (type17 != null)
                    {
                        Type type18 = type17 as Type;
                        if (type18 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 3)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x3] = type17;
                    Type type19 = Type.GetTypeFromHandle(typeof(IFlightPedalsTemplate).TypeHandle);
                    if (type19 != null)
                    {
                        Type type20 = type19 as Type;
                        if (type20 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 4)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x4] = type19;
                    Type type21 = Type.GetTypeFromHandle(typeof(ISixDofControllerTemplate).TypeHandle);
                    if (type21 != null)
                    {
                        Type type22 = type21 as Type;
                        if (type22 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(typeArray2.Length)) <= 5)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    typeArray2[0x5] = type21;
                    ControllerTemplateFactory._defaultTemplateInterfaceTypes = typeArray2;
                    return;
                }
                goto L_1803a17fb;
                L_1803a17fa:
                Type type23 = type1 as Type;
                if (type23 == null)
                {
                    throw new System.ArrayTypeMismatchException();
                }
                goto L_1803a17f9;
                L_1803a17fb: ;
            }
            throw new NullReferenceException();
        }
    }
}
