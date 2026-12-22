using System.Collections;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4834

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class AlwaysManager : MonoBehaviour
{
    public SaveManager saveManager; // 0x20
    public DataManager dataManager; // 0x28
    public SteamManager steamManager; // 0x30
    public GameObject rewiredManager; // 0x38
    public GameObject eventSystem; // 0x40
    public AlwaysUi alwaysUi; // 0x48
    public static AlwaysManager Instance; // static @0x0
    public Material playerMaterialPreset; // 0x50
    [global::System.NonSerialized] public int index; // 0x58
    [global::System.NonSerialized] public Enemy testEnemy; // 0x60
    // RVA: 0x4F6DA0 VA: 0x1804F6DA0
    public void Awake()
    {
        AlwaysManager alwaysManager1 = AlwaysManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (alwaysManager1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            object obj15;
            AlwaysManager.Instance = this;
            GameObject gameObject2 = this.gameObject;
            UnityEngine.Object.DontDestroyOnLoad(gameObject2);
            RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
            string text1 = Application.version;
            string text2 = Application.unityVersion;
            string text3 = string.Concat("Playing on version ", text1, "\n Unity Version ", text2);
            RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
            Debug.Log(text3);
            RuntimeHelpers.RunClassConstructor(typeof(AlwaysManager.__c).TypeHandle);
            Func<JsonSerializerSettings> func11 = AlwaysManager.__c.__9__8_0;
            Func<JsonSerializerSettings> obj12;
            if (func11 != null)
            {
                obj12 = func11;
            }
            else
            {
                AlwaysManager.__c obj13 = AlwaysManager.__c.__9;
                Func<JsonSerializerSettings> func12 = new Func<JsonSerializerSettings>(obj13._Awake_b__8_0);
                AlwaysManager.__c.__9__8_0 = func12;
                obj12 = func12;
            }
            RuntimeHelpers.RunClassConstructor(typeof(JsonConvert).TypeHandle);
            JsonConvert.DefaultSettings = obj12;
            if (this.saveManager == null)
            {
                obj15 = this.saveManager;
            }
            else
            {
                this.saveManager.Init();
                if (this.dataManager == null)
                {
                    obj15 = this.dataManager;
                }
                else
                {
                    this.dataManager.Load();
                    if (this.steamManager == null)
                    {
                        obj15 = this.steamManager;
                    }
                    else
                    {
                        this.steamManager.Load();
                        if (this.rewiredManager == null)
                        {
                            obj15 = this.rewiredManager;
                        }
                        else
                        {
                            this.rewiredManager.SetActive(true);
                            if (this.eventSystem == null)
                            {
                                obj15 = this.eventSystem;
                            }
                            else
                            {
                                GameObject gameObject3 = this.eventSystem.gameObject;
                                if (gameObject3 != null)
                                {
                                    gameObject3.SetActive(true);
                                    RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                    EnemyTargeting.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                                    XpUtility.Init();
                                    Assets.Scripts.Saves___Serialization.Progression.Progression.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                    MyTime.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
                                    MoneyUtility.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(FxUtility).TypeHandle);
                                    FxUtility.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
                                    Potato.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
                                    DebuffFactory.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
                                    InteractablesStatus.Init();
                                    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                    SaveManager saveManager1 = SaveManager.__field_Instance;
                                    if (saveManager1 != null)
                                    {
                                        saveManager1.Load(false); return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F74E0 VA: 0x1804F74E0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.RefreshCursor(); return;
    }
    // RVA: 0x4F7520 VA: 0x1804F7520
    public void Update()
    {
        AlwaysManager alwaysManager1 = AlwaysManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(alwaysManager1 != this))
        {
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.Update();
            RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
            WindowManager.Update();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            MyTime.Update();
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            MyAchievements.Update();
        }
    }
    // RVA: 0x4F72D0 VA: 0x1804F72D0
    public void FixedUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        MyTime.FixedUpdate();
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        ChallengesTracker.Tick(); return;
    }
    // RVA: 0x4F7340 VA: 0x1804F7340
    public void OnDestroy()
    {
        AlwaysManager alwaysManager1 = AlwaysManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(alwaysManager1 != this))
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            MyTime.Cleanup();
            Assets.Scripts.Saves___Serialization.Progression.Progression.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            MoneyUtility.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(FxUtility).TypeHandle);
            FxUtility.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(Potato).TypeHandle);
            Potato.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
            EnemyTargeting.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
            DebuffFactory.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            InteractablesStatus.Cleanup();
        }
    }
    // RVA: 0x4F7640 VA: 0x1804F7640
    public AlwaysManager() : base()
    {
        this.index = 73;
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static AlwaysManager.__c __9; // static @0x0
        public static Func<JsonSerializerSettings> __9__8_0; // static @0x8
        // RVA: 0x513FC0 VA: 0x180513FC0
        static __c()
        {
            AlwaysManager.__c obj1 = new AlwaysManager.__c();
            AlwaysManager.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x513E10 VA: 0x180513E10
        public Newtonsoft.Json.JsonSerializerSettings _Awake_b__8_0()
        {
            var settings = new Newtonsoft.Json.JsonSerializerSettings();
            settings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
            return settings;
        }
    }
}
