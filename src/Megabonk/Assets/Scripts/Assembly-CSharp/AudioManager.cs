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
        AudioManager audioManager1 = AudioManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            AudioSource audioSource1;
            AudioManager.Instance = this;
            if (this.xp == null)
            {
                audioSource1 = this.xp;
            }
            else
            {
                float real1 = this.xp.volume;
                this.baseXpVolume = real1;
                if (this.gold == null)
                {
                    audioSource1 = this.gold;
                }
                else
                {
                    float real2 = this.gold.volume;
                    this.baseGoldVolume = real2;
                    return;
                }
            }
            throw new NullReferenceException();
        }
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
        if (this.xp == null)
        {
            throw new NullReferenceException();
        }
        this.xp.Play();
        this.xpPerInterval += 1;
    }
    // RVA: 0x34C1B0 VA: 0x18034C1B0
    public void PlayGold()
    {
        if (this.gold == null)
        {
            throw new NullReferenceException();
        }
        this.gold.Play();
        this.goldPerInterval += 1;
    }
    // RVA: 0x34C2C0 VA: 0x18034C2C0
    public void PlaySilver()
    {
        if (this.silver == null)
        {
            throw new NullReferenceException();
        }
        this.silver.Play(); return;
    }
    // RVA: 0x34C1E0 VA: 0x18034C1E0
    public void PlayNewMenuButton()
    {
        if (this.newMenuButton == null)
        {
            throw new NullReferenceException();
        }
        this.newMenuButton.Play(0f, 1.0f); return;
    }
    // RVA: 0x34C570 VA: 0x18034C570
    public void Update()
    {
        AudioSource audioSource1;
        if (this.xp == null)
        {
            audioSource1 = this.xp;
        }
        else
        {
            AudioSource audioSource2 = this.xp;
            float real1 = this.xp.volume;
            float real2 = this.xpVolumeMultiplier * this.baseXpVolume * this.xpAndGoldVolume;
            float real3 = Time.deltaTime;
            float real4 = (0f > real3 * 0.4f) == true ? 0f : ((real3 * 0.4f) > (1.0f)) == false ? real3 * 0.4f : 1.0f;
            audioSource2.volume = (real2 - real1) * real4 + real1;
            if (this.gold == null)
            {
                audioSource1 = this.gold;
            }
            else
            {
                AudioSource audioSource3 = this.gold;
                float real5 = this.gold.volume;
                float real6 = this.goldVolumeMultiplier * this.baseGoldVolume * this.xpAndGoldVolume;
                float real7 = Time.deltaTime;
                float real8 = (0f > real7 * 0.4f) == true ? 0f : ((real7 * 0.4f) > (1.0f)) == false ? real7 * 0.4f : 1.0f;
                audioSource3.volume = (real6 - real5) * real8 + real5;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if ((this.nextIntervalCheck > MyTime.time) == true)
                {
                    float real9 = this.nextIntervalCheck;
                }
                else
                {
                    int num1 = this.minPerInterval;
                    float real10 = MyTime.time + this.interval;
                    this.nextIntervalCheck = real10;
                    float real15;
                    if (this.xpPerInterval > num1)
                    {
                        int num2 = this.xpPerInterval;
                        int num3 = this.minPerInterval;
                        int num4 = this.maxPerInterval;
                        int num5 = this.minPerInterval;
                        float real11 = (float)(num4 - num5);
                        float real12 = (float)(num2 - num3) / real11;
                        float real13 = (0f > real12) == true ? 0f : (real12 > 1.0f) == false ? real12 : 1.0f;
                        float real14 = (0f > real13) == true ? 0f : ((real13) > (1.0f)) == false ? real13 : 1.0f;
                        real15 = real14 * -0.14999998f + 1.0f;
                    }
                    else
                    {
                        real15 = 1.0f;
                    }
                    this.xpVolumeMultiplier = real15;
                    int num6 = this.minPerInterval;
                    float real16;
                    if (this.goldPerInterval <= num6)
                    {
                        real16 = 1.0f;
                    }
                    else
                    {
                        int num7 = this.goldPerInterval;
                        int num8 = this.minPerInterval;
                        int num9 = this.maxPerInterval;
                        int num10 = this.minPerInterval;
                        float real17 = (float)(num9 - num10);
                        float real18 = (float)(num7 - num8) / real17;
                        float real19 = (0f > real18) == true ? 0f : (real18 > 1.0f) == false ? real18 : 1.0f;
                        float real20 = (0f > real19) == true ? 0f : ((real19) > (1.0f)) == false ? real19 : 1.0f;
                        real16 = real20 * -0.14999998f + 1.0f;
                    }
                    this.goldVolumeMultiplier = real16;
                    this.xpPerInterval = 0;
                    this.goldPerInterval = 0;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34BD00 VA: 0x18034BD00
    public void LateUpdate()
    {
        if (this.queueEnter)
        {
            goto L_18034bd3e;
        }
        if (!(this.queueSelect))
        {
            goto L_18034bd40;
        }
        RandomSfx randomSfx1 = this.uiSelect;
        L_18034bd3d:
        if (randomSfx1 == null)
        {
            throw new NullReferenceException();
        }
        randomSfx1.Play(0f, 1.0f);
        goto L_18034bd41;
        L_18034bd40:
        L_18034bd2a:
        if (this.queueEnter)
        {
            randomSfx1 = this.uiClick;
            goto L_18034bd3d;
        }
        L_18034bd41:
        this.queueSelect = false;
        this.queueEnter = false;
        return;
        L_18034bd3e:
        if (!this.queueSelect)
        {
            goto L_18034bd2a;
        }
        randomSfx1 = this.uiClick;
        goto L_18034bd3d;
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
        RandomSfx randomSfx1 = this.customSfx;
        AudioClip[] audioClipArray1 = new AudioClip[1];
        if (audioClipArray1 != null)
        {
            if (unchecked((uint)(audioClipArray1.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            audioClipArray1[0x0] = clip;
            if (randomSfx1 != null)
            {
                randomSfx1.sounds = audioClipArray1;
                if (this.customSfx == null)
                {
                    RandomSfx randomSfx2 = this.customSfx;
                }
                else
                {
                    this.customSfx.Play(0f, 1.0f); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34BCD0 VA: 0x18034BCD0
    public void Bullseye()
    {
        if (this.bullseye == null)
        {
            throw new NullReferenceException();
        }
        this.bullseye.Play(0f, 1.0f); return;
    }
    // RVA: 0x34C190 VA: 0x18034C190
    public void PlayDungeonDoorEnter()
    {
        if (this.dungeonDoorEnter == null)
        {
            throw new NullReferenceException();
        }
        this.dungeonDoorEnter.Play(); return;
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
