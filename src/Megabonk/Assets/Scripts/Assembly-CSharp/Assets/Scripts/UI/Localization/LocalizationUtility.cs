using System.Collections;
using System.IO;
using Newtonsoft.Json;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5426

using Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.Localization
{

    public partial class LocalizationUtility
    {
        // RVA: 0x3E4CE0 VA: 0x1803E4CE0
        public static bool IsEnglish()
        {
            Locale locale1 = LocalizationSettings.SelectedLocale;
            if (locale1 == null)
            {
                throw new NullReferenceException();
            }
            return locale1.Identifier.Code == "en";
        }
        // RVA: 0x3E42C0 VA: 0x1803E42C0
        public static string GetLocalizedString(string table, string key, string defaultEnglishString, bool useEnglishDefaultIfAvailable = true)
        {
            if (useEnglishDefaultIfAvailable && LocalizationSettings.SelectedLocale.Identifier.Code == "en") return defaultEnglishString;
            return Entry(table, key)?.Value ?? defaultEnglishString;
        }
        // RVA: 0x3E4590 VA: 0x1803E4590
        public static string GetLocalizedString(string table, string key) { return Entry(table, key)?.Value ?? "Missing localization for " + table + "." + key; }
        // RVA: 0x3E43F0 VA: 0x1803E43F0
        public static string GetLocalizedString(string table, string key, Dictionary<string, string> smartStrings)
        {
            return Entry(table, key)?.GetLocalizedString(new object[] { smartStrings }) ?? "Missing localization for " + table + "." + key;
        }
        // RVA: 0x3E4060 VA: 0x1803E4060
        public static string GetLocalizedDamageSource(string source)
        {
            if (Enum.TryParse(source, out EWeapon weapon)) return DataManager.Instance.GetWeapon(weapon).GetName();
            if (Enum.TryParse(source, out EItem item)) return DataManager.Instance.GetItem(item).GetName();
            return source == "Unkown" ? "-" : LocalizationUtility.GetLocalizedString("DamageSources", source);
        }
        // RVA: 0x3E4BA0 VA: 0x1803E4BA0
        public static bool HasLocalizedString(string table, string key) { return !string.IsNullOrEmpty(Entry(table, key)?.Value); }
        // RVA: 0x3E41D0 VA: 0x1803E41D0
        public static LocalizedString GetLocalizedStringReference(string table, string key) { return new LocalizedString { TableReference = table, TableEntryReference = key }; }
        // RVA: 0x3E4A30 VA: 0x1803E4A30
        public static string GetStatName(EStat stat) { return Entry("Stats", stat.ToString() + "_NAME")?.Value ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatName"; }
        // RVA: 0x3E4790 VA: 0x1803E4790
        public static string GetStatDesc(EStat stat) { return Entry("Stats", stat.ToString() + "_DESC")?.Value ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatDesc"; }
        // RVA: 0x3E3A20 VA: 0x1803E3A20
        public static string GetCharacterName(ECharacter character)
        {
            if (DataManager.Instance == null)
            {
                DataManager dataManager1 = DataManager.Instance;
            }
            else
            {
                CharacterData characterData1 = DataManager.Instance.GetCharacterData(character);
                if (characterData1 != null)
                {
                    string text1 = characterData1.GetName();
                    return text1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E3A90 VA: 0x1803E3A90
        public static string GetEnemyName(EEnemy enemy)
        {
            Type type1 = typeof(EEnemy);
            string text1 = (enemy).ToString();
            string text2 = LocalizationUtility.GetLocalizedString("Enemies", text1);
            return text2;
        }
        // RVA: 0x3E4720 VA: 0x1803E4720
        public static string GetRarity(ERarity rarity)
        {
            Type type1 = typeof(ERarity);
            string text1 = (rarity).ToString();
            string text2 = LocalizationUtility.GetLocalizedString("Rarities", text1);
            return text2;
        }
        // RVA: 0x3E46B0 VA: 0x1803E46B0
        public static string GetRarity(EItemRarity rarity)
        {
            Type type1 = typeof(EItemRarity);
            string text1 = (rarity).ToString();
            string text2 = LocalizationUtility.GetLocalizedString("Rarities", text1);
            return text2;
        }
        // RVA: 0x3E3990 VA: 0x1803E3990
        public static string GetAchievementType(EAchievementType achievementType)
        {
            Type type1 = typeof(EAchievementType);
            string text1 = (achievementType).ToString();
            LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("QuestsUi", text1);
            if (localizedString1 == null)
            {
                throw new NullReferenceException();
            }
            string text2 = localizedString1.GetLocalizedString();
            return text2;
        }
        // RVA: 0x3E4040 VA: 0x1803E4040
        public static string GetLanguageName(Locale locale)
        {
            if (locale == null)
            {
                throw new NullReferenceException();
            }
            return LocalizationUtility.GetLanguageName(locale.Identifier.Code); /* tail */
        }
        // RVA: 0x3E3B00 VA: 0x1803E3B00
        public static string GetLanguageName(string code)
        {
            uint num1 = _PrivateImplementationDetails_.ComputeStringHash(code);
            if (unchecked((uint)(unchecked((int)(num1)))) <= 1177122803)
            {
                if (unchecked((uint)(unchecked((int)(num1)))) <= 1095059089)
                {
                    if (unchecked((uint)(unchecked((int)(num1)))) <= 89862570)
                    {
                        if (unchecked((int)(num1)) != 5974475)
                        {
                            if (unchecked((int)(num1)) != 89862570)
                            {
                                return string.Empty;
                            }
                            if (code != "zh-Hans")
                            {
                                return string.Empty;
                            }
                            return "中文 (简体)";
                        }
                        if (code != "zh-Hant")
                        {
                            return string.Empty;
                        }
                        return "中文 (繁體)";
                    }
                    if (unchecked((int)(num1)) != 1092248970)
                    {
                        if (unchecked((int)(num1)) != 1095059089)
                        {
                            return string.Empty;
                        }
                        if (code != "th")
                        {
                            return string.Empty;
                        }
                        return "ไทย";
                    }
                    if (code != "en")
                    {
                        return string.Empty;
                    }
                    return "English";
                }
                if (unchecked((uint)(unchecked((int)(num1)))) <= 1162757945)
                {
                    if (unchecked((int)(num1)) != 1111292255)
                    {
                        if (unchecked((int)(num1)) != 1162757945)
                        {
                            return string.Empty;
                        }
                        if (code != "pl")
                        {
                            return string.Empty;
                        }
                        return "Polski";
                    }
                    if (code != "ko")
                    {
                        return string.Empty;
                    }
                    return "한국어";
                }
                if (unchecked((int)(num1)) != 1176137065)
                {
                    if (unchecked((int)(num1)) != 1177122803)
                    {
                        return string.Empty;
                    }
                    if (code != "cs")
                    {
                        return string.Empty;
                    }
                    return "Čeština";
                }
                if (code != "es")
                {
                    return string.Empty;
                }
                return "Español";
            }
            if (unchecked((uint)(unchecked((int)(num1)))) <= 1461901041)
            {
                if (unchecked((uint)(unchecked((int)(num1)))) <= 1195724803)
                {
                    if (unchecked((int)(num1)) != 1194886160)
                    {
                        if (unchecked((int)(num1)) != 1195724803)
                        {
                            return string.Empty;
                        }
                        if (code != "tr")
                        {
                            return string.Empty;
                        }
                        return "Türkçe";
                    }
                    if (code != "it")
                    {
                        return string.Empty;
                    }
                    return "Italiano";
                }
                if (unchecked((int)(num1)) != 1213488160)
                {
                    if (unchecked((int)(num1)) != 1461901041)
                    {
                        return string.Empty;
                    }
                    if (code != "fr")
                    {
                        return string.Empty;
                    }
                    return "Français";
                }
                if (code != "ru")
                {
                    return string.Empty;
                }
                return "Русский";
            }
            if (unchecked((uint)(unchecked((int)(num1)))) <= 1565420801)
            {
                if (unchecked((int)(num1)) != 1545391778)
                {
                    if (unchecked((int)(num1)) != 1565420801)
                    {
                        return string.Empty;
                    }
                    if (code != "pt")
                    {
                        return string.Empty;
                    }
                    return "Português";
                }
                if (code != "de")
                {
                    return string.Empty;
                }
                return "Deutsch";
            }
            if (unchecked((int)(num1)) != 1581462945)
            {
                if (unchecked((int)(num1)) != 1816099348)
                {
                    if (unchecked((int)(num1)) != -858346170)
                    {
                        return string.Empty;
                    }
                    if (code != "es-419")
                    {
                        return string.Empty;
                    }
                    return "Español (Latinoamérica)";
                }
                if (code != "ja")
                {
                    return string.Empty;
                }
                return "日本語";
            }
            if (code != "uk")
            {
                return string.Empty;
            }
            return "Українська";
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public LocalizationUtility() : base()
        {
        }
    }
}
