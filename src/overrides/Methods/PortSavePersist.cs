using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

// WebGL persistence.
//
// Application.persistentDataPath is /idbfs/<hash> (an Emscripten IDBFS mount). Writes to it
// only reach IndexedDB when FS.syncfs() runs. The Unity runtime exports exactly that as
// JS_FileSystem_Sync (see "JS_FileSystem_Sync" in wasmImports, Build/WebGL/Build/WebGL.framework.js);
// it is only called by the engine on application quit, and a browser reload never quits:
// there is no beforeunload/pagehide hook in the framework. So every save written by
// SaveTemp (config, stats and progression all go through it) was lost on reload.
//
// The project has no .jslib (src/Megabonk/Assets/Plugins has none), but the engine's own
// sync entry point is already in the build's wasm imports, so no new JS library is needed.
public partial class SaveManager
{
    [DllImport("__Internal")]
    private static extern void JS_FileSystem_Sync();

    // Queues an IDBFS -> IndexedDB flush. JS_FileSystem_Sync throttles itself, so calling it
    // after every write is safe; outside WebGL (editor) there is nothing to flush.
    private static void Sp_SyncPersistentData()
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer) return;
        try
        {
            JS_FileSystem_Sync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WebPort] Could not sync saves to IndexedDB: " + e.Message);
        }
    }

    // Original body (FileStream .tmp -> Flush(true) -> File.Replace/.Move) plus the IDBFS flush.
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
}

public partial class PhotosensWarning
{
    // Original body set the flag and hid the window only. On desktop the config was written by
    // OnApplicationQuit, which a browser reload never runs, so the warning always came back.
    // Persist the acceptance right away (SaveConfig -> SaveTemp -> IDBFS sync).
    public void Confirm()
    {
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null || saveManager1.config == null || saveManager1.config.otherSettings == null)
        {
            throw new NullReferenceException();
        }
        saveManager1.config.otherSettings.hasAcceptedPhotoSensitivity = true;
        if (this.window == null)
        {
            throw new NullReferenceException();
        }
        this.window.SetActive(false);
        saveManager1.SaveConfig();
    }
}
