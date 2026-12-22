using System.Collections;
using System.Collections.Generic;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4784

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.HUD.Chatbox;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableCryptLeave : BaseInteractable
{
    public LocalizedString stringLeave; // 0x58
    [global::System.NonSerialized] public bool hasInteracted; // 0x60
    public static Action<float> A_FirstDungeonCompleted; // static @0x0
    [global::System.NonSerialized] public RsgController.EDungeonType dungeonType; // 0x64
    [global::System.NonSerialized] public Vector3 teleportPosition; // 0x68
    [global::System.NonSerialized] public Vector3 teleportDir; // 0x74
    [global::System.NonSerialized] public Vector3 teleportDirCamera; // 0x80
    // RVA: 0x4C8280 VA: 0x1804C8280 Slot: 4
    public override bool Interact()
    {
        this.hasInteracted = true;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            myPlayer1.isTeleporting = true;
            if (AudioManager.Instance == null)
            {
                var obj6 = AudioManager.Instance;
            }
            else
            {
                AudioManager.Instance.PlayDungeonDoorEnter();
                TransitionUI transitionUi1 = TransitionUI.Instance;
                Action action1 = new Action(this.Teleport);
                if (transitionUi1 != null)
                {
                    transitionUi1.StartTransition(action1, 0.25f, 0f);
                    return true;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C83F0 VA: 0x1804C83F0
    public void SetType(RsgController.EDungeonType dungeonType)
    {
        this.dungeonType = dungeonType;
    }
    // RVA: 0x4C8A20 VA: 0x1804C8A20
    public void Teleport()
    {
        GameManager.Instance.StopDungeon();
        MsPlayer.Instance.isTeleporting = false;
        MsPlayer.Instance.TeleportPlayerImmediate(this.teleportPosition, this.teleportDir, this.teleportDirCamera, 20f);
        if (this.dungeonType == RsgController.EDungeonType.BossDungeon)
        {
            RsgController.Instance.roomBoss.Activate();
            MusicController.Instance.StopMusic();
        }
        else
        {
            if (!MsChallengesTracker.HasChallengeModifier("crypt"))
            {
                UiManager.Instance.mapTile.StartAnimation();
            }
            this.ShowTime();
            UiManager.Instance.objective.GraveyardKeys();
            if (InteractableCryptLeave.A_FirstDungeonCompleted != null)
            {
                InteractableCryptLeave.A_FirstDungeonCompleted.Invoke(MsTime.cryptTimer);
            }
        }
        RsgController.Instance.ClearMap();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x4C8400 VA: 0x1804C8400
    public void ShowTime()
    {
        string text4;
        string text5;
        object obj31;
        object obj32;
        object obj39;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.cryptTimer;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            goto L_1804c8740;
        }
        L_1804c8739:
        int num1 = 0;
        float real2 = 0f;
        L_1804c873f:
        float real3 = real1 - real2;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        bool flag1;
        if (unchecked((sbyte)(num1)) == 0)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            string text1 = MyColorUtility.negativeColorString;
            string text2 = TimerUtility.TimerToString(real1);
            string text3 = string.Concat("Escape time: ", text2, "!");
            text4 = text3;
            text5 = text1;
            flag1 = (real2 > 0f) == true;
        }
        else
        {
            string text6 = MyColorUtility.positiveColorString;
            string text7 = TimerUtility.TimerToString(real1);
            string text8 = string.Concat("Escape time: ", text7, "!");
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            Color color1 = MyColorUtility.GetItemRarityColor(EItemRarity.Legendary);
            float real4 = color1.r;
            float real5 = color1.g;
            float real6 = color1.b;
            float real7 = color1.a;
            float real8 = color1.r;
            float real9 = color1.g;
            float real10 = color1.b;
            float real11 = color1.a;
            string text9 = MyColorUtility.ColorToHex(new Color { r = real4, g = real5, b = real6, a = real7 });
            string text10 = string.Concat("<color=#", text9, ">");
            string text11 = TimerUtility.TimerToString(real1);
            string text12 = string.Concat("[PB] Escape time: ", text10, text11, "</color>!");
            text4 = text12;
            text5 = text6;
            flag1 = (real2 > 0f) == true;
        }
        if (flag1)
        {
            string obj35;
            if ((0f > real1 - real2) == false)
            {
                string text13 = real3.ToString("F2");
                string text14 = string.Concat("+", text13);
                obj35 = text14;
            }
            else
            {
                string text15 = real3.ToString("F2");
                obj35 = text15;
            }
            string[] textArray1 = new string[6];
            if (textArray1 != null)
            {
                if (unchecked((uint)(textArray1.Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x0] = text4;
                if (unchecked((uint)(textArray1.Length)) <= 1)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x1] = " (<color=";
                if (unchecked((uint)(textArray1.Length)) <= 2)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x2] = text5;
                if (unchecked((uint)(textArray1.Length)) <= 3)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x3] = ">";
                if (unchecked((uint)(textArray1.Length)) <= 4)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x4] = obj35;
                if (unchecked((uint)(textArray1.Length)) <= 5)
                {
                    throw new IndexOutOfRangeException();
                }
                textArray1[0x5] = "</color>)";
                string text16 = string.Concat(textArray1);
                if (UiManager.Instance == null)
                {
                    obj31 = UiManager.Instance;
                }
                else if (UiManager.Instance.feed == null)
                {
                    obj31 = UiManager.Instance;
                    obj32 = UiManager.Instance.feed;
                }
                else
                {
                    UiManager.Instance.feed.SetFeed(text16, 8.5f, null);
                    return;
                }
            }
        }
        else if (UiManager.Instance == null)
        {
            obj31 = UiManager.Instance;
        }
        else if (UiManager.Instance.feed == null)
        {
            obj31 = UiManager.Instance;
            obj32 = UiManager.Instance.feed;
        }
        else
        {
            UiManager.Instance.feed.SetFeed(text4, 8.5f, null);
            return;
        }
        throw new NullReferenceException();
        L_1804c8740:
        if (saveManager1.stats == null)
        {
            obj39 = saveManager1.stats;
            goto L_1804c8739;
        }
        if (saveManager1.stats.times == null)
        {
            obj39 = saveManager1.stats;
            goto L_1804c8739;
        }
        if (1 != 0)
        {
            StatsSaveFile statsSaveFile1 = saveManager1.stats;
        }
        if (false)
        {

        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if (saveManager2.stats == null)
            {
                obj31 = saveManager2.stats;
            }
            else if (saveManager2.stats.times == null)
            {
                obj31 = saveManager2.stats;
                obj32 = saveManager2.stats.times;
            }
            else
            {
                float real12 = saveManager2.stats.times[(int)(0)];
                if ((real12 > real1) != true)
                {
                    if (float.IsNaN(real12))
                    {
                        num1 = 0;
                        real2 = real12;
                        goto L_1804c873f;
                    }
                    if (!(real12 == 0f || float.IsNaN(real12)))
                    {
                        num1 = 0;
                        real2 = real12;
                        goto L_1804c873f;
                    }
                }
                if (false)
                {

                }
                SaveManager saveManager3 = SaveManager.__field_Instance;
                if (saveManager3 != null)
                {
                    if (saveManager3.stats == null)
                    {
                        obj31 = saveManager3.stats;
                    }
                    else if (saveManager3.stats.times == null)
                    {
                        obj31 = saveManager3.stats;
                        obj32 = saveManager3.stats.times;
                    }
                    else
                    {
                        saveManager3.stats.times[(int)(0)] = real1;
                        if (false)
                        {

                        }
                        SaveManager saveManager4 = SaveManager.__field_Instance;
                        if (saveManager4 != null)
                        {
                            saveManager4.SaveStats();
                            num1 = 1;
                            real2 = real12;
                            goto L_1804c873f;
                        }
                    }
                }
            }
        }
        L_1804c8741:
        throw new NullReferenceException();
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.stringLeave == null)
        {
            throw new NullReferenceException();
        }
        return this.stringLeave.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C8270 VA: 0x1804C8270 Slot: 7
    public override bool CanInteract()
    {
        return !this.hasInteracted;
    }
    // RVA: 0x4C83B0 VA: 0x1804C83B0
    public void SetTeleportTransform(Vector3 pos, Vector3 dir, Vector3 cameraDir)
    {
        float real1 = pos.x;
        float real2 = pos.y;
        this.teleportPosition.x = real1;
        this.teleportPosition.y = real2;
        float real3 = dir.x;
        float real4 = dir.y;
        this.teleportDir.x = real3;
        this.teleportDir.y = real4;
        float real5 = pos.z;
        this.teleportPosition.z = real5;
        float real6 = dir.z;
        this.teleportDir.z = real6;
        float real7 = cameraDir.x;
        float real8 = cameraDir.y;
        this.teleportDirCamera.x = real7;
        this.teleportDirCamera.y = real8;
        float real9 = cameraDir.z;
        this.teleportDirCamera.z = real9;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableCryptLeave() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
