// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5506

using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{

    public abstract partial class UnlockableBase : ScriptableObject, IComparable<UnlockableBase>
    {
        public bool isEnabled = true; // 0x18
        public bool showInUnlocks = true; // 0x19
        public bool canAlwaysToggle; // 0x1a
        public string author; // 0x20
        public int price; // 0x28
        public int sortingPriority; // 0x2c
        public LocalizedString localizedName; // 0x30
        public LocalizedString localizedDescription; // 0x38
        public List<LocalizationKey> serializedLocalizationKeys; // 0x40
        public List<LocalizationKey> serializedLocalizationKeysName; // 0x48
        // RVA: 0x418990 VA: 0x180418990 Slot: 5
        public virtual string GetName()
        {
            unsafe
            {
                if (this.localizedName != null)
                {
                    goto L_180418acf;
                }
                LocalizedString localizedString1 = this.localizedName;
                L_180418ace:
                throw new NullReferenceException();
                L_180418acf:
                if (this.localizedName.IsEmpty)
                {
                    return "";
                }
                Dictionary<string, string> dictionary21 = this.GetKeysName();
                if (dictionary21 != null)
                {
                    int num1 = dictionary21.Count;
                    if (!(num1 <= 0))
                    {
                        LocalizedString localizedString2 = this.localizedName;
                        object[] objectArray1 = new object[1];
                        Dictionary<string, string> dictionary22 = this.GetKeysName();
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
                if (this.localizedName == null)
                {
                    throw new NullReferenceException();
                }
                return this.localizedName.GetLocalizedString(); /* tail */
            }
        }
        // RVA: 0x4184F0 VA: 0x1804184F0 Slot: 6
        public virtual string GetDescription()
        {
            unsafe
            {
                LocalizedString localizedString1 = this.localizedDescription;
                if (localizedString1 != null)
                {
                    goto L_18041862f;
                }
                L_18041862e:
                throw new NullReferenceException();
                L_18041862f:
                if (localizedString1.IsEmpty)
                {
                    return "";
                }
                Dictionary<string, string> dictionary21 = this.GetKeysDesc();
                if (dictionary21 != null)
                {
                    int num1 = dictionary21.Count;
                    if (!(num1 <= 0))
                    {
                        LocalizedString localizedString2 = this.localizedDescription;
                        object[] objectArray1 = new object[1];
                        Dictionary<string, string> dictionary22 = this.GetKeysDesc();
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
        // RVA: 0x418650 VA: 0x180418650
        public Dictionary<string, string> GetKeysDesc()
        {
            unsafe
            {
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                List<LocalizationKey> list11 = this.serializedLocalizationKeys;
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                List<LocalizationKey>.Enumerator list12 = list11.GetEnumerator();
                List<LocalizationKey>.Enumerator list13 = list12;
                ;
                long num1 = 0;
                object obj11 = null;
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
                        string text1 = (list13.Current.localizedValue).GetLocalizedString();
                        if (dictionary21 == null)
                        {
                            throw new NullReferenceException();
                        }
                        dictionary21.Add(list13.Current.key, text1);
                        var obj13 = list13.Current.key;
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                }
                list13.Dispose();
                return dictionary21;
                L_1804187d0:
                throw new NullReferenceException();
                L_1804187d6:
                throw new NullReferenceException();
                L_1804187db:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4187F0 VA: 0x1804187F0
        public Dictionary<string, string> GetKeysName()
        {
            unsafe
            {
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                List<LocalizationKey> list11 = this.serializedLocalizationKeysName;
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                List<LocalizationKey>.Enumerator list12 = list11.GetEnumerator();
                List<LocalizationKey>.Enumerator list13 = list12;
                ;
                long num1 = 0;
                object obj11 = null;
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
                        string text1 = (list13.Current.localizedValue).GetLocalizedString();
                        if (dictionary21 == null)
                        {
                            throw new NullReferenceException();
                        }
                        dictionary21.Add(list13.Current.key, text1);
                        var obj13 = list13.Current.key;
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                }
                list13.Dispose();
                return dictionary21;
                L_180418970:
                throw new NullReferenceException();
                L_180418976:
                throw new NullReferenceException();
                L_18041897b:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x418AF0 VA: 0x180418AF0 Slot: 7
        public virtual int GetPrice()
        {
            return Mathf.RoundToInt((float)(this.price) * 1.75f); /* tail */
        }
        public abstract Texture GetIcon();
        public abstract MyAchievement GetUnlockRequirement();
        public abstract UnlockableBase GetUnlockableRequirement();
        public abstract string GetUnlockableTypeDisplayString();
        public abstract string GetInternalName();
        // RVA: 0x4183C0 VA: 0x1804183C0
        public bool CanBuy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.progression == null)
                {
                    ProgressionSaveFile progressionSaveFile1 = saveManager1.progression;
                }
                else
                {
                    int num1 = saveManager1.progression.silver;
                    int num2 = this.GetPrice();
                    return num1 >= num2;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x418480 VA: 0x180418480 Slot: 13
        public virtual int CompareTo(UnlockableBase other)
        {
            int num1 = this.GetPrice();
            int num2 = num1;
            if (other == null)
            {
                throw new NullReferenceException();
            }
            int num3 = other.GetPrice();
            int num4 = num2.CompareTo(num3);
            int num5;
            if (num4 != 0)
            {
                num5 = num4;
            }
            else
            {
                int num6 = other.sortingPriority;
                int num7 = this.sortingPriority.CompareTo(num6);
                num5 = num7;
            }
            return num5;
        }
        // RVA: 0x418B10 VA: 0x180418B10
        public UnlockableBase() : base()
        {
        }
    }
}
