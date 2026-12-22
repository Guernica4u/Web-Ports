using System.Collections;
using System.Globalization;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5500

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{

    public partial class ChallengesTracker
    {
        public const string MODIFIER_NO_MOVEMENT = "no_movement";
        public const string MODIFIER_NO_ITEMS = "no_items";
        public const string MODIFIER_NO_WEAPONS = "no_weapons";
        public const string MODIFIER_INVERTED_CONTROLS = "inverted_controls";
        public const string MODIFIER_BLIND = "blind";
        public const string MODIFIER_SPEEDRUN = "speedrun";
        public const string MODIFIER_CRYPT = "crypt";
        public const string MODIFIER_MINIMALIST = "minimalist";
        public const string MODIFIER_NO_XP = "no_xp";
        public static ChallengeWinCondition winCondition; // static @0x0
        public static ChallengeModifier[] challengeModifiers; // static @0x8
        public static HashSet<string> modifierNames; // static @0x10
        public const float silverAddPerChallenge = 0.01f;
        public static bool victory; // static @0x18
        public static Action<ChallengeData> A_ChallengeCompleted; // static @0x20
        // RVA: 0x3FEDC0 VA: 0x1803FEDC0
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            Action action1 = MapController.A_NewRunStarted;
            Action action2 = new Action(ChallengesTracker.OnNewRunStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MapController.A_NewRunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MapController.A_NewRunStarted = null;
            }
            Action action4 = GameManager.A_GameOver;
            Action action5 = new Action(ChallengesTracker.OnGameOver);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action12 = new Action<PlayerInventory>(ChallengesTracker.OnInventoryInitialized);
            Delegate delegate3 = Delegate.Combine(action11, action12);
            if (delegate3 != null)
            {
                Action<PlayerInventory> action13 = delegate3 as Action<PlayerInventory>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action13;
                Action<PlayerInventory> action14 = delegate3 as Action<PlayerInventory>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Action action8 = EnemyManager.A_StageBossDied;
            Action action9 = new Action(ChallengesTracker.OnStagebossDefeated);
            Delegate delegate4 = Delegate.Combine(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                EnemyManager.A_StageBossDied = action10;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                EnemyManager.A_StageBossDied = null;
            }
        }
        // RVA: 0x3FE520 VA: 0x1803FE520
        public static void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            Action action1 = MapController.A_NewRunStarted;
            Action action2 = new Action(ChallengesTracker.OnNewRunStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MapController.A_NewRunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MapController.A_NewRunStarted = null;
            }
            Action action4 = GameManager.A_GameOver;
            Action action5 = new Action(ChallengesTracker.OnGameOver);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action12 = new Action<PlayerInventory>(ChallengesTracker.OnInventoryInitialized);
            Delegate delegate3 = Delegate.Remove(action11, action12);
            if (delegate3 != null)
            {
                Action<PlayerInventory> action13 = delegate3 as Action<PlayerInventory>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action13;
                Action<PlayerInventory> action14 = delegate3 as Action<PlayerInventory>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Action action8 = EnemyManager.A_StageBossDied;
            Action action9 = new Action(ChallengesTracker.OnStagebossDefeated);
            Delegate delegate4 = Delegate.Remove(action8, action9);
            if (delegate4 != null)
            {
                Action action10 = delegate4 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                EnemyManager.A_StageBossDied = action10;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                EnemyManager.A_StageBossDied = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            ChallengesTracker.CleanupChallengeModifiers(); return;
        }
        // RVA: 0x3FFB90 VA: 0x1803FFB90
        public static void OnNewRunStarted()
        {
            victory = false;
            modifierNames.Clear();
            CleanupChallengeModifiers();
            ChallengeData challenge = MapController.runConfig.challenge;
            if (challenge == null) return;
            challengeModifiers = new ChallengeModifier[challenge.challengeModifiers.Length];
            for (int i = 0; i < challengeModifiers.Length; i++)
            {
                challengeModifiers[i] = UnityEngine.Object.Instantiate(challenge.challengeModifiers[i]);
                challengeModifiers[i].Init(challenge);
                modifierNames.Add(challengeModifiers[i].internalName);
            }
            if (challenge.winCondition == null) throw new Exception("Challenge [" + challenge.name + "] is missing a win condition");
            winCondition = UnityEngine.Object.Instantiate(challenge.winCondition);
            winCondition.Init(challenge);
        }
        // RVA: 0x3FEBA0 VA: 0x1803FEBA0
        public static ChallengeData GetCurrentChallenge()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.runConfig == null)
            {
                return null;
            }
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 == null)
            {
                throw new NullReferenceException();
            }
            return runConfig1.challenge;
        }
        // RVA: 0x4005E0 VA: 0x1804005E0
        public static void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.challengeModifiers == null)
            {
                return;
            }
            ChallengeModifier[] challengeModifierArray1 = ChallengesTracker.challengeModifiers;
            if (challengeModifierArray1 != null)
            {
                goto L_1804006d3;
            }
            L_1804006d2:
            throw new NullReferenceException();
            L_1804006d3:
            if (unchecked((long)(uint)(ChallengesTracker.challengeModifiers.Length)) != 0)
            {
                ChallengeModifier[] challengeModifierArray2 = ChallengesTracker.challengeModifiers;
                if (challengeModifierArray2 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = 0;
                ChallengeModifier[] challengeModifierArray3 = challengeModifierArray2;
                while (!(num1 >= challengeModifierArray3.Length))
                {
                    if (unchecked((uint)(num1)) >= unchecked((uint)(challengeModifierArray3.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    ChallengeModifier challengeModifier1 = challengeModifierArray3[unchecked((long)(int)(num1))];
                    if (challengeModifier1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    challengeModifier1.Tick();
                    num1 += 1;
                }
            }
            return;
            L_1804006cc:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3FE340 VA: 0x1803FE340
        public static void CleanupChallengeModifiers()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.challengeModifiers != null)
            {
                goto L_1803fe517;
            }
            L_1803fe45d:
            ChallengeWinCondition challengeWinCondition1 = ChallengesTracker.winCondition;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (challengeWinCondition1 != null)
            {
                goto L_1803fe519;
            }
            return;
            L_1803fe519:
            ChallengeWinCondition challengeWinCondition2 = ChallengesTracker.winCondition;
            if (challengeWinCondition2 != null)
            {
                goto L_1803fe51b;
            }
            L_1803fe510:
            throw new NullReferenceException();
            L_1803fe51b:
            challengeWinCondition2.Cleanup();
            ChallengesTracker.winCondition = null;
            return;
            throw new IndexOutOfRangeException();
            L_1803fe517:
            ChallengeModifier[] challengeModifierArray1 = ChallengesTracker.challengeModifiers;
            if (challengeModifierArray1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            ChallengeModifier[] challengeModifierArray2 = challengeModifierArray1;
            while (!(num1 >= challengeModifierArray2.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(challengeModifierArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                ChallengeModifier challengeModifier1 = challengeModifierArray2[unchecked((long)(int)(num1))];
                if (challengeModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                challengeModifier1.Cleanup();
                num1 += 1;
            }
            ChallengesTracker.challengeModifiers = null;
            goto L_1803fe45d;
            L_1803fe518:
            L_1803fe516:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3FE990 VA: 0x1803FE990
        public static void CompleteChallenge()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 != null)
            {
                ChallengeData challengeData1 = runConfig1.challenge;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (challengeData1 == null)
                {
                    return;
                }
                RunConfig runConfig2 = MapController.runConfig;
                if (runConfig2 != null)
                {
                    if (runConfig2.challenge == null)
                    {
                        var obj6 = runConfig2.challenge;
                    }
                    else
                    {
                        string text1 = runConfig2.challenge.internalName;
                        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                        bool flag2 = MyAchievements.TryUnlock(text1);
                        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                        Action<ChallengeData> action11 = ChallengesTracker.A_ChallengeCompleted;
                        if (action11 == null)
                        {
                            return;
                        }
                        Action<ChallengeData> action12 = ChallengesTracker.A_ChallengeCompleted;
                        RunConfig runConfig3 = MapController.runConfig;
                        if (runConfig3 != null)
                        {
                            action12.Invoke(runConfig3.challenge);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3FEC30 VA: 0x1803FEC30
        public static bool HasChallengeModifier(string internalName)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            HashSet<string> hashSet11 = ChallengesTracker.modifierNames;
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            return hashSet11.Contains(internalName);
        }
        // RVA: 0x3FEB30 VA: 0x1803FEB30
        public static List<string> GetChallengeModifiers()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            return Enumerable.ToList<string>(ChallengesTracker.modifierNames);
        }
        // RVA: 0x3FF5F0 VA: 0x1803FF5F0
        public static void OnInventoryInitialized(PlayerInventory pinv)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.IsFirstStage())
            {
                object obj21;
                Type type1 = typeof(EMyStat);
                string text1 = (EMyStat.challengesCompleted).ToString();
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                float real1 = MyStats.GetStat(text1);
                int num3 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                if (!(num3 <= 0))
                {
                    goto L_1803ffb80;
                }
                L_1803ff7c8:
                RunConfig runConfig1 = MapController.runConfig;
                if (runConfig1 != null)
                {
                    goto L_1803ffb82;
                }
                L_1803ffb7f:
                throw new NullReferenceException();
                L_1803ffb82:
                float real2 = runConfig1.GetSilverMultiplier();
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                if (((global::WebPort.Raw.Abs(real2 - 1.0f)) > 0.001f) != false)
                {
                    if (pinv == null)
                    {
                        throw new NullReferenceException();
                    }
                    StatInventory statInventory1 = pinv.statInventory;
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    statModifier1.stat = EStat.SilverIncreaseMultiplier;
                    RunConfig runConfig2 = MapController.runConfig;
                    if (runConfig2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real3 = runConfig2.GetSilverMultiplier();
                    statModifier1.modification = real3;
                    statModifier1.modifyType = EStatModifyType.Multiplication;
                    if (statInventory1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    statInventory1.ChangeStat(statModifier1, true, 0f, true);
                }
                if (DataManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                ShopItemData shopItemData1 = DataManager.Instance.GetShopItemData(EShopItem.Silver);
                if (shopItemData1 == null)
                {
                    throw new NullReferenceException();
                }
                int num6 = shopItemData1.GetLevel();
                if (!(num6 <= 0))
                {
                    if (pinv == null)
                    {
                        throw new NullReferenceException();
                    }
                    StatInventory statInventory2 = pinv.statInventory;
                    StatModifier statModifier2 = new StatModifier();
                    if (statModifier2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    statModifier2.stat = EStat.SilverIncreaseMultiplier;
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData2 = DataManager.Instance.GetShopItemData(EShopItem.Silver);
                    if (shopItemData2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num7 = shopItemData2.GetLevel();
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData3 = DataManager.Instance.GetShopItemData(EShopItem.Silver);
                    if (shopItemData3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    statModifier2.modifyType = EStatModifyType.Addition;
                    float real4 = shopItemData3.value / 100.0f * (float)(num7);
                    statModifier2.modification = real4;
                    if (statInventory2 == null)
                    {
                        float real5 = (float)(num7);
                        throw new NullReferenceException();
                    }
                    statInventory2.ChangeStat(statModifier2, true, 0f, true);
                }
                RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                if (ChallengesTracker.challengeModifiers == null)
                {
                    return;
                }
                ChallengeModifier[] challengeModifierArray1 = ChallengesTracker.challengeModifiers;
                if (challengeModifierArray1 == null)
                {
                    throw new NullReferenceException();
                }
                ChallengeModifier[] challengeModifierArray2 = challengeModifierArray1;
                int num8 = 0;
                while (!(num8 >= challengeModifierArray2.Length))
                {
                    if (unchecked((uint)(num8)) >= unchecked((uint)(challengeModifierArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    long num9 = unchecked((long)(int)(num8));
                    ChallengeModifier challengeModifier1 = challengeModifierArray2[num9];
                    if (challengeModifier1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (challengeModifier1.statModifiers == null)
                    {
                        throw new NullReferenceException();
                    }
                    ChallengeModifier challengeModifier2 = challengeModifier1;
                    ChallengeModifier[] challengeModifierArray3 = challengeModifierArray2;
                    int num10 = num8;
                    int num11 = 0;
                    StatModifier[] statModifierArray1 = challengeModifier1.statModifiers;
                    while (true)
                    {
                        object obj36;
                        int num12 = statModifierArray1.Length;
                        if (num11 >= num12)
                        {
                            break;
                        }
                        if (unchecked((uint)(num11)) >= unchecked((uint)(num12)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        StatModifier statModifier3 = statModifierArray1[unchecked((long)(int)(num11))];
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer1.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        StatInventory statInventory3 = myPlayer1.inventory.statInventory;
                        if (statInventory3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        statInventory3.ChangeStat(statModifier3, true, 0f, false);
                        num11 += 1;
                    }
                    challengeModifier2.OnStatsApplied();
                    challengeModifierArray2 = challengeModifierArray3;
                    num8 = num10 + 1;
                }
                goto L_1803ffb81;
                L_1803ffb80:
                if (pinv != null)
                {
                    StatInventory statInventory4 = pinv.statInventory;
                    StatModifier statModifier4 = new StatModifier();
                    if (statModifier4 != null)
                    {
                        statModifier4.stat = EStat.SilverIncreaseMultiplier;
                        type1 = typeof(EMyStat);
                        string text2 = (EMyStat.challengesCompleted).ToString();
                        float real6 = MyStats.GetStat(text2);
                        statModifier4.modifyType = EStatModifyType.Addition;
                        float real7 = (float)((real6 >= -2147483648f && real6 < 2147483648f ? unchecked((int)real6) : int.MinValue)) * 0.01f;
                        statModifier4.modification = real7;
                        if (statInventory4 == null)
                        {
                            int num13 = (real6 >= -2147483648f && real6 < 2147483648f ? unchecked((int)real6) : int.MinValue);
                        }
                        else
                        {
                            statInventory4.ChangeStat(statModifier4, true, 0f, true);
                            goto L_1803ff7c8;
                        }
                    }
                }
                throw new NullReferenceException();
                L_1803ffb81: ;
            }
            return;
            L_1803ffb79:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3FECB0 VA: 0x1803FECB0
        public static bool HasChallenge()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            RunConfig runConfig1 = MapController.runConfig;
            if (runConfig1 != null)
            {
                ChallengeData challengeData1 = runConfig1.challenge;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (challengeData1 == null)
                {
                    return false;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                if (ChallengesTracker.challengeModifiers == null)
                {
                    return false;
                }
                ChallengeModifier[] challengeModifierArray1 = ChallengesTracker.challengeModifiers;
                if (challengeModifierArray1 != null)
                {
                    if (unchecked((long)(uint)(ChallengesTracker.challengeModifiers.Length)) == 0)
                    {
                        return false;
                    }
                    return true;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3FF200 VA: 0x1803FF200
        public static void OnGameOver()
        {
            EMap map = MapController.__field_currentMap.eMap;
            MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
            meta.VerifyMap(map);
            MapProgress progress = meta.mapsProgress[map];
            int tier = MapController.runConfig.mapTierIndex;
            progress.numRunsByTier.TryGetValue(tier, out int runs);
            progress.numRunsByTier[tier] = runs + 1;
            if (!victory) return;
            if (!progress.tierCompletionsWithCharacters.ContainsKey(tier)) progress.tierCompletionsWithCharacters.Add(tier, new HashSet<ECharacter>());
            progress.tierCompletionsWithCharacters[tier].Add(MyPlayer.Instance.character);
            progress.CompleteTier(tier);
        }
        // RVA: 0x4001C0 VA: 0x1804001C0
        public static void OnStagebossDefeated()
        {
            if (!MapController.IsTierFinalStage()) return;
            victory = true;
            EMap map = MapController.__field_currentMap.eMap;
            MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
            meta.VerifyMap(map);
            MapProgress progress = meta.mapsProgress[map];
            int tier = progress.lastSelectTier;
            if (!progress.tierFastestTimes.TryGetValue(tier, out float best) || MyTime.runTimer < best) progress.tierFastestTimes[tier] = MyTime.runTimer;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ChallengesTracker() : base()
        {
        }
        // RVA: 0x4006E0 VA: 0x1804006E0
        static ChallengesTracker()
        {
            HashSet<string> hashSet11 = new HashSet<string>();
            ChallengesTracker.modifierNames = hashSet11;
            ChallengesTracker.victory = false;
        }
    }
}
