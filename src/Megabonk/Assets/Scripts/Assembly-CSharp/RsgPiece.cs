using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4856

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RsgPiece : MonoBehaviour
{
    public bool mirror; // 0x20
    public bool reverse; // 0x21
    public Transform start; // 0x28
    public Transform end; // 0x30
    public Transform lowestPoint; // 0x38
    public GameObject children; // 0x40
    public MeshFilter meshFilter; // 0x48
    public MeshCollider newCollider; // 0x50
    public float complexity; // 0x58
    public int traverseTime; // 0x5c
    [global::System.NonSerialized] public BoxCollider boundsCollider; // 0x60
    [global::System.NonSerialized] public Bounds bounds; // 0x68
    [global::System.NonSerialized] public bool mirrored; // 0x80
    // RVA: 0x510330 VA: 0x180510330
    public void OnValidate()
    {
        foreach (Transform t in this.GetComponentsInChildren<Transform>())
        {
            if (t.gameObject.name == "Start") this.start = t;
            else if (t.gameObject.name == "End") this.end = t;
        }
    }
    // RVA: 0x50FF20 VA: 0x18050FF20
    public Bounds GetBounds()
    {
        if (this.boundsCollider == null)
        {
            this.boundsCollider = this.gameObject.AddComponent<BoxCollider>();
            if (this.mirrored)
            {
                Vector3 c = this.boundsCollider.center;
                this.boundsCollider.center = new Vector3(-c.x, c.y, c.z);
            }
            this.bounds = this.boundsCollider.bounds;
            this.bounds.Expand(-0.05f);
            this.boundsCollider.enabled = false;
        }
        return this.bounds;
    }
    // RVA: 0x510090 VA: 0x180510090
    public float GetLowestCordY()
    {
        float real7;
        float real8;
        float real9;
        Transform transform3;
        Transform transform1 = this.lowestPoint;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(transform1 == null))
        {
            goto L_18051013f;
        }
        if (this.start != null)
        {
            goto L_180510141;
        }
        Transform transform2 = this.start;
        throw new NullReferenceException();
        L_180510141:
        Vector3 vector31 = this.start.position;
        if (this.end != null)
        {
            goto L_180510143;
        }
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        transform2 = this.end;
        throw new NullReferenceException();
        L_180510143:
        float real4 = vector31.z;
        float real5 = vector31.y;
        float real6 = vector31.x;
        vector31 = this.end.position;
        if ((vector31.y > real5) == true)
        {
            real7 = vector31.z;
            real8 = vector31.y;
            real9 = vector31.x;
            transform3 = this.start;
        }
        else
        {
            real7 = vector31.z;
            real8 = vector31.y;
            real9 = vector31.x;
            transform3 = this.end;
        }
        L_18051013e:
        if (transform3 != null)
        {
            Vector3 vector32 = transform3.position;
            return vector32.y;
        }
        L_180510144:
        L_180510142:
        throw new NullReferenceException();
        L_18051013f:
        transform3 = this.lowestPoint;
        goto L_18051013e;
    }
    // RVA: 0x5102D0 VA: 0x1805102D0
    public void Mirror()
    {
        this.mirrored = true;
        if (this.children == null)
        {
            GameObject gameObject1 = this.children;
        }
        else
        {
            Transform transform1 = this.children.transform;
            if (transform1 != null)
            {
                transform1.localScale = new Vector3 { x = -1.0f, y = 1.0f, z = 1.0f };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x510480 VA: 0x180510480
    public void SetCollider() => this.newCollider.sharedMesh = this.mirrored ? this.MirrorMesh(this.meshFilter.sharedMesh) : this.meshFilter.sharedMesh;
    // RVA: 0x510170 VA: 0x180510170
    public Mesh MirrorMesh(Mesh mesh)
    {
        Mesh m = new Mesh();
        Vector3[] v = mesh.vertices;
        for (int i = 0; i < v.Length; i++) v[i].x = -v[i].x;
        m.vertices = v;
        int[] t = mesh.triangles;
        for (int i = 0; i < t.Length; i += 3) (t[i], t[i + 2]) = (t[i + 2], t[i]);
        m.triangles = t;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
    // RVA: 0x510630 VA: 0x180510630
    public RsgPiece() : base()
    {
        this.mirror = true;
        this.complexity = 0.5f;
        this.traverseTime = 15;
        {} return;
    }
}
