# Gunz — Fresh Restart in Unity

**Status: SCAFFOLD ONLY. No APK exists yet. Do not promise one until a cloud build succeeds.**

Restarted fresh on 2026-12-05 at the user's request ("Restart gunz but start fresh" / "Use Unity").
Nothing was restored from the deleted Godot project (v1.0–v1.22, in trash, 30-day recovery)
and nothing was copied from the old `gunz-unity` scaffold (also in trash). This is a new
project, new code, written from the specs in `Docs/SPECS.md`.

Target: a recreation of **Gunz: The Duel** — slim classic Gunz fighters like
Whiplash GunZ (https://gunz.sigr.io/), mature, tall/slim, detailed textured outfits.
NOT childish, NOT dwarf-like, NOT bulky Warcraft-like, NOT T-pose, NOT huge in frame.
Reference images: `~/workspace/user/files/3624_0_pahl.jpg`, `3623_1_w2hf.jpg`,
`3622_2_x11b.jpg`, `3622_1_a5t7.jpg`, `3623_2_b59b.jpg`.

## Engine

- **Unity 6.3 LTS — 6000.3.30f1** (released 2026-12-03; supported until 2027-12-04,
  extended LTS to 2028-12-04). 6.0 LTS is end-of-support (Oct 2026) — do not use it.
- Render pipeline: **URP** (mobile-friendly)
- Language: C#, scripting backend **IL2CPP**, target **ARM64**
- Package: `com.lildog.gunz` (same name as the Godot APK, different signer — a Unity
  build will NOT install as an update over the Godot APK; it is a fresh install)
- Target API: **API 36 (Android 16)** for new Google Play apps from 2026-08-31;
  for a sideloaded APK, API 35 is acceptable. Build an **AAB for Play, APK for sideload**.

## Why there is no local build

Re-verified 2026-12-05 in this VM:

| Check | Result |
|---|---|
| Unity installed? | No — no `unity` / `unityhub` / Editor anywhere |
| RAM | 7.7 GB total, **215 MB free / 332 MB available**, 1 GB swap (344 MB used) |
| CPU | 4 vCPU listed, 1.5 shared CPUs; Unity Editor minimum 8 GB RAM (16 GB recommended) |
| GPU | None — no `/dev/dri`, no Vulkan/OpenGL GPU |
| Disk | 141 GB free — fine |
| OS | Ubuntu 24.04.5 LTS — supported by Unity 6.3 |
| Editor download | ~4.6 GB Linux editor + ~3.7 GB Android Build Support (SDK/NDK/OpenJDK) — **not downloaded**; RAM fails first |

**Verdict: Unity cannot be built reliably in this VM. Do not attempt a local Editor
install here — it will OOM / swap-thrash.**

## The real build route: cloud

See `Docs/BUILD_ROUTES.md`. Recommended: **Unity Build Automation (free tier)** first,
**GameCI + GitHub Actions** second. Both need a Unity ID owned by the user — I cannot
create one for him, and I must not use his password.

- Unity Build Automation free tier (Mar 2026 DevOps change): 2 concurrent build units,
  200 Windows (Micro) + 100 Linux (Micro) + 100 Mac (Standard) build minutes/month,
  25 GB storage/org/month, 100 GB egress/month. Overages are pay-as-you-go.
- Unity Personal is free under US$200k revenue/funding (trailing 12 months).
  No credit card required for Personal (per Unity pricing pages, checked Dec 2026).

## Character base — decision (free route, Dec 5 evening)

- **User decision: GO THE FREE ROUTE for now.** Free Quaternius
  Superhero male/female base (already on disk, CC0), NOT the $19.99
  Regular Source pack. See `Docs/M1_MEASUREMENTS.md` for the measured
  numbers and `Assets/Scripts/CharacterSlimmer.cs` for the slimming
  (head 0.85× wide, neck 1.25×, legs +10% long → ~1:7.9 head ratio,
  51.7% leg share). When/if Regular is bought, drop it in and delete
  `CharacterSlimmer.cs` — same rig, same outfits, same animations.
- Unity ID: **made by the user, with his Google account (Dec 5).**
  Do NOT ask for his password.
- Build route: **not picked yet** — Route A (Unity Build Automation)
  or Route B (GameCI). Both prepared in `Docs/M1_BUILD_READINESS.md`.
- **M1 status (Dec 5): code + assets in the project, no APK yet, no
  cloud build run yet, C# not yet compiled (no compiler in this VM).
  See `Docs/M1_BUILD_READINESS.md`.**

- **Start with Quaternius Universal Base Characters + MCO Fantasy, CC0, already on disk**
  (`~/workspace/vendor/quaternius/`, 708 MB, Unity FBX exports natively).
  Superhero Female FBX + Ranger/Peasant MCO outfits + Humanoid bone-scale slimming
  ported from the Godot v1.19–v1.22 numbers.
- **Pick (Dec 5 update — "Base it off that"):** the base is the naked male + female
  base mesh. **Winner: Quaternius Regular (tall/slim adult)** — see
  `Docs/CHARACTER_BASE.md` for the full comparison (Blender Studio CC0, RenderHub
  Arellah / VTR3D Extended Use, CGTrader Royalty Free all evaluated and rejected as
  the base). Interim M1 starts on Superhero + slimming; swap to Regular when the
  Source pack is bought. **Teen proportion is NOT used. Adult only.**
- **Honest limit:** the free Standard tier is only Superhero male + female.
  Superhero Female (1.775 m, head 0.178 m wide vs 0.309 m chest) is where the
  "brutal Warcraft" bulk came from. In Unity the fix is easier (Humanoid bone
  scaling, real URP materials/shaders, no MToon, no SubViewport tearing hack),
  but it is still the same base unless the Regular tall/slim base is bought.
- **Regular tall/slim base = Quaternius Source pack, US$19.99 — NOT bought.
  Do NOT buy without the user's explicit approval.**
- Alternatives checked and rejected as the base: VRoid/UniVRM (same young look
  that failed in Godot), Mixamo (needs Adobe ID, wrong look), Meshy AI community
  models (CC0 claim but AI-generated, inconsistent rigs, no swappable outfits,
  provenance unclear — do not use as the base), Low Poly Girl (low-poly, wrong look).
- **Do NOT promise the Whiplash look from this base.** Whiplash uses original
  GunZ models, which are not in its MIT repo and are not available to copy.
  No copyrighted original GunZ files, no Whiplash assets.

## What is in this scaffold

```
gunz-unity-fresh/
  README.md                  this file
  Docs/
    PLAN.md                  milestones + honest timeline
    SPECS.md                 full game spec (constants, macros, modes, maps, outfits)
    UNITY_INSTALL.md         PC install steps (Hub → Unity ID → 6.3 LTS + Android)
    BUILD_ROUTES.md          cloud build routes, accounts/secrets needed
    CHARACTER_BASE.md        character decision, slimming numbers, alternatives
    SHOP.md                  full premium shop inventory (23 sets + individual items)
  ProjectSettings/
    ProjectVersion.txt       m_EditorVersion: 6000.3.30f1
  Packages/manifest.json     URP + Input System packages
  Assets/
    Scripts/
      GameConstants.cs       movement / camera / HP / weapon constants
      MacroSequencer.cs      all 13 K-style macros as data + sequencer
      TouchControls.cs       touch layout constants + hold-to-aim (stub)
      AimLockCamera.cs       camera arm 3.40 m, FOV 58, aim lock always ON (stub)
      BuildScript.cs         -executeMethod entry point for CI builds
    Scenes/  Prefabs/  Art/Characters/   (M1: DuelHall.unity + Lobby.unity
    added, hand-written — see Docs/M1_BUILD_READINESS.md for the risk)
  .github/workflows/
    activation.yml           GameCI: request .alf activation file
    android-build.yml        GameCI: build Android APK/AAB on push
  .gitignore
```

All C# here is design reference / CI scaffolding. **It is not a buildable game yet.**
No scenes, no imported models, no animations, no APK.

## Milestones (see Docs/PLAN.md)

| Milestone | What | Effort |
|---|---|---|
| M0 Setup | Unity 6.3 LTS + Android, URP, licence, Quaternius FBX imported, cloud build green | 1 day, capable machine / cloud |
| M1 Prototype APK | 1 character, Duel Hall, movement + camera + touch + aim lock, 1 bot | 1–2 weeks |
| M2 Combat | All 13 macros, weapons, Duel rotation, bot AI | +2–3 weeks |
| M3 Full game | All screens/maps/outfits/modes, local 2P Versus | +3–4 weeks |
| M4 Polish | Real S24 Ultra test, fix what the phone shows | ongoing |

First deliverable is the **M1 prototype APK** — one character, one map, movement +
controls + aim lock. Not a full game.

## Decisions needed from the user (before M0)

1. **Unity ID** — he must create one (free, at unity.com). I cannot create it for him.
   **DONE Dec 5 — made with his Google account.**
2. **Build route** — Unity Build Automation (recommended, easiest) or GameCI/GitHub Actions?
   **NOT PICKED YET — both prepared, see `Docs/M1_BUILD_READINESS.md`.**
3. **$19.99 Quaternius Source pack** (Regular tall/slim base) — buy, or start with free Superhero base + slimming?
   **FREE ROUTE chosen Dec 5 — Superhero + slimming for M1.**
4. Keep the Godot APK as the playable game until Unity M1 lands? (There is no Godot
   game anymore — it was deleted at his request on 2026-12-05. So: nothing playable
   until Unity M1 lands.)
