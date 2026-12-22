using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine.EventSystems;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4666

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PPController : MonoBehaviour
{
    [global::System.NonSerialized] public UnityEngine.Rendering.PostProcessing.Bloom bloom; // 0x20
    [global::System.NonSerialized] public MotionBlur motionBlur; // 0x28
    [global::System.NonSerialized] public AmbientOcclusion ao; // 0x30
    // RVA: 0x35A6C0 VA: 0x18035A6C0
    public void Awake()
    {
        PostProcessProfile profile = this.GetComponent<PostProcessVolume>().profile;
        profile.TryGetSettings<UnityEngine.Rendering.PostProcessing.Bloom>(out this.bloom);
        profile.TryGetSettings(out this.motionBlur);
        profile.TryGetSettings(out this.ao);
        CurrentSettings.A_SettingUpdated += this.OnSettingUpdated;
    }
    // RVA: 0x35A8D0 VA: 0x18035A8D0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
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
    // RVA: 0x35AC80 VA: 0x18035AC80
    public void Start()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12 && this.ao != null)
        {
            this.ao.active = false;
            this.ao.enabled.Override(false);
        }
        SaveManager sm = SaveManager.__field_Instance;
        if (sm == null || sm.config == null) return;
        this.SetBloom(sm.config.cfVideoSettings.bloom);
        this.SetMotionBlur(sm.config.cfVideoSettings.motion_blur);
        this.SetAO(sm.config.cfVideoSettings.ambient_occlusion);
    }
    // RVA: 0x35AA20 VA: 0x18035AA20
    public void OnSettingUpdated(string name, object oldValue, object newValue)
    {
        if (name == "bloom") this.SetBloom((int)newValue);
        else if (name == "motion_blur") this.SetMotionBlur((int)newValue);
        else if (name == "ambient_occlusion") this.SetAO((int)newValue);
    }
    // RVA: 0x35ABC0 VA: 0x18035ABC0
    public void SetBloom(int value)
    {
        if (value < 0 || value > 2) return;
        this.bloom.enabled.value = value != 0;
        if (value != 0) this.bloom.fastMode.value = value == 1;
    }
    // RVA: 0x35AC50 VA: 0x18035AC50
    public void SetMotionBlur(int on) { this.motionBlur.enabled.value = on == 1; }
    // RVA: 0x35AB90 VA: 0x18035AB90
    public void SetAO(int on) { this.ao.enabled.value = on == 1; }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PPController() : base()
    {
        {} return;
    }
}
