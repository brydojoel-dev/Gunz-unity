# Plan — Gunz fresh restart in Unity

## Milestones

### M0 — Setup (1 day, capable machine / cloud)
- Unity ID created by the user (free, Personal).
- Unity 6.3 LTS (6000.3.30f1) + Android Build Support installed (PC) or cloud build
  configured (Unity Build Automation / GameCI — see `BUILD_ROUTES.md`).
- Project opened in Unity, URP set up, package `com.lildog.gunz`, portrait orientation.
- Quaternius base FBX + MCO outfits + hairstyles imported, Humanoid avatar configured.
- Cloud build goes green on an empty scene (proves the pipeline before any game code).

### M1 — Prototype APK (1–2 weeks)
- 1 character (Regular female, clan-mix outfit) on the naked base mesh, fully clothed.
- Duel Hall map: floor, walls/bounds, pillars (r 2.0/2.3, h 11 m).
- Movement: speed 7.3, dash 23 m/s 0.23 s, jump vy 12.4, gravity 24/31, coyote 0.12 s.
- Camera: arm 3.40 m, over-the-shoulder, FOV 58, aim lock always ON, no FOV change.
- Touch controls (web layout, proven): stick bottom-left 118 px, SHOOT 82, SLASH 66,
  JUMP 64, DASH 60, BLOCK/FLIP 56; hold SHOOT/SLASH + swipe aims; custom mapping saves.
- 1 bot, basic K-style movement, HP 175.
- **Deliverable: M1 prototype APK.** One character, one map, movement + controls +
  aim lock. Not a full game. User tests on his real S24 Ultra before M2 starts.

### M2 — Combat (2–3 weeks)
- All 13 macros (see `SPECS.md`), new move cancels active macro, no Butterfly fly.
- Weapons: golden sword, Breaker SG1/SG2 6×5, Revolver; one weapon out at a time.
- Duel rotation: 4 players, 1v1, winner stays, loser sits/waits, adjustable rounds 1–5.
- Bot AI: K-style, wall climb, burst fire with predictive lead, HP 175/185/210.
- Sound: layered gunshots, blade, block/parry, hit, reload, footsteps, ambient.

### M3 — Full game (3–4 weeks)
- All screens: Lobby / Mode Select / Store / Options, separate, not piled up.
- Store: full premium inventory (see `SHOP.md`), preview on male + female base,
  scrollable, selectable, saves chosen outfit.
- Maps: large detailed Town + Duel Hall + Arena / Rooftops; proper walls/bounds.
- Modes: Duel, Clan War 4v4 first to 4, TDM, TGLAD, local 2P Versus.
- All premium sets recreated (see `SHOP.md`), each distinct, textured, full coverage.
- No quest mode. No copied original files.

### M4 — Polish (ongoing)
- Real S24 Ultra test after every milestone. Simulated PASS is not playable —
  his phone verdict is the bar, as the Godot v1.15–v1.22 history proved.
- Fix what the phone shows: character size in frame, stance (never T-pose),
  tearing, HUD overlap, outfit skin gaps.

## Honest timeline

M0–M1 is the only near-term deliverable. M1–M3 is **6–9 weeks of work**, not a patch.
There is no playable game until M1 lands — the Godot game was deleted at the user's
request on 2026-12-05, so there is nothing to fall back to.

## Install summary (this VM)

- Unity: not installed. RAM 215 MB free / 332 MB available (7.7 GB total). No GPU.
- **Do not build locally here.** Cloud build only (see `BUILD_ROUTES.md`).
