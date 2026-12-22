// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4743

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class Tornado : MonoBehaviour
{
    public float force; // 0x20
    public Rigidbody rb; // 0x28
    [global::System.NonSerialized] public Vector3 desiredVelocity; // 0x30
    [global::System.NonSerialized] public float speed; // 0x3c
    [global::System.NonSerialized] public float actualSpeed; // 0x40
    [global::System.NonSerialized] public Vector3 lastPos; // 0x44
    public AudioSource audio; // 0x50
    [global::System.NonSerialized] public float defaultVolume; // 0x58
    [global::System.NonSerialized] public float startTime; // 0x5c
    [global::System.NonSerialized] public float stopTime; // 0x60
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x64
    [global::System.NonSerialized] public float scaleMultiplier; // 0x70
    [global::System.NonSerialized] public float fadeTime; // 0x74
    // RVA: 0x49EFE0 VA: 0x18049EFE0
    public void Start()
    {
        object obj3;
        if (this.rb == null)
        {
            obj3 = this.rb;
        }
        else
        {
            this.rb.isKinematic = true;
            if (this.audio == null)
            {
                obj3 = this.audio;
            }
            else
            {
                float real1 = this.audio.volume;
                this.defaultVolume = real1;
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.localScale;
                    float real2 = vector31.x;
                    float real3 = vector31.x;
                    float real4 = vector31.y;
                    float real5 = vector31.y;
                    this.defaultScale.x = real3;
                    this.defaultScale.y = real5;
                    float real6 = vector31.z;
                    this.defaultScale.z = real6;
                    Transform transform2 = this.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector32 = Vector3.zero;
                        float real7 = vector32.z;
                        float real8 = Vector3.zero.x;
                        float real9 = Vector3.zero.y;
                        Vector3 vector33 = Vector3.zero;
                        transform2.localScale = new Vector3 { x = real8, y = real9, z = real7 };
                        this.Invoke("Spawn", 1.0f);
                        float real10 = UnityEngine.Random.Range(0.5f, 4.0f);
                        this.scaleMultiplier = real10;
                        float real11 = real10 * this.defaultScale.x;
                        float real12 = real10 * this.defaultScale.y;
                        this.defaultScale.x = real11;
                        this.defaultScale.y = real12;
                        float real13 = real10 * this.defaultScale.z;
                        this.defaultScale.z = real13;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x49EE10 VA: 0x18049EE10
    public void Spawn()
    {
        object obj6;
        RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
        Vector3 vector31 = SpawnPositions.GetRandomSpawnPositionOnMap(999.0f);
        if (this.rb == null)
        {
            float real1 = vector31.z;
            float real2 = vector31.y;
            float real3 = vector31.x;
            obj6 = this.rb;
        }
        else
        {
            float real4 = vector31.z;
            float real5 = vector31.y;
            float real6 = vector31.x;
            float real7 = vector31.x;
            float real8 = vector31.y;
            this.rb.isKinematic = false;
            if (this.rb == null)
            {
                obj6 = this.rb;
            }
            else
            {
                float real9 = real4;
                this.rb.MovePosition(new Vector3 { x = real7, y = real8, z = real4 });
                if (this.audio == null)
                {
                    obj6 = this.audio;
                }
                else
                {
                    this.audio.volume = 0f;
                    if (this.audio == null)
                    {
                        obj6 = this.audio;
                    }
                    else
                    {
                        this.audio.Play();
                        Transform transform1 = this.transform;
                        if (transform1 != null)
                        {
                            Vector3 vector32 = Vector3.zero;
                            real9 = vector32.z;
                            float real10 = Vector3.zero.x;
                            float real11 = Vector3.zero.y;
                            Vector3 vector33 = Vector3.zero;
                            transform1.localScale = new Vector3 { x = real10, y = real11, z = real9 };
                            float real12 = UnityEngine.Random.Range(4.0f, 10.0f);
                            this.speed = real12;
                            this.FindNewDir();
                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                            this.startTime = MyTime.time;
                            float real13 = MyTime.time;
                            float real14 = UnityEngine.Random.Range(30.0f, 45.0f);
                            this.stopTime = real14 + real13;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x49E890 VA: 0x18049E890
    public void FindNewDir()
    {
        Vector3 vector31 = UnityEngine.Random.insideUnitSphere;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        vector31 = VectorExtensions.XZVector(new Vector3 { x = real2, y = real3, z = real4 });
        real1 = vector31.z;
        float real7 = vector31.x;
        float real8 = vector31.y;
        float real9 = vector31.z;
        float real10 = vector31.x;
        float real11 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real7, y = real8, z = real9 };
        vector31 = vector32.normalized;
        this.actualSpeed = 5.0f;
        float real12 = vector31.x;
        float real13 = this.speed * vector31.x;
        float real14 = vector31.y;
        float real15 = this.speed * vector31.y;
        this.desiredVelocity.x = real13;
        this.desiredVelocity.y = real15;
        float real16 = vector31.z;
        float real17 = this.speed * vector31.z;
        this.desiredVelocity.z = real17;
    }
    // RVA: 0x49F140 VA: 0x18049F140
    public void Update()
    {
        float real5;
        float real6;
        float real7;
        object obj12;
        float real14;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = this.fadeTime + this.startTime;
        if ((real1 > MyTime.time) != false)
        {
            goto L_18049f2ff;
        }
        L_18049f2fe:
        float real2 = MyTime.time;
        float real3 = this.stopTime - this.fadeTime;
        if (((real2) > (real3)) == false)
        {
            float real4 = MyTime.time;
            if (((real4) >= (this.stopTime)) == false)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            Vector3 vector31 = SpawnPositions.GetRandomSpawnPositionOnMap(999.0f);
            if (this.rb == null)
            {
                real5 = vector31.z;
                real6 = vector31.y;
                real7 = vector31.x;
                obj12 = this.rb;
            }
            else
            {
                float real8 = vector31.z;
                float real9 = vector31.y;
                float real10 = vector31.x;
                float real11 = vector31.x;
                float real12 = vector31.y;
                this.rb.isKinematic = false;
                if (this.rb == null)
                {
                    obj12 = this.rb;
                }
                else
                {
                    real14 = real8;
                    this.rb.MovePosition(new Vector3 { x = real11, y = real12, z = real8 });
                    if (this.audio == null)
                    {
                        obj12 = this.audio;
                    }
                    else
                    {
                        this.audio.volume = 0f;
                        if (this.audio == null)
                        {
                            obj12 = this.audio;
                        }
                        else
                        {
                            this.audio.Play();
                            Transform transform1 = this.transform;
                            if (transform1 != null)
                            {
                                Vector3 vector32 = Vector3.zero;
                                real14 = vector32.z;
                                float real15 = Vector3.zero.x;
                                float real16 = Vector3.zero.y;
                                Vector3 vector33 = Vector3.zero;
                                transform1.localScale = new Vector3 { x = real15, y = real16, z = real14 };
                                float real17 = UnityEngine.Random.Range(4.0f, 10.0f);
                                this.speed = real17;
                                this.FindNewDir();
                                this.startTime = MyTime.time;
                                float real18 = MyTime.time;
                                float real19 = UnityEngine.Random.Range(30.0f, 45.0f);
                                this.stopTime = real19 + real18;
                                return;
                            }
                        }
                    }
                }
            }
        }
        else
        {
            float real20 = this.stopTime - this.fadeTime;
            float real21 = (MyTime.time - (this.stopTime - this.fadeTime)) / this.fadeTime;
            Transform transform2 = this.transform;
            float real22 = (0f > real21) == true ? 0.0f : (real21 > 1.0f) == true ? 1.0f : real21;
            float real23 = (Vector3.zero.x - this.defaultScale.x) * real22 + this.defaultScale.x;
            float real24 = (Vector3.zero.y - this.defaultScale.y) * real22 + this.defaultScale.y;
            float real25 = (Vector3.zero.z - this.defaultScale.z) * real22 + this.defaultScale.z;
            if (transform2 == null)
            {
                float real26 = this.defaultScale.x;
            }
            else
            {
                real14 = real25;
                float real28 = this.defaultScale.x;
                float real29 = (Vector3.zero.x - this.defaultScale.x) * real22 + this.defaultScale.x;
                float real30 = (Vector3.zero.x - this.defaultScale.x) * real22 + this.defaultScale.x;
                float real31 = Vector3.zero.y;
                float real32 = Vector3.zero.z;
                transform2.localScale = new Vector3 { x = real29, y = real24, z = real25 };
                float real33 = (0f > real21) == true ? 0f : ((real21) > (1.0f)) == false ? real21 : 1.0f;
                if (this.audio == null)
                {
                    obj12 = this.audio;
                }
                else
                {
                    this.audio.volume = (0f - this.defaultVolume) * real33 + this.defaultVolume;
                    float real34 = MyTime.time;
                    if (((real34) >= (this.stopTime)) == false)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                    Vector3 vector34 = SpawnPositions.GetRandomSpawnPositionOnMap(999.0f);
                    if (this.rb == null)
                    {
                        real5 = vector34.z;
                        real6 = vector34.y;
                        real7 = vector34.x;
                        obj12 = this.rb;
                    }
                    else
                    {
                        float real35 = vector34.z;
                        float real36 = vector34.y;
                        float real37 = vector34.x;
                        float real38 = vector34.x;
                        float real39 = vector34.y;
                        this.rb.isKinematic = false;
                        if (this.rb == null)
                        {
                            obj12 = this.rb;
                        }
                        else
                        {
                            real14 = real35;
                            this.rb.MovePosition(new Vector3 { x = real38, y = real39, z = real35 });
                            if (this.audio == null)
                            {
                                obj12 = this.audio;
                            }
                            else
                            {
                                this.audio.volume = 0f;
                                if (this.audio == null)
                                {
                                    obj12 = this.audio;
                                }
                                else
                                {
                                    this.audio.Play();
                                    Transform transform3 = this.transform;
                                    if (transform3 != null)
                                    {
                                        Vector3 vector35 = Vector3.zero;
                                        real14 = vector35.z;
                                        float real40 = Vector3.zero.x;
                                        float real41 = Vector3.zero.y;
                                        Vector3 vector36 = Vector3.zero;
                                        transform3.localScale = new Vector3 { x = real40, y = real41, z = real14 };
                                        float real42 = UnityEngine.Random.Range(4.0f, 10.0f);
                                        this.speed = real42;
                                        this.FindNewDir();
                                        this.startTime = MyTime.time;
                                        float real43 = MyTime.time;
                                        float real44 = UnityEngine.Random.Range(30.0f, 45.0f);
                                        this.stopTime = real44 + real43;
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
        L_18049f2ff:
        float real45 = (MyTime.time - this.startTime) / this.fadeTime;
        Transform transform4 = this.transform;
        Vector3 vector37 = Vector3.zero;
        float real46 = Vector3.zero.y;
        float real47 = Vector3.zero.z;
        float real48 = (0f > real45) == true ? 0f : (real45 > 1.0f) == true ? 1.0f : real45;
        float real49 = (this.defaultScale.x - vector37.x) * real48 + vector37.x;
        float real50 = (this.defaultScale.y - Vector3.zero.y) * real48 + real46;
        float real51 = (this.defaultScale.z - Vector3.zero.z) * real48 + real47;
        if (transform4 == null)
        {
            real6 = Vector3.zero.y;
            real7 = Vector3.zero.x;
        }
        else
        {
            real14 = real51;
            transform4.localScale = new Vector3 { x = real49, y = real50, z = real51 };
            float real52 = (0f > real45) == true ? 0f : ((real45) > (1.0f)) == false ? real45 : 1.0f;
            if (this.audio == null)
            {
                obj12 = this.audio;
            }
            else
            {
                this.audio.volume = (this.defaultVolume - 0f) * real52 + 0f;
                goto L_18049f2fe;
            }
        }
        L_18049f300:
        throw new NullReferenceException();
    }
    // RVA: 0x49E920 VA: 0x18049E920
    public void FixedUpdate()
    {
        float real7;
        float real8;
        object obj23;
        float real9;
        float real10;
        object obj34;
        if (this.rb != null)
        {
            goto L_18049ee06;
        }
        object obj17 = this.rb;
        L_18049ee05:
        throw new NullReferenceException();
        L_18049ee06:
        if (this.rb.isKinematic)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        if ((0f >= MyTime.fixedDeltaTime) == true)
        {
            return;
        }
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.x;
        float real5 = vector31.y;
        Transform transform2 = this.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.position;
        if (GameManager.Instance == null)
        {
            float real6 = vector31.z;
            real7 = vector31.y;
            real8 = vector31.x;
            obj17 = GameManager.Instance;
            obj23 = vector31.x;
            real9 = (Vector3.up * 10.0f).x + vector31.x;
            real10 = Vector3.up.y * 10.0f + vector31.y;
            float real11 = Vector3.up.z * 10.0f + vector31.z;
            throw new NullReferenceException();
        }
        float real12 = vector31.z;
        float real13 = vector31.y;
        float real14 = vector31.x;
        float real15 = this.scaleMultiplier;
        float real16 = (Vector3.up * 10.0f).x + vector31.x;
        float real17 = (Vector3.up * 10.0f).y;
        float real18 = (Vector3.up * 10.0f).z;
        float real19 = Vector3.up.y * 10.0f + vector31.y;
        float real20 = Vector3.up.z * 10.0f + vector31.z;
        int num1 = ((int)(GameManager.Instance.whatIsPlayer));
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        float real21 = real16;
        float real22 = real19;
        float real23 = real20;
        if (Physics.CheckCapsule(new Vector3 { x = real2, y = real3, z = real1 }, new Vector3 { x = real16, y = real19, z = real20 }, real15 * 4.0f, num1))
        {
            object obj26;
            object obj29;
            float real25;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = Vector3.up;
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                real7 = Vector3.up.y;
                real8 = Vector3.up.x;
                obj29 = myPlayer1.playerMovement.rb;
                real25 = this.force;
                obj23 = vector32 * this.force;
                real9 = Vector3.up.y * this.force;
                real10 = Vector3.up.z * this.force;
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement == null)
            {
                real7 = Vector3.up.y;
                real8 = Vector3.up.x;
                obj26 = myPlayer2.playerMovement;
                obj29 = myPlayer1.playerMovement.rb;
                real25 = this.force;
                obj23 = vector32 * this.force;
                real9 = Vector3.up.y * this.force;
                real10 = Vector3.up.z * this.force;
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement.rb == null)
            {
                real7 = Vector3.up.y;
                real8 = Vector3.up.x;
                obj26 = myPlayer2.playerMovement;
                obj29 = myPlayer1.playerMovement.rb;
                obj17 = myPlayer2.playerMovement.rb;
                real25 = this.force;
                obj23 = vector32 * this.force;
                real9 = Vector3.up.y * this.force;
                real10 = Vector3.up.z * this.force;
                throw new NullReferenceException();
            }
            float real26 = Vector3.up.y;
            float real27 = Vector3.up.x;
            Rigidbody rigidbody1 = myPlayer1.playerMovement.rb;
            Vector3 vector33 = vector32 * this.force;
            float real28 = Vector3.up.y * this.force;
            float real29 = Vector3.up.z * this.force;
            Vector3 vector34 = Vector3.up;
            float real30 = myPlayer2.playerMovement.rb.mass;
            if (rigidbody1 == null)
            {
                throw new NullReferenceException();
            }
            real21 = (vector33 * real30).x;
            real22 = real28 * real30;
            real23 = real29 * real30;
            float real31 = (vector33 * real30).x;
            rigidbody1.AddForce(new Vector3 { x = real31, y = real28 * real30, z = real29 * real30 }, ForceMode.Acceleration);
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer3.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            myPlayer3.playerMovement.TouchingTornado();
        }
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        Rigidbody rigidbody2 = this.rb;
        float real32 = this.desiredVelocity.x;
        vector31 = this.rb.velocity;
        real21 = real32;
        real22 = vector31.y;
        real23 = this.desiredVelocity.z;
        float real33 = vector31.x;
        float real34 = vector31.y;
        float real35 = vector31.z;
        rigidbody2.velocity = new Vector3 { x = real32, y = real34, z = real23 };
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        float real36 = this.actualSpeed;
        vector31 = this.rb.position;
        float real37 = vector31.y - this.lastPos.y;
        real21 = vector31.x - this.lastPos.x;
        float real38 = vector31.z - this.lastPos.z;
        real22 = real37;
        real23 = real38;
        float real39 = vector31.x;
        float real40 = vector31.y;
        float real41 = vector31.z;
        Vector3 vector35 = new Vector3 { x = real21, y = real37, z = real38 };
        float real42 = vector35.magnitude;
        float real43 = (real42 / MyTime.fixedDeltaTime - real36) * 0.1f + real36;
        this.actualSpeed = real43;
        if ((2.5f > real43) != false)
        {
            this.FindNewDir();
        }
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        vector31 = this.rb.position;
        float real44 = vector31.x;
        float real45 = vector31.x;
        float real46 = vector31.y;
        float real47 = vector31.y;
        this.lastPos.x = real45;
        this.lastPos.y = real47;
        float real48 = vector31.z;
        this.lastPos.z = real48;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnDrawGizmosSelected()
    {
    }
    // RVA: 0x49F680 VA: 0x18049F680
    public Tornado() : base()
    {
        this.force = 0.85f;
        this.speed = 5.0f;
        this.actualSpeed = 5.0f;
        this.fadeTime = 2.0f;
        {} return;
    }
}
