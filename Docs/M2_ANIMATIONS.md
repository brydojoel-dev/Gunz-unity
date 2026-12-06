# M2 — Animations, Town, All Outfits, Clan War, Sound

## Build #5 result (the reason for M2)

Build #5 (commit `7a723cd`, v4 scene fix) **succeeded and the user tested
it on his real S24 Ultra: the Duel Hall now loads — no black screen**.
But: *"There no animations characters are stuck in a Jesus stance"* —
T-pose, no animations. The user then asked for all of it at once:
animations + Town + all outfits + Clan War + sound, in one build.
That is this M2 (v5 zip, Build #6).

## 1. Animations — the priority

### What existed: nothing
- No animation clips exist anywhere: no Quaternius Universal Animation
  Library in `~/workspace/vendor/quaternius/` (only UBC_Standard.zip and
  MCO_Standard.zip — base bodies + outfit pieces, zero clips), no
  `.anim` files in the project. Nothing could be retargeted.
- So M2 does **procedural animation in code** — no clips, no Animator
  Controller YAML (hand-written `.controller` files are too risky).

### New files
- `Assets/Scripts/FighterRig.cs` — bone lookup **by name**. The FBX
  files have no `.meta`, so Unity imports them Generic and
  `Animator.GetBoneTransform(HumanBodyBones.*)` returns null for every
  bone — which silently disabled CharacterSlimmer (slimming never
  applied) and OutfitAssembler.AddHair (head was null, hair never
  added). Rig names, read from the FBX files (same for female/male):
  `pelvis, spine_01/02/03, neck_01, Head, clavicle_l/r, upperarm_l/r,
  lowerarm_l/r, hand_l/r, thigh_l/r, calf_l/r, foot_l/r`.
  Captures each bone's bind-pose local rotation + the direction to its
  child (in parent space), and `AimBone()` rotates a limb so its child
  points at a world direction — never guesses a local axis. Also
  `ApplySlimming()` applies the slimming scales by name, so slimming
  actually works for the first time.
- `Assets/Scripts/ProceduralAnimator.cs` — the animation system.
  Runs in LateUpdate, resets to bind pose every frame first (poses can
  never drift or stack), then aims limbs at target directions with
  smoothing. **Fighting stance is the default pose**: arms down/forward
  (sword arm forward, guard hand up), knees bent, spine leaning in,
  pelvis dropped. The fighter NEVER stands in a T-pose.
  States: Idle (stance + breathing) | Run (leg/arm swing by speed,
  footsteps) | Air (jump tuck) | Dash (lean + arms swept back) |
  Tumble (model rolls 360° over 0.45 s) | Slash (windup + sweep across,
  spine twist) | Shoot (aim + recoil) | Reload (both arms to chest) |
  Block (forearms crossed, held) | Flip (uppercut, low→high, body
  rises) | Sword charge (arm coils, intensity = charge) | Hurt
  (flinch) | Death (falls flat, stays down).
  Also builds the weapons from primitives on the right hand: a golden
  sword (steel blade + gold fuller/guard) and a Breaker shotgun (dark
  receiver/barrel/stock), toggled by the equipped weapon — so slash and
  shoot poses read as holding something.
- Wiring: `PlayerController` / `BotController` feed the animator every
  frame (speed, grounded, dash, tumble, block, weapon, charge) and call
  `PlaySlash/PlayShoot/PlayReload/PlayFlip/PlayHurt/PlayDeath` on the
  matching action. `GameBootstrap` adds the animator to the model root
  at spawn and hooks footsteps to the sound bank.

### What is still unproven
- Procedural poses have **never been seen on screen** — the limb
  directions are computed from the rig's bind pose, but the exact
  look (arm angles, stance depth) can only be judged on the phone.
- The avatar is still Generic (no `.meta`), so there is still no
  Humanoid retargeting. If the user ever buys the Quaternius animation
  library or the $19.99 Regular pack, real clips can replace this
  system; until then this is the animation system.

## 2. Town map

- `Assets/Scripts/TownBuilder.cs` — procedural Town, 120×120 m, built
  at runtime like DuelHallBuilder: grass ground, central stone plaza
  (34×34 m) with a fountain, four 12 m streets (N/S/E/W), 14 buildings
  (varied heights 6–12 m, 5 colours, terracotta roofs, doors), 4 grass
  patches, lamp posts, and perimeter walls 8 m high — nobody goes out
  of the map. Standard-shader primitives with colliders.
- No new scene file: the Town is built inside the DuelHall scene by
  `GameBootstrap` when `GameMode.Map == Town`. The Lobby TOWN button
  plays Duel rules on the Town map.

## 3. All outfits — all 23 premium sets in the Store

- `Assets/Scripts/OutfitSets.cs` — every set's look: which MCO pieces
  (Ranger/Peasant, the only pieces that exist on disk), a body tint, a
  trim tint, and an accessory. The free MCO pack ships no
  Deities/Fenrir/Valkyrie FBX, and no binary FBX may be invented and no
  original Gunz assets may be copied — so each set is the same piece
  family in a distinct colour + accessory, not a new model.
- `OutfitAssembler.ApplySet()` — dresses the set, clones each piece's
  materials and multiplies the set tint over them (shared pieces are
  never permanently recoloured), and builds the accessory from
  primitives: gold halo (above the head — never around the legs),
  feather/bat wings, horns, wide-brim hat + red band, fur collar,
  white tabards. Hood uses the real Ranger Head_Hood piece.
- `Assets/Scripts/ShopUI.cs` — the Store screen in the Lobby: 23 sets,
  paged 6 per page, tap a set to see it on a **live preview fighter**
  (female base, fighting stance, slowly turning) and EQUIP to save it
  (`PlayerPrefs gunz_equipped_set`). The game dresses the player in
  the equipped set on spawn; other fighters wear the Clan War mix.
- Hair now works: the old `GetBoneTransform(Head)` lookup returned null
  on the Generic avatar, so hair was never added. `GameBootstrap` now
  finds the head by name through `FighterRig`.

## 4. Clan War 4v4

- `Assets/Scripts/GameMode.cs` — static pick from the Lobby:
  `Mode` (Duel / ClanWar) + `Map` (DuelHall / Town).
- `Assets/Scripts/MatchManager.cs` — owns the fighter registry, teams,
  rounds and respawns.
  - **Duel (4-player rotation, kept intact):** player + 3 bots in line,
    1v1 bouts, winner stays in (front of the line, keeps HP), loser
    sits and waits on the sideline (frozen, in fighting stance) and
    rejoins at the back of the line with full HP.
  - **Clan War (4v4, 4 rounds to win):** player + 3 ally bots (team 0)
    vs 4 enemy bots (team 1). A round ends when one team is wiped;
    everyone respawns at fixed team spawns and the map rotates
    DuelHall ↔ Town. First to 4 rounds wins; a LOBBY button appears
    on the result screen.
  - Bots now target their nearest living **enemy** (not always the
    player), so allies fight enemies and enemies fight allies.
  - Spawns are fixed after every rotation (team A south, team B north).
- `LobbyBootstrap` now has 4 buttons: DUEL HALL / TOWN / CLAN WAR 4v4 /
  STORE. `AimLockCamera` still locks the nearest living enemy bot.
- Combat now does damage: player slash = 35 in 2.4 m, shotgun = 5
  pellets × 8 (hitscan, 40 m), sword flip = 20 + launch (bot knocked
  9 m/s up), bot bursts = 1-in-3 chance of 10 damage, bot slash = 15
  under 3 m. Death plays the fall animation and disables the fighter
  until respawn.

## 5. Sound

- `Assets/Scripts/SoundBank.cs` — **procedural sound, generated in
  code**. No audio clips exist on disk anywhere, and binary audio must
  not be invented — so every clip is synthesised at runtime into an
  `AudioClip` (float samples) and played through a 10-source pool.
  Layered, not single beeps:
  - Gunshot: noise crack (fast decay) + 62 Hz thump + quiet echo.
  - Blade swing: noise whoosh, amplitude swells then falls.
  - Blade hit / block: inharmonic metallic partials (523/791/1180/
    1670/2310 Hz), exponential decay — a clang, not a beep.
  - Body hit: low thud (sine drop + noise thump).
  - Reload: two clicks (shell out, shell in). Footstep: short low tap.
  - Flip: long whoosh. Ambient: quiet looping wind under everything.
- Wired into player/bot actions (fire, slash, reload, block, flip,
  hurt) and footsteps (run-cycle phase from the animator).
- **Real recorded clips are still missing** — this is a placeholder
  that sounds like the right thing, to be swapped for real clips when
  they exist.

## 6. Macros — all 13, actually working

- In M1 the sequencer was data-only: the UI called `Start()` but
  nothing ever advanced a step, so macros did nothing.
- `Assets/Scripts/MacroRunner.cs` — ticks the active macro on a timer
  and calls the matching Player action per step; hold-to-repeat macros
  (RSS, Half Step RSS) loop while held, hard-capped. Any manual move
  press cancels the active macro (new move always wins).
- `TouchControlsUI` now shows **all 13 macro buttons** (two columns of
  wide short buttons, right side, clear of the SHOOT/SLASH cluster and
  the weapon cluster), with short labels (SLASH SHOT, BUTTERFLY,
  DBL BFLY, TPL BFLY, HALF STEP, DBL HSTEP, LATE DASH, RSS, HS RSS,
  R SLASH, R HSTEP, FORBIDDEN, SWAP DASH).

## Verification (no Editor here)

- All 24 C# files stub-compile clean with `mcs` against a minimal
  Unity stub (`/tmp/unity-stub/UnityStubs.cs`, not in the project) —
  only pre-existing unused-field warnings. The compile caught and
  fixed only stub gaps (int overloads, `GameObject.tag`,
  `Transform` enumerator, `Material : Object`, `Vector2 / float`,
  duplicate `TouchPhase`); one real review fix: Duel winner now goes
  to the FRONT of the line instead of the back.
- All 11 outfit piece names resolve to real FBX files for both sexes;
  all `Resources.Load` paths exist on disk with exact case.
- Both `.unity` scenes + `EditorBuildSettings.asset` parse as YAML;
  EditorBuildSettings still lists Lobby then DuelHall; every Transform
  still has a correct `m_GameObject`; `Packages/manifest.json` still
  has no URP.
- **Not verified without a real Editor / real phone:** procedural poses
  have never been seen on screen; the Town has never been seen; Clan
  War rounds, the Store preview, and the procedural sounds have never
  been heard/played on the phone. The user's real-phone test is the
  verdict — do not call M2 playable until he says so.

## Delivery

- Zip: `~/workspace/gunz-unity-fresh-v5.zip` (66 MB, `.git` excluded).
- Termux: download, unzip over `~/Gunz-unity/gunz-unity-fresh`,
  `git add -A`, commit `"M2: animations, fighting stance, all 13 macros"`,
  push, then Build #6 in Unity Cloud — check its commit hash is the
  NEW one, not `7a723cd`.
