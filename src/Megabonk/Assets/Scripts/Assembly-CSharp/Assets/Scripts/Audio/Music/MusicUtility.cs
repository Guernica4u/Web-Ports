using System.Collections;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5786

using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Audio.Music
{

    public partial class MusicUtility
    {
        public static List<MusicTrack> tracks; // static @0x0
        public static List<MusicTrack> tracksOther; // static @0x8
        public static Dictionary<EMap, int> mapTrackRotation; // static @0x10
        public static MusicTrack themeTrackPlayedLastRound; // static @0x18
        // RVA: 0x4B40A0 VA: 0x1804B40A0
        public static MusicTrack GetMusicTrackToPlay(RunConfig runConfig)
        {
            if (MapController.isFinalBossStage && runConfig.mapData.bossTrack != null)
            {
                return runConfig.mapData.bossTrack;
            }
            if (runConfig.musicTrackIndex != -1)
            {
                return MusicUtility.GetTracks()[runConfig.musicTrackIndex];
            }

            ECharacter selectedCharacter = CharacterMenu.selectedCharacter;
            int numRuns = SaveManager.__field_Instance.progression.GetCharacterProgression(selectedCharacter).numRuns;
            MusicTrack themeSong = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong;

            if (themeSong != null && (0.15f > UnityEngine.Random.Range(0f, 1f) || numRuns <= 0))
            {
                MusicUtility.themeTrackPlayedLastRound = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong;
                return MusicUtility.themeTrackPlayedLastRound;
            }

            MusicUtility.themeTrackPlayedLastRound = null;
            if (0.15f > UnityEngine.Random.Range(0f, 1f))
            {
                List<MusicTrack> tracksOther = MusicUtility.GetTracksOther();
                if (tracksOther.Count > 0)
                {
                    return tracksOther[UnityEngine.Random.Range(0, tracksOther.Count)];
                }
            }

            Dictionary<EMap, int> mapTrackRotation = MusicUtility.mapTrackRotation;
            if (!mapTrackRotation.ContainsKey(runConfig.mapData.eMap))
            {
                mapTrackRotation.Add(runConfig.mapData.eMap, UnityEngine.Random.Range(0, runConfig.mapData.musicTracks.Length));
            }

            int index = mapTrackRotation[runConfig.mapData.eMap];
            int tries = 0;
            while (MapController.index > runConfig.mapData.musicTracks[index].maxStageCompatibility)
            {
                index = (index + 1) % runConfig.mapData.musicTracks.Length;
                tries++;
                if (tries > 100) break;
            }
            mapTrackRotation[runConfig.mapData.eMap] = (index + 1) % runConfig.mapData.musicTracks.Length;
            return runConfig.mapData.musicTracks[index];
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
        // RVA: 0x34A570 VA: 0x18034A570
        public MusicUtility() : base()
        {
        }
        // RVA: 0x4B4D00 VA: 0x1804B4D00
        static MusicUtility()
        {
            Dictionary<EMap, int> dictionary21 = new Dictionary<EMap, int>();
            MusicUtility.mapTrackRotation = dictionary21;
            MusicUtility.themeTrackPlayedLastRound = null;
        }
    }
}
