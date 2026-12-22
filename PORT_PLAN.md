# MegaBonk — Browser Edition: port plan

Goal: the shipped **MegaBonk** (Dani / Vedal987 / DaniDev), retargeted from its Windows IL2CPP build
to a Unity WebGL player that boots, runs and plays in a browser tab.

This is an unofficial fan port; MegaBonk and all its content belong to Dani.
Port permission: Dani (the creator of MegaBonk) gave everyone permission to port the game in his newest video - link/screenshot to be added.

---

## 1. Method: decompile → portfix → hand-port

The game ships as an IL2CPP build: `GameAssembly.dll` plus metadata, no managed IL. There is no
"Mono decompile and compile" shortcut here, so the port works in three stages.

### Stage A — decompile (`tools/decompile.sh` → `work/post5`)

- `tools/decompile.sh <out>` runs the `tools/il2csharp` fork on the installed Steam build
  (`MEGABONK_DIR`, default `C:/Program Files (x86)/Steam/steamapps/common/Megabonk`) with
  `--only Assembly-CSharp --publicize --raw-addr --workers 8`.
- `IL2CSHARP_ISINST=1802a4920` overrides the address of `Object::IsInst` in `Megabonk`'s
  `GameAssembly.dll` (verified from disassembly). Without it il2csharp mistakes it for the C#
  rethrow helper and emits `throw;` in the middle of ordinary type tests.
- Output is raw lifted C#: real method bodies are often present, but mixed with un-lifted IL2CPP
  artifacts — `__field_x` raw reads at fixed offsets, unknown raw addresses, lost constants, broken
  `foreach` loops, `FormatterServices.GetUninitializedObject` coroutine construction, and so on.
- Iterations are in `work/decompiled*` / `work/post*`; **`work/post5`** (about 1,000 `.cs` files) is
  the tree the pipeline consumes. It is input only — never edit it.

### Stage B — portfix (`tools/portfix`, `tools/refix-locked.sh` → `work/ported_next`)

`tools/portfix` is a Roslyn rewriter (`Program.cs`, `Normalize.cs`, `Loops.cs`, `Rules*.cs`,
`net10.0`). One run:

1. Parses `work/post5/*.cs` plus the WebGL runtime files from `src/overrides/WebPort/*.cs` as one
   compilation (C# 9, defines `UNITY_WEBGL`, `UNITY_2023_2_OR_NEWER`, `ENABLE_IL2CPP`), referencing
   the Unity 2023.2.22f1 NetStandard/UnityEngine assemblies and `work/refs`.
2. **Merges hand-ports**: every method/constructor in `src/overrides/Methods/*.cs` is keyed by
   signature id (namespace + class + name + parameters) and replaced in place in the decompiled
   tree. Usings from the hand-port file are injected. Unmatched non-public members become extra
   members of that partial class (prefixed helpers); unmatched public members print
   `HAND-PORT WITH NO MATCHING MEMBER`.
3. **Lifts what can be lifted mechanically**: rebuilds broken `foreach` loops, resolves
   `((T*)((byte*)__addr(obj) + off))[0]` raw field reads back to `obj.field` from the declaration
   offsets, decodes float constants / return buffers / array lanes, base calls, natives, and applies
   semantic rename rules for recurring decompiler idioms.
4. **Stubs what is left**: any member that still has compile errors gets a body that logs once
   through `WebPort.NotPorted.Hit("<member>")` and returns a default. Everything stubbed is listed in
   `work/report/stubbed.txt`; unresolved native accesses that still compile but throw if reached are
   listed in `work/report/unresolved-native.txt`.

Output goes to `work/ported_next` with the report in `work/report/`. `tools/refix-locked.sh`
serialises runs with the `work/.refix.lock` directory (several sessions/subagents share
`work/ported_next`), runs at `nice -n 10` with a 170 s timeout, and `tools/refix.sh` rebuilds
`portfix` first. State at the time of writing (`work/report.log`, latest run; the numbers move while
other sessions edit the overrides, so read that file rather than this copy):

```
HAND-PORT WITH NO MATCHING MEMBER: Rewired.Glyphs.SpriteGlyphSet.Entry.GetValue()
hand-ported members: 1488
foreach loops rebuilt: 66 (of them 9 from shared native bodies), left alone: 0
after renames: 1570 errors, 15 files, 143 members
stub pass 0: 143 members, 0 errors left
stubbed 155 of 8977 members with bodies; 4 more compile but contain an unresolved native access that throws if reached
serialization: 3137 serialized, 2824 hidden, 367 in types without an export, 2 fields unknown to export; 0 errors
```

The 1,488 matched members come from 88 hand-port files. The single `HAND-PORT WITH NO MATCHING
MEMBER` line is a generic member (`Rewired.Glyphs.GlyphSet.EntryBase<T>.GetValue` loses its arity in
the signature key); it is harmless because `ReInput` is never ready. The older duplicate-member
failure from `Hand.PortMapGen4.cs` (`tileSpawnPosition`, `tileSpawnDir`, `numVertsPerLine`,
`meshWorldSize`) is fixed — runs now finish with 0 errors. `work/ported` is the staging tree
`tools/apply.py` installs from: after a refix, promote what you want from `work/ported_next` to
`work/ported` (at the time of writing the two trees are identical, 1,047 `.cs` files each).

### Stage C — hand-port (`src/overrides/Methods/*.cs`)

Where the decompiler lost the body or the values, the member is hand-written from the native x64
machine code (`tools/disasm.py`, `work/dis_*.asm`, `work/symmap.pkl`) and the shipped IL2CPP C++
(`work/cpp2il_out`, C++ snippets quoted in the comments), as a `partial class` with the exact
namespace, class and signature in `src/overrides/Methods/`. Typical examples:

- `PortMapGen4.cs` — `MeshColliderCombiner.AutoWeld` and `MapGenerationController.Awake/GenerateMap`,
  read from the machine code.
- `Player.cs`, `PlayerMovement.cs`, `Core*.cs` — player, stats, XP, inventory, input, camera, game
  timer, settings.
- `PortInputFix.cs` — `MyInputManager.Update`, so the mouse-idle clock reads `ReInput.time` only when
  `ReInput.isReady` and otherwise uses Unity's unscaled clock.
- `MapGen*.cs`, `PortMapGen4.cs`, `MapGenRandom.cs` — `MapGenerationController`, `ProceduralTile*`,
  maze/noise/mesh generation, `RsgController` (graveyard crypt/portal), `RandomObjectPlacer`, spawn
  positions.
- `Enemies.cs`, `PortEnemies.cs`, `PortEnemyAttacks.cs`, `PortCombatFx.cs`, `PortCombatMisc.cs`,
  `PortFinalBoss.cs` — enemy AI/movement, special attacks, projectiles, debuffs, explosions/auras,
  bosses, the `FinalFightController` phases and `GhostKingAttackDarkness`.
- `PortProjectilesA/B/C.cs`, `PortRetroArsenal.cs` — every projectile type and Retro Arsenal VFX.
- `PortItemsA.cs`, `RunInventory.cs`, `PortPassives.cs`, `PortPoolWiring.cs`, `PortWeaponLoop.cs` —
  items, weapons, tomes, passives, active abilities, pool factories.
- `RunPickups*.cs`, `PortChest.cs`, `RunStart.cs`, `RunFx*.cs`, `Progress.cs`, `SaveLoad.cs`,
  `PortSavePersist.cs`, `PortSave2.cs` — pickups, chests, pots, stats, progression, saves.
- `Menu*.cs`, `PortMenuJank*.cs`, `PortUi*.cs`, `PortHud*.cs`, `PortShop.cs`, `PortLevelUp.cs`,
  `PortUnlockables.cs` — main menu, windows, shop, upgrades/banish, unlocks, quests,
  character/skin/map select, settings, HUD, minimap, chest/level-up/victory/death UI.
- `PortDeathFlow.cs`, `PortStage.cs`, `PortFlow.cs` — death/victory/transition state machines, crypt
  and portal interactions, stage flow.
- `PortAudio.cs`, `PortMusic.cs`, `PortMiscRuntime.cs`, `PortVideo.cs`, `PortPlayerInit.cs`,
  `PortPlayerSkin.cs`, `PortPlayerRender.cs`, `PortPlayerRender2.cs`, `PortPostFx.cs`, `PortRender2.cs`,
  `Grass.cs`, `PortOdds.cs`, `PortTargeting.cs`, `PortMinimap.cs`, `PortUiPerf.cs`, `PortCharDisplay.cs`,
  `PortCamera2.cs`, `PortCameraFx.cs`, `PortRawSweep.cs`, `Boot.cs` — audio, music, video, runtime
  systems, rendering/skin fixes and WebGL crash guards.

Comments at the top of each hand-port record the evidence (RVA/VA addresses, what was lost, what the
shipped C++ does). Where the binary would have thrown on a genuinely missing scene/prefab reference
the hand-port logs a diagnostic or guards instead; each such spot is commented.

### Stage D — install, build, test

- `python tools/apply.py` copies `work/ported/**/*.cs` into
  `src/Megabonk/Assets/Scripts/Assembly-CSharp/` (keeping `.meta` GUIDs so scenes/prefabs still
  resolve), copies `work/refs/*.dll` into `Assets/Plugins/` with the `IMAGE_FILE_DLL` PE flag fixed
  (UnityLinker needs it), and copies `src/overrides/Assets/**` into `Assets/`.
- `tools/build-webgl.sh <log-name> [-webglFast]` runs Unity 2023.2.22f1 batchmode
  (`WebPortBuild.Build`), IL2CPP, output `Build/WebGL`, log `work/<log-name>.log`. `WebPortBuild.Configure`
  sets WebGL 2, memory 2048/4096 MB geometric, **threads off**, compression off, stripping disabled,
  `runInBackground = true`, template `PROJECT:Megabonk`.
- `python tools/serve.py 8147` serves `Build/WebGL` with no caching; test at
  `http://localhost:8147/?log&bg` (see README: `?log` → `window.__log`, `?bg` → background stepping
  and `window.__shot()`).

---

## 2. What is done

The port boots past the loading screen into the menu and confirmedly starts runs in the browser.
The newer systems — reconstructed scene tile references, the player skin fix, map generation,
chest flow, shop/upgrades, death/victory flow, the final boss, audio runtime and save persistence —
are hand-ported and QA-audited against the shipped IL2CPP output (`work/qa_report.md`,
`work/qa_report2.md`), but a full played-through browser run is still open (section 4).

| Area | State | Main files |
|---|---|---|
| Decompile + `work/post5` | done | `tools/decompile.sh`, `tools/il2csharp` |
| portfix merge/rename/raw-field/stub pipeline | done, last report 0 errors, 1,488 matched hand-ports in 88 files | `tools/portfix/*`, `tools/refix*.sh` |
| Boot / localization preload | done | `Boot.cs`, `SaveLoad.cs` |
| Main menu, windows, navigation, tooltips | done | `Menu*.cs`, `MenuWindows*.cs`, `MenuUtil2.cs`, `PortMenuJank*.cs`, `PortUiB.cs` |
| Settings (video/audio/controls/language), config save | done | `MenuSettings.cs`, `Core*.cs` (CF*Settings) |
| Character / skin / hat / map selection, shop, unlocks, quests/achievements popups | done | `Menu.cs`, `MenuWindows*.cs`, `Progress.cs`, `PortShop.cs`, `PortUnlockables.cs`, `PortUi*.cs` |
| Steam/Discord/leaderboard windows (browser: offline/failure branches) | done | `MenuSteam.cs`, `MenuUtil2.cs` |
| Input: gameplay + UI via `WebPort`/`WebInput` | done; the Rewired clock is only read when `ReInput.isReady` | `WebPort/WebInput.cs`, `PortInputFix.cs`, `MenuInput.cs`, `Core.cs` (PlayerInput/MyInputManager) |
| Map generation (forest/desert/graveyard/final boss, crypt, portal, tiles, meshes, colliders) | done; tile references resolve to real scene components | `MapGen*.cs`, `PortMapGen4.cs`, `PortOdds.cs`, `PortFlow.cs` |
| Run loading / stage flow (GeneratedMap, FinalBossMap, death, victory, new record) | done | `MapGen*.cs`, `RunStart.cs`, `PortStage.cs`, `PortFlow.cs`, `PortUiB/C.cs` |
| Player: movement, camera, health, stats, XP, inventory, status effects | done | `Player.cs`, `PlayerMovement.cs`, `PortCamera2.cs`, `Core4.cs`, `RunInventory.cs` |
| Player rendering / skin | done; `SetSkin` runs the desktop (shader level ≥ 45) branch with real `Material` writes | `PortPlayerSkin.cs`, `PortPlayerRender.cs`, `PortPlayerRender2.cs`, `PortRender2.cs` |
| Enemies, spawning, summoners, bosses, enemy special attacks, final boss | done | `Enemies.cs`, `PortEnemies.cs`, `PortEnemyAttacks.cs`, `PortFinalBoss.cs`, `RunStart.cs`, `PortCombatFx.cs` |
| Combat, projectiles, items, weapons, passives, tomes, active abilities, pools, targeting | done | `PortProjectilesA/B/C.cs`, `PortItemsA.cs`, `PortPassives.cs`, `PortPoolWiring.cs`, `PortWeaponLoop.cs`, `PortTargeting.cs`, `PortRetroArsenal.cs`, `RunInventory.cs`, `RunFx*.cs` |
| Pickups, chests, pots, shrines, interactables, microwave, gravestone, eggs | done | `PortChest.cs`, `RunPickups*.cs`, `PortMisc.cs`, `PortUiC.cs`, `PortOdds.cs` |
| Shop, upgrades, level-up/banish flow | done | `PortShop.cs`, `PortLevelUp.cs`, `PortUnlockables.cs`, `PortUi*.cs` |
| HUD, minimap, damage numbers, chest opening, input tips, death/victory screens | done | `PortHud*.cs`, `PortMinimap.cs`, `PortDeathFlow.cs`, `PortUiA/B/C.cs`, `RunFx*.cs`, `Core5.cs` |
| Post-processing compatibility (unsupported effects disabled) | done | `PortPostFx.cs`, `PortRender2.cs` |
| Grass rendering (instancing instead of indirect draw) | done | `Grass.cs` |
| Saves (IDBFS flush on every write, PlayerPrefs included) | done | `PortSavePersist.cs`, `PortSave2.cs`, template |
| Buffering video | done | `PortVideo.cs`, `StreamingAssets/Buffering3.webm` |
| Shaders rebuilt for WebGL/GLES3 | done | `src/overrides/Shaders/*` (checked with `tools/shadercheck.sh`) |
| Audio runtime (music tracks, stage start, SFX, mixer parameters) | hand-ported, in-browser output unverified | `PortAudio.cs`, `PortMusic.cs`, `PortMiscRuntime.cs` |

---

## 3. Known deviations of the WebGL port

Everything the port changes relative to the recovered desktop code, and why.

| What | Deviation | Why / where |
|---|---|---|
| **Rewired** | Rewired is not used at runtime. `WebPort/WebInput.cs` is a static replacement that maps the game's default Rewired actions/axes (read from the Rewired data in `MainMenu.unity`) onto Unity `Input` key codes: Interact `E`, Jump `Space`, Slide `LeftControl` **and `LeftShift`**, Aim `Mouse1`, QuickReset `R`, MapOverlay `Tab`, UISubmit `E/Space/Return`, UICancel/UIAbort `Escape`; axes WASD / mouse / arrows. On every scene load `WebInput.UseUnityUiInput()` swaps the `EventSystem`'s Rewired input module for Unity's `StandaloneInputModule` (the scenes' `RewiredEventSystem`/`RewiredStandaloneInputModule` are otherwise inert). Rewired's UI-input and glyph/TMP code paths that the menus call are hand-ported from disassembly (`MenuInput.cs`, `MenuGlyphs.cs`, `PortRewiredGlyphs*.cs`). `PortInputFix.cs` hand-ports `MyInputManager.Update` so the mouse-idle clock reads `ReInput.time` only when `ReInput.isReady` and otherwise uses `Time.unscaledTimeAsDouble`; the recovered body threw on every mouse move. `WebInputProbe.cs` is a temporary per-second EventSystem/mouse diagnostic. | `Rewired_Core.dll` is present as a metadata shell only; no native Rewired input backend exists in this build and `ReInput` is never initialised. **Addition:** Left Shift also slides because `Ctrl+W` closes the browser tab. |
| **MK.Toon plugin** | `MK.Toon.dll` in `Assets/Plugins/` is a **metadata shell**: `MK.Toon.Properties..cctor` is a bare `ret`, so every static property object is null. `WebPort/MKToonInit.cs` runs `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]` and rebuilds every non-const static field of `MK.Toon.Properties` by reflection (constructor via `MK.Toon.Uniform`, or uninitialised instance). `PortPlayerRender.cs` / `PortPlayerRender2.cs` guard the property writes that would otherwise NRE after `renderer.materials` and keep the real `Material` calls (`EnableKeyword`) running. `PortPlayerSkin.cs` replaces `PlayerRenderer.SetSkin`: WebGL reports a shader level below 45, so the recovered body takes its `< 45` branch and writes `_MainTex`/`_Color`, which the MK.Toon albedo does not read — the skin fix runs the desktop `>= 45` branch as real `Material` writes (`_AlbedoMap`, `_AlbedoColor`, `_EmissionColor`/`_EmissionMap`, `_GoochDarkColor`, `_IndirectFade`, render-face/outline/vertex-animation keywords) so the player is not left solid blue from `m_player_preset.mat`. MK Toon shaders are replaced by working GLES-compatible files in `src/overrides/Shaders/` (`MKToon.cginc`, `MKToon.sub`, `MKToonOutline.sub`, ...). The property setters themselves are shells, so custom toon parameters do not change through them. | Plugin could not be recovered as behaviour for WebGL; null statics crashed `PlayerRenderer` and status-effect colouring, and the shader-level branch is the reason the fox rendered blue. |
| **Scene references** | `MainMenu.unity`, `GeneratedMap.unity` and `FinalBossMap.unity` in `src/Megabonk/Assets/Scenes/` have had serialized object references **reconstructed from the prefabs / `.meta` GUIDs** where the export left broken or missing bindings (camera targets, HUD/Canvas roots, `MusicController.musicSource`, `DataManager.unsortedMusic` track arrays, etc.). The run scene's `MapGenerationController.proceduralTileGeneration` / `RandomTileObjects` now point at the scene's own tile components (the tile prefab instances are serialized in `GeneratedMap.unity`), and the flattened `Outline (Missing Prefab)` UI wrapper was removed from all three scenes with its Header/Content/Footer children reparented (`work/fix_outline.py`; no Outline prefab exists in the export). The scenes are the source of truth in `src/Megabonk` and are edited directly, not regenerated by `apply.py`. Build scene order: `BootScene`, `MainMenu`, `GeneratedMap`, `LoadingScreen`, `FinalBossMap`. | AssetRipper export lost several scene-level references that only exist as serialized fields. |
| **Buffering video** | The embedded `VideoClip` `Assets/VideoClip/Buffering3.webm` cannot be decoded by the WebGL player. `src/overrides/Assets/StreamingAssets/Buffering3.webm` is copied into the build; `AlwaysUi.Awake` (`PortVideo.cs`) under `UNITY_WEBGL && !UNITY_EDITOR` drops the clip, sets `VideoPlayer.source = VideoSource.Url`, points `url` at the file under `StreamingAssets`, mutes it (`VideoAudioOutputMode.None`, so autoplay is allowed), loops it, and disables the RawImages showing its RenderTexture if it fails to prepare within 2 s. | WebGL has no embedded VideoClip decoder. |
| **Saves / persistence** | `Application.persistentDataPath` is an Emscripten IDBFS mount; writes only reach IndexedDB on `FS.syncfs()`, which Unity calls on quit (a browser reload never quits). `PortSavePersist.cs` declares `[DllImport("__Internal")] JS_FileSystem_Sync()` (already exported by the engine runtime, see `Build/WebGL/Build/WebGL.framework.js`) and `SaveManager.SaveTemp` calls it after the original `.tmp` → flush → `File.Replace/Move` sequence. `PhotosensWarning.Confirm` saves the config immediately for the same reason. `PortSave2.cs` covers the remaining write paths: `SaveManager.Load` flushes after the `PlayerPrefs.Save()` that stores `saves_last_steamid`, and `ConfigWarning` syncs after deleting a corrupt config. The WebGL template sets `config.autoSyncPersistentDataPath = true` for every other write. | No real filesystem, no quit hook in the browser. |
| **Grass** | `GrassChunkManager` (`Grass.cs`) no longer draws all blades with one indirect call from a `StructuredBuffer`; each chunk keeps its matrices and renders with ordinary instancing (`Graphics.DrawMeshInstanced`, batches of 500). | WebGL2 has neither `GraphicsBuffer`/indirect draw nor compute; same visual result. |
| **Shaders** | Every custom shader that AssetRipper exported as a dummy stub (or that did not compile for GLES3) is replaced by a reconstructed shader in `src/overrides/Shaders/` (`Archanor VFX_Retro Arsenal_*`, `Custom_*`, `IL3DN_WaterOptimized`, `Kaima_Depth_ForceField`, `MKToon.*`, `TerrainOutline.sub`, `ToonTerrain.cginc`, `Toon_Lit Tri Planar *`, `Projector_*`, `Skybox_Cubemap Extended`, `Sprites_Diffuse Emit`, `UI_*`, `Unlit_*`, `outlinefill/outlinemask`, ...). They keep the shipped shader names and property blocks and are compiled for WebGL by `tools/shadercheck.sh`. | Recovered compiled shaders could not be exported; GLES3 needs compatible code. |
| **Post-processing** | `PortPostFx.cs` audits the recovered `PP.asset` / `PPMenu.asset` profiles and adjusts the run/menu post-processing for WebGL, with the `PPController` members hand-ported. Effects whose shaders cannot run on WebGL2/GLES3 are switched off when a scene loads — ScreenSpaceReflections, MultiScaleVO (the default AO mode), DepthOfField, temporal AA and the debug histogram/vectorscope overlays — while Bloom, Vignette, ScalableAO, MotionBlur, ColorGrading and LensDistortion stay as shipped. A missing `PP` profile reference is repaired with a fallback profile; `PortRender2.cs` guards the run camera's post-processing layer and MSAA setting. | Some PP effects/paths are desktop-only or were lost in export. |
| **WebGL player / template** | `WebPortBuild.Configure` overrides the recovered desktop player settings: IL2CPP, WebGL 2, 2048/4096 MB initial/max memory (legacy `memorySize` is ignored by the 2023.2 linker), threads off, compression off, stripping disabled, `runInBackground`, `PROJECT:Megabonk` template with a full-viewport canvas instead of Unity's default, `autoSyncPersistentDataPath`, and the `?log` / `?bg` test hooks. `-webglFast` switches to `BuildTimes` + `OptimizeSize` + embedded symbols for quick test builds. | The project was authored for a Windows desktop build; no WebGL settings existed. |
| **No domain reload** | `PortPlayerInit.cs` hand-ports `PlayerMovement.Awake/Initialize` and related init so stale statics (`PlayerMovement.Instance`, etc.) do not survive a scene reload and block re-initialisation. | WebGL keeps statics for the whole page session. |
| **Property accessors / pipeline limits** | `portfix` matches methods and constructors only, so `get_`/`set_` accessors stay decompiled or stubbed (`RewiredStandaloneInputModule.defaultInputSource`, `isMouseSupported`, `UnityInputSource.screenPosition` / `screenPositionDelta`, `UnityUITextMeshProGlyphHelper.tagHandlers`, ...); the ones the game needs are bypassed with prefixed private helpers in `MenuInput.cs`. Hand-ports are keyed by `namespace.Type.Member(paramTypes)`, so two files declaring the same member silently collapse to the alphabetically-last file (`work/dup_report.md`; the Dup2 pass cut the divergent groups from 70 to 43). Generic arity is dropped from the key, which is why `Rewired.Glyphs.GlyphSet.EntryBase<T>.GetValue` cannot be ported and `SpriteGlyphSet.Entry.GetValue()` is the one `HAND-PORT WITH NO MATCHING MEMBER` line. | Pipeline design limit, not a decompiler loss. |
| **Stubbed members** | 155 of 8,977 members with bodies are logging stubs (`WebPort.NotPorted.Hit`) in the last report, plus 4 that compile but contain an unresolved native access that throws if reached (`work/report/stubbed.txt`, `work/report/unresolved-native.txt`). 150 of the 155 are Rewired types that only matter with a live Rewired runtime (user data stores, glyph/TMP helpers, pointer input module); the 5 others are `ToolTipsText.add/remove_OnHoverOnLinkEvent`, `MapSelectionUi.OnTierSelected(SelectionGroupToggleSingleButton)` and `MeshSettings.get_meshWorldSize` / `get_numVertsPerLine` (nothing references `MeshSettings`). | The decompiler could not produce a compiling body. |
| **Audio runtime** | `PortAudio.cs` hand-ports `LowpassController`, `RandomSfx`, `PlayerSfxs` and `AudioManager`; `PortMusic.cs` / `PortMiscRuntime.cs` the `MusicController` and `MusicUtility` track selection. The mixer's parameters are serialized under obfuscated names (`OtWVUHN` = MasterVolume, `mposwoH` = MusicVolume, `SOprRTH` = AmbienceVolume, `utmllUH` = GameSfxVolume, `jlWLTVH` = UiVolume, plus the three lowpass GUIDs), while the game passes plain names, so `Au_SetMixerParam` tries the plain name and falls back to the recovered one. Null guards replace dereferences of unbound scene references (an audio `Update` must not kill the frame loop), and missing music data logs a one-shot `[Mu]` warning instead of an NRE. | Stand-ins: the mixer-name bridge is new logic, not recovered code; WebGL autoplay is handled by Unity's audio backend, and AudioMixer DSP effects may fail to instantiate on WebGL (groups still attenuate). |
| **Minimap crash guard** | `PortMinimap.cs` adds an `OnEnable` that the shipped class does not have: it drops null entries and an empty `directionLetters` array, because the shipped scenes leave that array empty and the recovered rotation loop dereferences every entry. The guarded `OnRotationUpdated` copy in that file is currently shadowed by the unguarded duplicate in `PortUiA.cs` (portfix keeps the alphabetically-last file), so the guard only matters once that duplicate is removed. | Web-port crash mitigation, not recovered behaviour. |

---

## 4. Remaining work

1. **Browser verification of a full run.** The menu and run start are confirmed in the browser; the
   systems listed in section 2 are ported and QA-audited but the whole run still has to be played
   through with `?log&bg` and `window.__log` / `window.__shot()`:
   - boot → photosensitivity warning → main menu → settings → character/skin/map select → start run;
   - map generation for each stage (forest, desert, graveyard/crypt, final boss), portal arrival, HUD;
   - combat: every weapon/projectile family, items, tomes, passives, active abilities, enemy special
     attacks and bosses, chests/pots/shrines/interactables;
   - chest → reward window → banish, level-up picker → upgrade shop/banish, `EncounterWindows`
     auto-select;
   - stage clear / boss kill → next stage, death → death screen → retry, final boss kill →
     victory → new record, transition back to menu;
   - save round-trip: progress/config/PlayerPrefs written, page reload, data still present
     (IndexedDB), save slots/leaderboards offline branches;
   - watch for new `[NotPorted]` lines, `[Mu]` / `[Vd]` / `[Pfx]` / `[WebInput]` warnings and
     unhandled exceptions.
2. **Audio in the built player.** The runtime is hand-ported (`PortAudio.cs`: `LowpassController`,
   `RandomSfx`, `PlayerSfxs`, `AudioManager`; `PortMusic.cs` / `PortMiscRuntime.cs`: `MusicController`,
   `MusicUtility.GetTracks*`/`GetMusicTrackToPlay`) and the recovered `AudioClip`/`AudioMixer` assets
   are in the project (the AssetRipper `AudioMixerPostprocessor` restores mixer effect parameter GUIDs
   at import). Still open: verify WebGL audio actually plays (browser autoplay policy needs a user
   gesture), SFX one-shots and the volume sliders through the `Au_SetMixerParam` name bridge, music
   track selection / intro→loop transitions / cross-fades, audio mixer groups, and whether the
   `LowpassController` DSP effect instantiates on WebGL at all. Audio is not yet verified in the
   built player.
3. **Remaining Rewired stubs.** `PortRewiredGlyphs.cs` / `PortRewiredGlyphs2.cs` / `MenuGlyphs.cs`
   cover the glyph/TMP data-manipulation members that do not need the Rewired runtime, but:
   - property accessors (`get_`/`set_`) are not matched by the hand-port pipeline and stay stubbed
     (`RewiredStandaloneInputModule.defaultInputSource`, `isMouseSupported`,
     `UnityInputSource.screenPosition` / `screenPositionDelta` are bypassed with private helpers in
     `MenuInput.cs`; `UnityUITextMeshProGlyphHelper.tagHandlers` and others stay stubbed);
   - `Rewired.Glyphs.GlyphSet.EntryBase<TValue>.GetValue` is skipped (generic arity collision) and
     `SpriteGlyphSet.Entry.GetValue()` is currently the one `HAND-PORT WITH NO MATCHING MEMBER`;
   - `ReInput` is never ready, so controller glyphs, key rebinding/`InputSettingNew` and
     `InputTipUi` should be checked in the browser and any remaining throwing/empty glyph display
     hand-ported or guarded;
   - the 5 non-Rewired stubs (`ToolTipsText.add/remove_OnHoverOnLinkEvent`,
     `MapSelectionUi.OnTierSelected`, `MeshSettings.get_*`) need a hand-port only if the browser
     shows the tooltip hover-link or map-tier UI failing.
4. **Duplicate hand-port groups.** After the Dup2 pass 43 groups remain in `work/dup_report.md`; the
   divergent ones (`ItemInventory`, `RunUnlockables`, `PlayerStatusEffects`, `TomeInventory`,
   `WeaponInventory`, `WeaponBase.Upgrade`, the projectile `HitEnemy` family, `PlayerRenderer.SetSkin`)
   still need a per-copy disassembly comparison before one copy is deleted, and the dead
   `PortMinimap.OnRotationUpdated` copy should go or the active `PortUiA.cs` copy should get the guard.
5. **QA coverage gaps.** `work/qa_report.md` and `work/qa_report2.md` verify ~130 sampled members with
   no functional mismatch (the one confirmed finding, an extra `Debug.Log("Testing map")` in
   `PortMapGen4.Awake`, has since been removed). Still undiffed: ~20 members of `PortCombatFx.cs`,
   `PortProjectilesA.cs` lines 521-1059, `PortProjectilesB.cs` 167-462, `PortProjectilesC.cs`
   161-432, parts of the menu-jank files, and `MapGenerationController.GenerateMap` /
   `RandomObjectPlacer.Generate`.
6. **Keep the trees in sync.** After each refix, promote verified output from `work/ported_next` to
   `work/ported` before running `apply.py`; review `work/report/stubbed.txt` and
   `work/report/unresolved-native.txt` for members that became reachable and need a hand-port.
7. **Performance / polish.** Frame rate in the built player (grass instancing, UI rebuilds, post
   processing), shader variants (`tools/shadercheck.sh`), and any visual differences found during
   the full-run pass.
