using System.Collections;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4738

using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SpawnInteractables : MonoBehaviour
{
    public GameObject chest; // 0x20
    public GameObject chestFree; // 0x28
    [global::System.NonSerialized] public float chestDensity; // 0x30
    [global::System.NonSerialized] public float shrineDensity; // 0x34
    [global::System.NonSerialized] public float chanceForFreeChest; // 0x38
    public const int numChestsPerStage = 46;
    public const int numShrines = 14;
    [global::System.NonSerialized] public int numRails; // 0x3c
    public GameObject[] rails; // 0x40
    [global::System.NonSerialized] public Vector3 worldArea; // 0x48
    [global::System.NonSerialized] public Vector3 worldCenter; // 0x54
    [global::System.NonSerialized] public float areaMagnitude; // 0x60
    // RVA: 0x49CF30 VA: 0x18049CF30
    public void SetArea(Vector3 worldArea, Vector3 worldCenter, float mag)
    {
        float real1 = worldArea.x;
        float real2 = worldArea.y;
        this.worldArea.x = real1;
        this.worldArea.y = real2;
        float real3 = worldArea.z;
        this.worldArea.z = real3;
        float real4 = worldCenter.x;
        float real5 = worldCenter.y;
        this.worldCenter.x = real4;
        this.worldCenter.y = real5;
        float real6 = worldCenter.z;
        this.worldCenter.z = real6;
        this.areaMagnitude = mag;
    }
    // RVA: 0x49E140 VA: 0x18049E140
    public void SpawnShit()
    {
        this.SpawnRails();
        this.SpawnChests();
        this.SpawnShrines();
        this.SpawnOther(); return;
    }
    // RVA: 0x49CF60 VA: 0x18049CF60
    public void SpawnChests()
    {
        if (ChallengesTracker.HasChallengeModifier("no_items")) return;
        int chests = ChallengesTracker.HasChallengeModifier("turbo") ? 92 : Mathf.RoundToInt(PlayerStats.GetStat(EStat.ChestIncreaseMultiplier) * 46f);
        int n = (int)(chests * MapController.__field_currentMap.numChestsMultiplier);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            GameObject prefab = this.chanceForFreeChest > MyRandom.random.NextDouble() ? this.chestFree : this.chest;
            Instantiate(prefab, p, this.chest.transform.rotation).transform.rotation = Quaternion.LookRotation(normal);
        }
    }
    // RVA: 0x49E180 VA: 0x18049E180
    public void SpawnShrines()
    {
        List<GameObject> shrines = new List<GameObject>();
        foreach (GameObject s in MapController.__field_currentMap.shrines)
            if (MyStats.GetStat(EMyStat.runs.ToString()) > 2f || !s.GetComponentInChildren<InteractableShrineCursed>()) shrines.Add(s);
        int n = (int)(MapController.__field_currentMap.numShrinesMultiplier * 14f);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, true, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            Transform t = Instantiate(shrines[MyRandom.random.Next(0, shrines.Count)], p, this.chest.transform.rotation).transform;
            t.rotation = Quaternion.LookRotation(normal);
            t.Rotate(t.forward, UnityEngine.Random.Range(0f, 360f), Space.World);
        }
    }
    // RVA: 0x49D4F0 VA: 0x18049D4F0
    public void SpawnOther()
    {
        if (MyAchievements.IsAchievementDone("a_bananarang")) return;
        Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out _, 100, false, false, false, 44f, 0f);
        GameObject banana = EffectManager.Instance.bananaQuest;
        Instantiate(banana, p + Vector3.up * 2f, banana.transform.rotation);
    }
    // RVA: 0x49D840 VA: 0x18049D840
    public void SpawnRails()
    {
        List<GameObject> spawned = new List<GameObject>();
        for (int i = 0; i < this.numRails * 5; i++)   // five tries for each rail; the original keeps every one that fits
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 1f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            GameObject prefab = this.rails[MyRandom.random.Next(0, this.rails.Length)];
            GameObject go = Instantiate(prefab, p, prefab.transform.rotation);
            go.SetActive(true);
            Vector3 side = Vector3.Dot(Vector3.right, normal) > 0.99f ? Vector3.forward : Vector3.right;
            Vector3 tangent = Vector3.Cross(normal, side).normalized;
            go.transform.rotation = Quaternion.LookRotation(Vector3.Cross(tangent, normal).normalized, normal);
            go.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.Self);
            if (!go.GetComponentInChildren<Rail>().IsValidPosition()) Destroy(go);
            else if (go.isStatic) spawned.Add(go);
        }
        if (spawned.Count == 0) return;
        GameObject parent = new GameObject("RandomObjectsParent0");
        foreach (GameObject g in spawned) g.transform.SetParent(parent.transform);
        StaticBatchingUtility.Combine(parent);
    }
    // RVA: 0x49E870 VA: 0x18049E870
    public SpawnInteractables() : base()
    {
        this.chestDensity = 0.00012f;
        this.shrineDensity = 4.2e-05f;
        this.chanceForFreeChest = 0.05f;
        {} return;
    }
}
