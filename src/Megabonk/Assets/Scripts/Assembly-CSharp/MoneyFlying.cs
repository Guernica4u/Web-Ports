// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4754

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MoneyFlying : MonoBehaviour
{
    public static int maxMoneyObjects; // static @0x0
    public int value; // 0x20
    [global::System.NonSerialized] public bool pickedUp; // 0x24
    [global::System.NonSerialized] public Transform target; // 0x28
    [global::System.NonSerialized] public float speed; // 0x30
    public ParticleSystem ps; // 0x38
    public Color colorTier1; // 0x40
    public Color colorTier2; // 0x50
    public Color colorTier3; // 0x60
    [global::System.NonSerialized] public float currentSize; // 0x70
    [global::System.NonSerialized] public Vector3 randomDir; // 0x74
    [global::System.NonSerialized] public float rndSpeed; // 0x80
    [global::System.NonSerialized] public float rndMaxSpeed; // 0x84
    [global::System.NonSerialized] public float rndTime; // 0x88
    [global::System.NonSerialized] public Vector3 lastPosition; // 0x8c
    // RVA: 0x4D3E50 VA: 0x1804D3E50
    public void Set(int value, Vector3 pos)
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
                    float real7 = pos.x;
                    float real8 = pos.y;
                    this.lastPosition.x = real7;
                    this.lastPosition.y = real8;
                    float real9 = pos.z;
                    this.lastPosition.z = real9;
                    this.value = value;
                    this.pickedUp = false;
                    this.speed = -20.0f;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        Transform transform2 = myPlayer1.transform;
                        this.target = transform2;
                        Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
                        real2 = vector31.x + Vector3.up.x;
                        float real10 = vector31.y + Vector3.up.y;
                        real1 = vector31.z + Vector3.up.z;
                        float real11 = vector31.x + Vector3.up.x;
                        float real12 = vector31.y + Vector3.up.y;
                        float real13 = vector31.z + Vector3.up.z;
                        Vector3 vector32 = new Vector3 { x = real2, y = real10, z = real1 };
                        Vector3 vector33 = vector32.normalized;
                        float real14 = vector33.x;
                        float real15 = vector33.x;
                        float real16 = vector33.y;
                        float real17 = vector33.y;
                        this.randomDir.x = real15;
                        this.randomDir.y = real17;
                        float real18 = vector33.z;
                        this.randomDir.z = real18;
                        this.rndSpeed = this.rndMaxSpeed;
                        this.rndTime = 0.0f;
                        this.RefreshVisuals(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4D3740 VA: 0x1804D3740
    public void AddValue(int value)
    {
        this.value = this.value + value;
        this.RefreshVisuals(); return;
    }
    // RVA: 0x4D3CA0 VA: 0x1804D3CA0
    public void RefreshVisuals()
    {
        float real1;
        Color color2;
        object obj11;
        int num1 = this.value;
        Color color1 = this.colorTier1;
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int[] intArray1 = MoneyUtility.moneyTiers;
        if (intArray1 != null)
        {
            goto L_1804d3e43;
        }
        L_1804d3e3c:
        throw new NullReferenceException();
        L_1804d3e43:
        if (!(unchecked((uint)(MoneyUtility.moneyTiers.Length)) <= 0))
        {
            goto L_1804d3e45;
        }
        L_1804d3e42:
        throw new IndexOutOfRangeException();
        L_1804d3e45:
        int num2 = MoneyUtility.moneyTiers[0x0];
        if (num1 >= num2)
        {
            real1 = 1.0f;
            color2 = this.colorTier3;
        }
        else
        {
            int num3 = this.value;
            int[] intArray2 = MoneyUtility.moneyTiers;
            if (intArray2 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(MoneyUtility.moneyTiers.Length)) <= 1)
            {
                throw new IndexOutOfRangeException();
            }
            int num4 = MoneyUtility.moneyTiers[0x1];
            if (num3 < num4)
            {
                real1 = 0.4f;
                color2 = color1;
            }
            else
            {
                real1 = 0.8f;
                color2 = this.colorTier2;
            }
        }
        if (!(float.IsNaN(real1) || float.IsNaN(this.currentSize)))
        {
            if (real1 == this.currentSize || float.IsNaN(real1) || float.IsNaN(this.currentSize))
            {
                return;
            }
        }
        if (this.ps == null)
        {
            throw new NullReferenceException();
        }
        Color color3 = color2;
        this.ps.startColor = color2;
        if (this.ps == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.ps.transform;
        float real2 = (real1 * Vector3.one).x;
        float real3 = real1 * Vector3.one.y;
        float real4 = real1 * Vector3.one.z;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Color color4 = color3;
        color3.r = real2;
        float real7 = color4.a;
        transform1.localScale = new Vector3 { x = color3.r, y = real3, z = real4 };
        this.currentSize = real1;
    }
    // RVA: 0x4D4030 VA: 0x1804D4030
    public void Update()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.lastPosition.x = real2;
            this.lastPosition.y = real4;
            float real5 = vector31.z;
            this.lastPosition.z = real5;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                vector31 = transform2.position;
                if (this.target == null)
                {
                    float real6 = vector31.z;
                    float real7 = vector31.y;
                    float real8 = vector31.x;
                    Transform transform3 = this.target;
                }
                else
                {
                    float real9 = vector31.z;
                    float real10 = vector31.y;
                    float real11 = vector31.x;
                    vector31 = this.target.position;
                    float real12 = vector31.x;
                    float real13 = vector31.y;
                    float real14 = vector31.z;
                    Transform transform4 = this.transform;
                    if (transform4 != null)
                    {
                        Vector3 vector32 = transform4.position;
                        float real15 = real12 - vector32.x;
                        float real16 = real13 - vector32.y;
                        float real17 = real14 - vector32.z;
                        float real18 = real12 - vector32.x;
                        float real19 = real13 - vector32.y;
                        float real20 = real14 - vector32.z;
                        float real21 = vector32.x;
                        float real22 = vector32.y;
                        float real23 = vector32.z;
                        Vector3 vector33 = new Vector3 { x = real15, y = real16, z = real17 };
                        vector32 = vector33.normalized;
                        float real24 = vector32.z;
                        float real25 = vector32.y;
                        float real26 = vector32.x;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real27 = MyTime.deltaTime;
                        real15 = real26 * MyTime.deltaTime * this.speed + real11;
                        real16 = real25 * real27 * this.speed + real10;
                        real17 = real24 * real27 * this.speed + real9;
                        float real28 = real26 * MyTime.deltaTime * this.speed + real11;
                        float real29 = real25 * real27 * this.speed + real10;
                        float real30 = real24 * real27 * this.speed + real9;
                        transform2.position = new Vector3 { x = real15, y = real16, z = real17 };
                        float real31 = MyTime.finalSwarmTimer;
                        float real33;
                        float real32;
                        if (((real31) > (10.0f)) == false)
                        {
                            real32 = 50.0f;
                            real33 = 2.0f;
                        }
                        else
                        {
                            real32 = 150.0f;
                            real33 = 4.0f;
                        }
                        if ((real32 > this.speed) != false)
                        {
                            float real34;
                            if (1 != 0)
                            {
                                real34 = this.speed;
                            }
                            else
                            {
                                float real35 = this.speed;
                                real34 = real35;
                            }
                            float real36 = real33 * MyTime.deltaTime;
                            float real37 = (0f > real36) == true ? 0f : ((real36) > (1.0f)) == false ? real36 : 1.0f;
                            this.speed = (real32 - real34) * real37 + real34;
                        }
                        if (((1.0f) > (this.rndTime)) == false)
                        {
                            return;
                        }
                        float real38 = this.rndTime;
                        float real39 = Time.deltaTime;
                        this.rndTime = real39 + real38;
                        float real40 = Easing.OutCirc(real39 + real38);
                        float real41 = (0f > real40) == true ? 0f : ((real40) > (1.0f)) == false ? real40 : 1.0f;
                        this.rndSpeed = (0f - this.rndMaxSpeed) * real41 + this.rndMaxSpeed;
                        float real42 = this.randomDir.x;
                        float real43 = this.randomDir.y;
                        float real44 = this.randomDir.z;
                        float real45 = MyTime.deltaTime;
                        float real46 = real42 * MyTime.deltaTime * this.rndSpeed;
                        float real47 = real43 * real45 * this.rndSpeed;
                        float real48 = real44 * real45 * this.rndSpeed;
                        Transform transform5 = this.transform;
                        if (transform5 != null)
                        {
                            vector32 = transform5.position;
                            real15 = real46 + vector32.x;
                            real16 = real47 + vector32.y;
                            real17 = real48 + vector32.z;
                            float real49 = real46 + vector32.x;
                            float real50 = real47 + vector32.y;
                            float real51 = real48 + vector32.z;
                            float real52 = vector32.x;
                            float real53 = vector32.y;
                            float real54 = vector32.z;
                            transform5.position = new Vector3 { x = real15, y = real16, z = real17 };
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D38F0 VA: 0x1804D38F0
    public void FixedUpdate()
    {
        unsafe
        {
            if (this.pickedUp)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.finalSwarmTimer;
            float real2 = ((real1) > (10.0f)) == false ? 0.25f : 2.0f;
            if (this.target == null)
            {
                Transform transform1 = this.target;
            }
            else
            {
                object obj14;
                Vector3 vector31 = this.target.position;
                float real3 = vector31.z;
                float real4 = this.lastPosition.z;
                float real5 = vector31.x;
                float real6 = vector31.y;
                float real7 = this.lastPosition.x;
                float real8 = this.lastPosition.y;
                float real9 = vector31.x;
                float real10 = vector31.y;
                Transform transform2 = this.transform;
                if (transform2 == null)
                {
                    obj14 = this.lastPosition.x;
                }
                else
                {
                    object obj18;
                    vector31 = transform2.position;
                    var obj15 = this.lastPosition.x;
                    float real12 = vector31.z;
                    float real14 = vector31.x;
                    float real15 = vector31.y;
                    float real16 = vector31.z;
                    float real17 = vector31.x;
                    float real18 = vector31.y;
                    float real19 = (this).DistancePointToSegment(new Vector3 { x = real5, y = real6, z = real3 }, new Vector3 { x = real7, y = real8, z = real4 }, new Vector3 { x = real14, y = real15, z = real16 });
                    if ((real2 >= real19) == false)
                    {
                        return;
                    }
                    if (AudioManager.Instance == null)
                    {
                        obj18 = AudioManager.Instance;
                        obj14 = this.lastPosition.x;
                    }
                    else
                    {
                        AudioManager.Instance.PlayGold();
                        if (GameManager.Instance == null)
                        {
                            obj18 = GameManager.Instance;
                            obj14 = this.lastPosition.x;
                        }
                        else
                        {
                            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
                            if (playerInventory1 == null)
                            {
                                obj14 = this.lastPosition.x;
                            }
                            else
                            {
                                int num2 = this.value;
                                playerInventory1.ChangeGold(num2);
                                GameObject gameObject1 = this.gameObject;
                                if (gameObject1 == null)
                                {
                                    obj14 = this.lastPosition.x;
                                }
                                else
                                {
                                    gameObject1.SetActive(false);
                                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                                    PoolManager poolManager1 = PoolManager.Instance;
                                    if (poolManager1 == null)
                                    {
                                        obj14 = this.lastPosition.x;
                                    }
                                    else
                                    {
                                        ObjectPool<GameObject> objectPool11 = poolManager1.goldPool;
                                        GameObject gameObject2 = this.gameObject;
                                        if (objectPool11 == null)
                                        {
                                            obj14 = this.lastPosition.x;
                                        }
                                        else
                                        {
                                            object obj24 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject2));
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4D3750 VA: 0x1804D3750
    public float DistancePointToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        float real9;
        float real10;
        float real1 = (b.x - a.x) * (b.x - a.x);
        float real2 = (b.z - a.z) * (b.z - a.z);
        float real3 = ((p.y - a.y) * (b.y - a.y) + (p.x - a.x) * (b.x - a.x) + (p.z - a.z) * (b.z - a.z)) / ((b.y - a.y) * (b.y - a.y) + (b.x - a.x) * (b.x - a.x) + real2);
        float real4 = (b.y - a.y) * (b.y - a.y) + (b.x - a.x) * (b.x - a.x) + (b.z - a.z) * (b.z - a.z);
        float real5 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
        float real6 = (b.y - a.y) * real5 + a.y;
        float real7 = (b.z - a.z) * real5 + a.z;
        float real8 = (b.x - a.x) * real5 + a.x;
        float real11;
        if (1 != 0)
        {
            real9 = p.y - ((b.y - a.y) * real5 + a.y);
            real10 = p.x - ((b.x - a.x) * real5 + a.x);
            real11 = p.z - ((b.z - a.z) * real5 + a.z);
        }
        else
        {
            float real12 = (b.y - a.y) * real5 + a.y;
            float real13 = (b.z - a.z) * real5 + a.z;
            float real14 = p.y - ((b.y - a.y) * real5 + a.y);
            float real15 = p.x - ((b.x - a.x) * real5 + a.x);
            float real16 = p.z - ((b.z - a.z) * real5 + a.z);
            float real17 = (b.x - a.x) * real5 + a.x;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            real9 = real14;
            real10 = real15;
            real11 = real16;
        }
        double real18 = (double)(real9 * real9 + real10 * real10 + real11 * real11);
        float real19 = (0f > real18) == true ? (float)(Math.Sqrt(real18)) : (float)(Math.Sqrt(real18));
        return real19;
    }
    // RVA: 0x4D3B70 VA: 0x1804D3B70
    public void Pickup()
    {
        object obj3;
        if (AudioManager.Instance == null)
        {
            obj3 = AudioManager.Instance;
        }
        else
        {
            AudioManager.Instance.PlayGold();
            if (GameManager.Instance == null)
            {
                obj3 = GameManager.Instance;
            }
            else
            {
                PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
                if (playerInventory1 != null)
                {
                    int num1 = this.value;
                    playerInventory1.ChangeGold(num1);
                    GameObject gameObject1 = this.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false);
                        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                        PoolManager poolManager1 = PoolManager.Instance;
                        if (poolManager1 != null)
                        {
                            ObjectPool<GameObject> objectPool11 = poolManager1.goldPool;
                            GameObject gameObject2 = this.gameObject;
                            if (objectPool11 != null)
                            {
                                objectPool11.Release(gameObject2); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D4440 VA: 0x1804D4440
    public MoneyFlying() : base()
    {
        this.value = 1;
        this.rndMaxSpeed = 40.0f;
        {} return;
    }
    // RVA: 0x4D4400 VA: 0x1804D4400
    static MoneyFlying()
    {
        MoneyFlying.maxMoneyObjects = 30;
    }
}
