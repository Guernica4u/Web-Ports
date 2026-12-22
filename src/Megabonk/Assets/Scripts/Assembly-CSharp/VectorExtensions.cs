using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4632

using System.Numerics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

using static __SharedBodyStubs;

public partial class VectorExtensions : MonoBehaviour
{
    // RVA: 0x34A670 VA: 0x18034A670
    public static UnityEngine.Vector3 XZVector(UnityEngine.Vector3 v)
    {
        UnityEngine.Vector3 __ret = default;
        float real1 = v.x;
        __ret.x = real1;
        float real2 = v.z;
        __ret.z = real2;
        __ret.y = 0.0f;
        return __ret;
    }
    // RVA: 0x34A650 VA: 0x18034A650
    public static Vector2 XZVector2(UnityEngine.Vector3 v) => new Vector2(v.x, v.z);
    // RVA: 0x34A610 VA: 0x18034A610
    public static System.Numerics.Vector3 UnityToNet(UnityEngine.Vector3 vec) => new System.Numerics.Vector3(vec.x, vec.y, vec.z);
    // RVA: 0x34A5F0 VA: 0x18034A5F0
    public static UnityEngine.Vector3 NetToUnity(System.Numerics.Vector3 vec)
    {
        UnityEngine.Vector3 __ret = default;
        __ret.x = vec.X;
        __ret.y = vec.Y;
        __ret.z = vec.Z;
        return __ret;
    }
    // RVA: 0x34A580 VA: 0x18034A580
    public static UnityEngine.Vector3 ClampVector(UnityEngine.Vector3 vec, float min, float max)
    {
        UnityEngine.Vector3 __ret = default;
        float real3;
        float real1 = (min > vec.x) == true ? min : (vec.x > max) == false ? vec.x : max;
        float real2 = (min > vec.y) == true ? min : (vec.y > max) == false ? vec.y : max;
        if ((min > vec.z) == true)
        {
            real3 = min;
        }
        else if ((vec.z > max) == false)
        {
            real3 = vec.z;
        }
        else
        {
            __ret.x = real1;
            __ret.y = real2;
            __ret.z = max;
            return __ret;
        }
        __ret.x = real1;
        __ret.y = real2;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public VectorExtensions() : base()
    {
        {} return;
    }
}
