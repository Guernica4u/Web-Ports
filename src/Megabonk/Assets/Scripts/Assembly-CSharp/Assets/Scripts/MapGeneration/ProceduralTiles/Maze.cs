using System.Collections;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5522

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public static partial class Maze
    {
        public static Dictionary<int, int> Opposite; // static @0x0
        public static ValueTuple<Vector2Int, int>[] DirectionsWithVectors; // static @0x8
        // RVA: 0x423F60 VA: 0x180423F60
        public static NodeTree Generate(int width, int height, int seed)
        {
            byte[] grid = new byte[width * height];
            System.Random random = new System.Random(seed);
            Vector2Int start = new Vector2Int(random.Next(0, width), random.Next(0, height));
            NodeTree root = new NodeTree(start, null);
            Stack<Vector2Int> positions = new Stack<Vector2Int>();
            Stack<NodeTree> nodes = new Stack<NodeTree>();
            positions.Push(start);
            nodes.Push(root);
            grid[ToIndex(start, width)] = 1;
            while (positions.Count > 0)
            {
                Vector2Int current = positions.Peek();
                NodeTree node = nodes.Peek();
                List<(Vector2Int, int)> free = new List<(Vector2Int, int)>();
                foreach ((Vector2Int offset, int direction) in DirectionsWithVectors)
                {
                    Vector2Int p = current + offset;
                    if (IsValidPosition(p, width, height) && grid[ToIndex(p, width)] == 0) free.Add((p, direction));
                }
                if (free.Count == 0) { positions.Pop(); nodes.Pop(); continue; }
                (Vector2Int next, int dir) = Shuffle(free, random)[0];
                grid[ToIndex(current, width)] |= (byte)dir;
                grid[ToIndex(next, width)] = 1;
                NodeTree child = new NodeTree(next, node);
                node.__field_children.Add(child);
                positions.Push(next);
                nodes.Push(child);
            }
            return root;
        }
        // RVA: 0x4245D0 VA: 0x1804245D0
        public static int ToIndex(Vector2Int position, int width) => position.x * width + position.y;
        // RVA: 0x4245E0 VA: 0x1804245E0
        public static Vector2Int ToPosition(int index, int width) => new Vector2Int(index / width, index % width);
        // RVA: 0x4245A0 VA: 0x1804245A0
        public static bool IsValidPosition(Vector2Int position, int width, int height)
            => position.x >= 0 && position.x < width && position.y >= 0 && position.y < height;
        public static List<T> Shuffle<T>(List<T> list, System.Random rand)
        {
            for (int i = list.Count - 1; i > 0; i--) { int j = rand.Next(i + 1); (list[i], list[j]) = (list[j], list[i]); }
            return list;
        }
        // RVA: 0x424600 VA: 0x180424600
        static Maze()
        {
            Opposite = new Dictionary<int, int> { { 1, 4 }, { 2, 8 }, { 4, 1 }, { 8, 2 } };
            DirectionsWithVectors = new[]
            {
                (new Vector2Int(-1, 0), 1), (new Vector2Int(0, 1), 2), (new Vector2Int(1, 0), 4), (new Vector2Int(0, -1), 8)
            };
        }

        public static partial class Directions
        {
            public const int TOP = 1;
            public const int RIGHT = 2;
            public const int BOTTOM = 4;
            public const int LEFT = 8;
        }
    }
}
