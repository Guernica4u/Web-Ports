using System.Linq;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4734

using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapGenerationController : MonoBehaviour
{
    public MapData testMapData; // 0x20
    public StageData testStageData; // 0x28
    public ProceduralTileGeneration proceduralTileGeneration; // 0x30
    public RandomObjectPlacer randomObjectPlacer; // 0x38
    public GenerateTileObjects RandomTileObjects; // 0x40
    public MinimapMesh minimapMesh; // 0x48
    public GameObject colliderBox; // 0x50
    public GameObject spawnPortal; // 0x58
    public GameObject bossPortal; // 0x60
    public GameObject spawnPlatform; // 0x68
    public GameObject bossPortalFinal; // 0x70
    public GameObject graveyardBossPortal; // 0x78
    public GameManager gameManager; // 0x80
    public SpawnInteractables interactablesSpawner; // 0x88
    public GrassChunkManager grassRenderer; // 0x90
    public MapEdges mapEdges; // 0x98
    public MeshRenderer proceduralMeshRenderer; // 0xa0
    public Water water; // 0xa8
    public GameObject proceduralMapWorldEdges; // 0xb0
    public MapGenerator proceduralMapMeshGenerator; // 0xb8
    public static Action A_GenerationComplete; // static @0x0
    public static Action A_PreGeneration; // static @0x8
    public Light sunLight; // 0xc0
    public static bool isGenerating; // static @0x10
    public GameObject cryptParent; // 0xc8
    public GameObject cryptExitOutside; // 0xd0
    public RsgController rsgController; // 0xd8
    public int testSeed; // 0xe0
    public static Vector3 __field_tileSpawnPosition; // static @0x14
    public static Vector3 __field_tileSpawnDir; // static @0x20
    public static int mapSeed; // static @0x2c
    public static Vector3 tileSpawnPosition
    {
        // RVA: 0x49A700 VA: 0x18049A700
        get
        {
            Vector3 __ret = default;
            __ret.x = MapGenerationController.__field_tileSpawnPosition.x;
            __ret.y = MapGenerationController.__field_tileSpawnPosition.y;
            float real1 = MapGenerationController.__field_tileSpawnPosition.z;
            __ret.z = real1;
            return __ret;
        }
        // RVA: 0x49A7A0 VA: 0x18049A7A0
        set
        {
            unsafe
            {
                MapGenerationController.__field_tileSpawnPosition.x = value.x;
                float real1 = value.z;
                MapGenerationController.__field_tileSpawnPosition.z = real1;
                return;
            }
        }
    }
    public static Vector3 tileSpawnDir
    {
        // RVA: 0x49A6B0 VA: 0x18049A6B0
        get
        {
            Vector3 __ret = default;
            __ret.x = MapGenerationController.__field_tileSpawnDir.x;
            __ret.y = MapGenerationController.__field_tileSpawnDir.y;
            float real1 = MapGenerationController.__field_tileSpawnDir.z;
            __ret.z = real1;
            return __ret;
        }
        // RVA: 0x49A750 VA: 0x18049A750
        set
        {
            unsafe
            {
                MapGenerationController.__field_tileSpawnDir.x = value.x;
                float real1 = value.z;
                MapGenerationController.__field_tileSpawnDir.z = real1;
                return;
            }
        }
    }
    // RVA: 0x49A000 VA: 0x18049A000
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        StageData stageData1 = MapController.__field_currentStage;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (stageData1 == null)
        {
            object obj6 = null;
            MapData mapData1 = this.testMapData;
            StageData stageData2 = this.testStageData;
            MapController.TestMap(mapData1, stageData2);
        }
        MapGenerationController._GenerateMap_d__39 obj9 = (global::MapGenerationController._GenerateMap_d__39)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapGenerationController._GenerateMap_d__39));
        obj9.__1__state = 0;
        obj9.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj9)); return;
    }
    // RVA: 0x49A170 VA: 0x18049A170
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
    // RVA: 0x49A640 VA: 0x18049A640
    public IEnumerator GenerateMap()
    {
        MapGenerationController._GenerateMap_d__39 obj3 = (global::MapGenerationController._GenerateMap_d__39)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapGenerationController._GenerateMap_d__39));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapGenerationController() : base()
    {
        {} return;
    }

    // iterator state machine for GenerateMap (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _GenerateMap_d__39 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public MapGenerationController __4__this; // 0x20
        public Mesh _worldMesh_5__2; // 0x28
        public StageData _stageData_5__3; // 0x30
        public MapData _mapData_5__4; // 0x38
        public Vector3 _worldSize_5__5; // 0x40
        public Vector3 _worldCenter_5__6; // 0x4c
        public Vector3 _spawnPosition_5__7; // 0x58
        public Vector3 _spawnDirection_5__8; // 0x64
        public Vector3 _worldAreaNew_5__9; // 0x70
        public Vector3 _worldCenterNew_5__10; // 0x7c
        public float _worldAreaMagnitude_5__11; // 0x88
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _GenerateMap_d__39(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4A26F0 VA: 0x1804A26F0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.GenerateMapImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
        // RVA: 0x4A41A0 VA: 0x1804A41A0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
