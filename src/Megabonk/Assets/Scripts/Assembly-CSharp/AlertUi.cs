using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4947

using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AlertUi : MonoBehaviour
{
    public TextMeshProUGUI t_alert; // 0x20
    public AudioSource audio; // 0x28
    public AudioClip c_swarm; // 0x30
    public AudioClip c_finalSwarm; // 0x38
    public AudioClip c_boss; // 0x40
    public Color swarmColor; // 0x48
    public Color swarmFinalColor; // 0x58
    public Color bossColor; // 0x68
    [global::System.NonSerialized] public float timer; // 0x78
    [global::System.NonSerialized] public bool startedFade; // 0x7c
    // RVA: 0x514B20 VA: 0x180514B20
    public void Awake()
    {
        Action action1 = SummonerController.A_SwarmStarted;
        Action action2 = new Action(this.OnSwarmStarted);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_SwarmStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_SwarmStarted = null;
        }
        Action action4 = SummonerController.A_FinalSwarmStarted;
        Action action5 = new Action(this.OnFinalSwarmStarted);
        Delegate delegate2 = Delegate.Combine(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStarted = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStarted = null;
        }
        Action action8 = InteractableBossSpawner.A_BossSpawned;
        Action action9 = new Action(this.SetAlertBoss);
        Delegate delegate3 = Delegate.Combine(action8, action9);
        if (delegate3 != null)
        {
            Action action10 = delegate3 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossSpawned = action10;
            Action action11 = delegate3 as Action;
            if (action11 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableBossSpawner.A_BossSpawned = null;
        }
    }
    // RVA: 0x514E10 VA: 0x180514E10
    public void OnDestroy()
    {
        Action action1 = SummonerController.A_SwarmStarted;
        Action action2 = new Action(this.OnSwarmStarted);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_SwarmStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_SwarmStarted = null;
        }
        Action action4 = SummonerController.A_FinalSwarmStarted;
        Action action5 = new Action(this.OnFinalSwarmStarted);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStarted = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStarted = null;
        }
        Action action8 = InteractableBossSpawner.A_BossSpawned;
        Action action9 = new Action(this.SetAlertBoss);
        Delegate delegate3 = Delegate.Remove(action8, action9);
        if (delegate3 != null)
        {
            Action action10 = delegate3 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossSpawned = action10;
            Action action11 = delegate3 as Action;
            if (action11 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableBossSpawner.A_BossSpawned = null;
        }
    }
    // RVA: 0x515130 VA: 0x180515130
    public void OnSwarmStarted()
    {
        this.SetAlert(EWaveType.Swarm); return;
    }
    // RVA: 0x515100 VA: 0x180515100
    public void OnFinalSwarmStarted()
    {
        this.SetAlert(EWaveType.FinalSwarm); return;
    }
    // RVA: 0x515110 VA: 0x180515110
    public void OnNewWave(EWaveType waveType) { if (waveType == EWaveType.Swarm || waveType == EWaveType.FinalSwarm) this.SetAlert(waveType); }
    // RVA: 0x515140 VA: 0x180515140
    public void SetAlertBoss()
    {
        object obj3;
        if (this.t_alert == null)
        {
            obj3 = this.t_alert;
        }
        else
        {
            this.t_alert.fontSize = 62.0f;
            if (this.t_alert == null)
            {
                obj3 = this.t_alert;
            }
            else
            {
                Color color1 = this.bossColor;
                this.t_alert.color = color1;
                if (this.audio == null)
                {
                    obj3 = this.audio;
                }
                else
                {
                    this.audio.clip = this.c_boss;
                    TextMeshProUGUI textMeshProUgui1 = this.t_alert;
                    string text1 = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_BOSS");
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        this.AnimateAlert(); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515220 VA: 0x180515220
    public void SetAlertTimesUp()
    {
        object obj3;
        if (this.t_alert == null)
        {
            obj3 = this.t_alert;
        }
        else
        {
            this.t_alert.fontSize = 62.0f;
            if (this.t_alert == null)
            {
                obj3 = this.t_alert;
            }
            else
            {
                Color color1 = this.bossColor;
                this.t_alert.color = color1;
                if (this.audio == null)
                {
                    obj3 = this.audio;
                }
                else
                {
                    this.audio.clip = this.c_finalSwarm;
                    TextMeshProUGUI textMeshProUgui1 = this.t_alert;
                    string text1 = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_TIME_UP");
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        this.AnimateAlert(); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515300 VA: 0x180515300
    public void SetAlert(EWaveType waveType)
    {
        object obj3;
        Color color1;
        string text1;
        if (waveType == EWaveType.FinalSwarm)
        {
            if (this.t_alert == null)
            {
                throw new NullReferenceException();
            }
            this.t_alert.fontSize = 62.0f;
            if (this.t_alert == null)
            {
                throw new NullReferenceException();
            }
            color1 = this.swarmFinalColor;
            this.t_alert.color = color1;
            if (this.audio == null)
            {
                throw new NullReferenceException();
            }
            this.audio.clip = this.c_finalSwarm;
            text1 = "ALERT_FINAL_SWARM";
            TextMeshProUGUI textMeshProUgui1 = this.t_alert;
            string text2 = LocalizationUtility.GetLocalizedString("Game_HUD", text1);
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui1.text = text2;
        }
        else if (waveType != EWaveType.Swarm)
        {
        }
        else
        {
            if (this.t_alert == null)
            {
                throw new NullReferenceException();
            }
            this.t_alert.fontSize = 62.0f;
            if (this.t_alert == null)
            {
                throw new NullReferenceException();
            }
            color1 = this.swarmColor;
            this.t_alert.color = color1;
            if (this.audio == null)
            {
                throw new NullReferenceException();
            }
            this.audio.clip = this.c_swarm;
            text1 = "ALERT_SWARM";
            var obj8 = this.t_alert;
            string text3 = LocalizationUtility.GetLocalizedString("Game_HUD", text1);
            if (obj8 == null)
            {
                throw new NullReferenceException();
            }
            obj8.text = text3;
        }
        this.AnimateAlert(); return;
    }
    // RVA: 0x514A00 VA: 0x180514A00
    public void AnimateAlert()
    {
        object obj3;
        this.CancelInvoke();
        if (this.audio == null)
        {
            obj3 = this.audio;
        }
        else
        {
            this.audio.Play();
            if (this.t_alert == null)
            {
                obj3 = this.t_alert;
            }
            else
            {
                GameObject gameObject1 = this.t_alert.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    if (this.t_alert == null)
                    {
                        obj3 = this.t_alert;
                    }
                    else
                    {
                        Transform transform1 = this.t_alert.transform;
                        if (transform1 != null)
                        {
                            Vector3 vector31 = Vector3.zero;
                            float real1 = vector31.z;
                            float real2 = Vector3.zero.x;
                            float real3 = Vector3.zero.y;
                            Vector3 vector32 = Vector3.zero;
                            transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                            if (this.audio == null)
                            {
                                obj3 = this.audio;
                            }
                            else
                            {
                                this.audio.Play();
                                if (this.t_alert == null)
                                {
                                    obj3 = this.t_alert;
                                }
                                else
                                {
                                    this.t_alert.CrossFadeAlpha(1.0f, 0f, true);
                                    this.startedFade = false;
                                    this.timer = 0.0f;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5154F0 VA: 0x1805154F0
    public void Update()
    {
        TextMeshProUGUI textMeshProUgui1;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        if (this.t_alert == null)
        {
            textMeshProUgui1 = this.t_alert;
        }
        else
        {
            GameObject gameObject1 = this.t_alert.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                TextMeshProUGUI textMeshProUgui2 = this.t_alert;
                float real1 = Time.time;
                float real2 = Mathf.Floor(real1 * 4.0f * 0.5f);
                float real3 = real1 * 4.0f - (real2 + real2);
                float real4 = (0f > real3) == true ? 0f : ((real3) > (2.0f)) == false ? real3 : 2.0f;
                if (textMeshProUgui2 != null)
                {
                    float real5 = global::WebPort.Raw.Abs(real4 - 1.0f);
                    textMeshProUgui2.alpha = 1.0f - (global::WebPort.Raw.Abs(real4 - 1.0f)) + 0.25f;
                    if (this.t_alert == null)
                    {
                        textMeshProUgui1 = this.t_alert;
                    }
                    else
                    {
                        Transform transform1 = this.t_alert.transform;
                        if (this.t_alert == null)
                        {
                            textMeshProUgui1 = this.t_alert;
                        }
                        else
                        {
                            Transform transform2 = this.t_alert.transform;
                            if (transform2 != null)
                            {
                                Vector3 vector31 = transform2.localScale;
                                float real6 = vector31.z;
                                float real7 = vector31.y;
                                float real8 = vector31.x;
                                float real9 = Vector3.one.z;
                                Vector3 vector32 = Vector3.one;
                                float real10 = Vector3.one.y;
                                float real11 = Time.deltaTime;
                                float real12 = (0f > real11 * 8.0f) == true ? 0f : ((real11 * 8.0f) > (1.0f)) == false ? real11 * 8.0f : 1.0f;
                                if (transform1 != null)
                                {
                                    float real15 = (vector32.x - real8) * real12 + real8;
                                    transform1.localScale = new Vector3 { x = real15, y = (real10 - real7) * real12 + real7, z = (real9 - real6) * real12 + real6 };
                                    float real16 = this.timer;
                                    float real17 = real16 + MyTime.deltaTime;
                                    this.timer = real17;
                                    if ((real17 >= 2.5f) == false)
                                    {
                                        return;
                                    }
                                    if (this.startedFade)
                                    {
                                        return;
                                    }
                                    this.startedFade = true;
                                    if (this.t_alert == null)
                                    {
                                        textMeshProUgui1 = this.t_alert;
                                    }
                                    else
                                    {
                                        this.t_alert.CrossFadeAlpha(0f, 1.0f, true);
                                        this.Invoke("Disable", 1.0f);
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
    // RVA: 0x515470 VA: 0x180515470
    public void StartFade()
    {
        this.startedFade = true;
        if (this.t_alert == null)
        {
            throw new NullReferenceException();
        }
        this.t_alert.CrossFadeAlpha(0f, 1.0f, true);
        this.Invoke("Disable", 1.0f); return;
    }
    // RVA: 0x392910 VA: 0x180392910
    public void Disable()
    {
        if (this.t_alert == null)
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_alert;
        }
        else
        {
            GameObject gameObject1 = this.t_alert.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AlertUi() : base()
    {
        {} return;
    }
}
