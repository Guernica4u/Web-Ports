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
using System.Globalization;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4878

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public static partial class TextureGenerator
{
    // RVA: 0x52C290 VA: 0x18052C290
    public static Texture2D textureFromColorMap(Color[] colorMap, int width, int height)
    {
        Texture2D texture2D1 = new Texture2D(width, height, TextureFormat.RGBA32, false);
        if (texture2D1 == null)
        {
            throw new NullReferenceException();
        }
        texture2D1.filterMode = FilterMode.Point;
        texture2D1.wrapMode = TextureWrapMode.Clamp;
        texture2D1.SetPixels(colorMap);
        texture2D1.Apply();
        return texture2D1;
    }
    // RVA: 0x52C100 VA: 0x18052C100
    public static Texture2D TextureFromHeightMap(float[,] heightMap)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        Color[] colors = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) colors[y * width + x] = Color.Lerp(Color.black, Color.white, heightMap[x, y]);
        return textureFromColorMap(colors, width, height);
    }
    // RVA: 0x52BEC0 VA: 0x18052BEC0
    public static Texture2D ColorTextureFromHeightMap(float[,] heightMap, TextureData textureData)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        Color[] colors = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float h = heightMap[x, 240 - y] - 0.1f;
                Color c = textureData.layers[0].tint;
                for (int i = textureData.layers.Length - 1; i >= 0; i--) if (h > textureData.layers[i].startHeight) { c = textureData.layers[i].tint; break; }
                colors[y * width + x] = c;
            }
        return textureFromColorMap(colors, width, height);
    }
    // RVA: 0x52C080 VA: 0x18052C080
    public static Color GetColor(float height, TextureData textureData)
    {
        Color __ret = default;
        TextureData.Layer[] layerArray1;
        if (textureData != null)
        {
            goto L_18052c0f0;
        }
        L_18052c0ef:
        throw new NullReferenceException();
        L_18052c0f0:
        if (textureData.layers == null)
        {
            throw new NullReferenceException();
        }
        int num1 = textureData.layers.Length;
        if (!((num1 - 1) < 0))
        {
            goto L_18052c0f2;
        }
        L_18052c0c9:
        if (textureData.layers != null)
        {
            goto L_18052c0f4;
        }
        layerArray1 = textureData.layers;
        throw new NullReferenceException();
        L_18052c0f4:
        if (unchecked((uint)(textureData.layers.Length)) <= 0)
        {
            goto L_18052c0f6;
        }
        TextureData.Layer layer1 = textureData.layers[0x0];
        if (layer1 == null)
        {
            goto L_18052c0f7;
        }
        TextureData.Layer layer2 = layer1;
        L_18052c0d6:
        __ret = layer2.tint;
        return __ret;
        L_18052c0f7:
        layerArray1 = textureData.layers;
        throw new NullReferenceException();
        L_18052c0f6:
        throw new IndexOutOfRangeException();
        L_18052c0f2:
        int num2 = num1 - 1;
        float real1 = 0.1f;
        while (!(unchecked((uint)(num2)) >= unchecked((uint)(textureData.layers.Length))))
        {
            TextureData.Layer layer3 = textureData.layers[num2];
            if (layer3 == null)
            {
                throw new NullReferenceException();
            }
            if ((height - real1 > layer3.startHeight) == true)
            {
                layer2 = layer3;
                goto L_18052c0d6;
            }
            if (!((num2 - 1) >= 0))
            {
                goto L_18052c0c9;
            }
            num2 -= 1;
        }
        L_18052c0f3:
        throw new IndexOutOfRangeException();
    }
}
