using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4855

using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.AI.Navigation;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RsgController : MonoBehaviour
{
    public bool combineColliderMesh; // 0x20
    public NavMeshSurface navmeshSurface; // 0x28
    public GameObject[] prefabs; // 0x30
    public GameObject roomStart; // 0x38
    public GameObject roomEnd; // 0x40
    public GraveyardBossRoom roomBoss; // 0x48
    [global::System.NonSerialized] public float generationDelay; // 0x50
    public static ConsistentRandom random; // static @0x0
    public static int seed; // static @0x8
    public static Action<float> A_GenerationFinished; // static @0x10
    public static int customSeed; // static @0x18
    [global::System.NonSerialized] public float extraTime; // 0x54
    [global::System.NonSerialized] public float extraTimeBoss; // 0x58
    public static RsgController Instance; // static @0x20
    public int testSeed; // 0x5c
    [global::System.NonSerialized] public RsgController.EDungeonType dungeonType; // 0x60
    public static bool isCurrentMapRandomSeed; // static @0x28
    [global::System.NonSerialized] public float totalTraversalTime; // 0x64
    [global::System.NonSerialized] public RsgPiece previousPiece; // 0x68
    [global::System.NonSerialized] public List<RsgPiece> allPieces; // 0x70
    [global::System.NonSerialized] public RsgStart __field_rsgStart; // 0x78
    [global::System.NonSerialized] public InteractableCryptLeave __field_rsgEnd; // 0x80
    [global::System.NonSerialized] public List<Bounds> bounds; // 0x88
    [global::System.NonSerialized] public int mapLength; // 0x90
    public int minPieces; // 0x94
    public int maxPieces; // 0x98
    [global::System.NonSerialized] public Vector3 startPosition; // 0x9c
    public GameObject combinedColliderMesh; // 0xa8
    public bool HasCustomSeed
    {
        // RVA: 0x50FEC0 VA: 0x18050FEC0
        get
        {
            RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
            return unchecked((uint)(RsgController.customSeed)) > 0;
        }
    }
    public RsgStart rsgStart
    {
        // RVA: 0x38B470 VA: 0x18038B470
        get
        {
            return this.__field_rsgStart;
        }
        // RVA: 0x404760 VA: 0x180404760
        set
        {
            this.__field_rsgStart = value;
        }
    }
    public InteractableCryptLeave rsgEnd
    {
        // RVA: 0x3AE370 VA: 0x1803AE370
        get
        {
            return this.__field_rsgEnd;
        }
        // RVA: 0x3AE980 VA: 0x1803AE980
        set
        {
            this.__field_rsgEnd = value;
        }
    }
    // RVA: 0x50E810 VA: 0x18050E810
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        RsgController rsgController1 = RsgController.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (rsgController1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            RsgController.Instance = this;
            return;
        }
    }
    // RVA: 0x50FD60 VA: 0x18050FD60
    public static void SetCustomSeed(int seed)
    {
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        RsgController.customSeed = seed;
    }
    // RVA: 0x50EC70 VA: 0x18050EC70
    public bool CanUseCustomSeed()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        bool flag1 = ChallengesTracker.HasChallengeModifier("crypt");
        return !flag1;
    }
    // RVA: 0x50F6E0 VA: 0x18050F6E0
    public void Generate(int newSeed, RsgController.EDungeonType dungeonType, out float traversalTime)
    {
        int num1;
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        if (unchecked((uint)(RsgController.customSeed)) <= 0)
        {
            RsgController.isCurrentMapRandomSeed = true;
            num1 = newSeed;
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("crypt"))
            {
                RsgController.isCurrentMapRandomSeed = true;
                num1 = newSeed;
            }
            else
            {
                RsgController.isCurrentMapRandomSeed = false;
                num1 = RsgController.customSeed;
            }
        }
        this.dungeonType = dungeonType;
        RsgController.seed = num1;
        ConsistentRandom consistentRandom1 = new ConsistentRandom(num1);
        RsgController.random = consistentRandom1;
        RsgController._GenerateMap_d__41 obj2 = (global::RsgController._GenerateMap_d__41)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RsgController._GenerateMap_d__41));
        obj2.__1__state = 0;
        obj2.__4__this = this;
        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj2)));
        float real1 = this.totalTraversalTime;
        traversalTime = real1;
    }
    // RVA: 0x50F5F0 VA: 0x18050F5F0
    public int FindMapLength()
    {
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        if (RsgController.random == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.maxPieces;
        int num2 = this.minPieces;
        int num3 = RsgController.random.Next(num2, num1);
        return num3;
    }
    // RVA: 0x50ECD0 VA: 0x18050ECD0
    public void ClearMap()
    {
        RsgController rsgController2;
        RsgController rsgController1 = this;
        List<RsgPiece>.Enumerator list11 = default;
        if (this.allPieces == null)
        {
            rsgController2 = this;
        }
        else
        {
            List<RsgPiece>.Enumerator list12 = this.allPieces.GetEnumerator();
            list11 = list12;
            long num2 = 0;
            object obj9 = null;
            try
            {
                while (true)
                {
                    if (!(list11.MoveNext()))
                    {
                        break;
                    }
                    if (list11.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject1 = list11.Current.gameObject;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject1);
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
                rsgController2 = rsgController1;
            }
            list11.Dispose();
            rsgController2 = this;
        }
        List<RsgPiece> list13 = new List<RsgPiece>();
        rsgController2.allPieces = list13;
        GameObject gameObject2 = rsgController2.combinedColliderMesh;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject2 != null)
        {
            GameObject gameObject3 = rsgController2.combinedColliderMesh;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject3);
        }
        return;
        L_18050eeb9:
        throw new NullReferenceException();
    }
    // RVA: 0x50F670 VA: 0x18050F670
    public IEnumerator GenerateMap()
    {
        RsgController._GenerateMap_d__41 obj3 = (global::RsgController._GenerateMap_d__41)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RsgController._GenerateMap_d__41));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x50F9E0 VA: 0x18050F9E0
    public void MirrorPiece(RsgPiece piece)
    {
        if (piece != null)
        {
            piece.mirrored = true;
            if (piece.children == null)
            {
                var obj1 = piece.children;
            }
            else
            {
                Transform transform1 = piece.children.transform;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = -1.0f, y = 1.0f, z = 1.0f };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50FBF0 VA: 0x18050FBF0
    public void ReversePiece(RsgPiece piece)
    {
        if (piece != null)
        {
            Transform transform2;
            Transform transform1 = piece.end;
            piece.end = piece.start;
            piece.start = transform1;
            if (piece.end == null)
            {
                transform2 = piece.end;
            }
            else
            {
                Vector3 vector31 = Vector3.up;
                float real1 = vector31.z;
                Transform transform3 = piece.end;
                float real2 = Vector3.up.x;
                float real3 = Vector3.up.y;
                Vector3 vector32 = Vector3.up;
                piece.end.Rotate(new Vector3 { x = real2, y = real3, z = real1 }, 180.0f);
                if (piece.start == null)
                {
                    transform2 = piece.start;
                }
                else
                {
                    object obj12;
                    Vector3 vector33 = Vector3.up;
                    real1 = vector33.z;
                    Transform transform4 = piece.start;
                    float real4 = Vector3.up.x;
                    float real5 = Vector3.up.y;
                    Vector3 vector34 = Vector3.up;
                    piece.start.Rotate(new Vector3 { x = real4, y = real5, z = real1 }, 180.0f);
                    if (piece.start == null)
                    {
                        obj12 = piece.start;
                    }
                    else
                    {
                        piece.start.name = "start";
                        if (piece.end == null)
                        {
                            obj12 = piece.end;
                        }
                        else
                        {
                            piece.end.name = "end"; return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50EA00 VA: 0x18050EA00
    public bool BoundsOverlap(RsgPiece piece)
    {
        Bounds b = piece.GetBounds();
        foreach (Bounds other in this.bounds) if (other.Intersects(b)) return true;
        return false;
    }
    // RVA: 0x50E920 VA: 0x18050E920
    public void BoundsAdd(RsgPiece piece) => this.bounds.Add(piece.GetBounds());
    // RVA: 0x50F8E0 VA: 0x18050F8E0
    public void GetNextTransform(RsgPiece piece, out Vector3 pos, out Quaternion rotation)
    {
        float real1 = this.startPosition.x;
        float real2 = this.startPosition.y;
        pos.x = real1;
        pos.y = real2;
        float real3 = this.startPosition.z;
        pos.z = real3;
        Quaternion quaternion1 = Quaternion.identity;
        rotation = quaternion1;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(piece != null))
        {
            return;
        }
        if (piece != null)
        {
            Transform transform1;
            if (piece.end == null)
            {
                transform1 = piece.end;
            }
            else
            {
                Vector3 vector31 = piece.end.position;
                float real4 = vector31.x;
                float real5 = vector31.x;
                float real6 = vector31.y;
                float real7 = vector31.y;
                pos.x = real5;
                pos.y = real7;
                float real8 = vector31.z;
                pos.z = real8;
                if (piece.end == null)
                {
                    transform1 = piece.end;
                }
                else
                {
                    Quaternion quaternion2 = piece.end.rotation;
                    float real9 = quaternion2.x;
                    float real10 = quaternion2.y;
                    float real11 = quaternion2.z;
                    float real12 = quaternion2.w;
                    float real13 = quaternion2.x;
                    float real14 = quaternion2.y;
                    float real15 = quaternion2.z;
                    float real16 = quaternion2.w;
                    rotation = quaternion2;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50EED0 VA: 0x18050EED0
    public void CombineMeshes(List<RsgPiece> allPieces)
    {
        List<MeshCollider> colliders = allPieces.Select(p => p.newCollider).ToList();
        this.combinedColliderMesh = MeshColliderCombiner.Combine("MapMesh", colliders, AutoWeld);
        foreach (MeshCollider c in colliders) c.enabled = false;
    }
    // RVA: 0x50E3C0 VA: 0x18050E3C0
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
    // RVA: 0x50FA40 VA: 0x18050FA40
    public void OnDrawGizmos()
    {
        if (!Application.isPlaying || this.bounds == null) return;
        foreach (Bounds b in this.bounds) Gizmos.DrawWireCube(b.center, b.size);
    }
    // RVA: 0x50FE10 VA: 0x18050FE10
    public RsgController() : base()
    {
        this.extraTime = 1.2f;
        this.extraTimeBoss = 1.0f;
        this.totalTraversalTime = 60.0f;
        this.minPieces = 3;
        this.maxPieces = 5;
        float real1 = (Vector3.one * 2000.0f).x;
        float real2 = Vector3.one.y * 2000.0f;
        float real3 = (Vector3.one * 2000.0f).y;
        this.startPosition.x = real1;
        this.startPosition.y = real2;
        float real4 = Vector3.one.z * 2000.0f;
        this.startPosition.z = real4;
        {} return;
    }
    // RVA: 0x50FDC0 VA: 0x18050FDC0
    static RsgController()
    {
        RsgController.seed = 69420;
        RsgController.customSeed = 0;
    }

    public enum EDungeonType
    {
        Normal = 0,
        BossDungeon = 1,
    }

    // iterator state machine for GenerateMap (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _GenerateMap_d__41 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public RsgController __4__this; // 0x20
        public Stopwatch _timer_5__2; // 0x28
        public float _lowestCordsHeight_5__3; // 0x30
        public int _maxPieces_5__4; // 0x34
        public int _numPieces_5__5; // 0x38
        public int _collisions_5__6; // 0x3c
        public int _maxCollisions_5__7; // 0x40
        public int _lookAhead_5__8; // 0x44
        public RsgPiece _previous_5__9; // 0x48
        public RsgPiece _pieceBeforeLookahead_5__10; // 0x50
        public List<RsgPiece> _lookaheadPieces_5__11; // 0x58
        public int _j_5__12; // 0x60
        public int _k_5__13; // 0x64
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _GenerateMap_d__41(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x5121F0 VA: 0x1805121F0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.GenerateMapImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
        // RVA: 0x513850 VA: 0x180513850 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
