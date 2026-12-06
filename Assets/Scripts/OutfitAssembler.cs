// Gunz — fresh Unity restart, M1.
// Outfit assembler: fits MCO Fantasy outfit pieces onto the Quaternius
// Humanoid base. MCO parts are separate skinned meshes on the SAME rig,
// so each piece's SkinnedMeshRenderer gets the base avatar's bones —
// the outfit then follows the fighter's animation exactly.
// M1 outfit = Clan War mix placeholder built from what the free Standard
// pack actually ships: Female_Ranger (Fenrir-like fur/steel) body+legs+
// arms+feet+pauldrons, Female_Peasant (Valkyrie-like cloth) skirt pieces.
// The Deities / Fenrir / Valkyrie custom pieces (winged helm, fur stole,
// white tabards, thigh-high boots, gold halo above the head) are M2/M3
// modelled pieces — they are NOT in the free MCO pack.
// Full-coverage rule: the base mesh is the underlayer only and is never
// visible in-game — outfit pieces + sleeves/leggings cover everything.
using System.Collections.Generic;
using UnityEngine;

namespace Gunz
{
    public class OutfitAssembler : MonoBehaviour
    {
        // M1 Clan War mix, female: Ranger + Peasant pieces (free MCO).
        public static readonly string[] ClanWarMixFemale = new[]
        {
            "Female_Ranger_Body", "Female_Ranger_Legs", "Female_Ranger_Arms",
            "Female_Ranger_Feet", "Female_Ranger_Acc_Pauldrons",
            "Female_Peasant_Legs", // cloth skirt layer over the Ranger legs
        };

        public static readonly string[] ClanWarMixMale = new[]
        {
            "Male_Ranger_Body", "Male_Ranger_Legs", "Male_Ranger_Arms",
            "Male_Ranger_Feet_Boots", "Male_Ranger_Acc_Pauldron",
        };

        private const string OutfitPath = "Characters/Quaternius/Outfits/";

        /// <summary>Attach outfit pieces to a fighter (base avatar).</summary>
        public static void Dress(Animator baseAnimator, string[] pieceNames)
        {
            if (baseAnimator == null) return;
            var bones = CollectBones(baseAnimator);
            foreach (var pieceName in pieceNames)
            {
                var prefab = Resources.Load<GameObject>(OutfitPath + pieceName);
                if (prefab == null)
                {
                    Debug.LogWarning("[Gunz] Outfit piece not found: " + pieceName);
                    continue;
                }
                var piece = Object.Instantiate(prefab, baseAnimator.transform);
                piece.name = pieceName;
                // Rebind every skinned mesh in the piece to the base bones.
                foreach (var smr in piece.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var pieceBones = new List<Transform>();
                    foreach (var b in smr.bones)
                    {
                        if (b != null && bones.TryGetValue(b.name, out var baseBone))
                            pieceBones.Add(baseBone);
                        else
                            pieceBones.Add(b);
                    }
                    smr.bones = pieceBones.ToArray();
                    // Generic (non-Humanoid) avatar import => Hips is null.
                    // A null rootBone leaves the piece unskinned; fall back
                    // to the base transform so the piece still renders.
                    smr.rootBone = baseAnimator.GetBoneTransform(HumanBodyBones.Hips)
                        ?? baseAnimator.transform;
                }
            }
        }

        private static Dictionary<string, Transform> CollectBones(Animator anim)
        {
            var map = new Dictionary<string, Transform>();
            foreach (HumanBodyBones bone in System.Enum.GetValues(typeof(HumanBodyBones)))
            {
                var t = anim.GetBoneTransform(bone);
                if (t != null && !map.ContainsKey(t.name)) map[t.name] = t;
            }
            // Also index every child transform by name (MCO rigs use the
            // same bone names as the base: pelvis, spine_01, thigh_l...).
            foreach (var t in anim.GetComponentsInChildren<Transform>(true))
                if (!map.ContainsKey(t.name)) map[t.name] = t;
            return map;
        }

        /// <summary>Attach a hairstyle (Rigged-to-Head-Bone FBX) to the head.</summary>
        public static void AddHair(Animator baseAnimator, string hairName)
        {
            var head = baseAnimator.GetBoneTransform(HumanBodyBones.Head);
            if (head == null) return;
            var prefab = Resources.Load<GameObject>(
                "Characters/Quaternius/Hairstyles/" + hairName);
            if (prefab == null) { Debug.LogWarning("[Gunz] Hair not found: " + hairName); return; }
            var hair = Object.Instantiate(prefab, head);
            hair.name = hairName;
            hair.transform.localPosition = Vector3.zero;
            hair.transform.localRotation = Quaternion.identity;
        }
    }
}
