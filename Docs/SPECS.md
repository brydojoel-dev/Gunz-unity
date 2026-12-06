# Specs — Gunz fresh restart in Unity

Ported from the user's stated preferences (not from Godot code — nothing was restored).

## Core

- Third-person 3D, phone APK, portrait / auto-rotate, movement first.
- Package `com.lildog.gunz`, Unity 6.3 LTS (6000.3.30f1), URP, C#, IL2CPP, ARM64.
- No quest mode. No copied original MAIET / ijji / Aeria files.

## Movement (verbatim numbers)

- Walk speed 7.3 m/s; dash 23 m/s for 0.23 s; jump vy 12.4; gravity 24 (rising) / 31 (falling); coyote time 0.12 s.
- Tumbling with shotgun out, gun stays in hand (tumble replaces dash with SG out).
- Wall climb for bots and player (K-style).

## Camera

- Arm 3.40 m, over-the-shoulder, shoulder height, character's back always to camera,
  never leaves sight, facing camera-forward.
- FOV 58 (saved option 50–70, default 58). **Aim lock is always ON and never changes FOV.**
- Character must NOT fill the frame — slim fighter, full body visible, feet on floor.

## Touch controls (web layout — user said web controls were PERFECT)

- Direction stick bottom-left, 118 px ring. Controls/macros on the right.
- SHOOT 82 px, SLASH 66 px, JUMP 64 px, DASH 60 px, BLOCK/FLIP 56 px.
- Weapon cluster top-right; macro cluster right side.
- Hold SHOOT/SLASH + swipe aims. Orthodox mapping + custom in-game mapping that saves,
  including macro positions.
- Dedicated SG1 / SG2 / SWORD / FLIP buttons: one tap = weapon out + fire/slash + reload.

## Macros — 13, single-directional (direction = held joystick direction)

New move press cancels the active macro. Hold loops hard-capped (RSS/RLSS/RHLS 3.5 s,
HSRSS 5.0 s). Air moves start with a jump. No Butterfly fly when spammed.

| Macro | Sequence |
|---|---|
| Slash Shot | Dash, Slash, SG fire |
| Butterfly | Jump, Dash, Slash, Block after slash |
| Double Butterfly | Butterfly ×2 |
| Triple Butterfly | Butterfly ×3 |
| Half Step | Jump, Dash, Slash, SG fire, Reload, Sword out, Dash |
| Double Half Step | Half Step ×2 |
| Late Dash | Dash, Fire, Reload |
| RSS (Reload Swap Shot) | SG1 fire, Reload, SG2 fire, Reload — hold to repeat, animation-cancel faster |
| Half Step RSS | Half Step, then RSS |
| Reload Slash Shot | Slash, Reload, SG fire |
| Reload Half Step | Reload, Half Step |
| Forbidden Step | (dash-cancel chain — implement from K-style reference) |
| Swap Weapon Dash | Swap weapon, Dash |

## Weapons

- Golden sword (primary melee), sword block deflects slashes and parries/deflects spray.
- Sword flip = uppercut launch, not a backflip.
- Massive sword charge by holding primary attack.
- Fire Slash Shot: sword slash then shotgun fires.
- Breaker SG1 + SG2: **6×5 — 6 shells, 5 pellets per shot**, not 2×5.
- Reload Shot combo: shoot SG1, switch SG2, shoot, repeat.
- Revolver added. One weapon out at a time; stay on swapped weapon; no auto-switch/sheath.

## HP

- Player / allies 175. Bots 175 (Match/Clan), 185 (Duel), up to 200–210 (hardest).

## Modes

- Duel: 4-player rotation, 1v1s in line, winner stays in, losers sit and wait,
  adjustable match rounds 1–5, Hall map.
- Clan War: 4v4, first to 4, map rotations.
- TDM / TGLAD. Local 2P Versus on the same device, first to 5.
- Allies in play, spawns fixed after every map/round rotation.

## Maps

- Large, detailed, colourful Town. Much larger Duel Hall with pillars (r 2.0/2.3, h 11 m).
- Arena / Rooftops. Proper walls/bounds — nobody goes out of the map.

## Characters

- Female fighters (and male base for the shop preview / 2P).
- Mature, tall/slim, detailed textured outfits — see `CHARACTER_BASE.md` and `SHOP.md`.
- Golden sword, clan war outfit = mix of Deities / Fenrir / Valkyrie, not Spartan.
- Fighting stance, never T-pose. Feet planted on floor (foot-plant correction).

## Sound

- Realistic layered gunshots, blade, block/parry, hit, reload, footsteps, ambient.
- Not beeps / 8-bit.

## Screens

- Separate Lobby / Mode Select / Store / Options screens. Store with outfit preview.
- Options FOV + controls must actually work and save.
