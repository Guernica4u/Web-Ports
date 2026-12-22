// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4679

using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class ShrineSpawnAnimation : MonoBehaviour
{
    public float offset; // 0x20
    [global::System.NonSerialized] public float moveOverTime; // 0x24
    public ShakePreset shakePreset; // 0x28
    [global::System.NonSerialized] public Vector3 fromPos; // 0x30
    [global::System.NonSerialized] public Vector3 toPos; // 0x3c
    [global::System.NonSerialized] public bool started; // 0x48
    [global::System.NonSerialized] public float timer; // 0x4c
    // RVA: 0x35FE60 VA: 0x18035FE60
    public void Activate()
    {
        this.started = true;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            gameObject1.SetActive(true);
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                Vector3 vector32 = Vector3.down;
                float real1 = (this.offset * vector32).x + vector31.x;
                float real2 = this.offset * Vector3.down.y + vector31.y;
                float real3 = this.offset * Vector3.down.z + vector31.z;
                float real7 = vector31.z;
                float real8 = vector31.x;
                float real9 = vector31.y;
                float real10 = Vector3.down.x;
                float real11 = Vector3.down.y;
                Vector3 vector33 = Vector3.down;
                transform1.position = new Vector3 { x = real1, y = real2, z = real3 };
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.position;
                    float real12 = vector31.x;
                    float real13 = vector31.x;
                    float real14 = vector31.y;
                    float real15 = vector31.y;
                    this.fromPos.x = real13;
                    this.fromPos.y = real15;
                    float real16 = vector31.z;
                    this.fromPos.z = real16;
                    Transform transform3 = this.transform;
                    if (transform3 != null)
                    {
                        vector31 = transform3.position;
                        Vector3 vector34 = Vector3.up;
                        float real17 = vector31.x;
                        float real18 = Vector3.up.x;
                        float real19 = (this.offset * vector34).x + vector31.x;
                        float real20 = vector31.y;
                        float real21 = this.offset * Vector3.up.y + vector31.y;
                        float real22 = Vector3.up.y;
                        this.toPos.x = real19;
                        this.toPos.y = real21;
                        float real23 = vector31.z;
                        float real24 = this.offset * Vector3.up.z + vector31.z;
                        this.toPos.z = real24;
                        if (PlayerCamera.Instance == null)
                        {
                            var obj18 = PlayerCamera.Instance;
                        }
                        else
                        {
                            Shaker shaker1 = PlayerCamera.Instance.shaker;
                            if (shaker1 != null)
                            {
                                shaker1.Shake(this.shakePreset, 0); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3600A0 VA: 0x1803600A0
    public void FixedUpdate()
    {
        if (!(this.started))
        {
            return;
        }
        if ((this.timer >= this.moveOverTime) == true)
        {
            float real1 = this.timer;
            return;
        }
        float real2 = this.timer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = real2 + MyTime.fixedDeltaTime;
        this.timer = real3;
        if ((real3 > this.moveOverTime) != false)
        {
            this.timer = this.moveOverTime;
            var obj17 = this.moveOverTime;
        }
        float real4 = this.timer / this.moveOverTime;
        Transform transform1 = this.transform;
        float real5 = this.fromPos.x;
        float real6 = this.fromPos.y;
        float real7 = this.fromPos.z;
        float real8 = this.toPos.x;
        float real9 = this.toPos.y;
        float real10 = this.toPos.z;
        float real11 = Easing.OutCirc(real4);
        float real12 = (0f > real11) == true ? 0f : ((real11) > (1.0f)) == false ? real11 : 1.0f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.position = new Vector3 { x = (real8 - real5) * real12 + real5, y = (real9 - real6) * real12 + real6, z = (real10 - real7) * real12 + real7 };
    }
    // RVA: 0x360260 VA: 0x180360260
    public ShrineSpawnAnimation() : base()
    {
        this.moveOverTime = 3.0f;
        {} return;
    }
}
