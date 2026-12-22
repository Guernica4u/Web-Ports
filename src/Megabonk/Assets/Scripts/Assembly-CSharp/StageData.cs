// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5199

using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class StageData : ScriptableObject
{
    public LocalizedString localizedName; // 0x18
    public LocalizedString localizedDescription; // 0x20
    public MapEdgeFillType mapEdgeFillType; // 0x28
    public Material waterMaterial; // 0x30
    public GameObject waterSplashFx; // 0x38
    public Material grassMaterial; // 0x40
    public int grassPerChunk = 500; // 0x48
    public Material[] flatMaterials; // 0x50
    public Material m_fillMiddle; // 0x58
    public Material m_fillTop; // 0x60
    public Material m_fillMiddleEdge; // 0x68
    public Material m_fillTopEdge; // 0x70
    public Material m_stairs; // 0x78
    public Material triplanarMaterial; // 0x80
    public GameObject particles; // 0x88
    public Material skybox; // 0x90
    public float fogIntensity; // 0x98
    public Color fogColor; // 0x9c
    public Color ambienceColor; // 0xac
    public Color lightColor; // 0xbc
    public float lightIntensity; // 0xcc
    public StageTimeline stageTimeline; // 0xd0
    public bool isWaterDamage; // 0xd8
    public MapParameters mapParameters; // 0xe0
    public RandomMapObject[] randomMapObjects; // 0xe8
    public StageTilePrefabs stageTilePrefabs; // 0xf0
    public TerrainData proceduralTerrainData; // 0xf8
    public NoiseData proceduralNoiseData; // 0x100
    public float proceduralMapScale; // 0x108
    public float farClipPlane; // 0x10c
    public ChallengeData[] challenges; // 0x110
    // RVA: 0x381570 VA: 0x180381570
    public string GetName()
    {
        if (this.localizedName == null)
        {
            throw new NullReferenceException();
        }
        return this.localizedName.GetLocalizedString(); /* tail */
    }
    // RVA: 0x390640 VA: 0x180390640
    public string GetDescription()
    {
        LocalizedString localizedString1 = this.localizedDescription;
        if (localizedString1 == null)
        {
            throw new NullReferenceException();
        }
        return localizedString1.GetLocalizedString(); /* tail */
    }
    // RVA: 0x390660 VA: 0x180390660
    public Material GetSideMaterial(EFillType eFillType, bool useEdgeTextures = false)
    {
        if (eFillType != EFillType.Top)
        {
            if (eFillType != EFillType.Both)
            {
                if (!useEdgeTextures)
                {
                    return this.m_fillMiddle;
                }
                return this.m_fillMiddleEdge;
            }
        }
        if (!useEdgeTextures)
        {
            return this.m_fillTop;
        }
        return this.m_fillTopEdge;
    }
    // RVA: 0x390690 VA: 0x180390690
    public Material GetTopMaterial()
    {
        if (this.flatMaterials == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.flatMaterials.Length;
        Material[] materialArray1 = this.flatMaterials;
        int num2 = UnityEngine.Random.Range(0, num1) /* shared icall */;
        if (unchecked((uint)(num2)) >= unchecked((uint)(materialArray1.Length)))
        {
            throw new IndexOutOfRangeException();
        }
        Material material1 = materialArray1[unchecked((long)(int)(num2))];
        return material1;
    }
    // RVA: 0x390580 VA: 0x180390580
    public void ApplyFogAndSky(Light sunLight)
    {
        RenderSettings.skybox = this.skybox;
        Color color1 = this.ambienceColor;
        RenderSettings.ambientLight = color1;
        if ((0f >= this.fogIntensity) == true)
        {
            RenderSettings.fog = false;
        }
        else
        {
            RenderSettings.fog = true;
            RenderSettings.fogDensity = this.fogIntensity;
            color1 = this.fogColor;
            RenderSettings.fogColor = color1;
        }
        if (sunLight == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.lightColor;
        sunLight.color = color1;
        sunLight.intensity = this.lightIntensity; return;
    }
    // RVA: 0x3906E0 VA: 0x1803906E0
    public GameObject SpawnParticles()
    {
        GameObject gameObject1 = this.particles;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject1 != null)
        {
            GameObject gameObject2 = this.particles;
            return UnityEngine.Object.Instantiate<GameObject>(gameObject2);
        }
        return null;
    }
    // RVA: 0x390790 VA: 0x180390790
    public StageData() : base()
    {
        this.ambienceColor.r = 0.745283f;
        this.ambienceColor.g = 0.745283f;
        this.ambienceColor.b = 0.745283f;
        this.ambienceColor.a = 1.0f;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#FFF4D6"));
        this.lightIntensity = 1.0f;
        this.proceduralMapScale = 1.0f;
        this.lightColor = color1;
        this.farClipPlane = 800.0f;
    }
}
