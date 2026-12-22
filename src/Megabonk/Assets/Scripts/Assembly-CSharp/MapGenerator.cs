using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4874

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapGenerator : MonoBehaviour
{
    public MapGenerator.DrawMode drawMode; // 0x20
    public TerrainData terrainData; // 0x28
    public NoiseData noiseData; // 0x30
    public TextureData textureData; // 0x38
    public int levelOfDetail; // 0x40
    public static int seed; // static @0x0
    public bool autoUpdate; // 0x44
    [global::System.NonSerialized] public float[,] falloffMap; // 0x48
    [global::System.NonSerialized] public MapDisplay __field_display; // 0x50
    public static int mapChunkSize; // static @0x4
    public static int worldScale; // static @0x8
    public GameObject mesh; // 0x58
    public static MapGenerator Instance; // static @0x10
    public static float[,] staticNoiseMap; // static @0x18
    public float[,] heightMap; // 0x60
    public MapDisplay display
    {
        // RVA: 0x390370 VA: 0x180390370
        get
        {
            return this.__field_display;
        }
        // RVA: 0x3A1350 VA: 0x1803A1350
        set
        {
            this.__field_display = value;
        }
    }
    // RVA: 0x5098D0 VA: 0x1805098D0
    public void Awake()
    {
        TerrainData terrainData1;
        RuntimeHelpers.RunClassConstructor(typeof(MapGenerator).TypeHandle);
        MapGenerator.Instance = this;
        if (this.terrainData == null)
        {
            terrainData1 = this.terrainData;
        }
        else
        {
            AnimationCurve animationCurve1 = this.terrainData.heightCurve;
            if (animationCurve1 == null)
            {
                terrainData1 = this.terrainData;
            }
            else
            {
                TextureData textureData1 = this.textureData;
                float real1 = this.terrainData.uniformScale;
                float real2 = this.terrainData.heightMultiplier;
                float real3 = animationCurve1.Evaluate(0f);
                if (this.terrainData == null)
                {
                    terrainData1 = this.terrainData;
                }
                else
                {
                    AnimationCurve animationCurve2 = this.terrainData.heightCurve;
                    if (animationCurve2 == null)
                    {
                        terrainData1 = this.terrainData;
                    }
                    else
                    {
                        float real4 = this.terrainData.uniformScale;
                        float real5 = this.terrainData.heightMultiplier;
                        float real6 = animationCurve2.Evaluate(1.0f);
                        if (textureData1 != null)
                        {
                            textureData1.savedMinHeight = real3 * (real2 * real1);
                            textureData1.savedMaxHeight = real6 * (real5 * real4);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50A5F0 VA: 0x18050A5F0
    public void OnValuesUpdated()
    {
        float[,] floatArray2;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (this == null)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            return;
        }
        GameObject gameObject2 = this.gameObject;
        if (gameObject2 != null)
        {
            goto L_18050a858;
        }
        L_18050a857:
        throw new NullReferenceException();
        L_18050a858:
        if (!(gameObject2.activeInHierarchy))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        if (Application.isPlaying)
        {
            return;
        }
        this.GenerateMap(105);
        float[,] floatArray1 = this.GeneratePerlinNoiseMap(0);
        MapDisplay mapDisplay1 = UnityEngine.Object.FindObjectOfType<MapDisplay>();
        if (this.drawMode == MapGenerator.DrawMode.NoiseMap)
        {
            floatArray2 = floatArray1;
        }
        else if (this.drawMode == MapGenerator.DrawMode.Mesh)
        {
            if (this.terrainData == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.levelOfDetail;
            MeshData meshData1 = MeshGenerator.GenerateTerrainMesh(floatArray1, this.terrainData.heightMultiplier, this.terrainData.heightCurve, num1);
            if (mapDisplay1 == null)
            {
                throw new NullReferenceException();
            }
            if (meshData1 == null)
            {
                throw new NullReferenceException();
            }
            MeshFilter meshFilter1 = mapDisplay1.meshFilter;
            Mesh mesh1 = meshData1.CreateMesh();
            if (meshFilter1 == null)
            {
                throw new NullReferenceException();
            }
            meshFilter1.sharedMesh = mesh1;
            if (mapDisplay1.meshFilter == null)
            {
                throw new NullReferenceException();
            }
            MeshCollider meshCollider1 = mapDisplay1.meshCollider;
            Mesh mesh2 = mapDisplay1.meshFilter.sharedMesh;
            if (meshCollider1 == null)
            {
                throw new NullReferenceException();
            }
            meshCollider1.sharedMesh = mesh2; return;
        }
        else
        {
            if (this.drawMode != MapGenerator.DrawMode.FalloffMap)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapGenerator).TypeHandle);
            float[,] floatArray3 = FalloffGenerator.GenerateFalloffMap(MapGenerator.mapChunkSize);
            floatArray2 = floatArray3;
        }
        Texture2D texture2D1 = TextureGenerator.TextureFromHeightMap(floatArray2);
        if (mapDisplay1 == null)
        {
            throw new NullReferenceException();
        }
        mapDisplay1.DrawTexture(texture2D1);
    }
    // RVA: 0x509EA0 VA: 0x180509EA0
    public void GenerateMap(MapData mapData, StageData stageData, int seed = 105)
    {
        if (this.mesh == null)
        {
            GameObject gameObject1 = this.mesh;
        }
        else
        {
            Transform transform1 = this.mesh.transform;
            if (stageData != null)
            {
                float real1 = stageData.proceduralMapScale * 4.0f;
                float real2 = stageData.proceduralMapScale * 4.0f;
                float real3 = stageData.proceduralMapScale * 8.0f;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                    TerrainData terrainData1 = stageData.proceduralTerrainData;
                    this.terrainData = terrainData1;
                    NoiseData noiseData1 = stageData.proceduralNoiseData;
                    this.noiseData = noiseData1;
                    this.GenerateMap(seed); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x509B90 VA: 0x180509B90
    public void GenerateMap(int seed = 105)
    {
        float[,] floatArray1 = this.GeneratePerlinNoiseMap(seed);
        this.heightMap = floatArray1;
        if (this.terrainData != null)
        {
            goto L_180509e9b;
        }
        var obj12 = this.terrainData;
        L_180509e9a:
        throw new NullReferenceException();
        L_180509e9b:
        AnimationCurve animationCurve1 = this.terrainData.heightCurve;
        if (animationCurve1 == null)
        {
            throw new NullReferenceException();
        }
        TextureData textureData1 = this.textureData;
        float real1 = this.terrainData.uniformScale;
        float real2 = this.terrainData.heightMultiplier;
        float real3 = animationCurve1.Evaluate(0f);
        if (this.terrainData == null)
        {
            throw new NullReferenceException();
        }
        AnimationCurve animationCurve2 = this.terrainData.heightCurve;
        if (animationCurve2 == null)
        {
            throw new NullReferenceException();
        }
        float real4 = this.terrainData.uniformScale;
        float real5 = this.terrainData.heightMultiplier;
        float real6 = animationCurve2.Evaluate(1.0f);
        if (textureData1 == null)
        {
            throw new NullReferenceException();
        }
        textureData1.savedMinHeight = real3 * (real2 * real1);
        textureData1.savedMaxHeight = real6 * (real5 * real4);
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        MapDisplay mapDisplay1 = UnityEngine.Object.FindObjectOfType<MapDisplay>();
        this.__field_display = mapDisplay1;
        if (this.drawMode != MapGenerator.DrawMode.NoiseMap)
        {
            goto L_180509e9d;
        }
        float[,] floatArray2 = this.heightMap;
        MapDisplay mapDisplay2 = this.__field_display;
        L_180509dd8:
        Texture2D texture2D1 = TextureGenerator.TextureFromHeightMap(floatArray2);
        Texture2D texture2D2 = texture2D1;
        MapDisplay mapDisplay3 = mapDisplay2;
        L_180509ddf:
        if (mapDisplay3 == null)
        {
            throw new NullReferenceException();
        }
        mapDisplay3.DrawTexture(texture2D2);
        goto L_180509e9e;
        L_180509e9d:
        if (this.drawMode == MapGenerator.DrawMode.Mesh)
        {
            if (this.terrainData == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.levelOfDetail;
            MapDisplay mapDisplay4 = this.__field_display;
            MeshData meshData1 = MeshGenerator.GenerateTerrainMesh(this.heightMap, this.terrainData.heightMultiplier, this.terrainData.heightCurve, num1);
            if (mapDisplay4 == null)
            {
                throw new NullReferenceException();
            }
            if (meshData1 == null)
            {
                throw new NullReferenceException();
            }
            MeshFilter meshFilter1 = mapDisplay4.meshFilter;
            Mesh mesh1 = meshData1.CreateMesh();
            if (meshFilter1 == null)
            {
                throw new NullReferenceException();
            }
            meshFilter1.sharedMesh = mesh1;
            if (mapDisplay4.meshFilter == null)
            {
                throw new NullReferenceException();
            }
            MeshCollider meshCollider1 = mapDisplay4.meshCollider;
            Mesh mesh2 = mapDisplay4.meshFilter.sharedMesh;
            if (meshCollider1 == null)
            {
                throw new NullReferenceException();
            }
            meshCollider1.sharedMesh = mesh2;
        }
        else
        {
            if (this.drawMode == MapGenerator.DrawMode.FalloffMap)
            {
                MapDisplay mapDisplay5 = this.__field_display;
                RuntimeHelpers.RunClassConstructor(typeof(MapGenerator).TypeHandle);
                float[,] floatArray3 = FalloffGenerator.GenerateFalloffMap(MapGenerator.mapChunkSize);
                floatArray2 = floatArray3;
                mapDisplay2 = mapDisplay5;
                goto L_180509dd8;
            }
            if (this.drawMode == MapGenerator.DrawMode.ColorMap)
            {
                MapDisplay mapDisplay6 = this.__field_display;
                Texture2D texture2D3 = TextureGenerator.ColorTextureFromHeightMap(this.heightMap, this.textureData);
                texture2D2 = texture2D3;
                mapDisplay3 = mapDisplay6;
                goto L_180509ddf;
            }
        }
        L_180509e9e:
        if (this.terrainData == null)
        {
            throw new NullReferenceException();
        }
        AnimationCurve animationCurve3 = this.terrainData.heightCurve;
        if (animationCurve3 == null)
        {
            throw new NullReferenceException();
        }
        TextureData textureData2 = this.textureData;
        float real7 = this.terrainData.uniformScale;
        float real8 = this.terrainData.heightMultiplier;
        float real9 = animationCurve3.Evaluate(0f);
        if (this.terrainData == null)
        {
            throw new NullReferenceException();
        }
        AnimationCurve animationCurve4 = this.terrainData.heightCurve;
        if (animationCurve4 == null)
        {
            throw new NullReferenceException();
        }
        float real10 = this.terrainData.uniformScale;
        float real11 = this.terrainData.heightMultiplier;
        float real12 = animationCurve4.Evaluate(1.0f);
        if (textureData2 == null)
        {
            throw new NullReferenceException();
        }
        textureData2.savedMinHeight = real9 * (real8 * real7);
        textureData2.savedMaxHeight = real12 * (real11 * real10);
    }
    // RVA: 0x50A1F0 VA: 0x18050A1F0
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
    // RVA: 0x509F80 VA: 0x180509F80
    public float[,] GeneratePerlinNoiseMap(int seed) => this.GeneratePerlinNoiseMap(this.noiseData, seed, this.terrainData.useFalloff);
    // RVA: 0x509A00 VA: 0x180509A00
    public void DrawMapInEditor()
    {
        float[,] floatArray2;
        float[,] floatArray1 = this.GeneratePerlinNoiseMap(0);
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        MapDisplay mapDisplay1 = UnityEngine.Object.FindObjectOfType<MapDisplay>();
        if (this.drawMode == MapGenerator.DrawMode.NoiseMap)
        {
            floatArray2 = floatArray1;
            Texture2D texture2D1 = TextureGenerator.TextureFromHeightMap(floatArray2);
            if (mapDisplay1 != null)
            {
                mapDisplay1.DrawTexture(texture2D1);
                return;
            }
        }
        else if (this.drawMode != MapGenerator.DrawMode.Mesh)
        {
            if (this.drawMode != MapGenerator.DrawMode.FalloffMap)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapGenerator).TypeHandle);
            float[,] floatArray3 = FalloffGenerator.GenerateFalloffMap(MapGenerator.mapChunkSize);
            floatArray2 = floatArray3;
            Texture2D texture2D2 = TextureGenerator.TextureFromHeightMap(floatArray2);
            if (mapDisplay1 != null)
            {
                mapDisplay1.DrawTexture(texture2D2);
                return;
            }
        }
        else if (this.terrainData == null)
        {
            var obj9 = this.terrainData;
        }
        else
        {
            int num1 = this.levelOfDetail;
            MeshData meshData1 = MeshGenerator.GenerateTerrainMesh(floatArray1, this.terrainData.heightMultiplier, this.terrainData.heightCurve, num1);
            if (mapDisplay1 != null)
            {
                if (meshData1 != null)
                {
                    MeshFilter meshFilter1 = mapDisplay1.meshFilter;
                    Mesh mesh1 = meshData1.CreateMesh();
                    if (meshFilter1 != null)
                    {
                        meshFilter1.sharedMesh = mesh1;
                        if (mapDisplay1.meshFilter == null)
                        {
                            MeshFilter meshFilter2 = mapDisplay1.meshFilter;
                        }
                        else
                        {
                            MeshCollider meshCollider1 = mapDisplay1.meshCollider;
                            Mesh mesh2 = mapDisplay1.meshFilter.sharedMesh;
                            if (meshCollider1 != null)
                            {
                                meshCollider1.sharedMesh = mesh2; return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50A440 VA: 0x18050A440
    public void OnValidate()
    {
        TerrainData terrainData1 = this.terrainData;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(terrainData1 != null))
        {
            NoiseData noiseData1 = this.noiseData;
            if (!(noiseData1 != null))
            {
                return;
            }
            NoiseData noiseData2 = this.noiseData;
            Action action1 = new Action(this.OnValuesUpdated);
            if (noiseData2 != null)
            {
                noiseData2.OnValuesUpdate -= action1;
                NoiseData noiseData3 = this.noiseData;
                Action action2 = new Action(this.OnValuesUpdated);
                if (noiseData3 != null)
                {
                    noiseData3.OnValuesUpdate += action2;
                    return;
                }
            }
        }
        else
        {
            TerrainData terrainData2 = this.terrainData;
            Action action3 = new Action(this.OnValuesUpdated);
            if (terrainData2 != null)
            {
                terrainData2.OnValuesUpdate -= action3;
                TerrainData terrainData3 = this.terrainData;
                Action action4 = new Action(this.OnValuesUpdated);
                if (terrainData3 != null)
                {
                    terrainData3.OnValuesUpdate += action4;
                    var obj15 = this.noiseData;
                    if (!(obj15 != null))
                    {
                        return;
                    }
                    NoiseData noiseData4 = this.noiseData;
                    Action action5 = new Action(this.OnValuesUpdated);
                    if (noiseData4 != null)
                    {
                        noiseData4.OnValuesUpdate -= action5;
                        NoiseData noiseData5 = this.noiseData;
                        Action action6 = new Action(this.OnValuesUpdated);
                        if (noiseData5 != null)
                        {
                            noiseData5.OnValuesUpdate += action6;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapGenerator() : base()
    {
        {} return;
    }
    // RVA: 0x50A860 VA: 0x18050A860
    static MapGenerator()
    {
        MapGenerator.seed = 105;
        MapGenerator.mapChunkSize = 241;
        MapGenerator.worldScale = 12;
    }

    public enum DrawMode
    {
        NoiseMap = 0,
        Mesh = 1,
        FalloffMap = 2,
        ColorMap = 3,
    }
}
