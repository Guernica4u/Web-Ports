using System.Collections;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4868

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class TextureData : UpdatableData
{
    public const int textureSize = 512;
    public const TextureFormat textureFormat = (TextureFormat)7;
    public TextureData.Layer[] layers; // 0x28
    [global::System.NonSerialized] public float savedMinHeight; // 0x30
    [global::System.NonSerialized] public float savedMaxHeight; // 0x34
    // RVA: 0x510700 VA: 0x180510700
    public void ApplyToMaterial(Material material)
    {
        material.SetInt("layerCount", this.layers.Length);
        material.SetColorArray("baseColours", this.layers.Select(x => x.tint).ToArray());
        material.SetFloatArray("baseStartHeights", this.layers.Select(x => x.startHeight).ToArray());
        material.SetFloatArray("baseBlends", this.layers.Select(x => x.blendStrength).ToArray());
        material.SetFloatArray("baseColourStrength", this.layers.Select(x => x.tintStrength).ToArray());
        material.SetFloatArray("baseTextureScales", this.layers.Select(x => x.textureScale).ToArray());
        Texture2DArray array = new Texture2DArray(512, 512, this.layers.Length, TextureFormat.RGB565, true);
        for (int i = 0; i < this.layers.Length; i++) if (this.layers[i].texture) array.SetPixels(this.layers[i].texture.GetPixels(), i);
        array.Apply();
        material.SetTexture("baseTextures", array);
    }
    // RVA: 0x510FD0 VA: 0x180510FD0
    public void UpdateMeshHeights(float minHeight, float maxHeight)
    {
        this.savedMinHeight = minHeight;
        this.savedMaxHeight = maxHeight;
    }
    // RVA: 0x510EA0 VA: 0x180510EA0
    public Texture2DArray GenerateTextureArray(Texture2D[] textures)
    {
        if (textures != null)
        {
            goto L_180510fc2;
        }
        L_180510fbb:
        throw new NullReferenceException();
        L_180510fc2:
        int num1 = textures.Length;
        Texture2DArray texture2DArray1 = new Texture2DArray(512, 512, num1, TextureFormat.RGB565, true);
        int num5 = 0;
        while (!(num5 >= textures.Length))
        {
            if (unchecked((uint)(num5)) >= unchecked((uint)(textures.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Texture2D texture2D1 = textures[unchecked((long)(int)(num5))];
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!((bool)((UnityEngine.Object)(texture2D1))))
            {
                num5 += 1;
            }
            else
            {
                if (unchecked((uint)(num5)) >= unchecked((uint)(textures.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                Texture2D texture2D2 = textures[unchecked((long)(int)(num5))];
                if (texture2D2 == null)
                {
                    throw new NullReferenceException();
                }
                Color[] colorArray1 = texture2D2.GetPixels();
                if (texture2DArray1 == null)
                {
                    throw new NullReferenceException();
                }
                texture2DArray1.SetPixels(colorArray1, num5);
                num5 += 1;
            }
        }
        if (texture2DArray1 == null)
        {
            throw new NullReferenceException();
        }
        texture2DArray1.Apply();
        return texture2DArray1;
        L_180510fc1:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public TextureData() : base()
    {
    }

    [Serializable]
    public partial class Layer
    {
        public Texture2D texture; // 0x10
        public Color tint; // 0x18
        public float tintStrength; // 0x28
        public float startHeight; // 0x2c
        public float blendStrength; // 0x30
        public float textureScale; // 0x34
        public TextureData.TerrainType type; // 0x38
        // RVA: 0x34A570 VA: 0x18034A570
        public Layer() : base()
        {
        }
    }

    public enum TerrainType
    {
        Water = 0,
        Sand = 1,
        Grass = 2,
    }

    [Serializable]
    public sealed partial class __c
    {
        public static TextureData.__c __9; // static @0x0
        public static Func<TextureData.Layer, Color> __9__5_0; // static @0x8
        public static Func<TextureData.Layer, float> __9__5_1; // static @0x10
        public static Func<TextureData.Layer, float> __9__5_2; // static @0x18
        public static Func<TextureData.Layer, float> __9__5_3; // static @0x20
        public static Func<TextureData.Layer, float> __9__5_4; // static @0x28
        public static Func<TextureData.Layer, Texture2D> __9__5_5; // static @0x30
        // RVA: 0x514030 VA: 0x180514030
        static __c()
        {
            TextureData.__c obj1 = new TextureData.__c();
            TextureData.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x513D90 VA: 0x180513D90
        public Color _ApplyToMaterial_b__5_0(TextureData.Layer x)
        {
            Color __ret = default;
            if (x == null)
            {
                throw new NullReferenceException();
            }
            __ret = x.tint;
            return __ret;
        }
        // RVA: 0x513DB0 VA: 0x180513DB0
        public float _ApplyToMaterial_b__5_1(TextureData.Layer x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return x.startHeight;
        }
        // RVA: 0x513DD0 VA: 0x180513DD0
        public float _ApplyToMaterial_b__5_2(TextureData.Layer x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return x.blendStrength;
        }
        // RVA: 0x48A1E0 VA: 0x18048A1E0
        public float _ApplyToMaterial_b__5_3(TextureData.Layer x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return x.tintStrength;
        }
        // RVA: 0x513DF0 VA: 0x180513DF0
        public float _ApplyToMaterial_b__5_4(TextureData.Layer x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return x.textureScale;
        }
        // RVA: 0x3F3790 VA: 0x1803F3790
        public Texture2D _ApplyToMaterial_b__5_5(TextureData.Layer x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return x.texture;
        }
    }
}
