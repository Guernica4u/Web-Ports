using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4968

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ObjectiveArrow : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 offset; // 0x20
    public Transform tutorialArrow; // 0x30
    public RectTransform canvasRect; // 0x38
    [global::System.NonSerialized] public Transform __field_target; // 0x40
    [global::System.NonSerialized] public float hideAtDistance; // 0x48
    [global::System.NonSerialized] public float timeout; // 0x4c
    [global::System.NonSerialized] public float targetAtTime; // 0x50
    [global::System.NonSerialized] public float minTime; // 0x54
    [global::System.NonSerialized] public float scaleMultiplier; // 0x58
    [global::System.NonSerialized] public Vector3 targetSize; // 0x5c
    [global::System.NonSerialized] public Vector3 fromScale; // 0x68
    [global::System.NonSerialized] public float timer; // 0x74
    [global::System.NonSerialized] public float scaleTime; // 0x78
    public Transform target
    {
        // RVA: 0x53F1E0 VA: 0x18053F1E0
        get
        {
            return this.__field_target;
        }
        // RVA: 0x53F1F0 VA: 0x18053F1F0
        set
        {
            this.__field_target = value;
        }
    }
    // RVA: 0x53E2B0 VA: 0x18053E2B0
    public void Awake()
    {
        Transform transform1;
        if (this.tutorialArrow == null)
        {
            transform1 = this.tutorialArrow;
        }
        else
        {
            Transform transform2 = this.tutorialArrow.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = Vector3.zero;
                float real1 = vector31.z;
                float real2 = Vector3.zero.x;
                float real3 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform2.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                this.targetSize.x = Vector3.zero.x;
                this.targetSize.y = Vector3.zero.y;
                float real4 = Vector3.zero.z;
                Vector3 vector33 = Vector3.zero;
                this.targetSize.z = real4;
                if (this.tutorialArrow == null)
                {
                    transform1 = this.tutorialArrow;
                }
                else
                {
                    GameObject gameObject1 = this.tutorialArrow.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53E530 VA: 0x18053E530
    public void SetTarget(Transform t, Vector3 offset, float hideAtDistance, float timeout, float scaleMultiplier = 1.0f)
    {
        Transform transform1;
        this.__field_target = t;
        float real1 = offset.x;
        float real2 = offset.y;
        this.offset.x = real1;
        this.offset.y = real2;
        this.timeout = timeout;
        this.hideAtDistance = hideAtDistance;
        this.scaleMultiplier = scaleMultiplier;
        float real3 = offset.z;
        this.offset.z = real3;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.targetAtTime = MyTime.time;
        if (this.tutorialArrow == null)
        {
            transform1 = this.tutorialArrow;
        }
        else
        {
            GameObject gameObject1 = this.tutorialArrow.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                Vector3 vector31 = Vector3.one;
                this.targetSize.x = vector31.x;
                this.targetSize.y = vector31.y;
                float real4 = vector31.z;
                this.targetSize.z = real4;
                if (this.tutorialArrow == null)
                {
                    transform1 = this.tutorialArrow;
                }
                else
                {
                    Transform transform2 = this.tutorialArrow.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector32 = transform2.localScale;
                        float real5 = vector32.x;
                        float real6 = vector32.x;
                        float real7 = vector32.y;
                        float real8 = vector32.y;
                        this.fromScale.x = real6;
                        this.fromScale.y = real8;
                        float real9 = vector32.z;
                        this.fromScale.z = real9;
                        this.timer = 0.0f;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53E3A0 VA: 0x18053E3A0
    public void ClearTarget()
    {
        this.__field_target = null;
        this.Hide(); return;
    }
    // RVA: 0x53E690 VA: 0x18053E690
    public void Show()
    {
        Transform transform1;
        if (this.tutorialArrow == null)
        {
            transform1 = this.tutorialArrow;
        }
        else
        {
            GameObject gameObject1 = this.tutorialArrow.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                Vector3 vector31 = Vector3.one;
                this.targetSize.x = vector31.x;
                this.targetSize.y = vector31.y;
                float real1 = vector31.z;
                this.targetSize.z = real1;
                if (this.tutorialArrow == null)
                {
                    transform1 = this.tutorialArrow;
                }
                else
                {
                    Transform transform2 = this.tutorialArrow.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector32 = transform2.localScale;
                        float real2 = vector32.x;
                        float real3 = vector32.x;
                        float real4 = vector32.y;
                        float real5 = vector32.y;
                        this.fromScale.x = real3;
                        this.fromScale.y = real5;
                        float real6 = vector32.z;
                        this.fromScale.z = real6;
                        this.timer = 0.0f;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53E3D0 VA: 0x18053E3D0
    public void Hide()
    {
        this.targetSize.x = Vector3.zero.x;
        this.targetSize.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        this.targetSize.z = real1;
        if (this.tutorialArrow == null)
        {
            Transform transform1 = this.tutorialArrow;
        }
        else
        {
            Transform transform2 = this.tutorialArrow.transform;
            if (transform2 != null)
            {
                Vector3 vector32 = transform2.localScale;
                float real2 = vector32.x;
                float real3 = vector32.x;
                float real4 = vector32.y;
                float real5 = vector32.y;
                this.fromScale.x = real3;
                this.fromScale.y = real5;
                float real6 = vector32.z;
                this.fromScale.z = real6;
                this.timer = 0.0f;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53E460 VA: 0x18053E460
    public bool IsHidden()
    {
        if (this.tutorialArrow == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.tutorialArrow.localScale;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real4 = (double)(real2 * real2 + real3 * real3 + real1 * real1);
        double real5 = (0f > real4) == true ? Math.Sqrt(real4) : Math.Sqrt(real4);
        return (0.001f > (float)(real5)) == true;
    }
    // RVA: 0x53E9E0 VA: 0x18053E9E0
    public void UpdateSize()
    {
        if ((this.timer >= 1.0f) == true)
        {
            float real1 = this.timer;
            return;
        }
        float real2 = this.timer;
        float real3 = Time.deltaTime;
        float real4 = real3 / this.scaleTime + real2;
        this.timer = real4;
        if (this.tutorialArrow == null)
        {
            Transform transform1 = this.tutorialArrow;
        }
        else
        {
            Transform transform2 = this.tutorialArrow.transform;
            float real5 = (0f > this.timer) == true ? 0f : ((this.timer) > (1.0f)) == false ? this.timer : 1.0f;
            float real6 = ((this.targetSize.x - this.fromScale.x) * real5 + this.fromScale.x) * this.scaleMultiplier;
            float real7 = ((this.targetSize.y - this.fromScale.y) * real5 + this.fromScale.y) * this.scaleMultiplier;
            float real8 = ((this.targetSize.z - this.fromScale.z) * real5 + this.fromScale.z) * this.scaleMultiplier;
            if (transform2 == null)
            {
                float real9 = this.scaleMultiplier;
                float real10 = this.fromScale.x;
                float real11 = this.fromScale.y;
            }
            else
            {
                float real15 = this.fromScale.y;
                transform2.localScale = new Vector3 { x = real6, y = real7, z = real8 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53EAE0 VA: 0x18053EAE0
    public void Update()
    {
        Transform transform4;
        object obj12;
        float real8;
        if ((this.timer >= 1.0f) != true)
        {
            goto L_18053ec11;
        }
        float real1 = this.timer;
        L_18053ec10:
        Transform transform1 = this.__field_target;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (transform1 != null);
        if (this.__field_target != null)
        {
            this.TargetFollowItem();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real9 = MyTime.time;
            float real10 = this.targetAtTime + this.timeout;
            if (((real9) >= (real10)) != false)
            {
                this.Hide();
            }
            Transform transform2 = this.__field_target;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.position;
                float real11 = vector31.z;
                float real12 = vector31.y;
                float real13 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    Transform transform3 = myPlayer1.transform;
                    if (transform3 != null)
                    {
                        float real17;
                        float real18;
                        vector31 = transform3.position;
                        float real19;
                        if (1 != 0)
                        {
                            float real14 = vector31.z;
                            float real15 = vector31.y;
                            float real16 = vector31.x;
                            real17 = real12 - vector31.y;
                            real18 = real13 - vector31.x;
                            real19 = real11 - vector31.z;
                        }
                        else
                        {
                            float real20 = vector31.z;
                            float real21 = vector31.y;
                            float real22 = vector31.x;
                            float real23 = real12 - vector31.y;
                            float real24 = real13 - vector31.x;
                            float real25 = real11 - vector31.z;
                            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                            real17 = real23;
                            real18 = real24;
                            real19 = real25;
                        }
                        double real26 = (double)(real17 * real17 + real18 * real18 + real19 * real19);
                        double real27 = (0f > real26) == true ? Math.Sqrt(real26) : Math.Sqrt(real26);
                        if (((this.hideAtDistance) > ((float)(real27))) == false)
                        {
                            float real28 = this.hideAtDistance;
                            float real29 = (float)(real27);
                            if (this.tutorialArrow == null)
                            {
                                transform4 = this.tutorialArrow;
                            }
                            else
                            {
                                Vector3 vector32 = this.tutorialArrow.localScale;
                                float real30 = vector32.z;
                                float real31 = vector32.y;
                                float real32 = vector32.x;
                                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                                double real33 = (double)(real31 * real31 + real32 * real32 + real30 * real30);
                                double real34 = (0f > real33) == true ? Math.Sqrt(real33) : Math.Sqrt(real33);
                                if (((0.001f) > ((float)(real34))) == false)
                                {
                                    float real35 = (float)(real34);
                                    return;
                                }
                                if (this.tutorialArrow == null)
                                {
                                    obj12 = this.tutorialArrow;
                                    real8 = (float)(real34);
                                }
                                else
                                {
                                    GameObject gameObject1 = this.tutorialArrow.gameObject;
                                    if (gameObject1 != null)
                                    {
                                        if (!(gameObject1.activeSelf))
                                        {
                                            return;
                                        }
                                        if (this.tutorialArrow == null)
                                        {
                                            obj12 = this.tutorialArrow;
                                        }
                                        else
                                        {
                                            GameObject gameObject2 = this.tutorialArrow.gameObject;
                                            if (gameObject2 != null)
                                            {
                                                gameObject2.SetActive(false);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            float real36 = MyTime.time;
                            float real37 = this.minTime + this.targetAtTime;
                            if (((real36) > (real37)) != false)
                            {
                                this.Hide();
                                if (this.tutorialArrow == null)
                                {
                                    transform4 = this.tutorialArrow;
                                }
                                else
                                {
                                    Vector3 vector33 = this.tutorialArrow.localScale;
                                    float real44 = vector33.z;
                                    float real45 = vector33.y;
                                    float real46 = vector33.x;
                                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                                    double real47 = (double)(real45 * real45 + real46 * real46 + real44 * real44);
                                    double real48 = (0f > real47) == true ? Math.Sqrt(real47) : Math.Sqrt(real47);
                                    if (((0.001f) > ((float)(real48))) == false)
                                    {
                                        float real49 = (float)(real48);
                                        return;
                                    }
                                    if (this.tutorialArrow == null)
                                    {
                                        obj12 = this.tutorialArrow;
                                        real8 = (float)(real48);
                                    }
                                    else
                                    {
                                        GameObject gameObject3 = this.tutorialArrow.gameObject;
                                        if (gameObject3 != null)
                                        {
                                            if (!(gameObject3.activeSelf))
                                            {
                                                return;
                                            }
                                            if (this.tutorialArrow == null)
                                            {
                                                obj12 = this.tutorialArrow;
                                            }
                                            else
                                            {
                                                GameObject gameObject4 = this.tutorialArrow.gameObject;
                                                if (gameObject4 != null)
                                                {
                                                    gameObject4.SetActive(false);
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else if (this.tutorialArrow == null)
                            {
                                transform4 = this.tutorialArrow;
                            }
                            else
                            {
                                Vector3 vector34 = this.tutorialArrow.localScale;
                                float real38 = vector34.z;
                                float real39 = vector34.y;
                                float real40 = vector34.x;
                                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                                double real41 = (double)(real39 * real39 + real40 * real40 + real38 * real38);
                                double real42 = (0f > real41) == true ? Math.Sqrt(real41) : Math.Sqrt(real41);
                                if (((0.001f) > ((float)(real42))) == false)
                                {
                                    float real43 = (float)(real42);
                                    return;
                                }
                                if (this.tutorialArrow == null)
                                {
                                    obj12 = this.tutorialArrow;
                                    real8 = (float)(real42);
                                }
                                else
                                {
                                    GameObject gameObject5 = this.tutorialArrow.gameObject;
                                    if (gameObject5 != null)
                                    {
                                        if (!(gameObject5.activeSelf))
                                        {
                                            return;
                                        }
                                        if (this.tutorialArrow == null)
                                        {
                                            obj12 = this.tutorialArrow;
                                        }
                                        else
                                        {
                                            GameObject gameObject6 = this.tutorialArrow.gameObject;
                                            if (gameObject6 != null)
                                            {
                                                gameObject6.SetActive(false);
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
        }
        else if (this.tutorialArrow == null)
        {
            transform4 = this.tutorialArrow;
        }
        else
        {
            Vector3 vector35 = this.tutorialArrow.localScale;
            float real2 = vector35.z;
            float real3 = vector35.y;
            float real4 = vector35.x;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real5 = (double)(real3 * real3 + real4 * real4 + real2 * real2);
            double real6 = (0f > real5) == true ? Math.Sqrt(real5) : Math.Sqrt(real5);
            if (((0.001f) > ((float)(real6))) == false)
            {
                float real7 = (float)(real6);
                return;
            }
            if (this.tutorialArrow == null)
            {
                obj12 = this.tutorialArrow;
                real8 = (float)(real6);
            }
            else
            {
                GameObject gameObject7 = this.tutorialArrow.gameObject;
                if (gameObject7 != null)
                {
                    if (!(gameObject7.activeSelf))
                    {
                        return;
                    }
                    if (this.tutorialArrow == null)
                    {
                        obj12 = this.tutorialArrow;
                    }
                    else
                    {
                        GameObject gameObject8 = this.tutorialArrow.gameObject;
                        if (gameObject8 != null)
                        {
                            gameObject8.SetActive(false);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_18053ec11:
        float real50 = this.timer;
        float real51 = Time.deltaTime;
        float real52 = real51 / this.scaleTime + real50;
        this.timer = real52;
        if (this.tutorialArrow == null)
        {
            obj12 = this.tutorialArrow;
        }
        else
        {
            Transform transform5 = this.tutorialArrow.transform;
            float real53 = (0f > this.timer) == true ? 0f : ((this.timer) > (1.0f)) == false ? this.timer : 1.0f;
            float real54 = ((this.targetSize.x - this.fromScale.x) * real53 + this.fromScale.x) * this.scaleMultiplier;
            float real55 = ((this.targetSize.y - this.fromScale.y) * real53 + this.fromScale.y) * this.scaleMultiplier;
            float real56 = ((this.targetSize.z - this.fromScale.z) * real53 + this.fromScale.z) * this.scaleMultiplier;
            if (transform5 == null)
            {
                float real57 = this.scaleMultiplier;
                float real58 = this.fromScale.x;
                float real59 = this.fromScale.y;
                float real60 = this.fromScale.z;
            }
            else
            {
                float real64 = this.fromScale.y;
                float real65 = this.fromScale.z;
                transform5.localScale = new Vector3 { x = real54, y = real55, z = real56 };
                goto L_18053ec10;
            }
        }
        L_18053ec12:
        throw new NullReferenceException();
    }
    // RVA: 0x53E750 VA: 0x18053E750
    public void TargetFollowItem()
    {
        this.tutorialArrow.gameObject.SetActive(true);
        if (this.__field_target == null) return;
        Vector3 position = this.__field_target.position + this.offset;
        Vector3 world = this.calculateWorldPosition(position, Camera.main);
        Vector3 screen = Camera.main.WorldToScreenPoint(world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.canvasRect, screen, null, out Vector2 localPoint);
        Vector2 limit = this.canvasRect.sizeDelta * 0.5f * 0.85f;
        localPoint.x = Mathf.Clamp(localPoint.x, -limit.x, limit.x);
        localPoint.y = Mathf.Clamp(localPoint.y, -limit.y, limit.y);
        this.tutorialArrow.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
    }
    // RVA: 0x53EFD0 VA: 0x18053EFD0
    public Vector3 calculateWorldPosition(Vector3 position, Camera camera)
    {
        Vector3 __ret = default;
        if (camera != null)
        {
            goto L_18053f1d5;
        }
        L_18053f1d4:
        throw new NullReferenceException();
        L_18053f1d5:
        Transform transform1 = camera.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.forward;
        float real1 = vector31.x;
        float real2 = vector31.y;
        float real3 = vector31.z;
        Transform transform2 = camera.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.position;
        float real4 = position.x - vector31.x;
        float real5 = position.y - vector31.y;
        float real6 = position.z - vector31.z;
        float real7 = position.x - vector31.x;
        float real8 = position.y - vector31.y;
        float real9 = position.z - vector31.z;
        Vector3 vector32 = new Vector3 { x = real4, y = real5, z = real6 };
        Vector3 vector33 = vector32.normalized;
        float real10 = real2 * vector33.y + real1 * vector33.x + real3 * vector33.z;
        if (((0f) >= (real10)) == false)
        {
            float real11 = vector33.z;
            float real12 = vector33.y;
            float real13 = vector33.x;
            float real14 = real3 * vector33.z;
        }
        else
        {
            float real15 = vector33.z;
            float real16 = vector33.y;
            float real17 = vector33.x;
            Transform transform3 = camera.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            vector33 = transform3.position;
            float real18 = real7 - (real8 * real2 + real7 * real1 + real9 * real3) * real1 * 1.01f + vector33.x;
            float real19 = vector33.x;
            position.x = real18;
            float real20 = real8 - (real8 * real2 + real7 * real1 + real9 * real3) * real2 * 1.01f + vector33.y;
            float real21 = vector33.y;
            position.y = real20;
            float real22 = real9 - (real8 * real2 + real7 * real1 + real9 * real3) * real3 * 1.01f + vector33.z;
            float real23 = vector33.z;
            position.z = real22;
        }
        float real24 = position.x;
        float real25 = position.y;
        __ret.x = real24;
        __ret.y = real25;
        float real26 = position.z;
        __ret.z = real26;
        return __ret;
    }
    // RVA: 0x53EF30 VA: 0x18053EF30
    public ObjectiveArrow() : base()
    {
        this.minTime = 2.0f;
        this.targetSize.x = Vector3.one.x;
        this.targetSize.y = Vector3.one.y;
        float real1 = Vector3.one.z;
        this.targetSize.z = real1;
        this.fromScale.x = Vector3.zero.x;
        this.fromScale.y = Vector3.zero.y;
        float real2 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        this.fromScale.z = real2;
        this.scaleTime = 0.5f;
        {} return;
    }
}
