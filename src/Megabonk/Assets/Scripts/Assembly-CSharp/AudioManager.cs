using System.Collections.Generic;
using UnityEngine.Audio;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4644

using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AudioManager : MonoBehaviour
{
    public AudioSource xp; // 0x20
    public AudioSource gold; // 0x28
    public AudioSource silver; // 0x30
    public AudioSource dungeonDoorEnter; // 0x38
    [global::System.NonSerialized] public float xpPitch; // 0x40
    [global::System.NonSerialized] public float xpPitchDefault; // 0x44
    [global::System.NonSerialized] public float xpPitchMax; // 0x48
    [global::System.NonSerialized] public float baseXpVolume; // 0x4c
    [global::System.NonSerialized] public float baseGoldVolume; // 0x50
    public RandomSfx uiClick; // 0x58
    public RandomSfx uiSelect; // 0x60
    public RandomSfx uiInputSet; // 0x68
    public RandomSfx uiAbort; // 0x70
    public RandomSfx customSfx; // 0x78
    public RandomSfx purchaseSfx; // 0x80
    public RandomSfx bullseye; // 0x88
    public RandomSfx newMenuButton; // 0x90
    public static AudioManager Instance; // static @0x0
    [global::System.NonSerialized] public float xpAndGoldVolume; // 0x98
    [global::System.NonSerialized] public int xpPerInterval; // 0x9c
    [global::System.NonSerialized] public int goldPerInterval; // 0xa0
    [global::System.NonSerialized] public float interval; // 0xa4
    [global::System.NonSerialized] public float nextIntervalCheck; // 0xa8
    [global::System.NonSerialized] public int maxPerInterval; // 0xac
    [global::System.NonSerialized] public int minPerInterval; // 0xb0
    [global::System.NonSerialized] public float xpVolumeMultiplier; // 0xb4
    [global::System.NonSerialized] public float goldVolumeMultiplier; // 0xb8
    [global::System.NonSerialized] public float nextMenuSelectTime; // 0xbc
    [global::System.NonSerialized] public float nextMenuEnterTime; // 0xc0
    [global::System.NonSerialized] public float minSelectInterval; // 0xc4
    [global::System.NonSerialized] public bool queueSelect; // 0xc8
    [global::System.NonSerialized] public bool queueEnter; // 0xc9
    // RVA: 0x34BBC0 VA: 0x18034BBC0
    public void Awake()
    {
        if (AudioManager.Instance != null)
        {
            UnityEngine.Object.Destroy(this.gameObject);
            return;
        }
        AudioManager.Instance = this;
        if (this.xp != null) this.baseXpVolume = this.xp.volume;
        if (this.gold != null) this.baseGoldVolume = this.gold.volume;
    }
    // RVA: 0x34C310 VA: 0x18034C310
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.UpdateVolumes);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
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
    }
    // RVA: 0x34BD70 VA: 0x18034BD70
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.UpdateVolumes);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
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
    // RVA: 0x34BFD0 VA: 0x18034BFD0
    public void OnSettingUpdate(string settingName, object oldValue, object newValue)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            return;
        }
        if ((SaveManager.__field_Instance).config == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if (saveManager2.config == null)
            {
                var obj3 = saveManager2.config;
            }
            else
            {
                CFAudioSettings cfAudioSettings1 = saveManager2.config.cfAudioSettings;
                if (cfAudioSettings1 != null)
                {
                    this.xpAndGoldVolume = cfAudioSettings1.xp_and_gold;
                    var obj5 = cfAudioSettings1.xp_and_gold;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34BFD0 VA: 0x18034BFD0
    public void UpdateVolumes()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            return;
        }
        if ((SaveManager.__field_Instance).config == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if (saveManager2.config == null)
            {
                var obj3 = saveManager2.config;
            }
            else
            {
                CFAudioSettings cfAudioSettings1 = saveManager2.config.cfAudioSettings;
                if (cfAudioSettings1 != null)
                {
                    this.xpAndGoldVolume = cfAudioSettings1.xp_and_gold;
                    var obj5 = cfAudioSettings1.xp_and_gold;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34C2E0 VA: 0x18034C2E0
    public void PlayXp()
    {
        if (this.xp == null) return;
        this.xp.Play();
        this.xpPerInterval++;
    }
    // RVA: 0x34C1B0 VA: 0x18034C1B0
    public void PlayGold()
    {
        if (this.gold == null) return;
        this.gold.Play();
        this.goldPerInterval++;
    }
    // RVA: 0x34C2C0 VA: 0x18034C2C0
    public void PlaySilver()
    {
        if (this.silver != null) this.silver.Play();
    }
    // RVA: 0x34C1E0 VA: 0x18034C1E0
    public void PlayNewMenuButton()
    {
        if (this.newMenuButton != null) this.newMenuButton.Play(0f, 1f);
    }
    // RVA: 0x34C570 VA: 0x18034C570
    public void Update()
    {
        // 0.4f from 0x34C5EA
        float k = Mathf.Clamp01(Time.deltaTime * 0.4f);
        if (this.xp != null)
            this.xp.volume = Mathf.Lerp(this.xp.volume, this.xpVolumeMultiplier * this.baseXpVolume * this.xpAndGoldVolume, k);
        if (this.gold != null)
            this.gold.volume = Mathf.Lerp(this.gold.volume, this.goldVolumeMultiplier * this.baseGoldVolume * this.xpAndGoldVolume, k);

        if (this.nextIntervalCheck > MyTime.time) return;
        this.nextIntervalCheck = MyTime.time + this.interval;
        this.xpVolumeMultiplier = Au_IntervalVolume(this.xpPerInterval, this.minPerInterval, this.maxPerInterval);
        this.goldVolumeMultiplier = Au_IntervalVolume(this.goldPerInterval, this.minPerInterval, this.maxPerInterval);
        this.xpPerInterval = 0;
        this.goldPerInterval = 0;
    }
    // RVA: 0x34BD00 VA: 0x18034BD00
    public void LateUpdate()
    {
        if (this.queueEnter)
        {
            if (this.uiClick != null) this.uiClick.Play(0f, 1f);
        }
        else if (this.queueSelect)
        {
            if (this.uiSelect != null) this.uiSelect.Play(0f, 1f);
        }
        this.queueSelect = false;
        this.queueEnter = false;
    }
    // RVA: 0x34C130 VA: 0x18034C130
    public void PlayButtonSelect()
    {
        float real2;
        float real1 = Time.time;
        if ((this.nextMenuSelectTime > real1) == true)
        {
            real2 = this.nextMenuSelectTime;
        }
        else
        {
            float real3 = Time.time;
            if ((this.nextMenuEnterTime > real3) == true)
            {
                real2 = this.nextMenuEnterTime;
            }
            else
            {
                float real4 = Time.time;
                float real5 = real4 + this.minSelectInterval;
                this.queueSelect = true;
                this.nextMenuSelectTime = real5;
            }
        }
    }
    // RVA: 0x34C0E0 VA: 0x18034C0E0
    public void PlayButtonEnter()
    {
        float real1 = Time.time;
        if ((this.nextMenuEnterTime > real1) == true)
        {
            float real2 = this.nextMenuEnterTime;
        }
        else
        {
            float real3 = Time.time;
            float real4 = real3 + this.minSelectInterval;
            this.queueEnter = true;
            this.nextMenuEnterTime = real4;
        }
    }
    // RVA: 0x34C210 VA: 0x18034C210
    public void PlaySfx(AudioClip clip)
    {
        if (this.customSfx == null) return;
        this.customSfx.sounds = new AudioClip[] { clip };
        this.customSfx.Play(0f, 1f);
    }
    // RVA: 0x34BCD0 VA: 0x18034BCD0
    public void Bullseye()
    {
        if (this.bullseye != null) this.bullseye.Play(0f, 1f);
    }
    // RVA: 0x34C190 VA: 0x18034C190
    public void PlayDungeonDoorEnter()
    {
        if (this.dungeonDoorEnter != null) this.dungeonDoorEnter.Play();
    }
    // RVA: 0x34C820 VA: 0x18034C820
    public AudioManager() : base()
    {
        this.xpPitchDefault = 0.8f;
        this.xpPitchMax = 1.8f;
        this.xpAndGoldVolume = 1.0f;
        this.interval = 2.0f;
        this.maxPerInterval = 60;
        this.minPerInterval = 20;
        this.xpVolumeMultiplier = 1.0f;
        this.goldVolumeMultiplier = 1.0f;
        this.minSelectInterval = 0.06f;
        {} return;
    }
}
