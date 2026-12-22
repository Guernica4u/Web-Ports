# MegaBonk — Browser Edition

An unofficial fan port of **MegaBonk** to a browser tab, built with Unity WebGL.

Not a clone and not a remake. The shipped game's IL2CPP assembly is decompiled back to C#, repaired
until it compiles under Unity's C# 9 / IL2CPP toolchain, and the methods the decompiler cannot
reproduce are hand-ported from the native x64 machine code and the recovered IL2CPP C++ until the
game boots and plays on `localhost`.

## Credits

- **MegaBonk is created by Dani (Vedal987 / DaniDev).** All game design, code, art, audio and other
  assets belong to Dani.
- This is an **unofficial fan port**, not affiliated with, sponsored by, or endorsed by Dani.
- The browser layer (`src/overrides/WebPort/`, the reconstructed shaders in
  `src/overrides/Shaders/`, the hand-ports in `src/overrides/Methods/` and the tooling in `tools/`)
  is port work added on top of the recovered game.

Port permission: Dani (the creator of MegaBonk) gave everyone permission to port the game in his newest video - link/screenshot to be added.

---

## Status

| Stage | State |
|---|---|
| Decompile (`il2csharp` from the installed Steam build) | **done** — `work/post5` (~1,000 scripts) is the working decompiled source |
| Portfix pipeline (`tools/portfix`, Roslyn rewriter) | **done** — merges decompiled source + hand-ports, renames, raw-field recovery, logging stubs; `work/report.log` ends with `0 errors` |
| Hand-ports (`src/overrides/Methods/*.cs`) | **in progress** — 1,488 members in 88 files matched by signature in the last report; gameplay, menus, shop, chests, death/victory, final boss and audio runtime have ports |
| WebGL build (`src/Megabonk`, Unity 2023.2.22f1) | **done** — `tools/build-webgl.sh` produces `Build/WebGL` |
| Menu, run loading, map generation, input (`WebPort`/`WebInput`) | **done** — input bridge reads the Rewired clock only when `ReInput.isReady` |
| Full run verified in the browser | **not yet** — see `PORT_PLAN.md` → Remaining work |
| Audio | **hand-ported, unverified** — audio runtime and the mixer-name bridge are ported; WebGL output is not yet checked in the browser |
| Remaining Rewired stubs | **open** — 150 of the 155 logging stubs are Rewired members; property accessors and generic members cannot be hand-ported |

---

## The pipeline

```
Steam install (Megabonk)
   │  tools/decompile.sh        il2csharp (IL2CPP -> C#) with the Object::IsInst address override
   ▼
work/post5                      decompiled source (READ-ONLY input to portfix)
   │  src/overrides/Methods/*.cs   hand-ported members (partial classes, exact signatures)
   │  src/overrides/WebPort/*.cs   WebPort runtime shims (NotPorted, Raw, WebInput, MKToonInit)
   ▼
tools/refix-locked.sh           rebuilds tools/portfix, runs it: work/post5 -> work/ported_next
   │                             + report in work/report/ (stubbed.txt, errors.txt, ...), log in work/report.log
   ▼
work/ported                     staging tree that tools/apply.py installs from
   │  python tools/apply.py     copies scripts, managed plugin DLLs and override assets into src/Megabonk
   ▼
src/Megabonk                    the Unity project (2023.2.22f1) that is actually built
   │  tools/build-webgl.sh       Unity batchmode -executeMethod WebPortBuild.Build
   ▼
Build/WebGL  ──►  python tools/serve.py  ──►  http://localhost:8147/
```

`work/` and `Build/` are gitignored; `src/`, `tools/` and these docs are the maintained tree.

---

## Build / refresh

On Windows the scripts are bash scripts; run them through Git Bash from the repo root (in `pwsh`):

```powershell
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/refix-locked.sh'   # refix (see below)
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/build-webgl.sh b19'
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/build-webgl.sh b19 -webglFast'   # quick test build
python tools/apply.py
```

| Command | What it does |
|---|---|
| `tools/build-webgl.sh <log-name> [-webglFast]` | Runs `Unity.exe` (2023.2.22f1, WebGL) in batchmode with `-executeMethod WebPortBuild.Build`, output `Build/WebGL`, full log `work/<log-name>.log`, then prints errors / `[WebPortBuild]` lines. `-webglFast` = `BuildTimes` + size optimisation + embedded symbols (slow runtime, for testing only). A 12 GB job cap (`tools/limit.ps1`) and low-priority / half-CPU (`tools/lowcpu.sh`) are applied automatically. **One Unity build at a time.** |
| `tools/refix-locked.sh [args]` | Serialised wrapper around `tools/refix.sh`: takes the `work/.refix.lock` directory lock (waits 5 s between tries, released on exit), runs `nice -n 10` with a 170 s `timeout`. `refix.sh` rebuilds `tools/portfix` (`dotnet build -c Release`), runs it `work/post5 -> work/ported_next` with report `work/report` and log `work/report.log`, and prints the summary. It does **not** run `apply.py` or Unity. |
| `python tools/apply.py` | Installs `work/ported/**/*.cs` into `src/Megabonk/Assets/Scripts/Assembly-CSharp/` (keeping every existing `.meta`), removes stale scripts that no longer exist in `work/ported` (never touching files that shipped in the original export), copies `work/refs/*.dll` into `Assets/Plugins/` with the `IMAGE_FILE_DLL` flag fixed, and copies `src/overrides/Assets/**` over `Assets/`. |
| `python tools/serve.py [port] [dir]` | No-cache local HTTP server (`Cache-Control: no-store`, `.wasm` MIME type). Defaults: port `8147`, directory `Build/WebGL`. |

Other tools you may see:

| Command | What it does |
|---|---|
| `tools/decompile.sh <out-dir>` | Re-runs `il2csharp` on the Steam install (`MEGABONK_DIR`, default `C:/Program Files (x86)/Steam/steamapps/common/Megabonk`) with `IL2CSHARP_ISINST=1802a4920`. Produces a fresh decompiled tree; `work/post5` is the one portfix reads. |
| `tools/refix.sh` | The underlying refix without the lock / limits. Use `refix-locked.sh`, not this. |
| `tools/portfix.sh <src> <out> <report>` | Invokes the built `portfix.dll` with the Unity reference assemblies and `--raw=work/ported_raw --decls=work/backup/Assembly-CSharp`. |
| `tools/shadercheck.sh` | Unity batchmode `WebPortShaderCheck.Run`: compiles every pass/variant of every project shader for GLES3 and lists errors in `work/shadercheck.log`. Also takes the Unity slot. |
| `tools/lowcpu.sh <exe> ...` | Runs a Windows program below-normal priority on cores 8–15. |
| `tools/limit.ps1 [-MemGB 12] [-Wait]` | Puts every Unity.exe of this project in one job object with a memory cap. |
| `tools/apply.py`, `tools/inspect_scene.py`, `tools/shaders.py`, `tools/disasm.py`, `tools/errctx.py`, ... | Small helpers for patching, scene inspection, shader extraction and disassembly lookups. `tools/portfix/` is the rewriter itself. |

Typical loop after editing a hand-port:

1. Edit / add a partial-class file in `src/overrides/Methods/`.
2. `bash tools/refix-locked.sh` and read the summary (no `HAND-PORT WITH NO MATCHING MEMBER`, no `portfix failed`).
3. Promote the regenerated scripts you want from `work/ported_next` to `work/ported` (they are separate trees; `apply.py` reads `work/ported`).
4. `python tools/apply.py`.
5. `bash tools/build-webgl.sh <name>` and check the printed errors.

Requirements: Windows, Git Bash, PowerShell, Unity **2023.2.22f1** with the WebGL module, .NET 10 SDK,
Python 3, and the Steam install of MegaBonk only if you need to re-decompile.

---

## Testing in the browser

```powershell
python tools/serve.py 8147            # serves Build/WebGL, no cache
# open http://localhost:8147/?log&bg
```

Query flags understood by the custom WebGL template (`src/Megabonk/Assets/WebGLTemplates/Megabonk/index.html`):

- `?log` — wraps `console.log/warn/error` and collects de-duplicated lines in `window.__log`
  (each key is `"level: message"`, value is a hit count). Useful for reading Unity logs from an
  automated browser without scraping the console.
- `?bg` — keeps the game stepping while the tab is hidden by replacing `requestAnimationFrame` with a
  33 ms timer; `window.__shot()` resolves to a JPEG data URL of the next rendered frame.
- Both can be combined: `http://localhost:8147/?log&bg`. Without flags the plain page works normally.

In the browser console / automation: `window.__log` for messages, `await window.__shot()` for a frame,
`window.unityInstance` is the Unity instance. The original request/response headers matter only if you
serve from another server: use `tools/serve.py` or your own no-cache static server.

---

## Project layout

```
README.md, AGENTS.md, PORT_PLAN.md   this documentation
src/
  overrides/
    Methods/*.cs          hand-ports: partial classes with the exact namespace/class/signature of the
                          decompiled members they replace, plus prefixed private helpers. Source of
                          truth for everything the decompiler got wrong.
    WebPort/*.cs          WebGL runtime shims: WebPort.cs (NotPorted.Hit, ListRaw, Raw helpers),
                          WebInput.cs (Rewired replacement + EventSystem input module swap),
                          WebInputProbe.cs (temporary diagnostics), MKToonInit.cs (MK.Toon static boot)
    Shaders/*.shader      reconstructed / GLES3-compatible shaders that replace exporter stubs
    Assets/               files copied over the Unity project by apply.py (e.g. StreamingAssets video)
  Megabonk/               the Unity 2023.2.22f1 project that gets built
    Assets/
      Scripts/Assembly-CSharp/   generated/maintained by apply.py: recovered scripts + portfix output +
                                 WebPort/Hand.*.cs partial helpers. Do not hand-edit; edit overrides.
      Scenes/                   BootScene, MainMenu, GeneratedMap, LoadingScreen, FinalBossMap
      Editor/                   WebPortBuild.cs (batch WebGL build), WebPortShaderCheck.cs
      WebGLTemplates/Megabonk/  custom template with ?log / ?bg hooks
      Plugins/                  managed DLLs from the recovered game (Rewired_Core, MK.Toon, ...)
      StreamingAssets/          Addressables catalog/bundles + Buffering3.webm
      ...                       recovered assets (AnimationClip, AudioClip, Prefab/GameObject, Material, ...)
work/                     gitignored working data
  post5/                  decompiled source (input to portfix) — never hand-edit
  ported_next/            portfix output: decompiled + hand-ports merged — never hand-edit
  ported/                 staging tree apply.py installs into src/Megabonk
  ported_raw/, rip/, post*/   earlier decompile / raw lifter dumps for reference
  report/                 portfix report: stubbed.txt, errors.txt, unresolved-native.txt, messages.txt
  refix*.log, report*.log, unity-build-*.log, refix.log   build and refix logs
  backup/                 pre-port originals (Assembly-CSharp export)
  refs/                   reference DLLs used by portfix and applied to Assets/Plugins
tools/
  portfix/                the Roslyn porting pipeline (Program.cs, Normalize.cs, Loops.cs, Rules*.cs)
  il2csharp/              the decompiler (fork)
  decompile.sh, refix.sh, refix-locked.sh, portfix.sh     pipeline scripts
  build-webgl.sh, shadercheck.sh, lowcpu.sh, limit.ps1     Unity build helpers
  apply.py, serve.py                                       install + test server
  inspect_scene.py, shaders.py, disasm.py, ...             analysis helpers
Build/WebGL/              built player (index.html, Build/WebGL.{data,framework.js,loader.js,wasm}, StreamingAssets/)
```

Read next: `PORT_PLAN.md` (plan, deviations, remaining work) and `AGENTS.md` (rules for agents).
