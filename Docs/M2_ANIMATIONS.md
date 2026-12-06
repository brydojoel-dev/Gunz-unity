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

## Build #6 phone result — M2 WAS NEVER TESTED (commit mismatch, not an M2 code failure)

User screenshot (S24 Ultra, after installing the Build #6 APK): Duel Hall
loads, HUD reads "175 HP • BOT 185", buttons SG1/SG2/BLOCK/DASH/FLIP/SLASH/
SHOOT visible — but the female character is BALD, NAKED except black
bra/panties, bare feet, arms straight out in a T-pose, facing camera.
No outfit, no hair, no shoes, no sword/gun props, no fighting stance.

That is EXACTLY what v4 code looks like — and the Build #6 full log
proves it:
- Build #6: buildNumber 6, scmCommitId
  `7a723cd9509d90949e0ee0405f49a14edbae6b15` (log lines 77, 91, 3863),
  buildStartTime 2026-12-06 11:36:55 +0000, `Finished: SUCCESS`, no scene
  errors, no CS errors.
- Commit `7a723cd` is V4 (scene Transform fix), NOT M2. The M2 commit is
  `ecfdc45f75cc111d3af235ec4b6e3f4fa351d863` (confirmed as GitHub HEAD via
  `git ls-remote` on 2026-12-06; the GitHub Actions run for it failed only
  on the GameCI licence — Unity Cloud never built it).
- Build #6 was triggered before the M2 push landed, so Unity Cloud pinned
  the old commit. The log contains ZERO mentions of FighterRig,
  ProceduralAnimator, TownBuilder or SoundBank.
- The screenshot's HUD format ("175 HP • BOT 185") is the v4 HudText,
  not M2's ("GUNZ M2 • DUEL • YOU … HP …"). Corroborates the log.

Audit of the M2 spawn path (2026-12-06, after the screenshot) found NO
fatal wiring gap:
- `GameBootstrap.SpawnFighter` (GameBootstrap.cs): Resources.Load of
  `Base/Superhero_Female_FullBody` (file exists on disk, exact case) →
  Instantiate → wrapper + CharacterController → `Animator` added if
  missing → `ProceduralAnimator` added via `?? AddComponent` (Awake runs
  synchronously: FighterRig added + Setup + ApplySlimming, weapons built
  on HandR) → `pc/bc.Animator = proc` → `OutfitAssembler.ApplySet(anim,
  look, female)` (player: equipped set, default `clan_war`; bots:
  `clan_war`) → hair via FighterRig.Head by name (`Hair_Long` exists).
- `PlayerController.FeedAnimator` / `BotController.FeedAnimator` feed
  MoveSpeed/Grounded/Dashing/Tumbling/Blocking/Weapon/SwordCharge every
  frame and call PlaySlash/PlayShoot/PlayReload/PlayFlip/PlayHurt/
  PlayDeath. No code resets the pose after ProceduralAnimator except its
  own LateUpdate ResetPose-then-repose. The added Animator has no
  controller, so it cannot force a T-pose.
- `FighterRig` bone names verified against the FBX binary strings — all
  20 names match exactly (pelvis, spine_01/02/03, neck_01, Head,
  clavicle_l/r, upperarm_l/r, lowerarm_l/r, hand_l/r, thigh_l/r,
  calf_l/r, foot_l/r).
- `OutfitSets.Find` falls back to `clan_war`; `ResolvePiece` maps
  Female_→Male_; all Clan War mix pieces exist on disk with exact case;
  `DressPieces` skips a missing piece with a warning instead of aborting
  the whole outfit. Shoes = `Female_Ranger_Feet`, in the set.
- All 24 C# files re-stub-compiled clean on 2026-12-06 (only the 3
  pre-existing unused-field warnings in TouchControlsUI.cs). Scenes still
  parse; every Transform still has a correct `m_GameObject`; manifest
  still has no URP; EditorBuildSettings still lists Lobby then DuelHall.
- Minor robustness notes (NOT the cause of the screenshot, NOT fixed in
  a new zip): the hair block relies on FighterRig having been added by
  ProceduralAnimator.Awake (true, but implicit), and the outfit try/catch
  wraps ApplySet AND hair together, so an ApplySet exception would skip
  hair too. If Build #7 still shows a naked fighter, split that
  try/catch and add FighterRig explicitly in SpawnFighter before
  anything else.

Conclusion: NO v6 zip was made — there is no M2 code fix to ship. The
next step is Build #7 in Unity Cloud on commit `ecfdc45`, verifying
Build #7's page/log shows `ecfdc45` (not `7a723cd`) before installing.
M2 has still never been seen on a real phone; the user's Build #7 test
is the first real M2 verdict.

## Build #7 result (2026-12-06) — M2 still T-poses on the real phone

- Build #7 WAS the first real M2 test: built from commit `ecfdc45` in
  Unity Cloud (verified via the commit-hash override). It still shows
  the same naked / bald / barefoot female in a T-pose, no sword or gun,
  HUD "175 HP • BOT 185". So the M2 code genuinely fails at runtime on
  the phone — this is NOT another wrong-commit case (Build #6 was
  `7a723cd` = v4; Build #7 was `ecfdc45` = M2).
- The spawn-path audit found no fatal wiring gap on paper, so the next
  step is diagnostics, NOT another blind fix (the v1.15–v1.22 pattern).

## Logcat attempt — confirmed useless (2026-12-06)

- User ran `logcat -d > ~/gunz-crash.txt` in Termux twice. File is
  **434 lines, `grep -i gunz` returns ZERO lines.** Termux on a
  non-rooted phone can only read its own logs, not Unity's — as
  predicted. Do NOT ask for logcat again.

## v6 debug build — on-screen spawn diagnostics (Build #8-debug)

Goal: see the actual spawn/outfit error ON THE PHONE SCREEN, so the
user screenshots it instead of guessing.

- `GunzDebugOverlay.cs` (already existed locally, untracked, created
  2026-12-06 18:35 UTC — it was NEVER in GitHub commit `ecfdc45`,
  which is why Build #7 had no diagnostics): upgraded to the v6 spec.
  It subscribes to `Application.logMessageReceived` and shows, in a
  semi-transparent box top-left (sortingOrder 999, always on top):
  `RES body/hair/base` load check, ProceduralAnimator count, player
  rig bones found/20 + missing bone names, right-arm euler + degrees
  from bind at Update AND at EndOfFrame (arm stuck at 0 deg = the
  animator never posed the fighter; arm moving = animator runs and
  the stance vectors are wrong), outfit piece roots / skinned meshes,
  Hair YES/NO, Sword YES on/off/NO, Gun YES on/off/NO, Animator
  controller/avatar, the **last 12 `[Gunz]` log lines newest first
  with timestamps**, and the last 5 errors. The same report is written
  to `Application.persistentDataPath/gunz-debug.txt` every 0.25 s.
  Added in BOTH scenes: `LobbyBootstrap.Start` (top) and
  `GameBootstrap.Start` (moved to the TOP of Start, before any spawn,
  so the spawn logs are captured, not missed).
- `GameBootstrap.SpawnFighter`: `[Gunz]` logging added at every step
  — base load OK + path, bones found/20 + missing names + rigReady +
  slimmed height, ProceduralAnimator present/enabled, sword/gun props
  found, set being dressed, hair added / skipped / not found.
  Two pre-identified robustness fixes from the Build #7 audit were
  applied (not a rewrite): FighterRig is now added EXPLICITLY in
  SpawnFighter before ProceduralAnimator instead of relying on
  ProceduralAnimator.Awake to add it implicitly, and the outfit and
  hair try/catches are now SEPARATE, so an ApplySet exception can no
  longer skip the hair.
- `FighterRig`: new `FoundBoneCount()` and `MissingBoneNames()`
  (20 bones by name).
- `ProceduralAnimator.BuildWeapons`: logs sword/gun built + which hand.
- `OutfitAssembler.ApplySet`: logs set id, resolved vs dressed counts.
- No spawn/outfit logic was changed otherwise. This is a DIAGNOSTIC
  build — it is not expected to fix the T-pose, only to show why.

### What to look for on screen (Build #8)

Screenshot the yellow debug box in the Duel Hall and read:
1. `RES body=OK hair=OK base=OK` — if any says NULL, the Resources
   path is wrong and nothing can dress/pose.
2. `PlayerRig: bones=X/20 missing=...` — X < 20 names the missing bones.
3. `ARM deg from bind:` — 0.0 at both Update and EndOfFrame means the
   procedural animator never ran; a changing value means it runs.
4. `OutfitPieceRoots: N` — 0 means no outfit piece dressed at all.
5. The `-- [Gunz] log --` section — the exact step that failed, e.g.
   "Outfit failed", "Hair skipped", "Base character not found", or
   "Outfit set=clan_war resolved=5 dressed=0".
6. If the `-- [Gunz] log --` section says "(no [Gunz] lines
   captured)", the spawn code never logged — that is itself the answer.

### Verification (2026-12-06, no Editor here)

- All 25 C# files stub-compile clean with `mcs -langversion:latest`
  against a recreated minimal Unity stub in `/tmp/unity-stub/` (the
  old stub was wiped; the 29 errors on the first pass were all stub
  gaps, e.g. `RectTransform`, `EventTrigger`, `Mathf.Exp`,
  `Physics.Raycast` overloads — all fixed in the stub, none in game
  code). Only the 3 pre-existing unused-field warnings in
  `TouchControlsUI.cs`.
- Both scenes: every Transform has a correct `m_GameObject`;
  `m_GameObject` fileIDs resolve. EditorBuildSettings still lists
  Lobby then DuelHall, both enabled. `Packages/manifest.json` still
  has no URP. All Resources paths used by the spawn/diagnostics exist
  on disk with exact case.
- NOT verified: the overlay has never been seen on a real phone; the
  T-pose cause is still unknown until Build #8's screenshot lands.
  Do NOT promise Build #8 fixes anything — it only shows the error.
