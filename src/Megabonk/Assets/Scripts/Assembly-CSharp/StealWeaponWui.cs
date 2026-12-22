// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5182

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

public partial class StealWeaponWui : MonoBehaviour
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
    [global::System.NonSerialized] public float moveTime; // 0x58
    // RVA: 0x390850 VA: 0x180390850
    public void Set(UnlockableBase unlockable, Transform target, Vector3 targetOffset, float hoverTime, float moveTime, float scale, bool useScaleDown = false)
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
                    this.target = target;
                    float real1 = targetOffset.x;
                    float real2 = targetOffset.y;
                    this.targetOffset.x = real1;
                    this.targetOffset.y = real2;
                    float real3 = targetOffset.z;
                    this.targetOffset.z = real3;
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
                                float real4 = vector31.z;
                                float real5 = vector31.y;
                                float real6 = vector31.x;
                            }
                            else
                            {
                                float real7 = vector31.z;
                                float real8 = vector31.z;
                                float real9 = vector31.y;
                                float real10 = vector31.x;
                                float real11 = vector31.x;
                                float real12 = vector31.y;
                                transform1.position = new Vector3 { x = real10, y = real9, z = real8 };
                                Transform transform3 = this.transform;
                                if (transform3 != null)
                                {
                                    Vector3 vector32 = Vector3.zero;
                                    real7 = vector32.z;
                                    float real13 = Vector3.zero.x;
                                    float real14 = Vector3.zero.y;
                                    Vector3 vector33 = Vector3.zero;
                                    transform3.localScale = new Vector3 { x = real13, y = real14, z = real7 };
                                    this.useScaleDown = useScaleDown;
                                    { this.timer = default; this.moveUpTimer = default; }
                                    this.scale = scale;
                                    this.floatAbovePlayerHeadTime = hoverTime;
                                    this.moveUpTime = (0.75f < hoverTime ? 0.75f : hoverTime);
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
    // RVA: 0x390A20 VA: 0x180390A20
    public void Update()
    {
        float real22;
        float real23;
        float real24;
        float real28;
        float real29;
        object obj31;
        float real34;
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
                float real3 = Vector3.one.z * this.scale;
                float real4 = vector31.x;
                float real5 = vector31.y;
                Vector3 vector33 = vector32 * this.scale;
                float real6 = Vector3.one.y * this.scale;
                float real7 = Vector3.one.x;
                float real8 = Vector3.one.y;
                Vector3 vector34 = Vector3.one;
                float real9 = Time.deltaTime;
                float real10 = (0f > real9 * 4.0f) == true ? 0f : ((real9 * 4.0f) > (1.0f)) == false ? real9 * 4.0f : 1.0f;
                if (transform1 != null)
                {
                    float real15 = (vector33.x - real4) * real10 + real4;
                    transform1.localScale = new Vector3 { x = real15, y = (real6 - real5) * real10 + real5, z = (real3 - real2) * real10 + real2 };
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
                                    obj31 = vector31.x;
                                }
                                else
                                {
                                    float real30 = vector31.y;
                                    float real31 = vector31.z;
                                    float real32 = myPlayer2.height * Vector3.up.z * real21 + vector31.z;
                                    float real33 = vector31.x;
                                    transform3.position = new Vector3 { x = real25, y = real26, z = real27 };
                                    if (((this.timer) >= (1.0f)) == false)
                                    {
                                        real34 = this.timer;
                                    }
                                    else
                                    {
                                        this.phase += 1;
                                        float real35 = this.timer;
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
            float real36 = this.timer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real37 = MyTime.deltaTime / this.moveTime + real36;
            float real38 = (0f > real37) == true ? 0f : ((real37) > (1.0f)) == false ? real37 : 1.0f;
            this.timer = real38;
            float real39 = Easing.InOutQuad(real38);
            Transform transform5 = this.transform;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 != null)
            {
                Transform transform6 = myPlayer3.transform;
                if (transform6 != null)
                {
                    Vector3 vector35 = transform6.position;
                    MyPlayer myPlayer4 = MyPlayer.Instance;
                    if (myPlayer4 == null)
                    {
                        real22 = vector35.z;
                        real23 = vector35.y;
                        real24 = vector35.x;
                    }
                    else if (this.target == null)
                    {
                        real22 = vector35.z;
                        real23 = vector35.y;
                        real24 = vector35.x;
                        var obj37 = this.target;
                        real28 = (myPlayer4.height * Vector3.up).x + vector35.x;
                        real29 = myPlayer4.height * Vector3.up.y + vector35.y;
                        float real40 = vector35.y;
                        float real41 = vector35.z;
                        obj31 = myPlayer4.height * Vector3.up.z + vector35.z;
                    }
                    else
                    {
                        float real42 = vector35.z;
                        float real43 = vector35.y;
                        float real44 = vector35.x;
                        float real45 = (myPlayer4.height * Vector3.up).x + vector35.x;
                        float real46 = myPlayer4.height * Vector3.up.y + vector35.y;
                        float real47 = myPlayer4.height * Vector3.up.z + vector35.z;
                        vector35 = this.target.position;
                        float real48 = (0f > real39) == true ? 0f : (real39 > 1.0f) == true ? 1.0f : real39;
                        float real49 = (this.targetOffset.x + vector35.x - real45) * real48 + real45;
                        float real50 = (vector35.y + this.targetOffset.y - real46) * real48 + real46;
                        float real51 = (vector35.z + this.targetOffset.z - real47) * real48 + real47;
                        if (transform5 == null)
                        {
                            real22 = vector35.z;
                            real23 = vector35.y;
                            real24 = vector35.x;
                        }
                        else
                        {
                            transform5.position = new Vector3 { x = real49, y = real50, z = real51 };
                            Transform transform7 = this.transform;
                            Vector3 vector36 = Vector3.one;
                            float real52 = Vector3.one.y * this.scale;
                            float real53 = Vector3.one.z * this.scale;
                            float real54 = (0f > real39) == true ? 0f : ((real39) > (1.0f)) == false ? real39 : 1.0f;
                            Vector3 vector37 = (Vector3.zero - vector36 * this.scale) * real54 + vector36 * this.scale;
                            float real55 = (Vector3.zero.y - Vector3.one.y * this.scale) * real54 + real52;
                            float real56 = (Vector3.zero.z - Vector3.one.z * this.scale) * real54 + real53;
                            if (transform7 == null)
                            {
                                real23 = Vector3.one.y;
                                real24 = Vector3.one.x;
                                obj31 = vector36 * this.scale;
                            }
                            else
                            {
                                Vector3 vector38 = vector36 * this.scale;
                                float real57 = ((Vector3.zero - vector36 * this.scale) * real54).x + (vector36 * this.scale).x;
                                Vector3 vector39 = (Vector3.zero - vector36 * this.scale) * real54 + vector36 * this.scale;
                                transform7.localScale = new Vector3 { x = real57, y = real55, z = real56 };
                                if (((this.timer) >= (1.0f)) == false)
                                {
                                    real34 = this.timer;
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
        throw new NullReferenceException();
    }
    // RVA: 0x391110 VA: 0x180391110
    public StealWeaponWui() : base()
    {
        this.floatAbovePlayerHeadTime = 1.0f;
        this.moveTime = 1.0f;
        {} return;
    }
}
