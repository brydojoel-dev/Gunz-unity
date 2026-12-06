# Character base — decision

User instruction (Dec 5): **"Base it off that"** — base the fresh Unity characters off
the naked male and female base character models. The base mesh is the **underlayer
only**: naked in the editor so outfits can be built on top of it. In-game the fighter
is always fully clothed — full coverage, sleeves + leggings underlayer, no skin showing
(see `SHOP.md`).

**Hard rules:** adult male/female only. The Quaternius **Teen** proportion is NOT to
be used. Do NOT download anything pornographic / explicit. No model that looks underage.

## Pick: Quaternius Universal Base Characters — Regular (Source pack)

**Winner, with one condition (see below).**

| Candidate | Licence | Rig / Unity | Proportions | Outfits / anims | Verdict |
|---|---|---|---|---|---|
| **Quaternius UBC — Regular** | **CC0** (verified on quaternius.com, Dec 2026) | Humanoid rig, Unity FBX native, URP project included | **Tall/slim adult** — the Gunz shape | **MCO Fantasy outfits + 20 hairstyles + Universal Animation Library (250+ clips) designed for this exact rig** | **WINNER** |
| Quaternius UBC — Superhero (free Standard, on disk) | CC0 | Same rig, same FBX | Bulky: 1.775 m, head 0.178 m wide vs 0.309 m chest — where "brutal Warcraft" came from | Same MCO / anims | **Interim base only** — start here, swap to Regular |
| Blender Studio Human Base Meshes v1.4.1 | CC0 (verified, 49 MB, SHA-256 `811f43ac…b3515`) | **.blend only, no Humanoid rig** — needs Blender export + rigging | Realistic + stylised; stylised female ~4.5 heads tall, big cranium — reads young, wrong for Gunz | None designed for it | Runner-up / sculpt reference only |
| RenderHub Arellah (rocklaw) | **RenderHub Extended Use, NOT CC0** — vendor keeps copyright; per-item terms; some RenderHub vendor terms prohibit violent/sexual content (Gunz is a shooter — risky) | Unity FBX, rigged, blendshapes/visemes | Semi-realistic stylised female, adult | Clothing + hair included, no outfit system, no anim library | Female only — no matching male base. Licence risk. Not the base. |
| RenderHub VTR3D Realistic Female | **Extended Use, NOT CC0** | FBX/OBJ, rigged, PBR, ~15k polys | Realistic adult female | No hair/accessories; male is a separate bundle | Realistic, not Gunz-stylised; licence risk; 854 MB download. Not the base. |
| CGTrader Rigged Nude Hairless Female | Royalty Free (not CC0) | FBX 2.7 MB, rigged, T-pose | Adult female | Textureless, no hair, no outfits | <70k tris — too heavy for mobile vs 13k; weakest. Not the base. |

### Why Quaternius Regular wins

1. **Licence is cleanest:** CC0, free for personal / educational / commercial, no credit
   required, no resale-of-raw-files trap, no content-use prohibition. Verified live on
   https://quaternius.com/packs/universalbasecharacters.html (Dec 2026).
2. **Proportions are the Gunz shape:** Regular is the tall/slim adult body in the kit
   (6 bodies: Superhero / Regular / Teen × male & female). Superhero is the bulky one;
   Regular is the fix the user has been asking for since v1.18.
3. **Everything is built for it:** MCO Fantasy outfits (12 outfits, 62 mix-and-match
   parts), 20 hairstyles, Universal Animation Library — all on the same Humanoid rig,
   so retargeting, outfit swaps and the shop preview all work instead of being rebuilt.
4. **Mobile-ready:** ~13k triangles per base body (vs 70k CGTrader, ~30k VTR3D).
5. **Already on disk** in Standard form — no download, no account, no wait for M1 work
   to start.

### The condition — $19.99

- Free Standard tier = **Superhero male + female only**. Regular male + female are in
  the **Source pack, US$19.99** (itch.io, was $13.99 on Black Friday sale to Nov 29).
  **NOT bought. Do NOT buy without the user's explicit approval.**
- **Interim plan (no spend):** start M1 on Superhero Female/Male FBX already on disk
  (`~/workspace/vendor/quaternius/`, 708 MB, Unity FBX:
  `Superhero_Female_FullBody.fbx`, `Superhero_Male_FullBody.fbx`, plus MCO
  `Female_Ranger` / `Female_Peasant` / `Male_Ranger` / `Male_Peasant` FBX),
  with Humanoid bone-scale slimming toward Regular proportions (port the Godot
  v1.19–v1.22 numbers: head 0.85× wide / 0.90× deep, neck 1.25×, thigh+calf 1.10×,
  arms 0.85/0.88, legs 0.88/0.90 +10% long, spine/chest 0.90 X / 0.92 Z,
  hips 0.92/0.94; target head ratio ~1:8, legs ~51% of height).
- **Swap plan:** when/if the Source pack is bought, drop in `Regular_Female_FullBody.fbx`
  + `Regular_Male_FullBody.fbx` — same rig, same MCO outfits, same animations — so the
  swap is a model replacement, not a rebuild. Then delete the slimming hacks.
- **Do NOT promise the Whiplash look from this base.** Whiplash uses original GunZ
  models, which are not in its MIT repo and are not available to copy.

### What was NOT downloaded

No base model was downloaded in this task — only pages were read (Quaternius,
RenderHub Arellah + VTR3D, CGTrader, Blender Studio search results). Nothing
explicit / pornographic was fetched or saved. The only base files on disk are the
Quaternius Standard zips already present from the Godot work.

### How outfits are built on the base (applies to every set in SHOP.md)

1. Base mesh = nude underlayer, adult male/female, never visible in-game.
2. Full-coverage underlayer on top: tapered sleeves + leggings, shoulder yoke +
   gold collar — closes every skin gap (armpits, midriff, thighs) before any outfit
   piece goes on.
3. Outfit pieces = MCO parts + original-style modelled pieces (coats, skirts, capes,
   pauldrons, gauntlets, boots, hats, wings, halos) fitted to the base, clearances
   checked so cloth never clips skin through.
4. Preview: the same clothed fighter, front + back, in the Store (see `SHOP.md`).
