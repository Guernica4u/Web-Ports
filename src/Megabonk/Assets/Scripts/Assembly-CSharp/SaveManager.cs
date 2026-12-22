using System.Runtime.InteropServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4916

using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Utility;
using Newtonsoft.Json;
using Rewired;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SaveManager : MonoBehaviour
{
    public static bool USE_ENCRYPTION; // static @0x0
    public static bool TEST_SAVES; // static @0x1
    public static int settingsVersion; // static @0x4
    public static ulong steamIdSave; // static @0x8
    public const string configName = "config.json";
    public const string statsName = "stats.json";
    public const string progressionName = "progression.json";
    public const string controllersName = "controller_config.json";
    public ConfigSaveFile config; // 0x20
    public StatsSaveFile stats; // 0x28
    public ProgressionSaveFile progression; // 0x30
    public static SaveManager __field_Instance; // static @0x10
    public static Action A_SavesLoaded; // static @0x18
    public static Action A_ProgressionSaved; // static @0x20
    public static string cloudDirectory; // static @0x28
    public static string localDirectory; // static @0x30
    public static string defaultSavesPath; // static @0x38
    public static string testingSavesPath; // static @0x40
    public static string TEST_SAVES_VERSION; // static @0x48
    public const string lastSteamIdKey = "saves_last_steamid";
    public static bool loaded; // static @0x50
    [global::System.NonSerialized] public bool usingNoSave; // 0x38
    public static SaveManager Instance
    {
        // RVA: 0x525700 VA: 0x180525700
        get
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            return SaveManager.__field_Instance;
        }
        // RVA: 0x525750 VA: 0x180525750
        set
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager.__field_Instance = value;
        }
    }
    // RVA: 0x523650 VA: 0x180523650
    public void Init()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    SaveManager saveManager1 = SaveManager.__field_Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (saveManager1 != null)
    {
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != this)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
    }
    SaveManager.__field_Instance = this;
    }
    // RVA: 0x522D30 VA: 0x180522D30
    public void Awake()
    {
    this.Init(); return;
    }
    // RVA: 0x524AE0 VA: 0x180524AE0
    public void OnDestroy()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    SaveManager saveManager1 = SaveManager.__field_Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (!(saveManager1 != this))
    {
        if (this.progression == null)
        {
            ProgressionSaveFile progressionSaveFile1 = this.progression;
        }
        else
        {
            this.progression.OnDestroy();
        }
    }
    }
    // RVA: 0x524A80 VA: 0x180524A80
    public void OnApplicationQuit()
    {
    this.SaveConfig();
    this.SaveStats();
    this.SaveProgression();
    {} return;
    }
    // RVA: 0x524CC0 VA: 0x180524CC0
    public void SaveConfig()
    {
    if (this.config != null)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        if (SaveManager.loaded)
        {
            if (!(this.usingNoSave))
            {
                ConfigSaveFile configSaveFile1 = this.config;
                RuntimeHelpers.RunClassConstructor(typeof(JsonConvert).TypeHandle);
                string text1 = JsonConvert.SerializeObject(configSaveFile1, Formatting.Indented);
                string text2 = this.GetConfigPath();
                this.SaveTemp(text1, text2, false);
            }
        }
    }
    }
    // RVA: 0x525040 VA: 0x180525040
    public void SaveStats()
    {
    if (this.stats != null)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        if (SaveManager.loaded)
        {
            StatsSaveFile statsSaveFile1 = this.stats;
            RuntimeHelpers.RunClassConstructor(typeof(JsonConvert).TypeHandle);
            string text1 = JsonConvert.SerializeObject(statsSaveFile1, Formatting.Indented);
            string text2 = this.GetStatsPath();
            this.SaveTemp(text1, text2, true);
        }
    }
    }
    // RVA: 0x524F20 VA: 0x180524F20
    public void SaveProgression()
    {
    unsafe
    {
    if (this.progression == null)
    {
        return;
    }
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    if (!SaveManager.loaded)
    {
        return;
    }
    if (this.usingNoSave)
    {
        return;
    }
    ProgressionSaveFile progressionSaveFile1 = this.progression;
    RuntimeHelpers.RunClassConstructor(typeof(JsonConvert).TypeHandle);
    string text1 = JsonConvert.SerializeObject(progressionSaveFile1, Formatting.Indented);
    string text2 = this.GetProgressionPath();
    this.SaveTemp(text1, text2, true);
    Action action1 = SaveManager.A_ProgressionSaved;
    if (action1 == null)
    {
        return;
    }
    action1.Invoke();
    return;
    }
    }
    // RVA: 0x525110 VA: 0x180525110
    public void SaveTemp(string serializedJson, string filePath, bool encrypt)
    {
        string text1;
        if (!encrypt)
        {
            text1 = serializedJson;
        }
        else
        {
            string text2 = SimpleEncryptor.Encrypt(serializedJson);
            if (string.IsNullOrEmpty(text2))
            {
                throw new Exception("Encryption returned empty or null data");
            }
            text1 = text2;
        }
        string text3 = filePath + ".tmp";
        string text4 = filePath + ".bak";
        FileStream fileStream1 = new FileStream(text3, FileMode.Create, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter1 = new StreamWriter(fileStream1);
        if (streamWriter1 == null)
        {
            throw new NullReferenceException();
        }
        streamWriter1.Write(text1);
        if (streamWriter1 == null)
        {
            throw new NullReferenceException();
        }
        streamWriter1.Flush();
        if (fileStream1 == null)
        {
            throw new NullReferenceException();
        }
        fileStream1.Flush(true);
        streamWriter1?.Dispose();
        string text5 = filePath;
        fileStream1?.Dispose();
        if (File.Exists(text5))
        {
            File.Replace(text3, text5, text4);
        }
        else
        {
            File.Move(text3, text5);
        }
        Sp_SyncPersistentData();
    }
    // RVA: 0x5232F0 VA: 0x1805232F0
    public static string GetDataPath()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string obj8;
    string obj7;
    if (!SaveManager.TEST_SAVES)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        string text1 = Application.persistentDataPath;
        string text2 = SaveManager.defaultSavesPath;
        RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
        obj7 = text1;
        obj8 = text2;
    }
    else
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        string text3 = Application.persistentDataPath;
        string text4 = string.Concat(SaveManager.testingSavesPath, " ", SaveManager.TEST_SAVES_VERSION);
        RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
        obj7 = text3;
        obj8 = text4;
    }
    return Path.Combine(obj7, obj8); /* tail */
    }
    // RVA: 0x523230 VA: 0x180523230
    public static string GetDataPathDefault()
    {
    RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    string text1 = Application.persistentDataPath;
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text2 = SaveManager.defaultSavesPath;
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2); /* tail */
    }
    // RVA: 0x522FC0 VA: 0x180522FC0
    public static string GetCloudFolder()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetDataPath();
    string text2 = SaveManager.cloudDirectory;
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2); /* tail */
    }
    // RVA: 0x523460 VA: 0x180523460
    public static string GetLocalFolder()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetDataPath();
    string text2 = SaveManager.localDirectory;
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2); /* tail */
    }
    // RVA: 0x523050 VA: 0x180523050
    public string GetConfigPath()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetLocalFolder();
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, "config.json"); /* tail */
    }
    // RVA: 0x5235A0 VA: 0x1805235A0
    public string GetStatsPath()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetCloudFolder();
    string text2 = SaveManager.steamIdSave.ToString();
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2, "stats.json"); /* tail */
    }
    // RVA: 0x5234F0 VA: 0x1805234F0
    public string GetProgressionPath()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetCloudFolder();
    string text2 = SaveManager.steamIdSave.ToString();
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2, "progression.json"); /* tail */
    }
    // RVA: 0x523180 VA: 0x180523180
    public static string GetControllersPath()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetCloudFolder();
    string text2 = SaveManager.steamIdSave.ToString();
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2, "controller_config.json"); /* tail */
    }
    // RVA: 0x5230E0 VA: 0x1805230E0
    public static string GetControllersDir()
    {
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    string text1 = SaveManager.GetCloudFolder();
    string text2 = SaveManager.steamIdSave.ToString();
    RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
    return Path.Combine(text1, text2); /* tail */
    }
    // RVA: 0x523C90 VA: 0x180523C90
    public void Load(bool loadBackup)
    {
        string num1 = default;
        string num2 = default;
        bool flag = this.Load(SteamManager.steamId, loadBackup, out num1, out num2);
        PlayerPrefs.Save();
        Sp_SyncPersistentData();
        if (flag)
        {
            return;
        }
        if (AlwaysManager.Instance == null)
        {
            var obj2 = AlwaysManager.Instance;
        }
        else
        {
            AlwaysUi alwaysUi1 = AlwaysManager.Instance.alwaysUi;
            if (alwaysUi1 != null)
            {
                if (alwaysUi1.configWarning == null)
                {
                    var obj4 = alwaysUi1.configWarning;
                }
                else
                {
                    ConfigWarning configWarning1 = alwaysUi1.configWarning;
                    ConfigWarning._ShowWarningCoroutine_d__12 obj10 = (global::ConfigWarning._ShowWarningCoroutine_d__12)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ConfigWarning._ShowWarningCoroutine_d__12));
                    obj10.__1__state = 0;
                    obj10.__4__this = configWarning1;
                    obj10.e = num1;
                    obj10.filepath = num2;
                    Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(configWarning1)).StartCoroutine((System.Collections.IEnumerator)(object)(obj10)));
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x523B30 VA: 0x180523B30
    public void LoadNoSave()
    {
    unsafe
    {
        object obj6;
    ConfigSaveFile configSaveFile1 = new ConfigSaveFile();
    this.config = configSaveFile1;
    ProgressionSaveFile progressionSaveFile1 = new ProgressionSaveFile();
    this.progression = progressionSaveFile1;
    StatsSaveFile statsSaveFile1 = new StatsSaveFile();
    this.stats = statsSaveFile1;
    if (this.config == null)
    {
        obj6 = this.config;
    }
    else
    {
        this.config.Init();
        if (this.progression == null)
        {
            obj6 = this.progression;
        }
        else
        {
            this.progression.Init();
            if (this.stats == null)
            {
                obj6 = this.stats;
            }
            else
            {
                this.stats.Init();
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager.loaded = true;
                Action action1 = SaveManager.A_SavesLoaded;
                if (action1 != null)
                {
                    action1.Invoke();
                }
                this.usingNoSave = true;
                return;
            }
        }
    }
    throw new NullReferenceException();
    }
    }
    // RVA: 0x523E00 VA: 0x180523E00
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
    // RVA: 0x524A00 VA: 0x180524A00
    public void NewSaveConfig()
    {
    ConfigSaveFile configSaveFile1 = new ConfigSaveFile();
    this.config = configSaveFile1;
    if (this.config == null)
    {
        throw new NullReferenceException();
    }
    this.config.Init(); return;
    }
    // RVA: 0x524BB0 VA: 0x180524BB0
    public void ResetAll()
    {
    object obj4;
    ConfigSaveFile configSaveFile1 = new ConfigSaveFile();
    this.config = configSaveFile1;
    if (this.config == null)
    {
        obj4 = this.config;
    }
    else
    {
        this.config.Init();
        ProgressionSaveFile progressionSaveFile1 = new ProgressionSaveFile();
        this.progression = progressionSaveFile1;
        if (this.progression == null)
        {
            obj4 = this.progression;
        }
        else
        {
            this.progression.Init();
            StatsSaveFile statsSaveFile1 = new StatsSaveFile();
            this.stats = statsSaveFile1;
            if (this.stats == null)
            {
                obj4 = this.stats;
            }
            else
            {
                this.stats.Init(); return;
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x522D40 VA: 0x180522D40
    public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive = true)
    {
    DirectoryInfo directoryInfo1 = new DirectoryInfo(sourceDir);
    if (directoryInfo1 != null)
    {
        goto L_180522fb9;
    }
    L_180522fb8:
    throw new NullReferenceException();
    L_180522fb9:
    if (!(directoryInfo1.Exists))
    {
        string text1 = string.Concat("Source directory not found: ", sourceDir);
        DirectoryNotFoundException directoryNotFoundException1 = new DirectoryNotFoundException(text1);
        throw directoryNotFoundException1;
    }
    DirectoryInfo directoryInfo2 = Directory.CreateDirectory(destinationDir);
    FileInfo[] fileInfoArray1 = directoryInfo1.GetFiles();
    if (fileInfoArray1 == null)
    {
        throw new NullReferenceException();
    }
    int num1 = 0;
    FileInfo[] fileInfoArray2 = fileInfoArray1;
    while (!(num1 >= fileInfoArray2.Length))
    {
        if (unchecked((uint)(num1)) >= unchecked((uint)(fileInfoArray2.Length)))
        {
            throw new IndexOutOfRangeException();
        }
        FileInfo fileInfo1 = fileInfoArray2[unchecked((long)(int)(num1))];
        if (fileInfo1 == null)
        {
            throw new NullReferenceException();
        }
        string text2 = fileInfo1.Name;
        RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
        string text3 = Path.Combine(destinationDir, text2);
        FileInfo fileInfo2 = fileInfo1.CopyTo(text3, true);
        num1 += 1;
    }
    if (recursive)
    {
        DirectoryInfo[] directoryInfoArray1 = directoryInfo1.GetDirectories();
        if (directoryInfoArray1 == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        DirectoryInfo[] directoryInfoArray2 = directoryInfoArray1;
        while (!(num2 >= directoryInfoArray2.Length))
        {
            if (unchecked((uint)(num2)) >= unchecked((uint)(directoryInfoArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            DirectoryInfo directoryInfo3 = directoryInfoArray2[unchecked((long)(int)(num2))];
            if (directoryInfo3 == null)
            {
                throw new NullReferenceException();
            }
            string text4 = directoryInfo3.Name;
            RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
            string text5 = Path.Combine(destinationDir, text4);
            string text6 = directoryInfo3.FullName;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager.CopyDirectory(text6, text5, true);
            num2 += 1;
        }
    }
    return;
    L_180522f58:
    throw new IndexOutOfRangeException();
    }
    // RVA: 0x524D90 VA: 0x180524D90
    public void SaveControllers() { }
    // RVA: 0x523840 VA: 0x180523840
    public void LoadControllers() { }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SaveManager() : base()
    {
    {} return;
    }
    // RVA: 0x525530 VA: 0x180525530
    static SaveManager()
    {
    SaveManager.USE_ENCRYPTION = true;
    SaveManager.TEST_SAVES = false;
    SaveManager.settingsVersion = 1;
    SaveManager.steamIdSave = 69;
    SaveManager.cloudDirectory = "CloudDir";
    SaveManager.localDirectory = "LocalDir";
    SaveManager.defaultSavesPath = "Saves";
    SaveManager.testingSavesPath = "Saves_For_Testing";
    SaveManager.TEST_SAVES_VERSION = "(1.0.5)";
    }
}
