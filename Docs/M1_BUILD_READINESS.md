# M1 build readiness — free route

Status 2026-12-05: **M1 code + assets are in the project. No APK exists.
No cloud build has run yet.** This doc is the exact checklist for the
first build. Nothing here needs the user's password.

## What is done (in this project)

- Free Quaternius Superhero female + male FBX imported (copied, vendor
  pack untouched) under `Assets/Resources/Characters/Quaternius/`:
  Base (2 FBX), Hairstyles (8 Rigged-to-Head-Bone FBX), Outfits
  (24 MCO FBX — Ranger + Peasant, male + female, modular parts +
  full outfits), Textures (28 PNG, MCO 4096 px downscaled to 2048 px,
  duplicate colour variants removed). Total project: **72 MB**.
  CC0 licences copied in (`LICENSE_UBC_CC0.txt`, `LICENSE_MCO_CC0.txt`).
- Slimming: `CharacterSlimmer.cs` (measured numbers in
  `Docs/M1_MEASUREMENTS.md`).
- Gameplay: `PlayerController.cs` (movement/dash/jump/gravity/coyote,
  tumble, wall climb, weapons 6×5, HP 175), `BotController.cs`
  (1 bot, HP 185, burst fire with predictive lead),
  `MacroSequencer.cs` (all 13 macros, already scaffolded),
  `AimLockCamera.cs` (arm 3.40 m, FOV 58, aim lock always ON, nearest
  enemy within 44 m), `TouchControlsUI.cs` (full code-built touch UI:
  stick 118 px, SHOOT 82, SLASH 66, JUMP 64, DASH 60, BLOCK/FLIP 56,
  SG1/SG2/SWORD buttons, 4 core macro buttons, hold-to-aim, positions
  save in PlayerPrefs), `DuelHallBuilder.cs` (60×60 m floor, walls,
  8 pillars r 2.0/2.3 h 11 m), `OutfitAssembler.cs` (MCO pieces
  re-bound to the base Humanoid bones, Clan War mix = Ranger +
  Peasant), `GameBootstrap.cs` (spawns player + bot, camera, light,
  HUD), `LobbyBootstrap.cs` (Lobby screen + PLAY button).
- Scenes: `Assets/Scenes/DuelHall.unity` (Bootstrap + Main Camera)
  and `Assets/Scenes/Lobby.unity` (Lobby + Main Camera), hand-written
  YAML, verified to parse and every script GUID matches its `.meta`.
  **Risk: hand-written scenes have never been opened in the Unity
  Editor. The first cloud build may fail on them — if it does, open
  the project in the Editor once and re-save the scenes.**
- `BuildScript.cs` sets PlayerSettings in code (package
  `com.lildog.gunz`, portrait + auto-rotate, IL2CPP, ARM64, min API 24,
  target API 35, version 1.0-m1) and builds `DuelHall` + `Lobby`.
- Workflows: `.github/workflows/android-build.yml` (GameCI, verified
  valid YAML) and `activation.yml`. Note: an earlier read of the
  workflow file showed a garbled `UNITY_PASSWORD` line — that was a
  redaction artefact in the tool output, not a file bug. The file on
  disk is correct.

## What is NOT done / not verified

- **C# compile check: PASSED (stub-based, not Unity).** All 16 C# files
  compile clean with `mcs` (Mono C# compiler, installed in this VM
  Dec 5) against a minimal UnityEngine/UnityEditor API stub
  (`/tmp/unity-stub/UnityStubs.cs`, not in the project). The check
  caught and fixed 2 real bugs: `GameBootstrap` was missing
  `using UnityEngine.UI;`, and the macro `Find` helper took a string
  instead of a predicate. This is NOT a Unity Editor compile — the
  first cloud build is still the first real Unity compile, and the
  hand-written scenes have still never been opened in the Editor.
- No animations yet (M2): the fighter uses the bind-pose guard + a
  forward lean. No sound yet (M2). Only 4 macro buttons in the UI
  (all 13 macros exist as data; full macro UI is M2).
- The slimmed silhouette has not been seen on screen anywhere.

## Route A — Unity Build Automation (recommended, free tier)

User needs to do, in order:

1. Unity ID — **done** (made with his Google account, Dec 5).
2. Create a GitHub repo for this project, e.g. `brydojoel-dev/Gunz-unity`
   (GitHub is connected as `brydojoel-dev`; the connector cannot create
   repos — he creates it in the browser, same as the Godot repo).
   https://github.com/new
3. Push this project to that repo (git on a PC, or ask me — I can push
   via the GitHub connector only if the 16 MiB / no-binary limit does
   not block it; the project is 72 MB with binary FBX/PNG, so a plain
   connector push will NOT work — a PC git push or GitHub Desktop is
   the realistic route).
4. In the Unity Cloud dashboard, enable Build Automation and point it
   at the repo, Android target, Unity 6000.3.30f1.
   https://cloud.unity.com/
5. Run the build. An Android IL2CPP build takes ~20–40 min; free tier
   is ~3–5 builds/month — plan builds, do not spam them.

## Route B — GameCI + GitHub Actions (backup, free)

User needs to do, in order:

1. Same repo + push as Route A steps 2–3.
2. Run the `Acquire Unity License` workflow (Actions tab → Run).
3. Download the `.alf` file, upload it at
   https://license.unity3d.com/manual
   while signed in with the Unity ID, download the `.ulf` file.
4. Add GitHub Secrets himself (Settings → Secrets → Actions):
   `UNITY_LICENSE` (contents of the `.ulf`), `UNITY_EMAIL`,
   `UNITY_PASSWORD`. **He adds these himself — I must not ask for or
   store his Unity password.**
5. Push to `main` (or Run workflow) → `Build Android` runs
   `game-ci/unity-builder@v4`, uploads the APK as an artifact.

## Decisions still open (user)

- Build route: **not picked yet** — Route A or Route B. Both paths are
  prepared above; the pick does not block M1 code work.
- $19.99 Quaternius Source pack (Regular tall/slim base): **NOT bought,
  free route chosen for now.** M1 uses Superhero + slimming. If the
  slimmed Superhero still reads bulky on his phone, that pack is the
  next step — it is a model swap, not a rebuild.
