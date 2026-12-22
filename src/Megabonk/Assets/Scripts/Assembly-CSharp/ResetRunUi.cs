using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4969

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ResetRunUi : MonoBehaviour
{
    public Transform content; // 0x20
    public Image progressBar; // 0x28
    public TextMeshProUGUI text; // 0x30
    [global::System.NonSerialized] public float startedHoldingTime; // 0x38
    [global::System.NonSerialized] public bool holding; // 0x3c
    [global::System.NonSerialized] public bool restarting; // 0x3d
    // RVA: 0x53F7A0 VA: 0x18053F7A0
    public float GetHoldTime()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj2 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    return cfGameSettings1.quick_reset_time;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53FB30 VA: 0x18053FB30
    public void Update()
    {
        bool blocked = MyPlayer.Instance == null || PlayerInput.IsConsoleOpen() || UiManager.Instance.encounterWindows.HasEncounter()
            || (MyTime.paused && !MyPlayer.Instance.IsDead()) || TransitionUI.Instance.isTransitioning;
        if (blocked) { if (this.holding) this.StopProgress(); return; }
        if (this.restarting) return;
        if (this.holding) this.UpdateBar();
        SaveManager sm = SaveManager.__field_Instance;
        if (sm == null || sm.config == null || sm.config.cfGameSettings.quick_reset == 0) return;
        if (MyInputManager.GetButtonDown(MyInputManager.QuickReset))
        {
            this.content.gameObject.SetActive(true);
            this.startedHoldingTime = Time.time;
            this.holding = true;
            this.UpdateBar();
            this.text.gameObject.SetActive(true);
            this.text.CrossFadeAlpha(0f, 0f, true);
            this.text.CrossFadeAlpha(1f, 0.15f, true);
        }
        if (!MyInputManager.GetButton(MyInputManager.QuickReset) && this.holding) this.StopProgress();
    }
    // RVA: 0x53F850 VA: 0x18053F850
    public void StartProgress()
    {
        object obj1;
        if (this.content == null)
        {
            obj1 = this.content;
        }
        else
        {
            GameObject gameObject1 = this.content.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                float real1 = Time.time;
                this.startedHoldingTime = real1;
                this.holding = true;
                this.UpdateBar();
                if (this.text == null)
                {
                    obj1 = this.text;
                }
                else
                {
                    GameObject gameObject2 = this.text.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        if (this.text == null)
                        {
                            obj1 = this.text;
                        }
                        else
                        {
                            this.text.CrossFadeAlpha(0f, 0f, true);
                            if (this.text == null)
                            {
                                obj1 = this.text;
                            }
                            else
                            {
                                this.text.CrossFadeAlpha(1.0f, 0.15f, true);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53F930 VA: 0x18053F930
    public void StopProgress()
    {
        object obj1;
        if (this.content == null)
        {
            obj1 = this.content;
        }
        else
        {
            GameObject gameObject1 = this.content.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                this.holding = false;
                if (this.text == null)
                {
                    obj1 = this.text;
                }
                else
                {
                    GameObject gameObject2 = this.text.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(false); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53F990 VA: 0x18053F990
    public void UpdateBar()
    {
        float real1 = Time.time;
        float real2 = this.startedHoldingTime;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj6;
            if (saveManager1.config == null)
            {
                obj6 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    obj6 = saveManager1.config;
                }
                else
                {
                    object obj8;
                    float real3 = (real1 - real2) / cfGameSettings1.quick_reset_time;
                    float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                    if (this.progressBar == null)
                    {
                        obj6 = saveManager1.config;
                        obj8 = this.progressBar;
                    }
                    else
                    {
                        this.progressBar.fillAmount = real4;
                        if (((real4) >= (1.0f)) == false)
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        MapController.RestartRun();
                        if (this.content == null)
                        {
                            obj8 = this.content;
                        }
                        else
                        {
                            GameObject gameObject1 = this.content.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(false);
                                this.holding = false;
                                if (this.text == null)
                                {
                                    obj8 = this.text;
                                }
                                else
                                {
                                    GameObject gameObject2 = this.text.gameObject;
                                    if (gameObject2 != null)
                                    {
                                        gameObject2.SetActive(false);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ResetRunUi() : base()
    {
        {} return;
    }
}
