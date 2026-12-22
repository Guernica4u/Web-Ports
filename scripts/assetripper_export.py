"""Drive AssetRipper's headless REST API to recover the Unity project from the installed Megabonk build.

    python scripts/assetripper_export.py <AssetRipper.GUI.Free.exe> <game-dir> <out-dir> [--port 8899]
"""
import argparse
import os
import subprocess
import sys
import time
import urllib.parse
import urllib.request

SETTINGS = {
    "BundledAssetsExportMode": "DirectExport",
    "ScriptContentLevel": "Level2",
    "AudioExportFormat": "Default",
    "ImageExportFormat": "Png",
    "LightmapTextureExportFormat": "Yaml",
    "SpriteExportMode": "Yaml",
    "ShaderExportMode": "Decompile",
    "TextExportMode": "Parse",
    "ScriptLanguageVersion": "AutoSafe",
    "ScriptExportMode": "Hybrid",
    "PreferOriginalTextureExtension": "on",
    "DefaultVersion": "0.0.0a0",
    "TargetVersion": "0.0.0a0",
}


def post(base, path, fields, timeout):
    data = urllib.parse.urlencode(fields).encode()
    req = urllib.request.Request(base + path, data=data, method="POST")
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.status


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("exe")
    ap.add_argument("game")
    ap.add_argument("out")
    ap.add_argument("--port", type=int, default=8899)
    a = ap.parse_args()

    base = f"http://127.0.0.1:{a.port}"
    log = os.path.join(os.path.dirname(os.path.abspath(a.out)), "assetripper.log")
    proc = subprocess.Popen([a.exe, "--headless", "--port", str(a.port), "--log-path", log])
    try:
        for _ in range(60):
            try:
                urllib.request.urlopen(base + "/", timeout=2)
                break
            except OSError:
                time.sleep(1)
        else:
            sys.exit("AssetRipper did not start")
        post(base, "/Settings/Update", SETTINGS, 60)
        print("loading", a.game, flush=True)
        post(base, "/LoadFolder", {"Path": a.game}, 3600)
        print("exporting to", a.out, flush=True)
        t0 = time.time()
        post(base, "/Export/UnityProject", {"Path": a.out}, 6 * 3600)
        print(f"done in {time.time() - t0:.0f}s; log: {log}", flush=True)
    finally:
        proc.terminate()


if __name__ == "__main__":
    main()
