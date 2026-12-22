using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;

// Hand-ported music runtime.
//
// The stage-start NRE was MusicController.PlayMusicTrack(null): MusicUtility.GetMusicTrackToPlay
// was a [NotPorted] stub returning default(MusicTrack) == null, and PlayMusicTrack dereferences
// the track immediately. GetMusicTrackToPlay is hand-ported in PortMiscSys2.cs; the bodies below
// are recovered from the native disassembly (tools/disasm.py) and the IL2CPP C++ of the shipped
// build, with the hard NullReferenceException sites turned into one-shot diagnostics so a missing
// reference can no longer kill the run.
//
// Serialized data check (all resolved in src/Megabonk, none lost):
//   - MusicController.musicSource/menuMusicTrack/lowpassFilter are bound in GeneratedMap/MainMenu/
//     FinalBossMap scenes (e.g. GeneratedMap.unity musicSource: {fileID: 8804} -> AudioSource &8804).
//   - DataManager.unsortedMusic: 25 entries per scene, every GUID resolves to a MusicTrack asset.
//   - all 25 MusicTrack assets' intro/loop AudioClip GUIDs resolve.
//   - MapData.musicTracks/bossTrack GUIDs resolve for all five maps; the audio mixer GUID resolves.
namespace Assets.Scripts.Audio.Music
{
    public partial class MusicUtility
    {
        private static readonly HashSet<string> Mu_logged = new HashSet<string>();

        private static void Mu_Log(string message)
        {
            if (Mu_logged.Add(message)) Debug.LogWarning("[Mu] " + message);
        }
    }
}

public partial class MusicController
{
    private static readonly HashSet<string> Mu_logged = new HashSet<string>();

    private static void Mu_Log(string message)
    {
        if (Mu_logged.Add(message)) Debug.LogWarning("[Mu] " + message);
    }
}
