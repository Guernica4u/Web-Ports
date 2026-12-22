using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using System.Diagnostics;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5392

using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{

    public partial class ChallengeModifierLava : ChallengeModifier
    {
        [global::System.NonSerialized] public GameObject lavaObject; // 0x28
        [global::System.NonSerialized] public Vector3 topPosition; // 0x30
        [global::System.NonSerialized] public Vector3 lowPosition; // 0x3c
        [global::System.NonSerialized] public float riseTime; // 0x48
        [global::System.NonSerialized] public float stayTop; // 0x4c
        [global::System.NonSerialized] public float lowerTime; // 0x50
        [global::System.NonSerialized] public float stayBottom; // 0x54
        [global::System.NonSerialized] public float cycleDuration; // 0x58
        [global::System.NonSerialized] public float startDelay; // 0x5c
        [global::System.NonSerialized] public float startTime; // 0x60
        // RVA: 0x3BB4C0 VA: 0x1803BB4C0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            Action action1 = MapGenerationController.A_GenerationComplete;
            Action action2 = new Action(this.OnGenerationComplete);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MapGenerationController.A_GenerationComplete = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MapGenerationController.A_GenerationComplete = null;
            }
        }
        // RVA: 0x3BB3A0 VA: 0x1803BB3A0 Slot: 5
        public override void Cleanup()
        {
            Action action1 = MapGenerationController.A_GenerationComplete;
            Action action2 = new Action(this.OnGenerationComplete);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MapGenerationController.A_GenerationComplete = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MapGenerationController.A_GenerationComplete = null;
            }
        }
        // RVA: 0x3BB5E0 VA: 0x1803BB5E0
        public void OnGenerationComplete()
        {
            GameObject prefab = EffectManager.Instance.floorIsLava;
            this.lavaObject = UnityEngine.Object.Instantiate(prefab, MapInfo.mapCenter + Vector3.down * MapInfo.mapSize.y, prefab.transform.rotation);
            this.lavaObject.GetComponent<Water>().SetFloorIsLava();
            Bounds b = UnityEngine.Object.FindAnyObjectByType<MapGenerationController>().proceduralMapMeshGenerator.__field_display.meshCollider.bounds;
            this.lowPosition = b.center + Vector3.down * (b.size.y * 0.5f + 5f);
            this.topPosition = b.center + Vector3.up * (b.size.y * 0.375f);
            this.cycleDuration = this.stayTop + this.riseTime + this.lowerTime + this.stayBottom;
            this.startTime = Time.time + this.startDelay;
        }
        // RVA: 0x3BB9E0 VA: 0x1803BB9E0 Slot: 6
        public override void Tick()
        {
            if (this.lavaObject == null) return;

            if (this.startTime > Time.time)
            {
                this.lavaObject.transform.position = this.lowPosition;
                return;
            }

            // the native call at 0x1802FFEE0 is a float wrap of (max(stageTimer - 5, 0), cycleDuration)
            float elapsed = Mathf.Repeat(Mathf.Max(MyTime.stageTimer - 5f, 0f), this.cycleDuration);

            float height;
            if (this.riseTime > elapsed)
            {
                float t = Mathf.Clamp01(elapsed / this.riseTime);
                float ease = t * -2f * t * t + t * 3f * t;
                height = Mathf.Lerp(0f, 1f, ease);
            }
            else if (this.stayTop + this.riseTime > elapsed)
            {
                height = 1f;
            }
            else if (this.stayTop + this.riseTime + this.lowerTime > elapsed)
            {
                float t = Mathf.Clamp01((elapsed - (this.stayTop + this.riseTime)) / this.lowerTime);
                float ease = t * -2f * t * t + t * 3f * t;
                height = Mathf.Lerp(1f, 0f, ease);
            }
            else
            {
                height = 0f;
            }

            float k = Mathf.Clamp01(height);
            this.lavaObject.transform.position = new Vector3(
                (this.topPosition.x - this.lowPosition.x) * k + this.lowPosition.x,
                (this.topPosition.y - this.lowPosition.y) * k + this.lowPosition.y,
                (this.topPosition.z - this.lowPosition.z) * k + this.lowPosition.z);
        }
        // RVA: 0x3BBC80 VA: 0x1803BBC80
        public ChallengeModifierLava() : base()
        {
            this.riseTime = 30.0f;
            this.stayTop = 15.0f;
            this.lowerTime = 15.0f;
            this.stayBottom = 20.0f;
            this.startDelay = 10.0f;
        }
    }
}
