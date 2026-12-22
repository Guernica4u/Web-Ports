using System.Collections;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4737

using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RandomObjectPlacer : MonoBehaviour
{
    public Vector3 center; // 0x20
    public Vector3 size; // 0x2c
    [global::System.NonSerialized] public int numChargeShrines; // 0x38
    public RandomMapObject[] randomObjects; // 0x40
    public RandomMapObject chargeShrineSpawns; // 0x48
    public RandomMapObject greedShrineSpawns; // 0x50
    [global::System.NonSerialized] public int index; // 0x58
    // RVA: 0x49C020 VA: 0x18049C020
    public void GenerateInteractables(MapData mapData)
    {
        if (MapController.HasPlayerInventory()
            && MapController.GetPlayerInventory(null).itemInventory.GetItem(Assets.Scripts.Inventory__Items__Pickups.Items.EItem.Beacon)
                is Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBeacon beacon)
            this.chargeShrineSpawns.amount += beacon.GetExtraShrines();

        RandomMapObject[] objects = mapData.randomObjectsOverride.Length != 0 ? mapData.randomObjectsOverride : this.randomObjects;
        this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
        this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
        foreach (RandomMapObject randomMapObject in objects)
            this.RandomObjectSpawner(randomMapObject, mapData.numShrinesPotsAndOtherMultiplier);
    }
    // RVA: 0x49C1D0 VA: 0x18049C1D0
    public void Generate(RandomMapObject[] objects, float amountMultiplier)
    {
        foreach (RandomMapObject randomMapObject in objects)
            this.RandomObjectSpawner(randomMapObject, amountMultiplier);
    }
    // RVA: 0x49C2A0 VA: 0x18049C2A0
    public void RandomObjectSpawner(RandomMapObject randomObject, float amountMultiplier = 1.0f)
    {
        string first = randomObject.prefabs[0].name;
        if (SaveManager.__field_Instance.config.cfGameSettings.enable_silver_pots == 0 && (first == "PotSmallSilver" || first == "PotBigSilver")) return;
        int extra = 0;
        if ((first == "PotSmall" || first == "PotBig") && MapController.HasPlayerInventory()
            && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin pumpkin)
            extra = first == "PotSmall" ? pumpkin.GetExtraPotsSmall() : pumpkin.GetExtraPotsBig();
        int count = Mathf.RoundToInt(randomObject.GetAmount() * amountMultiplier) + extra;
        Vector3 turn = randomObject.randomRotationVector;
        List<GameObject> spawned = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            float scale = UnityEngine.Random.Range(randomObject.scaleMin, randomObject.scaleMax);
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.center + Vector3.up * 999f, this.size, randomObject.checkRadius * scale, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, randomObject.maxSlopeAngle, 0f);
            GameObject prefab = randomObject.prefabs[UnityEngine.Random.Range(0, randomObject.prefabs.Length)];
            GameObject go = Instantiate(prefab, p + Vector3.up * (randomObject.upOffset * scale), prefab.transform.rotation);
            if (randomObject.alignWithNormal)
            {
                if (normal != Vector3.zero) go.transform.rotation = Quaternion.LookRotation(normal);
                go.transform.Rotate(new Vector3(UnityEngine.Random.Range(0f, 360f) * turn.x, UnityEngine.Random.Range(-180f * turn.y, 180f * turn.y), UnityEngine.Random.Range(0f, 360f) * turn.z), Space.Self);
            }
            else
            {
                Vector3 e = go.transform.eulerAngles;
                go.transform.rotation = Quaternion.Euler(e.x + UnityEngine.Random.Range(0f, 360f) * turn.x, e.y + UnityEngine.Random.Range(0f, 360f) * turn.y, e.z + UnityEngine.Random.Range(0f, 360f) * turn.z);
            }
            go.transform.localScale *= scale;
            if (go.isStatic) spawned.Add(go);
        }
        this.index++;
        if (spawned.Count == 0) return;
        GameObject parent = new GameObject("RandomObjectsParent" + this.index);
        foreach (GameObject g in spawned) g.transform.SetParent(parent.transform);
        StaticBatchingUtility.Combine(parent);
    }
    // RVA: 0x49C240 VA: 0x18049C240
    public void OnDrawGizmosSelected()
    {
        unsafe
        {
            Color color1 = Color.red;
            Gizmos.color = color1;
            var obj2 = this.size.x;
            float real1 = this.size.z;
            color1.r = this.center.x;
            float real2 = this.center.z;
            float real3 = this.size.x;
            float real4 = this.size.y;
            float real5 = this.center.x;
            float real6 = this.center.y;
            float real7 = this.center.x;
            float real8 = this.center.y;
            float real9 = this.size.x;
            float real10 = this.size.y;
            Gizmos.DrawWireCube(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
            return;
        }
    }
    // RVA: 0x49CF20 VA: 0x18049CF20
    public RandomObjectPlacer() : base()
    {
        this.numChargeShrines = 15;
        {} return;
    }
}
