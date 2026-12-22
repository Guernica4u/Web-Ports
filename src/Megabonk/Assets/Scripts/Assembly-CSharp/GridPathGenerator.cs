using System.Collections;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4881

using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

public static partial class GridPathGenerator
{
    // RVA: 0x5192B0 VA: 0x1805192B0
    public static List<Vector2Int> GenerateRandomPath(int size, int pathLength)
    {
        object obj3;
        object obj4;
        List<Vector2Int> list11;
        if (size <= 1)
        {
            obj3 = "Grid size must be at least 2.";
            obj4 = null;
            list11 = null;
        }
        else if (pathLength > size * size)
        {
            obj3 = "Path length exceeds the number of available tiles in the grid.";
            obj4 = null;
            list11 = null;
        }
        else
        {
            Dictionary<Vector2Int, Nullable<Vector2Int>> dictionary21 = GridPathGenerator.GenerateRandomSpanningTree(size);
            List<Vector2Int> list12 = GridPathGenerator.ExtractRandomPathFromTree(dictionary21, pathLength);
            if (list12 != null)
            {
                list11 = list12;
            }
            else
            {
                obj3 = "Failed to extract a path of the desired length from the spanning tree.";
                obj4 = null;
                list11 = null;
            }
        }
        return list11;
    }
    // RVA: 0x519350 VA: 0x180519350
    public static Dictionary<Vector2Int, Nullable<Vector2Int>> GenerateRandomSpanningTree(int size)
    {
        HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
        Dictionary<Vector2Int, Nullable<Vector2Int>> dictionary = new Dictionary<Vector2Int, Nullable<Vector2Int>>();
        List<Vector2Int> list = new List<Vector2Int>();
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                list.Add(new Vector2Int(j, i));
            }
        }
        Vector2Int vector2Int = list[UnityEngine.Random.Range(0, list.Count)];
        hashSet.Add(vector2Int);
        dictionary[vector2Int] = null;
        while (hashSet.Count < list.Count)
        {
            Vector2Int vector2Int2;
            int num = 0;
            while (true)
            {
                vector2Int2 = list[UnityEngine.Random.Range(0, list.Count)];
                num++;
                if (num > 1000)
                {
                    MsLogger.LogError("Failed to find a starting node not in the tree.");
                    return dictionary;
                }
                if (!hashSet.Contains(vector2Int2))
                {
                    break;
                }
            }
            List<Vector2Int> list2 = new List<Vector2Int>();
            list2.Add(vector2Int2);
            HashSet<Vector2Int> hashSet2 = new HashSet<Vector2Int>();
            while (true)
            {
                hashSet2.Add(list2[list2.Count - 1]);
                while (true)
                {
                    Vector2Int vector2Int3 = list2[list2.Count - 1];
                    if (hashSet.Contains(vector2Int3))
                    {
                        break;
                    }
                    List<Vector2Int> neighbors = GridPathGenerator.GetNeighbors(vector2Int3, size);
                    if (neighbors.Count == 0)
                    {
                        break;
                    }
                    Vector2Int item = neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
                    if (!hashSet2.Contains(item))
                    {
                        list2.Add(item);
                        hashSet2.Add(item);
                        continue;
                    }
                    int num2 = list2.IndexOf(item);
                    list2.RemoveRange(num2 + 1, list2.Count - num2 - 1);
                }
                for (int k = 0; k < list2.Count - 1; k++)
                {
                    hashSet.Add(list2[k]);
                    dictionary[list2[k]] = list2[k + 1];
                }
                if (list2.Count > 0)
                {
                    hashSet.Add(list2[list2.Count - 1]);
                }
                break;
            }
        }
        return dictionary;
    }
    // RVA: 0x518F40 VA: 0x180518F40
    public static List<Vector2Int> ExtractRandomPathFromTree(Dictionary<Vector2Int, Nullable<Vector2Int>> tree, int pathLength)
    {
        List<Vector2Int> list = new List<Vector2Int>(tree.Keys);
        int num = 0;
        while (true)
        {
            Vector2Int item = list[UnityEngine.Random.Range(0, list.Count)];
            List<Vector2Int> list2 = new List<Vector2Int>();
            list2.Add(item);
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            visited.Add(item);
            while (list2.Count < pathLength)
            {
                List<Vector2Int> treeNeighbors = GridPathGenerator.GetTreeNeighbors(list2[list2.Count - 1], tree);
                treeNeighbors.RemoveAll(n => visited.Contains(n));
                if (treeNeighbors.Count == 0)
                {
                    break;
                }
                Vector2Int item2 = treeNeighbors[UnityEngine.Random.Range(0, treeNeighbors.Count)];
                list2.Add(item2);
                visited.Add(item2);
            }
            if (list2.Count == pathLength)
            {
                return list2;
            }
            num++;
            if (num >= 100)
            {
                return null;
            }
        }
    }
    // RVA: 0x519820 VA: 0x180519820
    public static List<Vector2Int> GetNeighbors(Vector2Int pos, int size)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        Vector2Int[] array = new Vector2Int[4]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };
        for (int i = 0; i < array.Length; i++)
        {
            Vector2Int vector2Int = array[i] + pos;
            if (vector2Int.x < 0 || vector2Int.x >= size)
            {
                continue;
            }
            if (vector2Int.y < 0 || vector2Int.y >= size)
            {
                continue;
            }
            list.Add(vector2Int);
        }
        return list;
    }
    // RVA: 0x5199C0 VA: 0x1805199C0
    public static List<Vector2Int> GetTreeNeighbors(Vector2Int node, Dictionary<Vector2Int, Nullable<Vector2Int>> tree)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        Vector2Int[] array = new Vector2Int[4]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };
        for (int i = 0; i < array.Length; i++)
        {
            Vector2Int key = array[i] + node;
            if (!tree.ContainsKey(key))
            {
                continue;
            }
            Nullable<Vector2Int> nullable = tree[key];
            if (nullable.HasValue && nullable.Value == node)
            {
                list.Add(key);
                continue;
            }
            Nullable<Vector2Int> nullable2 = tree[node];
            if (nullable2.HasValue && nullable2.Value == key)
            {
                list.Add(key);
            }
        }
        return list;
    }

    public sealed partial class __c__DisplayClass2_0
    {
        public HashSet<Vector2Int> visited; // 0x10
        public Predicate<Vector2Int> __9__0; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass2_0() : base()
        {
        }
        // RVA: 0x52D0D0 VA: 0x18052D0D0
        public bool _ExtractRandomPathFromTree_b__0(Vector2Int n)
        {
            if (this.visited == null)
            {
                throw new NullReferenceException();
            }
            return this.visited.Contains(n);
        }
    }
}
