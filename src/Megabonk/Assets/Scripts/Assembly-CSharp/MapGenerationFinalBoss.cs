using System.Linq;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4727

using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapGenerationFinalBoss : MonoBehaviour
{
    public MapData testMapData; // 0x20
    public StageData testStageData; // 0x28
    public GameManager gameManager; // 0x30
    public Transform spawnTransform; // 0x38
    public GrassChunkManager grassRenderer; // 0x40
    public GameObject colliderBox; // 0x48
    public MinimapMesh minimapMesh; // 0x50
    public GameObject spawnPortal; // 0x58
    public MeshRenderer worldMeshRenderer; // 0x60
    public MeshFilter worldMeshFilter; // 0x68
    public MeshRenderer[] renderersForMaterial; // 0x70
    public Light sunLight; // 0x78
    [global::System.NonSerialized] public Vector3 spawnPosition; // 0x80
    [global::System.NonSerialized] public Vector3 spawnDirection; // 0x8c
    // RVA: 0x49A7F0 VA: 0x18049A7F0
    public void Awake()
    {
        MapGenerationFinalBoss._GenerateMap_d__15 obj3 = (global::MapGenerationFinalBoss._GenerateMap_d__15)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapGenerationFinalBoss._GenerateMap_d__15));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
    }
    // RVA: 0x49A870 VA: 0x18049A870
    public IEnumerator GenerateMap()
    {
        MapGenerationFinalBoss._GenerateMap_d__15 obj3 = (global::MapGenerationFinalBoss._GenerateMap_d__15)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapGenerationFinalBoss._GenerateMap_d__15));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x49A8E0 VA: 0x18049A8E0
    public GameObject Spawn()
    {
        unsafe
        {
            float real1 = (-(this.spawnDirection.x));
            float real2 = (-(this.spawnDirection.y));
            float real3 = (-(this.spawnDirection.z));
            GameObject gameObject1 = this.spawnPortal;
            float real6 = this.spawnPosition.z;
            float real7 = this.spawnPosition.x;
            float real8 = this.spawnPosition.y;
            Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real1, y = real2, z = real3 });
            float real9 = quaternion1.w;
            float real10 = quaternion1.z;
            float real11 = quaternion1.y;
            float real12 = quaternion1.x;
            float real13 = quaternion1.x;
            float real14 = quaternion1.y;
            float real15 = quaternion1.z;
            float real16 = quaternion1.w;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            real1 = this.spawnPosition.x;
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real7, y = real8, z = real6 }, new Quaternion { x = real13, y = real14, z = real15, w = real16 });
            if (gameObject2 != null)
            {
                SpawnPlayerPortal spawnPlayerPortal1 = gameObject2.GetComponent<SpawnPlayerPortal>();
                if (spawnPlayerPortal1 != null)
                {
                    spawnPlayerPortal1.StartPortal();
                    return gameObject2;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapGenerationFinalBoss() : base()
    {
        {} return;
    }

    // iterator state machine for GenerateMap (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _GenerateMap_d__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public MapGenerationFinalBoss __4__this; // 0x20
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
        public _GenerateMap_d__15(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4A2060 VA: 0x1804A2060 Slot: 6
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
        // RVA: 0x4A26B0 VA: 0x1804A26B0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
