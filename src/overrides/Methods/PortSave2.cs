using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

// Save/load persistence, part 2 (audit of the browser round trip).
//
// What already holds:
//  * every game-data write goes through SaveManager.SaveTemp (config.json plain, stats.json and
//    progression.json encrypted), and PortSavePersist.cs flushes the IDBFS mount to IndexedDB
//    right after the original .tmp -> Flush(true) -> File.Replace/Move sequence;
//  * Load reads exactly the files those writers produce (GetConfigPath/GetStatsPath/
//    GetProgressionPath, plus ".bak" for loadBackup, and ReadSave decrypts the same way
//    SaveTemp encrypts), so the round trip is symmetric;
//  * File.Replace/Move are rename-based in this runtime (the build links FileSystem_ReplaceFile,
//    FileSystem_MoveFile, Interop.Sys.Rename and SystemNative_Rename, and imports Emscripten's
//    renameat); Emscripten's IDBFS supports rename in memory and the following syncfs persists it.
//
// What was still leaking: writes that never go through SaveTemp.
//  * PlayerPrefs ("saves_last_steamid" in SaveManager.Load) only reaches its IDBFS file when
//    PlayerPrefs.Save() runs, and that file only reaches IndexedDB on JS_FileSystem_Sync.
//  * ConfigWarning's reset deletes the corrupt config with File.Delete; without a sync the
//    deletion is lost on reload and the same bad file (and warning) comes back.
public partial class SaveManager
{
    // Recovered body of Load(bool) plus the WebGL flush of the PlayerPrefs write made by the
    // Load(ulong,...) overload it calls. On WebGL PlayerPrefs live in the same IDBFS mount.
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
}

public partial class ConfigWarning
{
    // The engine's own IDBFS sync entry point (same import PortSavePersist.cs uses).
    [DllImport("__Internal", EntryPoint = "JS_FileSystem_Sync")]
    private static extern void Sv2_JS_FileSystem_Sync();

    private static void Sv2_SyncPersistentData()
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer) return;
        try
        {
            Sv2_JS_FileSystem_Sync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WebPort] Could not sync config deletion to IndexedDB: " + e.Message);
        }
    }

    // Recovered body plus the flush: the delete of the corrupt config is only durable once the
    // IDBFS mount has been synced, otherwise the file reappears after a page reload.
    public void _ResetFile_b__9_0()
    {
        if (File.Exists(this.configFilePath))
        {
            File.Delete(this.configFilePath);
        }
        Sv2_SyncPersistentData();
        if (this.overlay == null)
        {
            var obj1 = this.overlay;
        }
        else
        {
            this.overlay.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                saveManager1.Load(false); return;
            }
        }
        throw new NullReferenceException();
    }
}
