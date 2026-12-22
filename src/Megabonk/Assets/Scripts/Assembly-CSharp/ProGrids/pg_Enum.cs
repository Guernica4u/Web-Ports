using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5346

using UnityEngine;

namespace ProGrids
{

    public static partial class pg_Enum
    {
        // RVA: 0x3D44B0 VA: 0x1803D44B0
        public static Vector3 InverseAxisMask(Vector3 v, Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                case Axis.NegX:
                    return new Vector3(0f, v.y, v.z);
                case Axis.Y:
                case Axis.NegY:
                    return new Vector3(v.x, 0f, v.z);
                case Axis.Z:
                case Axis.NegZ:
                    return new Vector3(v.x, v.y, 0f);
                default:
                    return v;
            }
        }
        // RVA: 0x3D43E0 VA: 0x1803D43E0
        public static Vector3 AxisMask(Vector3 v, Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                case Axis.NegX:
                    return new Vector3(v.x, 0f, 0f);
                case Axis.Y:
                case Axis.NegY:
                    return new Vector3(0f, v.y, 0f);
                case Axis.Z:
                case Axis.NegZ:
                    return new Vector3(0f, 0f, v.z);
                default:
                    return v;
            }
        }
        // RVA: 0x3D4560 VA: 0x1803D4560
        public static float SnapUnitValue(SnapUnit su)
        {
            if (unchecked((uint)(unchecked((int)(su)))) > 6)
            {
                return 1.0f;
            }
            switch (unchecked((long)(int)(su)))
            {
                case 0:
                {
                    return 1.0f;
                }
                case 1:
                {
                    return 0.01f;
                }
                case 2:
                {
                    return 0.001f;
                }
                case 3:
                {
                    return 0.025399987f;
                }
                case 4:
                {
                    return 0.3048f;
                }
                case 5:
                {
                    return 1.09361f;
                }
                case 6:
                default:
                {
                    return 5.0f;
                }
            }
        }
    }
}
