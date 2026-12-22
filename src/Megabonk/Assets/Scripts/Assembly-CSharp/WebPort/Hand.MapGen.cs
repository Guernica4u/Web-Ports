using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts._Data.MapsAndStages;

// Map generation, hand-ported from the recovered bodies and the machine code (constants read from the disassembly).
public partial class MapGenerationController
{

    private IEnumerator GenerateMapImpl()
    {
        A_PreGeneration?.Invoke();
        isGenerating = true;
        mapSeed = UnityEngine.Random.Range(0, int.MaxValue);
        Mesh worldMesh = null;
        this.gameManager.CreateInstances();
        StageData stage = MapController.__field_currentStage;
        MapData map = MapController.__field_currentMap;
        Vector3 worldSize = Vector3.zero, worldCenter = Vector3.zero, spawnPosition = Vector3.zero, spawnDirection = Vector3.zero;
        this.cryptParent.SetActive(false);

        if (map.mapType == EMapType.Tiles)
        {
            spawnPosition = this.proceduralTileGeneration.Generate(out spawnDirection, stage, stage.mapParameters, false);
            __field_tileSpawnPosition = spawnPosition;
            __field_tileSpawnDir = spawnDirection;
            worldSize = this.proceduralTileGeneration.GetWorldSize();
            worldCenter = this.proceduralTileGeneration.GetWorldCenter();
            this.RandomTileObjects.Generate(this.proceduralTileGeneration.flatTiles, stage);
            worldMesh = this.proceduralTileGeneration.collider.GetComponent<MeshFilter>().sharedMesh;
            if (map.eMap == EMap.Graveyard) this.CryptGeneration(mapSeed, out spawnPosition, out spawnDirection);
            Instantiate(this.spawnPortal, spawnPosition, Quaternion.LookRotation(-spawnDirection)).GetComponent<SpawnPlayerPortal>().StartPortal();
            if (stage.mapEdgeFillType == MapEdgeFillType.None) this.mapEdges.Set(worldCenter, worldSize, stage);
        }
        else if (map.mapType == EMapType.ProceduralMesh)
        {
            this.water.gameObject.SetActive(true);
            this.water.Set(map, stage);
            if (!stage.proceduralTerrainData.useFalloff)
            {
                this.proceduralMapWorldEdges.SetActive(true);
                this.proceduralMapWorldEdges.transform.localScale *= stage.proceduralMapScale;
                yield return null;
            }
            this.proceduralMapMeshGenerator.gameObject.SetActive(true);
            this.proceduralMapMeshGenerator.GenerateMap(map, stage, mapSeed);
            spawnDirection = Vector3.forward * 20f;
            MapDisplay display = this.proceduralMapMeshGenerator.__field_display;
            worldMesh = display.meshFilter.sharedMesh;
            worldSize = display.meshCollider.bounds.size;
            worldCenter = new Vector3(0f, worldSize.y * 0.5f, 0f);
            this.minimapMesh.transform.localScale = display.meshRenderer.transform.localScale;
            this.proceduralMeshRenderer.material = stage.triplanarMaterial;
        }
        yield return null;

        Vector3 area = new Vector3(worldSize.x, 1f, worldSize.z);
        Vector3 areaCenter = worldCenter + Vector3.up * (worldSize.y * 0.5f + 50f);
        this.randomObjectPlacer.size = area;
        this.randomObjectPlacer.center = areaCenter;
        foreach (RandomMapObject o in stage.randomMapObjects) this.randomObjectPlacer.RandomObjectSpawner(o, 1f);
        yield return null;

        RandomObjectPlacer placer = this.randomObjectPlacer;
        if (MapController.HasPlayerInventory() && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Beacon) is ItemBeacon beacon)
            placer.chargeShrineSpawns.amount += beacon.GetExtraShrines();
        RandomMapObject[] objects = map.randomObjectsOverride.Length != 0 ? map.randomObjectsOverride : placer.randomObjects;
        float multiplier = map.numShrinesPotsAndOtherMultiplier;
        placer.RandomObjectSpawner(placer.chargeShrineSpawns, multiplier);
        placer.RandomObjectSpawner(placer.greedShrineSpawns, multiplier);
        foreach (RandomMapObject o in objects) placer.RandomObjectSpawner(o, multiplier);
        yield return null;

        if (map.mapType == EMapType.ProceduralMesh)
        {
            PlayerCamera camera = FindAnyObjectByType<PlayerCamera>(FindObjectsInactive.Include);
            bool free = false;
            for (int tries = 0; tries < 50 && !free; tries++)
            {
                spawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter + Vector3.up * 999f, worldSize, 5f, GameManager.Instance.whatIsGround, out _, 9999, true, false, false, 10f, 0f) + Vector3.up * 2f;
                spawnDirection = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;
                for (int i = 0; i < 6; i++)
                {
                    Vector3 dir = Quaternion.AngleAxis(i * 60f, Vector3.up) * spawnDirection;
                    Vector3 from = spawnPosition + Vector3.up * 3.5f + dir * 3f;
                    Vector3 to = from + camera.GetPortalOffsetPosition(-dir);
                    if (Physics.SphereCast(from, 0.25f, -dir, out _, Vector3.Distance(from, to), GameManager.Instance.whatIsGroundAndObjects)) continue;
                    spawnDirection = dir;   // the original also goes on turning from the direction it just found
                    free = true;
                }
            }
            GameObject platform = Instantiate(this.spawnPlatform, spawnPosition, this.spawnPlatform.transform.rotation);
            Instantiate(this.spawnPortal, spawnPosition + spawnDirection * 3f, Quaternion.LookRotation(-spawnDirection)).GetComponent<SpawnPlayerPortal>().StartPortal();
            platform.GetComponent<MeshRenderer>().material = stage.triplanarMaterial;
            Vector3 bossPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter + Vector3.up * 999f, worldSize, 5f, GameManager.Instance.whatIsGround, out _, 9999, true, false, false, 10f, 0f);
            GameObject boss = MapController.IsLastStage() ? this.bossPortalFinal : this.bossPortal;
            Instantiate(boss, bossPosition, boss.transform.rotation);
        }

        SpawnInteractables spawner = this.interactablesSpawner;
        spawner.SetArea(area, areaCenter, area.x * area.z);
        spawner.SpawnRails();
        spawner.SpawnChests();
        spawner.SpawnShrines();
        spawner.SpawnOther();
        if (stage.grassMaterial != null && stage.grassPerChunk > 0)
        {
            this.grassRenderer.Set(stage.grassMaterial, stage.grassPerChunk);
            this.grassRenderer.gameObject.SetActive(true);
        }
        this.colliderBox.transform.position = worldCenter + Vector3.down * (worldSize.y * 0.5f) + Vector3.down * 20f;
        float grow = map.mapType == EMapType.Tiles ? 1.55f : map.mapType == EMapType.ProceduralMesh ? 1.2f : 1f;
        this.colliderBox.transform.localScale = new Vector3(worldSize.x, worldSize.y + 200f, worldSize.z) * grow;
        MapInfo.mapBoundsLower = worldCenter - worldSize * 0.5f;
        MapInfo.mapBoundsUpper = worldCenter + worldSize * 0.5f;
        MapInfo.mapCenter = worldCenter;
        MapInfo.mapSize = worldSize;
        stage.ApplyFogAndSky(this.sunLight);
        stage.SpawnParticles();
        this.minimapMesh.Set(worldMesh, stage.fogColor);
        isGenerating = false;
        A_GenerationComplete?.Invoke();
    }

    public sealed partial class _GenerateMap_d__39
    {
        private IEnumerator body;
    }
}

public partial class MapGenerationFinalBoss
{
    public sealed partial class _GenerateMap_d__15
    {
    }
}

public partial class ProceduralTileGeneration
{
    static readonly Vector2Int Right = new Vector2Int(1, 0), Left = new Vector2Int(-1, 0), Up = new Vector2Int(0, 1), Down = new Vector2Int(0, -1);

    // inlined twice in the original: a wall between two flat edges
    void FillFlatToFlat(int diff, Vector2Int position, int height, Vector2Int globalDir, bool useEdgeTextures)
    {
        int n = Math.Abs(diff), sign = diff >= 0 ? 1 : -1, start = diff >= 0 ? height : height - 1;
        Vector2Int direction = diff >= 0 ? globalDir : -globalDir;
        for (int i = 0; i < n; i++)
        {
            EFillType type = i == 0 ? (n <= 1 ? EFillType.Both : diff > 0 ? EFillType.Bottom : EFillType.Top)
                : i == n - 1 ? (diff > 0 ? EFillType.Top : EFillType.Bottom) : EFillType.Nothing;
            this.InstantiateFillTile(position, start + sign * i, this.wallFlat, direction, globalDir, type, false, useEdgeTextures);
        }
    }

    // likewise inlined: a slope on this side, flat ground on the other
    void FillSlopeToFlat(int diff, Vector2Int position, int height, Vector2Int globalDir, bool flip, bool useEdgeTextures)
    {
        if (diff != 0) this.FillWallSlopeToFlat(diff, position, height, globalDir, true, useEdgeTextures);
        EFillType type = diff < 0 ? EFillType.Top : diff > 1 ? EFillType.Bottom : EFillType.Both;
        this.InstantiateFillTile(position, height, diff > 0 ? this.wallLeftUp : this.wallLeftDown, globalDir, globalDir, type, flip, useEdgeTextures);
    }

    // the four sides of the map, in the original order: y = 0, x = size - 1, y = size - 1, x = 0
    void EachEdge(Action<Vector2Int, Vector2Int> outward)
    {
        int size = this.currentMapParameters.size;
        for (int i = 0; i < size; i++) outward(new Vector2Int(i, 0), Down);
        for (int i = 0; i < size; i++) outward(new Vector2Int(size - 1, i), Right);
        for (int i = 0; i < size; i++) outward(new Vector2Int(i, size - 1), Up);
        for (int i = 0; i < size; i++) outward(new Vector2Int(0, i), Left);
    }

    void HeightRange(out int min, out int max)
    {
        min = int.MaxValue; max = int.MinValue;
        foreach (GameObject t in this.tiles)
        {
            float y = t.transform.position.y;
            if (min > y) min = (int)y;
            if (y > max) max = (int)y;
        }
    }
}

public partial class ProceduralTile
{
}

public partial class MapGenerator
{
}

public static partial class Noise
{
}

public static partial class MeshGenerator
{
}

public partial class TextureData
{
}

public static partial class TextureGenerator
{
}
