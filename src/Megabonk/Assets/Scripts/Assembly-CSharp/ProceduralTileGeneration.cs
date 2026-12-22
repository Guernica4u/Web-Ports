using System.Collections;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4884

using Assets.Scripts.MapGeneration.ProceduralTiles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProceduralTileGeneration : MonoBehaviour
{
    public int debugSeed; // 0x20
    public GameObject stairsMesh; // 0x28
    public GameObject flatTile; // 0x30
    public GameObject slopeTile; // 0x38
    public GameObject ceilingTile; // 0x40
    public GameObject wallFlat; // 0x48
    public GameObject wallLeftUp; // 0x50
    public GameObject wallLeftDown; // 0x58
    public GameObject wallLeftCross; // 0x60
    public List<GameObject> tiles; // 0x68
    public List<GameObject> flatTiles; // 0x70
    public List<GameObject> fillTiles; // 0x78
    public GameObject collider; // 0x80
    [global::System.NonSerialized] public StageData currentStage; // 0x88
    [global::System.NonSerialized] public MapParameters currentMapParameters; // 0x90
    public StageData testStage; // 0x98
    public MapParameters testMapParameters; // 0xa0
    public GameObject newRoot; // 0xa8
    public GameObject tilesParent; // 0xb0
    public ProceduralTile[][] proceduralTiles; // 0xb8
    // RVA: 0x5208A0 VA: 0x1805208A0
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
    // RVA: 0x5220E0 VA: 0x1805220E0
    public Vector3 TilePositionToWorldPosition(Vector2Int pos)
    {
        MapParameters p = this.currentMapParameters;
        int offset = p.scaledTileWidth / 2 - p.scaledTileWidth * p.size / 2;
        return new Vector3(offset + pos.x * p.scaledTileWidth, 0f, offset + pos.y * p.scaledTileWidth);
    }
    // RVA: 0x520260 VA: 0x180520260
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
    // RVA: 0x51F120 VA: 0x18051F120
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
    // RVA: 0x520670 VA: 0x180520670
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
    // RVA: 0x5204A0 VA: 0x1805204A0
    public void FillWallSlopToSlop(int heightDifference, Vector2Int position, int height, Vector2Int globalDir)
    {
        int n = heightDifference >= 0 ? heightDifference : heightDifference + 1;
        if (n > 0) n--;
        int sign = n >= 0 ? 1 : -1;
        Vector2Int direction = n >= 0 ? globalDir : -globalDir;
        for (int i = 0; i < Math.Abs(n); i++)
            this.InstantiateFillTile(position, height + sign + sign * i, this.wallFlat, direction, globalDir, EFillType.Nothing, false, false);
    }
    // RVA: 0x521930 VA: 0x180521930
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
    // RVA: 0x522000 VA: 0x180522000
    public GameObject InstantiateTile(Vector2Int pos, int height, int yDir, Vector2Int direction)
        => this.InstantiateTile(pos, height, yDir == 0 ? this.flatTile : this.slopeTile, new Vector3(direction.x, 0f, direction.y), Vector3.zero);
    // RVA: 0x5215C0 VA: 0x1805215C0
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
    // RVA: 0x51F0D0 VA: 0x18051F0D0
    public void FillEdges()
    {
        if (this.currentStage == null)
        {
            throw new NullReferenceException();
        }
        MapEdgeFillType mapEdgeFillType1 = this.currentStage.mapEdgeFillType;
        if (unchecked((int)(mapEdgeFillType1)) == 0)
        {
            this.FillEdgesIsland(); return;
        }
        else
        {
            int num1 = unchecked((int)(mapEdgeFillType1)) - 1;
            if (num1 == 0)
            {
                this.FillEdgesWalls(); return;
            }
            else
            {
                if (num1 != 1)
                {
                    return;
                }
                this.FillEdgesTrees(); return;
            }
        }
    }
    // RVA: 0x51E4D0 VA: 0x18051E4D0
    public void FillEdgesIsland()
    {
        int bottom = this.proceduralTiles.Min(c => c.Min(t => t.posY)) - 1;
        this.EachEdge((p, o) => this.FillEdge(p, bottom - this.proceduralTiles[p.x][p.y].posY, true, o, false));
    }
    // RVA: 0x51EAE0 VA: 0x18051EAE0
    public void FillEdgesWalls()
    {
        int top = this.proceduralTiles.Max(c => c.Max(t => t.posY)) + 2;
        this.EachEdge((p, o) => this.FillEdge(p, top - this.proceduralTiles[p.x][p.y].posY, false, -o, true));
        for (int x = 0; x < this.currentMapParameters.size; x++)
            for (int y = 0; y < this.currentMapParameters.size; y++)
                this.InstantiateTile(new Vector2Int(x, y), top, this.ceilingTile, Vector3.zero, Vector3.zero).transform.Rotate(Vector3.forward, 180f);
    }
    // RVA: 0x51E8D0 VA: 0x18051E8D0
    public void FillEdgesTrees() => this.EachEdge((p, o) => this.FillEdge(p, 2, false, -o, true));
    // RVA: 0x51DCC0 VA: 0x18051DCC0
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
    // RVA: 0x521030 VA: 0x180521030
    public Vector3 GetMapToZeroPositionOffset()
    {
        Vector3 __ret = default;
        MapParameters mapParameters1 = this.currentMapParameters;
        if (mapParameters1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = mapParameters1.scaledTileWidth;
        int num2 = mapParameters1.size;
        __ret.y = 0.0f;
        int num3 = mapParameters1.scaledTileWidth;
        int num4 = mapParameters1.scaledTileWidth;
        int num5 = mapParameters1.size;
        __ret.x = (float)((num3 - (unchecked((int)(num3)) >> 31) >> 1) - (num1 * num2 - (unchecked((int)(num1 * num2)) >> 31) >> 1));
        int num6 = mapParameters1.scaledTileWidth;
        __ret.z = (float)((num6 - (unchecked((int)(num6)) >> 31) >> 1) - (num4 * num5 - (unchecked((int)(num4 * num5)) >> 31) >> 1));
        return __ret;
    }
    // RVA: 0x521320 VA: 0x180521320
    public Vector3 GetWorldSize()
    {
        this.HeightRange(out int min, out int max);
        float side = this.currentMapParameters.size * this.currentMapParameters.scaledTileWidth;
        return new Vector3(side, max - min, side);
    }
    // RVA: 0x5210B0 VA: 0x1805210B0
    public Vector3 GetWorldCenter()
    {
        this.HeightRange(out int min, out int max);
        return new Vector3(0f, (max - min) * 0.5f + min, 0f);
    }
    // RVA: 0x51DBA0 VA: 0x18051DBA0
    public void ClearTiles()
    {
        if (this.tiles != null)
        {
            List<GameObject>.Enumerator list11 = this.tiles.GetEnumerator();
            List<GameObject>.Enumerator list12 = list11;
            long num1 = 0;
            object obj6 = null;
            try
            {
                while (true)
                {
                    if (!(list12.MoveNext()))
                    {
                        break;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.DestroyImmediate(list12.Current);
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
            }
            list12.Dispose();
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ProceduralTileGeneration() : base()
    {
        {} return;
    }
}
