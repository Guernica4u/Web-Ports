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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5531

using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class GaussianHeightBias : IHeightBiasStrategy
    {
        // RVA: 0x41FA40 VA: 0x18041FA40 Slot: 4
        public float CalculateBias(int x, int y, int size, float outerBiasStrength, float strictness)
        {
            float c = (size - 1) * 0.5f;
            float r = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / Vector2.Distance(Vector2.zero, new Vector2(c, c));
            return Mathf.Exp(-Mathf.Pow(r, 2f) * strictness) * outerBiasStrength;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public GaussianHeightBias() : base()
        {
        }
    }
}
