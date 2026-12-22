// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5057

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class CreditsWindow : MonoBehaviour
{
    [global::System.NonSerialized] public float nextUpdateTime; // 0x20
    [global::System.NonSerialized] public int holdingDir; // 0x24
    [global::System.NonSerialized] public float cooldownTimer; // 0x28
    public ScrollRect scrollRect; // 0x30
    [global::System.NonSerialized] public float multiplier; // 0x38
    // RVA: 0x54CEB0 VA: 0x18054CEB0
    public void Update()
    {
        float real1 = Input.GetAxisRaw("Vertical");
        if ((real1 > 0.2f) == true)
        {
            if (this.holdingDir != 1)
            {
                this.multiplier = 1.0f;
                this.cooldownTimer = 0.3f;
                float real2 = Time.time;
                this.nextUpdateTime = real2;
            }
            this.holdingDir = 1;
        }
        else
        {
            float real3 = Input.GetAxisRaw("Vertical");
            int num1 = this.holdingDir;
            if ((-0.2f > real3) == true)
            {
                if (num1 != -1)
                {
                    this.multiplier = 1.0f;
                    this.cooldownTimer = 0.3f;
                    float real4 = Time.time;
                    this.nextUpdateTime = real4;
                }
                this.holdingDir = -1;
            }
            else
            {
                if (num1 != 0)
                {
                    this.multiplier = 1.0f;
                    this.cooldownTimer = 0.3f;
                    float real5 = Time.time;
                    this.nextUpdateTime = real5;
                }
                this.holdingDir = 0;
            }
        }
        float real6 = Time.time;
        if ((this.nextUpdateTime > real6) == true)
        {
            float real7 = this.nextUpdateTime;
            return;
        }
        float real8 = Time.time;
        float real9 = this.cooldownTimer * 0.6f;
        this.nextUpdateTime = real8 + this.cooldownTimer;
        float real10 = this.multiplier * 1.015f;
        this.multiplier = real10;
        float real11 = (0.01f > real9) == true ? 0.01f : (real9 > 0.35f) == true ? 0.35f : real9;
        int num2 = this.holdingDir;
        this.cooldownTimer = real11;
        if (num2 != 0)
        {
            if (this.scrollRect == null)
            {
                throw new NullReferenceException();
            }
            ScrollRect scrollRect1 = this.scrollRect;
            float real12 = this.scrollRect.verticalNormalizedPosition;
            scrollRect1.verticalNormalizedPosition = (float)(this.holdingDir) * 0.01f * this.multiplier + real12;
        }
    }
    // RVA: 0x54CE80 VA: 0x18054CE80
    public void ResetCooldown()
    {
        this.multiplier = 1.0f;
        this.cooldownTimer = 0.3f;
        float real1 = Time.time;
        this.nextUpdateTime = real1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CreditsWindow() : base()
    {
        {} return;
    }
}
