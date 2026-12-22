using System.Collections;
using System.Globalization;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4729

using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GenerateTileObjects : MonoBehaviour
{
    public GameObject tileObjectsParent; // 0x20
    public GameObject bossSpawner; // 0x28
    public GameObject bossSpawnerFinal; // 0x30
    public GameObject graveyardBossPortal; // 0x38
    public GameObject arrowPrefabTest; // 0x40
    // RVA: 0x495870 VA: 0x180495870
    public void Generate(List<GameObject> allFlatTiles, StageData stageData)
    {
        if (this.tileObjectsParent != null) DestroyImmediate(this.tileObjectsParent);
        this.tileObjectsParent = new GameObject("TileObjectsParent");
        List<GameObject> available = new List<GameObject>(allFlatTiles);
        available.RemoveAt(0);
        GameObject last = available[available.Count - 1];
        available.RemoveAt(available.Count - 1);
        this.MapSpecificTiles(available, stageData);
        if (MapController.__field_currentMap.eMap == EMap.Graveyard)
        {
            Vector3 dir = VectorExtensions.XZVector(-last.GetComponent<ProceduralTile>().__field_parentDir);
            Instantiate(this.graveyardBossPortal, last.transform.position, Quaternion.LookRotation(dir, Vector3.up));
        }
        else
        {
            GameObject boss = MapController.IsLastStage() ? this.bossSpawnerFinal : this.bossSpawner;
            Instantiate(boss, last.transform.position, boss.transform.rotation);
        }

        GameObject[] prefabs = stageData.stageTilePrefabs?.flatTilePrefabs;
        if (prefabs == null || prefabs.Length == 0) return;
        int n = (int)(available.Count * stageData.stageTilePrefabs.populateTilesRatio);
        for (int i = 0; i < n; i++)
        {
            int t = MyRandom.random.Next(0, available.Count);
            Vector3 p = available[t].transform.position;
            available.RemoveAt(t);
            GameObject prefab = prefabs[MyRandom.random.Next(0, prefabs.Length)];
            GameObject go = Instantiate(prefab, p, prefab.transform.rotation);
            go.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
            go.SetActive(true);
            go.transform.SetParent(this.tileObjectsParent.transform);
        }
        foreach (Transform t in this.tileObjectsParent.GetComponentsInChildren<Transform>())
        {
            if (t.parent == null || t.gameObject.isStatic || t.CompareTag("Ignore")) continue;
            t.SetParent(null);
        }
        StaticBatchingUtility.Combine(this.tileObjectsParent);
    }
    // RVA: 0x4962E0 VA: 0x1804962E0
    public void MapSpecificTiles(List<GameObject> available, StageData stageData)
    {
        StageTilePrefabs prefabs = stageData.stageTilePrefabs;
        if (prefabs?.mapSpecificTilesPrefabs == null || prefabs.mapSpecificTilesPrefabs.Length == 0) return;
        List<int> order = Enumerable.Range(0, available.Count).OrderBy(_ => UnityEngine.Random.value).ToList();
        List<GameObject> used = new List<GameObject>();
        for (int i = 1; i < order.Count && used.Count < prefabs.numSpecificTiles; i++)
        {
            int index = order[i];
            if (index == 0 || !available[index].GetComponent<ProceduralTile>().isFlat) continue;
            Vector3 dir = VectorExtensions.XZVector(available[index - 1].GetComponent<ProceduralTile>().__field_dir);
            Instantiate(prefabs.mapSpecificTilesPrefabs[0], available[index].transform.position, Quaternion.LookRotation(dir, Vector3.up));
            used.Add(available[index]);
        }
        foreach (GameObject g in used) available.Remove(g);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GenerateTileObjects() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static GenerateTileObjects.__c __9; // static @0x0
        public static Func<int, float> __9__6_0; // static @0x8
        // RVA: 0x4A4320 VA: 0x1804A4320
        static __c()
        {
            GenerateTileObjects.__c obj1 = new GenerateTileObjects.__c();
            GenerateTileObjects.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x4A41E0 VA: 0x1804A41E0
        public float _MapSpecificTiles_b__6_0(int _)
        {
            return UnityEngine.Random.value; /* tail */
        }
    }
}
