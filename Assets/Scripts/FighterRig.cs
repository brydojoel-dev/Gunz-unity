// Gunz — M2. FighterRig: bone lookup BY NAME for the Quaternius rig.
// Why this exists: the FBX files have no .meta, so Unity imports them
// with a Generic avatar — Animator.GetBoneTransform(HumanBodyBones.*)
// returns null for every bone, which silently disabled CharacterSlimmer
// (slimming never applied) and OutfitAssembler.AddHair (head was null).
// The rig's real bone names, read from the FBX files themselves
// (identical for female and male):
//   pelvis, spine_01, spine_02, spine_03, neck_01, Head,
//   clavicle_l/r, upperarm_l/r, lowerarm_l/r, hand_l/r,
//   thigh_l/r, calf_l/r, foot_l/r, thumb_01..04_l/r.
// This class finds them by name, captures each bone's bind-pose local
// rotation and the direction to its child (in parent space), and lets
// ProceduralAnimator aim any limb at a world direction without ever
// guessing a local axis — that is what kills the T-pose for good.
using System.Collections.Generic;
using UnityEngine;

namespace Gunz
{
    public class FighterRig : MonoBehaviour
    {
        public Transform Pelvis, Spine1, Spine2, Spine3, Neck, Head;
        public Transform ClavicleL, ClavicleR;
        public Transform UpperArmL, UpperArmR, LowerArmL, LowerArmR, HandL, HandR;
        public Transform ThighL, ThighR, CalfL, CalfR, FootL, FootR;

        // Bind pose, captured once at setup (model in T-pose, unrotated).
        private readonly Dictionary<Transform, Quaternion> bindLocal =
            new Dictionary<Transform, Quaternion>();
        // Direction from a bone to its child, in the bone's PARENT space.
        private readonly Dictionary<Transform, Vector3> bindChildDir =
            new Dictionary<Transform, Vector3>();

        public bool Ready { get; private set; }

        // All bones on this rig, for pose reset / slimming loops.
        public IEnumerable<Transform> AllBones()
        {
            foreach (var t in new[]
            {
                Pelvis, Spine1, Spine2, Spine3, Neck, Head,
                ClavicleL, ClavicleR, UpperArmL, UpperArmR, LowerArmL, LowerArmR,
                HandL, HandR, ThighL, ThighR, CalfL, CalfR, FootL, FootR
            }) if (t != null) yield return t;
        }

        public Transform Find(string name)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        void Awake() { Setup(); }

        public void Setup()
        {
            if (Ready) return;
            Pelvis = Find("pelvis");
            Spine1 = Find("spine_01"); Spine2 = Find("spine_02"); Spine3 = Find("spine_03");
            Neck = Find("neck_01"); Head = Find("Head");
            ClavicleL = Find("clavicle_l"); ClavicleR = Find("clavicle_r");
            UpperArmL = Find("upperarm_l"); UpperArmR = Find("upperarm_r");
            LowerArmL = Find("lowerarm_l"); LowerArmR = Find("lowerarm_r");
            HandL = Find("hand_l"); HandR = Find("hand_r");
            ThighL = Find("thigh_l"); ThighR = Find("thigh_r");
            CalfL = Find("calf_l"); CalfR = Find("calf_r");
            FootL = Find("foot_l"); FootR = Find("foot_r");

            // Child map for direction aiming: bone -> its child bone.
            var childOf = new Dictionary<Transform, Transform>();
            TryLink(childOf, Pelvis, Spine1);
            TryLink(childOf, Spine1, Spine2);
            TryLink(childOf, Spine2, Spine3);
            TryLink(childOf, Spine3, Neck);
            TryLink(childOf, Neck, Head);
            TryLink(childOf, ClavicleL, UpperArmL);
            TryLink(childOf, ClavicleR, UpperArmR);
            TryLink(childOf, UpperArmL, LowerArmL);
            TryLink(childOf, UpperArmR, LowerArmR);
            TryLink(childOf, LowerArmL, HandL);
            TryLink(childOf, LowerArmR, HandR);
            TryLink(childOf, ThighL, CalfL);
            TryLink(childOf, ThighR, CalfR);
            TryLink(childOf, CalfL, FootL);
            TryLink(childOf, CalfR, FootR);

            foreach (var b in AllBones())
            {
                bindLocal[b] = b.localRotation;
                if (childOf.TryGetValue(b, out var child) && child != null && b.parent != null)
                {
                    Vector3 dir = b.parent.InverseTransformDirection(
                        (child.position - b.position).normalized);
                    if (dir.sqrMagnitude > 0.01f) bindChildDir[b] = dir.normalized;
                }
            }
            Ready = true;
        }

        private static void TryLink(Dictionary<Transform, Transform> map,
            Transform parent, Transform child)
        {
            if (parent != null && child != null) map[parent] = child;
        }

        public Quaternion BindLocal(Transform bone)
        {
            return bindLocal.TryGetValue(bone, out var q) ? q : Quaternion.identity;
        }

        // v6 diagnostics: how many of the 20 rig bones were found by name.
        public int FoundBoneCount()
        {
            int n = 0;
            foreach (var t in new[]
            {
                Pelvis, Spine1, Spine2, Spine3, Neck, Head,
                ClavicleL, ClavicleR, UpperArmL, UpperArmR, LowerArmL, LowerArmR,
                HandL, HandR, ThighL, ThighR, CalfL, CalfR, FootL, FootR
            }) if (t != null) n++;
            return n;
        }

        // v6 diagnostics: comma-separated names of bones NOT found, or "none".
        public string MissingBoneNames()
        {
            string[] names =
            {
                "pelvis", "spine_01", "spine_02", "spine_03", "neck_01", "Head",
                "clavicle_l", "clavicle_r", "upperarm_l", "upperarm_r",
                "lowerarm_l", "lowerarm_r", "hand_l", "hand_r",
                "thigh_l", "thigh_r", "calf_l", "calf_r", "foot_l", "foot_r"
            };
            Transform[] bones =
            {
                Pelvis, Spine1, Spine2, Spine3, Neck, Head,
                ClavicleL, ClavicleR, UpperArmL, UpperArmR, LowerArmL, LowerArmR,
                HandL, HandR, ThighL, ThighR, CalfL, CalfR, FootL, FootR
            };
            var missing = new System.Collections.Generic.List<string>();
            for (int i = 0; i < names.Length; i++)
                if (bones[i] == null) missing.Add(names[i]);
            return missing.Count == 0 ? "none" : string.Join(",", missing);
        }

        /// <summary>
        /// Aim a limb: rotate the bone so the direction to its child points
        /// at <paramref name="desiredWorldDir"/>. Works in parent space, so
        /// it never depends on the rig's local axes. Call every frame.
        /// </summary>
        public void AimBone(Transform bone, Vector3 desiredWorldDir)
        {
            if (bone == null || bone.parent == null) return;
            if (!bindChildDir.TryGetValue(bone, out var bindDir)) return;
            if (desiredWorldDir.sqrMagnitude < 0.01f) return;
            Vector3 desiredParent = bone.parent.InverseTransformDirection(
                desiredWorldDir.normalized);
            bone.localRotation = Quaternion.FromToRotation(bindDir, desiredParent)
                * BindLocal(bone);
        }

        /// <summary>Blend a bone toward a local Euler offset from bind pose.</summary>
        public void OffsetBone(Transform bone, Vector3 eulerDeg, float weight)
        {
            if (bone == null) return;
            var target = BindLocal(bone) * Quaternion.Euler(eulerDeg);
            bone.localRotation = Quaternion.Slerp(BindLocal(bone), target,
                Mathf.Clamp01(weight));
        }

        /// <summary>Reset every bone to its bind-pose local rotation.</summary>
        public void ResetPose()
        {
            foreach (var b in AllBones()) b.localRotation = BindLocal(b);
        }

        // Slimming, by NAME — the HumanBodyBones version in
        // CharacterSlimmer silently did nothing on the Generic avatar.
        // Same numbers as CharacterSlimmer.BoneScales, mapped to rig names.
        public void ApplySlimming()
        {
            SetScale("Head", new Vector3(0.85f, 0.88f, 0.90f));
            SetScale("neck_01", new Vector3(1.00f, 1.25f, 1.00f));
            SetScale("spine_01", new Vector3(0.90f, 1.00f, 0.92f));
            SetScale("spine_02", new Vector3(0.90f, 1.00f, 0.92f));
            SetScale("spine_03", new Vector3(0.90f, 1.00f, 0.92f));
            SetScale("pelvis", new Vector3(0.92f, 1.00f, 0.94f));
            SetScale("upperarm_l", new Vector3(0.85f, 1.00f, 0.85f));
            SetScale("upperarm_r", new Vector3(0.85f, 1.00f, 0.85f));
            SetScale("lowerarm_l", new Vector3(0.88f, 1.00f, 0.88f));
            SetScale("lowerarm_r", new Vector3(0.88f, 1.00f, 0.88f));
            SetScale("thigh_l", new Vector3(0.88f, 1.10f, 0.88f));
            SetScale("thigh_r", new Vector3(0.88f, 1.10f, 0.88f));
            SetScale("calf_l", new Vector3(0.90f, 1.10f, 0.90f));
            SetScale("calf_r", new Vector3(0.90f, 1.10f, 0.90f));
            SetScale("foot_l", new Vector3(0.90f, 1.00f, 0.95f));
            SetScale("foot_r", new Vector3(0.90f, 1.00f, 0.95f));
        }

        private void SetScale(string boneName, Vector3 s)
        {
            var t = Find(boneName);
            if (t != null) t.localScale = s;
        }
    }
}
