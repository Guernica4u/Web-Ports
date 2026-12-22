using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5409

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Utility
{

    public static partial class MyTime
    {
        public static bool paused; // static @0x0
        public static float time; // static @0x4
        public static float deltaTime; // static @0x8
        public static float fixedDeltaTime; // static @0xc
        public static float __field_timeScale; // static @0x10
        public static int tick; // static @0x14
        public static int unpauseTick; // static @0x18
        public static float stageTimer; // static @0x1c
        public static float runTimer; // static @0x20
        public static float finalSwarmTimer; // static @0x24
        public static float difficultyTimer; // static @0x28
        public static float cryptTimer; // static @0x2c
        public static Action<bool> A_Pause; // static @0x30
        public static Action A_Tick; // static @0x38
        public static Action A_TimeScaleChange; // static @0x40
        public static float timescaleTimeRemaining; // static @0x48
        public static float timeScale
        {
            // RVA: 0x3E6380 VA: 0x1803E6380
            get
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                return MyTime.__field_timeScale;
            }
            // RVA: 0x3E63D0 VA: 0x1803E63D0
            set
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.__field_timeScale = value;
            }
        }
        // RVA: 0x3E5670 VA: 0x1803E5670
        public static void Init()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(MyTime.OnNewStageStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            Action action4 = GameManager.A_RunStarted;
            Action action5 = new Action(MyTime.OnNewRunStarted);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
        }
        // RVA: 0x3E5340 VA: 0x1803E5340
        public static void Cleanup()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(MyTime.OnNewStageStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            Action action4 = GameManager.A_RunStarted;
            Action action5 = new Action(MyTime.OnNewRunStarted);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
        }
        // RVA: 0x3E5870 VA: 0x1803E5870
        public static void OnNewRunStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            MyTime.Unpause();
            MyTime.stageTimer = 0.0f;
            MyTime.runTimer = 0.0f;
            MyTime.difficultyTimer = 0.0f;
            MyTime.__field_timeScale = 1.0f;
        }
        // RVA: 0x3E5940 VA: 0x1803E5940
        public static void OnNewStageStarted()
        {
            if (MapController.IsFirstStage()) { runTimer = 0f; difficultyTimer = 0f; }
            else runTimer = Mathf.Floor(runTimer);
            Unpause();
            stageTimer = 0f;
            finalSwarmTimer = 0f;
            tick = 0;
            unpauseTick = 0;
            __field_timeScale = 1f;
            timescaleTimeRemaining = 0f;
        }
        // RVA: 0x3E5E80 VA: 0x1803E5E80
        public static void Update()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (MyTime.paused)
                {
                    MyTime.deltaTime = 0.0f;
                }
                else
                {
                    float real1 = Time.deltaTime;
                    float real2 = real1 * MyTime.__field_timeScale;
                    MyTime.deltaTime = real2;
                }
                float real3 = MyTime.deltaTime + MyTime.time;
                MyTime.time = real3;
                GameManager gameManager1 = GameManager.Instance;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameManager1 != null)
                {
                    if (GameManager.Instance != null)
                    {
                        goto L_1803e6331;
                    }
                    GameManager gameManager2 = GameManager.Instance;
                    L_1803e6330:
                    throw new NullReferenceException();
                    L_1803e6331:
                    if (!GameManager.Instance.isPlaying)
                    {
                        var obj7 = GameManager.Instance;
                    }
                    else
                    {
                        if (GameManager.Instance.__field_isCrypt)
                        {
                            if (GameManager.Instance == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (!(GameManager.Instance.__field_isDungeonTimerStarted))
                            {
                                GameManager gameManager3 = GameManager.Instance;
                            }
                            else
                            {
                                float real4 = MyTime.cryptTimer + MyTime.deltaTime;
                                MyTime.cryptTimer = real4;
                            }
                        }
                        else
                        {
                            float real5 = MyTime.stageTimer + MyTime.deltaTime;
                            MyTime.stageTimer = real5;
                        }
                        float real6 = MyTime.runTimer + MyTime.deltaTime;
                        MyTime.runTimer = real6;
                        if (GameManager.Instance == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (GameManager.Instance.IsFinalSwarm())
                        {
                            float real7 = MyTime.finalSwarmTimer + MyTime.deltaTime;
                            MyTime.finalSwarmTimer = real7;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        if (!(MapController.isFinalBossStage))
                        {
                            float real8 = MyTime.difficultyTimer + MyTime.deltaTime;
                            MyTime.difficultyTimer = real8;
                        }
                    }
                }
                float real9 = MyTime.timescaleTimeRemaining;
                if (((real9) > (0f)) != false)
                {
                    if (!(MyTime.paused))
                    {
                        float real10 = MyTime.timescaleTimeRemaining;
                        float real11 = Time.deltaTime;
                        MyTime.timescaleTimeRemaining = real10 - real11;
                        if (((0f) >= (MyTime.timescaleTimeRemaining)) != false)
                        {
                            MyTime.__field_timeScale = 1.0f;
                            Action action1 = MyTime.A_TimeScaleChange;
                            if (action1 != null)
                            {
                                action1.Invoke();
                            }
                        }
                    }
                }
                return;
            }
        }
        // RVA: 0x3E5540 VA: 0x1803E5540
        public static void FixedUpdate()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (MyTime.paused)
                {
                    MyTime.fixedDeltaTime = 0.0f;
                    return;
                }
                float real1 = Time.fixedDeltaTime;
                if (false)
                {

                }
                MyTime.fixedDeltaTime = real1 * MyTime.__field_timeScale;
                MyTime.tick += 1;
                Action action1 = MyTime.A_Tick;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x3E5C80 VA: 0x1803E5C80
        public static void SetTimeScale(float newTimeScale, float duration)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.__field_timeScale = newTimeScale;
                MyTime.timescaleTimeRemaining = duration;
                Action action1 = MyTime.A_TimeScaleChange;
                if (action1 != null)
                {
                    action1.Invoke();
                }
                return;
            }
        }
        // RVA: 0x3E5BD0 VA: 0x1803E5BD0
        public static void ResetTimeScale()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.__field_timeScale = 1.0f;
                Action action1 = MyTime.A_TimeScaleChange;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x3E5B20 VA: 0x1803E5B20
        public static void Pause()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.paused = true;
                RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                Physics.simulationMode = SimulationMode.Script;
                Action<bool> action11 = MyTime.A_Pause;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(true);
                return;
            }
        }
        // RVA: 0x3E5DB0 VA: 0x1803E5DB0
        public static void Unpause()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.paused = false;
                RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                Physics.simulationMode = SimulationMode.FixedUpdate;
                Action<bool> action11 = MyTime.A_Pause;
                if (action11 != null)
                {
                    action11.Invoke(false);
                }
                MyTime.unpauseTick = MyTime.tick;
                return;
            }
        }
        // RVA: 0x3E5D50 VA: 0x1803E5D50
        public static void StartCryptBoss()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            MyTime.stageTimer = 0.0f;
        }
        // RVA: 0x3E6340 VA: 0x1803E6340
        static MyTime()
        {
            MyTime.__field_timeScale = 1.0f;
        }
    }
}
