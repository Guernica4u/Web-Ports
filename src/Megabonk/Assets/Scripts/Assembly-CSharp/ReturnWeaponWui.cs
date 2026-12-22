// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5181

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ReturnWeaponWui : MonoBehaviour
{
    public RawImage icon; // 0x20
    [global::System.NonSerialized] public Transform target; // 0x28
    [global::System.NonSerialized] public Vector3 targetOffset; // 0x30
    [global::System.NonSerialized] public float scale; // 0x3c
    [global::System.NonSerialized] public bool useScaleDown; // 0x40
    [global::System.NonSerialized] public int phase; // 0x44
    [global::System.NonSerialized] public float timer; // 0x48
    [global::System.NonSerialized] public float moveUpTimer; // 0x4c
    [global::System.NonSerialized] public float moveUpTime; // 0x50
    [global::System.NonSerialized] public float floatAbovePlayerHeadTime; // 0x54
    [global::System.NonSerialized] public float scaleDownTime; // 0x58
    // RVA: 0x38DBB0 VA: 0x18038DBB0
    public void Set(UnlockableBase unlockable)
    {
        unsafe
        {
            if (unlockable != null)
            {
                RawImage rawImage1 = this.icon;
                Texture texture1 = unlockable.GetIcon();
                if (rawImage1 != null)
                {
                    rawImage1.texture = texture1;
                    Transform transform1 = this.transform;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        Transform transform2 = myPlayer1.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector31 = transform2.position;
                            if (transform1 == null)
                            {
                                float real1 = vector31.z;
                                float real2 = vector31.y;
                                float real3 = vector31.x;
                            }
                            else
                            {
                                float real4 = vector31.z;
                                float real5 = vector31.z;
                                float real6 = vector31.y;
                                float real7 = vector31.x;
                                float real8 = vector31.x;
                                float real9 = vector31.y;
                                transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
                                Transform transform3 = this.transform;
                                if (transform3 != null)
                                {
                                    Vector3 vector32 = Vector3.zero;
                                    real4 = vector32.z;
                                    float real10 = Vector3.zero.x;
                                    float real11 = Vector3.zero.y;
                                    Vector3 vector33 = Vector3.zero;
                                    transform3.localScale = new Vector3 { x = real10, y = real11, z = real4 };
                                    this.scale = 1.5f;
                                    { this.timer = default; this.moveUpTimer = default; }
                                    this.moveUpTime = (0.75f < this.floatAbovePlayerHeadTime ? 0.75f : this.floatAbovePlayerHeadTime);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x38DD40 VA: 0x18038DD40
    public void Update()
    {
        float real22;
        float real23;
        float real24;
        float real28;
        float real29;
        float real30;
        float real35;
        int num1 = this.phase;
        if (num1 == 0)
        {
            Transform transform1 = this.transform;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.localScale;
                Vector3 vector32 = Vector3.one;
                float real2 = vector31.z;
                float real3 = this.scale * Vector3.one.y;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = this.scale * Vector3.one.z;
                float real7 = (this.scale * vector32).x;
                float real8 = Vector3.one.x;
                float real9 = Vector3.one.y;
                Vector3 vector33 = Vector3.one;
                float real10 = Time.deltaTime;
                float real11 = (0f > real10 * 4.0f) == true ? 0f : ((real10 * 4.0f) > (1.0f)) == false ? real10 * 4.0f : 1.0f;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = (real7 - real4) * real11 + real4, y = (real3 - real5) * real11 + real5, z = (real6 - real2) * real11 + real2 };
                    float real16 = this.timer;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real17 = MyTime.deltaTime / this.floatAbovePlayerHeadTime + real16;
                    float real18 = (0f > real17) == true ? 0f : ((real17) > (1.0f)) == false ? real17 : 1.0f;
                    this.timer = real18;
                    float real19 = MyTime.deltaTime / this.moveUpTime + this.moveUpTimer;
                    float real20 = (0f > real19) == true ? 0f : ((real19) > (1.0f)) == false ? real19 : 1.0f;
                    this.moveUpTimer = real20;
                    float real21 = Easing.InOutCirc(real20);
                    Transform transform3 = this.transform;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        Transform transform4 = myPlayer1.transform;
                        if (transform4 != null)
                        {
                            vector31 = transform4.position;
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 == null)
                            {
                                real22 = vector31.z;
                                real23 = vector31.y;
                                real24 = vector31.x;
                            }
                            else
                            {
                                float real25 = (myPlayer2.height * Vector3.up * real21).x + vector31.x;
                                float real26 = myPlayer2.height * Vector3.up.y * real21 + vector31.y;
                                float real27 = myPlayer2.height * Vector3.up.z * real21 + vector31.z;
                                if (transform3 == null)
                                {
                                    real22 = vector31.z;
                                    real23 = vector31.y;
                                    real24 = vector31.x;
                                    real28 = vector31.y;
                                    real29 = vector31.z;
                                    real30 = vector31.x;
                                }
                                else
                                {
                                    float real31 = vector31.y;
                                    float real32 = vector31.z;
                                    float real33 = myPlayer2.height * Vector3.up.z * real21 + vector31.z;
                                    float real34 = vector31.x;
                                    transform3.position = new Vector3 { x = real25, y = real26, z = real27 };
                                    if (((this.timer) >= (1.0f)) == false)
                                    {
                                        real35 = this.timer;
                                    }
                                    else
                                    {
                                        this.phase += 1;
                                        float real36 = this.timer;
                                        this.timer = 0.0f;
                                    }
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        else
        {
            if (this.phase != 1)
            {
                return;
            }
            float real37 = this.timer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real38 = MyTime.deltaTime / this.scaleDownTime + real37;
            float real39 = (0f > real38) == true ? 0f : ((real38) > (1.0f)) == false ? real38 : 1.0f;
            this.timer = real39;
            float real40 = Easing.InOutCirc(real39);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 != null)
            {
                Transform transform5 = myPlayer3.transform;
                if (transform5 != null)
                {
                    Vector3 vector34 = transform5.position;
                    MyPlayer myPlayer4 = MyPlayer.Instance;
                    if (myPlayer4 == null)
                    {
                        real22 = vector34.z;
                        real23 = vector34.y;
                        real24 = vector34.x;
                    }
                    else
                    {
                        MyPlayer myPlayer5 = MyPlayer.Instance;
                        if (myPlayer5 == null)
                        {
                            real22 = vector34.z;
                            real23 = vector34.y;
                            real24 = vector34.x;
                            real28 = vector34.x;
                            real29 = vector34.y;
                            float real41 = vector34.z;
                            float real42 = (myPlayer4.height * Vector3.up).x + vector34.x;
                            float real43 = myPlayer4.height * Vector3.up.y + vector34.y;
                            real30 = myPlayer4.height * Vector3.up.z + vector34.z;
                        }
                        else
                        {
                            float real44 = vector34.z;
                            float real45 = vector34.y;
                            float real46 = vector34.x;
                            float real47 = (myPlayer4.height * Vector3.up).x + vector34.x;
                            float real48 = myPlayer4.height * Vector3.up.y + vector34.y;
                            float real49 = myPlayer4.height * Vector3.up.z + vector34.z;
                            Transform transform6 = myPlayer5.transform;
                            if (transform6 != null)
                            {
                                vector34 = transform6.position;
                                float real50 = vector34.x;
                                float real51 = vector34.y;
                                float real52 = vector34.z;
                                Transform transform7 = this.transform;
                                float real53 = (0f > real40) == true ? 0f : ((real40) > (1.0f)) == false ? real40 : 1.0f;
                                if (transform7 != null)
                                {
                                    transform7.position = new Vector3 { x = (real50 - real47) * real53 + real47, y = (real51 - real48) * real53 + real48, z = (real52 - real49) * real53 + real49 };
                                    Transform transform8 = this.transform;
                                    Transform transform9 = this.transform;
                                    if (transform9 != null)
                                    {
                                        vector34 = transform9.localScale;
                                        float real57 = vector34.z;
                                        float real58 = vector34.y;
                                        float real59 = vector34.x;
                                        float real60 = Vector3.zero.z;
                                        Vector3 vector35 = Vector3.zero;
                                        float real61 = Vector3.zero.y;
                                        float real62 = Time.deltaTime;
                                        float real63 = (0f > real62 * 4.0f) == true ? 0f : ((real62 * 4.0f) > (1.0f)) == false ? real62 * 4.0f : 1.0f;
                                        if (transform8 != null)
                                        {
                                            float real66 = (vector35.x - real59) * real63 + real59;
                                            transform8.localScale = new Vector3 { x = real66, y = (real61 - real58) * real63 + real58, z = (real60 - real57) * real63 + real57 };
                                            if (((this.timer) >= (1.0f)) == false)
                                            {
                                                real35 = this.timer;
                                                return;
                                            }
                                            GameObject gameObject1 = this.gameObject;
                                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                            UnityEngine.Object.Destroy(gameObject1);
                                            return;
                                        }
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
    // RVA: 0x38E450 VA: 0x18038E450
    public ReturnWeaponWui() : base()
    {
        this.floatAbovePlayerHeadTime = 1.5f;
        this.scaleDownTime = 1.0f;
        {} return;
    }
}
