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
        Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
        Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
        Delegate delegate1 = Delegate.Remove(action21, action22);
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
        Delegate delegate2 = Delegate.Remove(action11, action12);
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
        Delegate delegate3 = Delegate.Remove(action15, action16);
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
        Delegate delegate4 = Delegate.Remove(action19, action110);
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
        Delegate delegate5 = Delegate.Remove(action1, action2);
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
        Delegate delegate6 = Delegate.Remove(action4, action5);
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
        Delegate delegate7 = Delegate.Remove(action8, action9);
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
        if (this.audioMixer != null)
        {
            bool flag1 = this.audioMixer.SetFloat("AmbienceLowpass", 22000.0f);
            if (this.audioMixer != null)
            {
                bool flag2 = this.audioMixer.SetFloat("GameSfxLowpass", 22000.0f);
                if (this.audioMixer != null)
                {
                    this.audioMixer.SetFloat("MusicLowpass", 22000.0f); return;
                }
            }
        }
        throw new NullReferenceException();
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
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze(); return;
    }
    // RVA: 0x357A00 VA: 0x180357A00
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze(); return;
    }
    // RVA: 0x357A10 VA: 0x180357A10
    public void RefreshTimeFreeze()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                if (playerStatusEffects1 == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    if (playerStatusEffects1.HasStatusEffect(EStatusEffect.TimeFreeze))
                    {
                        this.isTimeFreeze = true;
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    this.isTimeFreeze = (1.0f > MyTime.__field_timeScale) == true;
                    return;
                }
            }
        }
        throw new NullReferenceException();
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
        float real2;
        if (this.filter != null)
        {
            goto L_180357d2e;
        }
        var obj9 = this.filter;
        L_180357d2d:
        throw new NullReferenceException();
        L_180357d2e:
        float real1 = this.filter.cutoffFrequency;
        if (this.isTimeFreeze)
        {
            real2 = this.lowCutoff;
        }
        else
        {
            object obj10;
            if (UiManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            PauseUi pauseUi1 = UiManager.Instance.pause;
            if (pauseUi1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag2 = pauseUi1.IsPaused();
            if (flag2)
            {
                real2 = this.lowCutoff;
            }
            else if (this.isUnderwater != flag2)
            {
                real2 = this.lowCutoff;
            }
            else
            {
                object obj13;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer1.playerEffects == null)
                {
                    throw new NullReferenceException();
                }
                float real3 = myPlayer1.playerEffects.dangerValue;
                if ((real3 > 0.01f) == false)
                {
                    obj13 = myPlayer1.playerEffects;
                    real2 = this.defaultCutoff;
                }
                else
                {
                    float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                    obj13 = myPlayer1.playerEffects;
                    float real5 = (900.0f - this.defaultCutoff) * real4 + this.defaultCutoff;
                    real2 = (900.0f - this.defaultCutoff) * real4 + this.defaultCutoff;
                }
            }
        }
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 6.0f) == true ? 0f : ((real6 * 6.0f) > (1.0f)) == false ? real6 * 6.0f : 1.0f;
        float real8 = (real2 - real1) * real7 + real1;
        this.lowpassFrequency = real8;
        if (this.audioMixer == null)
        {
            throw new NullReferenceException();
        }
        bool flag3 = this.audioMixer.SetFloat("AmbienceLowpass", real8);
        if (this.audioMixer == null)
        {
            throw new NullReferenceException();
        }
        bool flag4 = this.audioMixer.SetFloat("GameSfxLowpass", this.lowpassFrequency);
        if (this.audioMixer == null)
        {
            throw new NullReferenceException();
        }
        this.audioMixer.SetFloat("MusicLowpass", this.lowpassFrequency); return;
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
