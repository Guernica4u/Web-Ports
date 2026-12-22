// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4859

using MilkShake;
using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class GraveyardBossMetalGate : MonoBehaviour
{
    public Transform uiArrowTarget; // 0x20
    public AudioSource sfxOpen; // 0x28
    public ShakePreset shakePreset; // 0x30
    [global::System.NonSerialized] public bool isOpen; // 0x38
    [global::System.NonSerialized] public float timer; // 0x3c
    [global::System.NonSerialized] public float moveOverTime; // 0x40
    [global::System.NonSerialized] public Vector3 startPos; // 0x44
    [global::System.NonSerialized] public Vector3 endPos; // 0x50
    // RVA: 0x504E10 VA: 0x180504E10
    public void Open()
    {
        if (this.isOpen)
        {
            return;
        }
        this.isOpen = true;
        if (UiManager.Instance == null)
        {
            var obj5 = UiManager.Instance;
        }
        else
        {
            ObjectiveArrow objectiveArrow1 = UiManager.Instance.objectiveArrow;
            float real1 = Vector3.up.y * 4.0f;
            Vector3 vector31 = Vector3.up * 4.0f;
            float real2 = Vector3.up.z * 4.0f;
            if (objectiveArrow1 == null)
            {
                Transform transform1 = this.uiArrowTarget;
            }
            else
            {
                float real15 = 1.0f;
                float real16 = 60.0f;
                Transform transform2 = this.uiArrowTarget;
                float real5 = (Vector3.up * 4.0f).x;
                Vector3 vector32 = Vector3.up * 4.0f;
                objectiveArrow1.SetTarget(this.uiArrowTarget, new Vector3 { x = real5, y = real1, z = real2 }, 6.0f, real16, real15);
                Transform transform3 = this.transform;
                if (transform3 != null)
                {
                    object obj22;
                    Vector3 vector33 = transform3.position;
                    float real6 = vector33.x;
                    float real7 = vector33.x;
                    float real8 = vector33.y;
                    float real9 = vector33.y;
                    this.startPos.x = real7;
                    this.startPos.y = real9;
                    float real10 = vector33.z;
                    this.startPos.z = real10;
                    float real11 = (Vector3.up * 12.0f).x + this.startPos.x;
                    float real12 = Vector3.up.y * 12.0f + this.startPos.y;
                    float real13 = (Vector3.up * 12.0f).y;
                    this.endPos.x = real11;
                    this.endPos.y = real12;
                    float real14 = Vector3.up.z * 12.0f + this.startPos.z;
                    this.endPos.z = real14;
                    if (this.sfxOpen == null)
                    {
                        obj22 = this.sfxOpen;
                    }
                    else
                    {
                        this.sfxOpen.Play();
                        if (PlayerCamera.Instance == null)
                        {
                            obj22 = PlayerCamera.Instance;
                        }
                        else
                        {
                            Shaker shaker1 = PlayerCamera.Instance.shaker;
                            if (shaker1 != null)
                            {
                                ShakeInstance shakeInstance1 = shaker1.Shake(this.shakePreset, 0);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x505050 VA: 0x180505050
    public void Update()
    {
        if (!(this.isOpen))
        {
            return;
        }
        if ((this.timer >= this.moveOverTime) == true)
        {
            float real1 = this.timer;
            return;
        }
        float real2 = this.timer;
        float real3 = Time.deltaTime;
        this.timer = real3 + real2;
        float real4 = (real3 + real2) / this.moveOverTime;
        float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
        float real6 = Easing.InOutQuad(real5);
        Transform transform1 = this.transform;
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        float real8 = (this.endPos.x - this.startPos.x) * real7 + this.startPos.x;
        float real9 = (this.endPos.y - this.startPos.y) * real7 + this.startPos.y;
        float real10 = (this.endPos.z - this.startPos.z) * real7 + this.startPos.z;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.position = new Vector3 { x = real8, y = real9, z = real10 };
    }
    // RVA: 0x505170 VA: 0x180505170
    public GraveyardBossMetalGate() : base()
    {
        this.moveOverTime = 2.0f;
        {} return;
    }
}
