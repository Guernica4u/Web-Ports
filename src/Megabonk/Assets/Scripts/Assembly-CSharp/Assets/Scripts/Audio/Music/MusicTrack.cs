using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5785

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Audio.Music
{

    public partial class MusicTrack : ScriptableObject, IComparable<MusicTrack>
    {
        public bool isEnabled = true; // 0x18
        public bool isInJukebox = true; // 0x19
        public bool isInRandomPool = true; // 0x1a
        public int maxStageCompatibility = 999; // 0x1c
        public MusicCategory category; // 0x20
        public string trackName; // 0x28
        public AudioClip intro; // 0x30
        public AudioClip loop; // 0x38
        // RVA: 0x4B3F20 VA: 0x1804B3F20
        public void LoadToMemory()
        {
            AudioClip audioClip3;
            AudioClip audioClip1 = this.intro;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(audioClip1 != null))
            {
                AudioClip audioClip2 = this.loop;
                if (!(audioClip2 != null))
                {
                    return;
                }
                if (this.loop == null)
                {
                    audioClip3 = this.loop;
                }
                else
                {
                    bool flag3 = this.loop.LoadAudioData();
                    return;
                }
            }
            else if (this.intro == null)
            {
                audioClip3 = this.intro;
            }
            else
            {
                bool flag4 = this.intro.LoadAudioData();
                var obj6 = this.loop;
                if (!(obj6 != null))
                {
                    return;
                }
                if (this.loop == null)
                {
                    audioClip3 = this.loop;
                }
                else
                {
                    bool flag6 = this.loop.LoadAudioData();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B3FD0 VA: 0x1804B3FD0
        public void UnloadFromMemory()
        {
            AudioClip audioClip3;
            AudioClip audioClip1 = this.intro;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(audioClip1 != null))
            {
                AudioClip audioClip2 = this.loop;
                if (!(audioClip2 != null))
                {
                    return;
                }
                if (this.loop == null)
                {
                    audioClip3 = this.loop;
                }
                else
                {
                    bool flag3 = this.loop.UnloadAudioData();
                    return;
                }
            }
            else if (this.intro == null)
            {
                audioClip3 = this.intro;
            }
            else
            {
                bool flag4 = this.intro.UnloadAudioData();
                var obj6 = this.loop;
                if (!(obj6 != null))
                {
                    return;
                }
                if (this.loop == null)
                {
                    audioClip3 = this.loop;
                }
                else
                {
                    bool flag6 = this.loop.UnloadAudioData();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B3E40 VA: 0x1804B3E40
        public bool IsLoadedInMemory() => (this.intro == null || this.intro.loadState == AudioDataLoadState.Loaded) && (this.loop == null || this.loop.loadState == AudioDataLoadState.Loaded);
        // RVA: 0x4B3D70 VA: 0x1804B3D70 Slot: 4
        public int CompareTo(MusicTrack other) => other == null ? 1 : this.category.CompareTo(other.category);
        // RVA: 0x4B4080 VA: 0x1804B4080
        public MusicTrack() : base()
        {
        }
    }
}
