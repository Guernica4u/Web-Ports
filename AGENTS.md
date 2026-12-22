# Agent notes — MegaBonk: Browser Edition

Project instructions for anyone (human or agent) picking this up. Same spirit as the sibling
WorldBox port: real recovered code and assets first, labelled shims second, no invented features.

## Shell

The shell is **pwsh**. Bash scripts (`tools/*.sh`) are Git Bash scripts; run them through:

```powershell
& 'C:\Program Files\Git\bin\bash.exe' -lc '<cmd>'
```

For example:

```powershell
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/refix-locked.sh'
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/build-webgl.sh b20'
python tools/apply.py
python tools/serve.py 8147
```

Do not call `tools/refix.sh` directly, and never start Unity any other way than through the scripts
below (they apply the memory cap and CPU limits).

## Hard rules

- **Hand-ports live in `src/overrides/Methods/*.cs`.** Each file is an ordinary C# file declaring
  `partial class` / `partial struct` in the **exact namespace and with the exact class name** of the
  decompiled type, and each member has the **exact signature** of the member it replaces (matching is
  by namespace + class + member name + parameter list; generic arity is dropped). Members are
  replaced in place at their original declaration site by `portfix`; usings from the hand-port file
  are added to the target file.
- **New helpers must be uniquely prefixed** (e.g. `Mu_`, `Vd_`, `Sp_`, `Rg2_`, `PjB_`, or a `WebPort`
  type) so they never collide with recovered names or another port's helpers. Unmatched **non-public**
  members are appended to the partial class as extra helpers; an unmatched **public** member prints
  `HAND-PORT WITH NO MATCHING MEMBER: ...` — treat that as a typo in your signature and fix it.
- **Only methods and constructors are matched.** Property accessors (`get_` / `set_`) are not
  hand-portable through this pipeline and stay as the decompiled/stubbed version; bypass them with a
  privately prefixed helper instead of adding a duplicate property. Same for fields: do not declare
  fields that already exist in the decompiled class (that was the `Hand.PortMapGen4.cs` duplicate
  member failure in `work/refix.log`).
- **One declaration per member.** `portfix` keys hand-ports by `namespace.Type.Member(paramTypes)`, so
  a member declared in two hand-port files silently collapses to the alphabetically-last file and the
  other copy never reaches the build. Check `work/dup_report.md` (or re-run `work/dup_handports.py`)
  before adding a member that may already be ported elsewhere; compare copies against the native code
  before deleting one.
- **Never edit `work/post5` or `work/ported_next` by hand.** `work/post5` is decompiler output and
  `work/ported_next` is overwritten by portfix on every refix. Fix source problems in
  `src/overrides/Methods/`, in `src/overrides/WebPort/`, in `tools/portfix` rules, or in the
  decompile step (`tools/il2csharp`). `work/ported` is the staging tree `tools/apply.py` installs
  from; promote files from `work/ported_next` to `work/ported` deliberately.
- **Refix via `tools/refix-locked.sh` only.** It serialises runs with the `work/.refix.lock`
  directory and enforces low priority and a 170 s timeout. Subagents and parallel sessions share
  this lock: never delete `work/.refix.lock` by hand and never work around the wait loop. If a refix
  times out or fails, read `work/report.log` (and the `work/report/` files) before retrying.
- **One Unity build at a time.** `tools/build-webgl.sh` and `tools/shadercheck.sh` both launch
  Unity.exe; only one may run at a time across all sessions. `tools/limit.ps1` caps memory at 12 GB
  in a job object and `tools/lowcpu.sh` pins the run to cores 8–15 at below-normal priority — do not
  bypass either. Use a fresh `<log-name>` per build so `work/<log-name>.log` does not clobber
  another session's log.
- **Backup before deleting anything.** Copy the file/dir to `work/backup/` (or another clearly
  named place under `work/`) first. Do not delete from `work/post5`, `work/ported_next`,
  `work/backup/`, `work/refs/`, `work/ported_raw/` or `work/rip/` at all; those are inputs or
  reference data. `tools/apply.py` deletes stale scripts in `src/Megabonk` only when they are not
  present in `work/backup/Assembly-CSharp`; keep that invariant.
- **Do not hand-edit generated scripts in `src/Megabonk/Assets/Scripts/Assembly-CSharp/`.** They are
  rewritten by `apply.py` from `work/ported` + `src/overrides/WebPort` + `work/refs` + the hand-port
  partials. The Unity project's scenes, settings and assets under `src/Megabonk/` are edited
  directly (that is where the reconstructed scene references and overrides live), but script fixes
  belong in the overrides / portfix / pipeline.
- **1:1 is the target.** A recovered body or value first; if the decompiler lost it, read the
  machine code (`tools/disasm.py`) or `work/ported_raw` / the shipped C++ and say so in a comment; a
  platform shim next (`src/overrides/WebPort/`); a documented stand-in last, recorded in
  `PORT_PLAN.md`. Never invent a feature the desktop game lacks.
- **Ground truth is the shipped game, not our build.** The C++ under
  `src/Megabonk/Library/Bee/artifacts/WebGL/il2cppOutput/cpp` is generated from *this port's*
  WebGL build - comparing hand-ports to it is circular and only proves wiring. Verify against
  `work/post5` (shipped decompile), `work/decompiled2` and `tools/disasm.py` (GameAssembly.dll).
- **Report honestly.** A test that did not run is a limitation, not a pass. Logging stubs
  (`WebPort.NotPorted.Hit`) are placeholders, not implementations.

## Pipeline commands

```powershell
# refix: rebuild tools/portfix, run it work/post5 -> work/ported_next, report in work/report/
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/refix-locked.sh'

# install work/ported + refs + override assets into src/Megabonk (keeps .meta files)
python tools/apply.py

# WebGL build (log -> work/<name>.log), optionally -webglFast for a quick test player
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/build-webgl.sh b20'
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/build-webgl.sh b20 -webglFast'

# shader compile check for WebGL/GLES3 (also takes the Unity slot)
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/shadercheck.sh'

# test server; open http://localhost:8147/?log&bg (window.__log, window.__shot())
python tools/serve.py 8147

# re-decompile from the Steam install into a new directory (rarely needed)
& 'C:\Program Files\Git\bin\bash.exe' -lc 'bash tools/decompile.sh work/decompiled_new'
```

## Toolchain

| | |
|---|---|
| Unity editor | **2023.2.22f1** with WebGL module (`C:/Program Files/Unity/Hub/Editor/2023.2.22f1/Editor/Unity.exe`) |
| Scripting | IL2CPP, WebGL 2, threads **off**, memory 2048/4096 MB, compression disabled, stripping disabled (see `Assets/Editor/WebPortBuild.cs`) |
| .NET | 10 SDK (`tools/portfix` targets `net10.0`, Roslyn from the SDK) |
| Decompiler | `tools/il2csharp` (fork; `IL2CSHARP_ISINST=1802a4920` override) |
| Python | 3.x for `apply.py`, `serve.py`, helper scripts |
| Checkout location | `C:\Documents 2.0\LarpCoding\Web ports\MegaBonk-WebPort` (path contains spaces: quote it) |

## Git

- The repo has a `tools/il2csharp` submodule and one initial commit; build outputs and `work/` are
  gitignored. Never commit `Build/`, `work/`, `Library/`, `Logs/`, `Temp/` or `UserSettings/`.
- Never push, reset, or rewrite history without being asked.
