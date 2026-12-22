// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4755

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SilverFlying : MonoBehaviour
{
    [global::System.NonSerialized] public bool pickedUp; // 0x20
    [global::System.NonSerialized] public Transform target; // 0x28
    [global::System.NonSerialized] public float speed; // 0x30
    [global::System.NonSerialized] public Vector3 randomDir; // 0x34
    [global::System.NonSerialized] public float rndSpeed; // 0x40
    [global::System.NonSerialized] public float rndMaxSpeed; // 0x44
    [global::System.NonSerialized] public float rndTime; // 0x48
    // RVA: 0x4D8000 VA: 0x1804D8000
    public void Set(Vector3 pos)
    {
        unsafe
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    float real1 = pos.z;
                    float real2 = pos.x;
                    float real3 = pos.x;
                    float real4 = pos.y;
                    float real5 = pos.x;
                    float real6 = pos.y;
                    transform1.position = new Vector3 { x = real3, y = real4, z = real1 };
                    this.speed = -20.0f;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        Transform transform2 = myPlayer1.transform;
                        this.target = transform2;
                        this.pickedUp = false;
                        Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
                        real2 = vector31.x + Vector3.up.x;
                        float real7 = vector31.y + Vector3.up.y;
                        real1 = vector31.z + Vector3.up.z;
                        float real8 = vector31.x + Vector3.up.x;
                        float real9 = vector31.y + Vector3.up.y;
                        float real10 = vector31.z + Vector3.up.z;
                        Vector3 vector32 = new Vector3 { x = real2, y = real7, z = real1 };
                        Vector3 vector33 = vector32.normalized;
                        float real11 = vector33.x;
                        float real12 = vector33.x;
                        float real13 = vector33.y;
                        float real14 = vector33.y;
                        this.randomDir.x = real12;
                        this.randomDir.y = real14;
                        float real15 = vector33.z;
                        this.randomDir.z = real15;
                        this.rndSpeed = this.rndMaxSpeed;
                        this.rndTime = 0.0f;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4D81A0 VA: 0x1804D81A0
    public void Update()
    {
        Transform transform1 = this.target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            return;
        }
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            Vector3 vector31 = transform2.position;
            if (this.target == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                Transform transform3 = this.target;
            }
            else
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                vector31 = this.target.position;
                float real7 = vector31.x;
                float real8 = vector31.y;
                float real9 = vector31.z;
                Transform transform4 = this.transform;
                if (transform4 != null)
                {
                    Vector3 vector32 = transform4.position;
                    float real10 = real7 - vector32.x;
                    float real11 = real8 - vector32.y;
                    float real12 = real9 - vector32.z;
                    float real13 = real7 - vector32.x;
                    float real14 = real8 - vector32.y;
                    float real15 = real9 - vector32.z;
                    float real16 = vector32.x;
                    float real17 = vector32.y;
                    float real18 = vector32.z;
                    Vector3 vector33 = new Vector3 { x = real10, y = real11, z = real12 };
                    vector32 = vector33.normalized;
                    float real19 = vector32.z;
                    float real20 = vector32.y;
                    float real21 = vector32.x;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real22 = MyTime.deltaTime;
                    real10 = real21 * MyTime.deltaTime * this.speed + real6;
                    real11 = real20 * real22 * this.speed + real5;
                    real12 = real19 * real22 * this.speed + real4;
                    float real23 = real21 * MyTime.deltaTime * this.speed + real6;
                    float real24 = real20 * real22 * this.speed + real5;
                    float real25 = real19 * real22 * this.speed + real4;
                    transform2.position = new Vector3 { x = real10, y = real11, z = real12 };
                    if ((49.0f > this.speed) != false)
                    {
                        float real26 = this.speed;
                        float real27 = MyTime.deltaTime + MyTime.deltaTime;
                        float real28 = (0f > real27) == true ? 0f : ((real27) > (1.0f)) == false ? real27 : 1.0f;
                        this.speed = (50.0f - real26) * real28 + real26;
                    }
                    if (((1.0f) > (this.rndTime)) == false)
                    {
                        return;
                    }
                    float real29 = this.rndTime;
                    float real30 = Time.deltaTime;
                    this.rndTime = real30 + real29;
                    float real31 = Easing.OutCirc(real30 + real29);
                    float real32 = (0f > real31) == true ? 0f : ((real31) > (1.0f)) == false ? real31 : 1.0f;
                    this.rndSpeed = (0f - this.rndMaxSpeed) * real32 + this.rndMaxSpeed;
                    float real33 = this.randomDir.x;
                    float real34 = this.randomDir.y;
                    float real35 = this.randomDir.z;
                    float real36 = MyTime.deltaTime;
                    float real37 = real33 * MyTime.deltaTime * this.rndSpeed;
                    float real38 = real34 * real36 * this.rndSpeed;
                    float real39 = real35 * real36 * this.rndSpeed;
                    Transform transform5 = this.transform;
                    if (transform5 != null)
                    {
                        vector32 = transform5.position;
                        real10 = real37 + vector32.x;
                        real11 = real38 + vector32.y;
                        real12 = real39 + vector32.z;
                        float real40 = real37 + vector32.x;
                        float real41 = real38 + vector32.y;
                        float real42 = real39 + vector32.z;
                        float real43 = vector32.x;
                        float real44 = vector32.y;
                        float real45 = vector32.z;
                        transform5.position = new Vector3 { x = real10, y = real11, z = real12 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D7CC0 VA: 0x1804D7CC0
    public void FixedUpdate()
    {
        if (this.pickedUp)
        {
            return;
        }
        if (this.target != null)
        {
            goto L_1804d7eaa;
        }
        Transform transform1 = this.target;
        L_1804d7ea9:
        throw new NullReferenceException();
        L_1804d7eaa:
        Vector3 vector31 = this.target.position;
        float real1 = vector31.y;
        float real2 = vector31.x;
        float real3 = vector31.z;
        Transform transform2 = this.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.position;
        float real4 = (real2 - vector31.x) * (real2 - vector31.x);
        float real5 = (real3 - vector31.z) * (real3 - vector31.z);
        float real6 = (real1 - vector31.y) * (real1 - vector31.y) + real4 + real5;
        if (((0.5f) > (real6)) == false)
        {
            float real7 = vector31.z;
            float real8 = vector31.y;
            float real9 = vector31.x;
        }
        else
        {
            object obj12;
            if (AudioManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            float real13 = vector31.z;
            float real14 = vector31.y;
            float real15 = vector31.x;
            float real16 = (real1 - vector31.y) * (real1 - vector31.y) + (real2 - vector31.x) * (real2 - vector31.x) + (real3 - vector31.z) * (real3 - vector31.z);
            float real17 = (real2 - vector31.x) * (real2 - vector31.x);
            float real18 = (real3 - vector31.z) * (real3 - vector31.z);
            AudioManager.Instance.PlaySilver();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            myPlayer1.inventory.AddSilver(1);
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 == null)
            {
                throw new NullReferenceException();
            }
            ObjectPool<GameObject> objectPool11 = poolManager1.silverPool;
            GameObject gameObject1 = this.gameObject;
            if (objectPool11 == null)
            {
                throw new NullReferenceException();
            }
            object obj17 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
            GameObject gameObject2 = this.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(false);
        }
    }
    // RVA: 0x4D7EB0 VA: 0x1804D7EB0
    public void Pickup()
    {
        object obj3;
        if (AudioManager.Instance == null)
        {
            obj3 = AudioManager.Instance;
        }
        else
        {
            AudioManager.Instance.PlaySilver();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    obj3 = myPlayer1.inventory;
                }
                else
                {
                    myPlayer1.inventory.AddSilver(1);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        ObjectPool<GameObject> objectPool11 = poolManager1.silverPool;
                        GameObject gameObject1 = this.gameObject;
                        if (objectPool11 != null)
                        {
                            object obj8 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
                            GameObject gameObject2 = this.gameObject;
                            if (gameObject2 != null)
                            {
                                gameObject2.SetActive(false); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D8530 VA: 0x1804D8530
    public SilverFlying() : base()
    {
        this.rndMaxSpeed = 40.0f;
        {} return;
    }
}
