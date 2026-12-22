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
}
