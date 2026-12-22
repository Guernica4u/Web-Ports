using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4954

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI t_timerRun; // 0x20
    public TextMeshProUGUI t_timerStage; // 0x28
    public TextMeshProUGUI t_timerSpeedrun; // 0x30
    [global::System.NonSerialized] public float fontSizeDefault; // 0x38
    [global::System.NonSerialized] public bool isRed; // 0x3c
    [global::System.NonSerialized] public ChallengeModifierSpeedrun speedrunModifier; // 0x40
    [global::System.NonSerialized] public int lastRunMinutes; // 0x48
    [global::System.NonSerialized] public int lastRunSeconds; // 0x4c
    [global::System.NonSerialized] public int lastStageMinutes; // 0x50
    [global::System.NonSerialized] public int lastStageSeconds; // 0x54
    // RVA: 0x5363C0 VA: 0x1805363C0
    public void Start()
    {
        if (this.t_timerStage == null)
        {
            throw new NullReferenceException();
        }
        this.fontSizeDefault = this.t_timerStage.fontSize;
        this.UpdateTimers(); return;
    }
    // RVA: 0x5361A0 VA: 0x1805361A0
    public void FixedUpdate()
    {
        if (GameManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        if (!GameManager.Instance.isPlaying)
        {
            return;
        }
        this.UpdateTimers(); return;
    }
    // RVA: 0x536790 VA: 0x180536790
    public void UpdateTimers()
    {
        this.UpdateTimer(MyTime.runTimer, this.t_timerRun, true, ref this.lastRunMinutes, ref this.lastRunSeconds, false);
        if (EnemyManager.Instance == null || !EnemyManager.Instance.enabledWaves) return;
        GameManager gm = GameManager.Instance;
        bool crypt = gm.__field_isCrypt;
        float t;
        if (crypt)
        {
            if (!gm.__field_isDungeonTimerStarted) { this.t_timerStage.text = string.Empty; return; }
            if (!this.isRed)
            {
                this.isRed = true;
                this.t_timerStage.color = Color.red;
                this.t_timerStage.fontSize = 50f;
            }
            t = Mathf.Clamp(gm.__field_dungeonTimeToComplete - MyTime.cryptTimer, 0f, gm.__field_dungeonTimeToComplete);
        }
        else
        {
            bool swarm = EnemyManager.Instance.IsFinalSwarm();
            if (swarm != this.isRed)
            {
                this.isRed = swarm;
                this.t_timerStage.color = swarm ? Color.red : Color.white;
            }
            if (swarm) t = MyTime.finalSwarmTimer;
            else { float max = gm.GetStageTimeMax(); t = Mathf.Clamp(max - MyTime.stageTimer, 0f, max); }
        }
        this.UpdateTimer(t, this.t_timerStage, crypt, ref this.lastStageMinutes, ref this.lastStageSeconds, true);
        if (!crypt && this.t_timerStage.fontSize > this.fontSizeDefault) this.t_timerStage.fontSize = this.fontSizeDefault;
    }
    // RVA: 0x536200 VA: 0x180536200
    public float GetForcedTime()
    {
        if (!ChallengesTracker.HasChallengeModifier("speedrun")) return -1f;
        foreach (var m in ChallengesTracker.challengeModifiers)
            if (m is ChallengeModifierSpeedrun s) return Mathf.Max(0f, s.timeLimitMinutes * 60f - MyTime.runTimer);
        return -1f;
    }
    // RVA: 0x5363F0 VA: 0x1805363F0
    public void UpdateTimer(float time, TextMeshProUGUI textMesh, bool useClock, ref int lastMinutes, ref int lastSeconds, bool useSpeedrunModifier)
    {
        if (useSpeedrunModifier)
        {
            float forced = this.GetForcedTime();
            if (forced >= 0f) time = Mathf.Min(time, forced);
        }
        int m = Mathf.FloorToInt(time / 60f), s = Mathf.FloorToInt(time % 60f);
        if (lastMinutes == m && lastSeconds == s) return;
        lastMinutes = m;
        lastSeconds = s;
        textMesh.text = string.Format(useClock ? "<size=110%><sprite name=clock></size> {0}:{1:00}" : "{0}:{1:00}", m, s);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GameTimer() : base()
    {
        {} return;
    }
}
