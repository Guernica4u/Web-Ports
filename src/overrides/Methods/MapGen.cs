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
    public void CryptGeneration(int seed, out Vector3 spawnPos, out Vector3 spawnDir)
    {
        this.cryptParent.SetActive(true);
        this.rsgController.Generate(seed, RsgController.EDungeonType.Normal, out float traversalTime);
        this.rsgController.__field_rsgEnd.SetTeleportTransform(__field_tileSpawnPosition, __field_tileSpawnDir, -__field_tileSpawnDir);
        this.gameManager.StartDungeon(traversalTime);
        List<GameObject> flat = this.proceduralTileGeneration.flatTiles;
        Transform last = flat[flat.Count - 1].transform;
        Vector3 away = VectorExtensions.XZVector(-last.GetComponent<ProceduralTile>().__field_parentDir);
        this.rsgController.roomBoss.interactableGhostBossLeave.SetTeleportTransform(away * 15f + last.position, away);
        Instantiate(this.cryptExitOutside, __field_tileSpawnPosition, Quaternion.LookRotation(__field_tileSpawnDir)).SetActive(true);
        Transform spawn = this.rsgController.__field_rsgStart.spawnTransform;
        spawnPos = spawn.position;
        spawnDir = spawn.forward;
    }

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
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.GenerateMapImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
    }
}

public partial class MapGenerationFinalBoss
{
    public sealed partial class _GenerateMap_d__15
    {
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) return false;
            this.__1__state = -1;
            MapGenerationFinalBoss m = this.__4__this;
            UnityEngine.Random.Range(0, int.MaxValue);
            m.gameManager.CreateInstances();
            StageData stage = MapController.__field_currentStage;
            MapData map = MapController.__field_currentMap;
            Vector3 size = Vector3.one * 300f, center = Vector3.zero;
            m.spawnPosition = m.spawnTransform.position;
            m.spawnDirection = m.spawnTransform.forward;
            m.worldMeshRenderer.material = map.finalStageMaterial;
            foreach (MeshRenderer r in m.renderersForMaterial) r.material = map.finalStageMaterial;
            if (stage.grassMaterial != null && stage.grassPerChunk > 0)
            {
                m.grassRenderer.Set(stage.grassMaterial, stage.grassPerChunk);
                m.grassRenderer.gameObject.SetActive(true);
            }
            m.colliderBox.transform.position = center + Vector3.down * (size.y * 0.5f) + Vector3.down * 5f;
            m.colliderBox.transform.localScale = new Vector3(size.x, size.y + 200f, size.z);
            MapInfo.mapBoundsLower = center - size * 0.5f;
            MapInfo.mapBoundsUpper = center + size * 0.5f;
            stage.ApplyFogAndSky(m.sunLight);
            stage.SpawnParticles();
            RenderSettings.fogDensity = 0.005f;
            m.minimapMesh.Set(m.worldMeshFilter.sharedMesh, stage.fogColor);
            return false;
        }
    }
}

public partial class ProceduralTileGeneration
{
    static readonly Vector2Int Right = new Vector2Int(1, 0), Left = new Vector2Int(-1, 0), Up = new Vector2Int(0, 1), Down = new Vector2Int(0, -1);

    public Vector3 Generate(out Vector3 firstTileDirection, StageData stageData, MapParameters mapParameters, bool useDebugSeed = false)
    {
        this.currentStage = stageData;
        this.currentMapParameters = mapParameters;
        this.ClearTiles();
        int size = mapParameters.size;
        this.proceduralTiles = new ProceduralTile[size][];
        this.tiles = new List<GameObject>();
        this.flatTiles = new List<GameObject>();
        for (int i = 0; i < size; i++) this.proceduralTiles[i] = new ProceduralTile[size];
        int seed = useDebugSeed ? this.debugSeed : UnityEngine.Random.Range(0, int.MaxValue);
        NodeTree root = Maze.Generate(size, size, seed);
        this.debugSeed = seed;
        MazeHeightGenerator.GenerateHeight(this, root, seed, mapParameters);
        Vector2Int first = root.__field_children[0].__field_position - root.__field_position;
        firstTileDirection = new Vector3(first.x, 0f, first.y);
        this.FillHoles();
        this.FillEdges();
        List<GameObject> all = this.tiles.Concat(this.fillTiles).ToList();
        if (this.collider != null) DestroyImmediate(this.collider);
        this.collider = MeshColliderCombiner.CombineMeshes(all);
        if (this.tilesParent != null) DestroyImmediate(this.tilesParent);
        this.tilesParent = new GameObject("Tiles Parent");
        foreach (GameObject g in all) g.transform.SetParent(this.tilesParent.transform);
        StaticBatchingUtility.Combine(this.tilesParent);
        return this.TilePositionToWorldPosition(root.__field_position);
    }

    public Vector3 TilePositionToWorldPosition(Vector2Int pos)
    {
        MapParameters p = this.currentMapParameters;
        int offset = p.scaledTileWidth / 2 - p.scaledTileWidth * p.size / 2;
        return new Vector3(offset + pos.x * p.scaledTileWidth, 0f, offset + pos.y * p.scaledTileWidth);
    }

    public void FillHoles()
    {
        if (this.fillTiles != null) foreach (GameObject g in this.fillTiles) DestroyImmediate(g);
        this.fillTiles = new List<GameObject>();
        for (int x = 0; x < this.currentMapParameters.size; x++)
            for (int y = 0; y < this.currentMapParameters.size; y++)
            {
                this.FillHole(new Vector2Int(x, y), new Vector2Int(x + 1, y));
                this.FillHole(new Vector2Int(x, y), new Vector2Int(x, y + 1));
            }
    }

    public void FillHole(Vector2Int pos1, Vector2Int pos2)
    {
        int max = this.currentMapParameters.size - 1;
        if (pos1.x > max || pos1.y > max || pos2.x > max || pos2.y > max) return;
        ProceduralTile tile1 = this.proceduralTiles[pos1.x][pos1.y], tile2 = this.proceduralTiles[pos2.x][pos2.y];
        Vector2Int dir = pos2 - pos1;
        TileEdge edge1 = tile1.GetEdge(dir), edge2 = tile2.GetEdge(-dir);
        int height = tile1.posY + edge1.offsetHeight;
        int diff = tile2.posY + edge2.offsetHeight - height;
        ETileEdgeType a = edge1.type, b = edge2.type;
        if (a == ETileEdgeType.Flat && b == ETileEdgeType.Flat) { this.FillFlatToFlat(diff, pos1, height, dir, false); return; }
        if (b == ETileEdgeType.Flat) { this.FillSlopeToFlat(diff, pos1, height, dir, a == ETileEdgeType.SlopeRight, false); return; }
        if (a == ETileEdgeType.Flat)
        {
            GameObject piece = diff >= 0 ? this.wallLeftDown : this.wallLeftUp;
            EFillType type = diff < -1 ? EFillType.Bottom : diff > 0 ? EFillType.Top : EFillType.Both;
            if (diff != 0) this.FillWallSlopeToFlat(diff, pos1, height, dir, false, false);
            this.InstantiateFillTile(pos1, tile2.posY, piece, -dir, dir, type, b == ETileEdgeType.SlopeRight, false);
            return;
        }
        if (a == b)
        {
            GameObject first = diff == 0 ? this.wallLeftCross : diff > 0 ? this.wallLeftUp : this.wallLeftDown;
            GameObject second = diff == 0 ? null : diff > 0 ? this.wallLeftDown : this.wallLeftUp;
            bool flip = a == ETileEdgeType.SlopeRight;
            this.InstantiateFillTile(pos1, height, first, dir, dir, diff >= 0 ? EFillType.Bottom : EFillType.Top, flip, false);
            if (second != null) this.InstantiateFillTile(pos1, height + diff, second, -dir, dir, diff >= 0 ? EFillType.Top : EFillType.Bottom, flip, false);
        }
        else
        {
            if (diff == 0) return;
            bool flip = a == ETileEdgeType.SlopeRight;
            this.InstantiateFillTile(pos1, height, diff > 0 ? this.wallLeftUp : this.wallLeftDown, dir, dir, diff > 0 ? EFillType.Bottom : EFillType.Top, flip, false);
            this.InstantiateFillTile(pos1, height + diff, diff > 0 ? this.wallLeftDown : this.wallLeftUp, -dir, dir, diff > 0 ? EFillType.Top : EFillType.Bottom, !flip, false);
        }
        if (Math.Abs(diff) > 1) this.FillWallSlopToSlop(diff, pos1, height, dir);
    }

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

    public void FillWallSlopeToFlat(int heightDifference, Vector2Int position, int height, Vector2Int globalDir, bool isFirstPieceSloped, bool useEdgeTextures = false)
    {
        bool up = heightDifference >= 0;
        int n = Math.Abs(heightDifference), h = up ? height : height - 1, sign = up ? 1 : -1;
        int start = isFirstPieceSloped && heightDifference >= 1 ? 1 : 0;
        int end = isFirstPieceSloped || up ? n : n - 1;
        Vector2Int direction = up ? globalDir : -globalDir;
        for (int i = start; i < end; i++)
        {
            EFillType type = EFillType.Nothing;
            if (isFirstPieceSloped) { if (i == end - 1) type = up ? EFillType.Top : EFillType.Bottom; }
            else if (i == start) type = up ? EFillType.Bottom : EFillType.Top;
            this.InstantiateFillTile(position, h + sign * i, this.wallFlat, direction, globalDir, type, false, useEdgeTextures);
        }
    }

    public void FillWallSlopToSlop(int heightDifference, Vector2Int position, int height, Vector2Int globalDir)
    {
        int n = heightDifference >= 0 ? heightDifference : heightDifference + 1;
        if (n > 0) n--;
        int sign = n >= 0 ? 1 : -1;
        Vector2Int direction = n >= 0 ? globalDir : -globalDir;
        for (int i = 0; i < Math.Abs(n); i++)
            this.InstantiateFillTile(position, height + sign + sign * i, this.wallFlat, direction, globalDir, EFillType.Nothing, false, false);
    }

    public GameObject InstantiateTile(Vector2Int pos, int height, GameObject tilePrefab, Vector3 direction, Vector3 parentDir)
    {
        MapParameters p = this.currentMapParameters;
        Vector3 position = this.TilePositionToWorldPosition(pos);
        position.y = height * p.scaledTileHeight;
        bool isFlat = tilePrefab == this.flatTile;
        Quaternion rotation = Quaternion.LookRotation(isFlat || direction == Vector3.zero ? Vector3.forward : direction);
        GameObject go = Instantiate(tilePrefab, position, rotation);
        ProceduralTile tile = go.GetComponent<ProceduralTile>();
        this.proceduralTiles[pos.x][pos.y] = tile;
        tile.posY = height;
        tile.__field_dir = direction;
        tile.isFlat = isFlat;
        tile.__field_parentDir = parentDir;
        tile.renderer.material = this.currentStage.GetTopMaterial();
        this.tiles.Add(go);
        go.transform.localScale = tilePrefab.transform.localScale * p.scale;
        if (isFlat) { this.flatTiles.Add(go); return go; }
        if (this.currentStage.m_stairs == null || tilePrefab == this.ceilingTile) return go;
        GameObject stairs = Instantiate(this.stairsMesh, position, rotation);
        stairs.transform.SetParent(go.transform);
        stairs.transform.localScale = Vector3.one;
        stairs.GetComponent<TileStairs>().renderer.material = this.currentStage.m_stairs;
        return go;
    }

    public GameObject InstantiateTile(Vector2Int pos, int height, int yDir, Vector2Int direction)
        => this.InstantiateTile(pos, height, yDir == 0 ? this.flatTile : this.slopeTile, new Vector3(direction.x, 0f, direction.y), Vector3.zero);

    public void InstantiateFillTile(Vector2Int pos, int height, GameObject tilePrefab, Vector2Int direction, Vector2Int globalDirection, EFillType fillType, bool flip = false, bool useEdgeTexture = false)
    {
        int scale = this.currentMapParameters.scale;
        Vector3 position = this.TilePositionToWorldPosition(pos) + new Vector3(globalDirection.x * scale, height * scale, globalDirection.y * scale);
        GameObject go = Instantiate(tilePrefab, position, Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y)));
        go.GetComponent<FillTile>().SetFillType(fillType, this.currentStage, useEdgeTexture);
        this.fillTiles.Add(go);
        Vector3 s = tilePrefab.transform.localScale * scale;
        if (flip) s.x = -s.x;
        go.transform.localScale = s;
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

    public void FillEdgesIsland()
    {
        int bottom = this.proceduralTiles.Min(c => c.Min(t => t.posY)) - 1;
        this.EachEdge((p, o) => this.FillEdge(p, bottom - this.proceduralTiles[p.x][p.y].posY, true, o, false));
    }

    public void FillEdgesWalls()
    {
        int top = this.proceduralTiles.Max(c => c.Max(t => t.posY)) + 2;
        this.EachEdge((p, o) => this.FillEdge(p, top - this.proceduralTiles[p.x][p.y].posY, false, -o, true));
        for (int x = 0; x < this.currentMapParameters.size; x++)
            for (int y = 0; y < this.currentMapParameters.size; y++)
                this.InstantiateTile(new Vector2Int(x, y), top, this.ceilingTile, Vector3.zero, Vector3.zero).transform.Rotate(Vector3.forward, 180f);
    }

    public void FillEdgesTrees() => this.EachEdge((p, o) => this.FillEdge(p, 2, false, -o, true));

    public void FillEdge(Vector2Int pos1, int desiredHeightOffset, bool isFacingOut, Vector2Int dir, bool useEdgeTextures = false)
    {
        int max = this.currentMapParameters.size - 1;
        if (pos1.x > max || pos1.y > max) return;
        ProceduralTile tile = this.proceduralTiles[pos1.x][pos1.y];
        if (!isFacingOut) dir = -dir;
        TileEdge edge = tile.GetEdge(dir);
        int height = edge.offsetHeight + tile.posY;
        if (edge.type == ETileEdgeType.Flat) this.FillFlatToFlat(desiredHeightOffset, pos1, height, dir, useEdgeTextures);
        else this.FillSlopeToFlat(desiredHeightOffset, pos1, height, dir, edge.type == ETileEdgeType.SlopeRight, useEdgeTextures);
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

    public Vector3 GetWorldSize()
    {
        this.HeightRange(out int min, out int max);
        float side = this.currentMapParameters.size * this.currentMapParameters.scaledTileWidth;
        return new Vector3(side, max - min, side);
    }

    public Vector3 GetWorldCenter()
    {
        this.HeightRange(out int min, out int max);
        return new Vector3(0f, (max - min) * 0.5f + min, 0f);
    }
}

public partial class ProceduralTile
{
    public ProceduralTile() : base()
    {
        this.globalDirections = new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
    }

    // the original truncates; rounding gives the same tile edge without depending on the last bit of the rotation
    public Vector2Int GlobalToLocalDirection(Vector2Int dir)
    {
        Vector3 l = this.transform.InverseTransformDirection(new Vector3(dir.x, 0f, dir.y));
        return new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.z));
    }

    public TileEdge GetEdge(Vector2Int globalDirection)
    {
        Vector2Int local = this.GlobalToLocalDirection(globalDirection);
        foreach (TileEdge e in this.edges) if (e.direction == local) return e;
        return null;
    }

    public void SetGlobalRotation(Vector2Int direction) => this.transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));
}

public partial class MapGenerator
{
    public float[,] GeneratePerlinNoiseMap(NoiseData noiseData, int seed, bool useFalloffMap)
    {
        float[,] map = Noise.GenerateNoiseMap(mapChunkSize, mapChunkSize, seed, noiseData.noiseScale, noiseData.octaves, noiseData.persistance, noiseData.lacunarity, noiseData.blend, noiseData.blendStrength, noiseData.offset);
        if (!useFalloffMap) return map;
        if (this.falloffMap == null) this.falloffMap = FalloffGenerator.GenerateFalloffMap(mapChunkSize);
        if (this.terrainData.useFalloff)
            for (int y = 0; y < mapChunkSize; y++)
                for (int x = 0; x < mapChunkSize; x++) map[x, y] = Mathf.Clamp01(map[x, y] - this.falloffMap[x, y]);
        return map;
    }

    public float[,] GeneratePerlinNoiseMap(int seed) => this.GeneratePerlinNoiseMap(this.noiseData, seed, this.terrainData.useFalloff);
}

public static partial class Noise
{
    public static float[,] GenerateNoiseMap(int mapWidth, int mapHeight, int seed, float scale, int octaves, float persistance, float lacunarity, float blend, float blendStrength, Vector2 offset)
    {
        float[,] map = new float[mapWidth, mapHeight];
        ConsistentRandom random = new ConsistentRandom(seed);
        Vector2[] offsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
        {
            float ox = random.Next(-100000, 100000), oy = random.Next(-100000, 100000);
            offsets[i] = new Vector2(ox + offset.x, oy + offset.y);
        }
        if (scale <= 0f) scale = 0.0001f;
        float max = float.MinValue, min = float.MaxValue, halfW = mapWidth * 0.5f, halfH = mapHeight * 0.5f;
        for (int y = 0; y < mapHeight; y++)
            for (int x = 0; x < mapWidth; x++)
            {
                float amplitude = 1f, frequency = 1f, value = 0f, bx = (x - halfW) / scale, by = (y - halfH) / scale;
                for (int i = 0; i < octaves; i++)
                {
                    float sx = bx * frequency + offsets[i].x, sy = by * frequency + offsets[i].y;
                    float wx = bx * (frequency * blend) + offsets[i].x, wy = by * (frequency * blend) + offsets[i].y;
                    value += (Mathf.PerlinNoise(wx * blendStrength + sx, wy * blendStrength + sy) * 2f - 1f) * amplitude;
                    frequency *= lacunarity;
                    amplitude *= persistance;
                }
                if (value > max) max = value;
                else if (value < min) min = value;
                map[x, y] = value;
            }
        for (int y = 0; y < mapHeight; y++)
            for (int x = 0; x < mapWidth; x++) map[x, y] = Mathf.InverseLerp(min, max, map[x, y]);
        return map;
    }
}

public static partial class MeshGenerator
{
    public static MeshData GenerateTerrainMesh(float[,] heightMap, float heightMultiplier, AnimationCurve heightCurve, int levelOfDetail)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        int step = levelOfDetail == 0 ? 1 : levelOfDetail * 2, perLine = (width - 1) / step + 1, v = 0;
        float left = (width - 1) * -0.5f, top = (height - 1) * 0.5f;
        MeshData mesh = new MeshData(perLine, perLine);
        for (int y = 0; y < height; y += step)
            for (int x = 0; x < width; x += step, v++)
            {
                mesh.vertices[v] = new Vector3(x + left, heightCurve.Evaluate(heightMap[x, y]) * heightMultiplier, top - y);
                mesh.uvs[v] = new Vector2(x / (float)width, y / (float)height);
                if (x >= width - 1 || y >= height - 1) continue;
                mesh.AddTriangle(v, v + perLine + 1, v + perLine);
                mesh.AddTriangle(v + perLine + 1, v, v + 1);
            }
        return mesh;
    }
}

public partial class TextureData
{
    public void ApplyToMaterial(Material material)
    {
        material.SetInt("layerCount", this.layers.Length);
        material.SetColorArray("baseColours", this.layers.Select(x => x.tint).ToArray());
        material.SetFloatArray("baseStartHeights", this.layers.Select(x => x.startHeight).ToArray());
        material.SetFloatArray("baseBlends", this.layers.Select(x => x.blendStrength).ToArray());
        material.SetFloatArray("baseColourStrength", this.layers.Select(x => x.tintStrength).ToArray());
        material.SetFloatArray("baseTextureScales", this.layers.Select(x => x.textureScale).ToArray());
        Texture2DArray array = new Texture2DArray(512, 512, this.layers.Length, TextureFormat.RGB565, true);
        for (int i = 0; i < this.layers.Length; i++) if (this.layers[i].texture) array.SetPixels(this.layers[i].texture.GetPixels(), i);
        array.Apply();
        material.SetTexture("baseTextures", array);
    }
}

public static partial class TextureGenerator
{
    public static Texture2D TextureFromHeightMap(float[,] heightMap)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        Color[] colors = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) colors[y * width + x] = Color.Lerp(Color.black, Color.white, heightMap[x, y]);
        return textureFromColorMap(colors, width, height);
    }
}
