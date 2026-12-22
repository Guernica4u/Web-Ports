using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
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
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using System.IO;
using Newtonsoft.Json;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5071

using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class LanguageStartup : MonoBehaviour
{
    // RVA: 0x5696D0 VA: 0x1805696D0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
        if (!SaveManager.loaded)
        {
            return;
        }
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj11;
            if (saveManager1.config == null)
            {
                obj11 = saveManager1.config;
            }
            else if (saveManager1.config.hasSelectedLanguage)
            {
                LanguageStartup.CheckSteamLanguage(); return;
            }
            else
            {
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 != null)
                {
                    if (saveManager2.config == null)
                    {
                        obj11 = saveManager2.config;
                    }
                    else
                    {
                        saveManager2.config.hasSelectedLanguage = true;
                        LanguageStartup._SetLanguageCoroutine_d__3 obj13 = (global::LanguageStartup._SetLanguageCoroutine_d__3)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LanguageStartup._SetLanguageCoroutine_d__3));
                        obj13.__1__state = 0;
                        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj13)));
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56A390 VA: 0x18056A390
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
    }
    // RVA: 0x56A4D0 VA: 0x18056A4D0
    public void OnSavesLoaded()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.config == null)
            {
                obj2 = saveManager1.config;
            }
            else if (saveManager1.config.hasSelectedLanguage)
            {
                LanguageStartup.CheckSteamLanguage(); return;
            }
            else
            {
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 != null)
                {
                    if (saveManager2.config == null)
                    {
                        obj2 = saveManager2.config;
                    }
                    else
                    {
                        saveManager2.config.hasSelectedLanguage = true;
                        LanguageStartup._SetLanguageCoroutine_d__3 obj6 = (global::LanguageStartup._SetLanguageCoroutine_d__3)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LanguageStartup._SetLanguageCoroutine_d__3));
                        obj6.__1__state = 0;
                        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj6)); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56A640 VA: 0x18056A640
    public IEnumerator SetLanguageCoroutine()
    {
        yield return LocalizationSettings.InitializationOperation;
        SetSystemLanguage();
    }
    // RVA: 0x569990 VA: 0x180569990
    public static void CheckSteamLanguage()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        if (SteamManager.initialized)
        {
            string text1 = SteamApps.GetCurrentGameLanguage();
            if (text1 != null)
            {
                string text2 = text1.ToLowerInvariant();
                string text3 = LanguageStartup.MapSteamLangToLocale(text2);
                if (string.IsNullOrEmpty(text3))
                {
                    string text4 = SteamApps.GetCurrentGameLanguage();
                    string text5 = string.Concat("ERROR. Steam Language ", text4, " has no mapping");
                    object obj8 = null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj10;
                    if (saveManager1.config == null)
                    {
                        obj10 = saveManager1.config;
                    }
                    else
                    {
                        ConfigSettingsExtra configSettingsExtra1 = saveManager1.config.otherSettings;
                        if (configSettingsExtra1 == null)
                        {
                            obj10 = saveManager1.config;
                        }
                        else
                        {
                            if ((configSettingsExtra1.lastSteamLanguage) == (text3))
                            {
                                return;
                            }
                            LanguageStartup.SetLocale(text3);
                            SaveManager saveManager2 = SaveManager.__field_Instance;
                            if (saveManager2 != null)
                            {
                                if (saveManager2.config == null)
                                {
                                    var obj13 = saveManager2.config;
                                }
                                else
                                {
                                    ConfigSettingsExtra configSettingsExtra2 = saveManager2.config.otherSettings;
                                    if (configSettingsExtra2 != null)
                                    {
                                        configSettingsExtra2.lastSteamLanguage = text3;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        {} return;
    }
    // RVA: 0x56A9F0 VA: 0x18056A9F0
    public static void SetSystemLanguage()
    {
        string text1;
        string text7;
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        if (false)
        {

        }
        if (!SteamManager.initialized)
        {
            text1 = null;
        }
        else
        {
            string text2 = SteamApps.GetCurrentGameLanguage();
            if (text2 == null)
            {
                throw new NullReferenceException();
            }
            string text3 = text2.ToLowerInvariant();
            string text4 = LanguageStartup.MapSteamLangToLocale(text3);
            if (string.IsNullOrEmpty(text4))
            {
                string text5 = SteamApps.GetCurrentGameLanguage();
                string text6 = string.Concat("ERROR. Steam Language ", text5, " has no mapping");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogError(text6);
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.config == null)
            {
                throw new NullReferenceException();
            }
            ConfigSettingsExtra configSettingsExtra1 = saveManager1.config.otherSettings;
            if (configSettingsExtra1 == null)
            {
                throw new NullReferenceException();
            }
            configSettingsExtra1.lastSteamLanguage = text4;
            text1 = text4;
        }
        if (!(string.IsNullOrEmpty(text1)))
        {
            text7 = text1;
        }
        else
        {
            string text8;
            RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
            SystemLanguage systemLanguage1 = Application.systemLanguage;
            if (unchecked((int)(systemLanguage1)) <= 10)
            {
                text8 = systemLanguage1 == SystemLanguage.Czech ? "cs" : "en";
            }
            else if (systemLanguage1 == SystemLanguage.French)
            {
                text8 = "fr";
            }
            else if (systemLanguage1 == SystemLanguage.German)
            {
                text8 = "de";
            }
            else if (unchecked((uint)((systemLanguage1 - 0x15))) > 20)
            {
                text8 = "en";
            }
            else
            {
                long num1 = unchecked((long)(int)((systemLanguage1 - 0x15)));
                switch (num1)
                {
                    case 0:
                    {
                        text8 = "it";
                        break;
                    }
                    case 1:
                    {
                        text8 = "ja";
                        break;
                    }
                    case 2:
                    {
                        text8 = "ko";
                        break;
                    }
                    case 3:
                    case 4:
                    case 5:
                    case 8:
                    case 10:
                    case 11:
                    case 12:
                    case 14:
                    case 18:
                    {
                        text8 = "en";
                        break;
                    }
                    case 6:
                    {
                        text8 = "pl";
                        break;
                    }
                    case 7:
                    {
                        text8 = "pt";
                        break;
                    }
                    case 9:
                    {
                        text8 = "ru";
                        break;
                    }
                    case 13:
                    {
                        text8 = "es";
                        break;
                    }
                    case 15:
                    {
                        text8 = "th";
                        break;
                    }
                    case 16:
                    {
                        text8 = "tr";
                        break;
                    }
                    case 17:
                    {
                        text8 = "uk";
                        break;
                    }
                    case 19:
                    {
                        text8 = "zh-Hans";
                        break;
                    }
                    case 20:
                    default:
                    {
                        text8 = "zh-Hant";
                        break;
                    }
                }
            }
            if (!(string.IsNullOrEmpty(text8)))
            {
                text7 = text8;
            }
            else
            {
                string text9 = SteamApps.GetCurrentGameLanguage();
                string text10 = string.Concat("ERROR. OS Language ", text9, " has no mapping");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogError(text10);
                text7 = text8;
            }
        }
        if (!(string.IsNullOrEmpty(text7)))
        {
            LanguageStartup.SetLocale(text7);
        }
    }
    // RVA: 0x56A690 VA: 0x18056A690
    public static void SetLocale(string loc)
    {
        Locale locale = LocalizationSettings.AvailableLocales.GetLocale(loc);
        if (locale == null) { Debug.LogError("Locale not found for code '" + loc + "'"); return; }
        LocalizationSettings.SelectedLocale = locale;
        SaveManager.__field_Instance.config.cfGameSettings.language = LocalizationSettings.AvailableLocales.Locales.FindIndex(l => l.Identifier.Code == loc);
    }
    // RVA: 0x569BE0 VA: 0x180569BE0
    public static string MapSteamLangToLocale(string steamLang)
    {
        uint num1 = _PrivateImplementationDetails_.ComputeStringHash(steamLang);
        if (unchecked((uint)(unchecked((int)(num1)))) <= 2499415067)
        {
            object obj1;
            if (unchecked((uint)(unchecked((int)(num1)))) <= 683056061)
            {
                if (!(unchecked((uint)(unchecked((int)(num1)))) <= 505713757))
                {
                    if (unchecked((int)(num1)) != 599131013)
                    {
                        if (unchecked((int)(num1)) != 683056061)
                        {
                            return null;
                        }
                        if (steamLang != "ukrainian")
                        {
                            return null;
                        }
                        return "uk";
                    }
                    if (steamLang != "french")
                    {
                        return null;
                    }
                    return "fr";
                }
                else if (unchecked((int)(num1)) != 380651494)
                {
                    if (unchecked((int)(num1)) != 505713757)
                    {
                        return null;
                    }
                    obj1 = "brazilian";
                }
                else
                {
                    if (steamLang != "russian")
                    {
                        return null;
                    }
                    return "ru";
                }
            }
            else if (!(unchecked((uint)(unchecked((int)(num1)))) <= 1580935484))
            {
                if (unchecked((int)(num1)) != 1901528810)
                {
                    if (unchecked((int)(num1)) != -1823364981)
                    {
                        if (unchecked((int)(num1)) != -1795552229)
                        {
                            return null;
                        }
                        if (steamLang != "english")
                        {
                            return null;
                        }
                        return "en";
                    }
                    if (steamLang != "italian")
                    {
                        return null;
                    }
                    return "it";
                }
                if (steamLang != "japanese")
                {
                    return null;
                }
                return "ja";
            }
            else if (unchecked((int)(num1)) != 1262725376)
            {
                if (unchecked((int)(num1)) != 1580935484)
                {
                    return null;
                }
                obj1 = "portuguese";
            }
            else
            {
                if (steamLang != "latam")
                {
                    return null;
                }
                return "es-419";
            }
            if (!((bool)(string.Equals(steamLang, obj1))))
            {
                return null;
            }
            return "pt";
        }
        if (unchecked((uint)(unchecked((int)(num1)))) <= 3222531841)
        {
            if (unchecked((uint)(unchecked((int)(num1)))) <= 2805355685)
            {
                if (unchecked((int)(num1)) != -1496091796)
                {
                    if (unchecked((int)(num1)) != -1489611611)
                    {
                        return null;
                    }
                    if (steamLang != "schinese")
                    {
                        return null;
                    }
                    return "zh-Hans";
                }
                if (steamLang != "czech")
                {
                    return null;
                }
                return "cs";
            }
            if (unchecked((int)(num1)) != -1114096308)
            {
                if (unchecked((int)(num1)) != -1084107744)
                {
                    if (unchecked((int)(num1)) != -1072435455)
                    {
                        return null;
                    }
                    if (steamLang != "korean")
                    {
                        return null;
                    }
                    return "ko";
                }
                if (steamLang == "koreana")
                {
                    return "ko";
                }
                return null;
            }
            if (steamLang != "polish")
            {
                return null;
            }
            return "pl";
        }
        if (unchecked((uint)(unchecked((int)(num1)))) <= 3405445907)
        {
            if (unchecked((int)(num1)) != -1030434162)
            {
                if (unchecked((int)(num1)) != -889521389)
                {
                    return null;
                }
                if (steamLang != "german")
                {
                    return null;
                }
                return "de";
            }
            if (steamLang != "tchinese")
            {
                return null;
            }
            return "zh-Hant";
        }
        if (unchecked((int)(num1)) != -575767877)
        {
            if (unchecked((int)(num1)) != -555519045)
            {
                if (unchecked((int)(num1)) != -535276485)
                {
                    return null;
                }
                if (steamLang != "thai")
                {
                    return null;
                }
                return "th";
            }
            if (steamLang != "turkish")
            {
                return null;
            }
            return "tr";
        }
        if (steamLang != "spanish")
        {
            return null;
        }
        return "es";
    }
    // RVA: 0x56A150 VA: 0x18056A150
    public static string MapSystemLangToLocale(SystemLanguage lang)
    {
        if (!(unchecked((int)(lang)) <= 10))
        {
            goto L_18056a327;
        }
        if (lang != SystemLanguage.Czech)
        {
            goto L_18056a329;
        }
        string text1 = "cs";
        goto L_18056a32a;
        L_18056a329:
        L_18056a326:
        text1 = "en";
        L_18056a32a:
        return text1;
        L_18056a327:
        if (lang == SystemLanguage.French)
        {
            return "fr";
        }
        else if (lang != SystemLanguage.German)
        {
            if (unchecked((uint)((lang - 0x15))) > 20)
            {
                goto L_18056a326;
            }
            long num1 = unchecked((long)(int)((lang - 0x15)));
            switch (num1)
            {
                case 0:
                {
                    return "it";
                }
                case 1:
                {
                    return "ja";
                }
                case 2:
                {
                    return "ko";
                }
                case 3:
                case 4:
                case 5:
                case 8:
                case 10:
                case 11:
                case 12:
                case 14:
                case 18:
                {
                    goto L_18056a326;
                }
                case 6:
                {
                    return "pl";
                }
                case 7:
                {
                    return "pt";
                }
                case 9:
                {
                    return "ru";
                }
                case 13:
                {
                    return "es";
                }
                case 15:
                {
                    return "th";
                }
                case 16:
                {
                    return "tr";
                }
                case 17:
                {
                    return "uk";
                }
                case 19:
                {
                    return "zh-Hans";
                }
                case 20:
                default:
                {
                    return "zh-Hant";
                }
            }
        }
        else
        {
            return "de";
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LanguageStartup() : base()
    {
        {} return;
    }

    public sealed partial class __c__DisplayClass6_0
    {
        public string loc; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass6_0() : base()
        {
        }
        // RVA: 0x57B510 VA: 0x18057B510
        public bool _SetLocale_b__0(Locale l)
        {
            if (l == null)
            {
                throw new NullReferenceException();
            }
            return l.Identifier.Code == this.loc;
        }
    }

    // iterator state machine for SetLanguageCoroutine (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _SetLanguageCoroutine_d__3 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _SetLanguageCoroutine_d__3(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x57A730 VA: 0x18057A730 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state == 0)
            {
                this.__2__current = UnityEngine.Localization.Settings.LocalizationSettings.InitializationOperation;
                this.__1__state = 1;
                return true;
            }
            if (this.__1__state == 1) LanguageStartup.SetSystemLanguage();
            this.__1__state = -1;
            return false;
        }
        // RVA: 0x57A7D0 VA: 0x18057A7D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
