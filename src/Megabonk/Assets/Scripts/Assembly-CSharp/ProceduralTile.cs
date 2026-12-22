using System.Collections;
using System.Linq;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4883

using Assets.Scripts.MapGeneration.ProceduralTiles;
using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

[Serializable]
public partial class ProceduralTile : MonoBehaviour
{
    public List<TileEdge> edges; // 0x20
    public Renderer renderer; // 0x28
    [global::System.NonSerialized] public Vector2Int[] globalDirections; // 0x30
    public int posY; // 0x38
    public bool isFlat; // 0x3c
    [global::System.NonSerialized] public Vector3 __field_dir; // 0x40
    [global::System.NonSerialized] public Vector3 __field_parentDir; // 0x4c
    public Vector3 dir
    {
        // RVA: 0x5225A0 VA: 0x1805225A0
        get
        {
            Vector3 __ret = default;
            float real1 = this.__field_dir.x;
            float real2 = this.__field_dir.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.__field_dir.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x5225E0 VA: 0x1805225E0
        set
        {
            float real1 = value.x;
            float real2 = value.y;
            this.__field_dir.x = real1;
            this.__field_dir.y = real2;
            float real3 = value.z;
            this.__field_dir.z = real3;
        }
    }
    public Vector3 parentDir
    {
        // RVA: 0x5225C0 VA: 0x1805225C0
        get
        {
            Vector3 __ret = default;
            float real1 = this.__field_parentDir.x;
            float real2 = this.__field_parentDir.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.__field_parentDir.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x5225F0 VA: 0x1805225F0
        set
        {
            float real1 = value.x;
            float real2 = value.y;
            this.__field_parentDir.x = real1;
            this.__field_parentDir.y = real2;
            float real3 = value.z;
            this.__field_parentDir.z = real3;
        }
    }
    // RVA: 0x5221A0 VA: 0x1805221A0
    public TileEdge GetEdge(Vector2Int globalDirection)
    {
        Vector2Int local = this.GlobalToLocalDirection(globalDirection);
        foreach (TileEdge e in this.edges) if (e.direction == local) return e;
        return null;
    }
    // RVA: 0x5223D0 VA: 0x1805223D0
    public void SetGlobalRotation(Vector2Int direction) => this.transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));
    // RVA: 0x522350 VA: 0x180522350
    public Vector2Int GlobalToLocalDirection(Vector2Int dir)
    {
        Vector3 l = this.transform.InverseTransformDirection(new Vector3(dir.x, 0f, dir.y));
        return new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.z));
    }
    // RVA: 0x522450 VA: 0x180522450
    public void SetPosY(int y, StageData stageData, bool isFlat, Vector3 dir, Vector3 parentDir)
    {
        unsafe
        {
            this.posY = y;
            this.isFlat = isFlat;
            float real1 = dir.x;
            float real2 = dir.y;
            this.__field_dir.x = real1;
            this.__field_dir.y = real2;
            float real3 = dir.z;
            this.__field_dir.z = real3;
            float real4 = parentDir.x;
            float real5 = parentDir.y;
            this.__field_parentDir.x = real4;
            this.__field_parentDir.y = real5;
            float real6 = parentDir.z;
            this.__field_parentDir.z = real6;
            if (stageData == null)
            {
                var obj1 = parentDir.x;
            }
            else
            {
                Renderer renderer1 = this.renderer;
                Material material1 = stageData.GetTopMaterial();
                if (renderer1 != null)
                {
                    ((Renderer)(object)(renderer1)).material = (Material)(object)(material1); return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x522340 VA: 0x180522340
    public int GetY()
    {
        return this.posY;
    }
    // RVA: 0x5224C0 VA: 0x1805224C0
    public ProceduralTile() : base()
    {
        this.globalDirections = new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
    }
}
