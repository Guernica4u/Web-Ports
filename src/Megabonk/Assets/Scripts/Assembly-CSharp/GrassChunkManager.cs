
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4613

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GrassChunkManager : MonoBehaviour
{
    public Mesh grassMesh; // 0x20
    public Material grassMaterial; // 0x28
    public int grassPerChunk; // 0x30
    public int chunkSize; // 0x34
    public int renderDistance; // 0x38
    public float yThreshold; // 0x3c
    public LayerMask layerMask; // 0x40
    public bool testWithoutPlayer; // 0x44
    [global::System.NonSerialized] public int currentGrassPerChunk; // 0x48
    [global::System.NonSerialized] public Vector2Int currentChunk; // 0x4c
    [global::System.NonSerialized] public Dictionary<Vector2Int, List<GrassChunkManager.GrassInstance>> precomputedGrassPositions; // 0x58
    [global::System.NonSerialized] public List<GrassChunkManager.GrassData> allGrassDataList; // 0x60
    [global::System.NonSerialized] public ComputeBuffer allGrassBuffer; // 0x68
    [global::System.NonSerialized] public ComputeBuffer argsBuffer; // 0x70
    [global::System.NonSerialized] public uint[] args; // 0x78
    // RVA: 0x336680 VA: 0x180336680
    public void Set(Material material, int grassPerChunk)
    {
        this.grassMaterial = material;
        this.grassPerChunk = grassPerChunk;
    }
    // RVA: 0x335130 VA: 0x180335130
    public void Awake()
    {
        CurrentSettings.A_SettingUpdated += this.OnSettingUpdated;
        this.currentGrassPerChunk = this.grassPerChunk;
    }
    // RVA: 0x3366B0 VA: 0x1803366B0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        if (SaveManager.__field_Instance == null)
        {
            return;
        }
        if ((SaveManager.__field_Instance).config == null)
        {
            return;
        }
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.config == null)
            {
                obj2 = saveManager1.config;
            }
            else
            {
                CFVideoSettings cfVideoSettings1 = saveManager1.config.cfVideoSettings;
                if (cfVideoSettings1 == null)
                {
                    obj2 = saveManager1.config;
                }
                else
                {
                    int num1 = cfVideoSettings1.grass_quality;
                    this.UpdateGrassQuality(num1); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x336C80 VA: 0x180336C80
    public void Update()
    {
        if (!this.testWithoutPlayer)
        {
            if (PlayerCamera.Instance == null) return;
            this.transform.position = PlayerCamera.Instance.transform.position;
        }
        Vector2Int chunk = this.GetPlayerChunk();
        if (chunk != this.currentChunk)
        {
            this.currentChunk = chunk;
            this.UpdateChunks();
        }
        this.RenderGrass();
        this.grassMaterial.SetVector("_PlayerPos", this.transform.position);
        this.grassMaterial.SetFloat("_RenderDistance", this.renderDistance * this.chunkSize);
    }
    // RVA: 0x3356F0 VA: 0x1803356F0
    public Vector2Int GetPlayerChunk()
    {
        Vector3 p = this.transform.position;
        return new Vector2Int(Mathf.FloorToInt(p.x / this.chunkSize), Mathf.FloorToInt(p.z / this.chunkSize));
    }
    // RVA: 0x3367D0 VA: 0x1803367D0
    public void UpdateChunks()
    {
        List<Vector2Int> far = new List<Vector2Int>();
        foreach (Vector2Int c in this.precomputedGrassPositions.Keys)
            if ((c - this.currentChunk).magnitude > this.renderDistance) far.Add(c);
        foreach (Vector2Int c in far) this.precomputedGrassPositions.Remove(c);
        for (int x = -this.renderDistance; x <= this.renderDistance; x++)
            for (int y = -this.renderDistance; y <= this.renderDistance; y++)
            {
                Vector2Int c = this.currentChunk + new Vector2Int(x, y);
                if (!this.precomputedGrassPositions.ContainsKey(c)) this.GenerateGrassForChunk(c);
            }
        this.RebuildGrassBuffer();
    }
    // RVA: 0x3352E0 VA: 0x1803352E0
    public void GenerateGrassForChunk(Vector2Int chunkCoord)
    {
        List<GrassInstance> list = new List<GrassInstance>();
        for (int i = 0; i < this.currentGrassPerChunk; i++)
        {
            float x = chunkCoord.x * this.chunkSize + UnityEngine.Random.Range(0f, (float)this.chunkSize);
            float z = chunkCoord.y * this.chunkSize + UnityEngine.Random.Range(0f, (float)this.chunkSize);
            if (this.GetTerrainHeight(x, z, out float y))
                list.Add(new GrassInstance { position = new Vector3(x, y, z), rotationY = UnityEngine.Random.Range(0f, 360f) });
        }
        this.precomputedGrassPositions[chunkCoord] = list;
    }
    // RVA: 0x335ED0 VA: 0x180335ED0
    public void RebuildGrassBuffer()
    {
        Dictionary<Vector2Int, Blades> old = this.blades;
        this.blades = new Dictionary<Vector2Int, Blades>();
        foreach (KeyValuePair<Vector2Int, List<GrassInstance>> chunk in this.precomputedGrassPositions)
        {
            if (chunk.Value.Count == 0) continue;
            if (old != null && old.TryGetValue(chunk.Key, out Blades same) && same.source == chunk.Value) { this.blades[chunk.Key] = same; continue; }
            Blades b = new Blades { source = chunk.Value, matrices = new Matrix4x4[chunk.Value.Count], bounds = new Bounds(chunk.Value[0].position, Vector3.zero) };
            for (int i = 0; i < b.matrices.Length; i++)
            {
                GrassInstance g = chunk.Value[i];
                b.matrices[i] = Matrix4x4.TRS(g.position, Quaternion.Euler(0f, g.rotationY, 0f), Vector3.one);
                b.bounds.Encapsulate(g.position);
            }
            b.bounds.Expand(4f);   // the size of a blade and its sway
            this.blades[chunk.Key] = b;
        }
    }
    // RVA: 0x336440 VA: 0x180336440
    public void RenderGrass()
    {
        if (this.blades == null || this.grassMaterial == null) return;
        if (!this.grassMaterial.enableInstancing) this.grassMaterial.enableInstancing = true;
        // the shader has no shadow pass, so asking for shadows as the original does would change nothing
        RenderParams p = new RenderParams(this.grassMaterial) { shadowCastingMode = ShadowCastingMode.Off };
        foreach (Blades b in this.blades.Values)
        {
            p.worldBounds = b.bounds;
            for (int i = 0; i < b.matrices.Length; i += BatchSize)
                Graphics.RenderMeshInstanced(p, this.grassMesh, 0, b.matrices, Mathf.Min(BatchSize, b.matrices.Length - i), i);
        }
    }
    // RVA: 0x335800 VA: 0x180335800
    public bool GetTerrainHeight(float x, float z, out float height)
    {
        height = 0f;
        if (!Physics.Raycast(new Vector3(x, 200f, z), Vector3.down, out RaycastHit hit, 9999f, this.layerMask)) return false;
        if (hit.collider.gameObject.layer != LayerMask.NameToLayer("Ground")) return false;
        if (hit.normal.y < Mathf.Cos(0.5061455f) || hit.point.y < this.yThreshold) return false;   // 29 degrees
        height = hit.point.y;
        return true;
    }
    // RVA: 0x336BE0 VA: 0x180336BE0
    public void UpdateGrassQuality(int quality)
    {
        float real1;
        int num1;
        if (quality == 0)
        {
            real1 = (float)(this.grassPerChunk) * 0.05f;
            num1 = Mathf.RoundToInt(real1);
            this.currentGrassPerChunk = num1;
        }
        else if (quality == 1)
        {
            real1 = (float)(this.grassPerChunk) * 0.35f;
            num1 = Mathf.RoundToInt(real1);
            this.currentGrassPerChunk = num1;
        }
        else if (quality != 2)
        {
        }
        else
        {
            int num3 = this.grassPerChunk;
            this.currentGrassPerChunk = num3;
        }
        Dictionary<Vector2Int, List<GrassChunkManager.GrassInstance>> dictionary21 = this.precomputedGrassPositions;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21.Clear();
        this.UpdateChunks(); return;
    }
    // RVA: 0x335E30 VA: 0x180335E30
    public void OnSettingUpdated(string setting, object oldValue, object newValue)
    {
        unsafe
        {
            if (setting != "grass_quality")
            {
                return;
            }
            if (newValue == null)
            {
                throw new NullReferenceException();
            }
            if (!(newValue is int))
            {
                throw new InvalidCastException();
            }
            int obj5 = (int)newValue;
            this.UpdateGrassQuality(obj5);
            return;
        }
    }
    // RVA: 0x3359E0 VA: 0x1803359E0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
        if (this.allGrassBuffer != null)
        {
            this.allGrassBuffer.Release();
        }
        if (this.argsBuffer != null)
        {
            this.argsBuffer.Release();
        }
    }
    // RVA: 0x335B50 VA: 0x180335B50
    public void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        Vector3 size = new Vector3(this.chunkSize, 1f, this.chunkSize);
        Gizmos.color = Color.green;
        foreach (Vector2Int c in this.precomputedGrassPositions.Keys) Gizmos.DrawWireCube(new Vector3((c.x + 0.5f) * this.chunkSize, 0f, (c.y + 0.5f) * this.chunkSize), size);
        Gizmos.color = Color.red;
        Vector2Int p = this.GetPlayerChunk();
        Gizmos.DrawWireCube(new Vector3((p.x + 0.5f) * this.chunkSize, 0f, (p.y + 0.5f) * this.chunkSize), size);
    }
    // RVA: 0x337080 VA: 0x180337080
    public GrassChunkManager() : base()
    {
        this.grassPerChunk = 500;
        this.chunkSize = 16;
        this.renderDistance = 3;
        this.yThreshold = 7.0f;
        Dictionary<Vector2Int, List<GrassChunkManager.GrassInstance>> dictionary21 = new Dictionary<Vector2Int, List<GrassChunkManager.GrassInstance>>();
        this.precomputedGrassPositions = dictionary21;
        List<GrassChunkManager.GrassData> list11 = new List<GrassChunkManager.GrassData>();
        this.allGrassDataList = list11;
        uint[] uintArray1 = new uint[5];
        this.args = uintArray1;
        {} return;
    }

    public partial struct GrassInstance
    {
        public Vector3 position; // 0x10
        public float rotationY; // 0x1c
    }

    public partial struct GrassData
    {
        public Matrix4x4 transform; // 0x10
    }
}
