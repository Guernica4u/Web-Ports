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
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.HasPlayerInventory())
            {
                PlayerInventory playerInventory1 = MapController.GetPlayerInventory(null);
                if (playerInventory1 != null)
                {
                    object obj14;
                    if (playerInventory1.itemInventory == null)
                    {
                        obj14 = playerInventory1.itemInventory;
                    }
                    else
                    {
                        ItemBase itemBase1 = playerInventory1.itemInventory.GetItem(EItem.Beacon);
                        if (itemBase1 != null)
                        {
                            object obj22;
                            Type type1 = itemBase1.GetType();
                            if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(ItemBeacon)))))))
                            {
                                obj22 = global::WebPort.Raw.Depth(typeof(ItemBeacon));
                                if (mapData != null)
                                {
                                    RandomMapObject[] randomMapObjectArray1 = mapData.randomObjectsOverride;
                                    if (randomMapObjectArray1 != null)
                                    {
                                        int num5 = mapData.randomObjectsOverride.Length;
                                        RandomMapObject[] randomMapObjectArray2 = unchecked((long)(uint)(num5)) != 0 ? randomMapObjectArray1 : this.randomObjects;
                                        this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                        this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                        if (randomMapObjectArray2 != null)
                                        {
                                            int num6 = 0;
                                            RandomMapObject[] randomMapObjectArray3 = randomMapObjectArray2;
                                            float real3 = mapData.numShrinesPotsAndOtherMultiplier;
                                            while (true)
                                            {
                                                if (num6 >= randomMapObjectArray3.Length)
                                                {
                                                    return;
                                                }
                                                if (unchecked((uint)(num6)) >= unchecked((uint)(randomMapObjectArray3.Length)))
                                                {
                                                    break;
                                                }
                                                RandomMapObject randomMapObject1 = randomMapObjectArray3[unchecked((long)(int)(num6))];
                                                this.RandomObjectSpawner(randomMapObject1, real3);
                                                num6 += 1;
                                            }
                                            throw new IndexOutOfRangeException();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                int num7 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemBeacon))));
                                System.Type num8 = global::WebPort.Raw.HierAt((System.Type)(object)(type1), typeof(ItemBeacon));
                                if (num8 != typeof(ItemBeacon))
                                {
                                    obj22 = itemBase1.GetType();
                                    if (mapData != null)
                                    {
                                        RandomMapObject[] randomMapObjectArray4 = mapData.randomObjectsOverride;
                                        if (randomMapObjectArray4 != null)
                                        {
                                            int num9 = mapData.randomObjectsOverride.Length;
                                            RandomMapObject[] randomMapObjectArray5 = unchecked((long)(uint)(num9)) != 0 ? randomMapObjectArray4 : this.randomObjects;
                                            this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                            this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                            if (randomMapObjectArray5 != null)
                                            {
                                                int num10 = 0;
                                                RandomMapObject[] randomMapObjectArray6 = randomMapObjectArray5;
                                                float real4 = mapData.numShrinesPotsAndOtherMultiplier;
                                                while (true)
                                                {
                                                    if (num10 >= randomMapObjectArray6.Length)
                                                    {
                                                        return;
                                                    }
                                                    if (unchecked((uint)(num10)) >= unchecked((uint)(randomMapObjectArray6.Length)))
                                                    {
                                                        break;
                                                    }
                                                    RandomMapObject randomMapObject2 = randomMapObjectArray6[unchecked((long)(int)(num10))];
                                                    this.RandomObjectSpawner(randomMapObject2, real4);
                                                    num10 += 1;
                                                }
                                                throw new IndexOutOfRangeException();
                                            }
                                        }
                                    }
                                }
                                else if (this.chargeShrineSpawns == null)
                                {
                                    RandomMapObject randomMapObject3 = this.chargeShrineSpawns;
                                    obj14 = itemBase1.GetType();
                                }
                                else
                                {
                                    int num11 = this.chargeShrineSpawns.amount;
                                    RandomMapObject randomMapObject4 = this.chargeShrineSpawns;
                                    int num12 = (int)((object)(itemBase1) is global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBeacon __b9342 ? __b9342.GetExtraShrines() : ((global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemPumpkin)(object)(itemBase1)).GetExtraPotsSmall());
                                    randomMapObject4.amount = num12 + num11;
                                    if (mapData != null)
                                    {
                                        RandomMapObject[] randomMapObjectArray7 = mapData.randomObjectsOverride;
                                        if (randomMapObjectArray7 != null)
                                        {
                                            int num13 = mapData.randomObjectsOverride.Length;
                                            RandomMapObject[] randomMapObjectArray8 = unchecked((long)(uint)(num13)) != 0 ? randomMapObjectArray7 : this.randomObjects;
                                            this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                            this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                            if (randomMapObjectArray8 != null)
                                            {
                                                int num14 = 0;
                                                RandomMapObject[] randomMapObjectArray9 = randomMapObjectArray8;
                                                float real5 = mapData.numShrinesPotsAndOtherMultiplier;
                                                while (true)
                                                {
                                                    if (num14 >= randomMapObjectArray9.Length)
                                                    {
                                                        return;
                                                    }
                                                    if (unchecked((uint)(num14)) >= unchecked((uint)(randomMapObjectArray9.Length)))
                                                    {
                                                        break;
                                                    }
                                                    RandomMapObject randomMapObject5 = randomMapObjectArray9[unchecked((long)(int)(num14))];
                                                    this.RandomObjectSpawner(randomMapObject5, real5);
                                                    num14 += 1;
                                                }
                                                throw new IndexOutOfRangeException();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (mapData == null)
                        {
                        }
                        else
                        {
                            RandomMapObject[] randomMapObjectArray10 = mapData.randomObjectsOverride;
                            if (randomMapObjectArray10 != null)
                            {
                                int num3 = mapData.randomObjectsOverride.Length;
                                RandomMapObject[] randomMapObjectArray11 = unchecked((long)(uint)(num3)) != 0 ? randomMapObjectArray10 : this.randomObjects;
                                this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                                if (randomMapObjectArray11 != null)
                                {
                                    int num4 = 0;
                                    RandomMapObject[] randomMapObjectArray12 = randomMapObjectArray11;
                                    float real2 = mapData.numShrinesPotsAndOtherMultiplier;
                                    while (true)
                                    {
                                        if (num4 >= randomMapObjectArray12.Length)
                                        {
                                            return;
                                        }
                                        if (unchecked((uint)(num4)) >= unchecked((uint)(randomMapObjectArray12.Length)))
                                        {
                                            break;
                                        }
                                        RandomMapObject randomMapObject6 = randomMapObjectArray12[unchecked((long)(int)(num4))];
                                        this.RandomObjectSpawner(randomMapObject6, real2);
                                        num4 += 1;
                                    }
                                    throw new IndexOutOfRangeException();
                                }
                            }
                        }
                    }
                }
            }
            else if (mapData == null)
            {
            }
            else
            {
                RandomMapObject[] randomMapObjectArray13 = mapData.randomObjectsOverride;
                if (randomMapObjectArray13 != null)
                {
                    int num1 = mapData.randomObjectsOverride.Length;
                    RandomMapObject[] randomMapObjectArray14 = unchecked((long)(uint)(num1)) != 0 ? randomMapObjectArray13 : this.randomObjects;
                    this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                    this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
                    if (randomMapObjectArray14 != null)
                    {
                        int num2 = 0;
                        RandomMapObject[] randomMapObjectArray15 = randomMapObjectArray14;
                        float real1 = mapData.numShrinesPotsAndOtherMultiplier;
                        while (true)
                        {
                            if (num2 >= randomMapObjectArray15.Length)
                            {
                                return;
                            }
                            if (unchecked((uint)(num2)) >= unchecked((uint)(randomMapObjectArray15.Length)))
                            {
                                break;
                            }
                            RandomMapObject randomMapObject7 = randomMapObjectArray15[unchecked((long)(int)(num2))];
                            this.RandomObjectSpawner(randomMapObject7, real1);
                            num2 += 1;
                        }
                        throw new IndexOutOfRangeException();
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x49C1D0 VA: 0x18049C1D0
    public void Generate(RandomMapObject[] objects, float amountMultiplier)
    {
        if (objects == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        while (true)
        {
            if (num1 >= objects.Length)
            {
                return;
            }
            if (unchecked((uint)(num1)) >= unchecked((uint)(objects.Length)))
            {
                break;
            }
            RandomMapObject randomMapObject1 = objects[unchecked((long)(int)(num1))];
            this.RandomObjectSpawner(randomMapObject1, amountMultiplier);
            num1 += 1;
        }
        throw new IndexOutOfRangeException();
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
