using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The original draws all blades with one indirect call out of a StructuredBuffer. WebGL2 has neither: every chunk
// keeps its matrices and is drawn with ordinary instancing (Unity splits a call further where the uniform buffer is small).
public partial class GrassChunkManager
{
    const int BatchSize = 500;
    class Blades { public List<GrassInstance> source; public Matrix4x4[] matrices; public Bounds bounds; }
    private Dictionary<Vector2Int, Blades> blades;

    public void Awake()
    {
        CurrentSettings.A_SettingUpdated += this.OnSettingUpdated;
        this.currentGrassPerChunk = this.grassPerChunk;
    }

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

    public Vector2Int GetPlayerChunk()
    {
        Vector3 p = this.transform.position;
        return new Vector2Int(Mathf.FloorToInt(p.x / this.chunkSize), Mathf.FloorToInt(p.z / this.chunkSize));
    }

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

    public bool GetTerrainHeight(float x, float z, out float height)
    {
        height = 0f;
        if (!Physics.Raycast(new Vector3(x, 200f, z), Vector3.down, out RaycastHit hit, 9999f, this.layerMask)) return false;
        if (hit.collider.gameObject.layer != LayerMask.NameToLayer("Ground")) return false;
        if (hit.normal.y < Mathf.Cos(0.5061455f) || hit.point.y < this.yThreshold) return false;   // 29 degrees
        height = hit.point.y;
        return true;
    }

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
}
