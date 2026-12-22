using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Utility;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5223

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;
[DisallowMultipleComponent] 
public partial class Outline : MonoBehaviour
{
    public static HashSet<Mesh> registeredMeshes; // static @0x0
    public Outline.Mode outlineMode; // 0x20
    public Color outlineColor; // 0x24
    public float outlineWidth; // 0x34
    public bool precomputeOutline; // 0x38
    public List<Mesh> bakeKeys; // 0x40
    public List<Outline.ListVector3> bakeValues; // 0x48
    [global::System.NonSerialized] public Renderer[] renderers; // 0x50
    [global::System.NonSerialized] public Material outlineMaskMaterial; // 0x58
    [global::System.NonSerialized] public Material outlineFillMaterial; // 0x60
    [global::System.NonSerialized] public bool needsUpdate; // 0x68
    public Outline.Mode OutlineMode
    {
        // RVA: 0x38CFE0 VA: 0x18038CFE0
        get
        {
            return this.outlineMode;
        }
        // RVA: 0x38D010 VA: 0x18038D010
        set
        {
            this.outlineMode = value;
            this.needsUpdate = true;
        }
    }
    public Color OutlineColor
    {
        // RVA: 0x38CFD0 VA: 0x18038CFD0
        get
        {
            Color __ret = default;
            __ret = this.outlineColor;
            return __ret;
        }
        // RVA: 0x38D000 VA: 0x18038D000
        set
        {
            this.needsUpdate = true;
            this.outlineColor = value;
        }
    }
    public float OutlineWidth
    {
        // RVA: 0x38CFF0 VA: 0x18038CFF0
        get
        {
            return this.outlineWidth;
        }
        // RVA: 0x38D020 VA: 0x18038D020
        set
        {
            this.outlineWidth = value;
            this.needsUpdate = true;
        }
    }
    // RVA: 0x38B7A0 VA: 0x18038B7A0
    public void Awake()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            if (gameObject1.CompareTag("NoOutline"))
            {
                this.enabled = false; return;
            }
            else
            {
                Renderer[] rendererArray1 = new Renderer[1];
                Renderer renderer1 = this.GetComponent<Renderer>();
                if (rendererArray1 != null)
                {
                    if (renderer1 != null)
                    {
                        Renderer renderer = renderer1 as Renderer;
                        if (renderer == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                    }
                    if (unchecked((uint)(rendererArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    rendererArray1[0x0] = renderer1;
                    this.renderers = rendererArray1;
                    Material material1 = Resources.Load<Material>("Materials/OutlineMask");
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    Material material2 = UnityEngine.Object.Instantiate<Material>(material1);
                    this.outlineMaskMaterial = material2;
                    Material material3 = Resources.Load<Material>("Materials/OutlineFill");
                    Material material4 = UnityEngine.Object.Instantiate<Material>(material3);
                    this.outlineFillMaterial = material4;
                    Material material5 = this.outlineMaskMaterial;
                    if (material5 != null)
                    {
                        material5.name = "OutlineMask (Instance)";
                        Material material6 = this.outlineFillMaterial;
                        if (material6 != null)
                        {
                            material6.name = "OutlineFill (Instance)";
                            this.LoadSmoothNormals();
                            this.needsUpdate = true;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x38C2C0 VA: 0x18038C2C0
    public void OnEnable()
    {
        if (this.renderers != null)
        {
            goto L_18038c470;
        }
        Renderer[] rendererArray1 = this.renderers;
        L_18038c46f:
        throw new NullReferenceException();
        L_18038c470:
        int num1 = 0;
        Renderer[] rendererArray2 = this.renderers;
        while (!(num1 >= rendererArray2.Length))
        {
            object obj16;
            object obj17;
            object obj20;
            if (unchecked((uint)(num1)) >= unchecked((uint)(rendererArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Renderer renderer1 = rendererArray2[unchecked((long)(int)(num1))];
            if (renderer1 == null)
            {
                throw new NullReferenceException();
            }
            Material[] materialArray1 = (Material[])(renderer1.sharedMaterials);
            List<Material> list11 = Enumerable.ToList<Material>(materialArray1);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            object obj14 = null;
            Material material1 = this.outlineMaskMaterial;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                throw new NullReferenceException();
            }
            int num2 = global::WebPort.Raw.L(list11)._size;
            long num3 = unchecked((long)(int)(num2));
            if (unchecked((uint)(unchecked((int)(num3)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
            {
                int num4 = unchecked((int)(unchecked((long)(int)(num2)))) + 0x1;
                global::WebPort.Raw.L(list11)._size = unchecked((int)(num3)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    obj17 = global::WebPort.Raw.L(list11)._items;
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list11)._items[num3] = material1;
            }
            else
            {
                list11.Add(material1);
            }
            object obj18 = null;
            Material material2 = this.outlineFillMaterial;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                throw new NullReferenceException();
            }
            int num5 = global::WebPort.Raw.L(list11)._size;
            long num6 = unchecked((long)(int)(num5));
            if (unchecked((uint)(unchecked((int)(num6)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
            {
                int num7 = unchecked((int)(unchecked((long)(int)(num5)))) + 0x1;
                global::WebPort.Raw.L(list11)._size = unchecked((int)(num6)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    obj17 = global::WebPort.Raw.L(list11)._items;
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list11)._items[num6] = material2;
                obj20 = (list11.ToArray());
                ((Renderer)(object)(renderer1)).materials = (Material[])(object)(obj20);
                num1 += 1;
            }
            else
            {
                list11.Add(material2);
                obj20 = (list11.ToArray());
                ((Renderer)(object)(renderer1)).materials = (Material[])(object)(obj20);
                num1 += 1;
            }
        }
        return;
        L_18038c469:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x38C480 VA: 0x18038C480
    public void OnValidate()
    {
        bool flag1 = this.precomputeOutline;
        this.needsUpdate = true;
        if (!(flag1))
        {
            goto L_18038c587;
        }
        L_18038c4e6:
        if (this.bakeKeys != null)
        {
            goto L_18038c589;
        }
        object obj1 = this.bakeKeys;
        L_18038c586:
        throw new NullReferenceException();
        L_18038c589:
        if (this.bakeValues != null)
        {
            goto L_18038c58b;
        }
        var obj2 = this.bakeValues;
        obj1 = this.bakeKeys;
        throw new NullReferenceException();
        L_18038c58b:
        int num1 = global::WebPort.Raw.L(this.bakeValues)._size;
        if (global::WebPort.Raw.L(this.bakeKeys)._size != num1)
        {
            goto L_18038c58d;
        }
        object obj3 = this.bakeKeys;
        goto L_18038c58e;
        L_18038c58d:
        var obj4 = this.bakeKeys;
        L_18038c508:
        if (this.bakeKeys == null)
        {
            throw new NullReferenceException();
        }
        int num2 = global::WebPort.Raw.L(this.bakeKeys)._size;
        global::WebPort.Raw.L(this.bakeKeys)._version += 1;
        global::WebPort.Raw.L(this.bakeKeys)._size = 0;
        if (num2 <= 0)
        {
            List<Mesh> list11 = this.bakeKeys;
        }
        else
        {
            Array.Clear(global::WebPort.Raw.L(this.bakeKeys)._items, 0, num2);
        }
        if (this.bakeValues == null)
        {
            throw new NullReferenceException();
        }
        int num3 = global::WebPort.Raw.L(this.bakeValues)._size;
        global::WebPort.Raw.L(this.bakeValues)._version += 1;
        global::WebPort.Raw.L(this.bakeValues)._size = 0;
        if (num3 <= 0)
        {
            obj3 = this.bakeValues;
        }
        else
        {
            Array.Clear(global::WebPort.Raw.L(this.bakeValues)._items, 0, num3);
        }
        L_18038c58e:
        if (!this.precomputeOutline)
        {
            return;
        }
        if (this.bakeKeys == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.bakeKeys)._size != 0)
        {
            var obj6 = this.bakeKeys;
            return;
        }
        this.Bake(); return;
        goto L_18038c588;
        L_18038c587:
        if (this.bakeKeys == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.bakeKeys)._size != 0)
        {
            var obj7 = this.bakeKeys;
            goto L_18038c508;
        }
        List<Mesh> list12 = this.bakeKeys;
        goto L_18038c4e6;
        L_18038c588: ;
    }
    // RVA: 0x38CE40 VA: 0x18038CE40
    public void Update()
    {
        if (!this.needsUpdate)
        {
            return;
        }
        this.needsUpdate = false;
        this.UpdateMaterialProperties(); return;
    }
    // RVA: 0x38C1A0 VA: 0x18038C1A0
    public void OnDisable()
    {
        if (this.renderers != null)
        {
            goto L_18038c2b4;
        }
        Renderer[] rendererArray1 = this.renderers;
        L_18038c2b3:
        throw new NullReferenceException();
        L_18038c2b4:
        int num1 = 0;
        Renderer[] rendererArray2 = this.renderers;
        while (!(num1 >= rendererArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(rendererArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Renderer renderer1 = rendererArray2[unchecked((long)(int)(num1))];
            if (renderer1 == null)
            {
                throw new NullReferenceException();
            }
            Material[] materialArray1 = (Material[])(renderer1.sharedMaterials);
            List<Material> list11 = Enumerable.ToList<Material>(materialArray1);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = list11.Remove(this.outlineMaskMaterial);
            bool flag2 = list11.Remove(this.outlineFillMaterial);
            var obj14 = (list11.ToArray());
            ((Renderer)(object)(renderer1)).materials = (Material[])(object)(obj14);
            num1 += 1;
        }
        return;
        L_18038c2ad:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x38C130 VA: 0x18038C130
    public void OnDestroy()
    {
        Material material1 = this.outlineMaskMaterial;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(material1);
        UnityEngine.Object.Destroy(this.outlineFillMaterial); return;
    }
    // RVA: 0x38B9E0 VA: 0x18038B9E0
    public void Bake()
    {
        var seen = new HashSet<Mesh>();
        foreach (MeshFilter f in this.GetComponentsInChildren<MeshFilter>())
        {
            if (!seen.Add(f.sharedMesh)) continue;
            this.bakeKeys.Add(f.sharedMesh);
            this.bakeValues.Add(new ListVector3 { data = this.SmoothNormals(f.sharedMesh) });
        }
    }
    // RVA: 0x38BC80 VA: 0x18038BC80
    public void LoadSmoothNormals()
    {
        foreach (MeshFilter f in this.GetComponentsInChildren<MeshFilter>())
        {
            if (f.sharedMesh == null || f.gameObject.CompareTag("NoOutline") || !Outline.registeredMeshes.Add(f.sharedMesh)) continue;
            int i = this.bakeKeys.IndexOf(f.sharedMesh);
            if (i < 0 && !f.sharedMesh.isReadable) continue;
            f.sharedMesh.SetUVs(3, i >= 0 ? this.bakeValues[i].data : this.SmoothNormals(f.sharedMesh));
            Renderer r = f.GetComponent<Renderer>();
            if (r != null) CombineSubmeshes(f.sharedMesh, r.sharedMaterials);
        }
        foreach (SkinnedMeshRenderer s in this.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (s.sharedMesh == null || s.gameObject.CompareTag("NoOutline") || !Outline.registeredMeshes.Add(s.sharedMesh) || !s.sharedMesh.isReadable) continue;
            s.sharedMesh.uv4 = new Vector2[s.sharedMesh.vertexCount];
            CombineSubmeshes(s.sharedMesh, s.sharedMaterials);
        }
    }
    // RVA: 0x38C590 VA: 0x18038C590
    public List<Vector3> SmoothNormals(Mesh mesh)
    {
        Vector3[] v = mesh.vertices;
        var smooth = new List<Vector3>(mesh.normals);
        foreach (var g in Enumerable.Range(0, v.Length).GroupBy(i => v[i]))
        {
            if (g.Count() == 1) continue;
            Vector3 n = Vector3.zero;
            foreach (int i in g) n += smooth[i];
            n.Normalize();
            foreach (int i in g) smooth[i] = n;
        }
        return smooth;
    }
    // RVA: 0x38BBF0 VA: 0x18038BBF0
    private static void CombineSubmeshes(Mesh mesh, Material[] materials)
    {
        if (mesh.subMeshCount == 1 || mesh.subMeshCount > materials.Length) return;
        mesh.subMeshCount++;
        mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
    }
    // RVA: 0x38CC50 VA: 0x18038CC50
    public void UpdateMaterialProperties()
    {
        Material material7;
        float real3;
        Material material1 = this.outlineFillMaterial;
        if (material1 != null)
        {
            goto L_18038ce34;
        }
        L_18038ce33:
        throw new NullReferenceException();
        L_18038ce34:
        Color color1 = this.outlineColor;
        material1.SetColor("_OutlineColor", color1);
        if (unchecked((int)(this.outlineMode)) != 0)
        {
            goto L_18038ce36;
        }
        Material material2 = this.outlineMaskMaterial;
        if (material2 != null)
        {
            goto L_18038ce38;
        }
        throw new NullReferenceException();
        L_18038ce38:
        Material material3 = material2;
        float real1 = 8.0f;
        L_18038cddc:
        material3.SetFloat("_ZTest", real1);
        Material material4 = this.outlineFillMaterial;
        if (material4 != null)
        {
            goto L_18038ce3a;
        }
        throw new NullReferenceException();
        L_18038ce3a:
        Material material5 = material4;
        float real2 = 8.0f;
        L_18038cdfc:
        material5.SetFloat("_ZTest", real2);
        Material material6 = this.outlineFillMaterial;
        if (material6 == null)
        {
            throw new NullReferenceException();
        }
        material7 = material6;
        real3 = this.outlineWidth;
        goto L_18038ce37;
        L_18038ce36:
        int num1 = unchecked((int)(this.outlineMode)) - 1;
        if (num1 == 0)
        {
            Material material8 = this.outlineMaskMaterial;
            if (material8 == null)
            {
                throw new NullReferenceException();
            }
            material8.SetFloat("_ZTest", 8.0f);
            Material material9 = this.outlineFillMaterial;
            if (material9 == null)
            {
                throw new NullReferenceException();
            }
            material5 = material9;
            real2 = 4.0f;
            goto L_18038cdfc;
        }
        if (num1 == 1)
        {
            Material material10 = this.outlineMaskMaterial;
            if (material10 == null)
            {
                throw new NullReferenceException();
            }
            material10.SetFloat("_ZTest", 8.0f);
            Material material11 = this.outlineFillMaterial;
            if (material11 == null)
            {
                throw new NullReferenceException();
            }
            material5 = material11;
            real2 = 5.0f;
            goto L_18038cdfc;
        }
        if (num1 == 2)
        {
            Material material12 = this.outlineMaskMaterial;
            if (material12 == null)
            {
                throw new NullReferenceException();
            }
            material3 = material12;
            real1 = 4.0f;
            goto L_18038cddc;
        }
        if (num1 != 3)
        {
            return;
        }
        Material material13 = this.outlineMaskMaterial;
        if (material13 == null)
        {
            throw new NullReferenceException();
        }
        material13.SetFloat("_ZTest", 4.0f);
        Material material14 = this.outlineFillMaterial;
        if (material14 == null)
        {
            throw new NullReferenceException();
        }
        material14.SetFloat("_ZTest", 5.0f);
        Material material15 = this.outlineFillMaterial;
        if (material15 == null)
        {
            throw new NullReferenceException();
        }
        material7 = material15;
        real3 = 0f;
        L_18038ce37:
        material7.SetFloat("_OutlineWidth", real3); return;
    }
    // RVA: 0x38CEF0 VA: 0x18038CEF0
    public Outline() : base()
    {
        this.outlineColor.r = 1.0f;
        this.outlineColor.g = 1.0f;
        this.outlineColor.b = 1.0f;
        this.outlineColor.a = 1.0f;
        this.outlineWidth = 2.0f;
        List<Mesh> list11 = new List<Mesh>();
        this.bakeKeys = list11;
        List<Outline.ListVector3> list12 = new List<Outline.ListVector3>();
        this.bakeValues = list12;
        {} return;
    }
    // RVA: 0x38CE60 VA: 0x18038CE60
    static Outline()
    {
        HashSet<Mesh> hashSet11 = new HashSet<Mesh>();
        Outline.registeredMeshes = hashSet11;
    }

    public enum Mode
    {
        OutlineAll = 0,
        OutlineVisible = 1,
        OutlineHidden = 2,
        OutlineAndSilhouette = 3,
        SilhouetteOnly = 4,
    }

    [Serializable]
    public partial class ListVector3
    {
        public List<Vector3> data; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public ListVector3() : base()
        {
        }
    }

    [Serializable]
    public sealed partial class __c
    {
        public static Outline.__c __9; // static @0x0
        public static Func<Vector3, int, KeyValuePair<Vector3, int>> __9__30_0; // static @0x8
        public static Func<KeyValuePair<Vector3, int>, Vector3> __9__30_1; // static @0x10
        // RVA: 0x3936E0 VA: 0x1803936E0
        static __c()
        {
            Outline.__c obj1 = new Outline.__c();
            Outline.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x3935C0 VA: 0x1803935C0
        public KeyValuePair<Vector3, int> _SmoothNormals_b__30_0(Vector3 vertex, int index)
        {
            return new KeyValuePair<Vector3, int>(vertex, index);
        }
        // RVA: 0x393640 VA: 0x180393640
        public Vector3 _SmoothNormals_b__30_1(KeyValuePair<Vector3, int> pair)
        {
            return pair.Key;
        }
    }
}
