using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5023

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class TimeFreezeUi : MonoBehaviour
{
    public RawImage swirl; // 0x20
    public RawImage vignette; // 0x28
    [global::System.NonSerialized] public bool isTimeFrozen; // 0x30
    public AudioSource a_start; // 0x38
    public AudioSource a_end; // 0x40
    public AudioSource a_loop; // 0x48
    // RVA: 0x55CB00 VA: 0x18055CB00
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
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action action1 = MyTime.A_TimeScaleChange;
        Action action2 = new Action(this.RefreshTimeFreeze);
        Delegate delegate3 = Delegate.Combine(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_TimeScaleChange = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_TimeScaleChange = null;
        }
    }
    // RVA: 0x55CE90 VA: 0x18055CE90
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
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action action1 = MyTime.A_TimeScaleChange;
        Action action2 = new Action(this.RefreshTimeFreeze);
        Delegate delegate3 = Delegate.Remove(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_TimeScaleChange = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_TimeScaleChange = null;
        }
    }
    // RVA: 0x55D2B0 VA: 0x18055D2B0
    public void RefreshTimeFreeze()
    {
        bool wasFrozen = this.isTimeFrozen;
        bool hasTimeFreeze = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze);
        this.isTimeFrozen = 1f > MyTime.__field_timeScale || hasTimeFreeze;
        if (wasFrozen)
        {
            if (this.isTimeFrozen) return;
            this.vignette.gameObject.SetActive(false);
            this.a_end.Play();
            this.a_loop.Stop();
            return;
        }
        if (!this.isTimeFrozen) return;
        this.vignette.CrossFadeAlpha(0f, 0f, true);
        this.vignette.CrossFadeAlpha(1f, 1f, true);
        this.vignette.gameObject.SetActive(true);
        this.a_start.Play();
        this.a_loop.Play();
    }
    // RVA: 0x55D4F0 VA: 0x18055D4F0
    public void StartTimeFreeze()
    {
        object obj1;
        if (this.vignette == null)
        {
            obj1 = this.vignette;
        }
        else
        {
            this.vignette.CrossFadeAlpha(0f, 0f, true);
            if (this.vignette == null)
            {
                obj1 = this.vignette;
            }
            else
            {
                this.vignette.CrossFadeAlpha(1.0f, 1.0f, true);
                if (this.vignette == null)
                {
                    obj1 = this.vignette;
                }
                else
                {
                    GameObject gameObject1 = this.vignette.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(true);
                        if (this.a_start == null)
                        {
                            obj1 = this.a_start;
                        }
                        else
                        {
                            this.a_start.Play();
                            if (this.a_loop == null)
                            {
                                obj1 = this.a_loop;
                            }
                            else
                            {
                                this.a_loop.Play(); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55CE30 VA: 0x18055CE30
    public void EndTimeFreeze()
    {
        object obj1;
        if (this.vignette == null)
        {
            obj1 = this.vignette;
        }
        else
        {
            GameObject gameObject1 = this.vignette.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                if (this.a_end == null)
                {
                    obj1 = this.a_end;
                }
                else
                {
                    this.a_end.Play();
                    if (this.a_loop == null)
                    {
                        obj1 = this.a_loop;
                    }
                    else
                    {
                        this.a_loop.Stop(); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55D1C0 VA: 0x18055D1C0
    public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
    {
        RawImage rawImage1;
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze();
        if (this.swirl == null)
        {
            rawImage1 = this.swirl;
        }
        else
        {
            GameObject gameObject1 = this.swirl.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.swirl == null)
                {
                    rawImage1 = this.swirl;
                }
                else
                {
                    this.swirl.CrossFadeAlpha(0f, 0f, true);
                    if (this.swirl == null)
                    {
                        rawImage1 = this.swirl;
                    }
                    else
                    {
                        this.swirl.CrossFadeAlpha(1.0f, 1.0f, true);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55D260 VA: 0x18055D260
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze();
        if (this.swirl == null)
        {
            RawImage rawImage1 = this.swirl;
        }
        else
        {
            GameObject gameObject1 = this.swirl.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55D5A0 VA: 0x18055D5A0
    public void Update()
    {
        if (!this.isTimeFrozen)
        {
            return;
        }
        if (this.swirl == null)
        {
            RawImage rawImage1 = this.swirl;
        }
        else
        {
            Transform transform1 = this.swirl.transform;
            float real1 = Vector3.forward.z;
            Vector3 vector31 = Vector3.forward;
            float real2 = Time.deltaTime;
            if (transform1 != null)
            {
                float real4 = vector31.x;
                float real5 = vector31.y;
                transform1.Rotate(new Vector3 { x = real4, y = real5, z = real1 }, real2 * 50.0f);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TimeFreezeUi() : base()
    {
        {} return;
    }
}
