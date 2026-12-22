using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4648

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

using static __SharedBodyStubs;

public partial class LowpassController : MonoBehaviour
{
    public AudioLowPassFilter filter; // 0x20
    [global::System.NonSerialized] public float defaultCutoff; // 0x28
    [global::System.NonSerialized] public float desiredCutoff; // 0x2c
    [global::System.NonSerialized] public float lowCutoff; // 0x30
    [global::System.NonSerialized] public bool isTimeFreeze; // 0x34
    [global::System.NonSerialized] public bool isUnderwater; // 0x35
    public AudioMixer audioMixer; // 0x38
    [global::System.NonSerialized] public float lowpassFrequency; // 0x40
    // RVA: 0x356A70 VA: 0x180356A70
    public void Awake()
    {
        Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
        Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<EStatusEffect, bool> action23 = delegate1 as Action<EStatusEffect, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectAdded = action23;
            Action<EStatusEffect, bool> action24 = delegate1 as Action<EStatusEffect, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectAdded = null;
        }
        Action<EStatusEffect> action11 = PlayerStatusEffects.A_StatusEffectRemoved;
        Action<EStatusEffect> action12 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<EStatusEffect> action13 = delegate2 as Action<EStatusEffect>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectRemoved = action13;
            Action<EStatusEffect> action14 = delegate2 as Action<EStatusEffect>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectRemoved = null;
        }
        Action<Water> action15 = Water.A_CameraEnterWater;
        Action<Water> action16 = new Action<Water>(this.OnWaterFilterEnter);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<Water> action17 = delegate3 as Action<Water>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_CameraEnterWater = action17;
            Action<Water> action18 = delegate3 as Action<Water>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_CameraEnterWater = null;
        }
        Action<Water> action19 = Water.A_CameraExitWater;
        Action<Water> action110 = new Action<Water>(this.OnWaterFilterExit);
        Delegate delegate4 = Delegate.Combine(action19, action110);
        if (delegate4 != null)
        {
            Action<Water> action111 = delegate4 as Action<Water>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_CameraExitWater = action111;
            Action<Water> action112 = delegate4 as Action<Water>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_CameraExitWater = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action action1 = MyTime.A_TimeScaleChange;
        Action action2 = new Action(this.RefreshTimeFreeze);
        Delegate delegate5 = Delegate.Combine(action1, action2);
        if (delegate5 != null)
        {
            Action action = delegate5 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_TimeScaleChange = action;
            Action action3 = delegate5 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_TimeScaleChange = null;
        }
        Action action4 = Lava.A_CameraEnterWater;
        Action action5 = new Action(this.OnLavaEnter);
        Delegate delegate6 = Delegate.Combine(action4, action5);
        if (delegate6 != null)
        {
            Action action6 = delegate6 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_CameraEnterWater = action6;
            Action action7 = delegate6 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_CameraEnterWater = null;
        }
        Action action8 = Lava.A_CameraExitWater;
        Action action9 = new Action(this.OnLavaExit);
        Delegate delegate7 = Delegate.Combine(action8, action9);
        if (delegate7 != null)
        {
            Action action10 = delegate7 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_CameraExitWater = action10;
            Action action20 = delegate7 as Action;
            if (action20 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_CameraExitWater = null;
        }
    }
    // RVA: 0x357270 VA: 0x180357270
    public void OnDestroy()
    {
        PlayerStatusEffects.A_StatusEffectAdded -= this.OnStatusEffectAdded;
        PlayerStatusEffects.A_StatusEffectRemoved -= this.OnStatusEffectRemoved;
        Water.A_CameraEnterWater -= this.OnWaterFilterEnter;
        Water.A_CameraExitWater -= this.OnWaterFilterExit;
        MyTime.A_TimeScaleChange -= this.RefreshTimeFreeze;
        Lava.A_CameraEnterWater -= this.OnLavaEnter;
        Lava.A_CameraExitWater -= this.OnLavaExit;

        if (this.audioMixer != null)
        {
            Au_SetMixerParam(this.audioMixer, "AmbienceLowpass", 22000f);
            Au_SetMixerParam(this.audioMixer, "GameSfxLowpass", 22000f);
            Au_SetMixerParam(this.audioMixer, "MusicLowpass", 22000f);
        }
    }
    // RVA: 0x3579E0 VA: 0x1803579E0
    public void OnWaterFilterEnter(Water filter)
    {
        this.isUnderwater = true;
    }
    // RVA: 0x3579F0 VA: 0x1803579F0
    public void OnWaterFilterExit(Water filter)
    {
        this.isUnderwater = false;
    }
    // RVA: 0x3579E0 VA: 0x1803579E0
    public void OnLavaEnter()
    {
        this.isUnderwater = true;
    }
    // RVA: 0x3579F0 VA: 0x1803579F0
    public void OnLavaExit()
    {
        this.isUnderwater = false;
    }
    // RVA: 0x357A00 VA: 0x180357A00
    public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze) return;
        this.RefreshTimeFreeze();
    }
    // RVA: 0x357A00 VA: 0x180357A00
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze) return;
        this.RefreshTimeFreeze();
    }
    // RVA: 0x357A10 VA: 0x180357A10
    public void RefreshTimeFreeze()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.inventory == null || player.inventory.statusEffects == null) return;
        if (player.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
        {
            this.isTimeFreeze = true;
            return;
        }
        this.isTimeFreeze = MyTime.__field_timeScale < 1f;
    }
    // RVA: 0x357150 VA: 0x180357150
    public float GetDesiredCutoff()
    {
        object obj1;
        if (this.isTimeFreeze)
        {
            return this.lowCutoff;
        }
        if (UiManager.Instance == null)
        {
            obj1 = UiManager.Instance;
        }
        else
        {
            PauseUi pauseUi1 = UiManager.Instance.pause;
            if (pauseUi1 == null)
            {
                obj1 = UiManager.Instance;
            }
            else
            {
                bool flag1 = pauseUi1.IsPaused();
                if (flag1)
                {
                    return this.lowCutoff;
                }
                if (this.isUnderwater != flag1)
                {
                    return this.lowCutoff;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (myPlayer1.playerEffects == null)
                    {
                        obj1 = myPlayer1.playerEffects;
                    }
                    else
                    {
                        float real1 = myPlayer1.playerEffects.dangerValue;
                        if ((real1 > 0.01f) == true)
                        {
                            float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
                            return (900.0f - this.defaultCutoff) * real2 + this.defaultCutoff;
                        }
                        return this.defaultCutoff;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x357B20 VA: 0x180357B20
    public void Update()
    {
        if (this.filter == null) return;
        float current = this.filter.cutoffFrequency;

        float target;
        if (this.isTimeFreeze)
        {
            target = this.lowCutoff;
        }
        else
        {
            PauseUi pause = UiManager.Instance != null ? UiManager.Instance.pause : null;
            bool paused = pause != null && pause.IsPaused();
            if (paused)
            {
                target = this.lowCutoff;
            }
            else if (this.isUnderwater)
            {
                target = this.lowCutoff;
            }
            else
            {
                MyPlayer player = MyPlayer.Instance;
                float danger = player != null && player.playerEffects != null ? player.playerEffects.dangerValue : 0f;
                target = danger > 0.01f
                    ? (900f - this.defaultCutoff) * Mathf.Clamp01(danger) + this.defaultCutoff
                    : this.defaultCutoff;
            }
        }

        // constant 6f recovered from the disassembly (0x357C8F: mulss xmm0,[18262ECB4h] f=6)
        this.lowpassFrequency = Mathf.Lerp(current, target, Mathf.Clamp01(Time.deltaTime * 6f));
        if (this.audioMixer == null) return;
        Au_SetMixerParam(this.audioMixer, "AmbienceLowpass", this.lowpassFrequency);
        Au_SetMixerParam(this.audioMixer, "GameSfxLowpass", this.lowpassFrequency);
        Au_SetMixerParam(this.audioMixer, "MusicLowpass", this.lowpassFrequency);
    }
    // RVA: 0x357D40 VA: 0x180357D40
    public LowpassController() : base()
    {
        this.defaultCutoff = 22000.0f;
        this.desiredCutoff = 22000.0f;
        this.lowCutoff = 1400.0f;
        this.lowpassFrequency = 22000.0f;
        {} return;
    }
}
