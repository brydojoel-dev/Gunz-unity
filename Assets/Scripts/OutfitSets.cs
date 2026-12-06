// Gunz — M2. OutfitSets: how each of the 23 premium sets LOOKS in-game.
// The free MCO pack only ships Ranger + Peasant pieces (full sets +
// Ranger Head_Hood) — there is no Deities/Fenrir/Valkyrie FBX on disk,
// and no binary FBX may be invented and no original Gunz assets may be
// copied. So each premium set is built from the pieces that DO exist,
// with a distinct body colour + trim colour (material tints) and a
// distinct accessory built from primitives (halo, wings, horns,
// wide-brim hat, fur collar, tabards, hood). Same silhouette family,
// 23 clearly different looks. The tint is applied by cloning the
// piece materials at dress time (OutfitAssembler.ApplySet), so the
// shared MCO pieces are never permanently recoloured.
using UnityEngine;

namespace Gunz
{
    public enum SetAccessory { None, Halo, FeatherWings, BatWings, Horns, WideBrimHat, FurCollar, Tabards, Hood }

    public sealed class SetLook
    {
        public string SetId;
        // MCO piece names (without path), female+male use the same slots.
        public string[] Pieces;      // e.g. Ranger Body/Legs/Arms/Feet
        public bool UseHood;
        public Color BodyTint;       // main outfit colour
        public Color TrimTint;       // pauldrons / trim colour
        public SetAccessory Accessory;
    }

    public static class OutfitSets
    {
        private const string RB = "Female_Ranger_Body", RL = "Female_Ranger_Legs",
            RA = "Female_Ranger_Arms", RF = "Female_Ranger_Feet", RP = "Female_Ranger_Acc_Pauldrons",
            PB = "Female_Peasant_Body", PL = "Female_Peasant_Legs",
            PA = "Female_Peasant_Arms", PF = "Female_Peasant_Feet";
        // Male pieces are the same slots with the Male_ prefix; the
        // resolver swaps the prefix by sex at dress time.

        private static SetLook Make(string id, string[] pieces, Color body, Color trim,
            SetAccessory acc = SetAccessory.None, bool hood = false)
        {
            return new SetLook { SetId = id, Pieces = pieces, BodyTint = body, TrimTint = trim, Accessory = acc, UseHood = hood };
        }

        private static Color C(float r, float g, float b) { return new Color(r, g, b); }

        public static readonly System.Collections.Generic.IReadOnlyList<SetLook> All =
            new System.Collections.Generic.List<SetLook>
        {
            Make("deities_aura", new[]{ RB, PL, RA, RF, RP }, C(0.95f,0.93f,0.88f), C(0.85f,0.65f,0.15f), SetAccessory.Halo),
            Make("fenrir_guardian", new[]{ RB, RL, RA, RF, RP }, C(0.25f,0.25f,0.28f), C(0.55f,0.50f,0.42f), SetAccessory.FurCollar),
            Make("fenrir_field", new[]{ RB, RL, RA, RF }, C(0.35f,0.35f,0.38f), C(0.60f,0.55f,0.48f), SetAccessory.FurCollar),
            Make("valkyrie", new[]{ PB, PL, PA, PF, RP }, C(0.85f,0.87f,0.90f), C(0.95f,0.95f,0.95f), SetAccessory.FeatherWings),
            Make("xian", new[]{ RB, RL, RA, RF }, C(0.12f,0.15f,0.30f), C(0.75f,0.10f,0.10f), SetAccessory.Hood, hood: true),
            Make("gun_knight", new[]{ RB, RL, RA, RF }, C(0.18f,0.16f,0.20f), C(0.85f,0.65f,0.15f), SetAccessory.WideBrimHat),
            Make("fimbul", new[]{ PB, PL, PA, PF }, C(0.65f,0.80f,0.90f), C(0.95f,0.95f,0.95f), SetAccessory.FurCollar, hood: true),
            Make("sir_protector", new[]{ RB, RL, RA, RF, RP }, C(0.20f,0.30f,0.60f), C(0.85f,0.87f,0.90f)),
            Make("battle_brood", new[]{ RB, RL, RA, RF, RP }, C(0.35f,0.08f,0.10f), C(0.10f,0.10f,0.10f), SetAccessory.Horns),
            Make("gunners_heaven", new[]{ RB, RL, RA, RF }, C(0.95f,0.93f,0.85f), C(0.85f,0.65f,0.15f)),
            Make("gun_priest", new[]{ PB, PL, PA, PF }, C(0.10f,0.10f,0.12f), C(0.95f,0.95f,0.95f), SetAccessory.Tabards),
            Make("train_guard", new[]{ RB, RL, RA, RF }, C(0.15f,0.20f,0.35f), C(0.75f,0.60f,0.25f)),
            Make("school_uniform", new[]{ PB, PL, PA, PF }, C(0.15f,0.20f,0.35f), C(0.95f,0.95f,0.95f)),
            Make("heavy_metal", new[]{ RB, RL, RA, RF, RP }, C(0.10f,0.10f,0.11f), C(0.60f,0.62f,0.65f), SetAccessory.Horns),
            Make("eternal_blue", new[]{ PB, PL, PA, PF }, C(0.10f,0.25f,0.55f), C(0.85f,0.87f,0.90f)),
            Make("desert_flame", new[]{ RB, RL, RA, RF }, C(0.80f,0.65f,0.40f), C(0.90f,0.35f,0.10f)),
            Make("gray_dust", new[]{ PB, PL, PA, PF }, C(0.55f,0.52f,0.48f), C(0.45f,0.38f,0.30f)),
            Make("pa_coat", new[]{ RB, RL, RA, RF }, C(0.12f,0.16f,0.28f), C(0.95f,0.95f,0.95f)),
            Make("devil", new[]{ RB, RL, RA, RF, RP }, C(0.08f,0.08f,0.10f), C(0.80f,0.10f,0.10f), SetAccessory.BatWings),
            Make("white_winter", new[]{ PB, PL, PA, PF }, C(0.95f,0.95f,0.95f), C(0.90f,0.90f,0.90f), SetAccessory.FurCollar, hood: true),
            Make("sun_rang", new[]{ PB, PL, PA, PF }, C(0.90f,0.70f,0.20f), C(0.95f,0.55f,0.10f)),
            Make("lizard_skin", new[]{ RB, RL, RA, RF }, C(0.25f,0.45f,0.25f), C(0.35f,0.60f,0.30f)),
            Make("clan_war", new[]{ RB, PL, RA, RF, RP }, C(0.85f,0.80f,0.65f), C(0.85f,0.65f,0.15f), SetAccessory.Halo),
        };

        public static SetLook Find(string setId)
        {
            foreach (var s in All) if (s.SetId == setId) return s;
            return All[All.Count - 1]; // Clan War mix fallback
        }

        // Resolve a Female_ piece name to the male equivalent for male fighters.
        public static string ResolvePiece(string femalePiece, bool female)
        {
            if (female) return femalePiece;
            // Specific names first — the generic Female_->Male_ replace
            // would destroy them if it ran first.
            if (femalePiece == "Female_Ranger_Feet") return "Male_Ranger_Feet_Boots";
            if (femalePiece == "Female_Ranger_Acc_Pauldrons") return "Male_Ranger_Acc_Pauldron";
            return femalePiece.Replace("Female_", "Male_");
        }
    }
}
