# Unity install — PC route

Use this on a PC with 16 GB RAM. Do NOT attempt it in the current VM (215 MB free RAM).

## 1. Unity ID

- Go to https://unity.com/ and create a Unity ID (free). The user must do this himself —
  I cannot create an account for him, and I must not use his password.
- Unity Personal is free under US$200k revenue/funding (trailing 12 months).

## 2. Unity Hub

- Download Unity Hub from https://unity.com/download (Hub 3.22.4, ~184 MB Windows).
- Sign in with the Unity ID.

## 3. Install the Editor

- Hub → Installs → Install Editor → Official releases → **Unity 6.3 LTS (6000.3.30f1)**.
- Modules: **Android Build Support** (includes OpenJDK, Android SDK, NDK, CMake —
  ~3.7 GB download, ~10.5 GB installed on top of the ~4.6 GB editor).
- Or from the command line (Hub CLI, GA Nov 2026): `unity install lts -m android`

## 4. Open this project

- Hub → Projects → Open → select `gunz-unity-fresh/`.
- Unity will import packages (URP, Input System) from `Packages/manifest.json`.
- Import the Quaternius base: `Assets/Art/Characters/` — Superhero FBX first (on disk),
  Regular FBX when the Source pack is bought. Set Rig → Humanoid, Avatar Definition →
  Create From This Model.
- Import MCO Fantasy outfits the same way (FBX (Unity) exports).

## 5. Build an APK (PC)

- File → Build Settings → Android → Switch Platform.
- Player Settings: package `com.lildog.gunz`, IL2CPP, ARM64, API 36 target (API 35
  acceptable for sideload), portrait orientation, URP.
- Build → APK. Sign with a debug keystore for testing (fresh install — will NOT
  update over the old Godot APK).

## 6. Cloud build instead (recommended)

See `BUILD_ROUTES.md` — no PC Editor needed once the project is in GitHub and the
Unity ID / licence is set up.
