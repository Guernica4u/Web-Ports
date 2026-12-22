using System.Collections;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5524

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class NodeTree
    {
        [global::System.NonSerialized] public Vector2Int __field_position; // 0x10
        [global::System.NonSerialized] public NodeTree __field_parent; // 0x18
        [global::System.NonSerialized] public List<NodeTree> __field_children; // 0x20
        public int height; // 0x28
        public int yDir; // 0x2c
        public Vector2Int position
        {
            // RVA: 0x3A1E20 VA: 0x1803A1E20
            get
            {
                return this.__field_position;
            }
            // RVA: 0x426050 VA: 0x180426050
            set
            {
                this.__field_position = value;
            }
        }
        public NodeTree parent
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__field_parent;
            }
            // RVA: 0x39F390 VA: 0x18039F390
            set
            {
                this.__field_parent = value;
            }
        }
        public List<NodeTree> children
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this.__field_children;
            }
            // RVA: 0x3734A0 VA: 0x1803734A0
            set
            {
                this.__field_children = value;
            }
        }
        // RVA: 0x425FB0 VA: 0x180425FB0
        public NodeTree(Vector2Int position, NodeTree parent) : base()
        {
            this.__field_position = position;
            this.__field_parent = parent;
            List<NodeTree> list11 = new List<NodeTree>();
            this.__field_children = list11;
        }
        // RVA: 0x425C10 VA: 0x180425C10 Slot: 3
        public override string ToString() => "{\"pos\": \"" + __field_position + "\",\"children\":[" + string.Join(",", __field_children.Select(c => c.ToString())) + "]}";

        [Serializable]
        public sealed partial class __c
        {
            public static NodeTree.__c __9; // static @0x0
            public static Func<NodeTree, string> __9__15_0; // static @0x8
            // RVA: 0x430CE0 VA: 0x180430CE0
            static __c()
            {
                NodeTree.__c obj1 = new NodeTree.__c();
                NodeTree.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x430BE0 VA: 0x180430BE0
            public string _ToString_b__15_0(NodeTree c)
            {
                if (c == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = c.ToString();
                return text1;
            }
        }
    }
}
