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
            DressPieces(baseAnimator, pieceNames);
        }

        /// <summary>Attach outfit pieces; returns the piece roots for tinting.</summary>
        public static List<GameObject> DressPieces(Animator baseAnimator, string[] pieceNames)
        {
            var roots = new List<GameObject>();
            if (baseAnimator == null) return roots;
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
                roots.Add(piece);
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
            return roots;
        }

        /// <summary>
        /// Dress a full premium set: MCO pieces + body/trim tints (cloned
        /// materials, so the shared pieces are never permanently
        /// recoloured) + the set's accessory built from primitives.
        /// </summary>
        public static void ApplySet(Animator baseAnimator, SetLook look, bool female)
        {
            if (baseAnimator == null || look == null) return;
            var resolved = new List<string>();
            foreach (var p in look.Pieces) resolved.Add(OutfitSets.ResolvePiece(p, female));
            if (look.UseHood)
                resolved.Add(OutfitSets.ResolvePiece("Female_Ranger_Head_Hood", female));
            var roots = DressPieces(baseAnimator, resolved.ToArray());
            // v6 diagnostics: how many pieces actually dressed vs resolved.
            Debug.Log("[Gunz] Outfit set=" + look.SetId + " resolved=" + resolved.Count
                + " dressed=" + roots.Count + " accessory=" + look.Accessory);
            // Tint: body pieces get the set colour, pauldrons/hood the trim.
            foreach (var root in roots)
            {
                bool trim = root.name.Contains("Pauldron") || root.name.Contains("Hood");
                Color tint = trim ? look.TrimTint : look.BodyTint;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    var mats = r.materials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        var m = Object.Instantiate(mats[i]);
                        // Multiply the set tint over the piece texture.
                        m.color = new Color(
                            Mathf.Clamp01(m.color.r * (0.35f + tint.r * 0.65f)),
                            Mathf.Clamp01(m.color.g * (0.35f + tint.g * 0.65f)),
                            Mathf.Clamp01(m.color.b * (0.35f + tint.b * 0.65f)), 1f);
                        mats[i] = m;
                    }
                    r.materials = mats;
                }
            }
            AddAccessory(baseAnimator, look.Accessory);
        }

        /// <summary>Accessory built from primitives (no new FBX exists).</summary>
        public static void AddAccessory(Animator anim, SetAccessory acc)
        {
            if (acc == SetAccessory.None || anim == null) return;
            var head = FindBone(anim, "Head");
            var neck = FindBone(anim, "neck_01");
            var spine = FindBone(anim, "spine_03") ?? FindBone(anim, "spine_02");
            var pelvis = FindBone(anim, "pelvis");
            switch (acc)
            {
                case SetAccessory.Halo:
                    if (head != null)
                    {
                        var halo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        halo.name = "GoldHalo";
                        halo.transform.SetParent(head, false);
                        halo.transform.localPosition = new Vector3(0f, 0.30f, 0f);
                        halo.transform.localScale = new Vector3(0.45f, 0.03f, 0.45f);
                        halo.GetComponent<Renderer>().material = GoldMat();
                    }
                    break;
                case SetAccessory.FeatherWings:
                    AddWings(spine, Color.white);
                    break;
                case SetAccessory.BatWings:
                    AddWings(spine, new Color(0.08f, 0.08f, 0.10f));
                    break;
                case SetAccessory.Horns:
                    if (head != null)
                        foreach (float side in new[] { -1f, 1f })
                        {
                            var horn = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                            horn.name = "Horn";
                            horn.transform.SetParent(head, false);
                            horn.transform.localPosition = new Vector3(side * 0.09f, 0.12f, 0f);
                            horn.transform.localRotation = Quaternion.Euler(0f, 0f, side * -35f);
                            horn.transform.localScale = new Vector3(0.04f, 0.12f, 0.04f);
                            horn.GetComponent<Renderer>().material = DarkMat();
                        }
                    break;
                case SetAccessory.WideBrimHat:
                    if (head != null)
                    {
                        var brim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        brim.name = "HatBrim";
                        brim.transform.SetParent(head, false);
                        brim.transform.localPosition = new Vector3(0f, 0.10f, 0f);
                        brim.transform.localScale = new Vector3(0.70f, 0.04f, 0.70f);
                        brim.GetComponent<Renderer>().material = DarkMat();
                        var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        dome.name = "HatDome";
                        dome.transform.SetParent(head, false);
                        dome.transform.localPosition = new Vector3(0f, 0.14f, 0f);
                        dome.transform.localScale = new Vector3(0.30f, 0.20f, 0.30f);
                        dome.GetComponent<Renderer>().material = DarkMat();
                        var band = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        band.name = "HatBand";
                        band.transform.SetParent(head, false);
                        band.transform.localPosition = new Vector3(0f, 0.11f, 0f);
                        band.transform.localScale = new Vector3(0.32f, 0.05f, 0.32f);
                        band.GetComponent<Renderer>().material = ColorMat(new Color(0.75f, 0.10f, 0.10f));
                    }
                    break;
                case SetAccessory.FurCollar:
                    if (neck != null)
                    {
                        var fur = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        fur.name = "FurCollar";
                        fur.transform.SetParent(neck, false);
                        fur.transform.localPosition = new Vector3(0f, -0.02f, 0f);
                        fur.transform.localScale = new Vector3(0.36f, 0.14f, 0.36f);
                        fur.GetComponent<Renderer>().material = ColorMat(Color.white);
                    }
                    break;
                case SetAccessory.Tabards:
                    if (pelvis != null)
                        foreach (float side in new[] { -1f, 1f })
                        {
                            var tab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            tab.name = "Tabard";
                            tab.transform.SetParent(pelvis, false);
                            tab.transform.localPosition = new Vector3(0f, -0.25f, side * 0.14f);
                            tab.transform.localScale = new Vector3(0.22f, 0.45f, 0.02f);
                            tab.GetComponent<Renderer>().material = ColorMat(Color.white);
                        }
                    break;
                case SetAccessory.Hood:
                    break; // Hood is a real MCO piece, dressed in ApplySet.
            }
        }

        private static void AddWings(Transform spine, Color c)
        {
            if (spine == null) return;
            foreach (float side in new[] { -1f, 1f })
            {
                var wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wing.name = "Wing";
                wing.transform.SetParent(spine, false);
                wing.transform.localPosition = new Vector3(side * 0.28f, 0.15f, -0.12f);
                wing.transform.localRotation = Quaternion.Euler(-20f, 0f, side * 30f);
                wing.transform.localScale = new Vector3(0.45f, 0.70f, 0.03f);
                wing.GetComponent<Renderer>().material = ColorMat(c);
            }
        }

        private static Transform FindBone(Animator anim, string name)
        {
            foreach (var t in anim.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        private static Material GoldMat()
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = new Color(0.85f, 0.65f, 0.15f);
            m.SetFloat("_Metallic", 0.9f);
            m.SetFloat("_Glossiness", 0.8f);
            return m;
        }

        private static Material DarkMat()
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = new Color(0.12f, 0.12f, 0.14f);
            m.SetFloat("_Metallic", 0.5f);
            return m;
        }

        private static Material ColorMat(Color c)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = c;
            return m;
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
