using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// Hand-ported audio runtime members.
//
// Audit sources: work/report/stubbed.txt + unresolved-native.txt (no audio entries at all - the
// only stubs left in the build are Rewired), the recovered bodies in work/ported_next, and the
// native disassembly (tools/disasm.py) for every constant quoted below.
//
// The recovered bodies are complete, but the decompiler turns every `?.` / null check that the
// original C# had into a hard `throw new NullReferenceException()` at the next dereference. The
// ports below keep the recovered math and control flow and restore those null-checks, because an
// unbound scene reference must not kill a frame loop (Update) in the browser.
//
// MIXER NAMES: GameAudioMixer.mixer exposes eight parameters under obfuscated names. Recovered by
// following the GUIDs in the mixer asset (group m_Volume and Lowpass Simple effect m_GUID):
//   OtWVUHN = MasterVolume       mposwoH = MusicVolume
//   SOprRTH = AmbienceVolume     utmllUH = GameSfxVolume
//   jlWLTVH = UiVolume
//   IUWMiMH = AmbienceLowpass    jPQVjVN = GameSfxLowpass      IqRvTQL = MusicLowpass
// The game code passes the plain names ("MasterVolume", ...), which SetFloat cannot resolve
// against this asset. Au_SetMixerParam tries the plain name first and falls back to the recovered
// name, so the port keeps working if the mixer is ever renamed.
//
// WebGL constraints: the browser autoplay policy is already handled by Unity's WebGL audio
// backend (Audio.js resumes the AudioContext on user input and queues blocked compressed audio),
// so no port-side unlock is needed. AudioMixer DSP effects can fail to instantiate on WebGL
// ("The target platform does not seem to support it") - the mixer groups still attenuate, the
// Lowpass Simple effects may not.
public partial class LowpassController
{
    private static readonly Dictionary<string, string> Au_MixerNames = new Dictionary<string, string>
    {
        { "MasterVolume", "OtWVUHN" },
        { "MusicVolume", "mposwoH" },
        { "AmbienceVolume", "SOprRTH" },
        { "GameSfxVolume", "utmllUH" },
        { "UiVolume", "jlWLTVH" },
        { "AmbienceLowpass", "IUWMiMH" },
        { "GameSfxLowpass", "jPQVjVN" },
        { "MusicLowpass", "IqRvTQL" },
    };
    private static readonly Dictionary<string, string> Au_ResolvedMixerNames = new Dictionary<string, string>();
    private static readonly HashSet<string> Au_MixerWarnings = new HashSet<string>();

    private static void Au_Log(string message)
    {
        if (Au_MixerWarnings.Add(message)) Debug.LogWarning("[Au] " + message);
    }

    // SetFloat returns false when the name is not an exposed parameter of the mixer.
    private static bool Au_SetMixerParam(AudioMixer mixer, string name, float value)
    {
        if (mixer == null) return false;
        string resolved;
        if (Au_ResolvedMixerNames.TryGetValue(name, out resolved))
        {
            if (mixer.SetFloat(resolved, value)) return true;
            Au_ResolvedMixerNames.Remove(name);
        }
        if (mixer.SetFloat(name, value))
        {
            Au_ResolvedMixerNames[name] = name;
            return true;
        }
        string shipped;
        if (Au_MixerNames.TryGetValue(name, out shipped) && mixer.SetFloat(shipped, value))
        {
            Au_ResolvedMixerNames[name] = shipped;
            return true;
        }
        Au_Log("AudioMixer has no exposed parameter '" + name + "'" + (shipped != null ? " (also tried '" + shipped + "')" : ""));
        return false;
    }

    // The volumes are applied by CurrentSettings.UpdateMixerVolume, which is hand-ported in
    // MenuSettings.cs with the plain mixer names. The shipped mixer exposes obfuscated names, so
    // the settings sliders were silently dead. This bridge re-applies the same values under the
    // recovered names whenever a setting changes (and on the startup RefreshAudioMixer pass).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Au_InstallMixerVolumeBridge()
    {
        CurrentSettings.A_SettingUpdated -= Au_OnSettingUpdated;
        CurrentSettings.A_SettingUpdated += Au_OnSettingUpdated;
    }

    // CurrentSettings.OnSettingUpdated invokes A_SettingUpdated(name, oldValue, value).
    private static void Au_OnSettingUpdated(string name, object oldValue, object newValue)
    {
        string parameter;
        switch (name)
        {
            case "master_volume": parameter = "MasterVolume"; break;
            case "music": parameter = "MusicVolume"; break;
            case "game_sfx": parameter = "GameSfxVolume"; break;
            case "ambience": parameter = "AmbienceVolume"; break;
            case "ui": parameter = "UiVolume"; break;
            default: return;
        }
        CurrentSettings settings = CurrentSettings.Instance;
        if (settings == null || settings.audioMixer == null) return;
        if (!(newValue is float volume)) return;
        Au_SetMixerParam(settings.audioMixer, parameter, volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f);
    }

    // RVA: 0x357B20 VA: 0x180357B20
    public void Update()
    {
        if (this.filter == null) return;
        float current = this.filter.cutoffFrequency;

        float target;
        if (this.isTimeFreeze)
        {
            target = this.lowCutoff;
        }
        else
        {
            PauseUi pause = UiManager.Instance != null ? UiManager.Instance.pause : null;
            bool paused = pause != null && pause.IsPaused();
            if (paused)
            {
                target = this.lowCutoff;
            }
            else if (this.isUnderwater)
            {
                target = this.lowCutoff;
            }
            else
            {
                MyPlayer player = MyPlayer.Instance;
                float danger = player != null && player.playerEffects != null ? player.playerEffects.dangerValue : 0f;
                target = danger > 0.01f
                    ? (900f - this.defaultCutoff) * Mathf.Clamp01(danger) + this.defaultCutoff
                    : this.defaultCutoff;
            }
        }

        // constant 6f recovered from the disassembly (0x357C8F: mulss xmm0,[18262ECB4h] f=6)
        this.lowpassFrequency = Mathf.Lerp(current, target, Mathf.Clamp01(Time.deltaTime * 6f));
        if (this.audioMixer == null) return;
        Au_SetMixerParam(this.audioMixer, "AmbienceLowpass", this.lowpassFrequency);
        Au_SetMixerParam(this.audioMixer, "GameSfxLowpass", this.lowpassFrequency);
        Au_SetMixerParam(this.audioMixer, "MusicLowpass", this.lowpassFrequency);
    }

    // RVA: 0x357A10 VA: 0x180357A10
    public void RefreshTimeFreeze()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.inventory == null || player.inventory.statusEffects == null) return;
        if (player.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
        {
            this.isTimeFreeze = true;
            return;
        }
        this.isTimeFreeze = MyTime.__field_timeScale < 1f;
    }

    // RVA: 0x357A00 VA: 0x180357A00
    public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze) return;
        this.RefreshTimeFreeze();
    }

    // RVA: 0x357A00 VA: 0x180357A00
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect != EStatusEffect.TimeFreeze) return;
        this.RefreshTimeFreeze();
    }

    // RVA: 0x357270 VA: 0x180357270
    public void OnDestroy()
    {
        PlayerStatusEffects.A_StatusEffectAdded -= this.OnStatusEffectAdded;
        PlayerStatusEffects.A_StatusEffectRemoved -= this.OnStatusEffectRemoved;
        Water.A_CameraEnterWater -= this.OnWaterFilterEnter;
        Water.A_CameraExitWater -= this.OnWaterFilterExit;
        MyTime.A_TimeScaleChange -= this.RefreshTimeFreeze;
        Lava.A_CameraEnterWater -= this.OnLavaEnter;
        Lava.A_CameraExitWater -= this.OnLavaExit;

        if (this.audioMixer != null)
        {
            Au_SetMixerParam(this.audioMixer, "AmbienceLowpass", 22000f);
            Au_SetMixerParam(this.audioMixer, "GameSfxLowpass", 22000f);
            Au_SetMixerParam(this.audioMixer, "MusicLowpass", 22000f);
        }
    }
}

public partial class RandomSfx
{
    // RVA: 0x35E580 VA: 0x18035E580
    public void Init()
    {
        if (float.IsNaN(this.defaultVolume)) return;
        if (this.defaultVolume != -1f && !float.IsNaN(this.defaultVolume)) return;
        if (this.s == null) this.s = this.GetComponent<AudioSource>();
        if (this.s == null) return;
        this.defaultVolume = this.s.volume;
    }

    // RVA: 0x35E700 VA: 0x18035E700
    public void Play(float delay = 0.0f, float volumeMultiplier = 1.0f)
    {
        this.Init();
        if (this.sounds == null || this.sounds.Length == 0) return;
        if (this.s == null) return;
        this.s.volume = this.defaultVolume * volumeMultiplier * (UnityEngine.Random.Range(-this.randomVolume, this.randomVolume) + 1f);
        this.s.clip = this.sounds[UnityEngine.Random.Range(0, this.sounds.Length)];
        this.s.pitch = UnityEngine.Random.Range(this.minPitch, this.maxPitch);
        if (this.s.enabled) this.s.PlayDelayed(delay);
    }

    // RVA: 0x35E860 VA: 0x18035E860
    public void Stop()
    {
        if (this.s != null) this.s.Stop();
    }
}

public partial class PlayerSfxs
{
    // RVA: 0x50BFF0 VA: 0x18050BFF0
    public void Update()
    {
        if (MyTime.paused) return;
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null || player.playerMovement.rb == null) return;
        this.UpdateSliding();
        this.UpdateWind();
    }

    // RVA: 0x50B5E0 VA: 0x18050B5E0
    public void Flex()
    {
        if (this.sourceFlex != null) this.sourceFlex.Play(0f, 1f);
    }

    // RVA: 0x50B7D0 VA: 0x18050B7D0
    public void StartGrind()
    {
        if (this.sourceGrindAction != null)
        {
            this.sourceGrindAction.sounds = new AudioClip[] { this.grindStart };
            this.sourceGrindAction.Play(0f, 1f);
        }
        if (this.sourceGrindLoop != null) this.sourceGrindLoop.Play(0f, 1f);
        if (this.grindFx != null) this.grindFx.SetActive(true);
    }

    // RVA: 0x50BA10 VA: 0x18050BA10
    public void StopGrind()
    {
        if (this.sourceGrindAction != null)
        {
            this.sourceGrindAction.sounds = new AudioClip[] { this.grindStop };
            this.sourceGrindAction.Play(0f, 1f);
        }
        if (this.sourceGrindLoop != null) this.sourceGrindLoop.Stop();
        if (this.grindFx != null) this.grindFx.SetActive(false);
    }

    // RVA: 0x50BAF0 VA: 0x18050BAF0
    public void UpdateSliding()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.inventory == null) return;
        if (player.character == ECharacter.TonyMcZoom) return;

        if (player.IsDead())
        {
            if (this.slideLoop != null && this.slideLoop.isPlaying) this.slideLoop.Stop();
            return;
        }

        if (player.playerMovement == null) return;
        int state = (int)player.playerMovement.GetMovementState();
        // sliding = bit 8 set and bit 4 clear (recovered bit test, 0x50BC65..0x50BC6A)
        int sliding = (state & 8) != 0 ? (~(state >> 4) & 1) : 0;
        float target = sliding == 0 ? 0f : 0.35f; // 0.35f from 0x50BC74

        if (this.slideLoop == null) return;
        this.slideLoop.volume = Mathf.Lerp(this.slideLoop.volume, target, Mathf.Clamp01(Time.deltaTime * 12f)); // 12f from 0x50BCAE
        if (sliding == 0)
        {
            if (0.05f >= this.slideLoop.volume) // 0.05f from 0x50BD5E
            {
                this.slideLoop.volume = 0f;
                this.slideLoop.Stop();
            }
        }
        else if (!this.slideLoop.isPlaying)
        {
            if (this.slideStart != null) this.slideStart.Play(0f, 1f);
            this.slideLoop.Play();
        }
    }

    // RVA: 0x50BDB0 VA: 0x18050BDB0
    public void UpdateWind()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.playerMovement == null || this.windAudio == null) return;

        Vector3 velocity = player.playerMovement.GetVelocity();
        float speed = (float)Math.Sqrt(velocity.x * velocity.x + velocity.y * velocity.y + velocity.z * velocity.z);
        float over = speed - this.minSpeed;
        float target = over < 0f ? 0f : (over > this.maxSpeed ? this.maxSpeed : over);
        this.avgSpeed = Mathf.Lerp(this.avgSpeed, target, Mathf.Clamp01(Time.deltaTime * 4f)); // 4f from 0x50BF4E

        float ratio = this.avgSpeed / this.maxSpeed;
        this.windAudio.volume = ratio * this.maxVolume;
        this.windAudio.pitch = ratio * this.maxPitch + 1f;
    }

    // RVA: 0x50B760 VA: 0x18050B760
    public void OnPause(bool pause)
    {
        if (this.sourceGrindLoop != null && this.sourceGrindLoop.s != null)
        {
            if (pause) this.sourceGrindLoop.s.Pause();
            else this.sourceGrindLoop.s.UnPause();
        }
        if (this.windAudio != null)
        {
            if (pause) this.windAudio.Pause();
            else this.windAudio.UnPause();
        }
    }
}

public partial class AudioManager
{
    private static float Au_IntervalVolume(int count, int min, int max)
    {
        if (count <= min) return 1f;
        float range = max - min;
        if (range <= 0f) return 1f;
        // 1 - 0.15 * clamp01((count - min) / (max - min)); -0.15f from 0x34C6F0
        return Mathf.Clamp01((count - min) / range) * -0.15f + 1f;
    }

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
}
