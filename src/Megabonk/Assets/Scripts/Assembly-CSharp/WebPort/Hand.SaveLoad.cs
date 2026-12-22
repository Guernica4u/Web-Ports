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
    private static string ReadSave(string path)
    {
        string text = File.ReadAllText(path);
        return SaveManager.USE_ENCRYPTION || !Application.isEditor ? SimpleEncryptor.Decrypt(text) : text;
    }
}
public partial class LanguageStartup
{
}
namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
    public partial class StatsSaveFile
    {
    }
}
namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class MyStats
    {
    }
    public static partial class TrackStats
    {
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
    }
}
