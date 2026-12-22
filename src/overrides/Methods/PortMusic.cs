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

        // RVA: 0x4B4A40 VA: 0x1804B4A40
        public static List<MusicTrack> GetTracks()
        {
            if (MusicUtility.tracks != null) return MusicUtility.tracks;
            List<MusicTrack> list = new List<MusicTrack>();
            MusicUtility.tracks = list;
            if (DataManager.Instance == null)
            {
                Mu_Log("MusicUtility.GetTracks: DataManager.Instance is null");
                return list;
            }
            List<MusicTrack> source = DataManager.Instance.unsortedMusic;
            if (source == null)
            {
                Mu_Log("MusicUtility.GetTracks: DataManager.unsortedMusic is null");
                return list;
            }
            foreach (MusicTrack track in source)
            {
                if (track == null) continue;
                if (!track.isEnabled) continue;
                if (!track.isInJukebox) continue;
                list.Add(track);
            }
            list.Sort();
            return list;
        }

        // RVA: 0x4B4770 VA: 0x1804B4770
        public static List<MusicTrack> GetTracksOther()
        {
            if (MusicUtility.tracksOther != null) return MusicUtility.tracksOther;
            List<MusicTrack> list = new List<MusicTrack>();
            MusicUtility.tracksOther = list;
            if (DataManager.Instance == null)
            {
                Mu_Log("MusicUtility.GetTracksOther: DataManager.Instance is null");
                return list;
            }
            List<MusicTrack> source = DataManager.Instance.unsortedMusic;
            if (source == null)
            {
                Mu_Log("MusicUtility.GetTracksOther: DataManager.unsortedMusic is null");
                return list;
            }
            foreach (MusicTrack track in source)
            {
                if (track == null) continue;
                if (!track.isEnabled) continue;
                if (!track.isInJukebox) continue;
                if (!track.isInRandomPool) continue;
                if (track.category != MusicCategory.Other) continue;
                list.Add(track);
            }
            list.Sort();
            return list;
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
}
