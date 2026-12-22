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
}

public partial class PhotosensWarning
{
}
