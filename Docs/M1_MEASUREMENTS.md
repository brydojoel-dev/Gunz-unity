# M1 measurements — free Quaternius Superhero base

Measured 2026-12-05 from the FBX files themselves, with a Python FBX
binary parser (`Vertices` double arrays + `Model` bone translations).
FBX is Z-up: height is the Z axis, X is width, Y is depth. The fighters
are in a T-pose, so chest/hip widths in vertex bands are contaminated by
the arms — waist and head bands (no arms at those heights) are clean.

## Female — Superhero_Female_FullBody.fbx (6,408 verts)

| Measure | Value |
|---|---|
| Height (Z max − min) | **1.775 m** |
| Head width (z 1.58–1.78, clean band) | **0.178 m** |
| Head depth | 0.225 m |
| Chest width | ~0.31 m (scaffold, arms contaminate the band) |
| Waist width (z 1.05–1.20) | 0.284 m |
| Hips width (z 0.88–1.02) | 0.390 m |
| Pelvis bone height | **0.932 m** |
| Thigh bone length | **0.410 m** |
| Calf bone length | **0.466 m** |
| Leg share (pelvis / height) | **52.5%** |
| Head width / chest | 0.178 / 0.31 = **58%** (adult norm ~33%) |

Head height (chin ~1.50 m to crown 1.767 m) ≈ 0.267 m → head:height
≈ 1:6.6. That wide, tall head on a 0.31 m chest is the "brutal
Warcraft" bulk the user kept reporting.

## Male — Superhero_Male_FullBody.fbx (6,287 verts, body mesh is
named `Sphere.005_Retopology.004` in this export)

| Measure | Value |
|---|---|
| Height | **1.820 m** |
| Head width | **0.181 m** |
| Waist width | 0.309 m |
| Hips width | 0.366 m |
| Pelvis bone height | **0.949 m** |
| Thigh bone length | **0.429 m** |
| Calf bone length | **0.459 m** |
| Leg share | **52.1%** |

## Slimming applied (CharacterSlimmer.cs, free route)

| Bone | Scale (X width, Y length, Z depth) |
|---|---|
| Head | 0.85, 0.88, 0.90 |
| Neck | 1.00, 1.25, 1.00 |
| Spine / Chest / UpperChest | 0.90, 1.00, 0.92 |
| Hips | 0.92, 1.00, 0.94 |
| UpperArm | 0.85, 1.00, 0.85 |
| LowerArm | 0.88, 1.00, 0.88 |
| UpperLeg | 0.88, **1.10**, 0.88 |
| LowerLeg | 0.90, **1.10**, 0.90 |
| Foot | 0.90, 1.00, 0.95 |

Resulting female proportions (calculated, not yet seen in Unity):

- Head width 0.178 × 0.85 = **0.151 m**
- Leg length (0.410 + 0.466) × 1.10 = **0.964 m**
- Total height 1.775 + 0.088 = **1.863 m**
- Head height ≈ 0.267 × 0.88 = 0.235 m → head:height ≈ **1:7.9**
- Leg share 0.964 / 1.863 = **51.7%** (target ~51%)

The +10% leg lengthening is what moves the ratio to ~1:8 — narrowing
the head alone does not fix it. The lengthening pushes the feet 0.088 m
below the floor, so `CharacterSlimmer.LegLengthDelta` is applied as a
model-root lift in `PlayerController` / `BotController` (foot-plant).

## Honest limits

- These are vertex/bone measurements from the file, not a Unity render.
  The slimmed silhouette has NOT been seen on screen yet — no Editor
  here, no cloud build yet. The user's S24 Ultra verdict is still the bar.
- Chest width (~0.31 m) is from the earlier scaffold, not re-derived
  cleanly here (T-pose arms contaminate the chest band). The 58%
  head/chest ratio uses that number.
- When the $19.99 Regular Source pack is bought, drop in
  `Regular_Female/Male_FullBody.fbx` and DELETE `CharacterSlimmer.cs` —
  same rig, same outfits, same animations.
