using Assets.Scripts.Saves___Serialization.Progression.Stats;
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
            if (this.localizedName.IsEmpty) return "";
            Dictionary<string, string> keys = this.GetKeysName();
            if (keys != null && keys.Count > 0) return this.localizedName.GetLocalizedString(this.GetKeysName());
            return this.localizedName.GetLocalizedString();
        }
        // RVA: 0x4184F0 VA: 0x1804184F0 Slot: 6
        public virtual string GetDescription()
        {
            if (this.localizedDescription.IsEmpty) return "";
            Dictionary<string, string> keys = this.GetKeysDesc();
            if (keys != null && keys.Count > 0) return this.localizedDescription.GetLocalizedString(this.GetKeysDesc());
            return this.localizedDescription.GetLocalizedString();
        }
        // RVA: 0x418650 VA: 0x180418650
        public Dictionary<string, string> GetKeysDesc()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            foreach (global::Assets.Scripts.Saves___Serialization.Progression.LocalizationKey localizationKey in this.serializedLocalizationKeys)
                keys.Add(localizationKey.key, localizationKey.localizedValue.GetLocalizedString());
            return keys;
        }
        // RVA: 0x4187F0 VA: 0x1804187F0
        public Dictionary<string, string> GetKeysName()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            foreach (global::Assets.Scripts.Saves___Serialization.Progression.LocalizationKey localizationKey in this.serializedLocalizationKeysName)
                keys.Add(localizationKey.key, localizationKey.localizedValue.GetLocalizedString());
            return keys;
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
            SaveManager saveManager = SaveManager.__field_Instance;
            if (saveManager == null || saveManager.progression == null) throw new NullReferenceException();
            return saveManager.progression.silver >= this.GetPrice();
        }
        // RVA: 0x418480 VA: 0x180418480 Slot: 13
        public virtual int CompareTo(UnlockableBase other)
        {
            int comparison = this.GetPrice().CompareTo(other.GetPrice());
            if (comparison != 0) return comparison;
            return this.sortingPriority.CompareTo(other.sortingPriority);
        }
        // RVA: 0x418B10 VA: 0x180418B10
        public UnlockableBase() : base()
        {
        }
    }
}
