using System.Collections;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5533

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class MeshColliderCombiner
    {
        // RVA: 0x424D00 VA: 0x180424D00
        public static GameObject CombineMeshes(List<GameObject> pieces)
        {
            List<MeshCollider> colliders = new List<MeshCollider>();
            foreach (GameObject p in pieces) if (p.GetComponent<MeshCollider>() is MeshCollider c && c != null) colliders.Add(c);
            GameObject go = Combine("CombinedCollisionMesh", colliders, AutoWeld);
            foreach (MeshCollider c in colliders) UnityEngine.Object.Destroy(c);
            return go;
        }
        // RVA: 0x4248B0 VA: 0x1804248B0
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
        // RVA: 0x4253A0 VA: 0x1804253A0
        public static void SimplifyMesh(Mesh mesh)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Vector3[] normals = mesh.normals;
            List<Vector3> newVertices = new List<Vector3>();
            List<int> newTriangles = new List<int>();
            Dictionary<Vector3, List<int>> groups = new Dictionary<Vector3, List<int>>();
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 v0 = vertices[triangles[i]];
                Vector3 v1 = vertices[triangles[i + 1]];
                Vector3 v2 = vertices[triangles[i + 2]];
                Vector3 cross = Vector3.Cross(v1 - v0, v2 - v0);
                float magnitude = cross.magnitude;
                Vector3 normal = magnitude > 1e-05f ? cross / magnitude : Vector3.zero;
                if (!groups.ContainsKey(normal))
                {
                    groups[normal] = new List<int>();
                }
                groups[normal].Add(i);
            }
            foreach (KeyValuePair<Vector3, List<int>> group in groups)
            {
                foreach (int tri in group.Value)
                {
                    newVertices.Add(vertices[triangles[tri]]);
                    newVertices.Add(vertices[triangles[tri + 1]]);
                    newVertices.Add(vertices[triangles[tri + 2]]);
                    int count = newVertices.Count;
                    newTriangles.Add(count - 3);
                    newTriangles.Add(count - 2);
                    newTriangles.Add(count - 1);
                }
            }
            mesh.Clear();
            mesh.vertices = newVertices.ToArray();
            mesh.triangles = newTriangles.ToArray();
            mesh.RecalculateNormals();
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public MeshColliderCombiner() : base()
        {
        }
    }
}
