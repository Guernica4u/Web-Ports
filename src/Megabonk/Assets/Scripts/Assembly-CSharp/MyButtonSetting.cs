// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5037

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonSetting : MyButton
{
    public BetterSetting betterSetting; // 0x58
    public MaskableGraphic background; // 0x60
    public Color defaultColor; // 0x68
    public Color hoverColor; // 0x78
    public Action A_StartHover; // 0x88
    public Action A_StopHover; // 0x90
    [global::System.NonSerialized] public float nextUpdateTime; // 0x98
    [global::System.NonSerialized] public int holdingDir; // 0x9c
    [global::System.NonSerialized] public float cooldownTimer; // 0xa0
    [global::System.NonSerialized] public float multiplier; // 0xa4
    [global::System.NonSerialized] public float canUseHorizontalTime; // 0xa8
    // RVA: 0x5546A0 VA: 0x1805546A0 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            if (this.background == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.hoverColor;
            this.background.color = color1;
            this.isHovering = true;
            this.multiplier = 1.0f;
            this.cooldownTimer = 0.3f;
            float real1 = Time.time;
            this.nextUpdateTime = real1;
            float real2 = Time.time;
            this.canUseHorizontalTime = real2 + 0.2f;
            if (this.A_StartHover == null)
            {
                return;
            }
            this.A_StartHover.Invoke();
            return;
        }
    }
    // RVA: 0x554630 VA: 0x180554630
    public void ResetCanUseHorizontalTime()
    {
        float real1 = Time.time;
        this.canUseHorizontalTime = real1 + 0.2f;
    }
    // RVA: 0x554740 VA: 0x180554740 Slot: 6
    public override void StopHover()
    {
        unsafe
        {
            if (this.background == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.defaultColor;
            this.background.color = color1;
            this.isHovering = false;
            if (this.A_StopHover == null)
            {
                return;
            }
            this.A_StopHover.Invoke();
            return;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5547A0 VA: 0x1805547A0
    public void Update()
    {
        BetterSetting betterSetting1;
        base.Update();
        if (this.betterSetting == null)
        {
            betterSetting1 = this.betterSetting;
        }
        else
        {
            bool flag1 = this.betterSetting.IsDisabled();
            if (flag1)
            {
                this.holdingDir = 0;
                return;
            }
            if (this.isHovering == flag1)
            {
                return;
            }
            float real1 = Time.time;
            float real2 = this.canUseHorizontalTime;
            if ((real2 > real1) == true)
            {
                return;
            }
            if (this.isHovering)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                float real3 = MyInputManager.GetAxis(MyInputManager.UIHorizontal);
                if ((real3 > 0.5f) == true)
                {
                    if (this.holdingDir != 1)
                    {
                        this.multiplier = 1.0f;
                        this.cooldownTimer = 0.3f;
                        float real4 = Time.time;
                        this.nextUpdateTime = real4;
                    }
                    this.holdingDir = 1;
                }
                else
                {
                    float real5 = MyInputManager.GetAxis(MyInputManager.UIHorizontal);
                    int num1 = this.holdingDir;
                    if ((-0.5f > real5) == true)
                    {
                        if (num1 != -1)
                        {
                            this.multiplier = 1.0f;
                            this.cooldownTimer = 0.3f;
                            float real6 = Time.time;
                            this.nextUpdateTime = real6;
                        }
                        this.holdingDir = -1;
                    }
                    else
                    {
                        if (num1 != 0)
                        {
                            this.multiplier = 1.0f;
                            this.cooldownTimer = 0.3f;
                            float real7 = Time.time;
                            this.nextUpdateTime = real7;
                        }
                        this.holdingDir = 0;
                    }
                }
            }
            float real8 = Time.time;
            if ((this.nextUpdateTime > real8) == true)
            {
                float real9 = this.nextUpdateTime;
                return;
            }
            float real10 = Time.time;
            float real11 = this.cooldownTimer * 0.6f;
            this.nextUpdateTime = real10 + this.cooldownTimer;
            float real12 = this.multiplier * 1.015f;
            this.multiplier = real12;
            float real13 = (0.01f > real11) == true ? 0.01f : (real11 > 0.35f) == true ? 0.35f : real11;
            int num2 = this.holdingDir;
            this.cooldownTimer = real13;
            if (num2 == 0)
            {
                return;
            }
            if (this.betterSetting == null)
            {
                betterSetting1 = this.betterSetting;
            }
            else
            {
                int num3 = this.holdingDir;
                this.betterSetting.ControllerInputDir(num3, real12);
                if (AudioManager.Instance == null)
                {
                    AudioManager audioManager1 = AudioManager.Instance;
                    return;
                }
                AudioManager.Instance.PlayButtonSelect(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x554660 VA: 0x180554660
    public void ResetCooldown()
    {
        this.multiplier = 1.0f;
        this.cooldownTimer = 0.3f;
        float real1 = Time.time;
        this.nextUpdateTime = real1;
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonSetting() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
