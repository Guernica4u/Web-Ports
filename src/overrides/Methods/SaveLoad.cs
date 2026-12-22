using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;

// Hand-ported from the recovered bodies (same order of operations, same messages).
public partial class SaveManager
{
    public bool Load(ulong steamId, bool loadBackup, out string failReason, out string failPath)
    {
        this.Init();
        failReason = "";
        failPath = SaveManager.GetCloudFolder();
        if (steamId == SaveManager.steamIdSave && SaveManager.loaded) { Debug.LogError("Tried to load more than once?"); return false; }
        try
        {
            if (steamId == 0 && PlayerPrefs.HasKey("saves_last_steamid")) steamId = ulong.Parse(PlayerPrefs.GetString("saves_last_steamid"));
            if (steamId != 0) PlayerPrefs.SetString("saves_last_steamid", steamId.ToString());
        }
        catch (Exception e) { failReason = "Failed to load last steam id: " + e.Message; return false; }
        SaveManager.steamIdSave = steamId;
        string cloud = Path.Combine(SaveManager.GetDataPath(), SaveManager.cloudDirectory), local = SaveManager.GetLocalFolder(), user = Path.Combine(cloud, SaveManager.steamIdSave.ToString());
        string suffix = loadBackup ? ".bak" : "";
        string config = this.GetConfigPath() + suffix, stats = this.GetStatsPath() + suffix, progression = this.GetProgressionPath() + suffix;
        if (SaveManager.TEST_SAVES && !Directory.Exists(SaveManager.GetDataPath()) && Directory.Exists(SaveManager.GetDataPathDefault()))
            SaveManager.CopyDirectory(SaveManager.GetDataPathDefault(), SaveManager.GetDataPath(), true);
        try
        {
            foreach (string dir in new[] { cloud, local, user }) if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }
        catch (Exception e) { failReason = "Failed to create directories: " + e.Message; return false; }

        bool exists = File.Exists(config);
        try { if (exists) this.config = JsonConvert.DeserializeObject<ConfigSaveFile>(File.ReadAllText(config)); else { this.config = new ConfigSaveFile(); this.SaveConfig(); } }
        catch (Exception e) { failPath = this.GetConfigPath(); failReason = (exists ? "Failed to load config file: " : "Failed to create config file: ") + e.Message; return false; }

        exists = File.Exists(stats);
        try { if (exists) this.stats = JsonConvert.DeserializeObject<StatsSaveFile>(ReadSave(stats)); else { this.stats = new StatsSaveFile(); this.SaveStats(); } }
        catch (Exception e) { failPath = this.GetStatsPath(); failReason = (exists ? "Failed to load stats file: " : "Failed to create stats file: ") + e.Message; Debug.LogError("FAILED TO LOAD STATS"); return false; }

        exists = File.Exists(progression);
        try { if (exists) this.progression = JsonConvert.DeserializeObject<ProgressionSaveFile>(ReadSave(progression)); else { this.progression = new ProgressionSaveFile(); this.SaveProgression(); } }
        catch (Exception e) { failPath = this.GetProgressionPath(); failReason = (exists ? "Failed to load progression file: " : "Failed to create progression file: ") + e.Message; Debug.LogError("FAILED TO LOAD PROGRESSION"); return false; }

        try
        {
            this.config.Init();
            this.progression.Init();
            this.stats.Init();
            SaveManager.loaded = true;
            this.usingNoSave = false;
            SaveManager.A_SavesLoaded?.Invoke();
            return true;
        }
        catch (Exception e) { Debug.LogException(e); failReason = "Failed to initialize config or progression: " + e.Message; return false; }
    }
    private static string ReadSave(string path)
    {
        string text = File.ReadAllText(path);
        return SaveManager.USE_ENCRYPTION || !Application.isEditor ? SimpleEncryptor.Decrypt(text) : text;
    }
    // key bindings live in config.json; the Rewired controller file is not used in the browser
    public void SaveControllers() { }
    public void LoadControllers() { }
}
public partial class LanguageStartup
{
    public static void SetLocale(string loc)
    {
        Locale locale = LocalizationSettings.AvailableLocales.GetLocale(loc);
        if (locale == null) { Debug.LogError("Locale not found for code '" + loc + "'"); return; }
        LocalizationSettings.SelectedLocale = locale;
        SaveManager.__field_Instance.config.cfGameSettings.language = LocalizationSettings.AvailableLocales.Locales.FindIndex(l => l.Identifier.Code == loc);
    }
}
namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
    public partial class StatsSaveFile
    {
        public void Init()
        {
            foreach (EMyStat s in Enum.GetValues(typeof(EMyStat)))
                if (!this.stats.ContainsKey(s.ToString())) this.stats.Add(s.ToString(), new MyStat(s.ToString(), 0f));
            foreach (ESpeedrunTime t in Enum.GetValues(typeof(ESpeedrunTime)))
                if (!this.times.ContainsKey(t)) this.times.Add(t, 0f);
        }
    }
}
namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class MyStats
    {
        public static void AddValue(string statName, float value)
        {
            var stats = SaveManager.__field_Instance.stats.stats;
            if (!stats.TryGetValue(statName, out MyStat stat)) { stat = new MyStat(statName, 0f); stats.Add(statName, stat); }
            if (stat.value > stat.value + value) throw new Exception(string.Format("Stats should only increment: tried to set '{0}' to {1}, but current is {2}", statName, stat.value + value, stat.value));
            stat.value += value;
            MyStats.hasUnsavedChanges = true;
            MyStats.A_StatUpdated?.Invoke(statName, stat);
        }
    }
    public static partial class TrackStats
    {
        public static string GetStatString(EMyStat stat)
        {
            if (!TrackStats.statStrings.TryGetValue(stat, out string s)) TrackStats.statStrings.Add(stat, s = stat.ToString());
            return s;
        }
    }
}
namespace Assets.Scripts.UI.Localization
{
    public partial class LocalizationUtility
    {
        private static StringTableEntry Entry(string table, string key)
        {
            StringTable t = LocalizationSettings.StringDatabase.GetTable(table);
            return t == null ? null : t.GetEntry(key);
        }
        public static string GetLocalizedString(string table, string key, string defaultEnglishString, bool useEnglishDefaultIfAvailable = true)
        {
            if (useEnglishDefaultIfAvailable && LocalizationSettings.SelectedLocale.Identifier.Code == "en") return defaultEnglishString;
            return Entry(table, key)?.Value ?? defaultEnglishString;
        }
        public static string GetLocalizedString(string table, string key) { return Entry(table, key)?.Value ?? "Missing localization for " + table + "." + key; }
        public static string GetLocalizedString(string table, string key, Dictionary<string, string> smartStrings)
        {
            return Entry(table, key)?.GetLocalizedString(new object[] { smartStrings }) ?? "Missing localization for " + table + "." + key;
        }
        public static LocalizedString GetLocalizedStringReference(string table, string key) { return new LocalizedString { TableReference = table, TableEntryReference = key }; }
        public static bool HasLocalizedString(string table, string key) { return !string.IsNullOrEmpty(Entry(table, key)?.Value); }
        public static string GetStatName(EStat stat) { return Entry("Stats", stat.ToString() + "_NAME")?.Value ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatName"; }
        public static string GetStatDesc(EStat stat) { return Entry("Stats", stat.ToString() + "_DESC")?.Value ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatDesc"; }
        public static string GetLocalizedDamageSource(string source)
        {
            if (Enum.TryParse(source, out EWeapon weapon)) return DataManager.Instance.GetWeapon(weapon).GetName();
            if (Enum.TryParse(source, out EItem item)) return DataManager.Instance.GetItem(item).GetName();
            return source == "Unkown" ? "-" : LocalizationUtility.GetLocalizedString("DamageSources", source);
        }
    }
}
