using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4967

using Assets.Scripts.Camera;
using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MinimapUi : MonoBehaviour
{
    public Transform border; // 0x20
    public Transform[] directionLetters; // 0x28
    public RawImage jammer; // 0x30
    [global::System.NonSerialized] public Color jammerColor; // 0x38
    [global::System.NonSerialized] public Color jammerColorClear; // 0x48
    // RVA: 0x53D6D0 VA: 0x18053D6D0
    public void Awake()
    {
        this.UpdateScale(SaveManager.__field_Instance.config.cfGameSettings.minimap_size);
        Color color = this.jammer.color;
        this.jammerColor = color;
        this.jammerColorClear = new Color(color.r, color.g, color.b, 0f);
        MinimapCamera.A_RotationUpdated += new Action<float>(this.OnRotationUpdated);
        CurrentSettings.A_SettingUpdated += new Action<string, object, object>(this.OnSettingUpdated);
    }
    // RVA: 0x53DAF0 VA: 0x18053DAF0
    public void OnDestroy()
    {
        Action<float> action11 = MinimapCamera.A_RotationUpdated;
        Action<float> action12 = new Action<float>(this.OnRotationUpdated);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MinimapCamera.A_RotationUpdated = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MinimapCamera.A_RotationUpdated = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate2 = Delegate.Remove(action31, action32);
        if (delegate2 != null)
        {
            Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x53DF30 VA: 0x18053DF30
    public void Update()
    {
        if (!this.IsJammed())
        {
            if (!this.jammer.enabled) return;
        }
        if (this.IsJammed())
        {
            if (!this.jammer.enabled) this.jammer.enabled = true;
            this.jammer.color = Color.Lerp(this.jammer.color, this.jammerColor, Mathf.Clamp01(MyTime.deltaTime * 0.3f));
            return;
        }
        this.jammer.color = Color.Lerp(this.jammer.color, this.jammerColorClear, Mathf.Clamp01(MyTime.deltaTime));
        if (this.jammer.color.a <= 0.02f) this.jammer.enabled = false;
    }
    // RVA: 0x53DA60 VA: 0x18053DA60
    public bool IsJammed()
    {
        if (!MapEventsDesert.isActiveStorm)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            return ChallengesTracker.HasChallengeModifier("blind"); /* tail */
        }
        return true;
    }
    // RVA: 0x53DD30 VA: 0x18053DD30
    public void OnRotationUpdated(float y)
    {
        this.border.transform.eulerAngles = new Vector3(0f, 0f, y);
        for (int i = 0; i < this.directionLetters.Length; i++)
        {
            this.directionLetters[i].transform.eulerAngles = Vector3.zero;
        }
    }
    // RVA: 0x53DEA0 VA: 0x18053DEA0
    public void UpdateScale(float scale)
    {
        Transform transform1 = this.transform;
        float real1 = (scale * Vector3.one).x;
        float real2 = scale * Vector3.one.y;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = scale * Vector3.one.z;
        float real6 = scale * Vector3.one.z;
        transform1.localScale = new Vector3 { x = real1, y = real2, z = real5 };
    }
    // RVA: 0x53DE00 VA: 0x18053DE00
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        unsafe
        {
            if (settingName != "minimap_size")
            {
                return;
            }
            if (newValue == null)
            {
                throw new NullReferenceException();
            }
            if (!(newValue is float))
            {
                throw new InvalidCastException();
            }
            float obj5 = (float)newValue;
            this.UpdateScale(obj5);
            return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MinimapUi() : base()
    {
        {} return;
    }
}
