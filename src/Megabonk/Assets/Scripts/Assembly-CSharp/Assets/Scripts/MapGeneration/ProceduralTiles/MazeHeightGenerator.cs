using System.Collections;
using System.Globalization;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5527

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class MazeHeightGenerator
    {
        // RVA: 0x423F10 VA: 0x180423F10
        public static void GenerateHeight(ProceduralTileGeneration tileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
        {
            if (mapParameters == null)
            {
                throw new NullReferenceException();
            }
            if (mapParameters.heightGenerationStrategy == EHeightGenerationStrategy.Me)
            {
                MazeHeightGenerator.GenerateHeightMe(tileGeneration, startNode, seed, mapParameters); return;
            }
            else
            {
                if (mapParameters.heightGenerationStrategy != EHeightGenerationStrategy.Hein)
                {
                    return;
                }
                MazeHeightGenerator.GenerateHeightHein(tileGeneration, startNode, seed, mapParameters); return;
            }
        }
        // RVA: 0x422E10 VA: 0x180422E10
        public static void GenerateHeightHein(ProceduralTileGeneration tileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
        {
            IHeightBiasStrategy bias = mapParameters.biasStrategy == EBiasStrategy.Linear ? new LinearHeightBias() : (IHeightBiasStrategy)new GaussianHeightBias();
            System.Random random = new System.Random(seed);
            List<NodeTree> pending = new List<NodeTree>();
            int height = 0;
            for (NodeTree node = startNode; node != null;)
            {
                NodeTree next = Next(node, pending, out bool popped), parent = node.__field_parent;
                bool follows = next != null && !popped;
                Vector2Int dir = follows ? next.__field_position - node.__field_position : Vector2Int.zero;
                bool straight = follows && node.__field_children.Count == 1 && parent != null && dir == node.__field_position - parent.__field_position;
                int change = 0;
                if (straight)
                {
                    if (mapParameters.volatility > random.NextDouble())
                        change = node.yDir == 0 ? (0.5 > random.NextDouble() ? 1 : -1) : Math.Sign(node.yDir);
                    else
                    {
                        float b = bias.CalculateBias(node.__field_position.x, node.__field_position.y, mapParameters.size, mapParameters.centerHeightTarget, mapParameters.slopeStrength) + mapParameters.yOffset - height;
                        int target = Mathf.RoundToInt(b);
                        if (target > 0) change = node.yDir >= 0 ? 1 : 0;
                        else if (target < 0) change = node.yDir > 0 ? 0 : -1;
                    }
                }
                node.height = height + change;
                foreach (NodeTree child in node.__field_children) child.yDir = change;
                tileGeneration.InstantiateTile(node.__field_position, change > 0 ? node.height - 1 : node.height, change, change >= 0 ? dir : -dir);
                if (next == null) return;
                height = popped ? next.__field_parent.height : node.height;
                node = next;
            }
        }
        // RVA: 0x4235E0 VA: 0x1804235E0
        public static void GenerateHeightMe(ProceduralTileGeneration proceduralTileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
        {
            System.Random random = new System.Random(seed);
            List<NodeTree> pending = new List<NodeTree>();
            int height = 0;
            for (NodeTree node = startNode; node != null;)
            {
                NodeTree next = Next(node, pending, out bool popped), parent = node.__field_parent;
                bool follows = next != null && !popped;
                Vector2Int dir = follows ? next.__field_position - node.__field_position
                    : parent != null ? node.__field_position - parent.__field_position : Vector2Int.zero;
                bool straight = follows && node.__field_children.Count == 1 && parent != null && dir == node.__field_position - parent.__field_position;
                int change = 0;
                if (straight && mapParameters.volatility > random.NextDouble())
                {
                    if (node.yDir != 0) change = Math.Sign(node.yDir);
                    else if (Mathf.Exp(-Mathf.Abs(height) * mapParameters.flatMapBias) > random.NextDouble()) change = height >= 0 ? -1 : 1;
                    else change = 0.5 > random.NextDouble() ? 1 : -1;
                }
                node.height = height + change;
                foreach (NodeTree child in node.__field_children) child.yDir = change;
                Vector2Int d = change < 0 ? -dir : dir, from = parent != null ? node.__field_position - parent.__field_position : d;
                proceduralTileGeneration.InstantiateTile(node.__field_position, change > 0 ? node.height - 1 : node.height,
                    change == 0 ? proceduralTileGeneration.flatTile : proceduralTileGeneration.slopeTile, new Vector3(d.x, 0f, d.y), new Vector3(from.x, 0f, from.y));
                if (next == null) return;
                height = popped ? next.__field_parent.height : node.height;
                node = next;
            }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public MazeHeightGenerator() : base()
        {
        }

        public sealed partial class __c__DisplayClass1_0
        {
            public NodeTree nextNodeTree; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass1_0() : base()
            {
            }
            // RVA: 0x430CD0 VA: 0x180430CD0
            public bool _GenerateHeightHein_b__0(NodeTree x)
            {
                return x == this.nextNodeTree;
            }
        }

        public sealed partial class __c__DisplayClass2_0
        {
            public NodeTree nextNodeTree; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass2_0() : base()
            {
            }
            // RVA: 0x430CD0 VA: 0x180430CD0
            public bool _GenerateHeightMe_b__0(NodeTree x)
            {
                return x == this.nextNodeTree;
            }
        }
    }
}
