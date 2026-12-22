using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4983

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SlowmoPP : MonoBehaviour
{
    public PostProcessVolume volume; // 0x20
    [global::System.NonSerialized] public ColorGrading cg; // 0x28
    [global::System.NonSerialized] public LensDistortion lens; // 0x30
    [global::System.NonSerialized] public bool isCgEnabled; // 0x38
    [global::System.NonSerialized] public bool isTimeFreeze; // 0x39
    [global::System.NonSerialized] public bool isSlowmo; // 0x3a
    [global::System.NonSerialized] public bool isDone; // 0x3b
    [global::System.NonSerialized] public float timer; // 0x3c
    [global::System.NonSerialized] public float transitionTime; // 0x40
    [global::System.NonSerialized] public float dLens; // 0x44
    [global::System.NonSerialized] public float dExposure; // 0x48
    [global::System.NonSerialized] public float dSaturation; // 0x4c
    [global::System.NonSerialized] public float fromLens; // 0x50
    [global::System.NonSerialized] public float fromExposure; // 0x54
    [global::System.NonSerialized] public float fromSaturation; // 0x58
    [global::System.NonSerialized] public Color desiredColor; // 0x5c
    [global::System.NonSerialized] public Color fromColor; // 0x6c
    // RVA: 0x540FB0 VA: 0x180540FB0
    public void Awake()
    {
        this.cg = this.volume.profile.GetSetting<ColorGrading>();
        this.lens = this.volume.profile.GetSetting<LensDistortion>();
        this.cg.colorFilter.value = Color.white;
        this.cg.postExposure.value = 0f;
        this.cg.saturation.value = 0f;
        this.lens.intensity.value = 0f;
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12) this.isCgEnabled = false;
        PlayerStatusEffects.A_StatusEffectAdded += this.OnStatusEffectAdded;
        PlayerStatusEffects.A_StatusEffectRemoved += this.OnStatusEffectRemoved;
        MyTime.A_TimeScaleChange += this.RefreshTimeFreeze;
    }
    // RVA: 0x541500 VA: 0x180541500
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
    // RVA: 0x541840 VA: 0x180541840
    public void RefreshTimeFreeze()
    {
        bool was = this.isTimeFreeze;
        this.isTimeFreeze = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze) || MyTime.__field_timeScale < 1f;
        if (was == this.isTimeFreeze) return;
        if (this.isTimeFreeze) this.StartTimeFreeze(); else this.EndTimeFreeze();
    }
    // RVA: 0x541830 VA: 0x180541830
    public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze(); return;
    }
    // RVA: 0x541830 VA: 0x180541830
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze)
        {
            return;
        }
        this.RefreshTimeFreeze(); return;
    }
    // RVA: 0x541B70 VA: 0x180541B70
    public void StartTimeFreeze()
    {
        if (this.isCgEnabled) { this.cg.enabled.value = true; this.cg.active = true; }
        this.lens.enabled.value = true;
        this.lens.active = true;
        this.dExposure = 0.6f;
        this.dSaturation = -35f;
        this.desiredColor = new Color(0.5f, 1f, 1f, 1f);
        this.dLens = 20f;
        this.FromCurrent();
        this.isSlowmo = true;
        this.isDone = false;
    }
    // RVA: 0x541430 VA: 0x180541430
    public void EndTimeFreeze()
    {
        this.dExposure = 0f;
        this.dSaturation = 0f;
        this.desiredColor = Color.white;
        this.dLens = 0f;
        this.FromCurrent();
        this.isDone = true;
    }
    // RVA: 0x541CB0 VA: 0x180541CB0
    public void Update()
    {
        if (this.timer >= 1f) return;
        this.timer = Mathf.Min(1f, this.timer + MyTime.deltaTime / this.transitionTime);
        float e = UnityEngine.UIElements.Experimental.Easing.OutCirc(this.timer);
        this.cg.postExposure.value = Mathf.Lerp(this.fromExposure, this.dExposure, e);
        this.cg.saturation.value = Mathf.Lerp(this.fromSaturation, this.dSaturation, e);
        this.cg.colorFilter.value = Color.Lerp(this.fromColor, this.desiredColor, e);
        this.lens.intensity.value = Mathf.Lerp(this.fromLens, this.dLens, e);
        if (this.timer < 1f || !this.isDone) return;
        this.cg.enabled.value = false;
        this.lens.enabled.value = false;
        this.cg.active = false;
        this.lens.active = false;
        this.isSlowmo = false;
    }
    // RVA: 0x541F30 VA: 0x180541F30
    public SlowmoPP() : base()
    {
        this.isCgEnabled = true;
        this.timer = 1.0f;
        this.transitionTime = 1.0f;
        {} return;
    }
}
