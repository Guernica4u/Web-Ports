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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4875

using System;
using UnityEngine;

using static __SharedBodyStubs;

public static partial class MeshGenerator
{
    // RVA: 0x51C920 VA: 0x18051C920
    public static MeshData GenerateTerrainMesh(float[,] heightMap, float heightMultiplier, AnimationCurve heightCurve, int levelOfDetail)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        int step = levelOfDetail == 0 ? 1 : levelOfDetail * 2, perLine = (width - 1) / step + 1, v = 0;
        float left = (width - 1) * -0.5f, top = (height - 1) * 0.5f;
        MeshData mesh = new MeshData(perLine, perLine);
        for (int y = 0; y < height; y += step)
            for (int x = 0; x < width; x += step, v++)
            {
                mesh.vertices[v] = new Vector3(x + left, heightCurve.Evaluate(heightMap[x, y]) * heightMultiplier, top - y);
                mesh.uvs[v] = new Vector2(x / (float)width, y / (float)height);
                if (x >= width - 1 || y >= height - 1) continue;
                mesh.AddTriangle(v, v + perLine + 1, v + perLine);
                mesh.AddTriangle(v + perLine + 1, v, v + 1);
            }
        return mesh;
    }
}
