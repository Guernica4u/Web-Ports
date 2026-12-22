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
}

public partial class RandomSfx
{
}

public partial class PlayerSfxs
{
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
}
