using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5505

using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{

    public partial class MyAchievement : ScriptableObject, IComparable<MyAchievement>
    {
        public LocalizedString localizedName; // 0x18
        public LocalizedString localizedDescription; // 0x20
        public bool isEnabled; // 0x28
        public bool isHidden; // 0x29
        public string internalName; // 0x30
        public string statName; // 0x38
        public int targetValue; // 0x40
        public float targetValueFloat; // 0x44
        public string targetValueString; // 0x48
        public Texture icon; // 0x50
        public int sortingOrder; // 0x58
        public EAchievementDifficulty difficulty; // 0x5c
        public EAchievementType achievementType; // 0x60
        public List<LocalizationKey> serializedLocalizationKeys; // 0x68
        public int achIteration; // 0x70
        public bool useIterations; // 0x74
        [global::System.NonSerialized] public UnlockableBase __field_unlockable; // 0x78
        public UnlockableBase unlockable
        {
            // RVA: 0x38B470 VA: 0x18038B470
            get
            {
                return this.__field_unlockable;
            }
            // RVA: 0x404760 VA: 0x180404760
            set
            {
                this.__field_unlockable = value;
            }
        }
        // RVA: 0x403FF0 VA: 0x180403FF0
        public string GetUnlockDescription()
        {
            unsafe
            {
                LocalizedString localizedString1 = this.localizedDescription;
                if (localizedString1 != null)
                {
                    goto L_18040412f;
                }
                L_18040412e:
                throw new NullReferenceException();
                L_18040412f:
                if (localizedString1.IsEmpty)
                {
                    return "";
                }
                Dictionary<string, string> dictionary21 = this.GetKeys();
                if (dictionary21 != null)
                {
                    int num1 = dictionary21.Count;
                    if (!(num1 <= 0))
                    {
                        LocalizedString localizedString2 = this.localizedDescription;
                        object[] objectArray1 = new object[1];
                        Dictionary<string, string> dictionary22 = this.GetKeys();
                        if (objectArray1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (dictionary22 != null)
                        {
                            var obj10 = dictionary22;
                            if (obj10 == null)
                            {
                                throw new System.ArrayTypeMismatchException();
                            }
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary22;
                        if (localizedString2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        return localizedString2.GetLocalizedString(objectArray1); /* tail */
                    }
                }
                LocalizedString localizedString3 = this.localizedDescription;
                if (localizedString3 == null)
                {
                    throw new NullReferenceException();
                }
                return localizedString3.GetLocalizedString(); /* tail */
            }
        }
        // RVA: 0x403A20 VA: 0x180403A20 Slot: 5
        public virtual string GetDisplayName()
        {
            if (this.localizedName == null)
            {
                UnlockableBase unlockableBase1 = this.__field_unlockable;
                if (unlockableBase1 != null)
                {
                    string text1 = unlockableBase1.GetName();
                    return text1;
                }
            }
            else
            {
                bool flag1 = this.localizedName.IsEmpty;
                if (flag1)
                {
                    UnlockableBase unlockableBase2 = this.__field_unlockable;
                    if (unlockableBase2 != null)
                    {
                        string text2 = unlockableBase2.GetName();
                        return text2;
                    }
                }
                else
                {
                    if (this.useIterations != flag1)
                    {
                        if (this.localizedName == null)
                        {
                            throw new NullReferenceException();
                        }
                        string text3 = this.localizedName.GetLocalizedString();
                        int num1 = this.achIteration;
                        int num2 = num1 + 1;
                        object obj8 = (object)(num2);
                        string text4 = string.Format(" {0}", obj8);
                        string text5 = string.Concat(text3, text4);
                        return text5;
                    }
                    if (this.localizedName == null)
                    {
                        var obj11 = this.localizedName;
                    }
                    else
                    {
                        return this.localizedName.GetLocalizedString(); /* tail */
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x403BA0 VA: 0x180403BA0
        public Dictionary<string, string> GetKeys()
        {
            unsafe
            {
                float real1;
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                int num1 = this.targetValue;
                if (num1 == 0)
                {
                    goto L_180403de7;
                }
                L_180403c75:
                if (!(float.IsNaN(this.targetValueFloat)))
                {
                    goto L_180403de9;
                }
                L_180403cb4:
                string text1 = this.targetValueFloat.ToString();
                string text2 = text1;
                L_180403cbf:
                if (dictionary21 == null)
                {
                    goto L_180403deb;
                }
                string text3 = text2;
                L_180403ccb:
                dictionary21.Add("value", text3);
                L_180403ce1:
                List<LocalizationKey> list11 = this.serializedLocalizationKeys;
                if (list11 != null)
                {
                    List<LocalizationKey>.Enumerator list12 = list11.GetEnumerator();
                    List<LocalizationKey>.Enumerator list13 = list12;
                    ;
                    long num2 = 0;
                    object obj16 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(list13.MoveNext()))
                            {
                                break;
                            }
                            if (list13.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (list13.Current.localizedValue == null)
                            {
                                throw new NullReferenceException();
                            }
                            string text4 = (list13.Current.localizedValue).GetLocalizedString();
                            if (dictionary21 == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary21.Add(list13.Current.key, text4);
                            var obj18 = list13.Current.key;
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    list13.Dispose();
                    return dictionary21;
                }
                L_180403deb:
                throw new NullReferenceException();
                L_180403de9:
                if (!(this.targetValueFloat == 0f || float.IsNaN(this.targetValueFloat)))
                {
                    goto L_180403cb4;
                }
                if (string.IsNullOrEmpty(this.targetValueString))
                {
                    string text5 = this.targetValue.ToString("N0");
                    text2 = text5;
                    goto L_180403cbf;
                }
                else if (dictionary21 == null)
                {
                }
                else
                {
                    text3 = this.targetValueString;
                    goto L_180403ccb;
                }
                L_180403dea:
                throw new NullReferenceException();
                L_180403de7:
                if (float.IsNaN(this.targetValueFloat))
                {
                    real1 = this.targetValueFloat;
                    goto L_180403c75;
                }
                if (!(this.targetValueFloat == 0f || float.IsNaN(this.targetValueFloat)))
                {
                    real1 = this.targetValueFloat;
                    goto L_180403c75;
                }
                if (string.IsNullOrEmpty(this.targetValueString))
                {
                    goto L_180403ce1;
                }
                goto L_180403c75;
                L_180403ddb:
                throw new NullReferenceException();
                L_180403de1:
                throw new NullReferenceException();
                L_180403de6:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x403B10 VA: 0x180403B10
        public Texture GetIcon()
        {
            UnlockableBase unlockableBase1 = this.__field_unlockable;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (unlockableBase1 != null)
            {
                UnlockableBase unlockableBase2 = this.__field_unlockable;
                if (unlockableBase2 == null)
                {
                    throw new NullReferenceException();
                }
                Texture texture1 = unlockableBase2.GetIcon();
                return texture1;
            }
            return this.icon;
        }
        // RVA: 0x404430 VA: 0x180404430
        public bool IsUsingTargetValue()
        {
            float real1;
            int num1 = this.targetValue;
            if (num1 != 0)
            {
                return true;
            }
            if (float.IsNaN(this.targetValueFloat))
            {
                real1 = this.targetValueFloat;
                return true;
            }
            if (!(this.targetValueFloat == 0f || float.IsNaN(this.targetValueFloat)))
            {
                real1 = this.targetValueFloat;
                return true;
            }
            bool flag1 = string.IsNullOrEmpty(this.targetValueString);
            return !(flag1);
        }
        // RVA: 0x4043C0 VA: 0x1804043C0
        public bool IsTrackingStat()
        {
            bool flag1 = string.IsNullOrEmpty(this.statName);
            return !(flag1);
        }
        // RVA: 0x403FF0 VA: 0x180403FF0 Slot: 6
        public virtual string GetUnlockRequirement()
        {
            unsafe
            {
                LocalizedString localizedString1 = this.localizedDescription;
                if (localizedString1 != null)
                {
                    goto L_18040412f;
                }
                L_18040412e:
                throw new NullReferenceException();
                L_18040412f:
                if (localizedString1.IsEmpty)
                {
                    return "";
                }
                Dictionary<string, string> dictionary21 = this.GetKeys();
                if (dictionary21 != null)
                {
                    int num1 = dictionary21.Count;
                    if (!(num1 <= 0))
                    {
                        LocalizedString localizedString2 = this.localizedDescription;
                        object[] objectArray1 = new object[1];
                        Dictionary<string, string> dictionary22 = this.GetKeys();
                        if (objectArray1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (dictionary22 != null)
                        {
                            var obj10 = dictionary22;
                            if (obj10 == null)
                            {
                                throw new System.ArrayTypeMismatchException();
                            }
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary22;
                        if (localizedString2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        return localizedString2.GetLocalizedString(objectArray1); /* tail */
                    }
                }
                LocalizedString localizedString3 = this.localizedDescription;
                if (localizedString3 == null)
                {
                    throw new NullReferenceException();
                }
                return localizedString3.GetLocalizedString(); /* tail */
            }
        }
        // RVA: 0x404150 VA: 0x180404150
        public string GetUnlockedString()
        {
            UnlockableBase unlockableBase1 = this.__field_unlockable;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (unlockableBase1 != null)
            {
                UnlockableBase unlockableBase2 = this.__field_unlockable;
                if (unlockableBase2 != null)
                {
                    string text1 = unlockableBase2.GetUnlockableTypeDisplayString();
                    UnlockableBase unlockableBase3 = this.__field_unlockable;
                    if (unlockableBase3 != null)
                    {
                        string text2 = unlockableBase3.GetName();
                        string text3 = string.Concat("<sprite name=unlock> ", text1, " - ", text2);
                        return text3;
                    }
                }
                throw new NullReferenceException();
            }
            return "";
        }
        // RVA: 0x403EF0 VA: 0x180403EF0
        public string GetRewardString()
        {
            int num1;
            if (unchecked((int)(this.difficulty)) == 0)
            {
                var obj1 = this.difficulty;
                num1 = 1;
            }
            else
            {
                int num2 = unchecked((int)(this.difficulty)) - 1;
                num1 = num2 == 0 ? 2 : num2 - 1 == 0 ? 4 : num2 - 1 != 1 ? 1 : 8;
            }
            object obj2 = (object)(num1);
            LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Other", "SILVER");
            if (localizedString1 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = localizedString1.GetLocalizedString();
            string text2 = string.Format("<size=110%><sprite name=silver></size> {0} {1}", obj2, text1);
            return text2;
        }
        // RVA: 0x404760 VA: 0x180404760
        public void SetUnlockable(UnlockableBase unlockable)
        {
            this.__field_unlockable = unlockable;
        }
        // RVA: 0x404310 VA: 0x180404310
        public bool IsCompleted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            return MyAchievements.IsUnlocked(this); /* tail */
        }
        // RVA: 0x404250 VA: 0x180404250
        public bool IsClaimed()
        {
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
                    HashSet<string> hashSet11 = saveManager1.progression.claimedAchievements;
                    if (hashSet11 == null)
                    {
                        obj2 = saveManager1.progression;
                    }
                    else
                    {
                        return hashSet11.Contains(this.internalName);
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x403E00 VA: 0x180403E00
        public float GetProgress()
        {
            if (!(string.IsNullOrEmpty(this.statName)))
            {
                string text1 = this.statName;
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                float real1 = MyStats.GetStat(text1);
                float real2 = (float)(this.targetValue);
                float real3 = real1 / real2;
                if ((0f > real3) == true)
                {
                    float real4 = 0f;
                    return real4;
                }
                if (((real3) > (1.0f)) == false)
                {
                    return real3;
                }
                return 1.0f;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsUnlocked(this)))
            {
                return 0f;
            }
            return 1.0f;
        }
        // RVA: 0x403970 VA: 0x180403970
        public int GetCurrentValue()
        {
            if (!(string.IsNullOrEmpty(this.statName)))
            {
                string text1 = this.statName;
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                float real1 = MyStats.GetStat(text1);
                return Mathf.RoundToInt(real1); /* tail */
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(this);
            return (flag2 ? 1 : 0);
        }
        // RVA: 0x404360 VA: 0x180404360
        public bool IsHiddenInMenus()
        {
            if (this.isHidden)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                bool flag2 = MyAchievements.IsUnlocked(this);
                return !(flag2);
            }
            return false;
        }
        // RVA: 0x404730 VA: 0x180404730
        public void OnValidate()
        {
            string text1 = this.name;
            this.internalName = text1;
        }
        // RVA: 0x404470 VA: 0x180404470
        public bool IsVisible()
        {
            if (!this.isEnabled) return false;
            if (this.isHidden && !MyAchievements.IsUnlocked(this)) return false;
            string req;
            if (this.achievementType == EAchievementType.Skins && this.__field_unlockable is SkinData skin
                && !MyAchievements.IsUnlocked(DataManager.Instance.GetCharacterData(skin.character), out req)) return false;
            if (this.achievementType == EAchievementType.Challenges && this is ChallengeData ch)
            {
                if (!MyAchievements.IsUnlocked(DataManager.Instance.GetMap(ch.map), out req)) return false;
                if (!SaveManager.__field_Instance.progression.menuMeta.GetMapProgress(ch.map).completedTiers.Contains(ch.tier)) return false;
            }
            return true;
        }
        // RVA: 0x4043E0 VA: 0x1804043E0
        public bool IsUnlocked()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            return MyAchievements.IsUnlocked(this); /* tail */
        }
        // RVA: 0x403FC0 VA: 0x180403FC0
        public int GetSilverReward()
        {
            if (unchecked((int)(this.difficulty)) == 0)
            {
                var obj1 = this.difficulty;
                return 1;
            }
            int num1 = unchecked((int)(this.difficulty)) - 1;
            if (num1 == 0)
            {
                return 2;
            }
            if (num1 == 1)
            {
                return 4;
            }
            if (num1 != 2)
            {
                return 1;
            }
            return 8;
        }
        // RVA: 0x4037C0 VA: 0x1804037C0 Slot: 7
        public virtual int CompareTo(MyAchievement other)
        {
            int num1 = 0;
            if (this == other)
            {
                return 0;
            }
            if (other == null)
            {
                return 1;
            }
            int num2 = this.sortingOrder;
            if (other.sortingOrder == num2)
            {
                int num6;
                int num8;
                UnlockableBase unlockableBase1 = this.__field_unlockable;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (unlockableBase1 != null)
                {
                    UnlockableBase unlockableBase2 = other.__field_unlockable;
                    if (unlockableBase2 != null)
                    {
                        UnlockableBase unlockableBase3 = this.__field_unlockable;
                        if (unlockableBase3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num3 = unlockableBase3.CompareTo(other.__field_unlockable);
                        if (num3 != 0)
                        {
                            return num3;
                        }
                    }
                }
                int num5 = string.Compare(this.internalName, other.internalName, StringComparison.Ordinal);
                if (num5 != 0)
                {
                    return num5;
                }
                if (unchecked((int)(this.difficulty)) == 0)
                {
                    var obj8 = this.difficulty;
                    num6 = 1;
                }
                else
                {
                    int num7 = unchecked((int)(this.difficulty)) - 1;
                    num6 = num7 == 0 ? 2 : num7 - 1 == 0 ? 4 : num7 - 1 != 1 ? 1 : 8;
                }
                num1 = num6;
                if (unchecked((int)(other.difficulty)) == 0)
                {
                    num8 = 1;
                    var obj9 = other.difficulty;
                }
                else
                {
                    int num9 = unchecked((int)(other.difficulty)) - 1;
                    num8 = num9 == 0 ? 2 : num9 - 1 == 0 ? 4 : num9 - 1 != 1 ? 1 : 8;
                }
                int num10 = num1.CompareTo(num8);
                if (num10 != 0)
                {
                    return num10;
                }
            }
            int num11 = other.sortingOrder;
            int num12 = this.sortingOrder.CompareTo(num11);
            return num12;
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public MyAchievement() : base()
        {
        }
    }
}
