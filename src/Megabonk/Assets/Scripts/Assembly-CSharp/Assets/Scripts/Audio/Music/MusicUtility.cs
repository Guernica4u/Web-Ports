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
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                if (MusicUtility.tracks != null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                    return MusicUtility.tracks;
                }
                List<MusicTrack> list11 = new List<MusicTrack>();
                RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                MusicUtility.tracks = list11;
                if (DataManager.Instance == null)
                {
                    var obj4 = DataManager.Instance;
                }
                else
                {
                    List<MusicTrack> list12 = DataManager.Instance.unsortedMusic;
                    if (list12 != null)
                    {
                        List<MusicTrack>.Enumerator list13 = list12.GetEnumerator();
                        List<MusicTrack>.Enumerator list14 = list13;
                        ;
                        long num1 = 0;
                        object obj9 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(list14.MoveNext()))
                                {
                                    break;
                                }
                                if (list14.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                if (list14.Current.isEnabled != false)
                                {
                                    if (list14.Current.isInJukebox != false)
                                    {
                                        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                                        List<MusicTrack> list15 = MusicUtility.tracks;
                                        if (list15 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        object obj11 = (global::WebPort.Raw.Add(list15, list14.Current));
                                    }
                                }
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                        }
                        list14.Dispose();
                        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                        List<MusicTrack> list16 = MusicUtility.tracks;
                        if (list16 != null)
                        {
                            list16.Sort();
                            return MusicUtility.tracks;
                        }
                    }
                }
                throw new NullReferenceException();
                L_1804b4ce2:
                throw new NullReferenceException();
                L_1804b4ce8:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4B4770 VA: 0x1804B4770
        public static List<MusicTrack> GetTracksOther()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                if (MusicUtility.tracksOther != null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                    return MusicUtility.tracksOther;
                }
                List<MusicTrack> list11 = new List<MusicTrack>();
                RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                MusicUtility.tracksOther = list11;
                if (DataManager.Instance == null)
                {
                    var obj4 = DataManager.Instance;
                }
                else
                {
                    List<MusicTrack> list12 = DataManager.Instance.unsortedMusic;
                    if (list12 != null)
                    {
                        List<MusicTrack>.Enumerator list13 = list12.GetEnumerator();
                        List<MusicTrack>.Enumerator list14 = list13;
                        ;
                        long num1 = 0;
                        object obj9 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(list14.MoveNext()))
                                {
                                    break;
                                }
                                if (list14.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                if (list14.Current.isEnabled != false)
                                {
                                    if (list14.Current.isInJukebox != false)
                                    {
                                        if (list14.Current.isInRandomPool != false)
                                        {
                                            int num2 = ((int)list14.Current.category);
                                            if (num2 == 2)
                                            {
                                                RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                                                List<MusicTrack> list15 = MusicUtility.tracksOther;
                                                if (list15 == null)
                                                {
                                                    throw new NullReferenceException();
                                                }
                                                object obj11 = (global::WebPort.Raw.Add(list15, list14.Current));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                        }
                        list14.Dispose();
                        RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
                        List<MusicTrack> list16 = MusicUtility.tracksOther;
                        if (list16 != null)
                        {
                            list16.Sort();
                            return MusicUtility.tracksOther;
                        }
                    }
                }
                throw new NullReferenceException();
                L_1804b4a23:
                throw new NullReferenceException();
                L_1804b4a29:
                throw new NullReferenceException();
            }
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
