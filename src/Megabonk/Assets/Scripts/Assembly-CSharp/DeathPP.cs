using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4979

using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DeathPP : MonoBehaviour
{
    public PostProcessVolume volume; // 0x20
    [global::System.NonSerialized] public ColorGrading cg; // 0x28
    [global::System.NonSerialized] public Vignette vignette; // 0x30
    [global::System.NonSerialized] public bool isEnabled; // 0x38
    [global::System.NonSerialized] public float deadVignetteIntensity; // 0x3c
    [global::System.NonSerialized] public float deadVignetteSmoothness; // 0x40
    [global::System.NonSerialized] public float deadContrast; // 0x44
    [global::System.NonSerialized] public float deadSaturation; // 0x48
    [global::System.NonSerialized] public bool dead; // 0x4c
    // RVA: 0x5312C0 VA: 0x1805312C0
    public void Awake()
    {
        PostProcessVolume postProcessVolume1;
        if (this.volume == null)
        {
            postProcessVolume1 = this.volume;
        }
        else
        {
            PostProcessProfile postProcessProfile1 = this.volume.profile;
            if (postProcessProfile1 != null)
            {
                ColorGrading colorGrading1 = postProcessProfile1.GetSetting<ColorGrading>();
                this.cg = colorGrading1;
                if (this.volume == null)
                {
                    postProcessVolume1 = this.volume;
                }
                else
                {
                    PostProcessProfile postProcessProfile2 = this.volume.profile;
                    if (postProcessProfile2 != null)
                    {
                        Vignette vignette1 = postProcessProfile2.GetSetting<Vignette>();
                        this.vignette = vignette1;
                        GraphicsDeviceType graphicsDeviceType1 = (GraphicsDeviceType)(UnityEngine.SystemInfo.graphicsDeviceType);
                        if (graphicsDeviceType1 == GraphicsDeviceType.Direct3D12)
                        {
                            this.isEnabled = false;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                        Action action1 = PlayerHealth.A_Died;
                        Action action2 = new Action(this.OnPlayerDied);
                        Delegate delegate1 = Delegate.Combine(action1, action2);
                        if (delegate1 != null)
                        {
                            Action action = delegate1 as Action;
                            if (action == null)
                            {
                                throw new InvalidCastException();
                            }
                            PlayerHealth.A_Died = action;
                            Action action3 = delegate1 as Action;
                            if (action3 == null)
                            {
                                throw new InvalidCastException();
                            }
                        }
                        else
                        {
                            PlayerHealth.A_Died = null;
                        }
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5314A0 VA: 0x1805314A0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnPlayerDied);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
    }
    // RVA: 0x5315E0 VA: 0x1805315E0
    public void OnPlayerDied()
    {
        this.dead = true;
        if (!this.isEnabled) return;
        this.cg.enabled.value = true;
        this.cg.active = true;
        this.cg.postExposure.value = 2f;
    }
    // RVA: 0x531640 VA: 0x180531640
    public void Update()
    {
        if (!this.dead) return;
        float slow = Time.deltaTime * 0.5f;
        this.cg.postExposure.value = Mathf.Lerp(this.cg.postExposure.value, 0f, Time.deltaTime * 8f);
        this.cg.contrast.value = Mathf.Lerp(this.cg.contrast.value, this.deadContrast, slow);
        this.cg.saturation.value = Mathf.Lerp(this.cg.saturation.value, this.deadSaturation, slow);
        this.vignette.intensity.value = Mathf.Lerp(this.vignette.intensity.value, this.deadVignetteIntensity, slow);
        this.vignette.smoothness.value = Mathf.Lerp(this.vignette.smoothness.value, this.deadVignetteSmoothness, slow);
    }
    // RVA: 0x5318A0 VA: 0x1805318A0
    public DeathPP() : base()
    {
        this.isEnabled = true;
        this.deadVignetteIntensity = 0.3f;
        this.deadVignetteSmoothness = 0.4f;
        this.deadContrast = 20.0f;
        this.deadSaturation = -40.0f;
        {} return;
    }
}
