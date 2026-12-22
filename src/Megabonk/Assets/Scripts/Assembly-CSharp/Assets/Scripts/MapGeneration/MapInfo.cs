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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5515

using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.MapGeneration
{

    public static partial class MapInfo
    {
        public static Vector3 mapBoundsLower; // static @0x0
        public static Vector3 mapBoundsUpper; // static @0xc
        public static Vector3 mapCenter; // static @0x18
        public static Vector3 mapSize; // static @0x24
        // RVA: 0x422CC0 VA: 0x180422CC0
        public static float DespawnEnemyHeight()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
            return MapInfo.mapBoundsLower.y - 10.0f;
        }
        // RVA: 0x422D20 VA: 0x180422D20
        static MapInfo() { mapBoundsLower = Vector3.one * -100f; }
    }
}
