// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4688

using Assets.Scripts.Actors.Player;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AegisRenderer : MonoBehaviour
{
    public GameObject prefab; // 0x20
    [global::System.NonSerialized] public List<GameObject> prefabs; // 0x28
    public float forwardOffset; // 0x30
    [global::System.NonSerialized] public bool inited; // 0x34
    [global::System.NonSerialized] public int maxAmount; // 0x38
    // RVA: 0x34AF10 VA: 0x18034AF10
    public void TryInit()
    {
        if (this.inited)
        {
            return;
        }
        this.inited = true;
        if (this.prefabs == null)
        {
            throw new NullReferenceException();
        }
        global::WebPort.Raw.Add(this.prefabs, this.prefab); return;
    }
    // RVA: 0x34AAD0 VA: 0x18034AAD0
    public void SetAmount(int amount)
    {
        object obj26;
        int num1 = this.maxAmount;
        int num2 = ((amount < num1) ? amount : num1);
        if (!(this.inited))
        {
            goto L_18034af06;
        }
        L_18034abd3:
        this.HideAll();
        if (!(num2 <= 0))
        {
            goto L_18034af08;
        }
        return;
        L_18034af08:
        int num3 = 0;
        while (true)
        {
            if (this.prefabs == null)
            {
                var obj19 = this.prefabs;
                break;
            }
            if (num3 < global::WebPort.Raw.L(this.prefabs)._size)
            {
                List<GameObject> list11 = this.prefabs;
            }
            else
            {
                List<GameObject> list12 = this.prefabs;
                GameObject gameObject1 = this.prefab;
                Transform transform1 = this.transform;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
                object obj25 = (global::WebPort.Raw.Add(list12, gameObject2));
            }
            if (this.prefabs == null)
            {
                obj26 = this.prefabs;
                break;
            }
            GameObject gameObject3 = this.prefabs[num3];
            if (gameObject3 == null)
            {
                break;
            }
            gameObject3.SetActive(true);
            if (!(num3 + 1 < num2))
            {
                goto L_18034ac8b;
            }
            num3 += 1;
        }
        L_18034af05:
        throw new NullReferenceException();
        goto L_18034af07;
        L_18034af06:
        this.inited = true;
        if (this.prefabs == null)
        {
            throw new NullReferenceException();
        }
        object obj28 = (global::WebPort.Raw.Add(this.prefabs, this.prefab));
        goto L_18034abd3;
        L_18034af07:
        L_18034ac8b:
        int num4 = num2;
        int num5 = 0;
        float real1 = (float)(num2);
        float real2 = 0f;
        float real3 = 3.5f;
        float real4 = 360.0f / (float)(num2);
        float real5 = 0.017453292f;
        do
        {
            float real7;
            float real28;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                break;
            }
            float real6 = (this.forwardOffset > real2) == false ? myPlayer1.width * real3 : this.forwardOffset;
            if (this.prefabs == null)
            {
                obj26 = this.prefabs;
                real7 = this.forwardOffset;
                break;
            }
            GameObject gameObject4 = this.prefabs[num5];
            if (gameObject4 == null)
            {
                break;
            }
            Transform transform2 = gameObject4.transform;
            float real8 = (float)(num5) * real4 * real5;
            Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = (float)(num5) * real4 * real5, z = 0.0f });
            Vector3 vector31 = Vector3.forward;
            float real10 = vector31.z;
            float real11 = quaternion1.w;
            float real12 = quaternion1.z;
            float real13 = quaternion1.y;
            float real14 = quaternion1.x;
            float real15 = quaternion1.x;
            float real16 = quaternion1.y;
            float real17 = quaternion1.z;
            float real18 = quaternion1.w;
            float real19 = quaternion1.x;
            float real20 = quaternion1.y;
            float real21 = quaternion1.z;
            float real22 = quaternion1.w;
            float real23 = Vector3.forward.x;
            float real24 = Vector3.forward.y;
            Vector3 vector32 = Vector3.forward;
            Vector3 vector33 = new Quaternion { x = real19, y = real20, z = real21, w = real22 } * new Vector3 { x = real23, y = real24, z = real10 };
            if (transform2 == null)
            {
                float real25 = vector33.z;
                float real26 = vector33.y;
                float real27 = vector33.x;
                real28 = (float)(num5) * real4 * real5;
                real7 = real6 * vector33.x;
                float real29 = real6 * vector33.y;
                float real30 = real6 * vector33.z;
                break;
            }
            float real31 = real6 * vector33.x;
            float real32 = real6 * vector33.y;
            float real33 = real6 * vector33.z;
            float real34 = vector33.z;
            float real35 = vector33.y;
            float real36 = vector33.x;
            float real37 = real6 * vector33.z;
            transform2.localPosition = new Vector3 { x = real31, y = real32, z = real33 };
            if (this.prefabs == null)
            {
                real28 = (float)(num5) * real4 * real5;
                obj26 = this.prefabs;
                break;
            }
            GameObject gameObject5 = this.prefabs[num5];
            if (gameObject5 == null)
            {
                real28 = (float)(num5) * real4 * real5;
                break;
            }
            Transform transform3 = gameObject5.transform;
            float real38 = (float)(num5) * real4 * real5;
            Quaternion quaternion2 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = (float)(num5) * real4 * real5, z = 0.0f });
            if (transform3 == null)
            {
                float real40 = quaternion2.w;
                float real41 = quaternion2.z;
                float real42 = quaternion2.y;
                float real43 = quaternion2.x;
                float real44 = (float)(num5) * real4 * real5;
                real28 = (float)(num5) * real4 * real5;
                break;
            }
            float real45 = quaternion2.w;
            float real46 = quaternion2.z;
            float real47 = quaternion2.y;
            float real48 = quaternion2.x;
            float real49 = quaternion2.x;
            float real50 = quaternion2.y;
            float real51 = quaternion2.z;
            float real52 = quaternion2.w;
            transform3.localRotation = new Quaternion { x = real48, y = real47, z = real46, w = real45 };
            if (!(num5 + 1 < num4))
            {
                float real53 = (float)(num5) * real4 * real5;
                return;
            }
            float real54 = (float)(num5) * real4 * real5;
            num5 += 1;
        }
        while (true);
        throw new NullReferenceException();
    }
    // RVA: 0x34A9D0 VA: 0x18034A9D0
    public void HideAll()
    {
        if (this.prefabs == null)
        {
            throw new NullReferenceException();
        }
        List<GameObject>.Enumerator list11 = this.prefabs.GetEnumerator();
        List<GameObject>.Enumerator list12 = list11;
        long num1 = 0;
        object obj4 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.SetActive(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
        return;
        L_18034aabd:
        throw new NullReferenceException();
    }
    // RVA: 0x34AF70 VA: 0x18034AF70
    public AegisRenderer() : base()
    {
        List<GameObject> list11 = new List<GameObject>();
        this.prefabs = list11;
        this.maxAmount = 30;
        {} return;
    }
}
