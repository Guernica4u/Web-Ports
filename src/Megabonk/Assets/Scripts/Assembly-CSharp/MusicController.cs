using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4649

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MusicController : MonoBehaviour
{
    public static MusicController Instance; // static @0x0
    public AudioSource musicSource; // 0x20
    public AudioLowPassFilter lowpassFilter; // 0x28
    [global::System.NonSerialized] public float volumeMultiplier; // 0x30
    [global::System.NonSerialized] public float desiredVolumeMultiplier; // 0x34
    [global::System.NonSerialized] public float desiredVolume; // 0x38
    [global::System.NonSerialized] public float desiredLowpass; // 0x3c
    public MusicTrack menuMusicTrack; // 0x40
    [global::System.NonSerialized] public MusicTrack currentTrack; // 0x48
    [global::System.NonSerialized] public bool isPlayingIntro; // 0x50
    [global::System.NonSerialized] public float introLength; // 0x54
    [global::System.NonSerialized] public float defaultPitch; // 0x58
    [global::System.NonSerialized] public float nextCheckTime; // 0x5c
    [global::System.NonSerialized] public float checkCooldown; // 0x60
    [global::System.NonSerialized] public FinalFightController finalFightController; // 0x68
    [global::System.NonSerialized] public int lowpassLow; // 0x70
    [global::System.NonSerialized] public float currentDangerPitch; // 0x74
    [global::System.NonSerialized] public Dictionary<MusicPauseZone, float> zoneInfluences; // 0x78
    [global::System.NonSerialized] public float zoneMultiplier; // 0x80
    // RVA: 0x357FF0 VA: 0x180357FF0
    public void Awake()
    {
        MusicController musicController1 = MusicController.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (musicController1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            MusicController.Instance = this;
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
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate2 = Delegate.Combine(action31, action32);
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
            Action action4 = ChestWindowUi.A_Open;
            Action action5 = new Action(this.OnChestOpening);
            Delegate delegate3 = Delegate.Combine(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Open = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Open = null;
            }
            Action action8 = ChestWindowUi.A_Close;
            Action action9 = new Action(this.OnChestClosed);
            Delegate delegate4 = Delegate.Combine(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Close = action10;
                Action action11 = delegate4 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Close = null;
            }
            Action action12 = GameManager.A_StageStarted;
            Action action13 = new Action(this.OnStageStarted);
            Delegate delegate5 = Delegate.Combine(action12, action13);
            if (delegate5 != null)
            {
                Action action14 = delegate5 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action14;
                Action action15 = delegate5 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            Action action16 = MainMenu.A_MenuOpened;
            Action action17 = new Action(this.OnMainMenu);
            Delegate delegate6 = Delegate.Combine(action16, action17);
            if (delegate6 != null)
            {
                Action action18 = delegate6 as Action;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action18;
                Action action19 = delegate6 as Action;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            Action action20 = TransitionUI.A_MapTransitionStart;
            Action action21 = new Action(this.OnSceneTransitionStart);
            Delegate delegate7 = Delegate.Combine(action20, action21);
            if (delegate7 != null)
            {
                Action action22 = delegate7 as Action;
                if (action22 == null)
                {
                    throw new InvalidCastException();
                }
                TransitionUI.A_MapTransitionStart = action22;
                Action action23 = delegate7 as Action;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TransitionUI.A_MapTransitionStart = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action<bool> action110 = MyTime.A_Pause;
            Action<bool> action111 = new Action<bool>(this.OnPause);
            Delegate delegate8 = Delegate.Combine(action110, action111);
            if (delegate8 != null)
            {
                Action<bool> action112 = delegate8 as Action<bool>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Pause = action112;
                Action<bool> action113 = delegate8 as Action<bool>;
                if (action113 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Pause = null;
            }
            return;
        }
    }
    // RVA: 0x3588D0 VA: 0x1803588D0
    public void OnDestroy()
    {
        MusicController musicController1 = MusicController.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (musicController1 != this)
        {
            return;
        }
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
        Action action4 = ChestWindowUi.A_Open;
        Action action5 = new Action(this.OnChestOpening);
        Delegate delegate3 = Delegate.Remove(action4, action5);
        if (delegate3 != null)
        {
            Action action6 = delegate3 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            ChestWindowUi.A_Open = action6;
            Action action7 = delegate3 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChestWindowUi.A_Open = null;
        }
        Action action8 = ChestWindowUi.A_Close;
        Action action9 = new Action(this.OnChestClosed);
        Delegate delegate4 = Delegate.Remove(action8, action9);
        if (delegate4 != null)
        {
            Action action10 = delegate4 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            ChestWindowUi.A_Close = action10;
            Action action11 = delegate4 as Action;
            if (action11 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChestWindowUi.A_Close = null;
        }
        Action action12 = GameManager.A_StageStarted;
        Action action13 = new Action(this.OnStageStarted);
        Delegate delegate5 = Delegate.Remove(action12, action13);
        if (delegate5 != null)
        {
            Action action14 = delegate5 as Action;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_StageStarted = action14;
            Action action15 = delegate5 as Action;
            if (action15 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_StageStarted = null;
        }
        Action action16 = MainMenu.A_MenuOpened;
        Action action17 = new Action(this.OnMainMenu);
        Delegate delegate6 = Delegate.Remove(action16, action17);
        if (delegate6 != null)
        {
            Action action18 = delegate6 as Action;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
            MainMenu.A_MenuOpened = action18;
            Action action19 = delegate6 as Action;
            if (action19 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MainMenu.A_MenuOpened = null;
        }
        Action action20 = TransitionUI.A_transitionStart;
        Action action21 = new Action(this.OnSceneTransitionStart);
        Delegate delegate7 = Delegate.Remove(action20, action21);
        if (delegate7 != null)
        {
            Action action22 = delegate7 as Action;
            if (action22 == null)
            {
                throw new InvalidCastException();
            }
            TransitionUI.A_transitionStart = action22;
            Action action23 = delegate7 as Action;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            TransitionUI.A_transitionStart = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action110 = MyTime.A_Pause;
        Action<bool> action111 = new Action<bool>(this.OnPause);
        Delegate delegate8 = Delegate.Remove(action110, action111);
        if (delegate8 != null)
        {
            Action<bool> action112 = delegate8 as Action<bool>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action112;
            Action<bool> action113 = delegate8 as Action<bool>;
            if (action113 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x3593D0 VA: 0x1803593D0
    public void OnStageStarted()
    {
        this.desiredVolumeMultiplier = 0f;
        if (this.zoneInfluences == null)
        {
            Mu_Log("OnStageStarted: zoneInfluences is null");
            return;
        }
        this.zoneInfluences.Clear();
        this.zoneMultiplier = 1f;

        if (MapController.isFinalBossStage) return;

        RunConfig runConfig = MapController.runConfig;
        if (runConfig == null)
        {
            Mu_Log("OnStageStarted: MapController.runConfig is null");
            return;
        }
        MusicTrack track = MusicUtility.GetMusicTrackToPlay(runConfig);
        this.PlayMusicTrack(track);
        this.desiredVolume = 1f;
        if (this.musicSource == null)
        {
            Mu_Log("OnStageStarted: musicSource is null on MusicController (scene reference not bound)");
            return;
        }
        this.musicSource.volume = 1f;
    }
    // RVA: 0x359370 VA: 0x180359370
    public void OnSceneTransitionStart()
    {
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("OnSceneTransitionStart: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.desiredVolumeMultiplier = 0f;
    }
    // RVA: 0x3598E0 VA: 0x1803598E0
    public void StopMusic()
    {
        this.desiredVolumeMultiplier = 0.0f;
    }
    // RVA: 0x359780 VA: 0x180359780
    public void PlayStageMusic()
    {
        RunConfig runConfig = MapController.runConfig;
        if (runConfig == null)
        {
            Mu_Log("PlayStageMusic: MapController.runConfig is null");
            return;
        }
        MusicTrack track = MusicUtility.GetMusicTrackToPlay(runConfig);
        this.PlayMusicTrack(track);
        this.desiredVolume = 1f;
        if (this.musicSource == null)
        {
            Mu_Log("PlayStageMusic: musicSource is null on MusicController (scene reference not bound)");
            return;
        }
        this.musicSource.volume = 1f;
    }
    // RVA: 0x359540 VA: 0x180359540
    public void PlayMenuTrack()
    {
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("PlayMenuTrack: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.PlayMusicTrack(this.menuMusicTrack);
        this.desiredVolume = 0.75f;
        if (this.musicSource != null) this.musicSource.volume = 0.75f;
        else Mr_Log("PlayMenuTrack: musicSource is null");
    }
    // RVA: 0x3595C0 VA: 0x1803595C0
    public void PlayMusicTrack(MusicTrack musicTrack)
    {
        if (this.currentTrack != null && this.currentTrack != musicTrack)
            this.currentTrack.UnloadFromMemory();

        if (this.currentTrack == musicTrack)
        {
            // Same track requested again: only restart when the volume was faded out.
            if (float.IsNaN(this.desiredVolumeMultiplier)) return;
            if (this.desiredVolumeMultiplier != 0f) return;
        }

        this.currentTrack = musicTrack;
        if (musicTrack == null)
        {
            Mu_Log("PlayMusicTrack: musicTrack is null (GetMusicTrackToPlay returned no track)");
            return;
        }
        musicTrack.LoadToMemory();

        if (this.musicSource == null)
        {
            Mu_Log("PlayMusicTrack: musicSource is null on MusicController (scene reference not bound)");
            return;
        }

        if (musicTrack.intro != null)
        {
            this.musicSource.clip = musicTrack.intro;
            this.musicSource.loop = false;
            this.isPlayingIntro = true;
            this.introLength = musicTrack.intro.length;
        }
        else
        {
            this.musicSource.loop = true;
            this.isPlayingIntro = false;
            this.musicSource.clip = musicTrack.loop;
        }
        this.musicSource.Play();
        this.desiredVolumeMultiplier = 1f;
    }
    // RVA: 0x359130 VA: 0x180359130
    public void OnMainMenu()
    {
        this.currentDangerPitch = 1f;
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("OnMainMenu: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.PlayMusicTrack(this.menuMusicTrack);
        this.desiredVolume = 0.75f;
        if (this.musicSource != null) this.musicSource.volume = 0.75f;
        else Mr_Log("OnMainMenu: musicSource is null");
        // Original dereferences DataManager.Instance.unsortedMusic directly.
        DataManager dataManager = DataManager.Instance;
        if (dataManager == null)
        {
            Mr_Log("OnMainMenu: DataManager.Instance is null");
            return;
        }
        if (dataManager.unsortedMusic == null)
        {
            Mr_Log("OnMainMenu: DataManager.unsortedMusic is null");
            return;
        }
        foreach (MusicTrack musicTrack in dataManager.unsortedMusic)
        {
            if (musicTrack == null) continue;
            if (musicTrack != this.menuMusicTrack) musicTrack.UnloadFromMemory();
        }
    }
    // RVA: 0x35A110 VA: 0x18035A110
    public void Update()
    {
        if (this.isPlayingIntro)
        {
            // Original dereferences musicSource and currentTrack directly.
            if (this.musicSource == null)
            {
                Mr_Log("Update: musicSource is null; intro skipped");
                this.isPlayingIntro = false;
            }
            else if (this.musicSource.time >= this.introLength - 0.02f || !this.musicSource.isPlaying)
            {
                if (this.currentTrack == null)
                {
                    Mr_Log("Update: currentTrack is null; intro skipped");
                    this.isPlayingIntro = false;
                }
                else
                {
                    this.musicSource.clip = this.currentTrack.loop;
                    this.musicSource.loop = true;
                    this.musicSource.Play();
                    this.isPlayingIntro = false;
                }
            }
        }

        this.UpdateZoneInfluences();
        this.volumeMultiplier = Mathf.Lerp(this.volumeMultiplier, this.desiredVolumeMultiplier, Mathf.Clamp01(Time.deltaTime * 3f));
        if (this.musicSource != null)
        {
            this.musicSource.volume = this.volumeMultiplier * this.desiredVolume * this.zoneMultiplier;
        }
        else
        {
            Mr_Log("Update: musicSource is null");
        }
        this.UpdateDesiredLowpass();
        if (this.lowpassFilter != null)
        {
            this.lowpassFilter.cutoffFrequency = Mathf.Lerp(this.lowpassFilter.cutoffFrequency, this.desiredLowpass, Mathf.Clamp01(Time.deltaTime * 8f));
        }
        else
        {
            Mr_Log("Update: lowpassFilter is null");
        }
        this.UpdatePitch();
    }
    // RVA: 0x359C90 VA: 0x180359C90
    public void UpdatePitch()
    {
        MyPlayer myPlayer = MyPlayer.Instance;
        if (myPlayer == null)
        {
            this.Mr_ResetPitchToDefault();
            return;
        }

        // Original dereferences SaveManager.Instance.config.cfVisualsSettings directly.
        SaveManager saveManager = SaveManager.Instance;
        if (saveManager != null && saveManager.config != null && saveManager.config.cfVisualsSettings != null &&
            saveManager.config.cfVisualsSettings.low_hp_effects != 0)
        {
            if (myPlayer.playerEffects != null)
            {
                float dangerRatio = myPlayer.playerEffects.GetDangerRatioMusic();
                if (dangerRatio > 0.01f)
                {
                    float targetPitch = (1f - dangerRatio * 0.25f) * this.defaultPitch;
                    this.currentDangerPitch = Mathf.Lerp(this.currentDangerPitch, targetPitch, Mathf.Clamp01(Time.deltaTime * 0.5f));
                }
                else if (this.currentDangerPitch >= 0.99f)
                {
                    this.currentDangerPitch = 1f;
                }
                else
                {
                    this.currentDangerPitch = Mathf.Lerp(this.currentDangerPitch, 1f, Mathf.Clamp01(Time.deltaTime + Time.deltaTime));
                }
                if (this.musicSource != null) this.musicSource.pitch = this.currentDangerPitch;
                else Mr_Log("UpdatePitch: musicSource is null");
                return;
            }
            // Original NREs here; fall back to the default pitch instead.
            Mr_Log("UpdatePitch: MyPlayer.playerEffects is null");
        }
        this.Mr_ResetPitchToDefault();
    }
    // RVA: 0x3598F0 VA: 0x1803598F0
    public void UpdateDesiredLowpass()
    {
        if (this.nextCheckTime > Time.time) return;
        this.desiredLowpass = 22000f;
        this.nextCheckTime = Time.time + this.checkCooldown;
        if (MyTime.paused) this.desiredLowpass = (float)this.lowpassLow;

        MapData currentMap = MapController.currentMap;
        if (currentMap != null && currentMap.eMap == EMap.Graveyard)
        {
            // Original checks RsgController.Instance != null, then dereferences roomBoss.
            RsgController rsgController = RsgController.Instance;
            if (rsgController != null && rsgController.roomBoss != null && rsgController.roomBoss.isBossDefeated)
            {
                // Original dereferences GameManager.Instance directly.
                if (GameManager.Instance != null && !GameManager.Instance.IsFinalSwarm())
                    this.desiredLowpass = (float)this.lowpassLow;
                else if (GameManager.Instance == null)
                    Mr_Log("UpdateDesiredLowpass: GameManager.Instance is null");
            }
        }

        if (!MapController.isFinalBossStage) return;
        if (this.finalFightController == null)
        {
            this.finalFightController = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
            return;
        }
        if (!this.finalFightController.isBossDefeated) return;
        if (GameManager.Instance == null)
        {
            Mr_Log("UpdateDesiredLowpass: GameManager.Instance is null");
            return;
        }
        if (GameManager.Instance.IsFinalSwarm()) return;
        this.desiredLowpass = (float)this.lowpassLow;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnSettingUpdated(string name, object oldValue, object newValue)
    {
    }
    // RVA: 0x3598B0 VA: 0x1803598B0
    public void SetMusicVolume(float volume)
    {
        this.desiredVolume = volume;
        if (this.musicSource != null) this.musicSource.volume = volume;
        else Mr_Log("SetMusicVolume: musicSource is null");
    }
    // RVA: 0x359840 VA: 0x180359840
    public void RegisterZoneInfluence(MusicPauseZone zone, float influence)
    {
        if (this.zoneInfluences == null)
        {
            Mr_Log("RegisterZoneInfluence: zoneInfluences is null");
            return;
        }
        this.zoneInfluences[zone] = influence;
    }
    // RVA: 0x359F10 VA: 0x180359F10
    public void UpdateZoneInfluences()
    {
        this.zoneMultiplier = Mathf.Lerp(this.zoneMultiplier, 1f, Mathf.Clamp01(Time.deltaTime));
        if (this.zoneInfluences == null)
        {
            Mr_Log("UpdateZoneInfluences: zoneInfluences is null");
            return;
        }
        foreach (float influence in this.zoneInfluences.Values)
        {
            if (this.zoneMultiplier > influence)
            {
                this.zoneMultiplier = Mathf.Lerp(this.zoneMultiplier, influence, Mathf.Clamp01(Time.deltaTime * 7f));
            }
        }
    }
    // RVA: 0x359320 VA: 0x180359320
    public void OnPlayerDied()
    {
        AudioSource audioSource = this.GetComponent<AudioSource>();
        if (audioSource != null) audioSource.Stop();
        else Mr_Log("OnPlayerDied: no AudioSource on MusicController");
    }
    // RVA: 0x3588C0 VA: 0x1803588C0
    public void OnChestOpening()
    {
        this.desiredVolumeMultiplier = 0.2f;
    }
    // RVA: 0x3588B0 VA: 0x1803588B0
    public void OnChestClosed()
    {
        this.desiredVolumeMultiplier = 1.0f;
    }
    // RVA: 0x359310 VA: 0x180359310
    public void OnPause(bool p)
    {
        this.UpdateDesiredLowpass(); return;
    }
    // RVA: 0x359310 VA: 0x180359310
    public void RefreshFilter()
    {
        this.UpdateDesiredLowpass(); return;
    }
    // RVA: 0x35A2F0 VA: 0x18035A2F0
    public MusicController() : base()
    {
        this.volumeMultiplier = 1.0f;
        this.desiredVolumeMultiplier = 1.0f;
        this.desiredVolume = 1.0f;
        this.desiredLowpass = 22000.0f;
        this.defaultPitch = 1.0f;
        this.checkCooldown = 0.05f;
        this.lowpassLow = 600;
        this.currentDangerPitch = 1.0f;
        Dictionary<MusicPauseZone, float> dictionary21 = new Dictionary<MusicPauseZone, float>();
        this.zoneInfluences = dictionary21;
        this.zoneMultiplier = 1.0f;
        {} return;
    }
}
