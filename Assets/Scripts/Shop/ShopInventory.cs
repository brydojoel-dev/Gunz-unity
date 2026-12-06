// Gunz — fresh Unity restart. Shop inventory data.
// Every premium set + individual item from Docs/SHOP.md. Names are the ijji/Aeria
// premium names; every model is a from-scratch recreation (see SHOP.md copyright note).
using System.Collections.Generic;

namespace Gunz.Shop
{
    public enum ShopSlot { Head, Chest, Gloves, Legs, Shoes, Belt, Back, Weapon, Hair, Accessory }

    public sealed class ShopItem
    {
        public string Id;
        public string Name;
        public string SetId;   // "" = individual item, not part of a set
        public ShopSlot Slot;
        public string Sex;     // "M", "F", "Both"
        public string Look;    // short recreation brief (silhouette / colours / signature detail)
    }

    public sealed class ShopSet
    {
        public string Id;
        public string Name;
        public string Look;
        public string[] PieceIds;
    }

    public static class ShopInventory
    {
        public static readonly IReadOnlyList<ShopSet> Sets = new List<ShopSet>
        {
            new ShopSet { Id = "deities_aura", Name = "Deities Aura", Look = "White + gold, winged helm, silver corset gold trim, fur-hemmed skirt, white tabards, thigh-high boots, gold halo above head",
                PieceIds = new[] { "deities_helm", "deities_coat", "deities_gloves", "deities_skirt", "deities_boots" } },
            new ShopSet { Id = "fenrir_guardian", Name = "Fenrir Guardian", Look = "Dark steel + fur, wolf helm, heavy pauldrons, fur stole + cuffs, claw gauntlets",
                PieceIds = new[] { "fenrir_helm", "fenrir_coat", "fenrir_gloves", "fenrir_pants", "fenrir_boots" } },
            new ShopSet { Id = "fenrir_field", Name = "Fenrir Field Guardian", Look = "Lighter Fenrir — same fur/steel, slimmer plates",
                PieceIds = new[] { "fenrir_field_helm", "fenrir_field_coat", "fenrir_field_gloves", "fenrir_field_pants", "fenrir_field_boots" } },
            new ShopSet { Id = "valkyrie", Name = "Valkyrie", Look = "Silver + white, winged helm, plated corset, white skirt, feather wings",
                PieceIds = new[] { "valkyrie_helm", "valkyrie_coat", "valkyrie_gloves", "valkyrie_skirt", "valkyrie_boots" } },
            new ShopSet { Id = "xian", Name = "Xian Tactical Assassin", Look = "Dark navy + black slim tactical coat, hood, red sash",
                PieceIds = new[] { "xian_hood", "xian_coat", "xian_gloves", "xian_pants", "xian_boots" } },
            new ShopSet { Id = "gun_knight", Name = "Gun Knight", Look = "Wide-brim hat + red band, dark long coat, red sash, gold belt + buckle, white cuffs",
                PieceIds = new[] { "gun_knight_hat", "gun_knight_coat", "gun_knight_gloves", "gun_knight_pants", "gun_knight_boots" } },
            new ShopSet { Id = "fimbul", Name = "Fimbul Winter", Look = "Ice blue + white fur, winter coat, fur hood, snow trim",
                PieceIds = new[] { "fimbul_hood", "fimbul_coat", "fimbul_gloves", "fimbul_pants", "fimbul_boots" } },
            new ShopSet { Id = "sir_protector", Name = "Sir Protector", Look = "Royal blue + silver plate, protector coat, shield pauldrons",
                PieceIds = new[] { "protector_helm", "protector_coat", "protector_gloves", "protector_pants", "protector_boots" } },
            new ShopSet { Id = "battle_brood", Name = "Battle Brood", Look = "Dark red + black armour, spiked pauldrons",
                PieceIds = new[] { "brood_helm", "brood_armour", "brood_gloves", "brood_pants", "brood_boots" } },
            new ShopSet { Id = "gunners_heaven", Name = "Gunners Heaven", Look = "White + gold gunner coat, heaven trim, gold belt",
                PieceIds = new[] { "heaven_cap", "heaven_coat", "heaven_gloves", "heaven_pants", "heaven_boots" } },
            new ShopSet { Id = "gun_priest", Name = "Republic Gun Priest", Look = "Black + white priest coat, gold trim, white stole",
                PieceIds = new[] { "priest_cap", "priest_coat", "priest_gloves", "priest_pants", "priest_boots" } },
            new ShopSet { Id = "train_guard", Name = "Train Guard", Look = "Navy + brass, guard coat, brass buttons, peaked cap",
                PieceIds = new[] { "guard_cap", "guard_coat", "guard_gloves", "guard_pants", "guard_boots" } },
            new ShopSet { Id = "school_uniform", Name = "School Uniform", Look = "Navy blazer + white shirt, pleated skirt (F) / trousers (M), tie",
                PieceIds = new[] { "school_cap", "school_blazer", "school_gloves", "school_skirt", "school_shoes" } },
            new ShopSet { Id = "heavy_metal", Name = "Heavy Metal", Look = "Black leather + steel studs, metal plates, chains",
                PieceIds = new[] { "metal_helm", "metal_jacket", "metal_gloves", "metal_pants", "metal_boots" } },
            new ShopSet { Id = "eternal_blue", Name = "Eternal Blue", Look = "Deep blue + silver, flowing coat",
                PieceIds = new[] { "eternal_circlet", "eternal_coat", "eternal_gloves", "eternal_pants", "eternal_boots" } },
            new ShopSet { Id = "desert_flame", Name = "Desert Flame", Look = "Sand + orange, flame trim, desert coat, scarf",
                PieceIds = new[] { "flame_scarf", "flame_coat", "flame_gloves", "flame_pants", "flame_boots" } },
            new ShopSet { Id = "gray_dust", Name = "Gray Dust", Look = "Grey + dust brown, worn coat",
                PieceIds = new[] { "dust_cap", "dust_coat", "dust_gloves", "dust_pants", "dust_boots" } },
            new ShopSet { Id = "pa_coat", Name = "PA Coat", Look = "Dark navy police coat, badge, white shirt, peaked cap",
                PieceIds = new[] { "pa_cap", "pa_coat", "pa_gloves", "pa_pants", "pa_boots" } },
            new ShopSet { Id = "devil", Name = "Devil Set", Look = "Black + red, horns, bat wings, red trim",
                PieceIds = new[] { "devil_horns", "devil_coat", "devil_gloves", "devil_pants", "devil_boots" } },
            new ShopSet { Id = "white_winter", Name = "White Winter", Look = "All-white winter coat, fur trim, white boots",
                PieceIds = new[] { "winter_hood", "winter_coat", "winter_gloves", "winter_pants", "winter_boots" } },
            new ShopSet { Id = "sun_rang", Name = "Sun Rang", Look = "Gold + orange, sun emblem, flowing sash",
                PieceIds = new[] { "sun_circlet", "sun_coat", "sun_gloves", "sun_pants", "sun_boots" } },
            new ShopSet { Id = "lizard_skin", Name = "Lizard Skin", Look = "Green scale texture, scale gloves/boots",
                PieceIds = new[] { "lizard_cap", "lizard_coat", "lizard_gloves", "lizard_pants", "lizard_boots" } },
            new ShopSet { Id = "clan_war", Name = "Clan War Mix", Look = "Deities + Fenrir + Valkyrie mix — gold sword, winged helm, fur stole, white tabards",
                PieceIds = new[] { "clan_helm", "clan_coat", "clan_gloves", "clan_pants", "clan_boots" } },
        };

        // Individual items (mix-and-match) — hats, hair, belts, wings, weapons.
        // Full per-piece list is generated from Sets at M2; these are the extras.
        public static readonly IReadOnlyList<ShopItem> Extras = new List<ShopItem>
        {
            new ShopItem { Id = "halo_gold", Name = "Gold Halo", SetId = "", Slot = ShopSlot.Accessory, Sex = "Both", Look = "Gold ring above head — never around legs" },
            new ShopItem { Id = "wings_feather", Name = "Feather Wings", SetId = "", Slot = ShopSlot.Back, Sex = "Both", Look = "White feather wings, Deities/Valkyrie style" },
            new ShopItem { Id = "wings_bat", Name = "Bat Wings", SetId = "", Slot = ShopSlot.Back, Sex = "Both", Look = "Black bat wings, Devil style" },
            new ShopItem { Id = "cape_gun_knight", Name = "Gun Knight Cape", SetId = "", Slot = ShopSlot.Back, Sex = "Both", Look = "Dark long-coat back panel" },
            new ShopItem { Id = "belt_gold", Name = "Wide Gold Belt", SetId = "", Slot = ShopSlot.Belt, Sex = "Both", Look = "Wide gold belt + buckle" },
            new ShopItem { Id = "sash_red", Name = "Red Sash", SetId = "", Slot = ShopSlot.Belt, Sex = "Both", Look = "Red sash, Xian / Gun Knight" },
            new ShopItem { Id = "hat_star_tower", Name = "Star Tower Hat", SetId = "", Slot = ShopSlot.Head, Sex = "Both", Look = "Tall star hat" },
            new ShopItem { Id = "wig_afro", Name = "Afro Wig", SetId = "", Slot = ShopSlot.Hair, Sex = "Both", Look = "Afro wig" },
            new ShopItem { Id = "wig_fun", Name = "Big Fun Wig", SetId = "", Slot = ShopSlot.Hair, Sex = "Both", Look = "Big fun wig" },
            new ShopItem { Id = "antler_deer", Name = "Deer Antler", SetId = "", Slot = ShopSlot.Head, Sex = "Both", Look = "Deer antlers" },
            new ShopItem { Id = "mask_mouse", Name = "Hyper Mouse Mask", SetId = "", Slot = ShopSlot.Head, Sex = "Both", Look = "Mouse mask" },
            new ShopItem { Id = "sword_golden", Name = "Golden Sword", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Golden sword, clan war" },
            new ShopItem { Id = "sword_katana", Name = "Katana", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Katana" },
            new ShopItem { Id = "sword_shura", Name = "Shura Sword", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Shura sword" },
            new ShopItem { Id = "sg1_breaker", Name = "Breaker SG1", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Breaker shotgun 6x5" },
            new ShopItem { Id = "sg2_breaker", Name = "Breaker SG2", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Breaker shotgun 6x5" },
            new ShopItem { Id = "revolver", Name = "Revolver", SetId = "", Slot = ShopSlot.Weapon, Sex = "Both", Look = "Revolver" },
        };
    }
}
