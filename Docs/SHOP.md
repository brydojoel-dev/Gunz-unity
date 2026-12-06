# Shop / Store — full premium inventory

User instruction (Dec 5): **"Use the actual premium items"** and **"Put them in the
shop with all the items"** — every ijji / Aeria premium outfit set, plus individual
items, in a separate Store screen with a preview on the character.

## Copyright limit — read first

**Do NOT copy / extract original MAIET / ijji / Aeria models, textures, sounds, or
private-server files.** Copyright applies even non-profit, and we have no access to
the original files. Every item below is a **recreation in original style, inspired by
the premium set** — same name, same silhouette, same colours and signature details,
modelled from scratch on the naked base mesh (see `CHARACTER_BASE.md`), using the
user's reference images. They must **look like the premium items, not be pixel-perfect
copies**. No `.mrs` files, no Whiplash assets, no private-server files.

Sources for the set list (names, not files): GunZ Fandom (Fenrir Guardian set page),
ijji shop listings quoted on Rune-Server (2008 premium chest/legs/gloves/shoes lists),
and the user's own reference images.

## Store requirements (Unity, must actually work)

- **Separate Store screen** — not piled into the Lobby. Lobby / Mode Select / Store /
  Options are separate screens.
- **Preview on the character** — male + female base, front + back, rotates; preview
  updates the instant an item is selected; fighter in a guard stance, never T-pose.
- **Scrollable, selectable, saves** — category tabs, scrollable grid, tap to preview,
  Equip to save (PlayerPrefs / save file, loads on start). Equipped set shows in
  Lobby and in-game.
- **Full coverage** — every outfit built on the full-coverage underlayer; no skin
  showing anywhere, front or back, guard or run pose.
- **Each item distinct** — different silhouette, colours, trim, accessories and
  textures per set; no recolour-only duplicates.
- **All items free in this build** — this is a fan recreation, no real-money shop.
  No prices, no purchases.

## Full inventory

Each set = 5 pieces (Head / Chest / Gloves / Legs / Shoes) unless noted. Male and
female variants of every set. Individual items can also be mixed across sets.

### A. Premium sets (complete, 5 pieces each)

| # | Set | Signature look (recreated) | Distinctive details |
|---|---|---|---|
| 1 | **Deities Aura** | White + gold, winged helm, silver corset gold trim, fur-hemmed skirt, white tabards, thigh-high boots | Gold halo ring (correct place — above head, not legs), feathered wings, gold circlet |
| 2 | **Fenrir Guardian** | Dark steel + fur, wolf helm, heavy pauldrons, fur stole + cuffs | Fur trim, claw gauntlets, heaviest look, wolf-head belt |
| 3 | **Fenrir Field Guardian** | Lighter Fenrir — same fur/steel, slimmer plates, less weight | Same palette, slimmer pauldrons, no heavy skirt |
| 4 | **Valkyrie** | Silver + white, winged helm, plated corset, white skirt, spear-style trim | Winged helm, white tabards, gold trim, feather wings |
| 5 | **Xian Tactical Assassin** | Dark navy + black, slim tactical coat, hood, red sash | Slim coat, hood up, red sash, throwing-knife belt |
| 6 | **Gun Knight** | Wide-brim hat + red band, dark long coat, red sash, gold belt + buckle | Wide-brim hat, long coat, gold belt, white cuffs |
| 7 | **Fimbul Winter** | Ice blue + white fur, winter coat, fur hood, snow trim | Fur hood, ice-blue coat, fur boots |
| 8 | **Sir Protector** | Royal blue + silver plate, protector coat, shield pauldrons | Plate chest, blue coat, silver trim |
| 9 | **Battle Brood** | Dark red + black armour, brood plates, spiked pauldrons | Spiked pauldrons, dark red plates |
| 10 | **Gunners Heaven** | White + gold gunner coat, heaven trim, gold belt | White coat, gold trim, gunner belt |
| 11 | **Republic Gun Priest** | Black + white priest coat, gold cross trim, white cuffs | Priest coat, gold trim, white stole |
| 12 | **Train Guard** | Navy + brass, guard coat, brass buttons, peaked cap | Peaked cap, brass buttons, navy coat |
| 13 | **School Uniform** | Navy blazer + white shirt, pleated skirt / trousers, tie | Blazer, tie, pleated skirt (F) / trousers (M) |
| 14 | **Heavy Metal** | Black leather + steel studs, metal plates, chains | Studded leather, chains, steel plates |
| 15 | **Eternal Blue** | Deep blue + silver, flowing coat, blue glow trim | Flowing blue coat, silver trim |
| 16 | **Desert Flame** | Sand + orange, flame trim, desert coat, scarf | Flame trim, scarf, sand coat |
| 17 | **Gray Dust** | Grey + dust brown, worn coat, dust trim | Worn grey coat, dust-brown boots/gloves |
| 18 | **PA Coat** (Police / PA) | Dark navy police coat, badge, white shirt | Police coat, badge, peaked cap |
| 19 | **Devil Set** | Black + red, horns, devil wings, red trim | Horns, bat wings, red trim |
| 20 | **White Winter** | All-white winter coat, fur trim, white boots | White fur coat, white boots |
| 21 | **Sun Rang** | Gold + orange, sun trim, flowing sash | Sun emblem, gold sash |
| 22 | **Lizard Skin** | Green scale texture, scale gloves/boots, scale trim | Scale-textured leather |
| 23 | **Clan War (mix)** | Deities + Fenrir + Valkyrie mix — the user's clan outfit | Gold sword, winged helm, fur stole, white tabards |

### B. Individual items (mix-and-match, all in the shop)

- **Hats / head:** Winged Helm (Deities), Wolf Helm (Fenrir), Wide-Brim Hat + red band
  (Gun Knight), Peaked Cap (Train Guard), Fur Hood (Fimbul), Hood (Xian), Horns (Devil),
  Gold Circlet, Halo (gold ring), Star Tower Hat, Afro Wig, Big Fun Wig, Deer Antler,
  Hyper Mouse Mask, 20 Quaternius hairstyles (long, buns, buzzed, parted…).
- **Tops / coats:** every chest piece from §A, plus Trench Coat (Gun Knight),
  Winter Coat (Fimbul), Protector Coat, Battle Brood Armour, Deities Aura Coat,
  School Uniform Shirt, PA Coat, Maple Shirt.
- **Bottoms:** every legs piece from §A, plus Gunners Heaven Pants, Deities Aura Skirt,
  School Uniform Skirt, Republic Gun Priest Pants.
- **Gloves / gauntlets:** Lizard Skin, Gray Dust, Battle Brood, Fimbul Winter,
  Deities Aura, Fenrir claw gauntlets, Gun Knight white cuffs.
- **Boots / shoes:** Gray Dust, Republic Gun Priest, Train Guard, Battle Brood,
  Fimbul Winter, Deities Aura thigh-high boots, Gun Knight boots.
- **Belts / accessories:** Wide gold belt + buckle (Gun Knight), wolf-head belt
  (Fenrir), red sash (Xian / Gun Knight), white stole (Gun Priest), gold collar.
- **Wings / back:** Feather wings (Deities / Valkyrie), bat wings (Devil), cape
  (Gun Knight long coat back-panel, Xian), fur stole (Fenrir).
- **Weapons (shop preview, equip in loadout):** Golden Sword, Katana, Dagger,
  Breaker SG1, Breaker SG2, Revolver, Raptor 200 pistol, SMGs (Nico MG-K8,
  Soldier's / Veteran / Elite Soldier's / Iris / Iron Crow / Incinerator MGs —
  names only, modelled from scratch).

### C. Consumables / elements (listed, M3)

- Med kits (Normal / AP, premium med skins), Smoke / Flashbang elements
  (Poison / Ice / Lightning / Fire), quest pages — **no quest mode**, pages listed
  for completeness only, not playable.

## Milestone plan for the shop

- **M1:** Store screen exists, 1 set (Clan War mix) + base preview works, saves.
- **M2:** Sets 1–6 + individual hats/gloves/boots, preview + equip + save.
- **M3:** All 23 sets + all individual items (§B) + weapons preview. Full inventory.
- Each set is built once, on the male + female base, and verified front + back in
  guard and run poses before it ships — no set ships with skin gaps or T-pose preview.
