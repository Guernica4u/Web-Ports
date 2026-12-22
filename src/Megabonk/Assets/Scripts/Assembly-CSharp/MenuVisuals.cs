// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4848

using Assets.Scripts.Game.Other;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MenuVisuals : MonoBehaviour
{
    public Terrain terrain; // 0x20
    public GrassChunkManager grassRenderer; // 0x28
    public StageData defaultStageVisuals; // 0x30
    public MapData defaultMapVisuals; // 0x38
    public AudioClip dungeonAmbience; // 0x40
    public GameObject general; // 0x48
    public GameObject dungeon; // 0x50
    [global::System.NonSerialized] public StageData currentStageData; // 0x58
    public Transform camera; // 0x60
    public GameObject particles; // 0x68
    public GameObject forestBg; // 0x70
    public GameObject desertBg; // 0x78
    public Light sunLight; // 0x80
    public AudioSource ambience; // 0x88
    // RVA: 0x50ABA0 VA: 0x18050ABA0
    public void Awake()
    {
        Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action12 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<RunConfig> action13 = delegate1 as Action<RunConfig>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action13;
            Action<RunConfig> action14 = delegate1 as Action<RunConfig>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
    }
    // RVA: 0x50ACD0 VA: 0x18050ACD0
    public void OnDestroy()
    {
        Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action12 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<RunConfig> action13 = delegate1 as Action<RunConfig>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action13;
            Action<RunConfig> action14 = delegate1 as Action<RunConfig>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
    }
    // RVA: 0x50AE00 VA: 0x18050AE00
    public void OnRunConfigChanged(RunConfig runConfig)
    {
        if (runConfig != null)
        {
            StageData stageData1 = runConfig.stageData;
            StageData stageData2 = this.currentStageData;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (stageData2 == stageData1)
            {
                return;
            }
            if (runConfig.mapData == null)
            {
                MapData mapData1 = runConfig.mapData;
            }
            else
            {
                this.Set(runConfig.mapData, runConfig.stageData, runConfig.mapData.eMap);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50B2C0 VA: 0x18050B2C0
    public void Start()
    {
        this.Set(this.defaultMapVisuals, this.defaultStageVisuals, EMap.Forest);
        this.Invoke("StartDelayed", 0.25f); return;
    }
    // RVA: 0x50B290 VA: 0x18050B290
    public void StartDelayed()
    {
        this.Set(this.defaultMapVisuals, this.defaultStageVisuals, EMap.Forest);
    }
    // RVA: 0x50AEB0 VA: 0x18050AEB0
    public void Set(MapData mapData, StageData stageData, EMap map)
    {
        object obj5;
        float real1;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (stageData == null)
        {
            return;
        }
        GameObject gameObject1 = this.particles;
        if (gameObject1 != null)
        {
            GameObject gameObject2 = this.particles;
            UnityEngine.Object.Destroy(gameObject2);
        }
        if (stageData != null)
        {
            goto L_18050b286;
        }
        L_18050b285:
        throw new NullReferenceException();
        L_18050b286:
        if (this.terrain == null)
        {
            throw new NullReferenceException();
        }
        this.terrain.materialTemplate = stageData.triplanarMaterial;
        stageData.ApplyFogAndSky(this.sunLight);
        RenderSettings.fogDensity = 0.007f;
        GameObject gameObject3 = stageData.SpawnParticles();
        this.particles = gameObject3;
        GameObject gameObject4 = this.particles;
        if (gameObject4 != null)
        {
            goto L_18050b288;
        }
        L_18050b099:
        Material material1 = stageData.grassMaterial;
        if (material1 != null)
        {
            goto L_18050b28a;
        }
        L_18050b0fc:
        if (mapData == null)
        {
            throw new NullReferenceException();
        }
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        this.ambience.clip = mapData.ambience;
        if (mapData.eMap == EMap.Graveyard)
        {
            goto L_18050b28c;
        }
        L_18050b146:
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        this.ambience.loop = true;
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        this.ambience.Play();
        this.currentStageData = stageData;
        if (this.forestBg == null)
        {
            throw new NullReferenceException();
        }
        this.forestBg.SetActive((map == EMap.Forest));
        if (this.desertBg == null)
        {
            throw new NullReferenceException();
        }
        this.desertBg.SetActive((map == EMap.Desert));
        if (map == EMap.Forest)
        {
            goto L_18050b28e;
        }
        if (map == EMap.Desert)
        {
            goto L_18050b290;
        }
        if (map != EMap.Graveyard)
        {
            goto L_18050b292;
        }
        if (this.dungeon == null)
        {
            throw new NullReferenceException();
        }
        this.dungeon.SetActive(true);
        if (this.general == null)
        {
            throw new NullReferenceException();
        }
        this.general.SetActive(false);
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        real1 = 0.45f;
        goto L_18050b293;
        L_18050b292:
        L_18050b1fa:
        if (this.dungeon == null)
        {
            throw new NullReferenceException();
        }
        this.dungeon.SetActive(false);
        if (this.general == null)
        {
            throw new NullReferenceException();
        }
        this.general.SetActive(true);
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        real1 = 0.3f;
        L_18050b293:
        this.ambience.volume = real1;
        return;
        L_18050b290:
        RenderSettings.fogDensity = 0.0048f;
        goto L_18050b1fa;
        goto L_18050b28f;
        L_18050b28e:
        RenderSettings.fogDensity = 0.007f;
        goto L_18050b1fa;
        L_18050b28f:
        goto L_18050b28d;
        L_18050b28c:
        if (this.ambience == null)
        {
            throw new NullReferenceException();
        }
        this.ambience.clip = this.dungeonAmbience;
        goto L_18050b146;
        L_18050b28d:
        goto L_18050b28b;
        L_18050b28a:
        if (stageData.grassPerChunk <= 0)
        {
            goto L_18050b0fc;
        }
        if (this.grassRenderer == null)
        {
            throw new NullReferenceException();
        }
        int num1 = stageData.grassPerChunk;
        this.grassRenderer.Set(stageData.grassMaterial, num1);
        if (this.grassRenderer == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject5 = this.grassRenderer.gameObject;
        if (gameObject5 == null)
        {
            throw new NullReferenceException();
        }
        gameObject5.SetActive(true);
        goto L_18050b0fc;
        L_18050b28b:
        goto L_18050b289;
        L_18050b288:
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.particles.transform;
        if (this.camera == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = this.camera.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform2.position;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = vector31.z;
        float real6 = vector31.z;
        float real7 = vector31.y;
        float real8 = vector31.x;
        float real9 = vector31.x;
        float real10 = vector31.y;
        transform1.position = new Vector3 { x = real8, y = real7, z = real6 };
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        Transform transform3 = this.particles.transform;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        transform3.parent = this.camera;
        goto L_18050b099;
        L_18050b289: ;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MenuVisuals() : base()
    {
        {} return;
    }
}
