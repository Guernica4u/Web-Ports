using System.Collections;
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
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5747

using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.MapGeneration.MapEvents
{

    public partial class MapEventsDesert : Assets.Scripts.Game.MapGeneration.MapEvents.MapEvents
    {
        public bool ENABLE_SANDSTORM = true; // 0x10
        [global::System.NonSerialized] public int numStorms; // 0x14
        [global::System.NonSerialized] public List<float> stormTimes; // 0x18
        [global::System.NonSerialized] public float minDuration; // 0x20
        [global::System.NonSerialized] public float maxDuration; // 0x24
        public static bool isActiveStorm; // static @0x0
        [global::System.NonSerialized] public float nextStormTime; // 0x28
        [global::System.NonSerialized] public float stormOverAtTime; // 0x2c
        [global::System.NonSerialized] public int stormIndex; // 0x30
        public static float currentStormStartedAtTime; // static @0x4
        [global::System.NonSerialized] public float tumbleweedSpawnInterval; // 0x34
        [global::System.NonSerialized] public float lastSpawnedTumbleweedTime; // 0x38
        public float minGapBetweenStorms
        {
            // RVA: 0x4740A0 VA: 0x1804740A0
            get
            {
                return this.maxDuration + 5.0f;
            }
        }
        // RVA: 0x4734E0 VA: 0x1804734E0 Slot: 5
        public override void Init()
        {
            isActiveStorm = false;
            if (MapController.isFinalBossStage) return;
            EffectManager.Instance.SpawnTornadoes(25);
            this.numStorms = MyRandom.random.Next(1, 4);
            float storm = this.maxDuration + 5f;
            float free = MapController.__field_currentStage.stageTimeline.GetStageTime() - 120f - this.numStorms * storm;
            if (free < 0f) return;
            // random gaps between the storms that add up to the free time
            float[] gaps = new float[this.numStorms + 1];
            for (int i = 0; i < gaps.Length; i++) gaps[i] = -Mathf.Log(UnityEngine.Random.value);
            float sum = gaps.Sum(), time = 0f;
            for (int i = 0; i < this.numStorms; i++)
            {
                time += gaps[i] / sum * free;
                this.stormTimes.Add(time + 30f);
                time += storm;
            }
            this.stormTimes.Sort();
            this.nextStormTime = this.stormTimes[0];
        }
        // RVA: 0x4734A0 VA: 0x1804734A0 Slot: 6
        public override void Cleanup()
        {
            MapEventsDesert.isActiveStorm = false;
        }
        // RVA: 0x473900 VA: 0x180473900
        public static bool IsActiveStorm()
        {
            return MapEventsDesert.isActiveStorm;
        }
        // RVA: 0x473EB0 VA: 0x180473EB0 Slot: 4
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                return;
            }
            this.TickStorms();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = this.lastSpawnedTumbleweedTime + this.tumbleweedSpawnInterval;
            if ((real1 > MyTime.time) == true)
            {
                return;
            }
            this.lastSpawnedTumbleweedTime = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            if (EffectManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            EffectManager.Instance.SpawnTumbleWeeds(1); return;
        }
        // RVA: 0x473C10 VA: 0x180473C10
        public void TickStorms()
        {
            object obj1;
            object obj3;
            if (MapEventsDesert.isActiveStorm)
            {
                if (!MapEventsDesert.isActiveStorm)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.stageTimer;
                if (((real1) > (this.stormOverAtTime)) == false)
                {
                    return;
                }
                MapEventsDesert.isActiveStorm = false;
                int num1 = this.stormIndex;
                this.stormIndex = num1 + 1;
                if (this.stormTimes == null)
                {
                    obj1 = this.stormTimes;
                }
                else
                {
                    float real3;
                    if (num1 + 1 < global::WebPort.Raw.L(this.stormTimes)._size)
                    {
                        float real2 = this.stormTimes[num1 + 1];
                        real3 = real2;
                    }
                    else
                    {
                        List<float> list11 = this.stormTimes;
                        real3 = 3.4028235e+38f;
                    }
                    this.nextStormTime = real3;
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        obj3 = EffectManager.Instance;
                    }
                    else
                    {
                        DesertStorm desertStorm1 = EffectManager.Instance.GetDesertStorm();
                        if (desertStorm1 != null)
                        {
                            desertStorm1.FadeOut(); return;
                        }
                    }
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real4 = MyTime.stageTimer;
                if (((real4) > (this.nextStormTime)) == false)
                {
                    if (!MapEventsDesert.isActiveStorm)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real5 = MyTime.stageTimer;
                    if (((real5) > (this.stormOverAtTime)) == false)
                    {
                        return;
                    }
                    MapEventsDesert.isActiveStorm = false;
                    int num2 = this.stormIndex;
                    this.stormIndex = num2 + 1;
                    if (this.stormTimes == null)
                    {
                        obj1 = this.stormTimes;
                    }
                    else
                    {
                        float real7;
                        if (num2 + 1 < global::WebPort.Raw.L(this.stormTimes)._size)
                        {
                            float real6 = this.stormTimes[num2 + 1];
                            real7 = real6;
                        }
                        else
                        {
                            List<float> list12 = this.stormTimes;
                            real7 = 3.4028235e+38f;
                        }
                        this.nextStormTime = real7;
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        if (EffectManager.Instance == null)
                        {
                            obj3 = EffectManager.Instance;
                        }
                        else
                        {
                            DesertStorm desertStorm2 = EffectManager.Instance.GetDesertStorm();
                            if (desertStorm2 != null)
                            {
                                desertStorm2.FadeOut(); return;
                            }
                        }
                    }
                }
                else
                {
                    MapEventsDesert.isActiveStorm = true;
                    float real8 = UnityEngine.Random.Range(this.minDuration, this.maxDuration);
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    this.stormOverAtTime = real8 + MyTime.stageTimer;
                    MapEventsDesert.currentStormStartedAtTime = MyTime.stageTimer;
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        obj3 = EffectManager.Instance;
                    }
                    else
                    {
                        DesertStorm desertStorm3 = EffectManager.Instance.GetDesertStorm();
                        if (desertStorm3 != null)
                        {
                            desertStorm3.FadeIn(); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x473940 VA: 0x180473940
        public void SpawnTumbleWeeds()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.lastSpawnedTumbleweedTime + this.tumbleweedSpawnInterval > MyTime.time) == true)
            {
                return;
            }
            this.lastSpawnedTumbleweedTime = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            if (EffectManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            EffectManager.Instance.SpawnTumbleWeeds(1); return;
        }
        // RVA: 0x473A20 VA: 0x180473A20
        public void StartStorm()
        {
            MapEventsDesert.isActiveStorm = true;
            float real1 = UnityEngine.Random.Range(this.minDuration, this.maxDuration);
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.stormOverAtTime = real1 + MyTime.stageTimer;
            MapEventsDesert.currentStormStartedAtTime = MyTime.stageTimer;
            float real2 = real1 + MyTime.stageTimer;
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            if (EffectManager.Instance == null)
            {
                EffectManager effectManager1 = EffectManager.Instance;
            }
            else
            {
                DesertStorm desertStorm1 = EffectManager.Instance.GetDesertStorm();
                if (desertStorm1 != null)
                {
                    desertStorm1.FadeIn(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x473B30 VA: 0x180473B30
        public void StopStorm()
        {
            MapEventsDesert.isActiveStorm = false;
            int num1 = this.stormIndex;
            this.stormIndex = num1 + 1;
            if (this.stormTimes == null)
            {
                var obj1 = this.stormTimes;
            }
            else
            {
                float real2;
                if (num1 + 1 < global::WebPort.Raw.L(this.stormTimes)._size)
                {
                    float real1 = this.stormTimes[num1 + 1];
                    real2 = real1;
                }
                else
                {
                    List<float> list11 = this.stormTimes;
                    real2 = 3.4028235e+38f;
                }
                this.nextStormTime = real2;
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    var obj3 = EffectManager.Instance;
                }
                else
                {
                    DesertStorm desertStorm1 = EffectManager.Instance.GetDesertStorm();
                    if (desertStorm1 != null)
                    {
                        desertStorm1.FadeOut(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x474010 VA: 0x180474010
        public MapEventsDesert() : base()
        {
            List<float> list11 = new List<float>();
            this.stormTimes = list11;
            this.minDuration = 8.0f;
            this.maxDuration = 18.0f;
            this.tumbleweedSpawnInterval = 2.2f;
        }
    }
}
