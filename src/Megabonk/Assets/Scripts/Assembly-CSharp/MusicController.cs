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
        object obj1;
        this.desiredVolumeMultiplier = 0.0f;
        if (this.zoneInfluences == null)
        {
            obj1 = this.zoneInfluences;
        }
        else
        {
            this.zoneInfluences.Clear();
            this.zoneMultiplier = 1.0f;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                return;
            }
            RunConfig runConfig1 = MapController.runConfig;
            RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
            MusicTrack musicTrack1 = MusicUtility.GetMusicTrackToPlay(runConfig1);
            this.PlayMusicTrack(musicTrack1);
            this.desiredVolume = 1.0f;
            if (this.musicSource == null)
            {
                obj1 = this.musicSource;
            }
            else
            {
                this.musicSource.volume = 1.0f; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x359370 VA: 0x180359370
    public void OnSceneTransitionStart()
    {
        if (this.zoneInfluences == null)
        {
            throw new NullReferenceException();
        }
        this.zoneInfluences.Clear();
        this.zoneMultiplier = 1.0f;
        this.desiredVolumeMultiplier = 0.0f;
    }
    // RVA: 0x3598E0 VA: 0x1803598E0
    public void StopMusic()
    {
        this.desiredVolumeMultiplier = 0.0f;
    }
    // RVA: 0x359780 VA: 0x180359780
    public void PlayStageMusic()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        RunConfig runConfig1 = MapController.runConfig;
        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
        MusicTrack musicTrack1 = MusicUtility.GetMusicTrackToPlay(runConfig1);
        this.PlayMusicTrack(musicTrack1);
        this.desiredVolume = 1.0f;
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.volume = 1.0f; return;
    }
    // RVA: 0x359540 VA: 0x180359540
    public void PlayMenuTrack()
    {
        object obj1;
        if (this.zoneInfluences == null)
        {
            obj1 = this.zoneInfluences;
        }
        else
        {
            this.zoneInfluences.Clear();
            this.zoneMultiplier = 1.0f;
            this.PlayMusicTrack(this.menuMusicTrack);
            this.desiredVolume = 0.75f;
            if (this.musicSource == null)
            {
                obj1 = this.musicSource;
            }
            else
            {
                this.musicSource.volume = 0.75f; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3595C0 VA: 0x1803595C0
    public void PlayMusicTrack(MusicTrack musicTrack)
    {
        object obj8;
        MusicTrack musicTrack1 = this.currentTrack;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (musicTrack1 != null)
        {
            goto L_180359778;
        }
        L_18035966e:
        MusicTrack musicTrack2 = this.currentTrack;
        if (musicTrack2 == musicTrack)
        {
            goto L_18035977a;
        }
        L_18035969c:
        this.currentTrack = musicTrack;
        if (musicTrack != null)
        {
            goto L_18035977c;
        }
        L_180359777:
        throw new NullReferenceException();
        L_18035977c:
        musicTrack.LoadToMemory();
        AudioClip audioClip1 = musicTrack.intro;
        bool flag3 = (audioClip1 != null);
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        if (flag3)
        {
            this.musicSource.clip = musicTrack.intro;
            if (this.musicSource == null)
            {
                throw new NullReferenceException();
            }
            this.musicSource.loop = false;
            this.isPlayingIntro = true;
            if (musicTrack.intro == null)
            {
                throw new NullReferenceException();
            }
            float real1 = musicTrack.intro.length;
            this.introLength = real1;
        }
        else
        {
            this.musicSource.loop = true;
            this.isPlayingIntro = false;
            if (this.musicSource == null)
            {
                throw new NullReferenceException();
            }
            this.musicSource.clip = musicTrack.loop;
        }
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.Play();
        this.desiredVolumeMultiplier = 1.0f;
        return;
        goto L_18035977b;
        L_18035977a:
        float real2 = this.desiredVolumeMultiplier;
        if (float.IsNaN(real2))
        {
            return;
        }
        if (!(this.desiredVolumeMultiplier == 0f || float.IsNaN(this.desiredVolumeMultiplier)))
        {
            return;
        }
        goto L_18035969c;
        L_18035977b:
        goto L_180359779;
        L_180359778:
        MusicTrack musicTrack3 = this.currentTrack;
        if (!(musicTrack3 != musicTrack))
        {
            goto L_18035966e;
        }
        if (this.currentTrack == null)
        {
            throw new NullReferenceException();
        }
        this.currentTrack.UnloadFromMemory();
        goto L_18035966e;
        L_180359779: ;
    }
    // RVA: 0x359130 VA: 0x180359130
    public void OnMainMenu()
    {
        object obj1;
        this.currentDangerPitch = 1.0f;
        if (this.zoneInfluences == null)
        {
            obj1 = this.zoneInfluences;
        }
        else
        {
            this.zoneInfluences.Clear();
            this.zoneMultiplier = 1.0f;
            this.PlayMusicTrack(this.menuMusicTrack);
            this.desiredVolume = 0.75f;
            if (this.musicSource == null)
            {
                obj1 = this.musicSource;
            }
            else
            {
                this.musicSource.volume = 0.75f;
                if (DataManager.Instance == null)
                {
                    var obj2 = DataManager.Instance;
                }
                else
                {
                    List<MusicTrack> list11 = DataManager.Instance.unsortedMusic;
                    if (list11 != null)
                    {
                        List<MusicTrack>.Enumerator list12 = list11.GetEnumerator();
                        List<MusicTrack>.Enumerator list13 = list12;
                        ;
                        long num1 = 0;
                        object obj7 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(list13.MoveNext()))
                                {
                                    break;
                                }
                                MusicTrack musicTrack1 = this.menuMusicTrack;
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                if (list13.Current != musicTrack1)
                                {
                                    if (list13.Current == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    list13.Current.UnloadFromMemory();
                                }
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                        }
                        list13.Dispose();
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_1803592fc:
        throw new NullReferenceException();
    }
    // RVA: 0x35A110 VA: 0x18035A110
    public void Update()
    {
        MusicTrack musicTrack1;
        if (this.isPlayingIntro)
        {
            goto L_18035a2df;
        }
        L_18035a1cc:
        this.UpdateZoneInfluences();
        float real1 = this.desiredVolumeMultiplier;
        float real2 = this.volumeMultiplier;
        float real3 = Time.deltaTime;
        float real4 = (0f > real3 * 3.0f) == true ? 0f : ((real3 * 3.0f) > (1.0f)) == false ? real3 * 3.0f : 1.0f;
        float real5 = (real1 - real2) * real4 + real2;
        this.volumeMultiplier = real5;
        if (this.musicSource != null)
        {
            goto L_18035a2e1;
        }
        var obj9 = this.musicSource;
        L_18035a2de:
        throw new NullReferenceException();
        L_18035a2e1:
        float real6 = real5 * this.desiredVolume * this.zoneMultiplier;
        this.musicSource.volume = real5 * this.desiredVolume * this.zoneMultiplier;
        this.UpdateDesiredLowpass();
        if (this.lowpassFilter == null)
        {
            throw new NullReferenceException();
        }
        AudioLowPassFilter audioLowPassFilter1 = this.lowpassFilter;
        float real7 = this.lowpassFilter.cutoffFrequency;
        float real8 = this.desiredLowpass;
        float real9 = Time.deltaTime;
        float real10 = (0f > real9 * 8.0f) == true ? 0f : ((real9 * 8.0f) > (1.0f)) == false ? real9 * 8.0f : 1.0f;
        audioLowPassFilter1.cutoffFrequency = (real8 - real7) * real10 + real7;
        this.UpdatePitch(); return;
        goto L_18035a2e0;
        L_18035a2df:
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        float real11 = this.musicSource.time;
        float real12 = this.introLength - 0.02f;
        if ((real11 >= real12) != true)
        {
            if (this.musicSource == null)
            {
                throw new NullReferenceException();
            }
            if (this.musicSource.isPlaying)
            {
                goto L_18035a1cc;
            }
        }
        if (this.currentTrack == null)
        {
            throw new NullReferenceException();
        }
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.clip = this.currentTrack.loop;
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.loop = true;
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.Play();
        this.isPlayingIntro = false;
        goto L_18035a1cc;
        L_18035a2e0: ;
    }
    // RVA: 0x359C90 VA: 0x180359C90
    public void UpdatePitch()
    {
        object obj4;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(myPlayer1 == null))
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.config == null)
                {
                    var obj6 = saveManager1.config;
                }
                else
                {
                    CFVisualsSettings cfVisualsSettings1 = saveManager1.config.cfVisualsSettings;
                    if (cfVisualsSettings1 != null)
                    {
                        if (saveManager1.config.cfVisualsSettings.low_hp_effects != 0)
                        {
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                if (myPlayer2.playerEffects == null)
                                {
                                    obj4 = myPlayer2.playerEffects;
                                }
                                else
                                {
                                    float real7;
                                    float real9;
                                    float real10;
                                    float real12;
                                    float real3 = myPlayer2.playerEffects.GetDangerRatioMusic();
                                    if ((real3 > 0.01f) == true)
                                    {
                                        float real4 = (1.0f - real3 * 0.25f) * this.defaultPitch;
                                        float real5 = this.currentDangerPitch;
                                        float real6 = Time.deltaTime;
                                        float real11;
                                        if ((0f > real6 * 0.5f) == true)
                                        {
                                            real7 = real4;
                                            real9 = 0f;
                                            real10 = real4;
                                            real11 = real5;
                                        }
                                        else if (((real6 * 0.5f) > (1.0f)) == false)
                                        {
                                            real9 = real6 * 0.5f;
                                            real10 = real4;
                                            real11 = real5;
                                        }
                                        else
                                        {
                                            real9 = 1.0f;
                                            real10 = real4;
                                            real11 = real5;
                                        }
                                        real12 = (real10 - real11) * real9 + real11;
                                    }
                                    else if ((this.currentDangerPitch >= 0.99f) == true)
                                    {
                                        real12 = 1.0f;
                                        float real13 = this.currentDangerPitch;
                                    }
                                    else
                                    {
                                        float real14 = this.currentDangerPitch;
                                        float real15 = Time.deltaTime;
                                        if ((0f > real15 + real15) == true)
                                        {
                                            real7 = 1.0f;
                                            real9 = 0f;
                                            real10 = real7;
                                            real12 = (real7 - real14) * real9 + real14;
                                        }
                                        else if (((real15 + real15) > (1.0f)) == false)
                                        {
                                            real9 = real15 + real15;
                                            real10 = 1.0f;
                                            real12 = (real10 - real14) * real9 + real14;
                                        }
                                        else
                                        {
                                            real9 = 1.0f;
                                            real10 = 1.0f;
                                            real12 = (real10 - real14) * real9 + real14;
                                        }
                                    }
                                    this.currentDangerPitch = real12;
                                    if (this.musicSource == null)
                                    {
                                        obj4 = this.musicSource;
                                    }
                                    else
                                    {
                                        this.musicSource.pitch = this.currentDangerPitch; return;
                                    }
                                }
                            }
                        }
                        else if (this.musicSource == null)
                        {
                            obj4 = this.musicSource;
                        }
                        else
                        {
                            float real2 = this.musicSource.pitch;
                            if (!(float.IsNaN(real2) || float.IsNaN(this.defaultPitch)))
                            {
                                if (real2 == this.defaultPitch || float.IsNaN(real2) || float.IsNaN(this.defaultPitch))
                                {
                                    return;
                                }
                            }
                            if (this.musicSource == null)
                            {
                                obj4 = this.musicSource;
                            }
                            else
                            {
                                this.musicSource.pitch = this.defaultPitch; return;
                            }
                        }
                    }
                }
            }
        }
        else if (this.musicSource == null)
        {
            obj4 = this.musicSource;
        }
        else
        {
            float real1 = this.musicSource.pitch;
            if (!(float.IsNaN(real1) || float.IsNaN(this.defaultPitch)))
            {
                if (real1 == this.defaultPitch || float.IsNaN(real1) || float.IsNaN(this.defaultPitch))
                {
                    return;
                }
            }
            if (this.musicSource == null)
            {
                obj4 = this.musicSource;
            }
            else
            {
                this.musicSource.pitch = this.defaultPitch; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3598F0 VA: 0x1803598F0
    public void UpdateDesiredLowpass()
    {
        object obj7;
        float real1 = Time.time;
        if ((this.nextCheckTime > real1) == true)
        {
            float real2 = this.nextCheckTime;
            return;
        }
        float real3 = Time.time;
        this.desiredLowpass = 22000.0f;
        this.nextCheckTime = real3 + this.checkCooldown;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            float real4 = (float)(this.lowpassLow);
            this.desiredLowpass = real4;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(mapData1 != null))
        {
            if (!MapController.isFinalBossStage)
            {
                return;
            }
            FinalFightController finalFightController1 = this.finalFightController;
            if (finalFightController1 == null)
            {
                FinalFightController finalFightController2 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                this.finalFightController = finalFightController2;
                return;
            }
            FinalFightController finalFightController3 = this.finalFightController;
            if (finalFightController3 != null)
            {
                if (!(finalFightController3.isBossDefeated))
                {
                    return;
                }
                if (GameManager.Instance == null)
                {
                    obj7 = GameManager.Instance;
                }
                else
                {
                    if (GameManager.Instance.IsFinalSwarm())
                    {
                        return;
                    }
                    this.desiredLowpass = (float)(this.lowpassLow);
                    return;
                }
            }
        }
        else
        {
            MapData mapData2 = MapController.__field_currentMap;
            if (mapData2 != null)
            {
                if ((MapController.__field_currentMap).eMap != EMap.Graveyard)
                {
                    if (!MapController.isFinalBossStage)
                    {
                        return;
                    }
                    var obj9 = this.finalFightController;
                    if (obj9 == null)
                    {
                        FinalFightController finalFightController4 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                        this.finalFightController = finalFightController4;
                        return;
                    }
                    FinalFightController finalFightController5 = this.finalFightController;
                    if (finalFightController5 != null)
                    {
                        if (!(finalFightController5.isBossDefeated))
                        {
                            return;
                        }
                        if (GameManager.Instance == null)
                        {
                            obj7 = GameManager.Instance;
                        }
                        else
                        {
                            if (GameManager.Instance.IsFinalSwarm())
                            {
                                return;
                            }
                            this.desiredLowpass = (float)(this.lowpassLow);
                            return;
                        }
                    }
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
                    RsgController rsgController1 = RsgController.Instance;
                    if (!(rsgController1 != null))
                    {
                        if (!MapController.isFinalBossStage)
                        {
                            return;
                        }
                        var obj13 = this.finalFightController;
                        if (obj13 == null)
                        {
                            FinalFightController finalFightController6 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                            this.finalFightController = finalFightController6;
                            return;
                        }
                        FinalFightController finalFightController7 = this.finalFightController;
                        if (finalFightController7 != null)
                        {
                            if (!(finalFightController7.isBossDefeated))
                            {
                                return;
                            }
                            if (GameManager.Instance == null)
                            {
                                obj7 = GameManager.Instance;
                            }
                            else
                            {
                                if (GameManager.Instance.IsFinalSwarm())
                                {
                                    return;
                                }
                                this.desiredLowpass = (float)(this.lowpassLow);
                                return;
                            }
                        }
                    }
                    else if (RsgController.Instance == null)
                    {
                        var obj16 = RsgController.Instance;
                    }
                    else
                    {
                        GraveyardBossRoom graveyardBossRoom1 = RsgController.Instance.roomBoss;
                        if (graveyardBossRoom1 != null)
                        {
                            if (!RsgController.Instance.roomBoss.isBossDefeated)
                            {
                                if (!MapController.isFinalBossStage)
                                {
                                    return;
                                }
                                var obj18 = this.finalFightController;
                                if (obj18 == null)
                                {
                                    FinalFightController finalFightController8 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                                    this.finalFightController = finalFightController8;
                                    return;
                                }
                                FinalFightController finalFightController9 = this.finalFightController;
                                if (finalFightController9 != null)
                                {
                                    if (!(finalFightController9.isBossDefeated))
                                    {
                                        return;
                                    }
                                    if (GameManager.Instance == null)
                                    {
                                        obj7 = GameManager.Instance;
                                    }
                                    else
                                    {
                                        if (GameManager.Instance.IsFinalSwarm())
                                        {
                                            return;
                                        }
                                        this.desiredLowpass = (float)(this.lowpassLow);
                                        return;
                                    }
                                }
                            }
                            else if (GameManager.Instance == null)
                            {
                                obj7 = GameManager.Instance;
                            }
                            else if (GameManager.Instance.IsFinalSwarm())
                            {
                                if (!MapController.isFinalBossStage)
                                {
                                    return;
                                }
                                var obj21 = this.finalFightController;
                                if (obj21 == null)
                                {
                                    FinalFightController finalFightController10 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                                    this.finalFightController = finalFightController10;
                                    return;
                                }
                                FinalFightController finalFightController11 = this.finalFightController;
                                if (finalFightController11 != null)
                                {
                                    if (!(finalFightController11.isBossDefeated))
                                    {
                                        return;
                                    }
                                    if (GameManager.Instance == null)
                                    {
                                        obj7 = GameManager.Instance;
                                    }
                                    else
                                    {
                                        if (GameManager.Instance.IsFinalSwarm())
                                        {
                                            return;
                                        }
                                        this.desiredLowpass = (float)(this.lowpassLow);
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                float real5 = (float)(this.lowpassLow);
                                this.desiredLowpass = real5;
                                if (!MapController.isFinalBossStage)
                                {
                                    return;
                                }
                                var obj24 = this.finalFightController;
                                if (obj24 == null)
                                {
                                    FinalFightController finalFightController12 = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
                                    this.finalFightController = finalFightController12;
                                    return;
                                }
                                FinalFightController finalFightController13 = this.finalFightController;
                                if (finalFightController13 != null)
                                {
                                    if (!(finalFightController13.isBossDefeated))
                                    {
                                        return;
                                    }
                                    if (GameManager.Instance == null)
                                    {
                                        obj7 = GameManager.Instance;
                                    }
                                    else
                                    {
                                        if (GameManager.Instance.IsFinalSwarm())
                                        {
                                            return;
                                        }
                                        this.desiredLowpass = (float)(this.lowpassLow);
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
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnSettingUpdated(string name, object oldValue, object newValue)
    {
    }
    // RVA: 0x3598B0 VA: 0x1803598B0
    public void SetMusicVolume(float volume)
    {
        this.desiredVolume = volume;
        if (this.musicSource == null)
        {
            throw new NullReferenceException();
        }
        this.musicSource.volume = volume; return;
    }
    // RVA: 0x359840 VA: 0x180359840
    public void RegisterZoneInfluence(MusicPauseZone zone, float influence)
    {
        if (this.zoneInfluences == null)
        {
            throw new NullReferenceException();
        }
        this.zoneInfluences[zone] = influence; return;
    }
    // RVA: 0x359F10 VA: 0x180359F10
    public void UpdateZoneInfluences()
    {
        float real1 = this.zoneMultiplier;
        float real2 = Time.deltaTime;
        float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
        float real4 = (1.0f - real1) * real3 + real1;
        this.zoneMultiplier = real4;
        if (this.zoneInfluences == null)
        {
            Dictionary<MusicPauseZone, float> dictionary21 = this.zoneInfluences;
        }
        else
        {
            Dictionary<MusicPauseZone, float>.ValueCollection dictionary22 = this.zoneInfluences.Values;
            if (dictionary22 != null)
            {
                Dictionary<MusicPauseZone, float>.ValueCollection.Enumerator dictionary23 = dictionary22.GetEnumerator();
                Dictionary<MusicPauseZone, float>.ValueCollection.Enumerator dictionary24 = dictionary23;
                ;
                long num1 = 0;
                object obj17 = null;
                try
                {
                    float real6 = 7.0f;
                    float real7 = 1.0f;
                    float real8 = 0f;
                    while (true)
                    {
                        if (!(dictionary24.MoveNext()))
                        {
                            break;
                        }
                        if ((this.zoneMultiplier > dictionary24.Current) == false)
                        {
                            var obj18 = this.zoneMultiplier;
                        }
                        else
                        {
                            float real9 = this.zoneMultiplier;
                            float real10 = Time.deltaTime;
                            float real11 = (real8 > real10 * real6) == true ? real8 : (real10 * real6 > real7) == false ? real10 * real6 : real7;
                            this.zoneMultiplier = (dictionary24.Current - real9) * real11 + real9;
                        }
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                }
                dictionary24.Dispose();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x359320 VA: 0x180359320
    public void OnPlayerDied()
    {
        AudioSource audioSource1 = (((Component)this)).GetComponent<AudioSource>();
        if (audioSource1 == null)
        {
            throw new NullReferenceException();
        }
        audioSource1.Stop(); return;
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
