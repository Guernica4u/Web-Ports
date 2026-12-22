using System.Collections;
using System.Collections.Generic;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5538

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

using static __RawAddr;

namespace Assets.Scripts.Managers
{

    public partial class MapController
    {
        public static PlayerInventory inventory; // static @0x0
        public static int index; // static @0x8
        public static MapData __field_currentMap; // static @0x10
        public static StageData __field_currentStage; // static @0x18
        public static bool isFinalBossStage; // static @0x20
        public const string finalBossMapName = "FinalBossMap";
        public static bool reseting; // static @0x21
        public static Action A_NewRunStarted; // static @0x28
        public static RunConfig runConfig; // static @0x30
        public static string mainMenuSceneName; // static @0x38
        public static MapData currentMap
        {
            // RVA: 0x422B40 VA: 0x180422B40
            get
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                return MapController.__field_currentMap;
            }
            // RVA: 0x422BE0 VA: 0x180422BE0
            set
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapController.__field_currentMap = value;
            }
        }
        public static StageData currentStage
        {
            // RVA: 0x422B90 VA: 0x180422B90
            get
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                return MapController.__field_currentStage;
            }
            // RVA: 0x422C50 VA: 0x180422C50
            set
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapController.__field_currentStage = value;
            }
        }
        // RVA: 0x4220B0 VA: 0x1804220B0
        public static void RestartRun()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapController.reseting = true;
                if (false)
                {

                }
                RunConfig obj1;
                if (1 != 0)
                {
                    obj1 = MapController.runConfig;
                }
                else
                {
                    RunConfig runConfig1 = MapController.runConfig;
                    obj1 = runConfig1;
                }
                if (false)
                {

                }
                if (MapController.inventory == null)
                {
                    MapController.inventory = null;
                    MapController.runConfig = obj1;
                    RunConfig runConfig2 = MapController.runConfig;
                    if (runConfig2 != null)
                    {
                        if (false)
                        {

                        }
                        MapData obj4;
                        if (1 != 0)
                        {
                            obj4 = runConfig2.mapData;
                        }
                        else
                        {
                            MapData mapData1 = runConfig2.mapData;
                            obj4 = mapData1;
                        }
                        MapController.__field_currentMap = obj4;
                        MapController.index = -1;
                        MapController.isFinalBossStage = false;
                        MapController.LoadNextStage();
                        Action action1 = MapController.A_NewRunStarted;
                        if (action1 == null)
                        {
                            return;
                        }
                        action1.Invoke();
                        return;
                    }
                }
                else
                {
                    PlayerInventory playerInventory1 = MapController.inventory;
                    if (playerInventory1 != null)
                    {
                        playerInventory1.Cleanup();
                        MapController.inventory = null;
                        MapController.runConfig = obj1;
                        RunConfig runConfig3 = MapController.runConfig;
                        if (runConfig3 != null)
                        {
                            if (false)
                            {

                            }
                            MapData obj9;
                            if (1 != 0)
                            {
                                obj9 = runConfig3.mapData;
                            }
                            else
                            {
                                MapData mapData2 = runConfig3.mapData;
                                obj9 = mapData2;
                            }
                            MapController.__field_currentMap = obj9;
                            MapController.index = -1;
                            MapController.isFinalBossStage = false;
                            MapController.LoadNextStage();
                            Action action2 = MapController.A_NewRunStarted;
                            if (action2 == null)
                            {
                                return;
                            }
                            action2.Invoke();
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4222F0 VA: 0x1804222F0
        public static void StartNewMap(RunConfig newRunConfig)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                if (false)
                {

                }
                if (MapController.inventory == null)
                {
                    MapController.inventory = null;
                    MapController.runConfig = newRunConfig;
                    RunConfig runConfig1 = MapController.runConfig;
                    if (runConfig1 != null)
                    {
                        if (false)
                        {

                        }
                        MapData obj2;
                        if (1 != 0)
                        {
                            obj2 = runConfig1.mapData;
                        }
                        else
                        {
                            MapData mapData1 = runConfig1.mapData;
                            obj2 = mapData1;
                        }
                        MapController.__field_currentMap = obj2;
                        MapController.index = -1;
                        MapController.isFinalBossStage = false;
                        MapController.LoadNextStage();
                        Action action1 = MapController.A_NewRunStarted;
                        if (action1 == null)
                        {
                            return;
                        }
                        action1.Invoke();
                        return;
                    }
                }
                else
                {
                    PlayerInventory playerInventory1 = MapController.inventory;
                    if (playerInventory1 != null)
                    {
                        playerInventory1.Cleanup();
                        MapController.inventory = null;
                        MapController.runConfig = newRunConfig;
                        RunConfig runConfig2 = MapController.runConfig;
                        if (runConfig2 != null)
                        {
                            if (false)
                            {

                            }
                            MapData obj7;
                            if (1 != 0)
                            {
                                obj7 = runConfig2.mapData;
                            }
                            else
                            {
                                MapData mapData2 = runConfig2.mapData;
                                obj7 = mapData2;
                            }
                            MapController.__field_currentMap = obj7;
                            MapController.index = -1;
                            MapController.isFinalBossStage = false;
                            MapController.LoadNextStage();
                            Action action2 = MapController.A_NewRunStarted;
                            if (action2 == null)
                            {
                                return;
                            }
                            action2.Invoke();
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x422A10 VA: 0x180422A10
        public static void TryCleanupInventory()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.inventory == null)
            {
                return;
            }
            PlayerInventory playerInventory1 = MapController.inventory;
            if (playerInventory1 == null)
            {
                throw new NullReferenceException();
            }
            playerInventory1.Cleanup(); return;
        }
        // RVA: 0x421DF0 VA: 0x180421DF0
        public static void LoadNextStage()
        {
            object obj7;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!(MapController.reseting))
            {
                goto L_180421f70;
            }
            L_180421f6f:
            MapController.reseting = false;
            MapController.index += 1;
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 != null)
            {
                if (mapData1.stages == null)
                {
                    var obj4 = mapData1.stages;
                }
                else
                {
                    long num2 = unchecked((long)(int)(MapController.index));
                    if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(mapData1.stages.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    StageData stageData1 = mapData1.stages[num2];
                    if (1 != 0)
                    {
                        StageData[] stageDataArray1 = mapData1.stages;
                    }
                    MapController.__field_currentStage = stageData1;
                    if (TransitionUI.Instance == null)
                    {
                        obj7 = TransitionUI.Instance;
                    }
                    else
                    {
                        TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
                    }
                }
            }
            throw new NullReferenceException();
            L_180421f70:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(myPlayer1 != null))
            {
                MapController.reseting = false;
                MapController.index += 1;
                MapData mapData2 = MapController.__field_currentMap;
                if (mapData2 != null)
                {
                    if (mapData2.stages == null)
                    {
                        var obj10 = mapData2.stages;
                    }
                    else
                    {
                        long num4 = unchecked((long)(int)(MapController.index));
                        if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(mapData2.stages.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        StageData stageData2 = mapData2.stages[num4];
                        if (1 != 0)
                        {
                            StageData[] stageDataArray2 = mapData2.stages;
                        }
                        MapController.__field_currentStage = stageData2;
                        if (TransitionUI.Instance == null)
                        {
                            obj7 = TransitionUI.Instance;
                        }
                        else
                        {
                            TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
                        }
                    }
                }
            }
            else
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (MyPlayer.Instance.inventory == null)
                    {
                        goto L_180421f6f;
                    }
                    if (GameManager.Instance == null)
                    {
                        obj7 = GameManager.Instance;
                    }
                    else
                    {
                        PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
                        MapController.inventory = playerInventory1;
                        MapController.reseting = false;
                        MapController.index += 1;
                        MapData mapData3 = MapController.__field_currentMap;
                        if (mapData3 != null)
                        {
                            if (mapData3.stages == null)
                            {
                                var obj16 = mapData3.stages;
                            }
                            else
                            {
                                long num6 = unchecked((long)(int)(MapController.index));
                                if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(mapData3.stages.Length)))
                                {
                                    throw new IndexOutOfRangeException();
                                }
                                StageData stageData3 = mapData3.stages[num6];
                                if (1 != 0)
                                {
                                    StageData[] stageDataArray3 = mapData3.stages;
                                }
                                MapController.__field_currentStage = stageData3;
                                if (TransitionUI.Instance == null)
                                {
                                    obj7 = TransitionUI.Instance;
                                }
                                else
                                {
                                    TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
                                }
                            }
                        }
                    }
                }
            }
            L_180421f71:
            throw new NullReferenceException();
        }
        // RVA: 0x421C00 VA: 0x180421C00
        public static void LoadFinalStage()
        {
            object obj3;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!(MapController.reseting))
            {
                goto L_180421d80;
            }
            L_180421d7f:
            MapController.reseting = false;
            MapController.isFinalBossStage = true;
            if (TransitionUI.Instance == null)
            {
                obj3 = TransitionUI.Instance;
            }
            else
            {
                TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
            }
            throw new NullReferenceException();
            L_180421d80:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(myPlayer1 != null))
            {
                MapController.reseting = false;
                MapController.isFinalBossStage = true;
                if (TransitionUI.Instance == null)
                {
                    obj3 = TransitionUI.Instance;
                }
                else
                {
                    TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
                }
            }
            else
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (MyPlayer.Instance.inventory == null)
                    {
                        goto L_180421d7f;
                    }
                    if (GameManager.Instance == null)
                    {
                        obj3 = GameManager.Instance;
                    }
                    else
                    {
                        PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
                        MapController.inventory = playerInventory1;
                        MapController.reseting = false;
                        MapController.isFinalBossStage = true;
                        if (TransitionUI.Instance == null)
                        {
                            obj3 = TransitionUI.Instance;
                        }
                        else
                        {
                            TransitionUI.Instance.StartLoadingMap("LoadingScreen"); return;
                        }
                    }
                }
            }
            L_180421d81:
            throw new NullReferenceException();
        }
        // RVA: 0x4219B0 VA: 0x1804219B0
        public static bool IsFirstStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            return MapController.index == 0;
        }
        // RVA: 0x4218B0 VA: 0x1804218B0
        public static int GetStageIndex()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            return MapController.index;
        }
        // RVA: 0x421A10 VA: 0x180421A10
        public static bool IsLastStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            int num1;
            if (1 != 0)
            {
                num1 = MapController.index;
            }
            else
            {
                int num2 = MapController.index;
                num1 = num2;
            }
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 != null)
            {
                if (mapData1.stages == null)
                {
                    var obj2 = mapData1.stages;
                }
                else
                {
                    int num3 = mapData1.stages.Length;
                    return num1 == num3 - 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x421960 VA: 0x180421960
        public static bool IsFinalBossStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            return MapController.isFinalBossStage;
        }
        // RVA: 0x4224E0 VA: 0x1804224E0
        public static void TestFinalBoss()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapController.isFinalBossStage = true;
            MapController.index = 2;
        }
        // RVA: 0x421B60 VA: 0x180421B60
        public static bool IsTierFinalStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = runConfig1.mapTierIndex;
            return MapController.index == num1;
        }
        // RVA: 0x4217A0 VA: 0x1804217A0
        public static PlayerInventory GetPlayerInventory(CharacterData data)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.inventory == null)
            {
                PlayerInventory playerInventory1 = new PlayerInventory(data, false);
                MapController.inventory = playerInventory1;
            }
            if (1 != 0)
            {
                return MapController.inventory;
            }
            return MapController.inventory;
        }
        // RVA: 0x421900 VA: 0x180421900
        public static bool HasPlayerInventory() { return MapController.inventory != null; }
        // RVA: 0x422550 VA: 0x180422550
        public static void TestMap(MapData mapData, StageData stageData)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapController.__field_currentMap = mapData;
            MapController.__field_currentStage = stageData;
            if (mapData != null)
            {
                goto L_1804227a0;
            }
            L_180422799:
            throw new NullReferenceException();
            L_1804227a0:
            int num1 = 0;
            while (mapData.stages != null)
            {
                if (num1 >= mapData.stages.Length)
                {
                    goto L_1804226fc;
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(mapData.stages.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                StageData stageData1 = mapData.stages[unchecked((long)(int)(num1))];
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (stageData1 == stageData)
                {
                    MapController.index = num1;
                }
                num1 += 1;
            }
            StageData[] stageDataArray1 = mapData.stages;
            throw new NullReferenceException();
            L_1804226fc:
            RunConfig runConfig1 = new RunConfig();
            if (runConfig1 == null)
            {
                throw new NullReferenceException();
            }
            runConfig1.mapData = mapData;
            runConfig1.stageData = stageData;
            runConfig1.mapTierIndex = 2;
            MapController.runConfig = runConfig1;
            return;
            L_18042279f:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x4227B0 VA: 0x1804227B0
        public static void TestMap(RunConfig testConfig)
        {
            DataManager dataManager1 = DataManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(CharacterMenu).TypeHandle);
            if (dataManager1 != null)
            {
                CharacterData characterData1 = dataManager1.GetCharacterData(CharacterMenu.selectedCharacter);
                PlayerInventory playerInventory1 = new PlayerInventory(characterData1, false);
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapController.inventory = playerInventory1;
                MapController.index = 2;
                MapController.isFinalBossStage = true;
                MapController.runConfig = testConfig;
                RunConfig runConfig1 = MapController.runConfig;
                if (runConfig1 != null)
                {
                    MapData obj9;
                    if (1 != 0)
                    {
                        obj9 = runConfig1.mapData;
                    }
                    else
                    {
                        MapData mapData1 = runConfig1.mapData;
                        obj9 = mapData1;
                    }
                    MapController.__field_currentMap = obj9;
                    RunConfig runConfig2 = MapController.runConfig;
                    if (runConfig2 != null)
                    {
                        StageData obj12;
                        if (1 != 0)
                        {
                            obj12 = runConfig2.stageData;
                        }
                        else
                        {
                            StageData stageData1 = runConfig2.stageData;
                            obj12 = stageData1;
                        }
                        MapController.__field_currentStage = obj12;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x421AC0 VA: 0x180421AC0
        public static bool IsMainMenu()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            Scene scene1 = SceneManager.GetActiveScene();
            Scene scene2 = scene1;
            string text1 = scene2.name;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            bool flag1 = text1 == MapController.mainMenuSceneName;
            return flag1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public MapController() : base()
        {
        }
        // RVA: 0x422AA0 VA: 0x180422AA0
        static MapController()
        {
            MapController.index = 0;
            MapController.isFinalBossStage = false;
            MapController.reseting = false;
            MapController.mainMenuSceneName = "MainMenu";
        }
    }
}
