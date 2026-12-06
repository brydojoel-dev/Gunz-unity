// Gunz — fresh Unity restart, M1.
// Humanoid bone-scale slimming for the FREE Quaternius Superhero base.
// Measured from the FBX files themselves (see Docs/M1_MEASUREMENTS.md):
//   Female: height 1.775 m, head 0.178 m wide, pelvis 0.932 m,
//           thigh 0.410 m, calf 0.466 m, waist 0.284 m, hips 0.390 m.
//   Male:   height 1.820 m, head 0.181 m wide, pelvis 0.949 m,
//           thigh 0.429 m, calf 0.459 m, waist 0.309 m, hips 0.366 m.
// Head width / chest (~0.31 m) = 58% — the "brutal Warcraft" bulk.
// Legs are lengthened +10% (thigh + calf), which raises total height to
// ~1.86 m and is what moves the head:height ratio to ~1:8 (target 51-52%
// leg share). Head is narrowed 0.85x wide / 0.90x deep, neck lengthened
// 1.25x so the head does not sit on the shoulders.
// The leg lengthening pushes the feet below the floor, so Apply() returns
// the root lift (LegLengthDelta) — PlayerController raises the model root
// by that amount so the feet stay planted on the floor (foot-plant).
// Swap plan: when the $19.99 Regular Source pack is bought, drop in
// Regular_Female/Male_FullBody.fbx and DELETE this component — same rig,
// same outfits, same animations, no slimming hacks needed.
using System.Collections.Generic;
using UnityEngine;

namespace Gunz
{
    public class CharacterSlimmer : MonoBehaviour
    {
        // Bone localScale, Unity Humanoid naming (Avatar bone names).
        // X = width, Y = length (along the bone), Z = depth.
        public static readonly Dictionary<string, Vector3> BoneScales =
            new Dictionary<string, Vector3>
        {
            // Head: narrower + slightly shorter, so it stops reading as a
            // "fried egg" / dwarf head. 0.178 m -> 0.151 m wide.
            { "Head", new Vector3(0.85f, 0.88f, 0.90f) },
            // Neck: longer, so the head sits above the shoulders.
            { "Neck", new Vector3(1.00f, 1.25f, 1.00f) },
            // Torso: slimmer in X/Z, length unchanged.
            { "Spine", new Vector3(0.90f, 1.00f, 0.92f) },
            { "Chest", new Vector3(0.90f, 1.00f, 0.92f) },
            { "UpperChest", new Vector3(0.90f, 1.00f, 0.92f) },
            { "Hips", new Vector3(0.92f, 1.00f, 0.94f) },
            // Arms: slimmer, length unchanged.
            { "LeftUpperArm", new Vector3(0.85f, 1.00f, 0.85f) },
            { "RightUpperArm", new Vector3(0.85f, 1.00f, 0.85f) },
            { "LeftLowerArm", new Vector3(0.88f, 1.00f, 0.88f) },
            { "RightLowerArm", new Vector3(0.88f, 1.00f, 0.88f) },
            // Legs: slimmer AND +10% longer — this is the ratio fix.
            // Female thigh 0.410 -> 0.451, calf 0.466 -> 0.513.
            { "LeftUpperLeg", new Vector3(0.88f, 1.10f, 0.88f) },
            { "RightUpperLeg", new Vector3(0.88f, 1.10f, 0.88f) },
            { "LeftLowerLeg", new Vector3(0.90f, 1.10f, 0.90f) },
            { "RightLowerLeg", new Vector3(0.90f, 1.10f, 0.90f) },
            // Feet: slimmer, keep length so boots still fit.
            { "LeftFoot", new Vector3(0.90f, 1.00f, 0.95f) },
            { "RightFoot", new Vector3(0.90f, 1.00f, 0.95f) },
        };

        // Leg lengthening, metres: (thigh + calf) * 0.10.
        // Female: (0.410 + 0.466) * 0.10 = 0.088 m. Male: 0.089 m.
        public float LegLengthDelta = 0.088f;

        // Resulting proportions after slimming (female, measured base):
        //   height 1.775 + 0.088 = 1.863 m; head height ~0.235 m
        //   head:height ~= 1:7.9; leg share 0.964 / 1.863 = 51.7%.
        public float SlimmedHeight = 1.863f;

        private Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
            Apply();
        }

        public void Apply()
        {
            // NOTE (M2): on this project's Generic avatar import,
            // GetBoneTransform(HumanBodyBones.*) returns null for every
            // bone, so this method silently does nothing. The real
            // slimming now runs in FighterRig.ApplySlimming() (by bone
            // NAME), called from ProceduralAnimator.Awake. Kept for
            // compatibility — if the FBX ever ships with a Humanoid
            // .meta, this path works again.
            if (animator == null || animator.avatar == null) return;
            foreach (var kv in BoneScales)
            {
                if (System.Enum.TryParse<HumanBodyBones>(kv.Key, out var bone))
                {
                    var t = animator.GetBoneTransform(bone);
                    if (t != null) t.localScale = kv.Value;
                }
            }
        }
    }
}
