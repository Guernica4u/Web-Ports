using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data.MapsAndStages;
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
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5503

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{

    public static partial class MyAchievements
    {
        public static bool testUnlockEverything; // static @0x0
        public static bool hasUnsavedChanges; // static @0x1
        public static Action<MyAchievement> A_Unlocked; // static @0x8
        public static Action<string> A_TryUnlock; // static @0x10
        public static Dictionary<string, List<MyAchievement>> statTrackers; // static @0x18
        public static bool startedTracking; // static @0x20
        public static int fakeCharacters; // static @0x24
        public static int fakeWeapons; // static @0x28
        public static int fakeItems; // static @0x2c
        public static int fakeMaps; // static @0x30
        public static int fakeTomes; // static @0x34
        public static int fakeAchievements; // static @0x38
        public static HashSet<MyStat> queuedStatNames; // static @0x40
        public static float statTrackersCooldown; // static @0x48
        public static float nextStatTrackersCheck; // static @0x4c
        public static float nextSaveTimeReady; // static @0x50
        public static float saveCooldown; // static @0x54
        // RVA: 0x383DA0 VA: 0x180383DA0
        public static bool IsTestUnlockEverything()
        {
        return false;
        }
        // RVA: 0x405550 VA: 0x180405550
        public static void Init()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.TryStartStatTracking();
        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
        Action<string, MyStat> action21 = MyStats.A_StatUpdated;
        Action<string, MyStat> action22 = new Action<string, MyStat>(MyAchievements.OnStatUpdated);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<string, MyStat> action23 = delegate1 as Action<string, MyStat>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MyStats.A_StatUpdated = action23;
            Action<string, MyStat> action24 = delegate1 as Action<string, MyStat>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyStats.A_StatUpdated = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_ProgressionSaved;
        Action action2 = new Action(MyAchievements.OnProgressionSaved);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_ProgressionSaved = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_ProgressionSaved = null;
        }
        Action action4 = SaveManager.A_SavesLoaded;
        Action action5 = new Action(MyAchievements.OnProgressionLoaded);
        Delegate delegate3 = Delegate.Combine(action4, action5);
        if (delegate3 != null)
        {
            Action action6 = delegate3 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action6;
            Action action7 = delegate3 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        Action action8 = DataManager.A_DataLoaded;
        Action action9 = new Action(MyAchievements.OnDataLoaded);
        Delegate delegate4 = Delegate.Combine(action8, action9);
        if (delegate4 != null)
        {
            Action action10 = delegate4 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            DataManager.A_DataLoaded = action10;
            Action action11 = delegate4 as Action;
            if (action11 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            DataManager.A_DataLoaded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action12 = MyTime.A_Pause;
        Action<bool> action13 = new Action<bool>(MyAchievements.OnPause);
        Delegate delegate5 = Delegate.Combine(action12, action13);
        if (delegate5 != null)
        {
            Action<bool> action14 = delegate5 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action14;
            Action<bool> action15 = delegate5 as Action<bool>;
            if (action15 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
        }
        // RVA: 0x404C80 VA: 0x180404C80
        public static void Cleanup()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
        Action<string, MyStat> action21 = MyStats.A_StatUpdated;
        Action<string, MyStat> action22 = new Action<string, MyStat>(MyAchievements.OnStatUpdated);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<string, MyStat> action23 = delegate1 as Action<string, MyStat>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            MyStats.A_StatUpdated = action23;
            Action<string, MyStat> action24 = delegate1 as Action<string, MyStat>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyStats.A_StatUpdated = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_ProgressionSaved;
        Action action2 = new Action(MyAchievements.OnProgressionSaved);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_ProgressionSaved = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_ProgressionSaved = null;
        }
        Action action4 = SaveManager.A_SavesLoaded;
        Action action5 = new Action(MyAchievements.OnProgressionLoaded);
        Delegate delegate3 = Delegate.Remove(action4, action5);
        if (delegate3 != null)
        {
            Action action6 = delegate3 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action6;
            Action action7 = delegate3 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        Action action8 = DataManager.A_DataLoaded;
        Action action9 = new Action(MyAchievements.OnDataLoaded);
        Delegate delegate4 = Delegate.Remove(action8, action9);
        if (delegate4 != null)
        {
            Action action10 = delegate4 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            DataManager.A_DataLoaded = action10;
            Action action11 = delegate4 as Action;
            if (action11 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            DataManager.A_DataLoaded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action12 = MyTime.A_Pause;
        Action<bool> action13 = new Action<bool>(MyAchievements.OnPause);
        Delegate delegate5 = Delegate.Remove(action12, action13);
        if (delegate5 != null)
        {
            Action<bool> action14 = delegate5 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action14;
            Action<bool> action15 = delegate5 as Action<bool>;
            if (action15 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
        }
        // RVA: 0x406D50 VA: 0x180406D50
        public static void TryStartStatTracking()
        {
            if (DataManager.Instance == null || !SaveManager.loaded || MyAchievements.startedTracking) return;
            MyAchievements.startedTracking = true;
            foreach (MyAchievement ach in DataManager.Instance.unsortedAchievements)
            {
                if (MyAchievements.IsUnlocked(ach) || string.IsNullOrEmpty(ach.statName)) continue;
                if (MyStats.GetStat(ach.statName) >= (float)ach.targetValue) { MyAchievements.TryUnlock(ach.internalName); continue; }
                if (SaveManager.__field_Instance.progression.achievements.Contains(ach.internalName)) continue;
                if (!MyAchievements.statTrackers.ContainsKey(ach.statName)) MyAchievements.statTrackers.Add(ach.statName, new List<MyAchievement>());
                MyAchievements.statTrackers[ach.statName].Add(ach);
            }
        }
        // RVA: 0x4071F0 VA: 0x1804071F0
        public static bool TryUnlock(string unlockName)
        {
            if (SaveManager.__field_Instance.progression.achievements.Contains(unlockName)) return false;
            MyAchievement achievement = DataManager.Instance.GetAchievement(unlockName);
            if (achievement == null) return false;
            SaveManager.__field_Instance.progression.CompleteAchievement(achievement);
            hasUnsavedChanges = true;
            if (A_TryUnlock != null) A_TryUnlock(unlockName);
            if (A_Unlocked != null) A_Unlocked(achievement);
            return true;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0
        public static bool AreAchievementsDisabled()
        {
        return false;
        }
        // RVA: 0x406AF0 VA: 0x180406AF0
        public static void OnStatUpdated(string statName, MyStat stat)
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        Dictionary<string, List<MyAchievement>> dictionary21 = MyAchievements.statTrackers;
        if (dictionary21 != null)
        {
            if (!(dictionary21.ContainsKey(statName)))
            {
                return;
            }
            HashSet<MyStat> hashSet11 = MyAchievements.queuedStatNames;
            if (hashSet11 != null)
            {
                bool flag2 = hashSet11.Add(stat);
                return;
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x407430 VA: 0x180407430
        public static void Update()
        {
            if (MyAchievements.queuedStatNames.Count <= 0 || Time.time <= MyAchievements.nextStatTrackersCheck) return;
            MyAchievements.nextStatTrackersCheck = Time.time + MyAchievements.statTrackersCooldown;
            List<MyStat> queued = MyAchievements.queuedStatNames.ToList();
            MyAchievements.queuedStatNames.Clear();
            foreach (MyStat stat in queued)
            {
                var done = new List<MyAchievement>();
                foreach (MyAchievement ach in MyAchievements.statTrackers[stat.name])
                    if (stat.value >= (float)ach.targetValue) { MyAchievements.TryUnlock(ach.internalName); done.Add(ach); }
                foreach (MyAchievement ach in done) MyAchievements.statTrackers[stat.name].Remove(ach);
                if (MyAchievements.statTrackers[stat.name].Count == 0) MyAchievements.statTrackers.Remove(stat.name);
            }
        }
        // RVA: 0x405AB0 VA: 0x180405AB0
        public static bool IsAchievementDone(string achName)
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.progression == null)
            {
                obj2 = saveManager1.progression;
            }
            else
            {
                HashSet<string> hashSet11 = saveManager1.progression.achievements;
                if (hashSet11 == null)
                {
                    obj2 = saveManager1.progression;
                }
                else
                {
                    return hashSet11.Contains(achName);
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x404B50 VA: 0x180404B50
        public static bool CheckAchievementValue(string achievementName, int value)
        {
        if (DataManager.Instance == null)
        {
            DataManager dataManager1 = DataManager.Instance;
        }
        else
        {
            MyAchievement myAchievement1 = DataManager.Instance.GetAchievement(achievementName);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(myAchievement1 == null))
            {
                goto L_180404c43;
            }
            string text1 = "Achievement is null... ach: ";
            L_180404c42:
            string text2 = string.Concat(text1, achievementName);
            object obj9 = null;
            return false;
            L_180404c43:
            if (myAchievement1 != null)
            {
                int num1 = myAchievement1.targetValue;
                if (num1 == 0)
                {
                    float real1;
                    if (float.IsNaN(myAchievement1.targetValueFloat))
                    {
                        real1 = myAchievement1.targetValueFloat;
                    }
                    else if (!(myAchievement1.targetValueFloat == 0f || float.IsNaN(myAchievement1.targetValueFloat)))
                    {
                        real1 = myAchievement1.targetValueFloat;
                    }
                    else if (!(string.IsNullOrEmpty(myAchievement1.targetValueString)))
                    {
                    }
                    else
                    {
                        text1 = "Achievement isn't tracking value... ach: ";
                        goto L_180404c42;
                    }
                }
                int num2 = myAchievement1.targetValue;
                return value >= num2;
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x405210 VA: 0x180405210
        public static int GetAchievementTargetValue(string achName)
        {
        if (DataManager.Instance == null)
        {
            DataManager dataManager1 = DataManager.Instance;
        }
        else
        {
            MyAchievement myAchievement1 = DataManager.Instance.GetAchievement(achName);
            if (myAchievement1 != null)
            {
                int num1 = myAchievement1.targetValue;
                return num1;
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x4051B0 VA: 0x1804051B0
        public static float GetAchievementTargetValueFloat(string achName)
        {
        if (DataManager.Instance == null)
        {
            DataManager dataManager1 = DataManager.Instance;
        }
        else
        {
            MyAchievement myAchievement1 = DataManager.Instance.GetAchievement(achName);
            if (myAchievement1 != null)
            {
                return myAchievement1.targetValueFloat;
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x406140 VA: 0x180406140
        public static bool IsUnlocked(UnlockableBase unlockable, out string requirementsString)
        {
        int num1;
        requirementsString = "";
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (unlockable != null)
        {
            goto L_180406650;
        }
        L_180406649:
        throw new NullReferenceException();
        L_180406650:
        if (!(unlockable.isEnabled))
        {
            requirementsString = "Available in the full release";
            num1 = 0;
            return unchecked((byte)(num1)) != 0;
        }
        requirementsString = "";
        MyAchievement myAchievement1 = unlockable.GetUnlockRequirement();
        UnlockableBase unlockableBase1 = unlockable.GetUnlockableRequirement();
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myAchievement1 != null)
        {
            goto L_180406652;
        }
        int num2 = 1;
        L_180406426:
        if (unlockableBase1 != null)
        {
            goto L_180406654;
        }
        int num3 = num2;
        goto L_180406655;
        L_180406654:
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        string text1 = MyColorUtility.requirementCompletedColor;
        bool flag4 = MyAchievements.IsPurchased(unlockableBase1);
        string obj12;
        int num4;
        if (flag4)
        {
            num4 = num2;
            obj12 = text1;
        }
        else
        {
            num4 = 0;
            obj12 = MyColorUtility.requirementMissingColor;
        }
        string[] textArray1 = new string[8];
        if (textArray1 != null)
        {
            goto L_180406656;
        }
        throw new NullReferenceException();
        L_180406656:
        if (!(unchecked((uint)(textArray1.Length)) <= 0))
        {
            goto L_180406658;
        }
        L_18040664f:
        throw new IndexOutOfRangeException();
        L_180406658:
        string text2 = requirementsString;
        textArray1[0x0] = text2;
        if (unchecked((uint)(textArray1.Length)) <= 1)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x1] = "<color=";
        if (unchecked((uint)(textArray1.Length)) <= 2)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x2] = obj12;
        if (unchecked((uint)(textArray1.Length)) <= 3)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x3] = ">* Purchase ";
        if (unlockableBase1 == null)
        {
            throw new NullReferenceException();
        }
        string text3 = unlockableBase1.GetUnlockableTypeDisplayString();
        if (unchecked((uint)(textArray1.Length)) <= 4)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x4] = text3;
        if (unchecked((uint)(textArray1.Length)) <= 5)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x5] = " - ";
        string text4 = unlockableBase1.GetName();
        if (unchecked((uint)(textArray1.Length)) <= 6)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x6] = text4;
        if (unchecked((uint)(textArray1.Length)) <= 7)
        {
            throw new IndexOutOfRangeException();
        }
        textArray1[0x7] = "\n";
        string text5 = string.Concat(textArray1);
        requirementsString = text5;
        num3 = num4;
        L_180406655:
        num1 = unchecked((byte)(num3));
        return unchecked((byte)(num1)) != 0;
        L_180406652:
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        string text6 = MyColorUtility.requirementCompletedColor;
        bool flag5 = MyAchievements.IsUnlocked(myAchievement1);
        string obj19;
        int num5;
        if (flag5)
        {
            num5 = 1;
            obj19 = text6;
        }
        else
        {
            num5 = 0;
            obj19 = MyColorUtility.requirementMissingColor;
        }
        string[] textArray2 = new string[6];
        if (textArray2 == null)
        {
            throw new NullReferenceException();
        }
        if (unchecked((uint)(textArray2.Length)) <= 0)
        {
            throw new IndexOutOfRangeException();
        }
        string text7 = requirementsString;
        textArray2[0x0] = text7;
        if (unchecked((uint)(textArray2.Length)) <= 1)
        {
            throw new IndexOutOfRangeException();
        }
        textArray2[0x1] = "<color=";
        if (unchecked((uint)(textArray2.Length)) <= 2)
        {
            throw new IndexOutOfRangeException();
        }
        textArray2[0x2] = obj19;
        if (unchecked((uint)(textArray2.Length)) <= 3)
        {
            throw new IndexOutOfRangeException();
        }
        textArray2[0x3] = ">* ";
        if (myAchievement1 == null)
        {
            throw new NullReferenceException();
        }
        string text8 = myAchievement1.GetUnlockRequirement();
        if (unchecked((uint)(textArray2.Length)) <= 4)
        {
            throw new IndexOutOfRangeException();
        }
        textArray2[0x4] = text8;
        if (unchecked((uint)(textArray2.Length)) <= 5)
        {
            throw new IndexOutOfRangeException();
        }
        textArray2[0x5] = "\n";
        string text9 = string.Concat(textArray2);
        requirementsString = text9;
        num2 = num5;
        goto L_180406426;
        }
        // RVA: 0x406090 VA: 0x180406090
        public static bool IsUnlocked(MyAchievement myAchievement)
        {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myAchievement == null)
        {
            return true;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (myAchievement == null)
        {
            throw new NullReferenceException();
        }
        if (!myAchievement.isEnabled)
        {
            return true;
        }
        string obj1;
        if (1 != 0)
        {
            obj1 = myAchievement.internalName;
        }
        else
        {
            string text1 = myAchievement.internalName;
            obj1 = text1;
        }
        return MyAchievements.IsUnlocked(obj1); /* tail */
        }
        // RVA: 0x406040 VA: 0x180406040
        public static bool IsUnlockedInternalNameAch(string achName)
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        return MyAchievements.IsUnlocked(achName); /* tail */
        }
        // RVA: 0x406660 VA: 0x180406660
        public static bool IsUnlocked(string unlockName)
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.progression == null)
            {
                obj2 = saveManager1.progression;
            }
            else
            {
                HashSet<string> hashSet11 = saveManager1.progression.achievements;
                if (hashSet11 == null)
                {
                    obj2 = saveManager1.progression;
                }
                else
                {
                    return hashSet11.Contains(unlockName);
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x405F10 VA: 0x180405F10
        public static bool IsPurchased(UnlockableBase unlockable)
        {
            if (unlockable == null) return false;
            return unlockable.GetPrice() <= 0 || SaveManager.__field_Instance.progression.purchases.Contains(unlockable.GetInternalName());
        }
        // RVA: 0x405D10 VA: 0x180405D10
        public static bool IsAvailable(UnlockableBase unlockable) => IsPurchased(unlockable) && IsActivated(unlockable) && IsUnlocked(unlockable, out string requirement);
        // RVA: 0x405B90 VA: 0x180405B90
        public static bool IsActivated(UnlockableBase unlockable)
        {
            if (unlockable == null || !unlockable.isEnabled) return false;
            if (!unlockable.canAlwaysToggle && (unlockable.GetPrice() <= 0 || unlockable.GetUnlockRequirement() == null)) return true;
            return !SaveManager.__field_Instance.progression.inactivated.Contains(unlockable.GetInternalName());
        }
        // RVA: 0x404940 VA: 0x180404940
        public static bool CanToggleActivation(UnlockableBase unlockable)
        {
            if (unlockable == null || SaveManager.__field_Instance.progression.shopItems[(EShopItem)8] <= 0) return false;
            if (unlockable.canAlwaysToggle) return true;
            if (unlockable.GetPrice() <= 0 || unlockable.GetUnlockRequirement() == null) return false;
            return !(unlockable is CharacterData || unlockable is HatData);
        }
        // RVA: 0x406AA0 VA: 0x180406AA0
        public static void OnProgressionSaved()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.hasUnsavedChanges = false;
        }
        // RVA: 0x406A60 VA: 0x180406A60
        public static void OnProgressionLoaded()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.TryStartStatTracking(); return;
        }
        // RVA: 0x4068E0 VA: 0x1804068E0
        public static void OnDataLoaded()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        MyAchievements.TryStartStatTracking(); return;
        }
        // RVA: 0x406920 VA: 0x180406920
        public static void OnPause(bool paused)
        {
        float real1 = Time.time;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        float real2 = MyAchievements.nextSaveTimeReady;
        if ((real2 > real1) == true)
        {
            MyAchievements.hasUnsavedChanges = true;
            return;
        }
        if (!(paused))
        {
            return;
        }
        if (!MyAchievements.hasUnsavedChanges)
        {
            return;
        }
        float real3 = Time.time;
        MyAchievements.nextSaveTimeReady = real3 + MyAchievements.saveCooldown;
        float real4 = real3 + MyAchievements.saveCooldown;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = (SaveManager)SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            throw new NullReferenceException();
        }
        saveManager1.SaveProgression(); return;
        }
        // RVA: 0x406740 VA: 0x180406740
        public static int NumCompletedAchievements()
        {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.progression == null)
            {
                var obj2 = saveManager1.progression;
            }
            else
            {
                HashSet<string> hashSet11 = saveManager1.progression.achievements;
                if (hashSet11 != null)
                {
                    int num1 = hashSet11.Count;
                    return num1;
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x4067F0 VA: 0x1804067F0
        public static int NumTotalAchievements()
        {
        object obj3;
        if (DataManager.Instance == null)
        {
            obj3 = DataManager.Instance;
        }
        else
        {
            int num1 = 0;
            DataManager dataManager1 = DataManager.Instance;
            int num2 = 0;
            while (true)
            {
                List<MyAchievement> list11 = dataManager1.unsortedAchievements;
                if (list11 == null)
                {
                    break;
                }
                if (num1 >= global::WebPort.Raw.L(dataManager1.unsortedAchievements)._size)
                {
                    return num2;
                }
                if (DataManager.Instance == null)
                {
                    obj3 = DataManager.Instance;
                    break;
                }
                List<MyAchievement> list12 = DataManager.Instance.unsortedAchievements;
                if (list12 == null)
                {
                    break;
                }
                MyAchievement myAchievement1 = list12[num1];
                if (myAchievement1 == null)
                {
                    break;
                }
                int num3 = !myAchievement1.isEnabled ? num2 : myAchievement1.IsHiddenInMenus() ? num2 : num2 + 1;
                if (DataManager.Instance == null)
                {
                    obj3 = DataManager.Instance;
                    break;
                }
                num1 += 1;
                dataManager1 = DataManager.Instance;
                num2 = num3;
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x404770 VA: 0x180404770
        public static bool AreAllQuestsCompleted()
        {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj8;
            if (saveManager1.progression == null)
            {
                obj8 = saveManager1.progression;
            }
            else
            {
                HashSet<string> hashSet11 = saveManager1.progression.achievements;
                if (hashSet11 == null)
                {
                    obj8 = saveManager1.progression;
                }
                else
                {
                    object obj10;
                    int num1 = hashSet11.Count;
                    if (DataManager.Instance == null)
                    {
                        obj10 = DataManager.Instance;
                    }
                    else
                    {
                        int num2 = 0;
                        DataManager dataManager1 = DataManager.Instance;
                        int num3 = 0;
                        int num4 = num1;
                        while (true)
                        {
                            List<MyAchievement> list11 = dataManager1.unsortedAchievements;
                            if (list11 == null)
                            {
                                break;
                            }
                            if (num2 >= global::WebPort.Raw.L(dataManager1.unsortedAchievements)._size)
                            {
                                return num4 >= num3;
                            }
                            if (DataManager.Instance == null)
                            {
                                obj10 = DataManager.Instance;
                                break;
                            }
                            List<MyAchievement> list12 = DataManager.Instance.unsortedAchievements;
                            if (list12 == null)
                            {
                                break;
                            }
                            MyAchievement myAchievement1 = list12[num2];
                            if (myAchievement1 == null)
                            {
                                break;
                            }
                            int num5 = !myAchievement1.isEnabled ? num3 : myAchievement1.IsHiddenInMenus() ? num3 : num3 + 1;
                            if (DataManager.Instance == null)
                            {
                                obj10 = DataManager.Instance;
                                break;
                            }
                            num2 += 1;
                            dataManager1 = DataManager.Instance;
                            num3 = num5;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x406BD0 VA: 0x180406BD0
        public static void SyncToSteamAchievements() { }   // no Steam in the browser
        // RVA: 0x405270 VA: 0x180405270
        public static void GetAchievementTypeProgress(EAchievementType achievementType, out int completed, out int total, out int unclaimed)
        {
        MyAchievements.__c__DisplayClass45_0 obj7 = new MyAchievements.__c__DisplayClass45_0();
        if (obj7 != null)
        {
            obj7.achievementType = achievementType;
            if (DataManager.Instance == null)
            {
                var obj8 = DataManager.Instance;
            }
            else
            {
                List<MyAchievement> list11 = DataManager.Instance.unsortedAchievements;
                Func<MyAchievement, bool> func21 = new Func<MyAchievement, bool>(obj7._GetAchievementTypeProgress_b__0);
                IEnumerable<MyAchievement> enumerable11 = Enumerable.Where<MyAchievement>(list11, func21);
                List<MyAchievement> list12 = Enumerable.ToList(enumerable11);
                if (list12 != null)
                {
                    Func<MyAchievement, bool> func23;
                    Func<MyAchievement, bool> func26;
                    int num1 = global::WebPort.Raw.L(list12)._size;
                    total = num1;
                    RuntimeHelpers.RunClassConstructor(typeof(MyAchievements.__c).TypeHandle);
                    Func<MyAchievement, bool> func22 = MyAchievements.__c.__9__45_1;
                    if (func22 != null)
                    {
                        func23 = func22;
                    }
                    else
                    {
                        MyAchievements.__c obj15 = MyAchievements.__c.__9;
                        Func<MyAchievement, bool> func24 = new Func<MyAchievement, bool>(obj15._GetAchievementTypeProgress_b__45_1);
                        MyAchievements.__c.__9__45_1 = func24;
                        func23 = func24;
                    }
                    int num2 = Enumerable.Count<MyAchievement>(list12, func23);
                    completed = num2;
                    Func<MyAchievement, bool> func25 = MyAchievements.__c.__9__45_2;
                    if (func25 != null)
                    {
                        func26 = func25;
                    }
                    else
                    {
                        MyAchievements.__c obj19 = MyAchievements.__c.__9;
                        Func<MyAchievement, bool> func27 = new Func<MyAchievement, bool>(obj19._GetAchievementTypeProgress_b__45_2);
                        MyAchievements.__c.__9__45_2 = func27;
                        func26 = func27;
                    }
                    int num3 = Enumerable.Count<MyAchievement>(list12, func26);
                    unclaimed = num3;
                    return;
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x407A80 VA: 0x180407A80
        static MyAchievements()
        {
        MyAchievements.testUnlockEverything = false;
        Dictionary<string, List<MyAchievement>> dictionary21 = new Dictionary<string, List<MyAchievement>>();
        MyAchievements.statTrackers = dictionary21;
        MyAchievements.fakeCharacters = 0;
        MyAchievements.fakeWeapons = 0;
        MyAchievements.fakeItems = 0;
        MyAchievements.fakeMaps = 0;
        MyAchievements.fakeTomes = 0;
        MyAchievements.fakeAchievements = 0;
        HashSet<MyStat> hashSet11 = new HashSet<MyStat>();
        MyAchievements.queuedStatNames = hashSet11;
        MyAchievements.statTrackersCooldown = 1.0f;
        MyAchievements.saveCooldown = 5.0f;
        }

        [Serializable]
        public sealed partial class __c
        {
            public static MyAchievements.__c __9; // static @0x0
            public static Func<MyAchievement, bool> __9__45_1; // static @0x8
            public static Func<MyAchievement, bool> __9__45_2; // static @0x10
            // RVA: 0x418350 VA: 0x180418350
            static __c()
            {
            MyAchievements.__c obj1 = new MyAchievements.__c();
            MyAchievements.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x4181A0 VA: 0x1804181A0
            public bool _GetAchievementTypeProgress_b__45_1(MyAchievement a)
            {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            string text1 = a.internalName;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            return MyAchievements.IsUnlocked(text1); /* tail */
            }
            // RVA: 0x418200 VA: 0x180418200
            public bool _GetAchievementTypeProgress_b__45_2(MyAchievement a)
            {
            if (a != null)
            {
                string text1 = a.internalName;
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                bool flag1 = MyAchievements.IsUnlocked(text1);
                if (flag1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                    SaveManager saveManager1 = SaveManager.__field_Instance;
                    if (saveManager1 != null)
                    {
                        object obj5;
                        if (saveManager1.progression == null)
                        {
                            obj5 = saveManager1.progression;
                        }
                        else
                        {
                            HashSet<string> hashSet11 = saveManager1.progression.claimedAchievements;
                            if (hashSet11 == null)
                            {
                                obj5 = saveManager1.progression;
                            }
                            else
                            {
                                bool flag2 = hashSet11.Contains(a.internalName);
                                return !(flag2);
                            }
                        }
                    }
                }
                else
                {
                    return flag1;
                }
            }
            throw new NullReferenceException();
            }
        }

        public sealed partial class __c__DisplayClass45_0
        {
            public EAchievementType achievementType; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass45_0() : base()
            {
            }
            // RVA: 0x418310 VA: 0x180418310
            public bool _GetAchievementTypeProgress_b__0(MyAchievement a)
            {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((int)(a.achievementType)) != unchecked((int)(this.achievementType)))
            {
                return false;
            }
            if (!a.isEnabled)
            {
                return false;
            }
            return a.IsVisible(); /* tail */
            }
        }
    }
}
