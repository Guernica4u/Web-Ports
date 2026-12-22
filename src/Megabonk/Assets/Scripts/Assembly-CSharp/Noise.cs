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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4877

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public static partial class Noise
{
    // RVA: 0x51CED0 VA: 0x18051CED0
    public static float[,] GenerateNoiseMap(int mapWidth, int mapHeight, int seed, float scale, int octaves, float persistance, float lacunarity, float blend, float blendStrength, Vector2 offset)
    {
        float[,] map = new float[mapWidth, mapHeight];
        ConsistentRandom random = new ConsistentRandom(seed);
        Vector2[] offsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
        {
            float ox = random.Next(-100000, 100000), oy = random.Next(-100000, 100000);
            offsets[i] = new Vector2(ox + offset.x, oy + offset.y);
        }
        if (scale <= 0f) scale = 0.0001f;
        float max = float.MinValue, min = float.MaxValue, halfW = mapWidth * 0.5f, halfH = mapHeight * 0.5f;
        for (int y = 0; y < mapHeight; y++)
            for (int x = 0; x < mapWidth; x++)
            {
                float amplitude = 1f, frequency = 1f, value = 0f, bx = (x - halfW) / scale, by = (y - halfH) / scale;
                for (int i = 0; i < octaves; i++)
                {
                    float sx = bx * frequency + offsets[i].x, sy = by * frequency + offsets[i].y;
                    float wx = bx * (frequency * blend) + offsets[i].x, wy = by * (frequency * blend) + offsets[i].y;
                    value += (Mathf.PerlinNoise(wx * blendStrength + sx, wy * blendStrength + sy) * 2f - 1f) * amplitude;
                    frequency *= lacunarity;
                    amplitude *= persistance;
                }
                if (value > max) max = value;
                else if (value < min) min = value;
                map[x, y] = value;
            }
        for (int y = 0; y < mapHeight; y++)
            for (int x = 0; x < mapWidth; x++) map[x, y] = Mathf.InverseLerp(min, max, map[x, y]);
        return map;
    }
}
