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
    [global::System.NonSerialized] private Dictionary<Vector2Int, Blades> blades;
}
