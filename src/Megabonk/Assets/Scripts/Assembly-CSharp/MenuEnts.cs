using System.Collections;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4894

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MenuEnts : MonoBehaviour
{
    public GameObject entPrefab; // 0x20
    public Transform leftPos; // 0x28
    public Transform rightPos; // 0x30
    [global::System.NonSerialized] public float baseSpeed; // 0x38
    [global::System.NonSerialized] public List<MenuEnts.EntData> ents; // 0x40
    // RVA: 0x51BD80 VA: 0x18051BD80
    public void Start()
    {
        this.ents = new List<MenuEnts.EntData>();
        int count = UnityEngine.Random.Range(1, 7);
        for (int i = 0; i < count; i++)
        {
            Vector3 at = Vector3.Lerp(this.leftPos.position, this.rightPos.position, UnityEngine.Random.value);
            GameObject ent = UnityEngine.Object.Instantiate<GameObject>(this.entPrefab, at, Quaternion.identity);
            float scale = UnityEngine.Random.Range(0.85f, 1.5f);
            ent.transform.localScale = this.entPrefab.transform.localScale * scale;
            ent.transform.position += Vector3.forward * UnityEngine.Random.Range(0f, 50f);
            Animator animator = ent.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play("Walking_Menu", 0, UnityEngine.Random.value);
                animator.speed = UnityEngine.Random.Range(0.85f, 1.15f);
            }
            int dir = UnityEngine.Random.value < 0.5f ? -1 : 1;
            this.FaceDirection(ent.transform, dir);
            this.ents.Add(new MenuEnts.EntData { obj = ent, dir = dir, speed = scale * this.baseSpeed });
        }
        this.entPrefab.SetActive(false);
    }
    // RVA: 0x51C330 VA: 0x18051C330
    public void Update()
    {
        foreach (var ent in this.ents)
        {
            Transform t = ent.obj.transform;
            t.position += Vector3.right * ent.dir * ent.speed * Time.deltaTime;
            if (ent.dir > 0 && t.position.x > this.rightPos.position.x) t.position = new Vector3(this.leftPos.position.x, t.position.y, t.position.z);
            else if (ent.dir < 0 && t.position.x < this.leftPos.position.x) t.position = new Vector3(this.rightPos.position.x, t.position.y, t.position.z);
        }
    }
    // RVA: 0x51BC60 VA: 0x18051BC60
    public void FaceDirection(Transform tr, int dir)
    {
        if (this.entPrefab == null)
        {
            GameObject gameObject1 = this.entPrefab;
        }
        else
        {
            Transform transform1 = this.entPrefab.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.forward;
                float real1 = (float)(-dir) * vector31.z;
                Vector3 vector32 = Vector3.up;
                float real2 = vector32.z;
                float real3 = (float)(-dir) * vector31.z;
                float real4 = (float)(-dir) * vector31.x;
                float real5 = (float)(-dir) * vector31.y;
                float real6 = (float)(-dir) * vector31.z;
                float real7 = (float)(-dir) * vector31.x;
                float real8 = (float)(-dir) * vector31.y;
                float real9 = Vector3.up.x;
                float real10 = Vector3.up.y;
                Vector3 vector33 = Vector3.up;
                Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real7, y = real8, z = real6 }, new Vector3 { x = real9, y = real10, z = real2 });
                if (tr == null)
                {
                    float real11 = quaternion1.w;
                    float real12 = quaternion1.z;
                    float real13 = quaternion1.y;
                    float real14 = quaternion1.x;
                }
                else
                {
                    float real15 = quaternion1.w;
                    float real16 = quaternion1.z;
                    float real17 = quaternion1.y;
                    float real18 = quaternion1.x;
                    float real19 = quaternion1.x;
                    float real20 = quaternion1.y;
                    float real21 = quaternion1.z;
                    float real22 = quaternion1.w;
                    tr.rotation = new Quaternion { x = real18, y = real17, z = real16, w = real15 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51C720 VA: 0x18051C720
    public MenuEnts() : base()
    {
        this.baseSpeed = 1.4f;
        {} return;
    }

    public partial class EntData
    {
        public GameObject obj; // 0x10
        public int dir; // 0x18
        public float speed; // 0x1c
        // RVA: 0x34A570 VA: 0x18034A570
        public EntData() : base()
        {
        }
    }
}
