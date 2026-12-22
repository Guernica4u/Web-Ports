using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Hand-ported from the recovered body; the vertex-welding loops were read from the machine code.
namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
    public partial class MeshColliderCombiner
    {
        /// <summary>Welds vertices closer than threshold, remaps the triangles and rebuilds the mesh.</summary>
        public static void AutoWeld(Mesh mesh, float threshold)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Vector3[] vertices = mesh.vertices;
            int oldCount = vertices.Length;
            Vector3[] welded = new Vector3[oldCount];
            int[] remap = new int[oldCount];
            int newCount = 0;
            for (int i = 0; i < vertices.Length; i++)
            {
                int found = -1;
                for (int j = 0; j < newCount; j++)
                {
                    if ((welded[j] - vertices[i]).sqrMagnitude < threshold)
                    {
                        found = j;
                        break;
                    }
                }
                if (found >= 0)
                {
                    remap[i] = found;
                    continue;
                }
                welded[newCount] = vertices[i];
                remap[i] = newCount;
                newCount++;
            }
            int[] triangles = mesh.triangles;
            for (int t = 0; t < triangles.Length; t++) triangles[t] = remap[triangles[t]];
            Vector3[] finalVertices = new Vector3[newCount];
            for (int k = 0; k < newCount && k < welded.Length; k++) finalVertices[k] = welded[k];
            mesh.Clear();
            mesh.vertices = finalVertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.Optimize();
            stopwatch.Stop();
            UnityEngine.Debug.Log("oldverts: " + oldCount.ToString() + ", new size: " + newCount.ToString());
            UnityEngine.Debug.Log("Optimizing mesh time: " + stopwatch.ElapsedMilliseconds.ToString());
        }
    }
}
