// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4752

using MilkShake;
using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class DungeonPressurePlate : MonoBehaviour
{
    [global::System.NonSerialized] public bool opened; // 0x20
    public GameObject blocker; // 0x28
    public AudioSource sfxPlate; // 0x30
    public AudioSource sfxBlocker; // 0x38
    public ShakePreset shakePreset; // 0x40
    [global::System.NonSerialized] public Vector3 startPos; // 0x48
    [global::System.NonSerialized] public Vector3 endPos; // 0x54
    [global::System.NonSerialized] public float progressTimer; // 0x60
    [global::System.NonSerialized] public float progressDuration; // 0x64
    // RVA: 0x4C3FC0 VA: 0x1804C3FC0
    public void OnTriggerEnter(Collider other)
    {
        if (this.opened)
        {
            return;
        }
        if (other != null)
        {
            GameObject gameObject1 = other.gameObject;
            if (gameObject1 != null)
            {
                int num1 = gameObject1.layer;
                int num2 = LayerMask.NameToLayer("Player");
                if (num1 != num2)
                {
                    return;
                }
                this.opened = true;
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    this.startPos.x = real2;
                    this.startPos.y = real4;
                    float real5 = vector31.z;
                    this.startPos.z = real5;
                    float real6 = (Vector3.down * 0.25f).x + this.startPos.x;
                    float real7 = Vector3.down.y * 0.25f + this.startPos.y;
                    float real8 = (Vector3.down * 0.25f).y;
                    this.endPos.x = real6;
                    this.endPos.y = real7;
                    float real9 = Vector3.down.z * 0.25f + this.startPos.z;
                    this.endPos.z = real9;
                    if (this.sfxPlate == null)
                    {
                        var obj12 = this.sfxPlate;
                    }
                    else
                    {
                        this.sfxPlate.Play();
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C3ED0 VA: 0x1804C3ED0
    public void Move()
    {
        this.opened = true;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.startPos.x = real2;
            this.startPos.y = real4;
            float real5 = vector31.z;
            this.startPos.z = real5;
            float real6 = (Vector3.down * 0.25f).x + this.startPos.x;
            float real7 = Vector3.down.y * 0.25f + this.startPos.y;
            float real8 = (Vector3.down * 0.25f).y;
            this.endPos.x = real6;
            this.endPos.y = real7;
            float real9 = Vector3.down.z * 0.25f + this.startPos.z;
            this.endPos.z = real9;
            if (this.sfxPlate == null)
            {
                AudioSource audioSource1 = this.sfxPlate;
            }
            else
            {
                this.sfxPlate.Play(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C3D50 VA: 0x1804C3D50
    public void FinishMove()
    {
        object obj9;
        if (this.sfxBlocker == null)
        {
            obj9 = this.sfxBlocker;
        }
        else
        {
            this.sfxBlocker.Play();
            if (PlayerCamera.Instance == null)
            {
                obj9 = PlayerCamera.Instance;
            }
            else
            {
                Shaker shaker1 = PlayerCamera.Instance.shaker;
                if (shaker1 != null)
                {
                    ShakeInstance shakeInstance1 = shaker1.Shake(this.shakePreset, 0);
                    if (this.blocker == null)
                    {
                        obj9 = this.blocker;
                    }
                    else
                    {
                        GameObject gameObject1 = this.blocker.gameObject;
                        if (gameObject1 != null)
                        {
                            Transform transform1 = gameObject1.transform;
                            if (transform1 != null)
                            {
                                Vector3 vector31 = transform1.position;
                                if (this.blocker == null)
                                {
                                    float real1 = vector31.z;
                                    float real2 = vector31.y;
                                    float real3 = vector31.x;
                                    obj9 = this.blocker;
                                }
                                else
                                {
                                    float real4 = vector31.z;
                                    float real5 = vector31.y;
                                    float real6 = vector31.x;
                                    Transform transform2 = this.blocker.transform;
                                    if (transform2 != null)
                                    {
                                        Vector3 vector32 = transform2.up;
                                        float real7 = vector32.x * 5.5f + real6;
                                        float real8 = vector32.z * 5.5f + real4;
                                        float real9 = vector32.y * 5.5f + real5;
                                        float real10 = vector32.x;
                                        float real11 = vector32.y;
                                        float real12 = vector32.z;
                                        transform1.position = new Vector3 { x = real7, y = real9, z = real8 };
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
    // RVA: 0x4C4130 VA: 0x1804C4130
    public void Update()
    {
        if (!(this.opened))
        {
            return;
        }
        if ((this.progressTimer >= 1.0f) == true)
        {
            float real1 = this.progressTimer;
            return;
        }
        float real2 = this.progressTimer;
        float real3 = Time.deltaTime;
        float real4 = real3 / this.progressDuration + real2;
        float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
        this.progressTimer = real5;
        Transform transform1 = this.transform;
        float real6 = this.endPos.z;
        float real7 = this.startPos.x;
        float real8 = this.startPos.y;
        float real9 = this.startPos.z;
        float real10 = this.endPos.x;
        float real11 = this.endPos.y;
        float real12 = Easing.InOutQuad(this.progressTimer);
        float real13 = (0f > real12) == true ? 0f : ((real12) > (1.0f)) == false ? real12 : 1.0f;
        if (transform1 != null)
        {
            goto L_1804c43f0;
        }
        L_1804c43ef:
        throw new NullReferenceException();
        L_1804c43f0:
        float real14 = (real10 - real7) * real13 + real7;
        float real15 = (real11 - real8) * real13 + real8;
        float real16 = (real6 - real9) * real13 + real9;
        transform1.position = new Vector3 { x = (real10 - real7) * real13 + real7, y = (real11 - real8) * real13 + real8, z = (real6 - real9) * real13 + real9 };
        if (((this.progressTimer) >= (1.0f)) == false)
        {
            float real17 = this.progressTimer;
        }
        else
        {
            object obj20;
            if (this.sfxBlocker == null)
            {
                throw new NullReferenceException();
            }
            this.sfxBlocker.Play();
            if (PlayerCamera.Instance == null)
            {
                throw new NullReferenceException();
            }
            Shaker shaker1 = PlayerCamera.Instance.shaker;
            if (shaker1 == null)
            {
                throw new NullReferenceException();
            }
            ShakeInstance shakeInstance1 = shaker1.Shake(this.shakePreset, 0);
            if (this.blocker == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.blocker.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = gameObject1.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.position;
            if (this.blocker == null)
            {
                throw new NullReferenceException();
            }
            float real22 = vector31.z;
            float real23 = vector31.y;
            float real24 = vector31.x;
            Transform transform3 = this.blocker.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform3.up;
            real14 = vector32.x * 5.5f + real24;
            real16 = vector32.z * 5.5f + real22;
            real15 = vector32.y * 5.5f + real23;
            float real25 = vector32.x;
            float real26 = vector32.y;
            float real27 = vector32.z;
            transform2.position = new Vector3 { x = real14, y = real15, z = real16 };
        }
    }
    // RVA: 0x4C4400 VA: 0x1804C4400
    public DungeonPressurePlate() : base()
    {
        this.progressDuration = 0.55f;
        {} return;
    }
}
