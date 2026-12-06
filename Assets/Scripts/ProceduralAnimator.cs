// Gunz — M2. ProceduralAnimator: the whole animation system.
// There are NO animation clips on disk anywhere (no Quaternius
// Universal Animation Library in ~/workspace/vendor/quaternius/, no
// .anim files in the project), so nothing can be retargeted — this
// poses the fighter from code instead. Every limb is aimed by WORLD
// DIRECTION through FighterRig.AimBone, never by guessing a local
// axis, so the pose is correct on this rig regardless of its local
// axes. The fighter spawns in a fighting stance and NEVER stands in
// a T-pose: arms are down/forward, knees bent, spine leaning in.
// States: Idle (stance + breathing) | Run (leg/arm swing by speed) |
// Air (jump tuck) | Dash (lean + arms swept back) | Tumble (full roll)
// | Slash | Shoot | Reload | Block | Flip (uppercut) | Sword charge |
// Hurt | Death (falls and stays down). One-shot moves are timed
// curves; locomotion is continuous. Runs in LateUpdate, after the
// controllers, and resets to bind pose every frame first so poses
// can never drift or stack.
using UnityEngine;

namespace Gunz
{
    public class ProceduralAnimator : MonoBehaviour
    {
        // State fed in every frame by the fighter's controller.
        public float MoveSpeed;          // 0..1 (horizontal speed / walk speed)
        public bool Grounded = true;
        public bool Dashing;
        public bool Tumbling;
        public float TumbleProgress;     // 0..1 through the 0.45 s roll
        public bool Blocking;
        public PlayerController.WeaponKind Weapon = PlayerController.WeaponKind.Sword;
        public float SwordCharge;        // 0..1
        public bool IsBot;

        public System.Action OnFootstep;

        private FighterRig rig;
        private float runPhase;
        private float breathePhase;
        private float slashTimer, shootTimer, reloadTimer, flipTimer, hurtTimer;
        private float deathTimer = -1f;  // <0 = alive
        private bool dead;
        private float baseY;

        // Current (smoothed) limb directions, model space.
        private Vector3 dThighL, dThighR, dCalfL, dCalfR;
        private Vector3 dArmL, dArmR, dForeL, dForeR;

        // Fighting stance — model space, fighter faces +Z.
        private static readonly Vector3 StThighL = new Vector3(0.12f, -0.92f, 0.38f).normalized;
        private static readonly Vector3 StThighR = new Vector3(-0.10f, -0.93f, -0.28f).normalized;
        private static readonly Vector3 StCalfL = new Vector3(0.05f, -0.88f, -0.42f).normalized;
        private static readonly Vector3 StCalfR = new Vector3(0.00f, -0.98f, 0.12f).normalized;
        private static readonly Vector3 StArmR = new Vector3(0.42f, -0.50f, 0.72f).normalized; // sword arm
        private static readonly Vector3 StArmL = new Vector3(-0.38f, -0.10f, 0.82f).normalized; // guard hand
        private static readonly Vector3 StForeR = new Vector3(0.05f, -0.35f, 0.93f).normalized;
        private static readonly Vector3 StForeL = new Vector3(-0.25f, 0.45f, 0.80f).normalized;

        private GameObject swordProp, shotgunProp;

        void Awake()
        {
            rig = GetComponent<FighterRig>() ?? gameObject.AddComponent<FighterRig>();
            rig.Setup();
            rig.ApplySlimming();
            baseY = transform.localPosition.y;
            dThighL = StThighL; dThighR = StThighR; dCalfL = StCalfL; dCalfR = StCalfR;
            dArmL = StArmL; dArmR = StArmR; dForeL = StForeL; dForeR = StForeR;
            BuildWeapons();
            SetWeapon(Weapon);
        }

        void LateUpdate()
        {
            if (rig == null || !rig.Ready) return;
            float dt = Time.deltaTime;
            breathePhase += dt * 1.6f;

            if (dead)
            {
                // Stay down: lying flat, arms slightly out.
                ApplyDeathPose(dt);
                return;
            }

            // Timers for one-shot moves.
            if (slashTimer > 0f) slashTimer -= dt;
            if (shootTimer > 0f) shootTimer -= dt;
            if (reloadTimer > 0f) reloadTimer -= dt;
            if (flipTimer > 0f) flipTimer -= dt;
            if (hurtTimer > 0f) hurtTimer -= dt;

            rig.ResetPose();

            // --- target directions (model space) -------------------------
            Vector3 tThighL = StThighL, tThighR = StThighR;
            Vector3 tCalfL = StCalfL, tCalfR = StCalfR;
            Vector3 tArmL = StArmL, tArmR = StArmR;
            Vector3 tForeL = StForeL, tForeR = StForeR;
            float spineLean = 8f, spineTwist = 0f, headPitch = 4f;
            float pelvisDrop = 0.08f, pelvisRise = 0f;
            float blend = 14f;

            Vector3 right = Vector3.right;   // model-space right

            // Run cycle — legs/arms swing opposite, phase by speed.
            if (MoveSpeed > 0.05f && Grounded && !Tumbling)
            {
                float freq = 6f + MoveSpeed * 7f;
                float prev = runPhase;
                runPhase += dt * freq;
                // Footstep on each half-cycle crossing.
                if (Mathf.Floor(runPhase / Mathf.PI) != Mathf.Floor(prev / Mathf.PI))
                    OnFootstep?.Invoke();
                float s = Mathf.Sin(runPhase);
                float swing = 32f * MoveSpeed;
                tThighL = Swing(StThighL, right, s * swing);
                tThighR = Swing(StThighR, right, -s * swing);
                tCalfL = Swing(StCalfL, right, Mathf.Max(0f, -s) * 40f);
                tCalfR = Swing(StCalfR, right, Mathf.Max(0f, s) * 40f);
                tArmL = Swing(StArmL, right, -s * 22f);
                tArmR = Swing(StArmR, right, s * 22f);
                pelvisDrop = 0.06f + Mathf.Abs(Mathf.Cos(runPhase)) * 0.03f;
                spineLean = 12f;
            }

            // Air — jump tuck.
            if (!Grounded && !Tumbling)
            {
                tThighL = new Vector3(0.15f, -0.70f, 0.65f).normalized;
                tThighR = new Vector3(-0.10f, -0.75f, 0.55f).normalized;
                tCalfL = new Vector3(0.0f, -0.70f, -0.70f).normalized;
                tCalfR = new Vector3(0.0f, -0.75f, -0.60f).normalized;
                tArmL = new Vector3(-0.55f, 0.25f, 0.55f).normalized;
                tArmR = new Vector3(0.55f, 0.25f, 0.55f).normalized;
                spineLean = 6f;
            }

            // Dash — lean in, arms swept back.
            if (Dashing)
            {
                spineLean = 22f;
                tArmL = new Vector3(-0.30f, -0.55f, -0.65f).normalized;
                tArmR = new Vector3(0.30f, -0.55f, -0.65f).normalized;
                tThighL = Swing(StThighL, right, 30f);
                tThighR = Swing(StThighR, right, -30f);
            }

            // Tumble — tuck tight; the model root rolls (below).
            if (Tumbling)
            {
                tThighL = new Vector3(0.2f, -0.65f, 0.70f).normalized;
                tThighR = new Vector3(-0.15f, -0.65f, 0.70f).normalized;
                tCalfL = new Vector3(0f, -0.6f, -0.75f).normalized;
                tCalfR = new Vector3(0f, -0.6f, -0.75f).normalized;
                tArmL = new Vector3(-0.4f, -0.3f, 0.7f).normalized;
                tArmR = new Vector3(0.4f, -0.3f, 0.7f).normalized;
            }

            // Block — forearms crossed in front of the chest, held.
            if (Blocking)
            {
                tArmL = new Vector3(-0.45f, 0.05f, 0.85f).normalized;
                tArmR = new Vector3(0.45f, 0.05f, 0.85f).normalized;
                tForeL = new Vector3(0.55f, 0.15f, 0.80f).normalized;
                tForeR = new Vector3(-0.55f, 0.15f, 0.80f).normalized;
                spineLean = 6f;
            }

            // Sword charge — sword arm coils up and back, body coils.
            if (SwordCharge > 0.02f && Weapon == PlayerController.WeaponKind.Sword)
            {
                float c = SwordCharge;
                tArmR = Vector3.Lerp(tArmR, new Vector3(0.55f, 0.75f, -0.25f).normalized, c);
                tForeR = Vector3.Lerp(tForeR, new Vector3(0.3f, 0.9f, -0.2f).normalized, c);
                spineTwist = -18f * c;
                spineLean = 8f + 6f * c;
            }

            // One-shot moves override the arms (and spine) while running.
            if (slashTimer > 0f)
            {
                float t = 1f - slashTimer / 0.35f; // 0..1
                float sweep = t < 0.35f
                    ? Mathf.Lerp(0f, 1f, t / 0.35f)      // windup: arm up-back
                    : Mathf.Lerp(1f, 0f, (t - 0.35f) / 0.65f); // sweep across
                tArmR = Vector3.Lerp(
                    new Vector3(0.65f, 0.65f, 0.30f).normalized,
                    new Vector3(-0.60f, -0.45f, 0.55f).normalized, 1f - sweep);
                tForeR = Vector3.Lerp(tForeR,
                    new Vector3(-0.3f, -0.2f, 0.9f).normalized, 0.8f);
                spineTwist = Mathf.Lerp(-20f, 22f, 1f - sweep);
                blend = 22f;
            }
            if (shootTimer > 0f)
            {
                float t = 1f - shootTimer / 0.25f;
                float recoil = t < 0.25f ? 1f - t / 0.25f : 0f; // kick at the shot
                tArmR = new Vector3(0.05f, -0.05f, 1f).normalized; // aim forward
                tForeR = new Vector3(0.0f, -0.1f, 1f).normalized;
                tArmL = new Vector3(-0.25f, -0.25f, 0.9f).normalized; // support hand
                tForeL = new Vector3(0.1f, -0.2f, 0.95f).normalized;
                spineLean = 8f - 6f * recoil;
                blend = 26f;
            }
            if (reloadTimer > 0f)
            {
                tArmL = new Vector3(-0.30f, -0.30f, 0.85f).normalized;
                tArmR = new Vector3(0.30f, -0.30f, 0.85f).normalized;
                tForeL = new Vector3(0.45f, 0.35f, 0.75f).normalized;
                tForeR = new Vector3(-0.45f, 0.35f, 0.75f).normalized;
                headPitch = 14f; // look down at the gun
            }
            if (flipTimer > 0f)
            {
                float t = 1f - flipTimer / 0.40f; // low -> high uppercut
                tArmR = Vector3.Lerp(
                    new Vector3(0.25f, -0.85f, 0.45f).normalized,
                    new Vector3(0.20f, 0.90f, 0.30f).normalized, t);
                tForeR = Vector3.Lerp(tForeR,
                    new Vector3(0.1f, 0.9f, 0.35f).normalized, 0.8f);
                pelvisRise = 0.15f * Mathf.Sin(t * Mathf.PI);
                spineLean = 2f;
                blend = 22f;
            }
            if (hurtTimer > 0f)
            {
                spineLean = -10f; // flinch back
                tArmL = new Vector3(-0.5f, 0.35f, 0.6f).normalized;
                tArmR = new Vector3(0.5f, 0.35f, 0.6f).normalized;
            }

            // Idle breathing on top of the stance.
            float breathe = Mathf.Sin(breathePhase) * 0.02f;
            spineLean += breathe * 30f;

            // --- smooth toward targets, then apply -----------------------
            float k = 1f - Mathf.Exp(-blend * dt);
            dThighL = LerpDir(dThighL, tThighL, k);
            dThighR = LerpDir(dThighR, tThighR, k);
            dCalfL = LerpDir(dCalfL, tCalfL, k);
            dCalfR = LerpDir(dCalfR, tCalfR, k);
            dArmL = LerpDir(dArmL, tArmL, k);
            dArmR = LerpDir(dArmR, tArmR, k);
            dForeL = LerpDir(dForeL, tForeL, k);
            dForeR = LerpDir(dForeR, tForeR, k);

            // Directions are model-space: convert to world via the model root.
            rig.AimBone(rig.ThighL, Dir(dThighL));
            rig.AimBone(rig.ThighR, Dir(dThighR));
            rig.AimBone(rig.CalfL, Dir(dCalfL));
            rig.AimBone(rig.CalfR, Dir(dCalfR));
            rig.AimBone(rig.UpperArmL, Dir(dArmL));
            rig.AimBone(rig.UpperArmR, Dir(dArmR));
            rig.AimBone(rig.LowerArmL, Dir(dForeL));
            rig.AimBone(rig.LowerArmR, Dir(dForeR));

            // Spine / neck / head: small Euler leans from bind pose.
            rig.OffsetBone(rig.Spine2, new Vector3(spineLean, spineTwist, 0f), 1f);
            rig.OffsetBone(rig.Spine3, new Vector3(spineLean * 0.6f, spineTwist * 0.6f, 0f), 1f);
            rig.OffsetBone(rig.Head, new Vector3(headPitch, -spineTwist * 0.4f, 0f), 1f);

            // Pelvis drop (stance) / rise (flip) + tumble roll.
            Vector3 lp = transform.localPosition;
            lp.y = baseY - pelvisDrop + pelvisRise;
            transform.localPosition = lp;
            if (Tumbling)
            {
                // Roll the MODEL (not the wrapper, so the controller stays upright).
                transform.localRotation = Quaternion.AngleAxis(
                    TumbleProgress * 360f, Vector3.right);
            }
            else
            {
                transform.localRotation = Quaternion.identity;
            }
        }

        private void ApplyDeathPose(float dt)
        {
            // Fall flat and stay there: rotate the model to lying.
            deathTimer += dt;
            float t = Mathf.Clamp01(deathTimer / 0.5f);
            transform.localRotation = Quaternion.Slerp(Quaternion.identity,
                Quaternion.AngleAxis(85f, Vector3.right), t);
            Vector3 lp = transform.localPosition;
            lp.y = baseY - 0.08f;
            transform.localPosition = lp;
        }

        private Vector3 Dir(Vector3 modelDir)
        {
            return transform.TransformDirection(modelDir.normalized);
        }

        private static Vector3 Swing(Vector3 dir, Vector3 axis, float deg)
        {
            return (Quaternion.AngleAxis(deg, axis) * dir).normalized;
        }

        private static Vector3 LerpDir(Vector3 a, Vector3 b, float t)
        {
            return Vector3.Slerp(a.normalized, b.normalized, Mathf.Clamp01(t)).normalized;
        }

        // --- triggers (called by the controllers) ------------------------
        public void PlaySlash() { slashTimer = 0.35f; }
        public void PlayShoot() { shootTimer = 0.25f; }
        public void PlayReload() { reloadTimer = 0.60f; }
        public void PlayFlip() { flipTimer = 0.40f; }
        public void PlayHurt() { hurtTimer = 0.25f; }
        public void PlayDeath()
        {
            dead = true;
            deathTimer = 0f;
        }
        public void Respawn()
        {
            dead = false;
            deathTimer = -1f;
            transform.localRotation = Quaternion.identity;
            rig.ResetPose();
        }

        // --- weapons: procedural gold sword + shotgun, in the right hand -
        public void SetWeapon(PlayerController.WeaponKind kind)
        {
            Weapon = kind;
            bool sword = kind == PlayerController.WeaponKind.Sword;
            if (swordProp != null) swordProp.SetActive(sword);
            if (shotgunProp != null) shotgunProp.SetActive(!sword);
        }

        private void BuildWeapons()
        {
            var hand = rig.HandR ?? rig.LowerArmR ?? transform;
            swordProp = BuildSword(hand);
            shotgunProp = BuildShotgun(hand);
            // v6 diagnostics: was there a hand to put them in at all?
            Debug.Log("[Gunz] Weapons built: sword=" + (swordProp != null)
                + " gun=" + (shotgunProp != null)
                + " hand=" + (hand != null ? hand.name : "NULL"));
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
            m.SetFloat("_Metallic", 0.6f);
            m.SetFloat("_Glossiness", 0.5f);
            return m;
        }

        private GameObject BuildSword(Transform hand)
        {
            var root = new GameObject("GoldenSword");
            root.transform.SetParent(hand, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            var gold = GoldMat();
            var steel = new Material(Shader.Find("Standard"));
            steel.color = new Color(0.85f, 0.85f, 0.9f);
            steel.SetFloat("_Metallic", 0.95f);
            steel.SetFloat("_Glossiness", 0.9f);
            // Blade: long flat box, pointing along +Y of the grip.
            var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "Blade";
            blade.transform.SetParent(root.transform, false);
            blade.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            blade.transform.localScale = new Vector3(0.06f, 0.95f, 0.015f);
            blade.GetComponent<Renderer>().material = steel;
            // Gold fuller strip down the blade.
            var fuller = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fuller.name = "Fuller";
            fuller.transform.SetParent(root.transform, false);
            fuller.transform.localPosition = new Vector3(0f, 0.55f, 0.009f);
            fuller.transform.localScale = new Vector3(0.015f, 0.9f, 0.002f);
            fuller.GetComponent<Renderer>().material = gold;
            // Guard + grip.
            var guard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            guard.name = "Guard";
            guard.transform.SetParent(root.transform, false);
            guard.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            guard.transform.localScale = new Vector3(0.28f, 0.04f, 0.06f);
            guard.GetComponent<Renderer>().material = gold;
            var grip = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            grip.name = "Grip";
            grip.transform.SetParent(root.transform, false);
            grip.transform.localPosition = new Vector3(0f, -0.04f, 0f);
            grip.transform.localScale = new Vector3(0.05f, 0.12f, 0.05f);
            grip.GetComponent<Renderer>().material = DarkMat();
            return root;
        }

        private GameObject BuildShotgun(Transform hand)
        {
            var root = new GameObject("BreakerShotgun");
            root.transform.SetParent(hand, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
            var dark = DarkMat();
            var receiver = GameObject.CreatePrimitive(PrimitiveType.Cube);
            receiver.name = "Receiver";
            receiver.transform.SetParent(root.transform, false);
            receiver.transform.localPosition = new Vector3(0f, 0f, 0f);
            receiver.transform.localScale = new Vector3(0.09f, 0.28f, 0.07f);
            receiver.GetComponent<Renderer>().material = dark;
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.transform.SetParent(root.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 0.32f, 0f);
            barrel.transform.localScale = new Vector3(0.05f, 0.35f, 0.05f);
            barrel.GetComponent<Renderer>().material = dark;
            var stock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stock.name = "Stock";
            stock.transform.SetParent(root.transform, false);
            stock.transform.localPosition = new Vector3(0f, -0.2f, 0f);
            stock.transform.localScale = new Vector3(0.07f, 0.2f, 0.06f);
            stock.GetComponent<Renderer>().material = dark;
            return root;
        }
    }
}
